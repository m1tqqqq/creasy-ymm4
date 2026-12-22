using System.ComponentModel.DataAnnotations;
using CrEasy.Processors;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Exo;
using YukkuriMovieMaker.Player.Video;
using YukkuriMovieMaker.Plugin.Effects;

namespace CrEasy.Effects;

[VideoEffect("CrEasy Integer Offset", ["Layout"], ["creasy", "pixel"], IsAviUtlSupported = false)]
public class SubPixelOffEffect : VideoEffectBase
{
    public override string Label => "CrEasy Integer Offset";

    [Display(Name = "X")]
    [AnimationSlider("F0", "px", -1000, 1000)]
    public Animation X { get; } = new(0, -10000, 10000);

    [Display(Name = "Y")]
    [AnimationSlider("F0", "px", -1000, 1000)]
    public Animation Y { get; } = new(0, -10000, 10000);

    [Display(Name = "Z")]
    [AnimationSlider("F0", "px", -1000, 1000)]
    public Animation Z { get; } = new(0, -10000, 10000);

    [Display(Name = "Pass-through", Description = "Accumulate in the buffer instead of moving")]
    [ToggleSlider]
    public bool PassThrough { get => passThrough; set => Set(ref passThrough, value); }
    bool passThrough;

    public override IVideoEffectProcessor CreateVideoEffect(IGraphicsDevicesAndContext devices) =>
        new SubPixelOffProcessor(this);

    public override IEnumerable<string> CreateExoVideoFilters(int keyFrameIndex, ExoOutputDescription d) => [];

    protected override IEnumerable<IAnimatable> GetAnimatables() => [X, Y, Z];
}
