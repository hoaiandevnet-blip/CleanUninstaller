using System;
using System.ComponentModel;
using System.Windows.Media;
using Microsoft.Win32;

namespace CleanUninstaller {
    public enum LeftoverType {
        RegistryKey,
        RegistryValue,
        Folder,
        File,
        Shortcut
    }

    public class InstalledApp : INotifyPropertyChanged {
        private bool _isChecked;
        private string _displayName;
        private string _publisher;
        private string _displayVersion;
        private string _installDate;
        private DateTime? _installDateParsed;
        private long _estimatedSizeInBytes;
        private string _displaySize;
        private string _installLocation;
        private string _uninstallString;
        private string _quietUninstallString;
        private string _registryKeyPath;
        private RegistryHive _registryHive;
        private RegistryView _registryView;
        private string _subKeyName;
        private string _iconPath;
        private ImageSource _iconSource;
        private bool _isWindowsApp;
        private string _appxPackageFullName;

        public bool IsChecked {
            get { return _isChecked; }
            set {
                if (_isChecked != value) {
                    _isChecked = value;
                    OnPropertyChanged("IsChecked");
                }
            }
        }

        public string DisplayName {
            get { return _displayName ?? ""; }
            set {
                if (_displayName != value) {
                    _displayName = value;
                    OnPropertyChanged("DisplayName");
                }
            }
        }

        public string Publisher {
            get { return string.IsNullOrEmpty(_publisher) ? "Chưa rõ (Unknown)" : _publisher; }
            set {
                if (_publisher != value) {
                    _publisher = value;
                    OnPropertyChanged("Publisher");
                }
            }
        }

        public string DisplayVersion {
            get { return string.IsNullOrEmpty(_displayVersion) ? "-" : _displayVersion; }
            set {
                if (_displayVersion != value) {
                    _displayVersion = value;
                    OnPropertyChanged("DisplayVersion");
                }
            }
        }

        public string InstallDate {
            get { return string.IsNullOrEmpty(_installDate) ? "-" : _installDate; }
            set {
                if (_installDate != value) {
                    _installDate = value;
                    OnPropertyChanged("InstallDate");
                }
            }
        }

        public DateTime? InstallDateParsed {
            get { return _installDateParsed; }
            set { _installDateParsed = value; }
        }

        public long EstimatedSizeInBytes {
            get { return _estimatedSizeInBytes; }
            set {
                _estimatedSizeInBytes = value;
                _displaySize = FormatSize(value);
                OnPropertyChanged("EstimatedSizeInBytes");
                OnPropertyChanged("DisplaySize");
            }
        }

        public string DisplaySize {
            get { return string.IsNullOrEmpty(_displaySize) ? "-" : _displaySize; }
            set {
                if (_displaySize != value) {
                    _displaySize = value;
                    OnPropertyChanged("DisplaySize");
                }
            }
        }

        public string InstallLocation {
            get { return _installLocation ?? ""; }
            set {
                if (_installLocation != value) {
                    _installLocation = value;
                    OnPropertyChanged("InstallLocation");
                }
            }
        }

        public string UninstallString {
            get { return _uninstallString ?? ""; }
            set {
                if (_uninstallString != value) {
                    _uninstallString = value;
                    OnPropertyChanged("UninstallString");
                }
            }
        }

        public string QuietUninstallString {
            get { return _quietUninstallString ?? ""; }
            set {
                if (_quietUninstallString != value) {
                    _quietUninstallString = value;
                    OnPropertyChanged("QuietUninstallString");
                }
            }
        }

        public string RegistryKeyPath {
            get { return _registryKeyPath ?? ""; }
            set { _registryKeyPath = value; }
        }

        public RegistryHive RegistryHive {
            get { return _registryHive; }
            set { _registryHive = value; }
        }

        public RegistryView RegistryView {
            get { return _registryView; }
            set { _registryView = value; }
        }

        public string SubKeyName {
            get { return _subKeyName ?? ""; }
            set { _subKeyName = value; }
        }

        public string IconPath {
            get { return _iconPath ?? ""; }
            set { _iconPath = value; }
        }

        public ImageSource IconSource {
            get { return _iconSource; }
            set {
                if (_iconSource != value) {
                    _iconSource = value;
                    OnPropertyChanged("IconSource");
                }
            }
        }

        public bool IsWindowsApp {
            get { return _isWindowsApp; }
            set {
                if (_isWindowsApp != value) {
                    _isWindowsApp = value;
                    OnPropertyChanged("IsWindowsApp");
                }
            }
        }

        public string AppxPackageFullName {
            get { return _appxPackageFullName ?? ""; }
            set { _appxPackageFullName = value; }
        }

        public static string FormatSize(long bytes) {
            if (bytes <= 0) return "-";
            string[] suf = { "B", "KB", "MB", "GB", "TB" };
            int place = Convert.ToInt32(Math.Floor(Math.Log(bytes, 1024)));
            if (place >= suf.Length) place = suf.Length - 1;
            double num = Math.Round(bytes / Math.Pow(1024, place), 1);
            return string.Format("{0:0.#} {1}", num, suf[place]);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propName) {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) {
                handler(this, new PropertyChangedEventArgs(propName));
            }
        }
    }

    public class StartupItem : INotifyPropertyChanged {
        private bool _isEnabled;
        public string Name { get; set; }
        public string Command { get; set; }
        public string Publisher { get; set; }
        public string Location { get; set; }
        public RegistryHive Hive { get; set; }
        public string SubKey { get; set; }
        public bool IsFolder { get; set; }
        public string FilePath { get; set; }
        public ImageSource IconSource { get; set; }

        public bool IsEnabled {
            get { return _isEnabled; }
            set {
                if (_isEnabled != value) {
                    _isEnabled = value;
                    OnPropertyChanged("IsEnabled");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propName) {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) {
                handler(this, new PropertyChangedEventArgs(propName));
            }
        }
    }

    public class LeftoverItem : INotifyPropertyChanged {
        private bool _isChecked = true;
        public LeftoverType Type { get; set; }
        public string Path { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public long Size { get; set; }
        public string DisplaySize { get; set; }

        public bool IsChecked {
            get { return _isChecked; }
            set {
                if (_isChecked != value) {
                    _isChecked = value;
                    OnPropertyChanged("IsChecked");
                }
            }
        }

        public string TypeIcon {
            get {
                switch (Type) {
                    case LeftoverType.Folder: return "📁";
                    case LeftoverType.File: return "📄";
                    case LeftoverType.RegistryKey: return "🔑";
                    case LeftoverType.RegistryValue: return "🏷️";
                    case LeftoverType.Shortcut: return "🔗";
                    default: return "📌";
                }
            }
        }

        public string TypeName {
            get {
                switch (Type) {
                    case LeftoverType.Folder: return "Thư mục còn sót";
                    case LeftoverType.File: return "Tệp tin tàn dư";
                    case LeftoverType.RegistryKey: return "Khóa Registry";
                    case LeftoverType.RegistryValue: return "Giá trị Registry";
                    case LeftoverType.Shortcut: return "Phím tắt thừa";
                    default: return "Mục khác";
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propName) {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) {
                handler(this, new PropertyChangedEventArgs(propName));
            }
        }
    }
}

