using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static Lectsave.Texts;

namespace Lectsave;

/// <summary>How large the video is. Every size is 16:9.</summary>
internal sealed class Resolution
{
    /// <summary>Sharp enough for text, plays everywhere, and any computer can record it.</summary>
    public const int Usual = 1080;

    private Resolution(int height) => Height = height;

    public int Height { get; }

    public string Name => Height switch
    {
        720 => T("720p (smaller file)", "720p (küçük dosya)"),
        Usual => T("1080p (recommended)", "1080p (önerilen)"),
        1440 => "1440p (2K)",
        _ => "2160p (4K)",
    };

    /// <summary>What a screen reader says for an entry of the list.</summary>
    public override string ToString() => Name;

    /// <summary>
    /// The sizes that make sense for a screen. Larger ones than the screen itself would only make larger files, and
    /// above 1080p an ordinary processor is too slow without the help of the graphics card.
    /// </summary>
    public static List<Resolution> For(Display? display) =>
        new[] { 720, Usual, 1440, 2160 }
            .Where(height => height <= Usual || Encoder.IsHardware && display != null
                && (display.Height >= height || display.Width >= WidthOf(height)))
            .Select(height => new Resolution(height)).ToList();

    public static int WidthOf(int height) => height * 16 / 9;

    /// <summary>The size the user picked last. It stays the choice even while a smaller screen does not offer it.</summary>
    public static int Preferred
    {
        get
        {
            try
            {
                return int.TryParse(File.ReadAllText(Payload.ResolutionPath), out int height) ? height : Usual;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return Usual;
            }
        }
        set
        {
            try
            {
                File.WriteAllText(Payload.ResolutionPath, value.ToString());
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // The choice then lasts until the window refreshes its lists.
            }
        }
    }
}
