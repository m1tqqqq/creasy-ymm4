using System.Numerics;
using CrEasy.Core;
using CrEasy.Effects;
using YukkuriMovieMaker.Player.Video;

namespace CrEasy.Processors;

internal sealed class ApplyOffsetProcessor(ApplyOffsetEffect item) : PassThroughProcessor
{
    public override DrawDescription Update(EffectDescription d)
    {
        var v = OffsetBuffer.Read(d.DrawDescription);
        if (!item.IncludeZ) v.Z = 0;
        return OffsetBuffer.Write(OffsetBuffer.Move(d.DrawDescription, v), Vector3.Zero);
    }
}
