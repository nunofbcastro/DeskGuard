using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

namespace DeskGuard
{
    public partial class MainWindow : Window
    {
        private GlobalHotkey _hotkey;
        private const int HOTKEY_ID = 9000;
        private DispatcherTimer _graceTimer;
        private string _pendingPin = "";
        private int _pendingTimeout;
        private int _pendingAttempts;

        public MainWindow()
        {
            InitializeComponent();
            SettingsDatabase.Initialize();
            LoadPersistentSettings();
        }

        private void LoadPersistentSettings()
        {
            var settings = SettingsDatabase.LoadSettings();
            if (settings != null)
            {
                PinBox.Text = settings.Value.Pin;
                TimeoutBox.Text = settings.Value.Timeout.ToString();
                AttemptsBox.Text = settings.Value.Attempts.ToString();
                GraceBox.Text = settings.Value.Grace.ToString();
            }
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            
            // Register Ctrl + Shift + L (L = 0x4C)
            IntPtr handle = new WindowInteropHelper(this).Handle;
            _hotkey = new GlobalHotkey((int)(GlobalHotkey.MOD_CONTROL | GlobalHotkey.MOD_SHIFT), 0x4C, handle);
            
            HwndSource source = HwndSource.FromHwnd(handle);
            source.AddHook(HwndHook);
        }

        private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            const int WM_HOTKEY = 0x0312;
            if (msg == WM_HOTKEY)
            {
                ActivateLock();
                handled = true;
            }
            return IntPtr.Zero;
        }

        private void Activate_Click(object sender, RoutedEventArgs e)
        {
            ActivateLock();
        }

        private void ActivateLock()
        {
            // If already waiting or locked, do nothing
            if (!this.IsVisible) return;

            _pendingPin = PinBox.Text;
            if (string.IsNullOrWhiteSpace(_pendingPin))
            {
                MessageBox.Show("Please set a PIN before locking.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TimeoutBox.Text, out _pendingTimeout) || _pendingTimeout <= 0)
            {
                MessageBox.Show("Timeout must be a valid number greater than 0.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(AttemptsBox.Text, out _pendingAttempts) || _pendingAttempts <= 0)
            {
                MessageBox.Show("Attempts must be a number greater than 0.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(GraceBox.Text, out int grace) || grace < 0)
            {
                MessageBox.Show("Wait time must be a valid number (0 or more).", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Save settings to database
            SettingsDatabase.SaveSettings(_pendingPin, _pendingTimeout, _pendingAttempts, grace);

            // Hide configuration window
            this.Hide();

            if (grace > 0)
            {
                _graceTimer = new System.Windows.Threading.DispatcherTimer();
                _graceTimer.Interval = TimeSpan.FromSeconds(grace);
                _graceTimer.Tick += (s, e) =>
                {
                    _graceTimer.Stop();
                    ShowLockWindow();
                };
                _graceTimer.Start();
            }
            else
            {
                ShowLockWindow();
            }
        }

        private void ShowLockWindow()
        {
            // Open lock window
            LockWindow lockWin = new LockWindow(_pendingPin, _pendingTimeout, _pendingAttempts);
            bool? result = lockWin.ShowDialog();

            // When returning (unlocked), show configuration again
            this.Show();
            // We keep the pin visible now so it's loaded next time too
        }

        protected override void OnClosed(EventArgs e)
        {
            _hotkey?.Unregister();
            base.OnClosed(e);
        }
    }
}
