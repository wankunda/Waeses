namespace WaesesUIDocs.Docs;

/// <summary>Une classe utilitaire de WaesesUI : son nom, ses déclarations CSS telles qu'écrites dans <c>theme.css</c> et une remarque.</summary>
/// <param name="Name">Nom de la classe, sans le point.</param>
/// <param name="Css">Déclarations CSS, séparées par « ; », exactement comme dans <c>theme.css</c>.</param>
/// <param name="Note">Remarque affichée à côté (valeur en rem, comportement particulier).</param>
/// <param name="ReplacedBy">Pour un ancien nom gardé comme alias : la classe à préférer.</param>
public sealed record UtilityClass(string Name, string Css, string? Note = null, string? ReplacedBy = null);

/// <summary>
/// Liste des classes utilitaires présentées par la page « Classes utilitaires ». Un test compare cette liste à la section
/// « CLASSES UTILITAIRES » de <c>WaesesUI/Styles/theme.css</c> : ajouter ou modifier une classe impose de la documenter ici.
/// </summary>
public static class UtilityClasses
{
    /// <summary>Tailles de l'échelle des marges et paddings, avec leur variable CSS et leur valeur par défaut.</summary>
    public static IReadOnlyList<(string Suffix, string Variable, string Value)> SpacingScale { get; } = new[]
    {
        ("0", "", "0"),
        ("xs", "--ui-spacing-xs", "1rem"),
        ("sm", "--ui-spacing-sm", "1.5rem"),
        ("md", "--ui-spacing-md", "2rem"),
        ("lg", "--ui-spacing-lg", "4rem"),
        ("auto", "", "auto (marges seulement)")
    };

    public static IReadOnlyList<UtilityClass> Display { get; } = new UtilityClass[]
    {
        new("d-none", "display: none", "Masque l'élément."),
        new("d-block", "display: block"),
        new("d-inline", "display: inline"),
        new("d-inline-block", "display: inline-block"),
        new("d-flex", "display: flex"),
        new("d-inline-flex", "display: inline-flex"),
        new("d-grid", "display: grid"),
        new("d-inline-grid", "display: inline-grid"),
        new("d-table", "display: table"),
        new("d-table-row", "display: table-row"),
        new("d-table-cell", "display: table-cell"),
        new("d-flow-root", "display: flow-root", "Contient les éléments flottants et les marges de ses enfants."),
        new("d-contents", "display: contents", "La boîte disparaît, ses enfants restent affichés à sa place.")
    };

    public static IReadOnlyList<UtilityClass> FlexDirection { get; } = new UtilityClass[]
    {
        new("flex-row", "flex-direction: row", "Valeur par défaut : de gauche à droite."),
        new("flex-row-reverse", "flex-direction: row-reverse"),
        new("flex-column", "flex-direction: column"),
        new("flex-column-reverse", "flex-direction: column-reverse"),
        new("flex-wrap", "flex-wrap: wrap"),
        new("flex-nowrap", "flex-wrap: nowrap", "Valeur par défaut : tout reste sur une ligne."),
        new("flex-wrap-reverse", "flex-wrap: wrap-reverse")
    };

    public static IReadOnlyList<UtilityClass> Alignment { get; } = new UtilityClass[]
    {
        new("justify-start", "justify-content: start"),
        new("justify-center", "justify-content: center"),
        new("justify-end", "justify-content: end"),
        new("justify-space-between", "justify-content: space-between"),
        new("justify-space-around", "justify-content: space-around"),
        new("justify-space-evenly", "justify-content: space-evenly", "Espaces tous égaux, bords compris."),
        new("justify-stretch", "justify-content: stretch", "Étire les colonnes d'une grille ; en flexbox, se comporte comme start."),
        new("align-start", "align-items: start"),
        new("align-center", "align-items: center"),
        new("align-end", "align-items: end"),
        new("align-stretch", "align-items: stretch", "Valeur par défaut : les éléments prennent toute la hauteur de la ligne."),
        new("align-baseline", "align-items: baseline", "Aligne la première ligne de texte des éléments."),
        new("align-content-start", "align-content: start"),
        new("align-content-center", "align-content: center"),
        new("align-content-end", "align-content: end"),
        new("align-content-space-between", "align-content: space-between"),
        new("align-content-space-around", "align-content: space-around"),
        new("align-content-space-evenly", "align-content: space-evenly"),
        new("align-content-stretch", "align-content: stretch"),
        new("align-self-auto", "align-self: auto", "Reprend l'alignement du parent (align-*)."),
        new("align-self-start", "align-self: start"),
        new("align-self-center", "align-self: center"),
        new("align-self-end", "align-self: end"),
        new("align-self-stretch", "align-self: stretch"),
        new("align-self-baseline", "align-self: baseline")
    };

    public static IReadOnlyList<UtilityClass> FlexItem { get; } = new UtilityClass[]
    {
        new("flex-1", "flex: 1 1 0%", "Prend la place libre, à parts égales avec les autres flex-1."),
        new("flex-auto", "flex: 1 1 auto", "Grandit et rétrécit en partant de la taille de son contenu."),
        new("flex-initial", "flex: 0 1 auto", "Valeur par défaut : rétrécit si besoin, ne grandit pas."),
        new("flex-none", "flex: none", "Garde sa taille, ne grandit ni ne rétrécit."),
        new("flex-grow-0", "flex-grow: 0"),
        new("flex-grow-1", "flex-grow: 1"),
        new("flex-shrink-0", "flex-shrink: 0", "Empêche l'élément de rétrécir."),
        new("flex-shrink-1", "flex-shrink: 1"),
        new("order-first", "order: -1", "Passe avant les autres éléments."),
        new("order-0", "order: 0", "Valeur par défaut."),
        new("order-1", "order: 1"),
        new("order-2", "order: 2"),
        new("order-3", "order: 3"),
        new("order-4", "order: 4"),
        new("order-5", "order: 5"),
        new("order-last", "order: 99", "Passe après les autres éléments.")
    };

    public static IReadOnlyList<UtilityClass> Position { get; } = new UtilityClass[]
    {
        new("position-static", "position: static", "Valeur par défaut."),
        new("position-relative", "position: relative"),
        new("position-absolute", "position: absolute"),
        new("position-fixed", "position: fixed"),
        new("position-sticky", "position: sticky", "Reste visible au défilement ; à combiner avec top, bottom…")
    };

    public static IReadOnlyList<UtilityClass> Gap { get; } = new UtilityClass[]
    {
        new("gap-0", "gap: 0"),
        new("gap-xs", "gap: calc(var(--space-xs) / 2)", "0,25 rem."),
        new("gap-sm", "gap: var(--space-xs)", "0,5 rem."),
        new("gap-md", "gap: var(--space-md)", "1,5 rem."),
        new("gap-lg", "gap: var(--space-lg)", "3 rem.")
    };

    public static IReadOnlyList<UtilityClass> Margin { get; } = new UtilityClass[]
    {
        new("m-0", "margin: 0"),
        new("m-xs", "margin: var(--ui-spacing-xs)", "1 rem."),
        new("m-sm", "margin: var(--ui-spacing-sm)", "1,5 rem."),
        new("m-md", "margin: var(--ui-spacing-md)", "2 rem."),
        new("m-lg", "margin: var(--ui-spacing-lg)", "4 rem."),
        new("m-auto", "margin: auto"),
        new("my-0", "margin-top: 0; margin-bottom: 0"),
        new("my-xs", "margin: var(--ui-spacing-xs) 0", "1 rem. Remet aussi la marge gauche et droite à 0 (valeur historique)."),
        new("my-sm", "margin: var(--ui-spacing-sm) 0", "1,5 rem. Remet aussi la marge gauche et droite à 0 (valeur historique)."),
        new("my-md", "margin: var(--ui-spacing-md) 0", "2 rem. Remet aussi la marge gauche et droite à 0 (valeur historique)."),
        new("my-lg", "margin: var(--ui-spacing-lg) 0", "4 rem. Remet aussi la marge gauche et droite à 0 (valeur historique)."),
        new("mx-0", "margin-left: 0; margin-right: 0"),
        new("mx-xs", "margin-left: var(--ui-spacing-xs); margin-right: var(--ui-spacing-xs)", "1 rem."),
        new("mx-sm", "margin-left: var(--ui-spacing-sm); margin-right: var(--ui-spacing-sm)", "1,5 rem."),
        new("mx-md", "margin-left: var(--ui-spacing-md); margin-right: var(--ui-spacing-md)", "2 rem."),
        new("mx-lg", "margin-left: var(--ui-spacing-lg); margin-right: var(--ui-spacing-lg)", "4 rem."),
        new("mx-auto", "margin-left: auto; margin-right: auto"),
        new("mt-0", "margin-top: 0"),
        new("mt-xs", "margin-top: var(--ui-spacing-xs)", "1 rem."),
        new("mt-sm", "margin-top: var(--ui-spacing-sm)", "1,5 rem."),
        new("mt-md", "margin-top: var(--ui-spacing-md)", "2 rem."),
        new("mt-lg", "margin-top: var(--ui-spacing-lg)", "4 rem."),
        new("mb-0", "margin-bottom: 0 !important", "Prioritaire (!important), comme avant."),
        new("mb-xs", "margin-bottom: var(--ui-spacing-xs)", "1 rem."),
        new("mb-sm", "margin-bottom: var(--ui-spacing-sm)", "1,5 rem."),
        new("mb-md", "margin-bottom: var(--ui-spacing-md)", "2 rem."),
        new("mb-lg", "margin-bottom: var(--ui-spacing-lg)", "4 rem."),
        new("ml-0", "margin-left: 0"),
        new("ml-xs", "margin-left: var(--ui-spacing-xs)", "1 rem."),
        new("ml-sm", "margin-left: var(--ui-spacing-sm)", "1,5 rem."),
        new("ml-md", "margin-left: var(--ui-spacing-md)", "2 rem."),
        new("ml-lg", "margin-left: var(--ui-spacing-lg)", "4 rem."),
        new("ml-auto", "margin-left: auto"),
        new("mr-0", "margin-right: 0"),
        new("mr-xs", "margin-right: var(--ui-spacing-xs)", "1 rem."),
        new("mr-sm", "margin-right: var(--ui-spacing-sm)", "1,5 rem."),
        new("mr-md", "margin-right: var(--ui-spacing-md)", "2 rem."),
        new("mr-lg", "margin-right: var(--ui-spacing-lg)", "4 rem."),
        new("mr-auto", "margin-right: auto")
    };

    public static IReadOnlyList<UtilityClass> Padding { get; } = new UtilityClass[]
    {
        new("p-0", "padding: 0"),
        new("p-xs", "padding: var(--ui-spacing-xs)", "1 rem."),
        new("p-sm", "padding: var(--ui-spacing-sm)", "1,5 rem."),
        new("p-md", "padding: var(--ui-spacing-md)", "2 rem."),
        new("p-lg", "padding: var(--ui-spacing-lg)", "4 rem."),
        new("py-0", "padding-top: 0; padding-bottom: 0"),
        new("py-xs", "padding: var(--ui-spacing-xs) 0", "1 rem. Remet aussi le padding gauche et droite à 0 (valeur historique)."),
        new("py-sm", "padding: var(--ui-spacing-sm) 0", "1,5 rem. Remet aussi le padding gauche et droite à 0 (valeur historique)."),
        new("py-md", "padding: var(--ui-spacing-md) 0", "2 rem. Remet aussi le padding gauche et droite à 0 (valeur historique)."),
        new("py-lg", "padding: var(--ui-spacing-lg) 0", "4 rem. Remet aussi le padding gauche et droite à 0 (valeur historique)."),
        new("px-0", "padding-left: 0; padding-right: 0"),
        new("px-xs", "padding-left: var(--ui-spacing-xs); padding-right: var(--ui-spacing-xs)", "1 rem."),
        new("px-sm", "padding-left: var(--ui-spacing-sm); padding-right: var(--ui-spacing-sm)", "1,5 rem."),
        new("px-md", "padding-left: var(--ui-spacing-md); padding-right: var(--ui-spacing-md)", "2 rem."),
        new("px-lg", "padding-left: var(--ui-spacing-lg); padding-right: var(--ui-spacing-lg)", "4 rem."),
        new("pt-0", "padding-top: 0"),
        new("pt-xs", "padding-top: var(--ui-spacing-xs)", "1 rem."),
        new("pt-sm", "padding-top: var(--ui-spacing-sm)", "1,5 rem."),
        new("pt-md", "padding-top: var(--ui-spacing-md)", "2 rem."),
        new("pt-lg", "padding-top: var(--ui-spacing-lg)", "4 rem."),
        new("pb-0", "padding-bottom: 0"),
        new("pb-xs", "padding-bottom: var(--ui-spacing-xs)", "1 rem."),
        new("pb-sm", "padding-bottom: var(--ui-spacing-sm)", "1,5 rem."),
        new("pb-md", "padding-bottom: var(--ui-spacing-md)", "2 rem."),
        new("pb-lg", "padding-bottom: var(--ui-spacing-lg)", "4 rem."),
        new("pl-0", "padding-left: 0"),
        new("pl-xs", "padding-left: var(--ui-spacing-xs)", "1 rem."),
        new("pl-sm", "padding-left: var(--ui-spacing-sm)", "1,5 rem."),
        new("pl-md", "padding-left: var(--ui-spacing-md)", "2 rem."),
        new("pl-lg", "padding-left: var(--ui-spacing-lg)", "4 rem."),
        new("pr-0", "padding-right: 0"),
        new("pr-xs", "padding-right: var(--ui-spacing-xs)", "1 rem."),
        new("pr-sm", "padding-right: var(--ui-spacing-sm)", "1,5 rem."),
        new("pr-md", "padding-right: var(--ui-spacing-md)", "2 rem."),
        new("pr-lg", "padding-right: var(--ui-spacing-lg)", "4 rem.")
    };

    public static IReadOnlyList<UtilityClass> Size { get; } = new UtilityClass[]
    {
        new("w-100", "width: 100%"),
        new("h-100", "height: 100% !important", "Prioritaire (!important)."),
        new("min-h-100", "min-height: 100vh", "Toute la hauteur de l'écran.")
    };

    public static IReadOnlyList<UtilityClass> Text { get; } = new UtilityClass[]
    {
        new("text-center", "text-align: center"),
        new("text-left", "text-align: left"),
        new("text-right", "text-align: right"),
        new("text-justify", "text-align: justify"),
        new("fw-bold", "font-weight: bold"),
        new("p", "font-size: 16px", "14 px sous 791 px de large."),
        new("span", "font-size: 12px"),
        new("h6", "font-size: 22px; font-weight: 700", "16 px sous 791 px de large."),
        new("h5", "font-size: 30px; font-weight: 700", "22 px sous 791 px de large."),
        new("h4", "font-size: 40px; font-weight: 700", "28 px sous 791 px de large."),
        new("h3", "font-size: 50px; font-weight: 700", "34 px sous 791 px de large."),
        new("h2", "font-size: 60px; font-weight: 700", "40 px sous 791 px de large."),
        new("h1", "font-size: 70px; font-weight: 700", "46 px sous 791 px de large.")
    };

    public static IReadOnlyList<UtilityClass> Colors { get; } = new UtilityClass[]
    {
        new("text-danger", "color: var(--danger, #ef4444)", "Suit le thème ; même couleur qu'avant en mode clair."),
        new("text-info", "color: var(--info, #06b6d4)", "Suit le thème ; même couleur qu'avant en mode clair."),
        new("text-success", "color: var(--success, #10b981)", "Suit le thème ; même couleur qu'avant en mode clair."),
        new("text-warning", "color: var(--warning, #f59e0b)", "Suit le thème ; même couleur qu'avant en mode clair."),
        new("text-primary", "color: var(--text-primary, var(--text-main))", "Couleur principale du texte (--text-main si --text-primary n'est pas défini)."),
        new("text-secondary", "color: var(--text-secondary)"),
        new("text-muted", "color: var(--text-muted)"),
        new("text-light", "color: var(--text-light)", "Variable à définir dans votre thème : sans elle, la couleur héritée reste."),
        new("text-blue", "color: #0b17f5", "Couleur fixe : ne suit pas le thème."),
        new("text-white", "color: #e2e2eb", "Couleur fixe : ne suit pas le thème."),
        new("text-black", "color: #000", "Couleur fixe : ne suit pas le thème.")
    };

    public static IReadOnlyList<UtilityClass> Legacy { get; } = new UtilityClass[]
    {
        new("m-xm", "margin: var(--ui-spacing-xs)", "1 rem.", "m-xs"),
        new("p-xm", "padding: var(--ui-spacing-xs)", "1 rem.", "p-xs"),
        new("ml-xm", "margin-left: var(--ui-spacing-xs)", "1 rem.", "ml-xs"),
        new("pt-xm", "padding-top: var(--ui-spacing-xs)", "1 rem.", "pt-xs"),
        new("pb-xm", "padding-bottom: var(--ui-spacing-xs)", "1 rem.", "pb-xs"),
        new("me-xs", "margin: 0 var(--ui-spacing-xs)", "1 rem. Remet aussi la marge du haut et du bas à 0.", "mx-xs"),
        new("me-sm", "margin: 0 var(--ui-spacing-sm)", "1,5 rem. Remet aussi la marge du haut et du bas à 0.", "mx-sm"),
        new("me-md", "margin: 0 var(--ui-spacing-md)", "2 rem. Remet aussi la marge du haut et du bas à 0.", "mx-md"),
        new("me-lg", "margin: 0 var(--ui-spacing-lg)", "4 rem. Remet aussi la marge du haut et du bas à 0.", "mx-lg"),
        new("pe-xs", "padding: 0 var(--ui-spacing-xs)", "1 rem. Remet aussi le padding du haut et du bas à 0.", "px-xs"),
        new("pe-sm", "padding: 0 var(--ui-spacing-sm)", "1,5 rem. Remet aussi le padding du haut et du bas à 0.", "px-sm"),
        new("pe-md", "padding: 0 var(--ui-spacing-md)", "2 rem. Remet aussi le padding du haut et du bas à 0.", "px-md"),
        new("pe-lg", "padding: 0 var(--ui-spacing-lg)", "4 rem. Remet aussi le padding du haut et du bas à 0.", "px-lg"),
        new("me-1", "margin-right: 0.25rem !important", "0,25 rem à droite, prioritaire (!important).", "mr-xs"),
        new("me-2", "margin-right: 0.5rem !important", "0,5 rem à droite, prioritaire (!important).", "mr-xs"),
        new("me-3", "margin-right: 1rem !important", "1 rem à droite, prioritaire (!important).", "mr-xs"),
        new("align_content-center", "align-content: center", null, "align-content-center")
    };

    /// <summary>Toutes les classes, anciens noms compris.</summary>
    public static IEnumerable<UtilityClass> All =>
        Display.Concat(FlexDirection).Concat(Alignment).Concat(FlexItem).Concat(Position).Concat(Gap).Concat(Margin).Concat(Padding).Concat(Size).Concat(Text).Concat(Colors).Concat(Legacy);
}
