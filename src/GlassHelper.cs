using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace CleanUninstaller {
    public static class GlassHelper {
        // DWM Window Attributes
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_MICA_EFFECT = 1029;
        private const int DWMWA_SYSTEMBACKDROP_TYPE = 38;

        private enum DwmSystemBackdropType {
            DWMSBT_AUTO = 0,
            DWMSBT_DISABLE = 1,
            DWMSBT_MAINWINDOW = 2,       // Mica
            DWMSBT_TRANSIENTWINDOW = 3,  // Acrylic (Frosted Glass)
            DWMSBT_TABBEDWINDOW = 4      // Tabbed Mica
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);

        // Windows 10 Acrylic Fallback
        private enum AccentState {
            ACCENT_DISABLED = 0,
            ACCENT_ENABLE_GRADIENT = 1,
            ACCENT_ENABLE_TRANSPARENTGRADIENT = 2,
            ACCENT_ENABLE_BLURBEHIND = 3,
            ACCENT_ENABLE_ACRYLICBLURBEHIND = 4,
            ACCENT_INVALID_STATE = 5
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct AccentPolicy {
            public AccentState AccentState;
            public uint AccentFlags;
            public uint GradientColor;
            public uint AnimationId;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WindowCompositionAttributeData {
            public int Attribute;
            public IntPtr Data;
            public int SizeOfData;
        }

        [DllImport("user32.dll")]
        private static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

        private const int WCA_ACCENT_POLICY = 19;

        public static void ApplyModernGlass(Window window, bool useAcrylic = true) {
            try {
                window.SourceInitialized += (s, e) => {
                    IntPtr hwnd = new WindowInteropHelper(window).Handle;
                    if (hwnd == IntPtr.Zero) return;

                    // 1. Enable Immersive Dark Mode for Title Bar & Window Frame
                    int darkMode = 1;
                    DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkMode, sizeof(int));

                    // 2. Try Windows 11 DWM Backdrop (Acrylic or Mica)
                    int backdrop = useAcrylic ? (int)DwmSystemBackdropType.DWMSBT_TRANSIENTWINDOW : (int)DwmSystemBackdropType.DWMSBT_MAINWINDOW;
                    int res = DwmSetWindowAttribute(hwnd, DWMWA_SYSTEMBACKDROP_TYPE, ref backdrop, sizeof(int));

                    if (res != 0) {
                        // Try earlier Windows 11 Mica attribute (build 22000)
                        int micaVal = 1;
                        int resMica = DwmSetWindowAttribute(hwnd, DWMWA_MICA_EFFECT, ref micaVal, sizeof(int));

                        // 3. Fallback to Windows 10 Acrylic Blur Behind
                        if (resMica != 0) {
                            try {
                                Color tint = Color.FromArgb(160, 16, 20, 26);
                                uint abgrColor = (uint)((tint.A << 24) | (tint.B << 16) | (tint.G << 8) | tint.R);

                                AccentPolicy accent = new AccentPolicy {
                                    AccentState = AccentState.ACCENT_ENABLE_ACRYLICBLURBEHIND,
                                    AccentFlags = 2,
                                    GradientColor = abgrColor
                                };

                                int structSize = Marshal.SizeOf(accent);
                                IntPtr ptr = Marshal.AllocHGlobal(structSize);
                                Marshal.StructureToPtr(accent, ptr, false);

                                WindowCompositionAttributeData data = new WindowCompositionAttributeData {
                                    Attribute = WCA_ACCENT_POLICY,
                                    SizeOfData = structSize,
                                    Data = ptr
                                };

                                SetWindowCompositionAttribute(hwnd, ref data);
                                Marshal.FreeHGlobal(ptr);
                            } catch {}
                        }
                    }
                };
            } catch {}
        }

        // --- GLASSPHORIC BRUSHES & STYLES ---

        public static Brush CreateGlassCardBrush() {
            // Translucent frosted glass layer
            LinearGradientBrush brush = new LinearGradientBrush(
                Color.FromArgb(205, 22, 26, 34),
                Color.FromArgb(220, 14, 17, 22),
                65.0);
            brush.Freeze();
            return brush;
        }

        public static Brush CreateGlassCardBorderBrush() {
            // Specular glass highlight on top-left to subtle ambient on bottom-right
            LinearGradientBrush brush = new LinearGradientBrush();
            brush.StartPoint = new Point(0, 0);
            brush.EndPoint = new Point(1, 1);
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(60, 255, 255, 255), 0.0));
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(25, 255, 255, 255), 0.5));
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(15, 0, 230, 118), 1.0));
            brush.Freeze();
            return brush;
        }

        public static Brush CreateGlassCardBorderHoverBrush() {
            LinearGradientBrush brush = new LinearGradientBrush();
            brush.StartPoint = new Point(0, 0);
            brush.EndPoint = new Point(1, 1);
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(140, 0, 255, 130), 0.0));
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(60, 0, 210, 106), 0.7));
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(80, 0, 180, 216), 1.0));
            brush.Freeze();
            return brush;
        }

        public static Brush CreateGlassSidebarBrush() {
            LinearGradientBrush brush = new LinearGradientBrush(
                Color.FromArgb(220, 18, 21, 28),
                Color.FromArgb(235, 12, 14, 18),
                90.0);
            brush.Freeze();
            return brush;
        }

        public static Brush CreateGlassHeaderBrush() {
            LinearGradientBrush brush = new LinearGradientBrush(
                Color.FromArgb(235, 24, 28, 36),
                Color.FromArgb(245, 16, 19, 25),
                90.0);
            brush.Freeze();
            return brush;
        }

        public static Brush CreateGlassSearchBarBrush() {
            return new SolidColorBrush(Color.FromArgb(160, 32, 38, 50));
        }

        public static Brush CreateGlassButtonPrimary() {
            LinearGradientBrush brush = new LinearGradientBrush();
            brush.StartPoint = new Point(0, 0);
            brush.EndPoint = new Point(1, 1);
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(255, 0, 230, 118), 0.0));
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(255, 0, 180, 92), 1.0));
            brush.Freeze();
            return brush;
        }

        public static Brush CreateGlassButtonDanger() {
            LinearGradientBrush brush = new LinearGradientBrush();
            brush.StartPoint = new Point(0, 0);
            brush.EndPoint = new Point(1, 1);
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(240, 239, 68, 68), 0.0));
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(240, 185, 28, 28), 1.0));
            brush.Freeze();
            return brush;
        }
    }
}

