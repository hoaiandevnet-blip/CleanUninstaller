using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CleanUninstaller {
    public class ForceUninstallWindow : Window {
        private List<InstalledApp> _allApps;
        private ComboBox _cmbApps;
        private TextBox _txtPath;
        private TextBox _txtKeywords;
        private CheckBox _chkKillProcs;
        private CheckBox _chkDeleteFolder;
        private CheckBox _chkCleanReg;
        private CheckBox _chkCleanShortcuts;
        private TextBlock _statusBlock;

        public event Action OperationCompleted;

        public ForceUninstallWindow(List<InstalledApp> apps, InstalledApp preSelectedApp = null) {
            _allApps = apps ?? new List<InstalledApp>();

            Title = "Gỡ bỏ cưỡng chế phần mềm cứng đầu - CleanUninstaller Pro";
            Width = 720;
            Height = 550;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = new SolidColorBrush(Color.FromArgb(242, 16, 19, 26));
            Foreground = new SolidColorBrush(Color.FromRgb(240, 240, 240));

            GlassHelper.ApplyModernGlass(this, true);

            BuildUI(preSelectedApp);
        }

        private void BuildUI(InstalledApp preSelectedApp) {
            Grid root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // 1. Header
            Border header = new Border {
                Background = GlassHelper.CreateGlassHeaderBrush(),
                BorderBrush = new LinearGradientBrush(
                    Color.FromArgb(230, 239, 68, 68),
                    Color.FromArgb(60, 245, 158, 11),
                    45.0),
                BorderThickness = new Thickness(0, 0, 0, 2),
                Padding = new Thickness(24, 16, 24, 16)
            };

            StackPanel hStack = new StackPanel();
            hStack.Children.Add(new TextBlock {
                Text = "⚡ Gỡ bỏ cưỡng chế (Force Uninstall)",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(248, 113, 113))
            });
            hStack.Children.Add(new TextBlock {
                Text = "Dành cho phần mềm bị lỗi uninstaller, bị chặn hoặc ứng dụng độc hại không thể gỡ theo cách thông thường.",
                FontSize = 13,
                Foreground = new SolidColorBrush(Color.FromRgb(180, 190, 205)),
                Margin = new Thickness(0, 4, 0, 0)
            });
            header.Child = hStack;
            Grid.SetRow(header, 0);
            root.Children.Add(header);

            // 2. Body
            ScrollViewer scroll = new ScrollViewer {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Padding = new Thickness(24, 16, 24, 16)
            };

            StackPanel form = new StackPanel();

            // Select from installed apps
            form.Children.Add(new TextBlock {
                Text = "1. Chọn phần mềm từ danh sách phát hiện:",
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(220, 230, 245)),
                Margin = new Thickness(0, 0, 0, 6)
            });

            _cmbApps = new ComboBox {
                Height = 36,
                Background = new SolidColorBrush(Color.FromArgb(170, 30, 36, 48)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromArgb(50, 255, 255, 255)),
                Margin = new Thickness(0, 0, 0, 16)
            };
            foreach (var app in _allApps) {
                _cmbApps.Items.Add(app.DisplayName);
            }
            _cmbApps.SelectionChanged += CmbApps_SelectionChanged;
            form.Children.Add(_cmbApps);

            // Or enter / browse path
            form.Children.Add(new TextBlock {
                Text = "2. Hoặc chỉ định Thư mục / Tệp thực thi của phần mềm:",
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(220, 230, 245)),
                Margin = new Thickness(0, 0, 0, 6)
            });

            Grid pathGrid = new Grid();
            pathGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            pathGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            pathGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _txtPath = new TextBox {
                Height = 36,
                Background = new SolidColorBrush(Color.FromArgb(170, 30, 36, 48)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromArgb(50, 255, 255, 255)),
                Padding = new Thickness(10, 7, 10, 7),
                FontSize = 13,
                CaretBrush = Brushes.White
            };
            Grid.SetColumn(_txtPath, 0);
            pathGrid.Children.Add(_txtPath);

            Button btnBrowseFolder = new Button {
                Content = "📁 Duyệt thư mục...",
                Height = 36,
                Margin = new Thickness(8, 0, 0, 0),
                Padding = new Thickness(14, 0, 14, 0),
                Background = new SolidColorBrush(Color.FromArgb(180, 42, 48, 64)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Cursor = System.Windows.Input.Cursors.Hand
            };
            btnBrowseFolder.Click += BtnBrowseFolder_Click;
            Grid.SetColumn(btnBrowseFolder, 1);
            pathGrid.Children.Add(btnBrowseFolder);

            Button btnBrowseFile = new Button {
                Content = "📄 Chọn file .exe...",
                Height = 36,
                Margin = new Thickness(8, 0, 0, 0),
                Padding = new Thickness(14, 0, 14, 0),
                Background = new SolidColorBrush(Color.FromArgb(180, 42, 48, 64)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Cursor = System.Windows.Input.Cursors.Hand
            };
            btnBrowseFile.Click += BtnBrowseFile_Click;
            Grid.SetColumn(btnBrowseFile, 2);
            pathGrid.Children.Add(btnBrowseFile);

            form.Children.Add(pathGrid);

            // Keywords
            form.Children.Add(new TextBlock {
                Text = "3. Tên hoặc Từ khóa nhận diện khóa Registry:",
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(220, 230, 245)),
                Margin = new Thickness(0, 16, 0, 6)
            });

            _txtKeywords = new TextBox {
                Height = 36,
                Background = new SolidColorBrush(Color.FromArgb(170, 30, 36, 48)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromArgb(50, 255, 255, 255)),
                Padding = new Thickness(10, 7, 10, 7),
                FontSize = 13,
                Margin = new Thickness(0, 0, 0, 18),
                CaretBrush = Brushes.White
            };
            form.Children.Add(_txtKeywords);

            // Checkbox options inside Frosted Glass Card
            Border optCard = new Border {
                Background = GlassHelper.CreateGlassCardBrush(),
                BorderBrush = GlassHelper.CreateGlassCardBorderBrush(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(18, 14, 18, 14),
                Margin = new Thickness(0, 0, 0, 16)
            };

            StackPanel optStack = new StackPanel();
            _chkKillProcs = CreateCheck("Buộc dừng (Kill) tất cả tiến trình đang chạy của ứng dụng", true);
            _chkDeleteFolder = CreateCheck("Xóa sạch toàn bộ tệp tin & thư mục cài đặt khỏi ổ cứng", true);
            _chkCleanReg = CreateCheck("Quét và xóa sạch các khóa cấu hình Registry liên quan", true);
            _chkCleanShortcuts = CreateCheck("Xóa phím tắt màn hình (Desktop) và Start Menu", true);

            optStack.Children.Add(_chkKillProcs);
            optStack.Children.Add(_chkDeleteFolder);
            optStack.Children.Add(_chkCleanReg);
            optStack.Children.Add(_chkCleanShortcuts);
            optCard.Child = optStack;
            form.Children.Add(optCard);

            scroll.Content = form;
            Grid.SetRow(scroll, 1);
            root.Children.Add(scroll);

            // 3. Footer
            Border footer = new Border {
                Background = GlassHelper.CreateGlassSidebarBrush(),
                BorderBrush = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)),
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(22, 14, 22, 14)
            };

            Grid fGrid = new Grid();
            fGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            fGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _statusBlock = new TextBlock {
                Text = "Cảnh báo: Hành động gỡ cưỡng chế sẽ xóa vĩnh viễn dữ liệu phần mềm.",
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = new SolidColorBrush(Color.FromRgb(245, 158, 11)),
                FontSize = 12
            };
            Grid.SetColumn(_statusBlock, 0);
            fGrid.Children.Add(_statusBlock);

            StackPanel bStack = new StackPanel { Orientation = Orientation.Horizontal };

            Button btnCancel = new Button {
                Content = "Hủy bỏ",
                Width = 100,
                Height = 36,
                Background = new SolidColorBrush(Color.FromArgb(160, 42, 48, 62)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 10, 0),
                Cursor = System.Windows.Input.Cursors.Hand
            };
            btnCancel.Click += (s, e) => Close();
            bStack.Children.Add(btnCancel);

            Button btnExecute = new Button {
                Content = "⚡ Bắt đầu Gỡ cưỡng chế",
                Width = 200,
                Height = 36,
                Background = GlassHelper.CreateGlassButtonDanger(),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand
            };
            btnExecute.Click += BtnExecute_Click;
            bStack.Children.Add(btnExecute);

            Grid.SetColumn(bStack, 1);
            fGrid.Children.Add(bStack);

            footer.Child = fGrid;
            Grid.SetRow(footer, 2);
            root.Children.Add(footer);

            Content = root;

            if (preSelectedApp != null) {
                _cmbApps.SelectedItem = preSelectedApp.DisplayName;
            }
        }

        private CheckBox CreateCheck(string text, bool check) {
            return new CheckBox {
                Content = text,
                IsChecked = check,
                Foreground = new SolidColorBrush(Color.FromRgb(230, 235, 245)),
                Margin = new Thickness(0, 5, 0, 6),
                FontSize = 13
            };
        }

        private void CmbApps_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            int idx = _cmbApps.SelectedIndex;
            if (idx >= 0 && idx < _allApps.Count) {
                var app = _allApps[idx];
                _txtKeywords.Text = app.DisplayName;
                if (!string.IsNullOrEmpty(app.InstallLocation)) {
                    _txtPath.Text = app.InstallLocation;
                }
            }
        }

        private void BtnBrowseFolder_Click(object sender, RoutedEventArgs e) {
            using (var fbd = new System.Windows.Forms.FolderBrowserDialog()) {
                fbd.Description = "Chọn thư mục cài đặt của phần mềm cần gỡ bỏ:";
                if (fbd.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                    _txtPath.Text = fbd.SelectedPath;
                    if (string.IsNullOrEmpty(_txtKeywords.Text)) {
                        _txtKeywords.Text = Path.GetFileName(fbd.SelectedPath.TrimEnd('\\', '/'));
                    }
                }
            }
        }

        private void BtnBrowseFile_Click(object sender, RoutedEventArgs e) {
            using (var ofd = new System.Windows.Forms.OpenFileDialog()) {
                ofd.Filter = "Tệp thực thi (*.exe)|*.exe|Tất cả tệp (*.*)|*.*";
                ofd.Title = "Chọn file thực thi của phần mềm:";
                if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK) {
                    string dir = Path.GetDirectoryName(ofd.FileName);
                    _txtPath.Text = dir;
                    if (string.IsNullOrEmpty(_txtKeywords.Text)) {
                        _txtKeywords.Text = Path.GetFileName(dir.TrimEnd('\\', '/'));
                    }
                }
            }
        }

        private void BtnExecute_Click(object sender, RoutedEventArgs e) {
            string targetPath = _txtPath.Text.Trim();
            string keyword = _txtKeywords.Text.Trim();

            if (string.IsNullOrEmpty(targetPath) && string.IsNullOrEmpty(keyword)) {
                MessageBox.Show("Vui lòng chọn hoặc nhập đường dẫn thư mục / tên ứng dụng cần gỡ!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                string.Format("Bạn có chắc chắn muốn gỡ bỏ cưỡng chế mục này?\nĐường dẫn: {0}\nTừ khóa: {1}\n\nThao tác này không thể hoàn tác!", targetPath, keyword),
                "Xác nhận Gỡ bỏ cưỡng chế",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            // 1. Kill processes
            if (_chkKillProcs.IsChecked == true && !string.IsNullOrEmpty(targetPath)) {
                UninstallerEngine.ForceKillProcessesInFolder(targetPath);
            }

            // 2. Delete Folder
            if (_chkDeleteFolder.IsChecked == true && !string.IsNullOrEmpty(targetPath) && Directory.Exists(targetPath)) {
                try {
                    ForceDeleteDirectory(targetPath);
                } catch (Exception ex) {
                    MessageBox.Show("Lỗi khi xóa thư mục: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            // 3. Scan & clean leftovers
            if (_chkCleanReg.IsChecked == true || _chkCleanShortcuts.IsChecked == true) {
                InstalledApp dummy = new InstalledApp {
                    DisplayName = keyword,
                    Publisher = "",
                    InstallLocation = targetPath
                };
                LeftoverScanner scanner = new LeftoverScanner();
                var items = scanner.ScanLeftovers(dummy);
                foreach (var item in items) {
                    scanner.CleanItem(item);
                }
            }

            MessageBox.Show("Đã hoàn tất gỡ bỏ cưỡng chế!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

            if (OperationCompleted != null) {
                OperationCompleted();
            }

            Close();
        }

        private static void ForceDeleteDirectory(string path) {
            DirectoryInfo di = new DirectoryInfo(path);
            foreach (var fi in di.GetFiles("*", SearchOption.AllDirectories)) {
                try {
                    fi.Attributes = FileAttributes.Normal;
                    fi.Delete();
                } catch {}
            }
            try {
                di.Delete(true);
            } catch {}
        }
    }
}
