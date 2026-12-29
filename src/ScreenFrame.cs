using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;

namespace Lectsave;

/// <summary>A red frame around the chosen screen, so that the user sees which one it is. Clicks pass through it.</summary>
internal sealed class ScreenFrame : Window
{
    public ScreenFrame()
    {
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        ShowInTaskbar = false;
        ShowActivated = false;
        Focusable = false;
        Topmost = true;
        Content = new Border { BorderThickness = new Thickness(8), BorderBrush = (Brush)Application.Current.FindResource("Record") };
    }

    public void ShowAround(Display display)
    {
        IntPtr handle = new WindowInteropHelper(this).EnsureHandle();
        Native.MakeClickThrough(handle);
        // On the way to a screen with another scale, Windows changes the size. The second time it is there already.
        Native.Place(handle, display.Left, display.Top, display.Width, display.Height);
        Show();
        Native.Place(handle, display.Left, display.Top, display.Width, display.Height);
    }
}
