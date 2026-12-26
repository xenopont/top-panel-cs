using System.Runtime.InteropServices;
using static TopPanel.Native.Constants;

namespace TopPanel.Native;

internal static partial class Functions
{
    internal static long GetWindowStyle(IntPtr hwnd) =>
        IntPtr.Size == 8
            ? GetWindowLongPtrW(hwnd, GWL_STYLE).ToInt64()
            : GetWindowLongW(hwnd, GWL_STYLE);

    internal static void SetWindowStyle(IntPtr hwnd, long style)
    {
        if (IntPtr.Size == 8)
            _ = SetWindowLongPtrW(hwnd, GWL_STYLE, new IntPtr(style));
        else
            _ = SetWindowLongW(hwnd, GWL_STYLE, unchecked((int)style));
    }
    
    [LibraryImport("user32.dll", SetLastError = true)]
    private static partial IntPtr GetWindowLongPtrW(IntPtr hWnd, int nIndex);

    [LibraryImport("user32.dll", SetLastError = true)]
    private static partial int GetWindowLongW(IntPtr hWnd, int nIndex);

    [LibraryImport("user32.dll", SetLastError = true)]
    private static partial IntPtr SetWindowLongPtrW(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

    [LibraryImport("user32.dll", SetLastError = true)]
    private static partial int SetWindowLongW(IntPtr hWnd, int nIndex, int dwNewLong);

    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool SetWindowPos(
        IntPtr hWnd, IntPtr hWndInsertAfter,
        int x, int y, int cx, int cy, uint uFlags);

    [LibraryImport("dwmapi.dll")]
    internal static partial int DwmSetWindowAttribute(
        IntPtr hwnd, uint dwAttribute, ref uint pvAttribute, int cbAttribute);
}