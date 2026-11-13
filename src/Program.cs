using System;
using System.Windows;

namespace CleanUninstaller {
    public class Program {
        [STAThread]
        public static void Main(string[] args) {
            try {
                Application app = new Application();
                app.DispatcherUnhandledException += (s, e) => {
                    MessageBox.Show("Đã xảy ra sự cố: " + e.Exception.Message, "CleanUninstaller", MessageBoxButton.OK, MessageBoxImage.Error);
                    e.Handled = true;
                };

                MainWindow mainWindow = new MainWindow();
                app.Run(mainWindow);
            } catch (Exception ex) {
                MessageBox.Show("Lỗi khởi động CleanUninstaller: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

