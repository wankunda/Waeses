using Microsoft.Playwright;
using WaesesUIDocs.Docs;
using static Microsoft.Playwright.Assertions;

namespace WaesesUIDocs.E2E;

/// <summary>
/// Classes utilitaires dans un vrai navigateur : la feuille livrée (waeses.min.css) applique bien les valeurs annoncées
/// par la page « Classes utilitaires », anciens noms compris. Le contrôle axe-core de la page est fait par AccessibilityTests.
/// </summary>
[Collection(DocsSiteCollection.Name)]
public sealed class UtilityClassesTests(DocsSiteFixture site)
{
    private const string Href = "guides/classes-utilitaires";

    [Fact]
    public async Task La_page_liste_toutes_les_classes_et_affiche_ses_exemples()
    {
        await using var session = await DocsSession.OpenAsync(site, Href);

        await Expect(session.Page.Locator(".utility-table td[data-title='Classe']")).ToHaveCountAsync(UtilityClasses.All.Count());
        await Expect(session.Page.Locator(".doc-example-preview")).ToHaveCountAsync(3);
        Assert.Empty(session.Problems);
    }

    [Theory]
    [InlineData("mt-sm", "margin-top", "24px")]
    [InlineData("mr-xs", "margin-right", "16px")]
    [InlineData("mx-md", "margin-left", "32px")]
    [InlineData("mx-md", "margin-right", "32px")]
    [InlineData("pl-lg", "padding-left", "64px")]
    [InlineData("px-sm", "padding-right", "24px")]
    [InlineData("py-0", "padding-top", "0px")]
    [InlineData("gap-xs", "row-gap", "4px")]
    [InlineData("gap-sm", "row-gap", "8px")]
    // Flexbox et position : une valeur de chaque propriété.
    [InlineData("flex-row-reverse", "flex-direction", "row-reverse")]
    [InlineData("flex-nowrap", "flex-wrap", "nowrap")]
    [InlineData("justify-space-evenly", "justify-content", "space-evenly")]
    [InlineData("align-baseline", "align-items", "baseline")]
    [InlineData("align-content-space-between", "align-content", "space-between")]
    [InlineData("align-self-end", "align-self", "end")]
    [InlineData("flex-1", "flex-grow", "1")]
    [InlineData("flex-none", "flex-shrink", "0")]
    [InlineData("order-last", "order", "99")]
    [InlineData("position-static", "position", "static")]
    // Anciens noms : valeurs d'origine.
    [InlineData("m-xm", "margin-top", "16px")]
    [InlineData("pt-xm", "padding-top", "16px")]
    [InlineData("me-sm", "margin-left", "24px")]
    [InlineData("me-sm", "margin-top", "0px")]
    [InlineData("pe-md", "padding-right", "32px")]
    [InlineData("me-2", "margin-right", "8px")]
    [InlineData("align_content-center", "align-content", "center")]
    // Combinaisons : un côté précis l'emporte sur un axe.
    [InlineData("my-sm ml-lg", "margin-left", "64px")]
    [InlineData("my-sm ml-lg", "margin-top", "24px")]
    [InlineData("mx-auto mr-0", "margin-right", "0px")]
    public async Task Les_classes_appliquent_leur_valeur(string classes, string property, string expected)
    {
        await using var session = await DocsSession.OpenAsync(site, Href);
        Assert.Equal(expected, await ComputedAsync(session.Page, classes, property));
    }

    [Theory]
    [InlineData(ColorScheme.Light)]
    [InlineData(ColorScheme.Dark)]
    public async Task Les_couleurs_semantiques_suivent_le_theme(ColorScheme scheme)
    {
        await using var session = await DocsSession.OpenAsync(site, Href, scheme: scheme);

        foreach (var color in new[] { "success", "danger", "warning", "info" })
        {
            var fromClass = await ComputedAsync(session.Page, $"text-{color}", "color");
            var fromTheme = await ComputedAsync(session.Page, "", "color", $"color: var(--{color})");
            Assert.True(fromTheme == fromClass, $"text-{color} ({scheme}) : {fromClass} au lieu de {fromTheme}.");
        }
    }

    // Crée un élément de test dans la page, lit sa valeur calculée puis le retire.
    private static async Task<string> ComputedAsync(IPage page, string classes, string property, string style = "") =>
        await page.EvaluateAsync<string>(
            """
            ([classes, property, style]) => {
                const el = document.createElement('div');
                el.className = classes;
                el.setAttribute('style', 'display:flex;transition:none;' + style);
                document.querySelector('.docs-content').appendChild(el);
                const value = getComputedStyle(el).getPropertyValue(property);
                el.remove();
                return value;
            }
            """,
            new[] { classes, property, style });
}
