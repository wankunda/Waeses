using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;
using WaesesUIDocs.Docs;

namespace WaesesUIDocs.E2E;

/// <summary>
/// Style « verre dépoli » (<c>UiVisualStyle.Glass</c>). Le site de documentation l'active avec <c>?style=glass</c> dans l'adresse.
/// On vérifie que l'attribut est posé, qu'il reste en naviguant, et qu'axe-core ne trouve pas de violation grave
/// (en particulier de contraste) sur les pages riches en surfaces translucides, en clair et en sombre.
/// </summary>
[Collection(DocsSiteCollection.Name)]
public sealed class GlassStyleTests(DocsSiteFixture site)
{
    // Toutes les pages de la documentation : chaque composant doit rester accessible en verre, en clair et en sombre.
    private static readonly string[] Pages = DocsCatalog.Entries.Select(e => e.Href).ToArray();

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

        // Le fond de page est une seule couleur (teinte de la couleur principale), sans dégradé ni taches.
        var page = await session.Page.EvaluateAsync<string[]>("() => { const s = getComputedStyle(document.body); return [s.backgroundImage, s.backgroundColor]; }");
        Assert.Equal("none", page[0]);
        Assert.NotEqual("rgba(0, 0, 0, 0)", page[1]);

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

    [Theory]
    [MemberData(nameof(Schemes))]
    public async Task Champs_listes_progression_et_toasts_sont_en_verre(ColorScheme scheme)
    {
        const string NoTransitions = "*, *::before, *::after { transition: none !important; animation: none !important; }";
        await using var session = await DocsSession.OpenAsync(site, "composants/champ-de-saisie?style=glass", scheme: scheme);
        await session.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await session.Page.AddStyleTagAsync(new PageAddStyleTagOptions { Content = NoTransitions });

        // Champ de texte : verre translucide et flouté.
        var input = await session.Page.EvaluateAsync<string[]>(
            "() => { const s = getComputedStyle(document.querySelector('.ui-input')); return [s.backgroundColor, s.backdropFilter]; }");
        Assert.Matches(@"rgba\(.*,\s*0?\.\d+\)|/\s*0?\.\d+\)", input[0]);
        Assert.Contains("blur", input[1]);
        await CaptureAsync(session, $"champs-{scheme}");

        // Liste de choix : flèche dessinée à la place de celle du navigateur.
        await session.GotoAsync("composants/liste-de-choix?style=glass");
        await session.Page.AddStyleTagAsync(new PageAddStyleTagOptions { Content = NoTransitions });
        var select = await session.Page.EvaluateAsync<string[]>(
            "() => { const s = getComputedStyle(document.querySelector('select.ui-select')); return [s.appearance, s.backgroundImage]; }");
        Assert.Equal("none", select[0]);
        Assert.Contains("data:image/svg+xml", select[1]);
        await CaptureAsync(session, $"listes-{scheme}");

        // Barre de progression : rail bordé en verre, barre avec une lueur.
        await session.GotoAsync("composants/progression-et-chargement?style=glass");
        await session.Page.AddStyleTagAsync(new PageAddStyleTagOptions { Content = NoTransitions });
        var progress = await session.Page.EvaluateAsync<string[]>(
            "() => [getComputedStyle(document.querySelector('.ui-progress-track')).borderTopWidth, getComputedStyle(document.querySelector('.ui-progress-fill')).boxShadow]");
        Assert.Equal("1px", progress[0]);
        Assert.NotEqual("none", progress[1]);
        await CaptureAsync(session, $"progression-{scheme}");

        // Toast : verre teinté, fine bordure de sa couleur au lieu du liseré épais, et lisible.
        await session.GotoAsync("composants/dialogues?style=glass");
        await session.Page.AddStyleTagAsync(new PageAddStyleTagOptions { Content = NoTransitions });
        await session.Preview("Notifications").GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Information" }).ClickAsync();
        var toast = session.Page.Locator(".ui-toast-info");
        await Assertions.Expect(toast).ToBeVisibleAsync();
        var toastStyle = await toast.EvaluateAsync<string[]>("t => { const s = getComputedStyle(t); return [s.borderLeftWidth, s.backdropFilter, s.backgroundColor]; }");
        Assert.Equal("1px", toastStyle[0]);
        Assert.Contains("blur", toastStyle[1]);
        Assert.Matches(@"rgba\(.*,\s*0?\.\d+\)|/\s*0?\.\d+\)", toastStyle[2]);
        await CaptureAsync(session, $"toast-{scheme}");

        var results = await session.Page.RunAxe(new AxeRunOptions
        {
            RunOnly = new RunOnlyOptions { Type = "tag", Values = new List<string> { "wcag2a", "wcag2aa", "wcag21a", "wcag21aa" } }
        });
        var blocking = results.Violations.Where(v => v.Impact is "critical" or "serious").ToList();
        Assert.True(blocking.Count == 0, Describe("composants/dialogues (toast affiché)", scheme, blocking));
        Assert.Empty(session.Problems);
    }

    // Pour chaque famille : une page, un élément et la propriété qui prouve qu'il est en verre.
    // "blur" : le flou est porté par le pseudo-élément ::before (panneaux) ; "alpha" : le fond laisse passer ce qui est derrière.
    public static IEnumerable<object[]> GlassSamples() => new[]
    {
        new object[] { "composants/cartes-et-listes", ".ui-stat", "blur" },
        new object[] { "composants/cartes-et-listes", ".ui-list-item", "blur" },
        new object[] { "composants/onglets-et-accordeon", ".ui-accordion-item", "blur" },
        new object[] { "composants/onglets-et-accordeon", ".ui-tab-btn.active", "alpha" },
        new object[] { "composants/table", ".ui-table-container", "blur" },
        new object[] { "composants/table", ".ui-table th", "alpha" },
        new object[] { "composants/avatars-badges-puces", ".ui-badge:not(.ui-badge-dot)", "alpha" },
        new object[] { "composants/avatars-badges-puces", ".ui-chip", "alpha" },
        new object[] { "composants/alertes-et-etats", ".ui-callout", "alpha" },
        new object[] { "composants/dates-et-heures", ".ui-cal", "blur" },
        new object[] { "composants/navigation", ".ui-step-active .ui-step-number", "alpha" },
        new object[] { "composants/navigation", ".ui-navbar", "alpha" },
    };

    [Theory]
    [MemberData(nameof(GlassSamples))]
    public async Task Chaque_famille_de_composants_est_en_verre(string href, string selector, string kind)
    {
        await using var session = await DocsSession.OpenAsync(site, href + "?style=glass");
        await session.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await session.Page.AddStyleTagAsync(new PageAddStyleTagOptions { Content = "*, *::before, *::after { transition: none !important; animation: none !important; }" });
        var element = session.Page.Locator(selector).First;
        await Assertions.Expect(element).ToBeAttachedAsync();

        if (kind == "blur")
        {
            var blur = await element.EvaluateAsync<string>("e => getComputedStyle(e, '::before').backdropFilter");
            Assert.Contains("blur", blur);
        }
        else
        {
            var background = await element.EvaluateAsync<string>("e => getComputedStyle(e).backgroundColor");
            Assert.Matches(@"rgba\(.*,\s*0?\.\d+\)|/\s*0?\.\d+\)", background);
        }
        Assert.Empty(session.Problems);
    }

    [Theory]
    [MemberData(nameof(Schemes))]
    public async Task Captures_des_autres_composants_en_verre(ColorScheme scheme)
    {
        if (string.IsNullOrEmpty(ScreenshotDirectory)) return;
        await using var session = await DocsSession.OpenAsync(site, "composants/cartes-et-listes?style=glass", scheme: scheme);
        foreach (var href in new[] { "composants/cartes-et-listes", "composants/avatars-badges-puces", "composants/onglets-et-accordeon", "composants/table", "composants/navigation", "composants/alertes-et-etats" })
        {
            await session.GotoAsync(href + "?style=glass");
            await session.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await CaptureAsync(session, $"{href.Split('/')[^1]}-{scheme}");
        }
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
