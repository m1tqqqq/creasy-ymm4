namespace CrEasy.Core;

public readonly record struct LayoutInput(
    LayoutMode Mode, int WindowNumber,
    double XGrid, double YGrid, double ZGrid,
    double XDeadzone, double YDeadzone,
    double ItemW, double ItemH, double ScreenW, double ScreenH,
    double ItemX, double ItemY, int Seed, int ObjectKey);

public readonly record struct LayoutResult(double X, double Y, double Z);

/// <summary>Pure math of the CrEasy module, no YMM4 dependencies.</summary>
public static class GridLayout
{
    /// <param name="layer">Layer number, AviUtl numbering (1-based).</param>
    public static int WindowNumber(bool autoLayer, int manual, int layer, int startLayer, int interval)
    {
        if (!autoLayer) return manual - 1;
        return interval > 0
            ? (int)Math.Ceiling((layer - startLayer) / (double)(interval + 1))
            : layer - startLayer;
    }

    public static LayoutResult Calculate(in LayoutInput i)
    {
        double n = i.WindowNumber;
        double edgeX = i.ScreenW / 2 - i.ItemW / 2;
        double edgeY = i.ScreenH / 2 - i.ItemH / 2;
        double left = -edgeX + i.XGrid * n, right = edgeX - i.XGrid * n;
        double top = -edgeY + i.YGrid * n, bottom = edgeY - i.YGrid * n;
        // Half-pixel shift for odd sizes to avoid resampling blur
        double halfX = i.ItemW % 2 == 1 ? 0.5 : 0;
        double halfY = i.ItemH % 2 == 1 ? 0.5 : 0;

        var (x, y) = i.Mode switch
        {
            LayoutMode.TopLeft => (left, top),
            LayoutMode.TopRight => (right, top),
            LayoutMode.BottomLeft => (left, bottom),
            LayoutMode.BottomRight => (right, bottom),
            LayoutMode.Center => (halfX, halfY),
            LayoutMode.CenterTop => (halfX, top),
            LayoutMode.CenterBottom => (halfX, bottom),
            LayoutMode.MiddleLeft => (left, halfY),
            LayoutMode.MiddleRight => (right, halfY),
            LayoutMode.Random => (
                // The "== 0" (X) / "== 1" (Y) asymmetry comes from the original
                Scatter(i.XGrid, i.Seed, i.ObjectKey, addWhenEven: false) + halfX,
                Scatter(i.YGrid, i.Seed + 1, i.ObjectKey, addWhenEven: true) + halfY),
            _ => (0d, 0d),
        };

        x = Clamp(x, i.XDeadzone, i.ScreenW, i.ItemW, i.ItemX);
        y = Clamp(y, i.YDeadzone, i.ScreenH, i.ItemH, i.ItemY);

        double z = 0;
        if (i.ZGrid > 0)
            z = i.Mode == LayoutMode.Random
                ? Scatter(i.ZGrid, i.Seed + 2, i.ObjectKey, addWhenEven: false)
                : Math.Ceiling(i.ZGrid * n * -1);

        return new(x, y, z);
    }

    static double Clamp(double offset, double deadzone, double screen, double item, double position)
    {
        if (deadzone < 0) return Math.Min(offset, screen / 2 + deadzone - item / 2 - position);
        if (deadzone > 0) return Math.Max(offset, -screen / 2 + deadzone + item / 2 - position);
        return offset;
    }

    static double Scatter(double grid, int seed, int key, bool addWhenEven)
    {
        int range = (int)Math.Abs(grid);
        int v = Random(-range, range, seed, key);
        bool even = (v & 1) == 0; // same as Lua %, also works for negative numbers
        return v + (even == addWhenEven ? grid : -grid);
    }

    /// <summary>
    /// Deterministic stand-in for obj.rand(min, max, seed, 0). The AviUtl sequence is not reproduced,
    /// so the same seed gives a different scatter.
    /// </summary>
    static int Random(int min, int max, int seed, int key)
    {
        unchecked
        {
            uint h = (uint)seed * 0x9E3779B1u ^ (uint)key * 0x85EBCA77u;
            h ^= h >> 16; h *= 0x7FEB352Du; h ^= h >> 15; h *= 0x846CA68Bu; h ^= h >> 16;
            return min + (int)(h % (uint)(max - min + 1));
        }
    }
}
