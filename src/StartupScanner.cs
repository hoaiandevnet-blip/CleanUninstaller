using System;
using System.Collections.Generic;
using System.IO;
using System.Security.AccessControl;
using Microsoft.Win32;

namespace CleanUninstaller {
    public class StartupScanner {
        public List<StartupItem> GetStartupItems() {
            var items = new List<StartupItem>();

            // 1. Registry HKLM 64-bit and 32-bit
            ScanRegistryRun(RegistryHive.LocalMachine, RegistryView.Registry64, @"Software\Microsoft\Windows\CurrentVersion\Run", items);
            ScanRegistryRun(RegistryHive.LocalMachine, RegistryView.Registry32, @"Software\Microsoft\Windows\CurrentVersion\Run", items);

            // 2. Registry HKCU
            ScanRegistryRun(RegistryHive.CurrentUser, RegistryView.Default, @"Software\Microsoft\Windows\CurrentVersion\Run", items);

            // 3. User Startup Folder
            string userStartup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            ScanFolderStartup(userStartup, "Thư mục Khởi động (Người dùng)", items);

            // 4. Common Startup Folder
            string commonStartup = Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup);
            ScanFolderStartup(commonStartup, "Thư mục Khởi động (Hệ thống)", items);

            return items;
        }

        private void ScanRegistryRun(RegistryHive hive, RegistryView view, string subKey, List<StartupItem> list) {
            try {
                using (var baseKey = RegistryKey.OpenBaseKey(hive, view)) {
                    using (var key = baseKey.OpenSubKey(subKey, false)) {
                        if (key != null) {
                            foreach (var valName in key.GetValueNames()) {
                                string cmd = (key.GetValue(valName) as string) ?? "";
                                if (!string.IsNullOrEmpty(cmd)) {
                                    string loc = string.Format("{0} ({1})", hive == RegistryHive.LocalMachine ? "HKLM Run" : "HKCU Run", view);
                                    list.Add(new StartupItem {
                                        Name = valName,
                                        Command = cmd,
                                        Location = loc,
                                        Hive = hive,
                                        SubKey = subKey,
                                        IsFolder = false,
                                        IsEnabled = true,
                                        Publisher = "Registry Startup",
                                        IconSource = IconHelper.ExtractIcon(cmd, "")
                                    });
                                }
                            }
                        }
                    }
                }
            } catch {}
        }

        private void ScanFolderStartup(string folderPath, string locLabel, List<StartupItem> list) {
            if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath)) return;
            try {
                foreach (var file in Directory.GetFiles(folderPath)) {
                    string name = Path.GetFileNameWithoutExtension(file);
                    list.Add(new StartupItem {
                        Name = name,
                        Command = file,
                        Location = locLabel,
                        IsFolder = true,
                        FilePath = file,
                        IsEnabled = true,
                        Publisher = "Startup Shortcut",
                        IconSource = IconHelper.ExtractIcon(file, "")
                    });
                }
            } catch {}
        }

        public bool DeleteStartupItem(StartupItem item) {
            try {
                if (item.IsFolder && !string.IsNullOrEmpty(item.FilePath)) {
                    if (File.Exists(item.FilePath)) {
                        File.Delete(item.FilePath);
                        return true;
                    }
                } else {
                    using (var baseKey = RegistryKey.OpenBaseKey(item.Hive, RegistryView.Default)) {
                        using (var key = baseKey.OpenSubKey(item.SubKey, true)) {
                            if (key != null) {
                                key.DeleteValue(item.Name, false);
                                return true;
                            }
                        }
                    }
                }
            } catch {}
            return false;
        }
    }
}

