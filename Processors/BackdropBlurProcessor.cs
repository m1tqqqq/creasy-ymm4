using System.Numerics;
using CrEasy.Core;
using CrEasy.Effects;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Player.Video;
using D2D = Vortice.Direct2D1.Effects;

namespace CrEasy.Processors;

/// <summary>
/// Graph: input -> blur -> monochrome -> AlphaMask(shape) -> composite over input.
/// Shape: (rectangle or file) intersected with the window area, then rotated and translated.
/// </summary>
/// <remarks>
/// TODO: assumes the Effect item input is the whole frame with (0,0) at the center
/// (like obj.load("framebuffer")). Adjust here if your YMM4 version differs.
/// Alternative without an Effect item: a copy of the background item with this effect above the original.
/// </remarks>
internal sealed class BackdropBlurProcessor : IVideoEffectProcessor
{
    readonly BackdropBlurEffect item;
    readonly DisposeCollector disposer = new();
    readonly D2D.GaussianBlur blur;
    readonly D2D.ColorMatrix mono;
    readonly D2D.Flood flood;
    readonly D2D.Crop rect, window;
    readonly D2D.AffineTransform2D center, place;
    readonly D2D.AlphaMask trim, apply;
    readonly D2D.Composite composite;
    readonly ID2D1Image trimOut, rectOut, floodOut, centerOut, windowOut;
    readonly MaskBitmap mask;

    public ID2D1Image Output { get; }

    public BackdropBlurProcessor(IGraphicsDevicesAndContext devices, BackdropBlurEffect item)
    {
        this.item = item;
        var dc = devices.DeviceContext;
        T Add<T>(T o) where T : IDisposable { disposer.Collect(o); return o; }
        // Every Output obtained must be disposed separately from its effect
        ID2D1Image Out(ID2D1Effect e) => Add(e.Output);

        mask = Add(new MaskBitmap(devices));
        blur = Add(new D2D.GaussianBlur(dc));
        blur.BorderMode = BorderMode.Hard;
        mono = Add(new D2D.ColorMatrix(dc));
        flood = Add(new D2D.Flood(dc));
        flood.Color = new Color4(1f, 1f, 1f, 1f);
        rect = Add(new D2D.Crop(dc));
        window = Add(new D2D.Crop(dc));
        center = Add(new D2D.AffineTransform2D(dc));
        place = Add(new D2D.AffineTransform2D(dc));
        trim = Add(new D2D.AlphaMask(dc));
        apply = Add(new D2D.AlphaMask(dc));
        composite = Add(new D2D.Composite(dc));

        floodOut = Out(flood);
        rect.SetInput(0, floodOut, true);
        rectOut = Out(rect);
        centerOut = Out(center);
        trimOut = Out(trim);
        windowOut = Out(window);
        var blurOut = Out(blur);
        mono.SetInput(0, blurOut, true);
        var monoOut = Out(mono);
        var placeOut = Out(place);
        place.SetInput(0, windowOut, true);
        apply.SetInput(0, monoOut, true);
        apply.SetInput(1, placeOut, true);
        var applyOut = Out(apply);
        composite.SetInput(1, applyOut, true);
        Output = Out(composite);
    }

    public void SetInput(ID2D1Image? image)
    {
        blur.SetInput(0, image, true);
        composite.SetInput(0, image, true);
    }

    public void ClearInput() => SetInput(null);

    public DrawDescription Update(EffectDescription d)
    {
        long f = d.ItemPosition.Frame, len = d.ItemDuration.Frame;
        float V(Animation a) => (float)a.GetValue(f, len, d.FPS);

        float w = V(item.Width), h = V(item.Height), x = V(item.X), y = V(item.Y);
        float power = V(item.BlurPower), color = V(item.ColorPower);

        if (item.UseLayout)
        {
            var r = item.Layout(d, (int)Math.Round(V(item.TargetLayer)), w, h, x, y);
            x += (float)r.X;
            y += (float)r.Y;
            // TODO: window Z/perspective is ignored here (flat mask in screen coordinates)
        }

        blur.StandardDeviation = BlurMath.Sigma(power);
        mono.Matrix = BlurMath.Monochrome(color, item.BlurColor);

        // Offset and trim apply only in Lightweight / Alternative mask modes, as in the original
        bool region = item.Limit || item.AltMask;
        float ox = region ? V(item.OffsetX) : 0, oy = region ? V(item.OffsetY) : 0;
        float rw = Math.Max(0, w - (region ? V(item.TrimX) : 0));
        float rh = Math.Max(0, h - (region ? V(item.TrimY) : 0));
        rect.Rectangle = new Vector4(ox - rw / 2, oy - rh / 2, ox + rw / 2, oy + rh / 2);

        mask.Load(item.AltMask ? "" : item.MaskPath);
        if (mask.Bitmap is { } bitmap)
        {
            var s = bitmap.Size;
            center.SetInput(0, bitmap, true);
            center.TransformMatrix = Matrix3x2.CreateTranslation(-s.Width / 2, -s.Height / 2);
            trim.SetInput(0, centerOut, true);
            trim.SetInput(1, rectOut, true);
            window.SetInput(0, trimOut, true);
        }
        else
        {
            center.SetInput(0, null, true);
            trim.SetInput(0, null, true);
            trim.SetInput(1, null, true);
            window.SetInput(0, rectOut, true);
        }
        window.Rectangle = new Vector4(-w / 2, -h / 2, w / 2, h / 2);

        place.TransformMatrix =
            Matrix3x2.CreateRotation(V(item.Angle) * MathF.PI / 180) * Matrix3x2.CreateTranslation(x, y);

        return d.DrawDescription;
    }

    public void Dispose()
    {
        // Detach inputs first, then dispose
        SetInput(null);
        rect.SetInput(0, null, true);
        center.SetInput(0, null, true);
        trim.SetInput(0, null, true);
        trim.SetInput(1, null, true);
        window.SetInput(0, null, true);
        place.SetInput(0, null, true);
        mono.SetInput(0, null, true);
        apply.SetInput(0, null, true);
        apply.SetInput(1, null, true);
        composite.SetInput(1, null, true);
        disposer.DisposeAndClear();
    }
}
