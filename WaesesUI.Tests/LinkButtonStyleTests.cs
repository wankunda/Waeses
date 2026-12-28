using System.Text.RegularExpressions;

namespace WaesesUI.Tests;

/// <summary>
/// UiButton avec <c>Href</c> rend un <c>&lt;a class="ui-btn …"&gt;</c>. Les styles globaux des liens ne doivent pas
/// l'emporter sur ceux du bouton : avant 1.4.2, <c>a:hover</c> (spécificité 0,1,1) battait <c>.ui-btn-filled</c> (0,1,0),
/// et le texte d'un bouton plein devenait gris foncé sur fond primaire au survol (contraste 1,2:1).
/// </summary>
public sealed partial class LinkButtonStyleTests
{
    private static readonly Lazy<string> Css = new(() =>
        File.ReadAllText(Path.Combine(FindRepositoryRoot(), "WaesesUI", "Styles", "theme.css")).Replace("\r\n", "\n"));

    [Fact]
    public void Les_styles_globaux_des_liens_ont_une_specificite_nulle()
    {
        // Aucune règle qui commence par le sélecteur nu « a » ou « a:hover » : elles doivent passer par :where().
        Assert.DoesNotMatch(BareLinkRule(), Css.Value);
        Assert.Contains(":where(a) {", Css.Value);
        Assert.Contains(":where(a:hover) {", Css.Value);
    }

    [Fact]
    public void Un_bouton_lien_ne_prend_pas_la_lueur_des_liens()
    {
        var start = Css.Value.IndexOf("\n.ui-btn {", StringComparison.Ordinal);
        Assert.True(start >= 0, "Règle .ui-btn introuvable dans theme.css.");
        var body = Css.Value[start..Css.Value.IndexOf('}', start)];
        Assert.Contains("text-shadow: none", body);
    }

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Waeses.slnx"))) return directory.FullName;
        }
        throw new InvalidOperationException("Waeses.slnx introuvable depuis " + AppContext.BaseDirectory);
    }

    [GeneratedRegex(@"(?m)^\s*a(:hover)?\s*\{")]
    private static partial Regex BareLinkRule();
}
