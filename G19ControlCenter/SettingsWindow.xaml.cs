using Microsoft.Win32;
using System;
using System.Windows;

namespace G19ControlCenter
{
    public partial class SettingsWindow : Window
    {
        private const string StartupRegKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string AppName = "G19ControlCenter";
        private bool _isLoaded = false;

        public event Action<string>? StatusLogged;

        public SettingsWindow()
        {
            InitializeComponent();
            LoadCurrentSettings();
            _isLoaded = true;
        }

        private void LoadCurrentSettings()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(StartupRegKey, false);
                string? val = key?.GetValue(AppName) as string;

                if (!string.IsNullOrEmpty(val))
                {
                    ChkStartWithWindows.IsChecked = true;
                    ChkStartMinimized.IsChecked = val.Contains("--minimized", StringComparison.OrdinalIgnoreCase);
                }
                else
                {
                    ChkStartWithWindows.IsChecked = false;
                    ChkStartMinimized.IsChecked = true;
                }
            }
            catch
            {
                ChkStartWithWindows.IsChecked = false;
            }

            ChkStartMinimized.IsEnabled = ChkStartWithWindows.IsChecked == true;
            TxtConfigPath.Text = $"Opslaglocatie: {AppContext.BaseDirectory}g19_colors.json";
        }

        private void ChkStartWithWindows_Changed(object sender, RoutedEventArgs e)
        {
            if (!_isLoaded) return;

            bool enable = ChkStartWithWindows.IsChecked == true;
            ChkStartMinimized.IsEnabled = enable;

            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(StartupRegKey, true);
                if (key == null) return;

                if (enable)
                {
                    string? exePath = Environment.ProcessPath;
                    if (!string.IsNullOrEmpty(exePath))
                    {
                        string args = ChkStartMinimized.IsChecked == true ? " --minimized" : "";
                        key.SetValue(AppName, $"\"{exePath}\"{args}");
                        StatusLogged?.Invoke("Settings: Starten met Windows ingeschakeld.");
                    }
                }
                else
                {
                    key.DeleteValue(AppName, false);
                    StatusLogged?.Invoke("Settings: Starten met Windows uitgeschakeld.");
                }
            }
            catch (Exception ex)
            {
                StatusLogged?.Invoke($"Fout bij opslaan startup-instelling: {ex.Message}");
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
