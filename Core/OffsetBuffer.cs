using System.Numerics;
using YukkuriMovieMaker.Player.Video;

namespace CrEasy.Core;

/// <summary>
/// Replaces the AviUtl globals ox/oy/oz: the buffer lives in DrawDescription
/// and is passed to the following effects of the same item.
/// </summary>
public static class OffsetBuffer
{
    const string Key = "CrEasy.Offset";

    public static Vector3 Read(DrawDescription d) =>
        d.TryGetCustomValue<Vector3>(out var v, Key) ? v : Vector3.Zero;

    public static DrawDescription Write(DrawDescription d, Vector3 v) => d.SetCustomValue(v, Key);

    public static DrawDescription Move(DrawDescription d, Vector3 v) => d with { Draw = d.Draw + v };
}
