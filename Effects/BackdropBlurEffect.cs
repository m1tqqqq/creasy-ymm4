using System.ComponentModel.DataAnnotations;
using System.Windows.Media;
using CrEasy.Processors;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Player.Video;
using YukkuriMovieMaker.Plugin.Effects;
using YukkuriMovieMaker.Settings;

namespace CrEasy.Effects;

/// <summary>
/// Put on an Effect item on a layer BELOW the window: the effect input is then the composite of the lower layers.
/// </summary>
[VideoEffect("CrEasy Backdrop Blur", ["Filter"], ["creasy", "blur", "glass"], IsAviUtlSupported = false)]
public class BackdropBlurEffect : LayoutEffectBase
{
    public override string Label => "CrEasy Backdrop Blur";

    [Display(GroupName = "Window", Name = "Width", Description = "Window image width (px)")]
    [AnimationSlider("F0", "px", 1, 1920)]
    public Animation Width { get; } = new(640, 1, 10000);

    [Display(GroupName = "Window", Name = "Height", Description = "Window image height (px)")]
    [AnimationSlider("F0", "px", 1, 1080)]
    public Animation Height { get; } = new(360, 1, 10000);

    [Display(GroupName = "Window", Name = "X", Description = "X of the window item")]
    [AnimationSlider("F1", "px", -960, 960)]
    public Animation X { get; } = new(0, -10000, 10000);

    [Display(GroupName = "Window", Name = "Y", Description = "Y of the window item")]
    [AnimationSlider("F1", "px", -540, 540)]
    public Animation Y { get; } = new(0, -10000, 10000);

    [Display(GroupName = "Window", Name = "Rotation", Description = "Window angle; the mask rotates, the background stays still")]
    [AnimationSlider("F1", "°", -180, 180)]
    public Animation Angle { get; } = new(0, -36000, 36000);

    [Display(GroupName = "Window", Name = "Target layer", Description = "Window layer (1-based) for Link to layer and Random")]
    [AnimationSlider("F0", "", 1, 100)]
    public Animation TargetLayer { get; } = new(2, 1, 5000);

    [Display(GroupName = "Window", Name = "Apply layout", Description = "Repeat the CrEasy layout (turn off if CrEasy is not used)")]
    [ToggleSlider]
    public bool UseLayout { get => useLayout; set => Set(ref useLayout, value); }
    bool useLayout = true;

    [Display(GroupName = "Blur", Name = "Strength")]
    [AnimationSlider("F0", "", 0, 100)]
    public Animation BlurPower { get; } = new(5, 0, 100);

    [Display(GroupName = "Blur", Name = "Monochrome")]
    [AnimationSlider("F0", "%", 0, 100)]
    public Animation ColorPower { get; } = new(0, 0, 100);

    [Display(GroupName = "Blur", Name = "Color")]
    [ColorPicker]
    public Color BlurColor { get => blurColor; set => Set(ref blurColor, value); }
    Color blurColor = Color.FromRgb(0x74, 0xB8, 0xFC);

    [Display(GroupName = "Blur", Name = "Mask file", Description = "Mask alpha defines the shape; empty = rectangle")]
    [FileSelector(FileGroupType.ImageItem)]
    public string MaskPath { get => maskPath; set => Set(ref maskPath, value ?? ""); }
    string maskPath = "";

    [Display(GroupName = "Blur", Name = "Lightweight", Description = "Enable region offset and trim")]
    [ToggleSlider]
    public bool Limit { get => limit; set => Set(ref limit, value); }
    bool limit;

    [Display(GroupName = "Alternative mask", Name = "Alternative mask", Description = "Rectangle instead of a mask file")]
    [ToggleSlider]
    public bool AltMask { get => altMask; set => Set(ref altMask, value); }
    bool altMask;

    [Display(GroupName = "Alternative mask", Name = "X offset")]
    [AnimationSlider("F0", "px", -500, 500)]
    public Animation OffsetX { get; } = new(0, -10000, 10000);

    [Display(GroupName = "Alternative mask", Name = "Y offset")]
    [AnimationSlider("F0", "px", -500, 500)]
    public Animation OffsetY { get; } = new(0, -10000, 10000);

    [Display(GroupName = "Alternative mask", Name = "X trim")]
    [AnimationSlider("F0", "px", 0, 500)]
    public Animation TrimX { get; } = new(0, 0, 10000);

    [Display(GroupName = "Alternative mask", Name = "Y trim")]
    [AnimationSlider("F0", "px", 0, 500)]
    public Animation TrimY { get; } = new(0, 0, 10000);

    public override IVideoEffectProcessor CreateVideoEffect(IGraphicsDevicesAndContext devices) =>
        new BackdropBlurProcessor(devices, this);

    // Lets YMM4 see the mask when collecting resources and replacing paths
    public override IEnumerable<string> GetFiles() => MaskPath.Length > 0 ? [MaskPath] : [];

    public override void ReplaceFile(string from, string to)
    {
        if (MaskPath == from) MaskPath = to;
    }

    protected override IEnumerable<IAnimatable> GetAnimatables() =>
        [.. LayoutAnimatables(), Width, Height, X, Y, Angle, TargetLayer,
         BlurPower, ColorPower, OffsetX, OffsetY, TrimX, TrimY];
}
