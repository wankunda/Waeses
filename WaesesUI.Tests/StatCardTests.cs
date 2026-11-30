using System.Globalization;
using Bunit;
using Microsoft.Extensions.DependencyInjection;

namespace WaesesUI.Tests;

public sealed class StatCardTests : TestContext
{
    private readonly CultureInfo _culture = CultureInfo.CurrentCulture;
    private readonly CultureInfo _uiCulture = CultureInfo.CurrentUICulture;

    public StatCardTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddWaesesUIServices();
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = new CultureInfo("fr-FR");
    }

    protected override void Dispose(bool disposing)
    {
        CultureInfo.CurrentCulture = _culture;
        CultureInfo.CurrentUICulture = _uiCulture;
        base.Dispose(disposing);
    }

    private static string[] Classes(AngleSharp.Dom.IElement element) =>
        element.ClassName?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();

    [Fact]
    public void Affiche_le_titre_la_valeur_et_la_description_avec_la_barre_d_accent()
    {
        var cut = RenderComponent<UiStatCard>(p => p
            .Add(c => c.Title, "Factures non reçues")
            .Add(c => c.Value, 11)
            .Add(c => c.Description, "2 structures en retard")
            .Add(c => c.Color, UiColor.Danger));

        var root = cut.Find(".ui-stat");
        Assert.Equal("DIV", root.TagName);
        Assert.Contains("ui-stat-accent", Classes(root));
        Assert.Contains("ui-color-danger", Classes(root));
        Assert.Equal("Factures non reçues", cut.Find(".ui-stat-title").TextContent);
        Assert.Equal("11", cut.Find(".ui-stat-number").TextContent);
        Assert.Equal("2 structures en retard", cut.Find(".ui-stat-desc").TextContent);
        Assert.Empty(cut.FindAll(".ui-stat-trend"));
        Assert.Empty(cut.FindAll(".ui-stat-icon"));
    }

    [Fact]
    public void Sans_couleur_la_carte_est_neutre()
    {
        var root = RenderComponent<UiStatCard>(p => p.Add(c => c.Title, "x").Add(c => c.Value, "1")).Find(".ui-stat");

        Assert.DoesNotContain("ui-stat-accent", Classes(root));
        Assert.DoesNotContain(Classes(root), c => c.StartsWith("ui-color-"));
    }

    [Fact]
    public void La_valeur_suit_Format_la_culture_courante_et_l_unite()
    {
        var cut = RenderComponent<UiStatCard>(p => p.Add(c => c.Value, 48250m).Add(c => c.Format, "N0").Add(c => c.Unit, "€"));

        Assert.Equal(48250m.ToString("N0", CultureInfo.CurrentCulture), cut.Find(".ui-stat-number").TextContent);
        Assert.Equal("€", cut.Find(".ui-stat-unit").TextContent);
    }

    [Theory]
    [InlineData(UiVariant.Filled, "ui-v-filled")]
    [InlineData(UiVariant.Outlined, "ui-v-outlined")]
    [InlineData(UiVariant.Text, "ui-v-text")]
    public void Variant_remplace_la_barre_d_accent(UiVariant variant, string expected)
    {
        var root = RenderComponent<UiStatCard>(p => p.Add(c => c.Color, UiColor.Info).Add(c => c.Variant, variant)).Find(".ui-stat");

        Assert.Contains(expected, Classes(root));
        Assert.Contains("ui-color-info", Classes(root));
        Assert.DoesNotContain("ui-stat-accent", Classes(root));
    }

    [Fact]
    public void L_icone_est_decorative()
    {
        var cut = RenderComponent<UiStatCard>(p => p.Add(c => c.Icon, Icons.Material.Filled.People));

        Assert.Equal("true", cut.Find(".ui-stat-icon").GetAttribute("aria-hidden"));
        Assert.NotNull(cut.Find(".ui-stat-icon svg"));
    }

    [Theory]
    [InlineData(12.5, false, "ui-color-success", "+12,5 %", "en hausse")]
    [InlineData(-30, false, "ui-color-danger", "-30 %", "en baisse")]
    [InlineData(-30, true, "ui-color-success", "-30 %", "en baisse")]
    [InlineData(8, true, "ui-color-danger", "+8 %", "en hausse")]
    [InlineData(0, false, "ui-color-neutral", "0 %", "stable")]
    public void La_tendance_choisit_sa_couleur_son_signe_et_son_texte_lu(double trend, bool reversed, string color, string text, string spoken)
    {
        var cut = RenderComponent<UiStatCard>(p => p
            .Add(c => c.Trend, (decimal)trend)
            .Add(c => c.TrendReversed, reversed)
            .Add(c => c.TrendLabel, "vs mois dernier"));

        var badge = cut.Find(".ui-stat-trend");
        Assert.Contains(color, Classes(badge));
        Assert.Contains(text, badge.TextContent);
        Assert.Equal(spoken, badge.QuerySelector(".ui-sr-only")!.TextContent);
        Assert.Contains("vs mois dernier", cut.Find(".ui-stat-foot").TextContent);
    }

    [Fact]
    public void TrendUnit_vide_affiche_une_evolution_en_nombre()
    {
        var cut = RenderComponent<UiStatCard>(p => p.Add(c => c.Trend, 3m).Add(c => c.TrendUnit, ""));

        Assert.EndsWith("+3", cut.Find(".ui-stat-trend").TextContent.Trim());
    }

    [Fact]
    public void OnClick_rend_un_bouton_qui_declenche_l_action()
    {
        var clicks = 0;
        var cut = RenderComponent<UiStatCard>(p => p.Add(c => c.Title, "À traiter").Add(c => c.OnClick, () => clicks++));

        var button = cut.Find("button.ui-stat");
        Assert.Equal("button", button.GetAttribute("type"));
        Assert.Contains("ui-stat-clickable", Classes(button));
        button.Click();
        Assert.Equal(1, clicks);
    }

    [Fact]
    public void Href_rend_un_lien()
    {
        var link = RenderComponent<UiStatCard>(p => p.Add(c => c.Href, "/factures")).Find("a.ui-stat");

        Assert.Equal("/factures", link.GetAttribute("href"));
        Assert.Contains("ui-stat-clickable", Classes(link));
    }

    [Fact]
    public void Un_bouton_ne_contient_que_du_contenu_de_phrase()
    {
        var cut = RenderComponent<UiStatCard>(p => p
            .Add(c => c.Title, "t").Add(c => c.Value, 1).Add(c => c.Description, "d").Add(c => c.Trend, 2m)
            .Add(c => c.Icon, Icons.Material.Filled.People).Add(c => c.OnClick, () => { }));

        Assert.Empty(cut.FindAll("button div, button p, button section"));
    }

    [Fact]
    public void Loading_remplace_la_valeur_par_un_squelette()
    {
        var cut = RenderComponent<UiStatCard>(p => p.Add(c => c.Value, 42).Add(c => c.Loading, true));

        Assert.Equal("true", cut.Find(".ui-stat").GetAttribute("aria-busy"));
        Assert.NotNull(cut.Find(".ui-stat-skeleton"));
        Assert.Empty(cut.FindAll(".ui-stat-number"));
    }

    [Fact]
    public void Dense_Class_Style_et_attributs_libres_sont_transmis()
    {
        var root = RenderComponent<UiStatCard>(p => p
            .Add(c => c.Dense, true).Add(c => c.Class, "ma-carte").Add(c => c.Style, "min-height: 8rem")
            .AddUnmatched("data-test", "kpi")).Find(".ui-stat");

        Assert.Contains("ui-stat-dense", Classes(root));
        Assert.Contains("ma-carte", Classes(root));
        Assert.Equal("min-height: 8rem", root.GetAttribute("style"));
        Assert.Equal("kpi", root.GetAttribute("data-test"));
        Assert.Null(root.GetAttribute("aria-busy"));
    }

    [Fact]
    public void Le_contenu_libre_s_affiche_en_bas()
    {
        var cut = RenderComponent<UiStatCard>(p => p.AddChildContent("<em>extra</em>"));

        Assert.Equal("extra", cut.Find(".ui-stat-extra em").TextContent);
    }
}
