using System.ComponentModel.DataAnnotations;
using CrEasy.Processors;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Player.Video;
using YukkuriMovieMaker.Plugin.Effects;

namespace CrEasy.Effects;

[VideoEffect("CrEasy", ["Layout"], ["creasy", "grid", "window"], IsAviUtlSupported = false)]
public class CrEasyEffect : LayoutEffectBase
{
    public override string Label => "CrEasy";

    [Display(GroupName = "Other", Name = "Pass-through", Description = "Store X/Y in the buffer instead of moving")]
    [ToggleSlider]
    public bool PassThrough { get => passThrough; set => Set(ref passThrough, value); }
    bool passThrough;

    public override IVideoEffectProcessor CreateVideoEffect(IGraphicsDevicesAndContext devices) =>
        new CrEasyProcessor(devices, this);

    protected override IEnumerable<IAnimatable> GetAnimatables() => LayoutAnimatables();
}
