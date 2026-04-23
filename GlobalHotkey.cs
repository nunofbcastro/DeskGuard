using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace DeskGuard
{
    public class GlobalHotkey
    {
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_SHIFT = 0x0004;
        public const uint MOD_WIN = 0x0008;

        private IntPtr _hWnd;
        private int _id;

        public GlobalHotkey(int modifier, int key, IntPtr hWnd)
        {
            _hWnd = hWnd;
            _id = this.GetHashCode();
            if (!RegisterHotKey(_hWnd, _id, (uint)modifier, (uint)key))
            {
                // Poderia lançar erro, mas vamos falhar silenciosamente por agora
            }
        }

        public void Unregister()
        {
            UnregisterHotKey(_hWnd, _id);
        }
    }
}
