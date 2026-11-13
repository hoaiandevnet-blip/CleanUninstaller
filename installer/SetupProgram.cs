using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Principal;
using System.Windows;
using Microsoft.Win32;

namespace CleanUninstaller.Installer {
    public class SetupProgram {
        [STAThread]
        public static void Main(string[] args) {
            bool isSilent = false;
            string customDir = null;

            if (args != null && args.Length > 0) {
                foreach (var arg in args) {
                    if (arg.Equals("/S", StringComparison.OrdinalIgnoreCase) ||
                        arg.Equals("/SILENT", StringComparison.OrdinalIgnoreCase) ||
                        arg.Equals("/quiet", StringComparison.OrdinalIgnoreCase)) {
                        isSilent = true;
                    } else if (arg.StartsWith("/D=", StringComparison.OrdinalIgnoreCase)) {
                        customDir = arg.Substring(3).Trim('\"');
                    }
                }
            }

            // Check if administrator
            bool isAdmin = IsAdministrator();

            // If not running as admin, attempt self-elevation with runas
            if (!isAdmin && !isSilent) {
                try {
                    string exeLocation = Assembly.GetExecutingAssembly().Location;
                    if (!string.IsNullOrEmpty(exeLocation) && File.Exists(exeLocation)) {
                        ProcessStartInfo psi = new ProcessStartInfo {
                            FileName = exeLocation,
                            UseShellExecute = true,
                            Verb = "runas"
                        };
                        Process p = Process.Start(psi);
                        if (p != null) {
                            return; // Successfully spawned elevated process
                        }
                    }
                } catch {
                    // User declined UAC; will proceed with user-level installation
                }
            }

            if (isSilent) {
                try {
                    PerformSilentInstall(customDir);
                } catch (Exception ex) {
                    Console.WriteLine("Silent install error: " + ex.Message);
                }
                return;
            }

            try {
                Application app = new Application();
                SetupWindow win = new SetupWindow(isAdmin);
                app.Run(win);
            } catch (Exception ex) {
                MessageBox.Show("Lỗi trình cài đặt: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static bool IsAdministrator() {
            try {
                using (var identity = WindowsIdentity.GetCurrent()) {
                    var principal = new WindowsPrincipal(identity);
                    return principal.IsInRole(WindowsBuiltInRole.Administrator);
                }
            } catch {
                return false;
            }
        }

        private static void PerformSilentInstall(string targetDir) {
            if (string.IsNullOrEmpty(targetDir)) {
                if (IsAdministrator()) {
                    targetDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "CleanUninstaller");
                } else {
                    targetDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "CleanUninstaller");
                }
            }

            if (!Directory.Exists(targetDir)) {
                Directory.CreateDirectory(targetDir);
            }

            ExtractResource("CleanUninstaller.exe", Path.Combine(targetDir, "CleanUninstaller.exe"));
            ExtractResource("Uninstall.exe", Path.Combine(targetDir, "Uninstall.exe"));
            string icoDest = Path.Combine(targetDir, "app.ico");
            ExtractResource("app.ico", icoDest);

            string exePath = Path.Combine(targetDir, "CleanUninstaller.exe");

            // Desktop shortcut
            try {
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                CreateShortcut(Path.Combine(desktopPath, "CleanUninstaller.lnk"), exePath, icoDest);
            } catch {}

            // Start Menu shortcut
            try {
                string startMenuDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "CleanUninstaller");
                if (!Directory.Exists(startMenuDir)) Directory.CreateDirectory(startMenuDir);
                CreateShortcut(Path.Combine(startMenuDir, "CleanUninstaller.lnk"), exePath, icoDest);
                CreateShortcut(Path.Combine(startMenuDir, "Uninstall CleanUninstaller.lnk"), Path.Combine(targetDir, "Uninstall.exe"), icoDest);
            } catch {}

            // Register in Registry
            try {
                RegistryKey baseHive = null;
                try {
                    baseHive = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall", true);
                } catch {
                    baseHive = null;
                }

                if (baseHive == null) {
                    baseHive = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall", true);
                }

                if (baseHive != null) {
                    using (var appKey = baseHive.CreateSubKey("CleanUninstaller")) {
                        if (appKey != null) {
                            appKey.SetValue("DisplayName", "CleanUninstaller Pro");
                            appKey.SetValue("DisplayVersion", "1.0.0");
                            appKey.SetValue("Publisher", "Antigravity Open Source");
                            appKey.SetValue("DisplayIcon", icoDest);
                            appKey.SetValue("InstallLocation", targetDir);
                            appKey.SetValue("UninstallString", string.Format("\"{0}\"", Path.Combine(targetDir, "Uninstall.exe")));
                            appKey.SetValue("EstimatedSize", 350, RegistryValueKind.DWord);
                            appKey.SetValue("NoModify", 1, RegistryValueKind.DWord);
                            appKey.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                        }
                    }
                    baseHive.Close();
                }
            } catch {}
        }

        private static void ExtractResource(string resName, string outPath) {
            using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(resName)) {
                if (s == null) throw new Exception("Không tìm thấy tài nguyên nhúng: " + resName);
                using (FileStream fs = new FileStream(outPath, FileMode.Create)) {
                    s.CopyTo(fs);
                }
            }
        }

        private static void CreateShortcut(string lnkPath, string targetExe, string iconFile) {
            try {
                Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                dynamic shell = Activator.CreateInstance(shellType);
                dynamic shortcut = shell.CreateShortcut(lnkPath);
                shortcut.TargetPath = targetExe;
                shortcut.WorkingDirectory = Path.GetDirectoryName(targetExe);
                shortcut.Description = "CleanUninstaller - Trình gỡ cài đặt sạch & tận gốc";
                if (!string.IsNullOrEmpty(iconFile) && File.Exists(iconFile)) {
                    shortcut.IconLocation = iconFile;
                }
                shortcut.Save();
            } catch {}
        }
    }
}
