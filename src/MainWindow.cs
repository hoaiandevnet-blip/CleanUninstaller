using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace CleanUninstaller {
    public class MainWindow : Window {
        private AppScanner _appScanner;
        private StartupScanner _startupScanner;
        private List<InstalledApp> _allApps;
        private List<InstalledApp> _displayApps;
        private List<StartupItem> _startupItems;
        private string _currentTab = "all";
        private string _searchText = "";

        // UI Controls
        private ListView _appListView;
        private ListView _startupListView;
        private Grid _aboutView;
        private TextBox _searchBox;
        private Border _searchBorder;
        private TextBlock _statusSummary;
        private TextBlock _statusRight;
        private Button _btnBatchUninstall;
        private Button _btnTabAll;
        private Button _btnTabRecent;
        private Button _btnTabLarge;
        private Button _btnTabWindows;
        private Button _btnTabStartup;
        private Button _btnTabAbout;

        public MainWindow() {
            _appScanner = new AppScanner();
            _startupScanner = new StartupScanner();
            _allApps = new List<InstalledApp>();
            _displayApps = new List<InstalledApp>();
            _startupItems = new List<StartupItem>();

            Title = "CleanUninstaller Pro - Gỡ bỏ ứng dụng sạch & Không quảng cáo";
            Width = 1200;
            Height = 760;
            MinWidth = 960;
            MinHeight = 640;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            // Translucent glass dark background
            Background = new SolidColorBrush(Color.FromArgb(242, 14, 16, 22));
            Foreground = new SolidColorBrush(Color.FromRgb(240, 240, 240));

            // Apply Windows 11/10 DWM Acrylic & Mica + Immersive Dark Mode
            GlassHelper.ApplyModernGlass(this, true);

            try {
                string icoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app.ico");
                if (File.Exists(icoPath)) {
                    Icon = new BitmapImage(new Uri(icoPath, UriKind.Absolute));
                }
            } catch {}

            BuildUI();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e) {
            RefreshData();
        }

        private void BuildUI() {
            Grid rootGrid = new Grid();
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // 1. TOP HEADER & TOOLBAR
            rootGrid.Children.Add(BuildHeaderBar());

            // 2. MAIN WORKSPACE (SIDEBAR + CONTENT)
            Grid mainArea = new Grid();
            mainArea.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(250) });
            mainArea.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            mainArea.Children.Add(BuildSidebar());
            mainArea.Children.Add(BuildContentArea());

            Grid.SetRow(mainArea, 1);
            rootGrid.Children.Add(mainArea);

            // 3. STATUS BAR
            rootGrid.Children.Add(BuildStatusBar());

            Content = rootGrid;
        }

        private UIElement BuildHeaderBar() {
            Border header = new Border {
                Background = GlassHelper.CreateGlassHeaderBrush(),
                BorderBrush = new SolidColorBrush(Color.FromArgb(35, 255, 255, 255)),
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(22, 14, 22, 14)
            };

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Logo & Title
            StackPanel logoStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            // Modern Glass Logo Squircle Badge with Glow
            Border logoBadge = new Border {
                Width = 42,
                Height = 42,
                CornerRadius = new CornerRadius(12),
                Background = new LinearGradientBrush(
                    Color.FromArgb(255, 20, 26, 36),
                    Color.FromArgb(255, 10, 14, 18),
                    45.0),
                BorderBrush = new LinearGradientBrush(
                    Color.FromArgb(255, 0, 240, 120),
                    Color.FromArgb(200, 0, 180, 216),
                    45.0),
                BorderThickness = new Thickness(1.8),
                Margin = new Thickness(0, 0, 14, 0)
            };

            Grid badgeGrid = new Grid();
            TextBlock logoText = new TextBlock {
                Text = "U",
                FontSize = 24,
                FontWeight = FontWeights.ExtraBold,
                Foreground = new LinearGradientBrush(
                    Color.FromArgb(255, 255, 255, 255),
                    Color.FromArgb(255, 0, 230, 118),
                    90.0),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            badgeGrid.Children.Add(logoText);

            // Small sparkling green dot
            Border dot = new Border {
                Width = 8,
                Height = 8,
                CornerRadius = new CornerRadius(4),
                Background = new SolidColorBrush(Color.FromRgb(0, 240, 120)),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 5, 5, 0)
            };
            badgeGrid.Children.Add(dot);

            logoBadge.Child = badgeGrid;
            logoStack.Children.Add(logoBadge);

            StackPanel titleTextStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            TextBlock titleTxt = new TextBlock {
                Text = "CleanUninstaller Pro",
                FontSize = 19,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White
            };
            TextBlock subTxt = new TextBlock {
                Text = "Trình gỡ cài đặt sạch & Dọn tận gốc • 100% Không quảng cáo",
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(0, 230, 118))
            };
            titleTextStack.Children.Add(titleTxt);
            titleTextStack.Children.Add(subTxt);
            logoStack.Children.Add(titleTextStack);

            Grid.SetColumn(logoStack, 0);
            g.Children.Add(logoStack);

            // Glass Search Box in Middle
            _searchBorder = new Border {
                Background = GlassHelper.CreateGlassSearchBarBrush(),
                BorderBrush = new SolidColorBrush(Color.FromArgb(50, 255, 255, 255)),
                BorderThickness = new Thickness(1.2),
                CornerRadius = new CornerRadius(18),
                Height = 38,
                MaxWidth = 440,
                Margin = new Thickness(36, 0, 36, 0),
                VerticalAlignment = VerticalAlignment.Center
            };

            Grid searchGrid = new Grid();
            searchGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            searchGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            TextBlock searchIcon = new TextBlock {
                Text = "🔍",
                FontSize = 13,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(14, 0, 8, 0),
                Foreground = new SolidColorBrush(Color.FromRgb(140, 150, 170))
            };
            Grid.SetColumn(searchIcon, 0);
            searchGrid.Children.Add(searchIcon);

            _searchBox = new TextBox {
                Background = Brushes.Transparent,
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                VerticalAlignment = VerticalAlignment.Center,
                FontSize = 13,
                CaretBrush = new SolidColorBrush(Color.FromRgb(0, 230, 118))
            };
            _searchBox.GotFocus += (s, e) => {
                _searchBorder.BorderBrush = new SolidColorBrush(Color.FromArgb(200, 0, 230, 118));
                _searchBorder.Background = new SolidColorBrush(Color.FromArgb(210, 26, 32, 44));
            };
            _searchBox.LostFocus += (s, e) => {
                _searchBorder.BorderBrush = new SolidColorBrush(Color.FromArgb(50, 255, 255, 255));
                _searchBorder.Background = GlassHelper.CreateGlassSearchBarBrush();
            };
            _searchBox.TextChanged += (s, e) => {
                _searchText = _searchBox.Text.Trim();
                ApplyFilter();
            };
            Grid.SetColumn(_searchBox, 1);
            searchGrid.Children.Add(_searchBox);

            _searchBorder.Child = searchGrid;
            Grid.SetColumn(_searchBorder, 1);
            g.Children.Add(_searchBorder);

            // Action Toolbar on Right
            StackPanel rightActions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            Button btnRefresh = CreateGlassPillButton("🔄 Làm mới", (s, e) => RefreshData(), Color.FromArgb(160, 40, 46, 60), Brushes.White);
            rightActions.Children.Add(btnRefresh);

            _btnBatchUninstall = CreateGlassPillButton("🗑️ Gỡ hàng loạt (0)", BtnBatchUninstall_Click, Color.FromArgb(120, 30, 36, 48), new SolidColorBrush(Color.FromRgb(180, 185, 195)));
            _btnBatchUninstall.IsEnabled = false;
            rightActions.Children.Add(_btnBatchUninstall);

            Button btnForceUninstall = CreateDangerGlassButton("⚡ Gỡ cưỡng chế", BtnForceUninstall_Click);
            rightActions.Children.Add(btnForceUninstall);

            Grid.SetColumn(rightActions, 2);
            g.Children.Add(rightActions);

            header.Child = g;
            Grid.SetRow(header, 0);
            return header;
        }

        private UIElement BuildSidebar() {
            Border sideBorder = new Border {
                Background = GlassHelper.CreateGlassSidebarBrush(),
                BorderBrush = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)),
                BorderThickness = new Thickness(0, 0, 1, 0),
                Padding = new Thickness(14, 18, 14, 18)
            };

            StackPanel stack = new StackPanel();

            TextBlock catLabel = new TextBlock {
                Text = "DANH MỤC PHẦN MỀM",
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(130, 140, 160)),
                Margin = new Thickness(12, 0, 0, 10)
            };
            stack.Children.Add(catLabel);

            _btnTabAll = CreateGlassNavButton("📦 Tất cả chương trình", "all");
            _btnTabRecent = CreateGlassNavButton("🕒 Cài đặt gần đây", "recent");
            _btnTabLarge = CreateGlassNavButton("💾 Dung lượng lớn (>500MB)", "large");
            _btnTabWindows = CreateGlassNavButton("🪟 Ứng dụng Windows Store", "windows");

            stack.Children.Add(_btnTabAll);
            stack.Children.Add(_btnTabRecent);
            stack.Children.Add(_btnTabLarge);
            stack.Children.Add(_btnTabWindows);

            // Tools separator
            TextBlock toolLabel = new TextBlock {
                Text = "HỆ THỐNG & CÔNG CỤ",
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(130, 140, 160)),
                Margin = new Thickness(12, 22, 0, 10)
            };
            stack.Children.Add(toolLabel);

            _btnTabStartup = CreateGlassNavButton("🚀 Khởi động cùng Windows", "startup");
            _btnTabAbout = CreateGlassNavButton("ℹ️ Giới thiệu & Cam kết sạch", "about");

            stack.Children.Add(_btnTabStartup);
            stack.Children.Add(_btnTabAbout);

            // Clean badge glass card at bottom of sidebar
            Border adFreeBadge = new Border {
                Background = new LinearGradientBrush(
                    Color.FromArgb(170, 20, 28, 25),
                    Color.FromArgb(190, 12, 18, 16),
                    45.0),
                BorderBrush = new LinearGradientBrush(
                    Color.FromArgb(180, 0, 230, 118),
                    Color.FromArgb(60, 0, 180, 216),
                    45.0),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(14),
                Margin = new Thickness(0, 36, 0, 0)
            };
            StackPanel adFreeStack = new StackPanel();
            adFreeStack.Children.Add(new TextBlock {
                Text = "🛡️ 100% AD-FREE",
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(0, 240, 120))
            });
            adFreeStack.Children.Add(new TextBlock {
                Text = "Không quảng cáo, không pop-up, không cài phần mềm rác theo sau.",
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap,
                Foreground = new SolidColorBrush(Color.FromRgb(170, 185, 195)),
                Margin = new Thickness(0, 4, 0, 0)
            });
            adFreeBadge.Child = adFreeStack;
            stack.Children.Add(adFreeBadge);

            sideBorder.Child = stack;
            Grid.SetColumn(sideBorder, 0);
            return sideBorder;
        }

        private UIElement BuildContentArea() {
            Grid contentGrid = new Grid {
                Margin = new Thickness(16, 14, 16, 14)
            };

            // Outer Floating Frosted Glass Card Container
            Border cardContainer = new Border {
                Background = GlassHelper.CreateGlassCardBrush(),
                BorderBrush = GlassHelper.CreateGlassCardBorderBrush(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(2)
            };

            Grid innerGrid = new Grid();

            // 1. Apps List View
            _appListView = new ListView {
                Background = Brushes.Transparent,
                Foreground = new SolidColorBrush(Color.FromRgb(240, 240, 240)),
                BorderThickness = new Thickness(0),
                Margin = new Thickness(8)
            };

            GridView gv = new GridView();

            // Checkbox column
            GridViewColumn colCheck = new GridViewColumn { Width = 45 };
            CheckBox headerCheck = new CheckBox { Margin = new Thickness(4, 0, 0, 0) };
            headerCheck.Click += (s, e) => ToggleSelectAll(headerCheck.IsChecked == true);
            colCheck.Header = headerCheck;

            FrameworkElementFactory checkFac = new FrameworkElementFactory(typeof(CheckBox));
            checkFac.SetBinding(CheckBox.IsCheckedProperty, new Binding("IsChecked"));
            checkFac.SetValue(CheckBox.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            checkFac.AddHandler(CheckBox.ClickEvent, new RoutedEventHandler((s, e) => UpdateSelectedCount()));
            colCheck.CellTemplate = new DataTemplate { VisualTree = checkFac };
            gv.Columns.Add(colCheck);

            // App Name & Icon
            GridViewColumn colName = new GridViewColumn { Header = "Tên phần mềm", Width = 340 };
            FrameworkElementFactory nameStack = new FrameworkElementFactory(typeof(StackPanel));
            nameStack.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);

            FrameworkElementFactory iconImg = new FrameworkElementFactory(typeof(Image));
            iconImg.SetValue(Image.WidthProperty, 26.0);
            iconImg.SetValue(Image.HeightProperty, 26.0);
            iconImg.SetValue(Image.MarginProperty, new Thickness(0, 0, 10, 0));
            iconImg.SetBinding(Image.SourceProperty, new Binding("IconSource"));
            nameStack.AppendChild(iconImg);

            FrameworkElementFactory textStack = new FrameworkElementFactory(typeof(StackPanel));
            FrameworkElementFactory nameTxt = new FrameworkElementFactory(typeof(TextBlock));
            nameTxt.SetBinding(TextBlock.TextProperty, new Binding("DisplayName"));
            nameTxt.SetValue(TextBlock.FontWeightProperty, FontWeights.SemiBold);
            nameTxt.SetValue(TextBlock.ForegroundProperty, Brushes.White);
            nameTxt.SetValue(TextBlock.FontSizeProperty, 13.0);
            textStack.AppendChild(nameTxt);

            FrameworkElementFactory locTxt = new FrameworkElementFactory(typeof(TextBlock));
            locTxt.SetBinding(TextBlock.TextProperty, new Binding("InstallLocation"));
            locTxt.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush(Color.FromRgb(140, 150, 170)));
            locTxt.SetValue(TextBlock.FontSizeProperty, 11.0);
            textStack.AppendChild(locTxt);

            nameStack.AppendChild(textStack);
            colName.CellTemplate = new DataTemplate { VisualTree = nameStack };
            gv.Columns.Add(colName);

            // Publisher
            GridViewColumn colPub = new GridViewColumn { Header = "Nhà phát triển", Width = 180 };
            FrameworkElementFactory pubTxt = new FrameworkElementFactory(typeof(TextBlock));
            pubTxt.SetBinding(TextBlock.TextProperty, new Binding("Publisher"));
            pubTxt.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush(Color.FromRgb(180, 190, 205)));
            colPub.CellTemplate = new DataTemplate { VisualTree = pubTxt };
            gv.Columns.Add(colPub);

            // Install Date
            GridViewColumn colDate = new GridViewColumn { Header = "Ngày cài đặt", Width = 110 };
            FrameworkElementFactory dateTxt = new FrameworkElementFactory(typeof(TextBlock));
            dateTxt.SetBinding(TextBlock.TextProperty, new Binding("InstallDate"));
            dateTxt.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush(Color.FromRgb(160, 170, 185)));
            colDate.CellTemplate = new DataTemplate { VisualTree = dateTxt };
            gv.Columns.Add(colDate);

            // Size (Glass Pill Badge)
            GridViewColumn colSize = new GridViewColumn { Header = "Dung lượng", Width = 115 };
            FrameworkElementFactory sizeBorder = new FrameworkElementFactory(typeof(Border));
            sizeBorder.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(50, 0, 230, 118)));
            sizeBorder.SetValue(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(90, 0, 230, 118)));
            sizeBorder.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            sizeBorder.SetValue(Border.CornerRadiusProperty, new CornerRadius(12));
            sizeBorder.SetValue(Border.PaddingProperty, new Thickness(10, 2, 10, 2));

            FrameworkElementFactory sizeTxt = new FrameworkElementFactory(typeof(TextBlock));
            sizeTxt.SetBinding(TextBlock.TextProperty, new Binding("DisplaySize"));
            sizeTxt.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush(Color.FromRgb(0, 240, 120)));
            sizeTxt.SetValue(TextBlock.FontWeightProperty, FontWeights.Bold);
            sizeTxt.SetValue(TextBlock.FontSizeProperty, 11.5);
            sizeTxt.SetValue(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            sizeBorder.AppendChild(sizeTxt);
            colSize.CellTemplate = new DataTemplate { VisualTree = sizeBorder };
            gv.Columns.Add(colSize);

            // Version
            GridViewColumn colVer = new GridViewColumn { Header = "Phiên bản", Width = 110 };
            FrameworkElementFactory verTxt = new FrameworkElementFactory(typeof(TextBlock));
            verTxt.SetBinding(TextBlock.TextProperty, new Binding("DisplayVersion"));
            verTxt.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush(Color.FromRgb(150, 160, 175)));
            colVer.CellTemplate = new DataTemplate { VisualTree = verTxt };
            gv.Columns.Add(colVer);

            // Actions Column
            GridViewColumn colAct = new GridViewColumn { Header = "Thao tác", Width = 180 };
            FrameworkElementFactory actStack = new FrameworkElementFactory(typeof(StackPanel));
            actStack.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);

            FrameworkElementFactory btnUninst = new FrameworkElementFactory(typeof(Button));
            btnUninst.SetValue(Button.ContentProperty, "Gỡ bỏ");
            btnUninst.SetValue(Button.HeightProperty, 26.0);
            btnUninst.SetValue(Button.PaddingProperty, new Thickness(12, 0, 12, 0));
            btnUninst.SetValue(Button.MarginProperty, new Thickness(0, 0, 6, 0));
            btnUninst.SetValue(Button.BackgroundProperty, new SolidColorBrush(Color.FromArgb(160, 42, 48, 62)));
            btnUninst.SetValue(Button.ForegroundProperty, Brushes.White);
            btnUninst.SetValue(Button.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)));
            btnUninst.SetValue(Button.BorderThicknessProperty, new Thickness(1));
            btnUninst.SetValue(Button.CursorProperty, Cursors.Hand);
            btnUninst.AddHandler(Button.ClickEvent, new RoutedEventHandler(BtnItemUninstall_Click));
            actStack.AppendChild(btnUninst);

            FrameworkElementFactory btnClean = new FrameworkElementFactory(typeof(Button));
            btnClean.SetValue(Button.ContentProperty, "🧹 Gỡ sạch");
            btnClean.SetValue(Button.HeightProperty, 26.0);
            btnClean.SetValue(Button.PaddingProperty, new Thickness(10, 0, 10, 0));
            btnClean.SetValue(Button.BackgroundProperty, GlassHelper.CreateGlassButtonPrimary());
            btnClean.SetValue(Button.ForegroundProperty, new SolidColorBrush(Color.FromRgb(10, 18, 12)));
            btnClean.SetValue(Button.FontWeightProperty, FontWeights.Bold);
            btnClean.SetValue(Button.BorderThicknessProperty, new Thickness(0));
            btnClean.SetValue(Button.CursorProperty, Cursors.Hand);
            btnClean.AddHandler(Button.ClickEvent, new RoutedEventHandler(BtnItemDeepClean_Click));
            actStack.AppendChild(btnClean);

            colAct.CellTemplate = new DataTemplate { VisualTree = actStack };
            gv.Columns.Add(colAct);

            _appListView.View = gv;
            _appListView.ContextMenu = BuildContextMenu();

            innerGrid.Children.Add(_appListView);

            // 2. Startup ListView
            _startupListView = BuildStartupListView();
            _startupListView.Visibility = Visibility.Collapsed;
            innerGrid.Children.Add(_startupListView);

            // 3. About View
            _aboutView = BuildAboutView();
            _aboutView.Visibility = Visibility.Collapsed;
            innerGrid.Children.Add(_aboutView);

            cardContainer.Child = innerGrid;
            contentGrid.Children.Add(cardContainer);

            Grid.SetColumn(contentGrid, 1);
            return contentGrid;
        }

        private ContextMenu BuildContextMenu() {
            ContextMenu cm = new ContextMenu {
                Background = new SolidColorBrush(Color.FromArgb(245, 24, 28, 38)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)),
                BorderThickness = new Thickness(1)
            };

            MenuItem miUninst = new MenuItem { Header = "🗑️ Gỡ cài đặt tiêu chuẩn" };
            miUninst.Click += (s, e) => {
                var app = _appListView.SelectedItem as InstalledApp;
                if (app != null) PerformUninstall(app, false);
            };
            cm.Items.Add(miUninst);

            MenuItem miDeep = new MenuItem { Header = "🧹 Gỡ tận gốc & Quét tàn dư" };
            miDeep.Click += (s, e) => {
                var app = _appListView.SelectedItem as InstalledApp;
                if (app != null) PerformUninstall(app, true);
            };
            cm.Items.Add(miDeep);

            MenuItem miForce = new MenuItem { Header = "⚡ Gỡ bỏ cưỡng chế (Force Uninstall)" };
            miForce.Click += (s, e) => {
                var app = _appListView.SelectedItem as InstalledApp;
                if (app != null) {
                    ForceUninstallWindow w = new ForceUninstallWindow(_allApps, app);
                    w.OperationCompleted += RefreshData;
                    w.ShowDialog();
                }
            };
            cm.Items.Add(miForce);

            cm.Items.Add(new Separator());

            MenuItem miOpenLoc = new MenuItem { Header = "📂 Mở thư mục cài đặt" };
            miOpenLoc.Click += (s, e) => {
                var app = _appListView.SelectedItem as InstalledApp;
                if (app != null && !string.IsNullOrEmpty(app.InstallLocation) && Directory.Exists(app.InstallLocation)) {
                    Process.Start("explorer.exe", app.InstallLocation);
                } else {
                    MessageBox.Show("Thư mục cài đặt không tồn tại hoặc không xác định được.", "Thông báo");
                }
            };
            cm.Items.Add(miOpenLoc);

            MenuItem miSearch = new MenuItem { Header = "🌐 Tìm kiếm trên Google" };
            miSearch.Click += (s, e) => {
                var app = _appListView.SelectedItem as InstalledApp;
                if (app != null) {
                    Process.Start(string.Format("https://www.google.com/search?q={0}", Uri.EscapeDataString(app.DisplayName)));
                }
            };
            cm.Items.Add(miSearch);

            return cm;
        }

        private ListView BuildStartupListView() {
            ListView lv = new ListView {
                Background = Brushes.Transparent,
                Foreground = new SolidColorBrush(Color.FromRgb(240, 240, 240)),
                BorderThickness = new Thickness(0),
                Margin = new Thickness(8)
            };

            GridView gv = new GridView();

            GridViewColumn colName = new GridViewColumn { Header = "Tên chương trình khởi động", Width = 300 };
            FrameworkElementFactory nameStack = new FrameworkElementFactory(typeof(StackPanel));
            nameStack.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);

            FrameworkElementFactory iconImg = new FrameworkElementFactory(typeof(Image));
            iconImg.SetValue(Image.WidthProperty, 24.0);
            iconImg.SetValue(Image.HeightProperty, 24.0);
            iconImg.SetValue(Image.MarginProperty, new Thickness(0, 0, 10, 0));
            iconImg.SetBinding(Image.SourceProperty, new Binding("IconSource"));
            nameStack.AppendChild(iconImg);

            FrameworkElementFactory nameTxt = new FrameworkElementFactory(typeof(TextBlock));
            nameTxt.SetBinding(TextBlock.TextProperty, new Binding("Name"));
            nameTxt.SetValue(TextBlock.FontWeightProperty, FontWeights.SemiBold);
            nameTxt.SetValue(TextBlock.ForegroundProperty, Brushes.White);
            nameTxt.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            nameStack.AppendChild(nameTxt);
            colName.CellTemplate = new DataTemplate { VisualTree = nameStack };
            gv.Columns.Add(colName);

            GridViewColumn colLoc = new GridViewColumn { Header = "Vị trí khởi động", Width = 220 };
            FrameworkElementFactory locTxt = new FrameworkElementFactory(typeof(TextBlock));
            locTxt.SetBinding(TextBlock.TextProperty, new Binding("Location"));
            locTxt.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush(Color.FromRgb(0, 230, 118)));
            colLoc.CellTemplate = new DataTemplate { VisualTree = locTxt };
            gv.Columns.Add(colLoc);

            GridViewColumn colCmd = new GridViewColumn { Header = "Lệnh / Đường dẫn thực thi", Width = 360 };
            FrameworkElementFactory cmdTxt = new FrameworkElementFactory(typeof(TextBlock));
            cmdTxt.SetBinding(TextBlock.TextProperty, new Binding("Command"));
            cmdTxt.SetValue(TextBlock.ForegroundProperty, new SolidColorBrush(Color.FromRgb(170, 180, 195)));
            colCmd.CellTemplate = new DataTemplate { VisualTree = cmdTxt };
            gv.Columns.Add(colCmd);

            GridViewColumn colAct = new GridViewColumn { Header = "Thao tác", Width = 130 };
            FrameworkElementFactory btnDel = new FrameworkElementFactory(typeof(Button));
            btnDel.SetValue(Button.ContentProperty, "🗑️ Xóa");
            btnDel.SetValue(Button.HeightProperty, 26.0);
            btnDel.SetValue(Button.PaddingProperty, new Thickness(12, 0, 12, 0));
            btnDel.SetValue(Button.BackgroundProperty, GlassHelper.CreateGlassButtonDanger());
            btnDel.SetValue(Button.ForegroundProperty, Brushes.White);
            btnDel.SetValue(Button.FontWeightProperty, FontWeights.SemiBold);
            btnDel.SetValue(Button.BorderThicknessProperty, new Thickness(0));
            btnDel.SetValue(Button.CursorProperty, Cursors.Hand);
            btnDel.AddHandler(Button.ClickEvent, new RoutedEventHandler(BtnDeleteStartup_Click));
            colAct.CellTemplate = new DataTemplate { VisualTree = btnDel };
            gv.Columns.Add(colAct);

            lv.View = gv;
            return lv;
        }

        private Grid BuildAboutView() {
            Grid g = new Grid { Margin = new Thickness(24) };

            Border card = new Border {
                Background = new LinearGradientBrush(
                    Color.FromArgb(210, 22, 28, 38),
                    Color.FromArgb(230, 14, 18, 24),
                    45.0),
                BorderBrush = new LinearGradientBrush(
                    Color.FromArgb(200, 0, 230, 118),
                    Color.FromArgb(60, 0, 180, 216),
                    45.0),
                BorderThickness = new Thickness(1.5),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(32)
            };

            StackPanel sp = new StackPanel();

            sp.Children.Add(new TextBlock {
                Text = "CleanUninstaller Pro",
                FontSize = 26,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(0, 240, 120))
            });

            sp.Children.Add(new TextBlock {
                Text = "Phiên bản: 1.0.0 Glass Edition - Thay thế hoàn hảo cho IObit Uninstaller",
                FontSize = 14,
                Foreground = new SolidColorBrush(Color.FromRgb(200, 210, 225)),
                Margin = new Thickness(0, 4, 0, 22)
            });

            TextBlock desc = new TextBlock {
                Text = "Ứng dụng này được phát triển đặc biệt để loại bỏ toàn bộ vấn đề khó chịu nhất của các phần mềm gỡ cài đặt thương mại:\n\n" +
                       "✓ 100% Hoàn toàn miễn phí, không bao giờ thu phí bản quyền.\n" +
                       "✓ Tuyệt đối KHÔNG QUẢNG CÁO, không pop-up, không mời chào nâng cấp VIP.\n" +
                       "✓ Không chạy ngầm dịch vụ quảng cáo hay tiêu tốn RAM, CPU của máy tính.\n" +
                       "✓ Giao diện Glassmorphism & Fluent Acrylic hiện đại, sang trọng, bóng bẩy.\n" +
                       "✓ Thuật toán Deep Clean: Quét sạch toàn bộ tàn dư Registry, tệp rác trong AppData, ProgramData, Program Files sau khi gỡ.\n" +
                       "✓ Gỡ bỏ cưỡng chế (Force Uninstall): Tiêu diệt triệt để các phần mềm cứng đầu bị lỗi hoặc nhiễm mã độc.\n" +
                       "✓ Hỗ trợ gỡ ứng dụng Windows Store (UWP) và Quản lý khởi động tăng tốc máy tính.",
                FontSize = 14,
                LineHeight = 24,
                Foreground = new SolidColorBrush(Color.FromRgb(225, 230, 240)),
                TextWrapping = TextWrapping.Wrap
            };
            sp.Children.Add(desc);

            card.Child = sp;
            g.Children.Add(card);
            return g;
        }

        private UIElement BuildStatusBar() {
            Border bar = new Border {
                Background = GlassHelper.CreateGlassSidebarBrush(),
                BorderBrush = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)),
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(22, 9, 22, 9)
            };

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _statusSummary = new TextBlock {
                Text = "Đang tải danh sách...",
                Foreground = new SolidColorBrush(Color.FromRgb(160, 170, 185)),
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(_statusSummary, 0);
            g.Children.Add(_statusSummary);

            _statusRight = new TextBlock {
                Text = "✓ 100% Miễn phí & Không quảng cáo • Glassmorphic Edition",
                Foreground = new SolidColorBrush(Color.FromRgb(0, 230, 118)),
                FontWeight = FontWeights.SemiBold,
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(_statusRight, 1);
            g.Children.Add(_statusRight);

            bar.Child = g;
            Grid.SetRow(bar, 2);
            return bar;
        }

        private Button CreateGlassNavButton(string text, string tabKey) {
            Button b = new Button {
                Content = text,
                Height = 40,
                Background = tabKey == _currentTab ? new SolidColorBrush(Color.FromArgb(50, 0, 230, 118)) : Brushes.Transparent,
                Foreground = tabKey == _currentTab ? new SolidColorBrush(Color.FromRgb(0, 240, 120)) : new SolidColorBrush(Color.FromRgb(200, 210, 225)),
                BorderThickness = tabKey == _currentTab ? new Thickness(1) : new Thickness(0),
                BorderBrush = tabKey == _currentTab ? new SolidColorBrush(Color.FromArgb(120, 0, 230, 118)) : Brushes.Transparent,
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(16, 0, 10, 0),
                Margin = new Thickness(0, 3, 0, 3),
                FontSize = 13,
                Cursor = Cursors.Hand
            };
            b.Click += (s, e) => SwitchTab(tabKey);
            return b;
        }

        private Button CreateGlassPillButton(string text, RoutedEventHandler handler, Color bg, Brush fg) {
            Button b = new Button {
                Content = text,
                Height = 36,
                Padding = new Thickness(16, 0, 16, 0),
                Margin = new Thickness(8, 0, 0, 0),
                Background = new SolidColorBrush(bg),
                Foreground = fg,
                FontWeight = FontWeights.SemiBold,
                BorderBrush = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand
            };
            b.Click += handler;
            return b;
        }

        private Button CreateDangerGlassButton(string text, RoutedEventHandler handler) {
            Button b = new Button {
                Content = text,
                Height = 36,
                Padding = new Thickness(16, 0, 16, 0),
                Margin = new Thickness(8, 0, 0, 0),
                Background = GlassHelper.CreateGlassButtonDanger(),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            b.Click += handler;
            return b;
        }

        private void SwitchTab(string tabKey) {
            _currentTab = tabKey;
            HighlightNavButtons();

            if (tabKey == "startup") {
                _appListView.Visibility = Visibility.Collapsed;
                _aboutView.Visibility = Visibility.Collapsed;
                _startupListView.Visibility = Visibility.Visible;
                LoadStartupItems();
            } else if (tabKey == "about") {
                _appListView.Visibility = Visibility.Collapsed;
                _startupListView.Visibility = Visibility.Collapsed;
                _aboutView.Visibility = Visibility.Visible;
            } else {
                _startupListView.Visibility = Visibility.Collapsed;
                _aboutView.Visibility = Visibility.Collapsed;
                _appListView.Visibility = Visibility.Visible;
                ApplyFilter();
            }
        }

        private void HighlightNavButtons() {
            SetNavState(_btnTabAll, _currentTab == "all");
            SetNavState(_btnTabRecent, _currentTab == "recent");
            SetNavState(_btnTabLarge, _currentTab == "large");
            SetNavState(_btnTabWindows, _currentTab == "windows");
            SetNavState(_btnTabStartup, _currentTab == "startup");
            SetNavState(_btnTabAbout, _currentTab == "about");
        }

        private void SetNavState(Button b, bool active) {
            if (b == null) return;
            b.Background = active ? new SolidColorBrush(Color.FromArgb(50, 0, 230, 118)) : Brushes.Transparent;
            b.Foreground = active ? new SolidColorBrush(Color.FromRgb(0, 240, 120)) : new SolidColorBrush(Color.FromRgb(200, 210, 225));
            b.FontWeight = active ? FontWeights.Bold : FontWeights.Normal;
            b.BorderThickness = active ? new Thickness(1) : new Thickness(0);
            b.BorderBrush = active ? new SolidColorBrush(Color.FromArgb(120, 0, 230, 118)) : Brushes.Transparent;
        }

        private void RefreshData() {
            _statusSummary.Text = "Đang quét các phần mềm đã cài đặt trên máy tính...";
            var worker = new BackgroundWorker();
            worker.DoWork += (s, e) => {
                var desktopApps = _appScanner.ScanDesktopApps();
                e.Result = desktopApps;
            };
            worker.RunWorkerCompleted += (s, e) => {
                _allApps = (e.Result as List<InstalledApp>) ?? new List<InstalledApp>();
                ApplyFilter();
            };
            worker.RunWorkerAsync();
        }

        private void LoadStartupItems() {
            _statusSummary.Text = "Đang kiểm tra danh sách chương trình khởi động cùng Windows...";
            var worker = new BackgroundWorker();
            worker.DoWork += (s, e) => {
                e.Result = _startupScanner.GetStartupItems();
            };
            worker.RunWorkerCompleted += (s, e) => {
                _startupItems = (e.Result as List<StartupItem>) ?? new List<StartupItem>();
                _startupListView.ItemsSource = null;
                _startupListView.ItemsSource = _startupItems;
                _statusSummary.Text = string.Format("Tìm thấy {0} chương trình khởi động cùng Windows.", _startupItems.Count);
            };
            worker.RunWorkerAsync();
        }

        private void ApplyFilter() {
            if (_allApps == null) return;
            var list = new List<InstalledApp>();

            DateTime cutoffRecent = DateTime.Now.AddDays(-60);

            foreach (var app in _allApps) {
                // Tab filter
                if (_currentTab == "recent") {
                    if (!app.InstallDateParsed.HasValue || app.InstallDateParsed.Value < cutoffRecent) continue;
                } else if (_currentTab == "large") {
                    if (app.EstimatedSizeInBytes < 500L * 1024 * 1024) continue;
                } else if (_currentTab == "windows") {
                    if (!app.IsWindowsApp) continue;
                }

                // Text filter
                if (!string.IsNullOrEmpty(_searchText)) {
                    bool matchName = app.DisplayName.IndexOf(_searchText, StringComparison.OrdinalIgnoreCase) >= 0;
                    bool matchPub = app.Publisher.IndexOf(_searchText, StringComparison.OrdinalIgnoreCase) >= 0;
                    if (!matchName && !matchPub) continue;
                }

                list.Add(app);
            }

            _displayApps = list;
            _appListView.ItemsSource = null;
            _appListView.ItemsSource = _displayApps;

            long totalBytes = 0;
            foreach (var a in _allApps) {
                totalBytes += a.EstimatedSizeInBytes;
            }

            _statusSummary.Text = string.Format("Hiển thị: {0}/{1} ứng dụng | Tổng dung lượng ước tính: {2}",
                _displayApps.Count, _allApps.Count, InstalledApp.FormatSize(totalBytes));

            UpdateSelectedCount();
        }

        private void ToggleSelectAll(bool check) {
            foreach (var app in _displayApps) {
                app.IsChecked = check;
            }
            UpdateSelectedCount();
        }

        private void UpdateSelectedCount() {
            int count = 0;
            foreach (var app in _displayApps) {
                if (app.IsChecked) count++;
            }
            _btnBatchUninstall.Content = string.Format("🗑️ Gỡ hàng loạt ({0})", count);
            _btnBatchUninstall.IsEnabled = count > 0;
        }

        private void BtnItemUninstall_Click(object sender, RoutedEventArgs e) {
            Button b = sender as Button;
            InstalledApp app = b != null ? b.DataContext as InstalledApp : null;
            if (app != null) {
                PerformUninstall(app, false);
            }
        }

        private void BtnItemDeepClean_Click(object sender, RoutedEventArgs e) {
            Button b = sender as Button;
            InstalledApp app = b != null ? b.DataContext as InstalledApp : null;
            if (app != null) {
                PerformUninstall(app, true);
            }
        }

        private void PerformUninstall(InstalledApp app, bool deepClean) {
            var res = MessageBox.Show(
                string.Format("Bạn có muốn gỡ bỏ phần mềm '{0}'?\n{1}",
                    app.DisplayName,
                    deepClean ? "Sau khi gỡ, CleanUninstaller sẽ tự động quét và dọn sạch các tàn dư Registry và File rác." : ""),
                "Xác nhận gỡ cài đặt",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (res != MessageBoxResult.Yes) return;

            Process p = UninstallerEngine.LaunchUninstaller(app);
            if (p != null) {
                p.EnableRaisingEvents = true;
                p.Exited += (s, ev) => {
                    Dispatcher.Invoke(new Action(() => {
                        if (deepClean) {
                            TriggerLeftoverScan(app);
                        } else {
                            RefreshData();
                        }
                    }));
                };
            } else {
                var prompt = MessageBox.Show(
                    "Không thể khởi chạy trình gỡ cài đặt tiêu chuẩn (có thể bị lỗi hoặc bị xóa trước đó).\nBạn có muốn chuyển sang chế độ Quét tàn dư và Gỡ cưỡng chế không?",
                    "Cảnh báo",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (prompt == MessageBoxResult.Yes) {
                    TriggerLeftoverScan(app);
                }
            }
        }

        private void TriggerLeftoverScan(InstalledApp app) {
            LeftoverScanner scanner = new LeftoverScanner();
            var leftovers = scanner.ScanLeftovers(app);

            LeftoverWindow lw = new LeftoverWindow(app, leftovers);
            lw.Closed += (s, e) => RefreshData();
            lw.ShowDialog();
        }

        private void BtnBatchUninstall_Click(object sender, RoutedEventArgs e) {
            var selected = new List<InstalledApp>();
            foreach (var a in _displayApps) {
                if (a.IsChecked) selected.Add(a);
            }

            if (selected.Count == 0) return;

            var res = MessageBox.Show(
                string.Format("Bạn đã chọn {0} phần mềm để gỡ cài đặt hàng loạt.\nBạn có muốn tiếp tục?", selected.Count),
                "Gỡ cài đặt hàng loạt",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (res != MessageBoxResult.Yes) return;

            foreach (var app in selected) {
                PerformUninstall(app, true);
            }
        }

        private void BtnForceUninstall_Click(object sender, RoutedEventArgs e) {
            InstalledApp sel = _appListView.SelectedItem as InstalledApp;
            ForceUninstallWindow w = new ForceUninstallWindow(_allApps, sel);
            w.OperationCompleted += RefreshData;
            w.ShowDialog();
        }

        private void BtnDeleteStartup_Click(object sender, RoutedEventArgs e) {
            Button b = sender as Button;
            StartupItem item = b != null ? b.DataContext as StartupItem : null;
            if (item != null) {
                var res = MessageBox.Show(
                    string.Format("Bạn có muốn xóa chương trình '{0}' khỏi danh sách khởi động cùng Windows?", item.Name),
                    "Xóa khởi động",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (res == MessageBoxResult.Yes) {
                    if (_startupScanner.DeleteStartupItem(item)) {
                        LoadStartupItems();
                    } else {
                        MessageBox.Show("Không thể xóa mục khởi động này (có thể cần quyền Administrator).", "Lỗi");
                    }
                }
            }
        }
    }
}
