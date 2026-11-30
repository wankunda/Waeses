using System.Globalization;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace WaesesUI.Tests;

public sealed class DecimalInputAndDatePickerTests : TestContext
{
    private readonly CultureInfo _previousCulture = CultureInfo.CurrentCulture;

    public DecimalInputAndDatePickerTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddWaesesUIServices();
        CultureInfo.CurrentCulture = new CultureInfo("fr-FR");
    }

    protected override void Dispose(bool disposing)
    {
        CultureInfo.CurrentCulture = _previousCulture;
        base.Dispose(disposing);
    }

    private IRenderedComponent<UiInput<decimal?>> RenderNumber(decimal? value, Action<decimal?> onChange, string? step = null) =>
        RenderComponent<UiInput<decimal?>>(p =>
        {
            p.Add(c => c.Type, "number");
            p.Add(c => c.Value, value);
            p.Add(c => c.ValueChanged, EventCallback.Factory.Create<decimal?>(this, onChange));
            p.Add(c => c.ValueExpression, () => value);
            if (step != null) p.Add(c => c.Step, step);
        });

    [Fact]
    public void Un_champ_number_affiche_la_valeur_avec_un_point_meme_en_francais()
    {
        var cut = RenderNumber(12.5m, _ => { });

        // « 12,5 » serait invalide pour un <input type="number"> et le champ resterait vide.
        Assert.Equal("12.5", cut.Find("input").GetAttribute("value"));
    }

    [Theory]
    [InlineData("12.5")]   // ce que le navigateur envoie
    [InlineData("12,5")]   // virgule française
    public void Un_champ_number_accepte_le_point_et_la_virgule(string saisie)
    {
        decimal? recu = null;
        var cut = RenderNumber(null, v => recu = v);

        cut.Find("input").Change(saisie);

        Assert.Equal(12.5m, recu);
        Assert.Equal("false", cut.Find("input").GetAttribute("aria-invalid") ?? "false");
    }

    [Fact]
    public void Un_champ_number_decimal_autorise_toutes_les_decimales_sauf_pas_explicite()
    {
        Assert.Equal("any", RenderNumber(null, _ => { }).Find("input").GetAttribute("step"));
        Assert.Equal("0.01", RenderNumber(null, _ => { }, step: "0.01").Find("input").GetAttribute("step"));
        var entier = 0;
        Assert.Null(RenderComponent<UiInput<int>>(p => p.Add(c => c.Type, "number").Add(c => c.ValueExpression, () => entier))
            .Find("input").GetAttribute("step"));
    }

    [Fact]
    public void Un_champ_texte_garde_le_format_de_la_culture()
    {
        decimal? valeur = 12.5m;
        var cut = RenderComponent<UiInput<decimal?>>(p => p
            .Add(c => c.Value, valeur)
            .Add(c => c.ValueExpression, () => valeur));

        Assert.Equal("12,5", cut.Find("input").GetAttribute("value"));
    }

    [Fact]
    public async Task DatePicker_libere_retire_ses_ecouteurs_et_ignore_un_CloseOverlay_tardif()
    {
        DateTime? date = null;
        var cut = RenderComponent<UiDatePicker>(p => p.Add(c => c.ValueExpression, () => date));
        cut.Find("button.ui-datepicker-trigger").Click();
        var picker = cut.Instance;

        await cut.InvokeAsync(() => picker.DisposeAsync().AsTask());

        var calls = JSInterop.Invocations.Select(i => i.Identifier).ToList();
        var teardown = calls.IndexOf("UiInterop.teardownOverlay");
        Assert.True(teardown >= 0, "teardownOverlay doit être appelé");

        // Un appel JS arrivé après la libération ne doit rien faire (ni exception, ni rendu).
        await cut.InvokeAsync(picker.CloseOverlay);
    }
}
