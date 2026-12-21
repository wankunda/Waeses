using System.ComponentModel;
using System.Reflection;

namespace WaesesUI;

public enum UiColor
{
    Primary,
    Secondary,
    Success,
    Danger,
    Warning,
    Info,
    Neutral
}

public enum UiSize
{
    Xs,
    Sm,
    Md,
    Lg,
    Xl,
    Max
}

public enum UiDensity
{
    Compact,
    Comfortable,
    Spacious
}

public enum UiTheme
{
    System,
    Light,
    Dark
}

/// <summary>Apparence des surfaces, appliquée par <see cref="UiThemeProvider"/> (attribut <c>data-ui-style</c> sur la racine).</summary>
public enum UiVisualStyle
{
    /// <summary>Surfaces pleines : le style habituel.</summary>
    Default,
    /// <summary>Verre dépoli (glassmorphism) : cartes, dialogues, menus et toasts translucides et floutés.</summary>
    Glass
}

public enum UiSkeletonVariant
{
    Text,
    Rect,
    Circle
}

public enum UiDrawerPosition
{
    Left,
    Right
}

/// <summary>Bord de l'écran où <see cref="UiTabLayout"/> place sa barre d'onglets.</summary>
public enum UiTabBarPosition
{
    /// <summary>Sous l'en-tête, en haut de la page.</summary>
    Top,

    /// <summary>En bas de l'écran, comme dans une application mobile.</summary>
    Bottom
}

/// <summary>Largeur d'écran de référence pour les composants qui changent de forme sur petit écran (<see cref="UiNavBar"/>).</summary>
public enum UiBreakpoint
{
    /// <summary>640 px.</summary>
    Sm,

    /// <summary>768 px.</summary>
    Md,

    /// <summary>1024 px.</summary>
    Lg
}

public enum UiMenuAlignment
{
    Start,
    End
}

public enum UiDateTimeMode
{
    Date,
    Time,
    DateTime
}

public enum AvatarStatus
{
    None,
    Online,
    Busy,
    Away,
    Offline
}

public enum AvatarShape
{
    Circle,
    Square
}

public enum ImageRatio
{
    Auto,
    Square,     // 1:1
    Widescreen, // 16:9
    Standard,   // 4:3
    Photo       // 3:2
}

public enum UiButtonVariant
{
    Primary,
    Secondary,
    Success,
    Danger,
    Warning,
    Info,
    Outline,
    Ghost,
    Link
}

public enum ToastType
{
    Info,
    Success,
    Warning,
    Danger
}

public enum ToastPosition
{
    TopRight,
    TopLeft,
    BottomRight,
    BottomLeft,
    TopCenter,
    BottomCenter
}

public enum TooltipPosition
{
    Top,
    Bottom,
    Left,
    Right
}

public enum FileUploadVariant
{
    Dropzone,
    Button
}

public enum MessageBoxType
{
    Info,
    Success,
    Warning,
    Danger,
    Confirm
}

public enum UiSpinnerVariant
{
    Spin,
    Pulse
}

public enum Alignement
{
    Left,
    Center,
    Right
}

public static class EnumExtensions
{
    public static string ToDescription(this Enum value)
    {
        FieldInfo fi = value.GetType().GetField(value.ToString())!;

        DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

        if (attributes != null && attributes.Length > 0)
        {
            return attributes[0].Description;
        }
        else
        {
            return value.ToString();
        }
    }
}
/// <summary>Animation de passage d'une diapositive à l'autre dans <see cref="UiCarousel"/>.</summary>
public enum UiCarouselTransition
{
    Slide,
    Fade,
    None
}

/// <summary>Apparence d'un bouton ou d'un champ, indépendante de sa couleur (<see cref="UiColor"/>).</summary>
public enum UiVariant
{
    /// <summary>Fond plein (bouton) ; fond teinté avec soulignement (champ).</summary>
    Filled,

    /// <summary>Contour seul. Apparence par défaut des champs.</summary>
    Outlined,

    /// <summary>Sans fond ni contour (bouton) ; soulignement seul (champ).</summary>
    Text
}

public static class UiColorExtensions
{
    /// <summary>Nom de la classe CSS associée à la couleur (<c>ui-color-primary</c>, …).</summary>
    public static string ToCssClass(this UiColor color) => $"ui-color-{color.ToString().ToLowerInvariant()}";
}
