using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace KDSSample.Services
{
    /// <summary>
    /// Encapsulates RawInput keyboard registration and device-specific key remapping.
    /// </summary>
    public sealed class RawInputKeyboardRemapper
    {
        public const int WmInput = 0x00FF;

        private const int RidInput = 0x10000003;
        private const int RidiDeviceName = 0x20000007;
        private const int RimTypeKeyboard = 1;
        private const ushort RiKeyBreak = 0x0001;

        private readonly string _targetDeviceId;
        private readonly IDictionary<int, Keys> _mapping;
        private readonly ISet<int> _fallbackKeysWhenDeviceEmpty;

        public RawInputKeyboardRemapper(
            string targetDeviceId,
            IDictionary<int, Keys> mapping,
            ISet<int> fallbackKeysWhenDeviceEmpty)
        {
            _targetDeviceId = targetDeviceId ?? string.Empty;
            _mapping = mapping ?? new Dictionary<int, Keys>();
            _fallbackKeysWhenDeviceEmpty = fallbackKeysWhenDeviceEmpty ?? new HashSet<int>();
        }

        public void Register(IntPtr handle)
        {
            var devices = new[]
            {
                new RAWINPUTDEVICE
                {
                    usUsagePage = 0x01,
                    usUsage = 0x06,
                    dwFlags = 0,
                    hwndTarget = handle
                }
            };

            RegisterRawInputDevices(devices, (uint)devices.Length, (uint)Marshal.SizeOf(typeof(RAWINPUTDEVICE)));
        }

        public bool TryMapInput(IntPtr lParam, out Keys sourceKey, out Keys mappedKey)
        {
            sourceKey = Keys.None;
            mappedKey = Keys.None;

            uint dwSize = 0;
            var headerSize = (uint)Marshal.SizeOf(typeof(RAWINPUTHEADER));
            GetRawInputData(lParam, RidInput, IntPtr.Zero, ref dwSize, headerSize);
            if (dwSize == 0)
            {
                return false;
            }

            var buffer = Marshal.AllocHGlobal((int)dwSize);
            try
            {
                if (GetRawInputData(lParam, RidInput, buffer, ref dwSize, headerSize) != dwSize)
                {
                    return false;
                }

                var raw = (RAWINPUT)Marshal.PtrToStructure(buffer, typeof(RAWINPUT));
                if (raw.header.dwType != RimTypeKeyboard)
                {
                    return false;
                }

                if ((raw.keyboard.Flags & RiKeyBreak) == RiKeyBreak)
                {
                    return false;
                }

                var sourceVKey = raw.keyboard.VKey;
                sourceKey = (Keys)sourceVKey;

                if (!_mapping.TryGetValue(sourceVKey, out mappedKey))
                {
                    return false;
                }

                var deviceName = GetRawInputDeviceName(raw.header.hDevice);
                var isTargetDevice = IsTargetMappingDeviceName(deviceName, _targetDeviceId);

                // Some HID keyboard emulators report empty device name in RawInput.
                if (!isTargetDevice && string.IsNullOrWhiteSpace(deviceName) && _fallbackKeysWhenDeviceEmpty.Contains(sourceVKey))
                {
                    isTargetDevice = true;
                }

                if (!isTargetDevice)
                {
                    return false;
                }

                // Keep same-key mappings (e.g. 0-9) on the regular keyboard flow.
                if (mappedKey == sourceKey)
                {
                    return false;
                }

                return true;
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        private static bool IsTargetMappingDeviceName(string deviceName, string targetDeviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceName))
            {
                return false;
            }

            var normalizedName = NormalizeDeviceIdLikeText(deviceName);
            var normalizedTarget = NormalizeDeviceIdLikeText(targetDeviceId);

            if (ContainsIgnoreCase(normalizedName, normalizedTarget))
            {
                return true;
            }

            // RawInput device path may vary by collection/instance, use VID/PID fallback.
            return ContainsIgnoreCase(normalizedName, "VID_0F39&PID_0203");
        }

        private static bool ContainsIgnoreCase(string source, string target)
        {
            return source?.IndexOf(target, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string GetRawInputDeviceName(IntPtr deviceHandle)
        {
            uint pcbSize = 0;
            GetRawInputDeviceInfo(deviceHandle, RidiDeviceName, IntPtr.Zero, ref pcbSize);
            if (pcbSize == 0)
            {
                return string.Empty;
            }

            var sb = new StringBuilder((int)pcbSize);
            if (GetRawInputDeviceInfo(deviceHandle, RidiDeviceName, sb, ref pcbSize) <= 0)
            {
                return string.Empty;
            }

            return sb.ToString();
        }

        private static string NormalizeDeviceIdLikeText(string raw)
        {
            return raw
                .Replace("#", "\\")
                .Replace("\"", string.Empty)
                .Replace("\n", string.Empty)
                .Replace("\r", string.Empty)
                .Replace("?", string.Empty)
                .Trim()
                .ToUpperInvariant();
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RAWINPUTDEVICE
        {
            public ushort usUsagePage;
            public ushort usUsage;
            public uint dwFlags;
            public IntPtr hwndTarget;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RAWINPUTHEADER
        {
            public int dwType;
            public int dwSize;
            public IntPtr hDevice;
            public IntPtr wParam;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RAWKEYBOARD
        {
            public ushort MakeCode;
            public ushort Flags;
            public ushort Reserved;
            public ushort VKey;
            public uint Message;
            public uint ExtraInformation;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RAWINPUT
        {
            public RAWINPUTHEADER header;
            public RAWKEYBOARD keyboard;
        }

        [DllImport("User32.dll", SetLastError = true)]
        private static extern bool RegisterRawInputDevices([In] RAWINPUTDEVICE[] pRawInputDevices, uint uiNumDevices, uint cbSize);

        [DllImport("User32.dll", SetLastError = true)]
        private static extern uint GetRawInputData(IntPtr hRawInput, int uiCommand, IntPtr pData, ref uint pcbSize, uint cbSizeHeader);

        [DllImport("User32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern uint GetRawInputDeviceInfo(IntPtr hDevice, int uiCommand, StringBuilder pData, ref uint pcbSize);

        [DllImport("User32.dll", SetLastError = true)]
        private static extern uint GetRawInputDeviceInfo(IntPtr hDevice, int uiCommand, IntPtr pData, ref uint pcbSize);
    }
}
