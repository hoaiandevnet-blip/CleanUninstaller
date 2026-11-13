using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace CleanUninstaller {
    public class UninstallProgram {
        [STAThread]
        public static void Main(string[] args) {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn gỡ cài đặt CleanUninstaller khỏi máy tính?",
                "Xác nhận gỡ bỏ CleanUninstaller",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try {
                // 1. Remove Desktop Shortcut
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string lnk1 = Path.Combine(desktop, "CleanUninstaller.lnk");
                if (File.Exists(lnk1)) File.Delete(lnk1);

                string commonDesktop = Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory);
                string lnk2 = Path.Combine(commonDesktop, "CleanUninstaller.lnk");
                if (File.Exists(lnk2)) File.Delete(lnk2);

                // 2. Remove Start Menu Shortcut
                string startMenu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "CleanUninstaller");
                if (Directory.Exists(startMenu)) Directory.Delete(startMenu, true);

                string commonStart = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms), "CleanUninstaller");
                if (Directory.Exists(commonStart)) Directory.Delete(commonStart, true);

                // 3. Remove Registry Entry from HKCU and HKLM
                try {
                    using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall", true)) {
                        if (key != null) key.DeleteSubKeyTree("CleanUninstaller", false);
                    }
                } catch {}

                try {
                    using (var key = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall", true)) {
                        if (key != null) key.DeleteSubKeyTree("CleanUninstaller", false);
                    }
                } catch {}

                MessageBox.Show(
                    "CleanUninstaller đã được gỡ cài đặt sạch sẽ khỏi máy tính của bạn.",
                    "Hoàn tất",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // 4. Self-delete the app directory
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                ProcessStartInfo psi = new ProcessStartInfo {
                    FileName = "cmd.exe",
                    Arguments = string.Format("/c ping 127.0.0.1 -n 2 > nul & rmdir /s /q \"{0}\"", appDir.TrimEnd('\\')),
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true
                };
                Process.Start(psi);
            } catch (Exception ex) {
                MessageBox.Show("Lỗi khi gỡ cài đặt: " + ex.Message, "Lỗi");
            }
        }
    }
}

