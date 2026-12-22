using System.Text.RegularExpressions;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using WaesesUIDocs.Docs;

namespace WaesesUI.Tests;

/// <summary>
/// Classes utilitaires : la section « CLASSES UTILITAIRES » de theme.css et la liste documentée (UtilityClasses) concordent,
/// l'échelle est complète, et les anciens noms gardent leur valeur d'origine.
/// </summary>
public sealed partial class UtilityClassesTests : BunitContext
{
    private static readonly Lazy<IReadOnlyDictionary<string, string>> Section = new(ReadSection);

    public UtilityClassesTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddWaesesUIServices();
    }

    // ---------- Lecture de theme.css ----------
    private static IReadOnlyDictionary<string, string> ReadSection()
    {
        var css = File.ReadAllText(Path.Combine(FindRepositoryRoot(), "WaesesUI", "Styles", "theme.css")).Replace("\r\n", "\n");
        var start = css.IndexOf("CLASSES UTILITAIRES (début)", StringComparison.Ordinal);
        var end = css.IndexOf("CLASSES UTILITAIRES (fin)", StringComparison.Ordinal);
        Assert.True(start > 0 && end > start, "Repères « CLASSES UTILITAIRES (début) » et « (fin) » introuvables dans theme.css.");

        var section = css[start..end];
        section = Comments().Replace(section[(section.IndexOf("*/", StringComparison.Ordinal) + 2)..], "");
        var rules = new Dictionary<string, string>();
        foreach (Match rule in Rule().Matches(section))
        {
            var name = rule.Groups["name"].Value;
            Assert.False(rules.ContainsKey(name), $".{name} est définie deux fois dans la section utilitaire.");
            rules[name] = Normalize(rule.Groups["body"].Value);
        }
        return rules;
    }

    private static string Normalize(string declarations) => string.Join("; ", declarations
        .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Select(d => Spaces().Replace(d, " ")));

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Waeses.slnx"))) return directory.FullName;
        }
        throw new InvalidOperationException("Waeses.slnx introuvable depuis " + AppContext.BaseDirectory);
    }

    // ---------- Concordance doc <-> CSS ----------
    [Fact]
    public void Chaque_classe_documentee_existe_avec_les_memes_declarations()
    {
        foreach (var item in UtilityClasses.All)
        {
            Assert.True(Section.Value.TryGetValue(item.Name, out var css), $".{item.Name} est documentée mais absente de theme.css.");
            Assert.True(css == item.Css, $".{item.Name} : « {css} » dans theme.css, « {item.Css} » dans la doc.");
        }
    }

    [Fact]
    public void Chaque_classe_de_la_section_est_documentee_une_seule_fois()
    {
        var documented = UtilityClasses.All.Select(c => c.Name).ToList();
        Assert.Equal(documented.Count, documented.Distinct().Count());
        Assert.Empty(Section.Value.Keys.Except(documented));
    }

    [Fact]
    public void Chaque_ancien_nom_indique_une_classe_existante()
    {
        foreach (var item in UtilityClasses.Legacy)
        {
            Assert.False(string.IsNullOrEmpty(item.ReplacedBy), $".{item.Name} : classe de remplacement manquante.");
            Assert.Contains(item.ReplacedBy!, Section.Value.Keys);
        }
    }

    // ---------- Échelle ----------
    public static IEnumerable<object[]> Families() =>
        new[] { "m", "mt", "mb", "ml", "mr", "mx", "my", "p", "pt", "pb", "pl", "pr", "px", "py", "gap" }.Select(f => new object[] { f });

    [Theory]
    [MemberData(nameof(Families))]
    public void Chaque_famille_a_toute_l_echelle(string family)
    {
        foreach (var size in new[] { "0", "xs", "sm", "md", "lg" })
        {
            Assert.True(Section.Value.ContainsKey($"{family}-{size}"), $".{family}-{size} manque.");
        }
    }

    [Theory]
    [InlineData("m-auto")]
    [InlineData("mx-auto")]
    [InlineData("ml-auto")]
    [InlineData("mr-auto")]
    public void Les_marges_auto_existent(string name) => Assert.Contains(name, Section.Value.Keys);

    [Theory]
    [InlineData("mt-sm", "margin-top: var(--ui-spacing-sm)")]
    [InlineData("mx-md", "margin-left: var(--ui-spacing-md); margin-right: var(--ui-spacing-md)")]
    [InlineData("pl-xs", "padding-left: var(--ui-spacing-xs)")]
    [InlineData("px-lg", "padding-left: var(--ui-spacing-lg); padding-right: var(--ui-spacing-lg)")]
    [InlineData("my-0", "margin-top: 0; margin-bottom: 0")]
    public void Les_nouvelles_classes_utilisent_les_variables_d_echelle(string name, string expected) =>
        Assert.Equal(expected, Section.Value[name]);

    // ---------- Anciens noms : valeurs d'origine (avant l'harmonisation) ----------
    [Theory]
    [InlineData("m-xm", "margin: 1rem")]
    [InlineData("p-xm", "padding: 1rem")]
    [InlineData("ml-xm", "margin-left: 1rem")]
    [InlineData("pt-xm", "padding-top: 1rem")]
    [InlineData("pb-xm", "padding-bottom: 1rem")]
    [InlineData("mt-xs", "margin-top: 1rem")]
    [InlineData("mb-sm", "margin-bottom: 1.5rem")]
    [InlineData("p-md", "padding: 2rem")]
    [InlineData("m-lg", "margin: 4rem")]
    [InlineData("my-sm", "margin: 1.5rem 0")]
    [InlineData("py-md", "padding: 2rem 0")]
    [InlineData("me-xs", "margin: 0 1rem")]
    [InlineData("pe-lg", "padding: 0 4rem")]
    [InlineData("me-1", "margin-right: 0.25rem !important")]
    [InlineData("me-2", "margin-right: 0.5rem !important")]
    [InlineData("me-3", "margin-right: 1rem !important")]
    [InlineData("mb-0", "margin-bottom: 0 !important")]
    [InlineData("m-0", "margin: 0")]
    [InlineData("p-0", "padding: 0")]
    [InlineData("gap-sm", "gap: var(--space-xs)")]
    [InlineData("gap-md", "gap: var(--space-md)")]
    [InlineData("gap-lg", "gap: var(--space-lg)")]
    [InlineData("align_content-center", "align-content: center")]
    [InlineData("text-blue", "color: #0b17f5")]
    [InlineData("text-white", "color: #e2e2eb")]
    [InlineData("text-black", "color: #000")]
    public void Les_anciens_noms_gardent_leur_valeur(string name, string expected)
    {
        var resolved = Section.Value[name]
            .Replace("var(--ui-spacing-xs)", "1rem").Replace("var(--ui-spacing-sm)", "1.5rem")
            .Replace("var(--ui-spacing-md)", "2rem").Replace("var(--ui-spacing-lg)", "4rem");
        Assert.Equal(expected, resolved);
    }

    [Theory]
    [InlineData("success", "#10b981")]
    [InlineData("danger", "#ef4444")]
    [InlineData("warning", "#f59e0b")]
    [InlineData("info", "#06b6d4")]
    public void Les_couleurs_semantiques_suivent_le_theme_avec_l_ancienne_couleur_en_repli(string color, string previous) =>
        Assert.Equal($"color: var(--{color}, {previous})", Section.Value[$"text-{color}"]);

    [Fact]
    public void L_echelle_par_defaut_garde_les_valeurs_d_origine()
    {
        var css = File.ReadAllText(Path.Combine(FindRepositoryRoot(), "WaesesUI", "Styles", "theme.css"));
        foreach (var (suffix, variable, value) in UtilityClasses.SpacingScale.Where(s => s.Variable.Length > 0))
        {
            Assert.Contains($"{variable}: {value};", css);
        }
    }

    // ---------- Page de doc ----------
    [Fact]
    public void La_page_liste_chaque_classe()
    {
        var cut = Render<WaesesUIDocs.Pages.UtilityClassesGuide>();
        var names = cut.FindAll(".utility-table td[data-title='Classe'] code").Select(c => c.TextContent.TrimStart('.')).ToHashSet();

        foreach (var item in UtilityClasses.All)
        {
            Assert.Contains(item.Name, names);
        }
        Assert.Equal("Classes utilitaires", cut.Find("h1").TextContent.Trim());
    }

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex Comments();

    [GeneratedRegex(@"\.(?<name>[\w-]+)\s*\{(?<body>[^{}]*)\}")]
    private static partial Regex Rule();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();
}
