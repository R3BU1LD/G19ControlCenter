using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace G19ControlCenter
{
    public partial class MainWindow : Window
    {
        private readonly G19Hardware _hardware = new();
        private readonly G19MacroListener _macroListener = new();
        private readonly DispatcherTimer _lcdTimer = new();
        private bool _isInitialized = false;
        private string _lastPressedKey = "Geen";

        public MainWindow()
        {
            InitializeComponent();
            _isInitialized = true;

            // 1. Verbinden met LCD-scherm
            ConnectToLcd();

            // 2. Start standaard blauwe RGB-verlichting
            G19Hardware.SetBacklightColor(0, 150, 255);

            // 3. Start luisteren naar G1-G12 en M1-M3 toetsen
            _macroListener.KeyPressed += OnG19KeyPressed;
            _macroListener.RawPacketReceived += OnRawPacketReceived;
            _macroListener.Start();
            LogMacro("Macro-listener gestart. Druk op G1 t/m G12 of M1 t/m M3...");

            // 4. Start LCD verversingstimer (elke seconde)
            _lcdTimer.Interval = TimeSpan.FromSeconds(1);
            _lcdTimer.Tick += (s, e) => RenderAndSendLcdFrame();
            _lcdTimer.Start();
            RenderAndSendLcdFrame();
        }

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
            RenderAndSendLcdFrame();
        }

        private void RgbSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!_isInitialized) return;
            G19Hardware.SetBacklightColor((byte)SliderR.Value, (byte)SliderG.Value, (byte)SliderB.Value);
        }

        private void PresetColor_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string rgbStr)
            {
                var parts = rgbStr.Split(',');
                SliderR.Value = byte.Parse(parts[0]);
                SliderG.Value = byte.Parse(parts[1]);
                SliderB.Value = byte.Parse(parts[2]);
            }
        }

        private void OnG19KeyPressed(G19Key key)
        {
            Dispatcher.Invoke(() =>
            {
                _lastPressedKey = key.ToString();
                LogMacro($"[{DateTime.Now:HH:mm:ss}] Toets ingedrukt: {key}");

                // Voorbeeldacties voor je macro-toetsen (kunnen we later uitbreiden met instellingen!)
                switch (key)
                {
                    case G19Key.G1:
                        Process.Start(new ProcessStartInfo("calc.exe") { UseShellExecute = true });
                        break;
                    case G19Key.G2:
                        Process.Start(new ProcessStartInfo("notepad.exe") { UseShellExecute = true });
                        break;
                    case G19Key.M1:
                        SliderR.Value = 0; SliderG.Value = 150; SliderB.Value = 255; // Blauw profiel
                        break;
                    case G19Key.M2:
                        SliderR.Value = 255; SliderG.Value = 50; SliderB.Value = 0; // Oranje profiel
                        break;
                    case G19Key.M3:
                        SliderR.Value = 0; SliderG.Value = 255; SliderB.Value = 100; // Groen profiel
                        break;
                }

                RenderAndSendLcdFrame();
            });
        }

        private void OnRawPacketReceived(byte[] packet)
        {
            // Toont alleen pakketten die niet puur nul zijn, handig om extra knoppen te ontdekken
            if (packet.Length > 1 && (packet[0] != 0 || packet[1] != 0))
            {
                Dispatcher.Invoke(() =>
                {
                    LogMacro($"RAW HID: {BitConverter.ToString(packet)}");
                });
            }
        }

        private void RenderAndSendLcdFrame()
        {
            using var bmp = new Bitmap(320, 240);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(15, 18, 28));

                // Bovenbalk
                using var headerBrush = new SolidBrush(Color.FromArgb(0, 120, 215));
                g.FillRectangle(headerBrush, 0, 0, 320, 32);

                using var titleFont = new Font("Segoe UI", 11, System.Drawing.FontStyle.Bold);
                g.DrawString("LOGITECH G19  |  .NET 11", titleFont, Brushes.White, 10, 6);

                // Grote digitale klok
                using var timeFont = new Font("Segoe UI", 42, System.Drawing.FontStyle.Bold);
                g.DrawString(DateTime.Now.ToString("HH:mm:ss"), timeFont, Brushes.White, 28, 55);

                // Datum
                using var dateFont = new Font("Segoe UI", 13, System.Drawing.FontStyle.Regular);
                g.DrawString(DateTime.Now.ToString("dddd d MMMM yyyy"), dateFont, Brushes.LightSkyBlue, 34, 130);

                // Onderbalk met laatst ingedrukte G-toets
                using var footerBrush = new SolidBrush(Color.FromArgb(30, 34, 48));
                g.FillRectangle(footerBrush, 0, 195, 320, 45);
                g.DrawString($"Laatste G-toets: {_lastPressedKey}", titleFont, Brushes.LightGreen, 12, 207);
            }

            // 1. Stuur naar fysieke G19 LCD
            _hardware.UpdateScreen(bmp);

            // 2. Toon in WPF Preview venster
            LcdPreviewImage.Source = ConvertBitmapToImageSource(bmp);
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

        protected override void OnClosed(EventArgs e)
        {
            _lcdTimer.Stop();
            _macroListener.Dispose();
            _hardware.Dispose();
            base.OnClosed(e);
        }
    }
}
