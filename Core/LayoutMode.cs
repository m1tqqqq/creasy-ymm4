using System.ComponentModel.DataAnnotations;

namespace CrEasy.Core;

/// <summary>Values match mode (1-10) of the original script.</summary>
public enum LayoutMode
{
    [Display(Name = "1: Top left")] TopLeft = 1,
    [Display(Name = "2: Top right")] TopRight = 2,
    [Display(Name = "3: Bottom left")] BottomLeft = 3,
    [Display(Name = "4: Bottom right")] BottomRight = 4,
    [Display(Name = "5: Center (subpixel fix)")] Center = 5,
    [Display(Name = "6: Top center")] CenterTop = 6,
    [Display(Name = "7: Bottom center")] CenterBottom = 7,
    [Display(Name = "8: Middle left")] MiddleLeft = 8,
    [Display(Name = "9: Middle right")] MiddleRight = 9,
    [Display(Name = "10: Random")] Random = 10,
}
