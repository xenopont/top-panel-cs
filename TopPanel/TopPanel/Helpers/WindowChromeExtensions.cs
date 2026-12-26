using Windows.Graphics;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using WinRT.Interop;
using static TopPanel.Native.Constants;
using static TopPanel.Native.Functions;

namespace TopPanel.Helpers;

public static class WindowChromeExtensions
{
    extension(Window window)
    {
        public void SetupPosition()
        {
            // @todo make height configurable
            const int height = 24; // the proper virtual value
            var primaryWorkArea = DisplayArea.Primary.WorkArea;
            window.AppWindow.MoveAndResize(new RectInt32(
                primaryWorkArea.X,
                primaryWorkArea.Y,
                primaryWorkArea.Width,
                height
            ));
        }

        public void ApplyBorderless()
        {
            var appWindow = window.AppWindow;

            if (appWindow.Presenter is not OverlappedPresenter presenter)
            {
                appWindow.SetPresenter(AppWindowPresenterKind.Overlapped);
                presenter = (OverlappedPresenter)appWindow.Presenter;
            }

            presenter.IsResizable = false;
            presenter.IsMaximizable = false;
            presenter.IsMinimizable = false;
            presenter.IsAlwaysOnTop = true;
            presenter.SetBorderAndTitleBar(false, false);

            window.SystemBackdrop = null;

            var hwnd = WindowNative.GetWindowHandle(window);

            var style = GetWindowStyle(hwnd);
            style &= ~(WS_CAPTION | WS_THICKFRAME | WS_BORDER);
            SetWindowStyle(hwnd, style);

            _ = SetWindowPos(
                hwnd,
                IntPtr.Zero,
                0, 0, 0, 0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_FRAMECHANGED);

            var cornerPreference = DWMWCP_DONOTROUND;
            _ = DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref cornerPreference, sizeof(uint));

            var borderColor = DWMWA_COLOR_NONE;
            _ = DwmSetWindowAttribute(hwnd, DWMWA_BORDER_COLOR, ref borderColor, sizeof(uint));
        }
    }
}