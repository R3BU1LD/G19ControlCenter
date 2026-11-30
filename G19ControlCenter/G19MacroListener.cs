using System.Runtime.InteropServices;
using System.Windows.Interop;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace G19ControlCenter
{
    public enum G19Key
    {
        None,
        G1, G2, G3, G4, G5, G6, G7, G8, G9, G10, G11, G12,
        M1, M2, M3, MR
    }

    public class G19MacroListener : IDisposable
    {
        public event Action<G19Key>? KeyPressed;
        public event Action<string>? DebugLog;

        private HwndSource? _hwndSource;
        private uint _previousMask = 0;

        public void AttachToWindow(Window window)
        {
            var helper = new WindowInteropHelper(window);
            IntPtr hwnd = helper.EnsureHandle();

            _hwndSource = HwndSource.FromHwnd(hwnd);
            _hwndSource?.AddHook(WndProc);

            var rid = new List<RAWINPUTDEVICE>
            {
                new RAWINPUTDEVICE { usUsagePage = 0x0001, usUsage = 0x0006, dwFlags = 0x00000100, hwndTarget = hwnd },
                new RAWINPUTDEVICE { usUsagePage = 0x0001, usUsage = 0x0080, dwFlags = 0x00000100, hwndTarget = hwnd },
                new RAWINPUTDEVICE { usUsagePage = 0x000C, usUsage = 0x0001, dwFlags = 0x00000100, hwndTarget = hwnd },
                new RAWINPUTDEVICE { usUsagePage = 0xFF00, usUsage = 0x0001, dwFlags = 0x00000100, hwndTarget = hwnd },
                new RAWINPUTDEVICE { usUsagePage = 0xFF00, usUsage = 0x0002, dwFlags = 0x00000100, hwndTarget = hwnd }
            }.ToArray();

            if (RegisterRawInputDevices(rid, (uint)rid.Length, (uint)Marshal.SizeOf<RAWINPUTDEVICE>()))
                DebugLog?.Invoke("RawInput listener actief op C228 & C229! Druk op M1-M3 of G1-G12...");
            else
                DebugLog?.Invoke($"Fout bij registreren RawInput: {Marshal.GetLastWin32Error()}");
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == 0x00FF) ProcessRawInput(lParam);
            return IntPtr.Zero;
        }

        private void ProcessRawInput(IntPtr hRawInput)
        {
            uint dwSize = 0;
            uint headerSize = (uint)Marshal.SizeOf<RAWINPUTHEADER>();
            GetRawInputData(hRawInput, 0x10000003, IntPtr.Zero, ref dwSize, headerSize);
            if (dwSize == 0) return;

            IntPtr buffer = Marshal.AllocHGlobal((int)dwSize);
            try
            {
                if (GetRawInputData(hRawInput, 0x10000003, buffer, ref dwSize, headerSize) != dwSize)
                    return;

                RAWINPUTHEADER header = Marshal.PtrToStructure<RAWINPUTHEADER>(buffer);
                string deviceName = GetDeviceName(header.hDevice);

                bool isC229 = deviceName.Contains("PID_C229", StringComparison.OrdinalIgnoreCase);
                bool isC228 = deviceName.Contains("PID_C228", StringComparison.OrdinalIgnoreCase);
                if (!isC229 && !isC228) return;

                string tag = isC229 ? "C229" : "C228";

                if (header.dwType == 1) // RIM_TYPEKEYBOARD
                {
                    RAWKEYBOARD kb = Marshal.PtrToStructure<RAWKEYBOARD>(IntPtr.Add(buffer, (int)headerSize));
                    if (kb.Message == 0x0100) // WM_KEYDOWN
                    {
                        if (isC229 && kb.VKey >= 0x70 && kb.VKey <= 0x7B)
                        {
                            G19Key gKey = (G19Key)(kb.VKey - 0x70 + 1);
                            KeyPressed?.Invoke(gKey);
                        }
                        else if (isC229)
                        {
                            DebugLog?.Invoke($"{tag} KEY: VKey=0x{kb.VKey:X2}, MakeCode=0x{kb.MakeCode:X2}");
                        }
                    }
                }
                else if (header.dwType == 2) // RIM_TYPEHID
                {
                    RAWHID hid = Marshal.PtrToStructure<RAWHID>(IntPtr.Add(buffer, (int)headerSize));
                    int rawDataOffset = (int)headerSize + Marshal.SizeOf<RAWHID>();
                    int dataLength = (int)(hid.dwSizeHid * hid.dwCount);

                    if (dataLength > 0 && rawDataOffset + dataLength <= dwSize)
                    {
                        byte[] hidData = new byte[dataLength];
                        Marshal.Copy(IntPtr.Add(buffer, rawDataOffset), hidData, 0, dataLength);
                        DebugLog?.Invoke($"{tag} HID: {BitConverter.ToString(hidData)}");
                        ParseG19Packet(hidData);
                    }
                }
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        private static string GetDeviceName(IntPtr hDevice)
        {
            uint size = 0;
            GetRawInputDeviceInfo(hDevice, 0x20000007, IntPtr.Zero, ref size);
            if (size == 0) return string.Empty;

            IntPtr ptr = Marshal.AllocHGlobal((int)(size * 2));
            try
            {
                if (GetRawInputDeviceInfo(hDevice, 0x20000007, ptr, ref size) > 0)
                    return Marshal.PtrToStringUni(ptr) ?? string.Empty;
                return string.Empty;
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }

        private void ParseG19Packet(byte[] hidData)
        {
            if (hidData.Length >= 4 && hidData.ElementAt(0) == 0x02)
            {
                uint currentMask = (uint)(hidData.ElementAt(1) | (hidData.ElementAt(2) << 8) | (hidData.ElementAt(3) << 16));
                uint newlyPressed = currentMask & ~_previousMask;
                _previousMask = currentMask;

                if (newlyPressed != 0) FireKeysFromMask(newlyPressed);
            }
        }

        private void FireKeysFromMask(uint mask)
        {
            G19Key[] keys =
            {
                G19Key.G1, G19Key.G2, G19Key.G3, G19Key.G4, G19Key.G5, G19Key.G6,
                G19Key.G7, G19Key.G8, G19Key.G9, G19Key.G10, G19Key.G11, G19Key.G12,
                G19Key.M1, G19Key.M2, G19Key.M3, G19Key.MR
            };

            for (int i = 0; i < keys.Length; i++)
            {
                if ((mask & (1u << i)) != 0)
                    KeyPressed?.Invoke(keys.ElementAt(i));
            }
        }

        public void Dispose() => _hwndSource?.RemoveHook(WndProc);

        [DllImport("user32.dll", SetLastError = true)] private static extern bool RegisterRawInputDevices(RAWINPUTDEVICE[] pRawInputDevices, uint uiNumDevices, uint cbSize);
        [DllImport("user32.dll", SetLastError = true)] private static extern uint GetRawInputData(IntPtr hRawInput, uint uiCommand, IntPtr pData, ref uint pcbSize, uint cbSizeHeader);
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern uint GetRawInputDeviceInfo(IntPtr hDevice, uint uiCommand, IntPtr pData, ref uint pcbSize);

        [StructLayout(LayoutKind.Sequential)] private struct RAWINPUTDEVICE { public ushort usUsagePage; public ushort usUsage; public uint dwFlags; public IntPtr hwndTarget; }
        [StructLayout(LayoutKind.Sequential)] private struct RAWINPUTHEADER { public uint dwType; public uint dwSize; public IntPtr hDevice; public IntPtr wParam; }
        [StructLayout(LayoutKind.Sequential)] private struct RAWHID { public uint dwSizeHid; public uint dwCount; }
        [StructLayout(LayoutKind.Sequential)] private struct RAWKEYBOARD { public ushort MakeCode; public ushort Flags; public ushort Reserved; public ushort VKey; public uint Message; public uint ExtraInformation; }
    }
}