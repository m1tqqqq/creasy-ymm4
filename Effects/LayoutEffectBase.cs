using System.ComponentModel.DataAnnotations;
using CrEasy.Core;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Exo;
using YukkuriMovieMaker.Player.Video;
using YukkuriMovieMaker.Plugin.Effects;

namespace CrEasy.Effects;

/// <summary>Grid parameters shared by the window effect and the backdrop effect.</summary>
public abstract class LayoutEffectBase : VideoEffectBase
{
    [Display(GroupName = "Position", Name = "X grid", Description = "Step along X")]
    [AnimationSlider("F0", "px", 0, 500)]
    public Animation XGrid { get; } = new(0, 0, 5000);

    [Display(GroupName = "Position", Name = "Y grid", Description = "Step along Y")]
    [AnimationSlider("F0", "px", 0, 500)]
    public Animation YGrid { get; } = new(0, 0, 5000);

    [Display(GroupName = "Position", Name = "Z grid", Description = "Step along Z")]
    [AnimationSlider("F0", "px", 0, 500)]
    public Animation ZGrid { get; } = new(0, 0, 5000);

    [Display(GroupName = "Position", Name = "X limit", Description = "Edge margin: <0 right, >0 left, 0 off")]
    [AnimationSlider("F0", "px", -500, 500)]
    public Animation XDeadzone { get; } = new(0, -5000, 5000);

    [Display(GroupName = "Position", Name = "Y limit", Description = "Edge margin: <0 bottom, >0 top, 0 off")]
    [AnimationSlider("F0", "px", -500, 500)]
    public Animation YDeadzone { get; } = new(0, -5000, 5000);

    [Display(GroupName = "Arrangement", Name = "Arrangement", Description = "Layout mode")]
    [EnumComboBox]
    public LayoutMode Mode { get => mode; set => Set(ref mode, value); }
    LayoutMode mode = LayoutMode.TopLeft;

    [Display(GroupName = "Arrangement", Name = "Window number", Description = "Manual window number")]
    [AnimationSlider("F0", "", 1, 20)]
    public Animation WindowNumber { get; } = new(1, 1, 1000);

    [Display(GroupName = "Arrangement", Name = "Link to layer", Description = "Derive the number from the layer")]
    [ToggleSlider]
    public bool AutoLayer { get => autoLayer; set => Set(ref autoLayer, value); }
    bool autoLayer;

    [Display(GroupName = "Arrangement", Name = "Start layer", Description = "Layer of the first window (1-based)")]
    [AnimationSlider("F0", "", 1, 100)]
    public Animation StartLayer { get; } = new(1, 1, 5000);

    [Display(GroupName = "Arrangement", Name = "Layer interval", Description = "Layers skipped between windows")]
    [AnimationSlider("F0", "", 0, 10)]
    public Animation LayerInterval { get; } = new(0, 0, 100);

    [Display(GroupName = "Other", Name = "Random seed", Description = "Seed for mode 10")]
    [AnimationSlider("F0", "", 0, 1000)]
    public Animation Seed { get; } = new(100, 0, 1000);

    /// <param name="layer">Window layer, 1-based.</param>
    internal LayoutResult Layout(EffectDescription d, int layer, double w, double h, double x, double y)
    {
        long f = d.ItemPosition.Frame, len = d.ItemDuration.Frame;
        int fps = d.FPS;
        double V(Animation a) => a.GetValue(f, len, fps);
        int I(Animation a) => (int)Math.Round(V(a));

        int number = GridLayout.WindowNumber(AutoLayer, I(WindowNumber), layer, I(StartLayer), I(LayerInterval));
        return GridLayout.Calculate(new(
            Mode, number, V(XGrid), V(YGrid), V(ZGrid), V(XDeadzone), V(YDeadzone),
            w, h, d.ScreenSize.Width, d.ScreenSize.Height, x, y, I(Seed), layer));
    }

    protected IAnimatable[] LayoutAnimatables() =>
        [XGrid, YGrid, ZGrid, XDeadzone, YDeadzone, WindowNumber, StartLayer, LayerInterval, Seed];

    public override IEnumerable<string> CreateExoVideoFilters(int keyFrameIndex, ExoOutputDescription d) => [];
}
