// ReSharper disable InconsistentNaming

namespace TopPanel.Native;

internal static partial class Constants
{
    internal const int GWL_STYLE = -16;

    internal const long WS_THICKFRAME = 0x00040000L;
    internal const long WS_BORDER     = 0x00800000L;
    internal const long WS_CAPTION    = 0x00C00000L;

    internal const uint SWP_NOSIZE       = 0x0001;
    internal const uint SWP_NOMOVE       = 0x0002;
    internal const uint SWP_NOZORDER     = 0x0004;
    internal const uint SWP_FRAMECHANGED = 0x0020;

    internal const uint DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    internal const uint DWMWCP_DONOTROUND = 1;
    internal const uint DWMWA_BORDER_COLOR = 34;
    internal const uint DWMWA_COLOR_NONE = 0xFFFFFFFE;
}