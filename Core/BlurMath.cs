using Vortice.Mathematics;
using Vortice.Direct2D1;
using System.Numerics;

namespace CrEasy.Core;

public static class BlurMath
{
    // TODO: the AviUtl blur range is not a Gaussian sigma. r/2 is a visual approximation; tune against a reference.
    public static float Sigma(double aviutlRange) => (float)(aviutlRange / 2);

    /// <summary>Monochrome without luminance preservation: mix(rgb, luma * color, strength).</summary>
    public static Matrix5x4 Monochrome(double strength, System.Windows.Media.Color c)
    {
        float s = (float)Math.Clamp(strength / 100, 0, 1);
        float r = c.R / 255f * s, g = c.G / 255f * s, b = c.B / 255f * s, k = 1 - s;
        const float lr = 0.299f, lg = 0.587f, lb = 0.114f;
        return new Matrix5x4
        {
            M11 = k + lr * r, M12 = lr * g,     M13 = lr * b,
            M21 = lg * r,     M22 = k + lg * g, M23 = lg * b,
            M31 = lb * r,     M32 = lb * g,     M33 = k + lb * b,
            M44 = 1,
        };
    }
}
