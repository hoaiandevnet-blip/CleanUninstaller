using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CleanUninstaller {
    public static class IconHelper {
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        private static ImageSource _defaultAppIcon;

        public static ImageSource GetDefaultIcon() {
            if (_defaultAppIcon != null) return _defaultAppIcon;
            try {
                using (Bitmap bmp = new Bitmap(32, 32)) {
                    using (Graphics g = Graphics.FromImage(bmp)) {
                        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        using (SolidBrush b = new SolidBrush(System.Drawing.Color.FromArgb(16, 185, 129))) {
                            g.FillEllipse(b, 2, 2, 28, 28);
                        }
                        using (System.Drawing.Pen p = new System.Drawing.Pen(System.Drawing.Color.White, 3)) {
                            p.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                            p.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                            g.DrawLine(p, 10, 10, 10, 18);
                            g.DrawArc(p, 10, 12, 12, 10, 180, -180);
                            g.DrawLine(p, 22, 18, 22, 10);
                        }
                    }
                    _defaultAppIcon = ToImageSource(bmp);
                }
            } catch {
                _defaultAppIcon = null;
            }
            return _defaultAppIcon;
        }

        public static ImageSource ExtractIcon(string rawIconPath, string installLocation) {
            try {
                string targetPath = CleanPath(rawIconPath);
                if (string.IsNullOrEmpty(targetPath) || !File.Exists(targetPath)) {
                    // Try to look inside InstallLocation for .exe
                    if (!string.IsNullOrEmpty(installLocation) && Directory.Exists(installLocation)) {
                        string[] exes = Directory.GetFiles(installLocation, "*.exe", SearchOption.TopDirectoryOnly);
                        if (exes.Length > 0) {
                            targetPath = exes[0];
                        }
                    }
                }

                if (!string.IsNullOrEmpty(targetPath) && File.Exists(targetPath)) {
                    using (Icon ico = Icon.ExtractAssociatedIcon(targetPath)) {
                        if (ico != null) {
                            return ToImageSource(ico);
                        }
                    }
                }
            } catch {}

            return GetDefaultIcon();
        }

        public static string CleanPath(string pathWithQuotesOrIndex) {
            if (string.IsNullOrEmpty(pathWithQuotesOrIndex)) return "";
            string p = pathWithQuotesOrIndex.Trim();
            if (p.StartsWith("\"")) {
                int endQ = p.IndexOf("\"", 1);
                if (endQ > 1) {
                    p = p.Substring(1, endQ - 1);
                }
            } else {
                int commaIdx = p.LastIndexOf(',');
                if (commaIdx > 0 && commaIdx < p.Length - 1) {
                    string after = p.Substring(commaIdx + 1).Trim();
                    int dummy;
                    if (int.TryParse(after, out dummy) || (after.StartsWith("-") && int.TryParse(after.Substring(1), out dummy))) {
                        p = p.Substring(0, commaIdx).Trim();
                    }
                }
            }
            return p.Trim('\"', ' ');
        }

        public static ImageSource ToImageSource(Icon icon) {
            if (icon == null) return null;
            IntPtr hIcon = icon.Handle;
            try {
                ImageSource wpfBitmap = Imaging.CreateBitmapSourceFromHIcon(
                    hIcon,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
                wpfBitmap.Freeze();
                return wpfBitmap;
            } finally {
                DestroyIcon(hIcon);
            }
        }

        public static ImageSource ToImageSource(Bitmap bmp) {
            if (bmp == null) return null;
            IntPtr hBmp = bmp.GetHbitmap();
            try {
                ImageSource wpfBitmap = Imaging.CreateBitmapSourceFromHBitmap(
                    hBmp,
                    IntPtr.Zero,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
                wpfBitmap.Freeze();
                return wpfBitmap;
            } finally {
                DeleteObject(hBmp);
            }
        }

        [DllImport("gdi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DeleteObject(IntPtr hObject);
    }
}

