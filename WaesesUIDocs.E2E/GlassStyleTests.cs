using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;

namespace WaesesUIDocs.E2E;

/// <summary>
/// Style « verre dépoli » (<c>UiVisualStyle.Glass</c>). Le site de documentation l'active avec <c>?style=glass</c> dans l'adresse.
/// On vérifie que l'attribut est posé, qu'il reste en naviguant, et qu'axe-core ne trouve pas de violation grave
/// (en particulier de contraste) sur les pages riches en surfaces translucides, en clair et en sombre.
/// </summary>
[Collection(DocsSiteCollection.Name)]
public sealed class GlassStyleTests(DocsSiteFixture site)
{
    private static readonly string[] Pages =
    {
        "guides/theme",
        "composants/cartes-et-listes",
        "composants/boutons",
        "composants/champ-de-saisie",
        "composants/cases-et-curseurs",
        "composants/formulaire",
        "composants/alertes-et-etats",
        "composants/menus",
        "composants/dialogues"
    };

    public static IEnumerable<object[]> PagesAndSchemes() =>
        Pages.SelectMany(href => new[] { ColorScheme.Light, ColorScheme.Dark }.Select(scheme => new object[] { href, scheme }));

    [Fact]
    public async Task Le_parametre_style_pose_l_attribut_et_le_garde_en_naviguant()
    {
        await using var session = await DocsSession.OpenAsync(site, "composants/boutons?style=glass");
        var root = session.Page.Locator("html");
        await Assertions.Expect(root).ToHaveAttributeAsync("data-ui-style", "glass");

        // Les boutons pleins deviennent du verre teinté : leur fond laisse passer ce qui est derrière.
        // Sans transitions : juste après la pose de l'attribut, la couleur serait lue en plein fondu.
        await session.Page.AddStyleTagAsync(new PageAddStyleTagOptions { Content = "*, *::before, *::after { transition: none !important; animation: none !important; }" });
        var button = await session.Page.EvaluateAsync<string>("() => getComputedStyle(document.querySelector('.ui-btn-filled, .ui-btn-primary')).backgroundColor");
        Assert.Matches(@"rgba\(.*,\s*0?\.\d+\)|/\s*0?\.\d+\)", button);   // alpha < 1 : « rgba(…, 0.8) » ou « color(srgb … / 0.8) »

        // Navigation interne (sans rechargement) : le layout garde le style choisi.
        await session.Page.Locator("a[href='composants/cartes-et-listes']").First.ClickAsync();
        await session.Page.WaitForURLAsync("**/composants/cartes-et-listes");
        await Assertions.Expect(root).ToHaveAttributeAsync("data-ui-style", "glass");

        // Le flou est bien appliqué aux cartes (sur leur pseudo-élément ::before).
        var blur = await session.Page.EvaluateAsync<string>(
            "() => getComputedStyle(document.querySelector('.ui-card'), '::before').backdropFilter");
        Assert.Contains("blur", blur);

        // Le cadre d'exemple du site est transparent en verre : les cartes posées dedans montrent l'effet.
        var frame = await session.Page.EvaluateAsync<string>("() => getComputedStyle(document.querySelector('.doc-example')).backgroundColor");
        Assert.Equal("rgba(0, 0, 0, 0)", frame);

        await session.GotoAsync("composants/boutons?style=default");
        await Assertions.Expect(root).Not.ToHaveAttributeAsync("data-ui-style", "glass");
        Assert.Empty(session.Problems);
    }

    [Fact]
    public async Task Sans_parametre_le_style_par_defaut_ne_change_pas()
    {
        await using var session = await DocsSession.OpenAsync(site, "composants/cartes-et-listes");
        await session.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        Assert.Null(await session.Page.Locator("html").GetAttributeAsync("data-ui-style"));
        var background = await session.Page.EvaluateAsync<string>("() => getComputedStyle(document.querySelector('.ui-card')).backgroundColor");
        Assert.NotEqual("rgba(0, 0, 0, 0)", background);
    }

    [Theory]
    [MemberData(nameof(PagesAndSchemes))]
    public async Task Aucune_violation_grave_ou_critique_en_verre(string href, ColorScheme scheme)
    {
        await using var session = await DocsSession.OpenAsync(site, href + "?style=glass", scheme: scheme);
        await session.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Assertions.Expect(session.Page.Locator("html")).ToHaveAttributeAsync("data-ui-style", "glass");

        // Comme AccessibilityTests : sans transitions, on mesure les couleurs finales.
        await session.Page.AddStyleTagAsync(new PageAddStyleTagOptions { Content = "*, *::before, *::after { transition: none !important; animation: none !important; }" });

        var results = await session.Page.RunAxe(new AxeRunOptions
        {
            RunOnly = new RunOnlyOptions { Type = "tag", Values = new List<string> { "wcag2a", "wcag2aa", "wcag21a", "wcag21aa" } }
        });

        var blocking = results.Violations.Where(v => v.Impact is "critical" or "serious").ToList();
        Assert.True(blocking.Count == 0, Describe(href, scheme, blocking));
    }

    // DOCS_E2E_SCREENSHOTS : dossier où enregistrer des captures du style verre (la CI les publie comme artefact).
    private static readonly string? ScreenshotDirectory = Environment.GetEnvironmentVariable("DOCS_E2E_SCREENSHOTS");

    public static IEnumerable<object[]> Schemes() => new[] { new object[] { ColorScheme.Light }, new object[] { ColorScheme.Dark } };

    [Theory]
    [MemberData(nameof(Schemes))]
    public async Task Un_dialogue_ouvert_est_en_verre_et_reste_accessible(ColorScheme scheme)
    {
        await using var session = await DocsSession.OpenAsync(site, "composants/cartes-et-listes?style=glass", scheme: scheme);
        await session.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await session.Page.AddStyleTagAsync(new PageAddStyleTagOptions { Content = "*, *::before, *::after { transition: none !important; animation: none !important; }" });
        await CaptureAsync(session, $"cartes-{scheme}");

        foreach (var href in new[] { "composants/champ-de-saisie", "composants/cases-et-curseurs", "composants/alertes-et-etats", "composants/boutons" })
        {
            await session.Page.Locator($"a[href='{href}']").First.ClickAsync();
            await session.Page.WaitForURLAsync("**/" + href);
            await session.WaitForReadyAsync();
            await CaptureAsync(session, $"{href.Split('/')[^1]}-{scheme}");
        }

        await session.Page.Locator("a[href='composants/dialogues']").First.ClickAsync();
        await session.Page.WaitForURLAsync("**/composants/dialogues");
        await session.WaitForReadyAsync();
        await session.Preview("Dialogue avec un composant").GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Renommer le projet" }).ClickAsync();

        var dialog = session.Page.GetByRole(AriaRole.Dialog, new PageGetByRoleOptions { Name = "Renommer le projet" });
        await Assertions.Expect(dialog).ToBeVisibleAsync();
        var blur = await session.Page.EvaluateAsync<string>("() => getComputedStyle(document.querySelector('.ui-modal-box')).backdropFilter");
        Assert.Contains("blur", blur);
        await CaptureAsync(session, $"dialogue-{scheme}");

        var results = await session.Page.RunAxe(new AxeRunOptions
        {
            RunOnly = new RunOnlyOptions { Type = "tag", Values = new List<string> { "wcag2a", "wcag2aa", "wcag21a", "wcag21aa" } }
        });
        var blocking = results.Violations.Where(v => v.Impact is "critical" or "serious").ToList();
        Assert.True(blocking.Count == 0, Describe("composants/dialogues (dialogue ouvert)", scheme, blocking));
        Assert.Empty(session.Problems);
    }

    private static async Task CaptureAsync(DocsSession session, string name)
    {
        if (string.IsNullOrEmpty(ScreenshotDirectory)) return;
        Directory.CreateDirectory(ScreenshotDirectory);
        await session.Page.ScreenshotAsync(new PageScreenshotOptions { Path = Path.Combine(ScreenshotDirectory, $"verre-{name.ToLowerInvariant()}.png") });
    }

    private static string Describe(string href, ColorScheme scheme, IEnumerable<AxeResultItem> violations)
    {
        var lines = violations.Select(v =>
            $"  [{v.Impact}] {v.Id} — {v.Help} ({v.Nodes.Length} élément(s))\n" +
            string.Join("\n", v.Nodes.Take(14).Select(n => $"      {n.Target}\n        {(n.Html.Length <= 120 ? n.Html : n.Html[..120] + "…")}")));
        return $"/{href}?style=glass ({scheme}) :\n{string.Join("\n", lines)}";
    }
}
