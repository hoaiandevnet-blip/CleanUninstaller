using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CleanUninstaller {
    public class LeftoverWindow : Window {
        private InstalledApp _app;
        private List<LeftoverItem> _leftovers;
        private LeftoverScanner _scanner;
        private ListView _listView;
        private TextBlock _statusText;
        private Button _btnCleanAll;

        public LeftoverWindow(InstalledApp app, List<LeftoverItem> leftovers) {
            _app = app;
            _leftovers = leftovers ?? new List<LeftoverItem>();
            _scanner = new LeftoverScanner();

            Title = "Quét tàn dư hệ thống - CleanUninstaller Pro";
            Width = 820;
            Height = 560;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = new SolidColorBrush(Color.FromArgb(242, 16, 19, 26));
            Foreground = new SolidColorBrush(Color.FromRgb(240, 240, 240));

            GlassHelper.ApplyModernGlass(this, true);

            BuildUI();
        }

        private void BuildUI() {
            Grid root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // 1. Header with Glass Gradient
            Border headerBorder = new Border {
                Background = GlassHelper.CreateGlassHeaderBrush(),
                BorderBrush = new LinearGradientBrush(
                    Color.FromArgb(200, 0, 230, 118),
                    Color.FromArgb(40, 0, 180, 216),
                    45.0),
                BorderThickness = new Thickness(0, 0, 0, 2),
                Padding = new Thickness(22, 16, 22, 16)
            };

            StackPanel headerStack = new StackPanel();

            TextBlock titleBlock = new TextBlock {
                Text = "🧹 Kết quả quét tàn dư chuyên sâu (Deep Clean)",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(0, 240, 120))
            };
            headerStack.Children.Add(titleBlock);

            string appDisplay = _app != null ? _app.DisplayName : "Phần mềm";
            TextBlock subBlock = new TextBlock {
                Text = string.Format("Phát hiện {0} tàn dư (Registry, Thư mục rác, Phím tắt) sau khi gỡ: {1}", _leftovers.Count, appDisplay),
                FontSize = 13,
                Foreground = new SolidColorBrush(Color.FromRgb(180, 190, 205)),
                Margin = new Thickness(0, 4, 0, 10)
            };
            headerStack.Children.Add(subBlock);

            // Select all / deselect all buttons
            StackPanel selBar = new StackPanel { Orientation = Orientation.Horizontal };
            Button btnSelectAll = CreateGlassButton("✓ Chọn tất cả", (s, e) => ToggleAll(true));
            Button btnDeselectAll = CreateGlassButton("✗ Bỏ chọn", (s, e) => ToggleAll(false));
            selBar.Children.Add(btnSelectAll);
            selBar.Children.Add(btnDeselectAll);
            headerStack.Children.Add(selBar);

            headerBorder.Child = headerStack;
            Grid.SetRow(headerBorder, 0);
            root.Children.Add(headerBorder);

            // 2. Center Frosted Glass Card
            Border card = new Border {
                Background = GlassHelper.CreateGlassCardBrush(),
                BorderBrush = GlassHelper.CreateGlassCardBorderBrush(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Margin = new Thickness(16, 12, 16, 12),
                Padding = new Thickness(2)
            };

            _listView = new ListView {
                Background = Brushes.Transparent,
                Foreground = new SolidColorBrush(Color.FromRgb(240, 240, 240)),
                BorderThickness = new Thickness(0),
                Margin = new Thickness(4)
            };

            GridView gridView = new GridView();

            // Column: Checkbox
            GridViewColumn colCheck = new GridViewColumn { Header = "Chọn", Width = 50 };
            FrameworkElementFactory checkFactory = new FrameworkElementFactory(typeof(CheckBox));
            checkFactory.SetBinding(CheckBox.IsCheckedProperty, new System.Windows.Data.Binding("IsChecked"));
            checkFactory.SetValue(CheckBox.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            colCheck.CellTemplate = new DataTemplate { VisualTree = checkFactory };
            gridView.Columns.Add(colCheck);

            // Column: Type
            GridViewColumn colType = new GridViewColumn { Header = "Loại tàn dư", Width = 150 };
            FrameworkElementFactory typeFactory = new FrameworkElementFactory(typeof(TextBlock));
            typeFactory.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding("TypeName"));
            typeFactory.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush(Color.FromRgb(0, 230, 118)));
            typeFactory.SetValue(TextBlock.FontWeightProperty, FontWeights.SemiBold);
            colType.CellTemplate = new DataTemplate { VisualTree = typeFactory };
            gridView.Columns.Add(colType);

            // Column: Path / Details
            GridViewColumn colPath = new GridViewColumn { Header = "Đường dẫn chi tiết", Width = 440 };
            FrameworkElementFactory pathFactory = new FrameworkElementFactory(typeof(TextBlock));
            pathFactory.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding("Path"));
            pathFactory.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush(Color.FromRgb(230, 235, 245)));
            pathFactory.SetValue(TextBlock.ToolTipProperty, new System.Windows.Data.Binding("Path"));
            colPath.CellTemplate = new DataTemplate { VisualTree = pathFactory };
            gridView.Columns.Add(colPath);

            // Column: Size / Type
            GridViewColumn colSize = new GridViewColumn { Header = "Kích thước", Width = 110 };
            FrameworkElementFactory sizeFactory = new FrameworkElementFactory(typeof(TextBlock));
            sizeFactory.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding("DisplaySize"));
            sizeFactory.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush(Color.FromRgb(160, 175, 190)));
            colSize.CellTemplate = new DataTemplate { VisualTree = sizeFactory };
            gridView.Columns.Add(colSize);

            _listView.View = gridView;
            _listView.ItemsSource = _leftovers;

            card.Child = _listView;
            Grid.SetRow(card, 1);
            root.Children.Add(card);

            // 3. Footer
            Border footerBorder = new Border {
                Background = GlassHelper.CreateGlassSidebarBrush(),
                BorderBrush = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)),
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(22, 14, 22, 14)
            };

            Grid footerGrid = new Grid();
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _statusText = new TextBlock {
                Text = _leftovers.Count > 0 ? "Khuyến nghị: Nhấn 'Dọn sạch tàn dư' để làm sạch hoàn toàn hệ thống." : "Không phát hiện tàn dư nào.",
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = new SolidColorBrush(Color.FromRgb(170, 180, 195)),
                FontSize = 13
            };
            Grid.SetColumn(_statusText, 0);
            footerGrid.Children.Add(_statusText);

            StackPanel btnPanel = new StackPanel { Orientation = Orientation.Horizontal };

            Button btnClose = new Button {
                Content = "Bỏ qua & Đóng",
                Width = 120,
                Height = 36,
                Background = new SolidColorBrush(Color.FromArgb(160, 42, 48, 62)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 10, 0),
                Cursor = System.Windows.Input.Cursors.Hand
            };
            btnClose.Click += (s, e) => Close();
            btnPanel.Children.Add(btnClose);

            _btnCleanAll = new Button {
                Content = "🧹 Dọn sạch tàn dư đã chọn",
                Width = 210,
                Height = 36,
                Background = GlassHelper.CreateGlassButtonPrimary(),
                Foreground = new SolidColorBrush(Color.FromRgb(10, 18, 12)),
                FontWeight = FontWeights.Bold,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand,
                IsEnabled = _leftovers.Count > 0
            };
            _btnCleanAll.Click += BtnCleanAll_Click;
            btnPanel.Children.Add(_btnCleanAll);

            Grid.SetColumn(btnPanel, 1);
            footerGrid.Children.Add(btnPanel);

            footerBorder.Child = footerGrid;
            Grid.SetRow(footerBorder, 2);
            root.Children.Add(footerBorder);

            Content = root;
        }

        private void ToggleAll(bool check) {
            foreach (var item in _leftovers) {
                item.IsChecked = check;
            }
        }

        private void BtnCleanAll_Click(object sender, RoutedEventArgs e) {
            int cleanedCount = 0;
            int totalChecked = 0;

            foreach (var item in _leftovers) {
                if (item.IsChecked) {
                    totalChecked++;
                    if (_scanner.CleanItem(item)) {
                        cleanedCount++;
                    }
                }
            }

            _statusText.Text = string.Format("✓ Đã dọn sạch hoàn tất {0}/{1} mục tàn dư!", cleanedCount, totalChecked);
            _statusText.Foreground = new SolidColorBrush(Color.FromRgb(0, 240, 120));
            _btnCleanAll.IsEnabled = false;

            MessageBox.Show(
                string.Format("Đã dọn sạch hoàn tất {0} mục tàn dư của ứng dụng!\nHệ thống của bạn đã được tối ưu và làm sạch hoàn toàn.", cleanedCount),
                "CleanUninstaller - Dọn dẹp thành công",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            Close();
        }

        private Button CreateGlassButton(string text, RoutedEventHandler handler) {
            Button b = new Button {
                Content = text,
                Background = new SolidColorBrush(Color.FromArgb(160, 36, 42, 54)),
                Foreground = new SolidColorBrush(Color.FromRgb(210, 220, 235)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(35, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12, 5, 12, 5),
                Margin = new Thickness(0, 0, 8, 0),
                FontSize = 12,
                Cursor = System.Windows.Input.Cursors.Hand
            };
            b.Click += handler;
            return b;
        }
    }
}
