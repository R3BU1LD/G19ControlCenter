using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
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
        private readonly List<CancellationTokenSource> _hidTokens = new();
        private uint _previousMask = 0;

        public void AttachToWindow(Window window)
        {
            // 1. RawInput voor G1-G12 (F1-F12 op PID_C229)
            var helper = new WindowInteropHelper(window);
            IntPtr hwnd = helper.EnsureHandle();

            _hwndSource = HwndSource.FromHwnd(hwnd);
            _hwndSource?.AddHook(WndProc);

            var rid = new[]
            {
                new RAWINPUTDEVICE { usUsagePage = 0x0001, usUsage = 0x0006, dwFlags = 0x00000100, hwndTarget = hwnd }
            };
            RegisterRawInputDevices(rid, 1, (uint)Marshal.SizeOf<RAWINPUTDEVICE>());

            // 2. Directe HID-reader voor M1, M2, M3 en MR op PID_C229
            StartDirectHidReaders();
        }

        private void StartDirectHidReaders()
        {
            HidD_GetHidGuid(out Guid hidGuid);
            IntPtr deviceInfoSet = SetupDiGetClassDevs(ref hidGuid, IntPtr.Zero, IntPtr.Zero, 0x02 | 0x10);
            if (deviceInfoSet == IntPtr.Zero) return;

            int openedCount = 0;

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
                            if (path != null &&
                                path.Contains("vid_046d", StringComparison.OrdinalIgnoreCase) &&
                                path.Contains("pid_c229", StringComparison.OrdinalIgnoreCase))
                            {
                                SafeFileHandle handle = CreateFile(path, 0x80000000, 0x03, IntPtr.Zero, 3, 0x40000000, IntPtr.Zero);
                                if (!handle.IsInvalid)
                                {
                                    openedCount++;
                                    var cts = new CancellationTokenSource();
                                    _hidTokens.Add(cts);
                                    _ = Task.Run(() => ReadHidLoopAsync(handle, cts.Token));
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

            DebugLog?.Invoke($"Direct HID luistert op {openedCount} C229-kanaal/kanalen voor M1-M3...");
        }

        private async Task ReadHidLoopAsync(SafeFileHandle handle, CancellationToken token)
        {
            using (handle)
            using (var stream = new FileStream(handle, FileAccess.Read, 64, isAsync: true))
            {
                byte[] buffer = new byte[64];
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, token);
                        if (bytesRead > 0)
                        {
                            byte[] packet = buffer.Take(bytesRead).ToArray();
                            DebugLog?.Invoke($"C229 HID ({bytesRead}B): {BitConverter.ToString(packet)}");
                            ParseG19Packet(packet);
                        }
                    }
                    catch (OperationCanceledException) { break; }
                    catch { break; }
                }
            }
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
                if (header.dwType != 1) return; // Alleen keyboard (G1-G12)

                string deviceName = GetDeviceName(header.hDevice);
                if (!deviceName.Contains("PID_C229", StringComparison.OrdinalIgnoreCase)) return;

                RAWKEYBOARD kb = Marshal.PtrToStructure<RAWKEYBOARD>(IntPtr.Add(buffer, (int)headerSize));
                if (kb.Message == 0x0100 && kb.VKey >= 0x70 && kb.VKey <= 0x7B)
                {
                    KeyPressed?.Invoke((G19Key)(kb.VKey - 0x70 + 1));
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
                return GetRawInputDeviceInfo(hDevice, 0x20000007, ptr, ref size) > 0
                    ? Marshal.PtrToStringUni(ptr) ?? string.Empty
                    : string.Empty;
            }
            finally { Marshal.FreeHGlobal(ptr); }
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

        public void Dispose()
        {
            _hwndSource?.RemoveHook(WndProc);
            foreach (var cts in _hidTokens)
            {
                cts.Cancel();
                cts.Dispose();
            }
            _hidTokens.Clear();
        }

        [DllImport("user32.dll", SetLastError = true)] private static extern bool RegisterRawInputDevices(RAWINPUTDEVICE[] pRawInputDevices, uint uiNumDevices, uint cbSize);
        [DllImport("user32.dll", SetLastError = true)] private static extern uint GetRawInputData(IntPtr hRawInput, uint uiCommand, IntPtr pData, ref uint pcbSize, uint cbSizeHeader);
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern uint GetRawInputDeviceInfo(IntPtr hDevice, uint uiCommand, IntPtr pData, ref uint pcbSize);
        [DllImport("hid.dll", SetLastError = true)] private static extern void HidD_GetHidGuid(out Guid hidGuid);
        [DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)] private static extern IntPtr SetupDiGetClassDevs(ref Guid classGuid, IntPtr enumerator, IntPtr hwndParent, uint flags);
        [DllImport("setupapi.dll", SetLastError = true)] private static extern bool SetupDiEnumDeviceInterfaces(IntPtr deviceInfoSet, IntPtr deviceInfoData, ref Guid interfaceClassGuid, uint memberIndex, ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData);
        [DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)] private static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr deviceInfoSet, ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData, IntPtr deviceInterfaceDetailData, uint deviceInterfaceDetailDataSize, out uint requiredSize, IntPtr deviceInfoData);
        [DllImport("setupapi.dll", SetLastError = true)] private static extern bool SetupDiDestroyDeviceInfoList(IntPtr deviceInfoSet);
        
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)] private static extern SafeFileHandle CreateFile(string lpFileName, uint dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, IntPtr hTemplateFile);
        [StructLayout(LayoutKind.Sequential)] private struct RAWINPUTDEVICE { public ushort usUsagePage; public ushort usUsage; public uint dwFlags; public IntPtr hwndTarget; }
        [StructLayout(LayoutKind.Sequential)] private struct RAWINPUTHEADER { public uint dwType; public uint dwSize; public IntPtr hDevice; public IntPtr wParam; }
        [StructLayout(LayoutKind.Sequential)] private struct RAWKEYBOARD { public ushort MakeCode; public ushort Flags; public ushort Reserved; public ushort VKey; public uint Message; public uint ExtraInformation; }
        [StructLayout(LayoutKind.Sequential)] private struct SP_DEVICE_INTERFACE_DATA { public int cbSize; public Guid InterfaceClassGuid; public int Flags; public IntPtr Reserved; }
    }
}