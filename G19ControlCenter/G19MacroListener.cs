using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;

namespace G19ControlCenter
{
    public enum G19Key
    {
        None,
        G1, G2, G3, G4, G5, G6, G7, G8, G9, G10, G11, G12,
        M1, M2, M3, MR,
        LcdSettings, LcdDisplay, LcdMenu, LcdCancel, LcdUp, LcdDown, LcdLeft, LcdRight, LcdOk
    }

    public class G19MacroListener : IDisposable
    {
        public event Action<G19Key>? KeyPressed;
        public event Action<byte[]>? RawPacketReceived; // Handig voor debugging!

        private CancellationTokenSource? _cts;

        public void Start()
        {
            _cts = new CancellationTokenSource();
            Task.Run(() => ListenLoop(_cts.Token));
        }

        private void ListenLoop(CancellationToken token)
        {
            // Zoek de speciale G-toetsen HID-interface van de G19 (VID_046D, PID_C228 of C229, MI_01)
            string? hidPath = FindG19MacroInterfacePath();
            if (hidPath == null) return;

            using SafeFileHandle handle = CreateFile(
                hidPath,
                0x80000000, // GENERIC_READ
                0x03,       // FILE_SHARE_READ | FILE_SHARE_WRITE
                IntPtr.Zero,
                3,          // OPEN_EXISTING
                0x40000000, // FILE_FLAG_OVERLAPPED
                IntPtr.Zero);

            if (handle.IsInvalid) return;

            using var stream = new FileStream(handle, FileAccess.Read, 64, isAsync: true);
            byte[] buffer = new byte[64];
            uint previousGKeysMask = 0;

            while (!token.IsCancellationRequested)
            {
                try
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead <= 0) continue;

                    // Stuur ruwe data door zodat we in de UI kunnen zien welke knop exact binnenkomt
                    byte[] packet = new byte[bytesRead];
                    Array.Copy(buffer, packet, bytesRead);
                    RawPacketReceived?.Invoke(packet);

                    // Report ID 0x02 bevat de G-toetsen & M-toetsen op de Logitech G19
                    if (buffer[0] == 0x02 && bytesRead >= 4)
                    {
                        uint currentMask = (uint)(buffer[1] | (buffer[2] << 8) | (buffer[3] << 16));
                        uint newlyPressed = currentMask & ~previousGKeysMask;
                        previousGKeysMask = currentMask;

                        if (newlyPressed != 0)
                        {
                            ParseAndFireKey(newlyPressed);
                        }
                    }
                }
                catch
                {
                    Thread.Sleep(500);
                }
            }
        }

        private void ParseAndFireKey(uint mask)
        {
            // Bitmask mapping van de Logitech G19 G- en M-toetsen
            if ((mask & (1 << 0)) != 0) KeyPressed?.Invoke(G19Key.G1);
            if ((mask & (1 << 1)) != 0) KeyPressed?.Invoke(G19Key.G2);
            if ((mask & (1 << 2)) != 0) KeyPressed?.Invoke(G19Key.G3);
            if ((mask & (1 << 3)) != 0) KeyPressed?.Invoke(G19Key.G4);
            if ((mask & (1 << 4)) != 0) KeyPressed?.Invoke(G19Key.G5);
            if ((mask & (1 << 5)) != 0) KeyPressed?.Invoke(G19Key.G6);
            if ((mask & (1 << 6)) != 0) KeyPressed?.Invoke(G19Key.G7);
            if ((mask & (1 << 7)) != 0) KeyPressed?.Invoke(G19Key.G8);
            if ((mask & (1 << 8)) != 0) KeyPressed?.Invoke(G19Key.G9);
            if ((mask & (1 << 9)) != 0) KeyPressed?.Invoke(G19Key.G10);
            if ((mask & (1 << 10)) != 0) KeyPressed?.Invoke(G19Key.G11);
            if ((mask & (1 << 11)) != 0) KeyPressed?.Invoke(G19Key.G12);

            if ((mask & (1 << 12)) != 0) KeyPressed?.Invoke(G19Key.M1);
            if ((mask & (1 << 13)) != 0) KeyPressed?.Invoke(G19Key.M2);
            if ((mask & (1 << 14)) != 0) KeyPressed?.Invoke(G19Key.M3);
            if ((mask & (1 << 15)) != 0) KeyPressed?.Invoke(G19Key.MR);
        }

        private static string? FindG19MacroInterfacePath()
        {
            HidD_GetHidGuid(out Guid hidGuid);
            IntPtr deviceInfoSet = SetupDiGetClassDevs(ref hidGuid, IntPtr.Zero, IntPtr.Zero, 0x02 | 0x10);
            if (deviceInfoSet == IntPtr.Zero) return null;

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
                            // De G-toetsen zitten op MI_01 van PID_C228 of PID_C229
                            if (path != null &&
                                path.Contains("vid_046d", StringComparison.OrdinalIgnoreCase) &&
                                (path.Contains("pid_c228", StringComparison.OrdinalIgnoreCase) || path.Contains("pid_c229", StringComparison.OrdinalIgnoreCase)) &&
                                path.Contains("mi_01", StringComparison.OrdinalIgnoreCase))
                            {
                                return path;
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

            return null;
        }

        public void Dispose()
        {
            _cts?.Cancel();
        }

        #region Windows HID P/Invoke
        [DllImport("hid.dll", SetLastError = true)]
        private static extern void HidD_GetHidGuid(out Guid hidGuid);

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