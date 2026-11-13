using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.AccessControl;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace CleanUninstaller {
    public class AppScanner {
        public List<InstalledApp> ScanDesktopApps() {
            var apps = new List<InstalledApp>();
            var seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var targets = new[] {
                new { Hive = RegistryHive.LocalMachine, View = RegistryView.Registry64 },
                new { Hive = RegistryHive.LocalMachine, View = RegistryView.Registry32 },
                new { Hive = RegistryHive.CurrentUser, View = RegistryView.Default }
            };

            foreach (var target in targets) {
                try {
                    using (var baseKey = RegistryKey.OpenBaseKey(target.Hive, target.View)) {
                        using (var uninstallKey = OpenKeySafe(baseKey, @"Software\Microsoft\Windows\CurrentVersion\Uninstall")) {
                            if (uninstallKey != null) {
                                foreach (var subKeyName in uninstallKey.GetSubKeyNames()) {
                                    try {
                                        using (var appKey = OpenKeySafe(uninstallKey, subKeyName)) {
                                            if (appKey == null) continue;

                                            string name = appKey.GetValue("DisplayName") as string;
                                            if (string.IsNullOrEmpty(name)) continue;
                                            name = name.Trim();

                                            // Check SystemComponent
                                            object sysCompObj = appKey.GetValue("SystemComponent");
                                            if (sysCompObj != null && Convert.ToInt32(sysCompObj) == 1) continue;

                                            // Check ParentKeyName (nested component / patch)
                                            if (appKey.GetValue("ParentKeyName") != null) continue;

                                            // Skip Windows update hotfixes
                                            string releaseType = appKey.GetValue("ReleaseType") as string;
                                            if (!string.IsNullOrEmpty(releaseType) && (releaseType.IndexOf("Update", StringComparison.OrdinalIgnoreCase) >= 0 || releaseType.IndexOf("Hotfix", StringComparison.OrdinalIgnoreCase) >= 0)) continue;
                                            if (name.StartsWith("KB", StringComparison.OrdinalIgnoreCase) && name.Length > 8 && char.IsDigit(name[2])) continue;

                                            string uninstStr = (appKey.GetValue("UninstallString") as string) ?? "";
                                            string quietStr = (appKey.GetValue("QuietUninstallString") as string) ?? "";
                                            if (string.IsNullOrEmpty(uninstStr) && string.IsNullOrEmpty(quietStr)) continue;

                                            string publisher = (appKey.GetValue("Publisher") as string) ?? "";
                                            string version = (appKey.GetValue("DisplayVersion") as string) ?? "";
                                            string installLoc = (appKey.GetValue("InstallLocation") as string) ?? "";
                                            string iconPath = (appKey.GetValue("DisplayIcon") as string) ?? "";

                                            // Deduplication key
                                            string dedupKey = name + "|" + version;
                                            if (seenNames.Contains(dedupKey)) continue;
                                            seenNames.Add(dedupKey);

                                            var app = new InstalledApp {
                                                DisplayName = name,
                                                Publisher = publisher,
                                                DisplayVersion = version,
                                                InstallLocation = installLoc,
                                                UninstallString = uninstStr,
                                                QuietUninstallString = quietStr,
                                                RegistryKeyPath = string.Format(@"{0}\Software\Microsoft\Windows\CurrentVersion\Uninstall\{1}", target.Hive, subKeyName),
                                                RegistryHive = target.Hive,
                                                RegistryView = target.View,
                                                SubKeyName = subKeyName,
                                                IconPath = iconPath,
                                                IsWindowsApp = false
                                            };

                                            // Size calculation
                                            object estSizeObj = appKey.GetValue("EstimatedSize");
                                            long sizeBytes = 0;
                                            if (estSizeObj != null) {
                                                long kb;
                                                if (long.TryParse(estSizeObj.ToString(), out kb) && kb > 0) {
                                                    sizeBytes = kb * 1024;
                                                }
                                            }

                                            // If estimated size was 0, but install location exists, try quick folder estimate
                                            if (sizeBytes == 0 && !string.IsNullOrEmpty(installLoc) && Directory.Exists(installLoc)) {
                                                try {
                                                    DirectoryInfo di = new DirectoryInfo(installLoc);
                                                    long dirSize = 0;
                                                    FileInfo[] files = di.GetFiles("*", SearchOption.TopDirectoryOnly);
                                                    for (int i = 0; i < files.Length && i < 100; i++) {
                                                        dirSize += files[i].Length;
                                                    }
                                                    if (dirSize > 0) sizeBytes = dirSize;
                                                } catch {}
                                            }
                                            app.EstimatedSizeInBytes = sizeBytes;

                                            // Parse Install Date
                                            string dateStr = appKey.GetValue("InstallDate") as string;
                                            DateTime parsedDate;
                                            if (!string.IsNullOrEmpty(dateStr) && dateStr.Length == 8 && DateTime.TryParseExact(dateStr, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate)) {
                                                app.InstallDate = parsedDate.ToString("dd/MM/yyyy");
                                                app.InstallDateParsed = parsedDate;
                                            } else if (!string.IsNullOrEmpty(dateStr) && DateTime.TryParse(dateStr, out parsedDate)) {
                                                app.InstallDate = parsedDate.ToString("dd/MM/yyyy");
                                                app.InstallDateParsed = parsedDate;
                                            } else if (!string.IsNullOrEmpty(installLoc) && Directory.Exists(installLoc)) {
                                                try {
                                                    DateTime dt = Directory.GetCreationTime(installLoc);
                                                    app.InstallDate = dt.ToString("dd/MM/yyyy");
                                                    app.InstallDateParsed = dt;
                                                } catch {}
                                            }

                                            // Extract Icon
                                            app.IconSource = IconHelper.ExtractIcon(iconPath, installLoc);

                                            apps.Add(app);
                                        }
                                    } catch {}
                                }
                            }
                        }
                    }
                } catch {}
            }

            // Sort alphabetically by default
            apps.Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase));
            return apps;
        }

        public List<InstalledApp> ScanWindowsApps() {
            var apps = new List<InstalledApp>();
            try {
                // Run PowerShell Get-AppxPackage with selected fields
                ProcessStartInfo psi = new ProcessStartInfo {
                    FileName = "powershell.exe",
                    Arguments = "-NoProfile -ExecutionPolicy Bypass -Command \"Get-AppxPackage -User $env:USERNAME | Where-Object { -not $_.IsFramework -and $_.NonRemovable -ne $true } | Select-Object Name, PackageFullName, Version, Publisher | ConvertTo-Csv -NoTypeInformation\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (Process p = Process.Start(psi)) {
                    string output = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(7000);

                    if (!string.IsNullOrEmpty(output)) {
                        string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        for (int i = 1; i < lines.Length; i++) { // Skip header
                            string line = lines[i];
                            string[] parts = ParseCsvLine(line);
                            if (parts.Length >= 3) {
                                string rawName = parts[0];
                                string fullName = parts[1];
                                string version = parts[2];
                                string pub = parts.Length > 3 ? parts[3] : "Microsoft Corporation";

                                // Clean friendly name
                                string friendlyName = CleanAppxName(rawName);

                                var app = new InstalledApp {
                                    DisplayName = friendlyName,
                                    Publisher = pub,
                                    DisplayVersion = version,
                                    AppxPackageFullName = fullName,
                                    IsWindowsApp = true,
                                    UninstallString = "Get-AppxPackage -Package " + fullName + " | Remove-AppxPackage",
                                    DisplaySize = "App Store",
                                    InstallDate = "Tích hợp sẵn",
                                    IconSource = IconHelper.GetDefaultIcon()
                                };
                                apps.Add(app);
                            }
                        }
                    }
                }
            } catch {}

            return apps;
        }

        private static string CleanAppxName(string raw) {
            if (string.IsNullOrEmpty(raw)) return "";
            string name = raw;
            if (name.StartsWith("Microsoft.", StringComparison.OrdinalIgnoreCase)) {
                name = name.Substring(10);
            }
            // Add spaces between PascalCase words
            name = Regex.Replace(name, "(\\B[A-Z])", " $1");
            return name;
        }

        private static string[] ParseCsvLine(string line) {
            var parts = new List<string>();
            bool inQuotes = false;
            string current = "";
            for (int i = 0; i < line.Length; i++) {
                char c = line[i];
                if (c == '\"') {
                    inQuotes = !inQuotes;
                } else if (c == ',' && !inQuotes) {
                    parts.Add(current.Trim());
                    current = "";
                } else {
                    current += c;
                }
            }
            parts.Add(current.Trim());
            return parts.ToArray();
        }

        private static RegistryKey OpenKeySafe(RegistryKey parent, string subKey) {
            try {
                return parent.OpenSubKey(subKey, RegistryKeyPermissionCheck.ReadSubTree, RegistryRights.ReadKey);
            } catch {
                try {
                    return parent.OpenSubKey(subKey, false);
                } catch {
                    return null;
                }
            }
        }
    }
}

