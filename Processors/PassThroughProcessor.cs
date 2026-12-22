using Vortice.Direct2D1;
using YukkuriMovieMaker.Player.Video;

namespace CrEasy.Processors;

/// <summary>Base for effects that change only the position, not the pixels.</summary>
internal abstract class PassThroughProcessor : IVideoEffectProcessor
{
    protected ID2D1Image? Input { get; private set; }
    public ID2D1Image Output => Input ?? throw new InvalidOperationException("Input is not set");
    public void SetInput(ID2D1Image? input) => Input = input;
    public void ClearInput() => Input = null;
    public abstract DrawDescription Update(EffectDescription d);
    public void Dispose() { }
}
