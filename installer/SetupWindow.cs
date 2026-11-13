using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace CleanUninstaller.Installer {
    public class SetupWindow : Window {
        private Grid _container;
        private bool _isAdmin;

        // Step 2 controls
        private TextBox _txtInstallDir;
        private CheckBox _chkDesktop;
        private CheckBox _chkStartMenu;

        // Step 3 controls
        private ProgressBar _progressBar;
        private TextBlock _progressStatus;

        // Step 4 controls
        private CheckBox _chkLaunchNow;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);

        public SetupWindow(bool isAdmin = true) {
            _isAdmin = isAdmin;

            Title = "Cài đặt CleanUninstaller Pro - Setup Wizard";
            Width = 660;
            Height = 490;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ResizeMode = ResizeMode.NoResize;
            Background = new SolidColorBrush(Color.FromArgb(242, 16, 19, 26));
            Foreground = new SolidColorBrush(Color.FromRgb(240, 240, 240));

            SourceInitialized += (s, e) => {
                try {
                    IntPtr hwnd = new WindowInteropHelper(this).Handle;
                    int darkMode = 1;
                    DwmSetWindowAttribute(hwnd, 20, ref darkMode, sizeof(int));
                    int backdrop = 3; // Acrylic
                    DwmSetWindowAttribute(hwnd, 38, ref backdrop, sizeof(int));
                } catch {}
            };

            try {
                using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("app.ico")) {
                    if (stream != null) {
                        BitmapDecoder decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
                        if (decoder.Frames.Count > 0) {
                            Icon = decoder.Frames[0];
                        }
                    }
                }
            } catch {}

            BuildFrame();
            ShowStep1();
        }

        private void BuildFrame() {
            Grid root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // Top Glass Banner
            Border banner = new Border {
                Background = new LinearGradientBrush(
                    Color.FromArgb(235, 24, 28, 38),
                    Color.FromArgb(245, 14, 17, 24),
                    90.0),
                BorderBrush = new LinearGradientBrush(
                    Color.FromArgb(220, 0, 230, 118),
                    Color.FromArgb(60, 0, 180, 216),
                    45.0),
                BorderThickness = new Thickness(0, 0, 0, 2),
                Padding = new Thickness(26, 16, 26, 16)
            };

            Grid bGrid = new Grid();
            bGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel bannerText = new StackPanel();
            bannerText.Children.Add(new TextBlock {
                Text = "Cài đặt CleanUninstaller Pro",
                FontSize = 19,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White
            });
            bannerText.Children.Add(new TextBlock {
                Text = "Trình gỡ ứng dụng sạch & tận gốc • 100% Miễn phí & Không quảng cáo",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(0, 230, 118)),
                Margin = new Thickness(0, 3, 0, 0)
            });
            Grid.SetColumn(bannerText, 0);
            bGrid.Children.Add(bannerText);

            // Modern Glass Squircle Logo Badge
            Border logoBadge = new Border {
                Width = 44,
                Height = 44,
                CornerRadius = new CornerRadius(12),
                Background = new LinearGradientBrush(
                    Color.FromArgb(255, 20, 26, 36),
                    Color.FromArgb(255, 10, 14, 18),
                    45.0),
                BorderBrush = new LinearGradientBrush(
                    Color.FromArgb(255, 0, 240, 120),
                    Color.FromArgb(200, 0, 180, 216),
                    45.0),
                BorderThickness = new Thickness(1.8)
            };

            Grid bgGrid = new Grid();
            bgGrid.Children.Add(new TextBlock {
                Text = "U",
                FontSize = 25,
                FontWeight = FontWeights.ExtraBold,
                Foreground = new LinearGradientBrush(
                    Color.FromArgb(255, 255, 255, 255),
                    Color.FromArgb(255, 0, 230, 118),
                    90.0),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            });

            Border dot = new Border {
                Width = 8,
                Height = 8,
                CornerRadius = new CornerRadius(4),
                Background = new SolidColorBrush(Color.FromRgb(0, 240, 120)),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 5, 5, 0)
            };
            bgGrid.Children.Add(dot);

            logoBadge.Child = bgGrid;
            Grid.SetColumn(logoBadge, 1);
            bGrid.Children.Add(logoBadge);

            banner.Child = bGrid;
            Grid.SetRow(banner, 0);
            root.Children.Add(banner);

            // Container for Steps
            _container = new Grid {
                Margin = new Thickness(26, 22, 26, 22)
            };
            Grid.SetRow(_container, 1);
            root.Children.Add(_container);

            Content = root;
        }

        // STEP 1: Welcome
        private void ShowStep1() {
            _container.Children.Clear();

            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            StackPanel body = new StackPanel();

            body.Children.Add(new TextBlock {
                Text = "Chào mừng bạn đến với CleanUninstaller Pro!",
                FontSize = 17,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 12)
            });

            body.Children.Add(new TextBlock {
                Text = "CleanUninstaller mang lại toàn bộ sức mạnh gỡ bỏ triệt để tương tự IObit Uninstaller nhưng được nâng cấp giao diện Glassmorphic và cam kết sạch hoàn toàn:",
                FontSize = 13,
                Foreground = new SolidColorBrush(Color.FromRgb(200, 210, 225)),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 16)
            });

            Border featCard = new Border {
                Background = new LinearGradientBrush(
                    Color.FromArgb(190, 22, 28, 38),
                    Color.FromArgb(210, 14, 18, 25),
                    60.0),
                BorderBrush = new LinearGradientBrush(
                    Color.FromArgb(180, 0, 230, 118),
                    Color.FromArgb(60, 0, 180, 216),
                    45.0),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(18, 14, 18, 14)
            };

            StackPanel featList = new StackPanel();
            featList.Children.Add(CreateFeatureItem("✨ 100% Hoàn toàn miễn phí, không bao giờ có quảng cáo hay pop-up khó chịu"));
            featList.Children.Add(CreateFeatureItem("💎 Giao diện Glassmorphism / Acrylic hiện đại, sang trọng, bóng bẩy"));
            featList.Children.Add(CreateFeatureItem("🧹 Quét tàn dư sâu (Deep Clean): Xóa sạch Registry & Thư mục rác còn sót"));
            featList.Children.Add(CreateFeatureItem("⚡ Gỡ bỏ cưỡng chế (Force Uninstall): Tiêu diệt phần mềm cứng đầu"));
            featList.Children.Add(CreateFeatureItem("🪟 Gỡ ứng dụng Windows Store & Quản lý chương trình khởi động máy tính"));
            featCard.Child = featList;
            body.Children.Add(featCard);

            Grid.SetRow(body, 0);
            g.Children.Add(body);

            // Bottom Nav
            StackPanel nav = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            Button btnCancel = CreateBtn("Hủy", (s, e) => Close(), Color.FromArgb(160, 42, 48, 62), Brushes.White, false);
            Button btnNext = CreateBtn("Tiếp tục >", (s, e) => ShowStep2(), Color.FromArgb(255, 0, 210, 106), new SolidColorBrush(Color.FromRgb(10, 18, 12)), true);

            nav.Children.Add(btnCancel);
            nav.Children.Add(btnNext);
            Grid.SetRow(nav, 1);
            g.Children.Add(nav);

            _container.Children.Add(g);
        }

        // STEP 2: Options & Destination
        private void ShowStep2() {
            _container.Children.Clear();

            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            StackPanel body = new StackPanel();

            body.Children.Add(new TextBlock {
                Text = "Tùy chọn cài đặt phần mềm",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 14)
            });

            body.Children.Add(new TextBlock {
                Text = "Thư mục cài đặt:",
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(200, 210, 225)),
                Margin = new Thickness(0, 0, 0, 6)
            });

            // Smart directory selection: If Admin, use Program Files; otherwise LocalAppData
            string defaultDir = "";
            if (_isAdmin) {
                try {
                    string progFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
                    if (Directory.Exists(progFiles)) {
                        defaultDir = Path.Combine(progFiles, "CleanUninstaller");
                    }
                } catch {}
            }
            if (string.IsNullOrEmpty(defaultDir)) {
                defaultDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "CleanUninstaller");
            }

            Grid pathGrid = new Grid();
            pathGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            pathGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _txtInstallDir = new TextBox {
                Text = defaultDir,
                Height = 36,
                Background = new SolidColorBrush(Color.FromArgb(170, 30, 36, 48)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromArgb(50, 255, 255, 255)),
                Padding = new Thickness(10, 7, 10, 7),
                FontSize = 13
            };
            Grid.SetColumn(_txtInstallDir, 0);
            pathGrid.Children.Add(_txtInstallDir);

            Button btnBrowse = new Button {
                Content = "Duyệt...",
                Height = 36,
                Width = 85,
                Margin = new Thickness(8, 0, 0, 0),
                Background = new SolidColorBrush(Color.FromArgb(180, 42, 48, 64)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Cursor = System.Windows.Input.Cursors.Hand
            };
            btnBrowse.Click += (s, e) => {
                using (var fbd = new System.Windows.Forms.FolderBrowserDialog()) {
                    fbd.Description = "Chọn thư mục cài đặt:";
                    if (fbd.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                        _txtInstallDir.Text = Path.Combine(fbd.SelectedPath, "CleanUninstaller");
                    }
                }
            };
            Grid.SetColumn(btnBrowse, 1);
            pathGrid.Children.Add(btnBrowse);

            body.Children.Add(pathGrid);

            // Shortcuts Options Card
            Border optCard = new Border {
                Background = new LinearGradientBrush(
                    Color.FromArgb(190, 22, 28, 38),
                    Color.FromArgb(210, 14, 18, 25),
                    60.0),
                BorderBrush = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(18, 14, 18, 14),
                Margin = new Thickness(0, 22, 0, 0)
            };

            StackPanel optStack = new StackPanel();
            _chkDesktop = new CheckBox {
                Content = "Tạo biểu tượng trên Màn hình nền (Desktop Shortcut)",
                IsChecked = true,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 4, 0, 8),
                FontSize = 13
            };
            _chkStartMenu = new CheckBox {
                Content = "Tạo biểu tượng trong Menu Bắt đầu (Start Menu Shortcut)",
                IsChecked = true,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 4, 0, 4),
                FontSize = 13
            };
            optStack.Children.Add(_chkDesktop);
            optStack.Children.Add(_chkStartMenu);
            optCard.Child = optStack;
            body.Children.Add(optCard);

            Grid.SetRow(body, 0);
            g.Children.Add(body);

            // Bottom Nav
            StackPanel nav = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            Button btnBack = CreateBtn("< Quay lại", (s, e) => ShowStep1(), Color.FromArgb(160, 42, 48, 62), Brushes.White, false);
            Button btnInstall = CreateBtn("Cài đặt ngay", (s, e) => StartInstallation(), Color.FromArgb(255, 0, 210, 106), new SolidColorBrush(Color.FromRgb(10, 18, 12)), true);

            nav.Children.Add(btnBack);
            nav.Children.Add(btnInstall);
            Grid.SetRow(nav, 1);
            g.Children.Add(nav);

            _container.Children.Add(g);
        }

        // STEP 3: Progress
        private void StartInstallation() {
            _container.Children.Clear();

            string targetDir = _txtInstallDir.Text.Trim();
            bool makeDesktop = _chkDesktop.IsChecked == true;
            bool makeStart = _chkStartMenu.IsChecked == true;

            Grid g = new Grid();
            StackPanel sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center };

            sp.Children.Add(new TextBlock {
                Text = "Đang tiến hành cài đặt CleanUninstaller...",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 14)
            });

            _progressBar = new ProgressBar {
                Height = 22,
                Minimum = 0,
                Maximum = 100,
                Value = 15,
                Foreground = new SolidColorBrush(Color.FromRgb(0, 230, 118)),
                Background = new SolidColorBrush(Color.FromArgb(160, 32, 38, 50)),
                BorderThickness = new Thickness(0)
            };
            sp.Children.Add(_progressBar);

            _progressStatus = new TextBlock {
                Text = "Đang giải nén tệp tin chương trình...",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(170, 180, 195)),
                Margin = new Thickness(0, 8, 0, 0)
            };
            sp.Children.Add(_progressStatus);

            g.Children.Add(sp);
            _container.Children.Add(g);

            var worker = new System.ComponentModel.BackgroundWorker();
            worker.WorkerReportsProgress = true;
            worker.DoWork += (s, e) => {
                string actualDir = targetDir;
                try {
                    // Try to create directory
                    try {
                        if (!Directory.Exists(actualDir)) {
                            Directory.CreateDirectory(actualDir);
                        }
                    } catch (UnauthorizedAccessException) {
                        // Fallback to LocalAppData if Program Files is restricted
                        actualDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "CleanUninstaller");
                        if (!Directory.Exists(actualDir)) {
                            Directory.CreateDirectory(actualDir);
                        }
                    }

                    worker.ReportProgress(35, "Đang sao chép CleanUninstaller.exe...");
                    try {
                        ExtractResource("CleanUninstaller.exe", Path.Combine(actualDir, "CleanUninstaller.exe"));
                    } catch (UnauthorizedAccessException) {
                        // Fallback to LocalAppData
                        actualDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "CleanUninstaller");
                        if (!Directory.Exists(actualDir)) Directory.CreateDirectory(actualDir);
                        ExtractResource("CleanUninstaller.exe", Path.Combine(actualDir, "CleanUninstaller.exe"));
                    }

                    worker.ReportProgress(55, "Đang sao chép Uninstall.exe...");
                    ExtractResource("Uninstall.exe", Path.Combine(actualDir, "Uninstall.exe"));

                    worker.ReportProgress(70, "Đang cấu hình biểu tượng và phím tắt...");
                    string icoDest = Path.Combine(actualDir, "app.ico");
                    ExtractResource("app.ico", icoDest);

                    string exePath = Path.Combine(actualDir, "CleanUninstaller.exe");

                    if (makeDesktop) {
                        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                        CreateShortcut(Path.Combine(desktopPath, "CleanUninstaller.lnk"), exePath, icoDest);
                    }

                    if (makeStart) {
                        string startMenuDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "CleanUninstaller");
                        if (!Directory.Exists(startMenuDir)) Directory.CreateDirectory(startMenuDir);
                        CreateShortcut(Path.Combine(startMenuDir, "CleanUninstaller.lnk"), exePath, icoDest);
                        CreateShortcut(Path.Combine(startMenuDir, "Uninstall CleanUninstaller.lnk"), Path.Combine(actualDir, "Uninstall.exe"), icoDest);
                    }

                    worker.ReportProgress(85, "Đang đăng ký phần mềm với Windows...");
                    RegisterUninstall(actualDir, exePath, icoDest);

                    System.Threading.Thread.Sleep(500);
                    worker.ReportProgress(100, "Hoàn tất!");
                    e.Result = actualDir;
                } catch (Exception ex) {
                    e.Result = ex;
                }
            };

            worker.ProgressChanged += (s, e) => {
                _progressBar.Value = e.ProgressPercentage;
                _progressStatus.Text = e.UserState as string;
            };

            worker.RunWorkerCompleted += (s, e) => {
                if (e.Result is Exception) {
                    MessageBox.Show("Lỗi cài đặt: " + ((Exception)e.Result).Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    ShowStep2();
                } else {
                    string finalDir = (e.Result as string) ?? targetDir;
                    ShowStep4(finalDir);
                }
            };

            worker.RunWorkerAsync();
        }

        // STEP 4: Completed
        private void ShowStep4(string installDir) {
            _container.Children.Clear();

            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            StackPanel body = new StackPanel { VerticalAlignment = VerticalAlignment.Center };

            Border successBadge = new Border {
                Width = 58,
                Height = 58,
                CornerRadius = new CornerRadius(29),
                Background = new LinearGradientBrush(
                    Color.FromArgb(255, 0, 230, 118),
                    Color.FromArgb(255, 0, 168, 84),
                    45.0),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 16)
            };
            successBadge.Child = new TextBlock {
                Text = "✓",
                FontSize = 34,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(10, 18, 12)),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            body.Children.Add(successBadge);

            body.Children.Add(new TextBlock {
                Text = "Cài đặt CleanUninstaller thành công!",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8)
            });

            body.Children.Add(new TextBlock {
                Text = string.Format("Phần mềm đã được cài đặt vào thư mục:\n{0}", installDir),
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(170, 180, 195)),
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 20)
            });

            _chkLaunchNow = new CheckBox {
                Content = "Khởi chạy CleanUninstaller ngay bây giờ",
                IsChecked = true,
                Foreground = new SolidColorBrush(Color.FromRgb(0, 230, 118)),
                FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            body.Children.Add(_chkLaunchNow);

            Grid.SetRow(body, 0);
            g.Children.Add(body);

            // Finish button
            StackPanel nav = new StackPanel { HorizontalAlignment = HorizontalAlignment.Right };
            Button btnFinish = CreateBtn("Hoàn tất", (s, e) => {
                if (_chkLaunchNow.IsChecked == true) {
                    string exePath = Path.Combine(installDir, "CleanUninstaller.exe");
                    if (File.Exists(exePath)) {
                        Process.Start(exePath);
                    }
                }
                Close();
            }, Color.FromArgb(255, 0, 210, 106), new SolidColorBrush(Color.FromRgb(10, 18, 12)), true);
            btnFinish.Width = 120;
            nav.Children.Add(btnFinish);

            Grid.SetRow(nav, 1);
            g.Children.Add(nav);

            _container.Children.Add(g);
        }

        private void ExtractResource(string resName, string outPath) {
            using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(resName)) {
                if (s == null) throw new Exception("Không tìm thấy tài nguyên nhúng: " + resName);
                using (FileStream fs = new FileStream(outPath, FileMode.Create)) {
                    s.CopyTo(fs);
                }
            }
        }

        private void CreateShortcut(string lnkPath, string targetExe, string iconFile) {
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

        private void RegisterUninstall(string installDir, string exePath, string iconPath) {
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
                            appKey.SetValue("DisplayIcon", iconPath);
                            appKey.SetValue("InstallLocation", installDir);
                            appKey.SetValue("UninstallString", string.Format("\"{0}\"", Path.Combine(installDir, "Uninstall.exe")));
                            appKey.SetValue("EstimatedSize", 350, RegistryValueKind.DWord);
                            appKey.SetValue("NoModify", 1, RegistryValueKind.DWord);
                            appKey.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                        }
                    }
                    baseHive.Close();
                }
            } catch {}
        }

        private TextBlock CreateFeatureItem(string text) {
            return new TextBlock {
                Text = text,
                FontSize = 13,
                Foreground = new SolidColorBrush(Color.FromRgb(220, 230, 245)),
                Margin = new Thickness(0, 3, 0, 3)
            };
        }

        private Button CreateBtn(string text, RoutedEventHandler handler, Color bg, Brush fg, bool isPrimary) {
            Button b = new Button {
                Content = text,
                Height = 36,
                Padding = new Thickness(18, 0, 18, 0),
                Margin = new Thickness(8, 0, 0, 0),
                Background = new SolidColorBrush(bg),
                Foreground = fg,
                FontWeight = isPrimary ? FontWeights.Bold : FontWeights.Normal,
                BorderBrush = isPrimary ? Brushes.Transparent : new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                BorderThickness = isPrimary ? new Thickness(0) : new Thickness(1),
                Cursor = System.Windows.Input.Cursors.Hand
            };
            b.Click += handler;
            return b;
        }
    }
}
