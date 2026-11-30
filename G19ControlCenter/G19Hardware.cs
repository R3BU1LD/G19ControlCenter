using LibUsbDotNet;
using LibUsbDotNet.Main;
using Microsoft.Win32.SafeHandles;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace G19ControlCenter
{
    public class G19Hardware : IDisposable
    {
        private const int VendorId = 0x046D;
        private const int LcdProductId = 0xC229;

        private UsbDevice? _lcdDevice;
        private UsbEndpointWriter? _lcdWriter;

        private static readonly byte[] LcdHeader = new byte[512]
        {
            0x10, 0x0F, 0x00, 0x58, 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x3F, 0x01, 0xEF, 0x00, 0x0F,
            0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17, 0x18, 0x19, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x1F,
            0x20, 0x21, 0x22, 0x23, 0x24, 0x25, 0x26, 0x27, 0x28, 0x29, 0x2A, 0x2B, 0x2C, 0x2D, 0x2E, 0x2F,
            0x30, 0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x37, 0x38, 0x39, 0x3A, 0x3B, 0x3C, 0x3D, 0x3E, 0x3F,
            0x40, 0x41, 0x42, 0x43, 0x44, 0x45, 0x46, 0x47, 0x48, 0x49, 0x4A, 0x4B, 0x4C, 0x4D, 0x4E, 0x4F,
            0x50, 0x51, 0x52, 0x53, 0x54, 0x55, 0x56, 0x57, 0x58, 0x59, 0x5A, 0x5B, 0x5C, 0x5D, 0x5E, 0x5F,
            0x60, 0x61, 0x62, 0x63, 0x64, 0x65, 0x66, 0x67, 0x68, 0x69, 0x6A, 0x6B, 0x6C, 0x6D, 0x6E, 0x6F,
            0x70, 0x71, 0x72, 0x73, 0x74, 0x75, 0x76, 0x77, 0x78, 0x79, 0x7A, 0x7B, 0x7C, 0x7D, 0x7E, 0x7F,
            0x80, 0x81, 0x82, 0x83, 0x84, 0x85, 0x86, 0x87, 0x88, 0x89, 0x8A, 0x8B, 0x8C, 0x8D, 0x8E, 0x8F,
            0x90, 0x91, 0x92, 0x93, 0x94, 0x95, 0x96, 0x97, 0x98, 0x99, 0x9A, 0x9B, 0x9C, 0x9D, 0x9E, 0x9F,
            0xA0, 0xA1, 0xA2, 0xA3, 0xA4, 0xA5, 0xA6, 0xA7, 0xA8, 0xA9, 0xAA, 0xAB, 0xAC, 0xAD, 0xAE, 0xAF,
            0xB0, 0xB1, 0xB2, 0xB3, 0xB4, 0xB5, 0xB6, 0xB7, 0xB8, 0xB9, 0xBA, 0xBB, 0xBC, 0xBD, 0xBE, 0xBF,
            0xC0, 0xC1, 0xC2, 0xC3, 0xC4, 0xC5, 0xC6, 0xC7, 0xC8, 0xC9, 0xCA, 0xCB, 0xCC, 0xCD, 0xCE, 0xCF,
            0xD0, 0xD1, 0xD2, 0xD3, 0xD4, 0xD5, 0xD6, 0xD7, 0xD8, 0xD9, 0xDA, 0xDB, 0xDC, 0xDD, 0xDE, 0xDF,
            0xE0, 0xE1, 0xE2, 0xE3, 0xE4, 0xE5, 0xE6, 0xE7, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0xED, 0xEE, 0xEF,
            0xF0, 0xF1, 0xF2, 0xF3, 0xF4, 0xF5, 0xF6, 0xF7, 0xF8, 0xF9, 0xFA, 0xFB, 0xFC, 0xFD, 0xFE, 0xFF,
            0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F,
            0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17, 0x18, 0x19, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x1F,
            0x20, 0x21, 0x22, 0x23, 0x24, 0x25, 0x26, 0x27, 0x28, 0x29, 0x2A, 0x2B, 0x2C, 0x2D, 0x2E, 0x2F,
            0x30, 0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x37, 0x38, 0x39, 0x3A, 0x3B, 0x3C, 0x3D, 0x3E, 0x3F,
            0x40, 0x41, 0x42, 0x43, 0x44, 0x45, 0x46, 0x47, 0x48, 0x49, 0x4A, 0x4B, 0x4C, 0x4D, 0x4E, 0x4F,
            0x50, 0x51, 0x52, 0x53, 0x54, 0x55, 0x56, 0x57, 0x58, 0x59, 0x5A, 0x5B, 0x5C, 0x5D, 0x5E, 0x5F,
            0x60, 0x61, 0x62, 0x63, 0x64, 0x65, 0x66, 0x67, 0x68, 0x69, 0x6A, 0x6B, 0x6C, 0x6D, 0x6E, 0x6F,
            0x70, 0x71, 0x72, 0x73, 0x74, 0x75, 0x76, 0x77, 0x78, 0x79, 0x7A, 0x7B, 0x7C, 0x7D, 0x7E, 0x7F,
            0x80, 0x81, 0x82, 0x83, 0x84, 0x85, 0x86, 0x87, 0x88, 0x89, 0x8A, 0x8B, 0x8C, 0x8D, 0x8E, 0x8F,
            0x90, 0x91, 0x92, 0x93, 0x94, 0x95, 0x96, 0x97, 0x98, 0x99, 0x9A, 0x9B, 0x9C, 0x9D, 0x9E, 0x9F,
            0xA0, 0xA1, 0xA2, 0xA3, 0xA4, 0xA5, 0xA6, 0xA7, 0xA8, 0xA9, 0xAA, 0xAB, 0xAC, 0xAD, 0xAE, 0xAF,
            0xB0, 0xB1, 0xB2, 0xB3, 0xB4, 0xB5, 0xB6, 0xB7, 0xB8, 0xB9, 0xBA, 0xBB, 0xBC, 0xBD, 0xBE, 0xBF,
            0xC0, 0xC1, 0xC2, 0xC3, 0xC4, 0xC5, 0xC6, 0xC7, 0xC8, 0xC9, 0xCA, 0xCB, 0xCC, 0xCD, 0xCE, 0xCF,
            0xD0, 0xD1, 0xD2, 0xD3, 0xD4, 0xD5, 0xD6, 0xD7, 0xD8, 0xD9, 0xDA, 0xDB, 0xDC, 0xDD, 0xDE, 0xDF,
            0xE0, 0xE1, 0xE2, 0xE3, 0xE4, 0xE5, 0xE6, 0xE7, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0xED, 0xEE, 0xEF,
            0xF0, 0xF1, 0xF2, 0xF3, 0xF4, 0xF5, 0xF6, 0xF7, 0xF8, 0xF9, 0xFA, 0xFB, 0xFC, 0xFD, 0xFE, 0xFF
        };

        // ==========================================
        // 1. LCD SCHERM FUNCTIES (320x240)
        // ==========================================
        public bool ConnectLcd()
        {
            _lcdWriter?.Dispose();
            if (_lcdDevice != null)
            {
                if (_lcdDevice.IsOpen)
                {
                    if (_lcdDevice is IUsbDevice wholeUsb)
                        wholeUsb.ReleaseInterface(0);
                    _lcdDevice.Close();
                }
                _lcdDevice = null;
            }

            var finder = new UsbDeviceFinder(VendorId, LcdProductId);
            _lcdDevice = UsbDevice.OpenUsbDevice(finder);

            if (_lcdDevice == null) return false;

            if (_lcdDevice is IUsbDevice wholeUsbDevice)
            {
                wholeUsbDevice.SetConfiguration(1);
                wholeUsbDevice.ClaimInterface(0);
            }

            _lcdWriter = _lcdDevice.OpenEndpointWriter(WriteEndpointID.Ep02);
            return _lcdWriter != null;
        }

        public void UpdateScreen(Bitmap image)
        {
            if (_lcdWriter == null) return;

            using Bitmap resized = image.Width == 320 && image.Height == 240
                ? new Bitmap(image)
                : new Bitmap(image, new Size(320, 240));

            byte[] buffer = ConvertToG19Format(resized);
            _lcdWriter.Write(buffer, 1000, out _);
        }

        private static byte[] ConvertToG19Format(Bitmap bmp)
        {
            byte[] data = new byte[512 + (320 * 240 * 2)];
            Buffer.BlockCopy(LcdHeader, 0, data, 0, 512);

            BitmapData bmpData = bmp.LockBits(new Rectangle(0, 0, 320, 240), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            try
            {
                int stride = bmpData.Stride;
                byte[] rgbValues = new byte[Math.Abs(stride) * 240];
                Marshal.Copy(bmpData.Scan0, rgbValues, 0, rgbValues.Length);

                int destIndex = 512;
                for (int x = 0; x < 320; x++)
                {
                    for (int y = 0; y < 240; y++)
                    {
                        int srcIndex = (y * stride) + (x * 3);
                        byte b = rgbValues[srcIndex];
                        byte g = rgbValues[srcIndex + 1];
                        byte r = rgbValues[srcIndex + 2];

                        ushort rgb565 = (ushort)(((r & 0xF8) << 8) | ((g & 0xFC) << 3) | (b >> 3));
                        data[destIndex++] = (byte)(rgb565 & 0xFF);
                        data[destIndex++] = (byte)((rgb565 >> 8) & 0xFF);
                    }
                }
            }
            finally
            {
                bmp.UnlockBits(bmpData);
            }

            return data;
        }

        // ==========================================
        // 2. RGB VERLICHTING & M-LED FUNCTIES
        // ==========================================
        public static bool SetBacklightColor(Color color) => SetBacklightColor(color.R, color.G, color.B);

        public static bool SetBacklightColor(byte red, byte green, byte blue)
        {
            return SendG19FeatureReport(new byte[] { 0x07, red, green, blue });
        }

        public bool SetMKeyLeds(bool m1, bool m2, bool m3, bool mr)
        {
            byte ledMask = 0;
            if (m1) ledMask |= 0x80; // M1
            if (m2) ledMask |= 0x40; // M2
            if (m3) ledMask |= 0x20; // M3
            if (mr) ledMask |= 0x10; // MR

            byte[] payload = new byte[] { 0x05, ledMask };

            bool okUsb = false;
            if (_lcdDevice != null)
            {
                var setupFeature = new UsbSetupPacket(0x21, 0x09, 0x0305, 1, 2);
                okUsb = _lcdDevice.ControlTransfer(ref setupFeature, payload, 2, out _);
            }

            bool okHid = SendG19FeatureReport(payload);
            return okUsb || okHid;
        }

        private static bool SendG19FeatureReport(byte[] report)
        {
            HidD_GetHidGuid(out Guid hidGuid);
            IntPtr deviceInfoSet = SetupDiGetClassDevs(ref hidGuid, IntPtr.Zero, IntPtr.Zero, 0x02 | 0x10);
            if (deviceInfoSet == IntPtr.Zero) return false;

            bool anySuccess = false;

            try
            {
                var interfaceData = new SP_DEVICE_INTERFACE_DATA { cbSize = Marshal.SizeOf<SP_DEVICE_INTERFACE_DATA>() };
                uint index = 0;

                while (SetupDiEnumDeviceInterfaces(deviceInfoSet, IntPtr.Zero, ref hidGuid, index++, ref interfaceData))
                {
                    SetupDiGetDeviceInterfaceDetail(deviceInfoSet, ref interfaceData, IntPtr.Zero, 0, out uint requiredSize, IntPtr.Zero);
                    IntPtr detailBuffer = Marshal.AllocHGlobal((int)requiredSize);

                    try
                    {
                        Marshal.WriteInt32(detailBuffer, IntPtr.Size == 8 ? 8 : 6);
                        if (SetupDiGetDeviceInterfaceDetail(deviceInfoSet, ref interfaceData, detailBuffer, requiredSize, out _, IntPtr.Zero))
                        {
                            string? path = Marshal.PtrToStringAuto(IntPtr.Add(detailBuffer, 4));
                            if (path != null && path.Contains("vid_046d", StringComparison.OrdinalIgnoreCase) &&
                               (path.Contains("pid_c228", StringComparison.OrdinalIgnoreCase) || path.Contains("pid_c229", StringComparison.OrdinalIgnoreCase)))
                            {
                                using SafeFileHandle handle = CreateFile(path, 0, 0x03, IntPtr.Zero, 3, 0, IntPtr.Zero);
                                if (!handle.IsInvalid)
                                {
                                    if (HidD_SetFeature(handle, report, report.Length))
                                        anySuccess = true;
                                    
}
                            }
                        }
                    }
                    finally
                    {
                        Marshal.FreeHGlobal(detailBuffer);
                    }
                }
            }
            finally
            {
                SetupDiDestroyDeviceInfoList(deviceInfoSet);
            }
            return anySuccess;
        }
        public void Dispose()
        {
            _lcdWriter?.Dispose();
            if (_lcdDevice != null)
            {
                if (_lcdDevice.IsOpen)
                {
                    if (_lcdDevice is IUsbDevice wholeUsbDevice)
                        wholeUsbDevice.ReleaseInterface(0);
                    _lcdDevice.Close();
                }
            }
            UsbDevice.Exit();
        }
        #region Windows HID P/Invoke
        [DllImport("hid.dll", SetLastError = true)]
        private static extern void HidD_GetHidGuid(out Guid hidGuid);
        [DllImport("hid.dll", SetLastError = true)]
        private static extern bool HidD_SetFeature(SafeFileHandle hidDeviceObject, byte[] lpReportBuffer, int reportBufferLength);
        [DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetupDiGetClassDevs(ref Guid classGuid, IntPtr enumerator, IntPtr hwndParent, uint flags);
        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern bool SetupDiEnumDeviceInterfaces(IntPtr deviceInfoSet, IntPtr deviceInfoData, ref Guid interfaceClassGuid, uint memberIndex, ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData);
        [DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr deviceInfoSet, ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData, IntPtr deviceInterfaceDetailData, uint deviceInterfaceDetailDataSize, out uint requiredSize, IntPtr deviceInfoData);
        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern bool SetupDiDestroyDeviceInfoList(IntPtr deviceInfoSet);
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern SafeFileHandle CreateFile(string lpFileName, uint dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, IntPtr hTemplateFile);
        [StructLayout(LayoutKind.Sequential)]
        private struct SP_DEVICE_INTERFACE_DATA
        {
            public int cbSize;
            public Guid InterfaceClassGuid;
            public int Flags;
            public IntPtr Reserved;
        }
        #endregion
    }
}