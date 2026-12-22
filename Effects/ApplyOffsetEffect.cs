using System.ComponentModel.DataAnnotations;
using CrEasy.Processors;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Exo;
using YukkuriMovieMaker.Player.Video;
using YukkuriMovieMaker.Plugin.Effects;

namespace CrEasy.Effects;

/// <summary>Final step of the background blur module: applies the accumulated offset buffer.</summary>
[VideoEffect("CrEasy Apply Offset", ["Layout"], ["creasy"], IsAviUtlSupported = false)]
public class ApplyOffsetEffect : VideoEffectBase
{
    public override string Label => "CrEasy Apply Offset";

    [Display(Name = "Apply Z too", Description = "The original applied only X/Y")]
    [ToggleSlider]
    public bool IncludeZ { get => includeZ; set => Set(ref includeZ, value); }
    bool includeZ;

    public override IVideoEffectProcessor CreateVideoEffect(IGraphicsDevicesAndContext devices) =>
        new ApplyOffsetProcessor(this);

    public override IEnumerable<string> CreateExoVideoFilters(int keyFrameIndex, ExoOutputDescription d) => [];

    protected override IEnumerable<IAnimatable> GetAnimatables() => [];
}
