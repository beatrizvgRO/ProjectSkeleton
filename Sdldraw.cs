using Silk.NET.SDL;
namespace TheAdventure;
//MAde with ia:
public static unsafe class SdlDraw{

    public static void FillRect(Sdl sdl, Renderer* r,
                                 int x, int y, int w, int h,
                                 byte red, byte green, byte blue, byte alpha = 255)
    {
        sdl.SetRenderDrawColor(r, red, green, blue, alpha);
        for (int row = y; row < y + h; row++)
            sdl.RenderDrawLine(r, x, row, x + w - 1, row);
    }

    // ── Outlined rectangle ────────────────────────────────────────────────

    public static void DrawRect(Sdl sdl, Renderer* r,
                                 int x, int y, int w, int h,
                                 byte red, byte green, byte blue, byte alpha = 255)
    {
        sdl.SetRenderDrawColor(r, red, green, blue, alpha);
        sdl.RenderDrawLine(r, x,         y,         x + w - 1, y);
        sdl.RenderDrawLine(r, x,         y + h - 1, x + w - 1, y + h - 1);
        sdl.RenderDrawLine(r, x,         y,         x,         y + h - 1);
        sdl.RenderDrawLine(r, x + w - 1, y,         x + w - 1, y + h - 1);
    }

    // ── Filled circle (mid-point algorithm) ───────────────────────────────

    public static void FillCircle(Sdl sdl, Renderer* r,
                                   int cx, int cy, int radius,
                                   byte red, byte green, byte blue, byte alpha = 255)
    {
        sdl.SetRenderDrawColor(r, red, green, blue, alpha);
        int x = radius, y = 0, err = 0;
        while (x >= y)
        {
            sdl.RenderDrawLine(r, cx - x, cy + y, cx + x, cy + y);
            sdl.RenderDrawLine(r, cx - x, cy - y, cx + x, cy - y);
            sdl.RenderDrawLine(r, cx - y, cy + x, cx + y, cy + x);
            sdl.RenderDrawLine(r, cx - y, cy - x, cx + y, cy - x);
            y++;
            if (err <= 0)       { err += 2 * y + 1; }
            if (err > 0) { x--; err -= 2 * x + 1; }
        }
    }

    // ── Simple bitmap font (4×5 glyphs, big-pixel style) ─────────────────
    // Each glyph is 5 rows × 4 columns, packed as 5 ints (row-major, msb=left).

    private static readonly Dictionary<char, int[]> Font = BuildFont();

    private static Dictionary<char, int[]> BuildFont() => new()
    {
        ['0'] = [0b1110, 0b1010, 0b1010, 0b1010, 0b1110],
        ['1'] = [0b0100, 0b1100, 0b0100, 0b0100, 0b1110],
        ['2'] = [0b1110, 0b0010, 0b1110, 0b1000, 0b1110],
        ['3'] = [0b1110, 0b0010, 0b0110, 0b0010, 0b1110],
        ['4'] = [0b1010, 0b1010, 0b1110, 0b0010, 0b0010],
        ['5'] = [0b1110, 0b1000, 0b1110, 0b0010, 0b1110],
        ['6'] = [0b1110, 0b1000, 0b1110, 0b1010, 0b1110],
        ['7'] = [0b1110, 0b0010, 0b0100, 0b0100, 0b0100],
        ['8'] = [0b1110, 0b1010, 0b1110, 0b1010, 0b1110],
        ['9'] = [0b1110, 0b1010, 0b1110, 0b0010, 0b1110],
        [':'] = [0b0000, 0b0100, 0b0000, 0b0100, 0b0000],
        [' '] = [0b0000, 0b0000, 0b0000, 0b0000, 0b0000],
        ['-'] = [0b0000, 0b0000, 0b1110, 0b0000, 0b0000],
        ['A'] = [0b0100, 0b1010, 0b1110, 0b1010, 0b1010],
        ['B'] = [0b1100, 0b1010, 0b1100, 0b1010, 0b1100],
        ['C'] = [0b0110, 0b1000, 0b1000, 0b1000, 0b0110],
        ['D'] = [0b1100, 0b1010, 0b1010, 0b1010, 0b1100],
        ['E'] = [0b1110, 0b1000, 0b1110, 0b1000, 0b1110],
        ['F'] = [0b1110, 0b1000, 0b1100, 0b1000, 0b1000],
        ['G'] = [0b0110, 0b1000, 0b1010, 0b1010, 0b0110],
        ['H'] = [0b1010, 0b1010, 0b1110, 0b1010, 0b1010],
        ['I'] = [0b1110, 0b0100, 0b0100, 0b0100, 0b1110],
        ['L'] = [0b1000, 0b1000, 0b1000, 0b1000, 0b1110],
        ['M'] = [0b1010, 0b1110, 0b1110, 0b1010, 0b1010],
        ['N'] = [0b1010, 0b1110, 0b1110, 0b1110, 0b1010],
        ['O'] = [0b0100, 0b1010, 0b1010, 0b1010, 0b0100],
        ['P'] = [0b1100, 0b1010, 0b1100, 0b1000, 0b1000],
        ['R'] = [0b1100, 0b1010, 0b1100, 0b1010, 0b1010],
        ['S'] = [0b0110, 0b1000, 0b0100, 0b0010, 0b1100],
        ['T'] = [0b1110, 0b0100, 0b0100, 0b0100, 0b0100],
        ['U'] = [0b1010, 0b1010, 0b1010, 0b1010, 0b0100],
        ['W'] = [0b1010, 0b1010, 0b1110, 0b1110, 0b1010],
        ['X'] = [0b1010, 0b1010, 0b0100, 0b1010, 0b1010],
        ['Y'] = [0b1010, 0b1010, 0b0100, 0b0100, 0b0100],
        ['Z'] = [0b1110, 0b0010, 0b0100, 0b1000, 0b1110],
        ['!'] = [0b0100, 0b0100, 0b0100, 0b0000, 0b0100],
        ['K'] = [0b1010, 0b1010, 0b1100, 0b1010, 0b1010],
        ['V'] = [0b1010, 0b1010, 0b1010, 0b0100, 0b0100],
        ['J'] = [0b0010, 0b0010, 0b0010, 0b1010, 0b0100],
        ['Q'] = [0b0100, 0b1010, 0b1010, 0b1110, 0b0110],
    };

    /// <summary>Draws a big-pixel string. scale=4 → each pixel is 4×4 screen pixels.</summary>
    public static void DrawText(Sdl sdl, Renderer* r,
                                 string text, int x, int y, int scale,
                                 byte red, byte green, byte blue)
    {
        sdl.SetRenderDrawColor(r, red, green, blue, 255);
        int cx = x;
        foreach (char ch in text.ToUpperInvariant())
        {
            if (Font.TryGetValue(ch, out var rows))
            {
                for (int row = 0; row < rows.Length; row++)
                {
                    for (int col = 3; col >= 0; col--)
                    {
                        if ((rows[row] & (1 << col)) != 0)
                        {
                            int px = cx + (3 - col) * scale;
                            int py = y  + row        * scale;
                            // Draw scale×scale filled pixel block using scan-lines
                            for (int dy = 0; dy < scale; dy++)
                                sdl.RenderDrawLine(r, px, py + dy, px + scale - 1, py + dy);
                        }
                    }
                }
            }
            cx += 5 * scale; // 4 cols + 1 gap
        }
    }
}