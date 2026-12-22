using System.Numerics;
using CrEasy.Core;
using CrEasy.Effects;
using YukkuriMovieMaker.Player.Video;

namespace CrEasy.Processors;

internal sealed class SubPixelOffProcessor(SubPixelOffEffect item) : PassThroughProcessor
{
    public override DrawDescription Update(EffectDescription d)
    {
        long f = d.ItemPosition.Frame, len = d.ItemDuration.Frame;
        float Ceil(YukkuriMovieMaker.Commons.Animation a) => (float)Math.Ceiling(a.GetValue(f, len, d.FPS));
        var v = new Vector3(Ceil(item.X), Ceil(item.Y), Ceil(item.Z));
        var draw = d.DrawDescription;
        return item.PassThrough
            ? OffsetBuffer.Write(draw, OffsetBuffer.Read(draw) + v)
            : OffsetBuffer.Move(draw, v);
    }
}
