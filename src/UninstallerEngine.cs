using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

namespace CleanUninstaller {
    public class UninstallerEngine {
        public static bool CreateSystemRestorePoint(string appName) {
            try {
                ProcessStartInfo psi = new ProcessStartInfo {
                    FileName = "powershell.exe",
                    Arguments = string.Format("-NoProfile -ExecutionPolicy Bypass -Command \"Checkpoint-Computer -Description 'CleanUninstaller: {0}' -RestorePointType APPLICATION_UNINSTALL -ErrorAction SilentlyContinue\"", appName.Replace("'", "''")),
                    Verb = "runas",
                    UseShellExecute = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };
                Process p = Process.Start(psi);
                if (p != null) {
                    p.WaitForExit(10000);
                    return true;
                }
            } catch {}
            return false;
        }

        public static Process LaunchUninstaller(InstalledApp app, bool quiet = false) {
            if (app == null) return null;

            if (app.IsWindowsApp) {
                // Remove AppX Package
                try {
                    ProcessStartInfo psi = new ProcessStartInfo {
                        FileName = "powershell.exe",
                        Arguments = string.Format("-NoProfile -ExecutionPolicy Bypass -Command \"Remove-AppxPackage -Package '{0}'\"", app.AppxPackageFullName),
                        UseShellExecute = true,
                        Verb = "runas",
                        WindowStyle = ProcessWindowStyle.Normal
                    };
                    return Process.Start(psi);
                } catch {
                    return null;
                }
            }

            string rawCmd = quiet && !string.IsNullOrEmpty(app.QuietUninstallString)
                ? app.QuietUninstallString
                : app.UninstallString;

            if (string.IsNullOrEmpty(rawCmd)) {
                rawCmd = app.UninstallString;
            }

            if (string.IsNullOrEmpty(rawCmd)) return null;

            string exePath = "";
            string args = "";

            ParseCommandLine(rawCmd, out exePath, out args);

            if (string.IsNullOrEmpty(exePath)) return null;

            // Handle MsiExec
            if (exePath.IndexOf("msiexec", StringComparison.OrdinalIgnoreCase) >= 0) {
                if (quiet && args.IndexOf("/qn", StringComparison.OrdinalIgnoreCase) < 0 && args.IndexOf("/quiet", StringComparison.OrdinalIgnoreCase) < 0) {
                    args += " /qb";
                }
            }

            ProcessStartInfo startInfo = new ProcessStartInfo {
                FileName = exePath,
                Arguments = args,
                UseShellExecute = true,
                Verb = "runas" // Prompt UAC if required
            };

            if (!string.IsNullOrEmpty(app.InstallLocation) && Directory.Exists(app.InstallLocation)) {
                startInfo.WorkingDirectory = app.InstallLocation;
            }

            try {
                return Process.Start(startInfo);
            } catch {
                // If runas failed, try without runas
                try {
                    startInfo.Verb = "";
                    return Process.Start(startInfo);
                } catch {
                    return null;
                }
            }
        }

        public static void ParseCommandLine(string cmd, out string exePath, out string args) {
            exePath = "";
            args = "";
            if (string.IsNullOrEmpty(cmd)) return;

            string trimmed = cmd.Trim();
            if (trimmed.StartsWith("\"")) {
                int endQuote = trimmed.IndexOf("\"", 1);
                if (endQuote > 1) {
                    exePath = trimmed.Substring(1, endQuote - 1);
                    args = trimmed.Substring(endQuote + 1).Trim();
                    return;
                }
            }

            // If not quoted, check for space before .exe
            int exeIdx = trimmed.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
            if (exeIdx > 0) {
                exePath = trimmed.Substring(0, exeIdx + 4).Trim('\"', ' ');
                if (trimmed.Length > exeIdx + 4) {
                    args = trimmed.Substring(exeIdx + 4).Trim();
                }
                return;
            }

            // Fallback: split on first space
            int firstSpace = trimmed.IndexOf(' ');
            if (firstSpace > 0) {
                exePath = trimmed.Substring(0, firstSpace).Trim('\"');
                args = trimmed.Substring(firstSpace + 1).Trim();
            } else {
                exePath = trimmed.Trim('\"');
                args = "";
            }
        }

        public static void ForceKillProcessesInFolder(string folderPath) {
            if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath)) return;
            try {
                Process[] procs = Process.GetProcesses();
                foreach (var p in procs) {
                    try {
                        string modPath = p.MainModule.FileName;
                        if (!string.IsNullOrEmpty(modPath) && modPath.StartsWith(folderPath, StringComparison.OrdinalIgnoreCase)) {
                            p.Kill();
                            p.WaitForExit(2000);
                        }
                    } catch {}
                }
            } catch {}
        }
    }
}

