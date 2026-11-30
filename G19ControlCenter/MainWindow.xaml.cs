using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using WinForms = System.Windows.Forms;

namespace G19ControlCenter
{
    public partial class MainWindow : Window
    {
        private readonly G19Hardware _hardware = new();
        private readonly G19MacroListener _macroListener = new();
        private readonly DispatcherTimer _lcdTimer = new();
        private WinForms.NotifyIcon? _trayIcon;

        private bool _isInitialized = false;
        private bool _isExiting = false;
        private string _lastPressedKey = "Geen";

        // M1, M2, M3 kleurgeheugen ("Remember this color")
        private int _activeMProfile = 1;
        private bool _isRecordingColor = false;
        private readonly int[][] _mColors =
        {
            new int[] { 0, 150, 255 }, // M1 standaard: Blauw
            new int[] { 255, 50, 0 },  // M2 standaard: Oranje/Rood
            new int[] { 0, 255, 100 }  // M3 standaard: Groen
        };
        private readonly string _colorFilePath = Path.Combine(AppContext.BaseDirectory, "g19_colors.json");

        public MainWindow()
        {
            InitializeComponent();
            SetupSystemTray();
            _isInitialized = true;

            // 1. Verbinden met LCD-scherm
            ConnectToLcd();

            // 2. Laad opgeslagen M1-M3 kleuren en activeer M1
            LoadSavedColors();
            ActivateMProfile(1);

            // 3. Start luisteren naar G1-G12 en M1-M3 toetsen
            _macroListener.KeyPressed += OnG19KeyPressed;
            _macroListener.DebugLog += text => Dispatcher.Invoke(() => LogMacro(text));
            _macroListener.AttachToWindow(this);
            LogMacro("Macro-listener gestart. Druk op G1 t/m G12 of M1 t/m M3...");

            // 4. Start LCD verversingstimer (elke seconde)
            _lcdTimer.Interval = TimeSpan.FromSeconds(1);
            _lcdTimer.Tick += (s, e) => RenderAndSendLcdFrame();
            _lcdTimer.Start();
            RenderAndSendLcdFrame();
        }

        // ==========================================
        // SYSTEM TRAY (SYSTEEMVAK NAAST DE KLOK)
        // ==========================================
        private void SetupSystemTray()
        {
            _trayIcon = new WinForms.NotifyIcon
            {
                Icon = CreateG19TrayIcon(),
                Text = "Logitech G19 Control Center",
                Visible = true
            };

            _trayIcon.DoubleClick += (s, e) => ShowMainWindow();

            var wpfMenu = new System.Windows.Controls.ContextMenu();

            var openItem = new System.Windows.Controls.MenuItem { Header = "Open G19 Control Center", FontWeight = FontWeights.Bold };
            openItem.Click += (s, e) => ShowMainWindow();
            wpfMenu.Items.Add(openItem);

            wpfMenu.Items.Add(new System.Windows.Controls.Separator());

            var m1Item = new System.Windows.Controls.MenuItem { Header = "Profiel M1" };
            m1Item.Click += (s, e) => ActivateMProfile(1);
            wpfMenu.Items.Add(m1Item);

            var m2Item = new System.Windows.Controls.MenuItem { Header = "Profiel M2" };
            m2Item.Click += (s, e) => ActivateMProfile(2);
            wpfMenu.Items.Add(m2Item);

            var m3Item = new System.Windows.Controls.MenuItem { Header = "Profiel M3" };
            m3Item.Click += (s, e) => ActivateMProfile(3);
            wpfMenu.Items.Add(m3Item);

            wpfMenu.Items.Add(new System.Windows.Controls.Separator());

            var exitItem = new System.Windows.Controls.MenuItem { Header = "Afsluiten" };
            exitItem.Click += (s, e) => ExitApplication();
            wpfMenu.Items.Add(exitItem);

            _trayIcon.MouseClick += (s, e) =>
            {
                if (e.Button == WinForms.MouseButtons.Right)
                {
                    wpfMenu.IsOpen = true;
                }
            };
        }

        private static System.Drawing.Icon CreateG19TrayIcon()
        {
            using var bmp = new Bitmap(32, 32);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(0, 120, 215));
                using var font = new Font("Segoe UI", 11, System.Drawing.FontStyle.Bold);
                g.DrawString("G19", font, Brushes.White, 1, 6);
            }
            return System.Drawing.Icon.FromHandle(bmp.GetHicon());
        }

        private void ShowMainWindow()
        {
            Show();
            WindowState = WindowState.Normal;
            Activate();
        }

        private void ExitApplication()
        {
            _isExiting = true;
            Close();
        }

        private void BtnOpenSettings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWin = new SettingsWindow
            {
                Owner = this
            };
            settingsWin.StatusLogged += msg => LogMacro(msg);
            settingsWin.ShowDialog();
        }

        private void BtnMinimizeToTray_Click(object sender, RoutedEventArgs e)
        {
            Hide();
            _trayIcon?.ShowBalloonTip(2000, "Logitech G19", "Draait op de achtergrond in het systeemvak.", WinForms.ToolTipIcon.Info);
        }

        private void BtnExitApp_Click(object sender, RoutedEventArgs e)
        {
            ExitApplication();
        }


        protected override void OnClosing(CancelEventArgs e)
        {
            if (!_isExiting)
            {
                e.Cancel = true;
                Hide();
                _trayIcon?.ShowBalloonTip(2000, "Logitech G19", "Draait nu op de achtergrond.", WinForms.ToolTipIcon.Info);
                return;
            }
            base.OnClosing(e);
        }

        protected override void OnStateChanged(EventArgs e)
        {
            if (WindowState == WindowState.Minimized)
            {
                Hide();
            }
            base.OnStateChanged(e);
        }

        // ==========================================
        // HARDWARE, RGB & M1-M3 PROFIEL LOGICA
        // ==========================================
        private void ConnectToLcd()
        {
            if (_hardware.ConnectLcd())
            {
                LcdStatusText.Text = "LCD Status: Verbonden (WinUSB)";
                LcdStatusText.Foreground = System.Windows.Media.Brushes.LightGreen;
            }
            else
            {
                LcdStatusText.Text = "LCD Status: Niet gevonden (koppel WinUSB via Zadig)";
                LcdStatusText.Foreground = System.Windows.Media.Brushes.Orange;
            }
        }

        private void BtnReconnectLcd_Click(object sender, RoutedEventArgs e)
        {
            ConnectToLcd();
            UpdateMLeds();
            RenderAndSendLcdFrame();
        }

        private void RgbSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!_isInitialized) return;

            int r = (int)SliderR.Value;
            int g = (int)SliderG.Value;
            int b = (int)SliderB.Value;

            G19Hardware.SetBacklightColor((byte)r, (byte)g, (byte)b);

            // Sla direct op in het huidige M-profiel
            int[] currentProfileColor = _mColors.ElementAt(_activeMProfile - 1);
            currentProfileColor.SetValue(r, 0);
            currentProfileColor.SetValue(g, 1);
            currentProfileColor.SetValue(b, 2);
            SaveColors();
        }

        private void PresetColor_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button btn && btn.Tag is string rgbStr)
            {
                var parts = rgbStr.Split(',');
                if (parts.Length == 3)
                {
                    SetPresetRgb(
                        byte.Parse(parts.ElementAt(0)),
                        byte.Parse(parts.ElementAt(1)),
                        byte.Parse(parts.ElementAt(2))
                    );
                }
            }
        }

        private void SetPresetRgb(byte r, byte g, byte b)
        {
            _isInitialized = false;
            SliderR.Value = r;
            SliderG.Value = g;
            SliderB.Value = b;
            _isInitialized = true;

            G19Hardware.SetBacklightColor(r, g, b);

            int[] currentProfileColor = _mColors.ElementAt(_activeMProfile - 1);
            currentProfileColor.SetValue((int)r, 0);
            currentProfileColor.SetValue((int)g, 1);
            currentProfileColor.SetValue((int)b, 2);
            SaveColors();
        }

        private void MProfileBlock_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button btn && btn.Tag is string tagStr && int.TryParse(tagStr, out int profile))
            {
                ActivateMProfile(profile);
            }
        }

        private void UpdateMProfileUI()
        {
            var borders = new[] { BorderM1, BorderM2, BorderM3 };
            var dots = new[] { LedDotM1, LedDotM2, LedDotM3 };

            var activeColor = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 152, 0));
            var inactiveBorder = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(46, 59, 67));
            var inactiveDot = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(55, 71, 79));

            for (int i = 0; i < 3; i++)
            {
                bool isActive = (_activeMProfile == i + 1);
                borders.ElementAt(i).BorderBrush = isActive ? activeColor : inactiveBorder;
                dots.ElementAt(i).Fill = isActive ? activeColor : inactiveDot;
            }
        }

        private void HandleMKey(int profile)
        {
            if (_isRecordingColor)
            {
                _mColors[profile - 1] = new int[] { (int)SliderR.Value, (int)SliderG.Value, (int)SliderB.Value };

                _isRecordingColor = false;
                SaveColors();
                LogMacro($"Kleur ({SliderR.Value:0}, {SliderG.Value:0}, {SliderB.Value:0}) opgeslagen op M{profile}!");
            }

            ActivateMProfile(profile);
        }

        private void ActivateMProfile(int profile)
        {
            _activeMProfile = profile;
            int[] rgb = _mColors.ElementAt(profile - 1);

            byte r = (byte)rgb.ElementAt(0);
            byte g = (byte)rgb.ElementAt(1);
            byte b = (byte)rgb.ElementAt(2);

            // Zet de sliders zonder dat RgbSlider_ValueChanged meteen weer overschrijft
            _isInitialized = false;
            SliderR.Value = r;
            SliderG.Value = g;
            SliderB.Value = b;
            _isInitialized = true;

            G19Hardware.SetBacklightColor(r, g, b);
            UpdateMProfileUI();
            UpdateMLeds();
            RenderAndSendLcdFrame();
        }


        private void UpdateMLeds()
        {
            bool ledOk = _hardware.SetMKeyLeds(
                m1: _activeMProfile == 1,
                m2: _activeMProfile == 2,
                m3: _activeMProfile == 3,
                mr: _isRecordingColor
            );
            LogMacro($"M-LED update (M{_activeMProfile}, MR={_isRecordingColor}): {(ledOk ? "OK" : "Geen reactie")}");
        }

        private void SaveColors()
        {
            try
            {
                string json = JsonSerializer.Serialize(_mColors);
                File.WriteAllText(_colorFilePath, json);
            }
            catch (Exception ex)
            {
                LogMacro($"Fout bij opslaan kleuren: {ex.Message}");
            }
        }

        private void LoadSavedColors()
        {
            try
            {
                if (File.Exists(_colorFilePath))
                {
                    var loaded = JsonSerializer.Deserialize<int[][]>(File.ReadAllText(_colorFilePath));
                    if (loaded is { Length: 3 })
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            var row = loaded.ElementAt(i);
                            if (row is { Length: 3 })
                            {
                                var target = _mColors.ElementAt(i);
                                target.SetValue(row.ElementAt(0), 0);
                                target.SetValue(row.ElementAt(1), 1);
                                target.SetValue(row.ElementAt(2), 2);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogMacro($"Fout bij laden kleuren: {ex.Message}");
            }
        }

        private void OnG19KeyPressed(G19Key key)
        {
            Dispatcher.Invoke(() =>
            {
                _lastPressedKey = key.ToString();
                LogMacro($"[{DateTime.Now:HH:mm:ss}] Toets ingedrukt: {key}");

                switch (key)
                {
                    case G19Key.G1:
                        Process.Start(new ProcessStartInfo("calc.exe") { UseShellExecute = true });
                        break;
                    case G19Key.G2:
                        Process.Start(new ProcessStartInfo("notepad.exe") { UseShellExecute = true });
                        break;
                    case G19Key.MR:
                        _isRecordingColor = !_isRecordingColor;
                        UpdateMLeds();
                        LogMacro(_isRecordingColor
                        ? "MR actief: Druk op M1, M2 of M3 om huidige kleur op te slaan..."
                        : "MR geannuleerd.");
                        break;
                    case G19Key.M1:
                        HandleMKey(1);
                        break;
                    case G19Key.M2:
                        HandleMKey(2);
                        break;
                    case G19Key.M3:
                        HandleMKey(3);
                        break;
                }
                RenderAndSendLcdFrame();
            });
        }
        private void RenderAndSendLcdFrame()
        {
            using var bmp = new Bitmap(320, 240);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(15, 18, 28));
                using var headerBrush = new SolidBrush(Color.FromArgb(0, 120, 215));
                g.FillRectangle(headerBrush, 0, 0, 320, 32);
                using var titleFont = new Font("Segoe UI", 11, System.Drawing.FontStyle.Bold);
                g.DrawString($"LOGITECH G19  |  M{_activeMProfile}", titleFont, Brushes.White, 10, 6);
                using var timeFont = new Font("Segoe UI", 42, System.Drawing.FontStyle.Bold);
                g.DrawString(DateTime.Now.ToString("HH:mm:ss"), timeFont, Brushes.White, 28, 55);
                using var dateFont = new Font("Segoe UI", 13, System.Drawing.FontStyle.Regular);
                g.DrawString(DateTime.Now.ToString("dddd d MMMM yyyy"), dateFont, Brushes.LightSkyBlue, 34, 130);
                using var footerBrush = new SolidBrush(Color.FromArgb(30, 34, 48));
                g.FillRectangle(footerBrush, 0, 195, 320, 45);
                g.DrawString($"Laatste G-toets: {_lastPressedKey}", titleFont, Brushes.LightGreen, 12, 207);
            }
            _hardware.UpdateScreen(bmp);
            if (IsVisible)
            {
                LcdPreviewImage.Source = ConvertBitmapToImageSource(bmp);
            }
        }
        private static BitmapImage ConvertBitmapToImageSource(Bitmap bitmap)
        {
            using var memory = new MemoryStream();
            bitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Bmp);
            memory.Position = 0;
            var bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.StreamSource = memory;
            bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
            bitmapImage.EndInit();
            bitmapImage.Freeze();
            return bitmapImage;
        }
        private void LogMacro(string text)
        {
            MacroLogList.Items.Insert(0, text);
            if (MacroLogList.Items.Count > 50)
                MacroLogList.Items.RemoveAt(MacroLogList.Items.Count - 1);
        }
        private void BtnSaveLog_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                FileName = $"G19_Log_{DateTime.Now:yyyyMMdd_HHmmss}.txt",
                DefaultExt = ".txt",
                Filter = "Tekstbestand (*.txt)|*.txt"
            };

            if (dialog.ShowDialog() == true)
            {
                var regels = MacroLogList.Items.Cast<object>().Select(x => x.ToString() ?? "");
                File.WriteAllLines(dialog.FileName, regels);
                LogMacro($"Log opgeslagen naar: {dialog.FileName}");
            }
        }
        protected override void OnClosed(EventArgs e)
        {
            _lcdTimer.Stop();
            _macroListener.Dispose();
            _hardware.Dispose();
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
            }
            base.OnClosed(e);
        }
    }
}