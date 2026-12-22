using System.Numerics;
using CrEasy.Core;
using CrEasy.Effects;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Player.Video;

namespace CrEasy.Processors;

internal sealed class CrEasyProcessor(IGraphicsDevicesAndContext devices, CrEasyEffect item) : PassThroughProcessor
{
    public override DrawDescription Update(EffectDescription d)
    {
        var draw = d.DrawDescription;
        if (Input is null) return draw;

        // Like obj.getpixel(): image size without Zoom
        var b = devices.DeviceContext.GetImageLocalBounds(Input);

        // TODO: assumes d.Layer is 0-based (AviUtl is 1-based). Verify in your YMM4 version.
        var r = item.Layout(d, d.Layer + 1, b.Right - b.Left, b.Bottom - b.Top, draw.Draw.X, draw.Draw.Y);

        // TODO: verify the Z sign with the YMM4 camera; if windows come closer instead, negate r.Z.
        var result = OffsetBuffer.Move(draw, new Vector3(0, 0, (float)r.Z));

        // Each CrEasy restarts the buffer (the original sets ox = oy = oz = 0)
        var xy = new Vector3((float)r.X, (float)r.Y, 0);
        return item.PassThrough
            ? OffsetBuffer.Write(result, xy)
            : OffsetBuffer.Write(OffsetBuffer.Move(result, xy), Vector3.Zero);
    }
}
