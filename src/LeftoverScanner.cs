using System;
using System.Collections.Generic;
using System.IO;
using System.Security.AccessControl;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace CleanUninstaller {
    public class LeftoverScanner {
        private static readonly HashSet<string> ProtectedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            "Microsoft", "Windows", "Common Files", "System32", "SysWOW64", "System",
            "Internet Explorer", "Windows NT", "Windows Media Player", "Windows Defender",
            "Reference Assemblies", "MSBuild", "Package Cache", "Temp", "AppData",
            "Local", "Roaming", "LocalLow", "Program Files", "Program Files (x86)",
            "ProgramData", "Users", "Default", "All Users"
        };

        public List<LeftoverItem> ScanLeftovers(InstalledApp app) {
            var leftovers = new List<LeftoverItem>();
            if (app == null) return leftovers;

            string appName = CleanAppName(app.DisplayName);
            string publisher = CleanPublisher(app.Publisher);
            string installLoc = app.InstallLocation;
            string subKey = app.SubKeyName;

            // 1. Filesystem scan: InstallLocation
            if (!string.IsNullOrEmpty(installLoc) && Directory.Exists(installLoc)) {
                if (!IsProtected(installLoc)) {
                    long size = GetDirSize(installLoc);
                    leftovers.Add(new LeftoverItem {
                        Type = LeftoverType.Folder,
                        Path = installLoc,
                        DisplayName = Path.GetFileName(installLoc.TrimEnd('\\', '/')),
                        Description = "Thư mục cài đặt chính chưa được xóa sạch",
                        Size = size,
                        DisplaySize = InstalledApp.FormatSize(size),
                        IsChecked = true
                    });
                }
            }

            // 2. Scan standard app data locations for matching subfolders
            string[] standardDirs = new[] {
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetEnvironmentVariable("ProgramFiles(x86)"),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
            };

            foreach (var baseDir in standardDirs) {
                if (string.IsNullOrEmpty(baseDir) || !Directory.Exists(baseDir)) continue;
                ScanDirectoryForLeftovers(baseDir, appName, publisher, leftovers);
            }

            // 3. Scan Desktop & Start Menu for shortcuts
            ScanShortcuts(appName, leftovers);

            // 4. Registry Scan
            ScanRegistryKeys(appName, publisher, subKey, leftovers);

            return leftovers;
        }

        private void ScanDirectoryForLeftovers(string baseDir, string appName, string publisher, List<LeftoverItem> leftovers) {
            try {
                // If publisher is available and not protected, check baseDir\publisher\appName
                if (!string.IsNullOrEmpty(publisher) && !IsProtected(publisher)) {
                    string pubPath = Path.Combine(baseDir, publisher);
                    if (Directory.Exists(pubPath)) {
                        string appInPub = Path.Combine(pubPath, appName);
                        if (Directory.Exists(appInPub) && !IsAlreadyAdded(appInPub, leftovers)) {
                            long size = GetDirSize(appInPub);
                            leftovers.Add(new LeftoverItem {
                                Type = LeftoverType.Folder,
                                Path = appInPub,
                                DisplayName = publisher + "\\" + appName,
                                Description = "Thư mục dữ liệu ứng dụng",
                                Size = size,
                                DisplaySize = InstalledApp.FormatSize(size),
                                IsChecked = true
                            });
                        }
                    }
                }

                // Check direct match: baseDir\appName
                if (!string.IsNullOrEmpty(appName) && !IsProtected(appName)) {
                    string directPath = Path.Combine(baseDir, appName);
                    if (Directory.Exists(directPath) && !IsAlreadyAdded(directPath, leftovers) && !IsProtected(directPath)) {
                        long size = GetDirSize(directPath);
                        leftovers.Add(new LeftoverItem {
                            Type = LeftoverType.Folder,
                            Path = directPath,
                            DisplayName = appName,
                            Description = "Thư mục phần mềm còn sót",
                            Size = size,
                            DisplaySize = InstalledApp.FormatSize(size),
                            IsChecked = true
                        });
                    }
                }
            } catch {}
        }

        private void ScanShortcuts(string appName, List<LeftoverItem> leftovers) {
            try {
                string[] shortcutDirs = new[] {
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory),
                    Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu), "Programs"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu), "Programs")
                };

                foreach (var sDir in shortcutDirs) {
                    if (string.IsNullOrEmpty(sDir) || !Directory.Exists(sDir)) continue;
                    try {
                        string[] lnkFiles = Directory.GetFiles(sDir, "*.lnk", SearchOption.AllDirectories);
                        foreach (var lnk in lnkFiles) {
                            string fName = Path.GetFileNameWithoutExtension(lnk);
                            if (fName.IndexOf(appName, StringComparison.OrdinalIgnoreCase) >= 0 && !IsAlreadyAdded(lnk, leftovers)) {
                                leftovers.Add(new LeftoverItem {
                                    Type = LeftoverType.Shortcut,
                                    Path = lnk,
                                    DisplayName = Path.GetFileName(lnk),
                                    Description = "Phím tắt màn hình / Menu còn thừa",
                                    Size = 0,
                                    DisplaySize = "Shortcut",
                                    IsChecked = true
                                });
                            }
                        }
                    } catch {}
                }
            } catch {}
        }

        private void ScanRegistryKeys(string appName, string publisher, string subKeyName, List<LeftoverItem> leftovers) {
            var hives = new[] {
                new { Hive = RegistryHive.CurrentUser, View = RegistryView.Default },
                new { Hive = RegistryHive.LocalMachine, View = RegistryView.Registry64 },
                new { Hive = RegistryHive.LocalMachine, View = RegistryView.Registry32 }
            };

            foreach (var h in hives) {
                try {
                    using (var baseKey = RegistryKey.OpenBaseKey(h.Hive, h.View)) {
                        // Check Uninstall Key remnant
                        if (!string.IsNullOrEmpty(subKeyName)) {
                            string uninstPath = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\" + subKeyName;
                            using (var k = OpenKeySafe(baseKey, uninstPath)) {
                                if (k != null) {
                                    string fullReg = string.Format(@"{0}\{1}", h.Hive, uninstPath);
                                    if (!IsAlreadyAdded(fullReg, leftovers)) {
                                        leftovers.Add(new LeftoverItem {
                                            Type = LeftoverType.RegistryKey,
                                            Path = fullReg,
                                            DisplayName = subKeyName,
                                            Description = "Khóa gỡ cài đặt (Uninstall Entry) trong Registry",
                                            Size = 0,
                                            DisplaySize = "Registry",
                                            IsChecked = true
                                        });
                                    }
                                }
                            }
                        }

                        // Check Software\<Publisher>\<AppName> and Software\<AppName>
                        using (var softKey = OpenKeySafe(baseKey, "Software")) {
                            if (softKey != null) {
                                if (!string.IsNullOrEmpty(appName) && !IsProtected(appName)) {
                                    using (var appSub = OpenKeySafe(softKey, appName)) {
                                        if (appSub != null) {
                                            string fullReg = string.Format(@"{0}\Software\{1}", h.Hive, appName);
                                            if (!IsAlreadyAdded(fullReg, leftovers)) {
                                                leftovers.Add(new LeftoverItem {
                                                    Type = LeftoverType.RegistryKey,
                                                    Path = fullReg,
                                                    DisplayName = appName,
                                                    Description = "Khóa cấu hình phần mềm trong Registry",
                                                    Size = 0,
                                                    DisplaySize = "Registry",
                                                    IsChecked = true
                                                });
                                            }
                                        }
                                    }
                                }

                                if (!string.IsNullOrEmpty(publisher) && !IsProtected(publisher)) {
                                    using (var pubSub = OpenKeySafe(softKey, publisher)) {
                                        if (pubSub != null) {
                                            if (!string.IsNullOrEmpty(appName)) {
                                                using (var pubAppSub = OpenKeySafe(pubSub, appName)) {
                                                    if (pubAppSub != null) {
                                                        string fullReg = string.Format(@"{0}\Software\{1}\{2}", h.Hive, publisher, appName);
                                                        if (!IsAlreadyAdded(fullReg, leftovers)) {
                                                            leftovers.Add(new LeftoverItem {
                                                                Type = LeftoverType.RegistryKey,
                                                                Path = fullReg,
                                                                DisplayName = publisher + "\\" + appName,
                                                                Description = "Khóa cấu hình nhà phát triển trong Registry",
                                                                Size = 0,
                                                                DisplaySize = "Registry",
                                                                IsChecked = true
                                                            });
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                } catch {}
            }
        }

        public bool CleanItem(LeftoverItem item) {
            if (item == null || string.IsNullOrEmpty(item.Path)) return false;
            try {
                if (item.Type == LeftoverType.Folder) {
                    if (Directory.Exists(item.Path) && !IsProtected(item.Path)) {
                        Directory.Delete(item.Path, true);
                        return true;
                    }
                } else if (item.Type == LeftoverType.File || item.Type == LeftoverType.Shortcut) {
                    if (File.Exists(item.Path)) {
                        File.Delete(item.Path);
                        return true;
                    }
                } else if (item.Type == LeftoverType.RegistryKey) {
                    return DeleteRegistryKeyByPath(item.Path);
                }
            } catch {}
            return false;
        }

        private bool DeleteRegistryKeyByPath(string fullPath) {
            try {
                int firstSlash = fullPath.IndexOf('\\');
                if (firstSlash <= 0) return false;
                string hiveStr = fullPath.Substring(0, firstSlash);
                string subPath = fullPath.Substring(firstSlash + 1);

                RegistryHive hive = hiveStr.Equals("HKEY_LOCAL_MACHINE", StringComparison.OrdinalIgnoreCase) || hiveStr.Equals("LocalMachine", StringComparison.OrdinalIgnoreCase)
                    ? RegistryHive.LocalMachine : RegistryHive.CurrentUser;

                using (var baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Default)) {
                    int lastSlash = subPath.LastIndexOf('\\');
                    if (lastSlash > 0) {
                        string parentPath = subPath.Substring(0, lastSlash);
                        string keyToDelete = subPath.Substring(lastSlash + 1);
                        using (var parentKey = baseKey.OpenSubKey(parentPath, true)) {
                            if (parentKey != null) {
                                parentKey.DeleteSubKeyTree(keyToDelete, false);
                                return true;
                            }
                        }
                    }
                }
            } catch {}
            return false;
        }

        private static bool IsAlreadyAdded(string path, List<LeftoverItem> list) {
            foreach (var item in list) {
                if (string.Equals(item.Path, path, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        private static bool IsProtected(string name) {
            if (string.IsNullOrEmpty(name)) return true;
            string clean = name.Trim('\\', '/', ' ');
            string baseOnly = Path.GetFileName(clean);
            if (string.IsNullOrEmpty(baseOnly)) return true;
            return ProtectedNames.Contains(baseOnly) || baseOnly.Length < 3;
        }

        private static string CleanAppName(string raw) {
            if (string.IsNullOrEmpty(raw)) return "";
            // Strip version numbers, e.g. "Google Chrome 114" -> "Google Chrome"
            string s = Regex.Replace(raw, @"\s*v?\d+(\.\d+)*.*$", "");
            // Strip 64-bit / 32-bit suffix
            s = Regex.Replace(s, @"\s*\((64|32)-bit\)", "", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"\s*\(x86\)", "", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"\s*\(x64\)", "", RegexOptions.IgnoreCase);
            return s.Trim();
        }

        private static string CleanPublisher(string pub) {
            if (string.IsNullOrEmpty(pub)) return "";
            if (pub.IndexOf("Unknown", StringComparison.OrdinalIgnoreCase) >= 0) return "";
            return pub.Trim();
        }

        private static long GetDirSize(string dirPath) {
            long size = 0;
            try {
                DirectoryInfo di = new DirectoryInfo(dirPath);
                foreach (var fi in di.GetFiles("*", SearchOption.AllDirectories)) {
                    size += fi.Length;
                }
            } catch {}
            return size;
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
