using Bunit;
using Microsoft.AspNetCore.Components;

namespace WaesesUI.Tests;

/// <summary>État ouvert/fermé de UiAccordionItem : un re-rendu du parent ne doit pas refermer un élément ouvert au clic.</summary>
public sealed class AccordionTests : BunitContext
{
    private IRenderedComponent<UiAccordionItem> RenderItem(bool isOpen = false, EventCallback<bool>? changed = null) =>
        Render<UiAccordionItem>(p =>
        {
            p.Add(c => c.Title, "Détails");
            p.Add(c => c.IsOpen, isOpen);
            if (changed is { } callback) p.Add(c => c.IsOpenChanged, callback);
            p.Add(c => c.ChildContent, b => b.AddMarkupContent(0, "<p class=\"corps\">Corps</p>"));
        });

    [Fact]
    public void Un_re_rendu_du_parent_avec_la_meme_valeur_ne_referme_pas_l_element()
    {
        var cut = RenderItem(isOpen: false);
        cut.Find("button.ui-accordion-header").Click();
        Assert.Single(cut.FindAll(".corps"));

        // Le parent se redessine (par exemple après l'ajout d'une ligne) et renvoie toujours IsOpen = false
        cut.Render(p => p.Add(c => c.Title, "Détails (1)").Add(c => c.IsOpen, false));

        Assert.Single(cut.FindAll(".corps"));
        Assert.Equal("true", cut.Find("button.ui-accordion-header").GetAttribute("aria-expanded"));
    }

    [Fact]
    public void Une_nouvelle_valeur_venue_du_parent_est_appliquee()
    {
        var cut = RenderItem(isOpen: false);

        cut.Render(p => p.Add(c => c.IsOpen, true));
        Assert.Single(cut.FindAll(".corps"));

        cut.Render(p => p.Add(c => c.IsOpen, false));
        Assert.Empty(cut.FindAll(".corps"));
    }

    [Fact]
    public void IsOpenChanged_previent_le_parent_a_chaque_clic()
    {
        var valeurs = new List<bool>();
        var cut = RenderItem(changed: EventCallback.Factory.Create<bool>(this, valeurs.Add));

        cut.Find("button.ui-accordion-header").Click();
        cut.Find("button.ui-accordion-header").Click();

        Assert.Equal(new[] { true, false }, valeurs);
    }

    [Fact]
    public void Avec_bind_IsOpen_le_parent_peut_refermer_l_element()
    {
        var ouvert = false;
        var cut = RenderItem(changed: EventCallback.Factory.Create<bool>(this, v => ouvert = v));
        cut.Find("button.ui-accordion-header").Click();
        Assert.True(ouvert);

        cut.Render(p => p.Add(c => c.IsOpen, false));   // le parent décide de fermer

        Assert.Empty(cut.FindAll(".corps"));
    }

    [Fact]
    public void Ouvrir_un_element_ferme_les_autres_et_previent_leur_parent()
    {
        var premierOuvert = true;
        var cut = Render<UiAccordion>(p => p.Add(c => c.ChildContent, b =>
        {
            b.OpenComponent<UiAccordionItem>(0);
            b.AddAttribute(1, nameof(UiAccordionItem.Title), "Premier");
            b.AddAttribute(2, nameof(UiAccordionItem.IsOpen), premierOuvert);
            b.AddAttribute(3, nameof(UiAccordionItem.IsOpenChanged), EventCallback.Factory.Create<bool>(this, v => premierOuvert = v));
            b.AddAttribute(4, nameof(UiAccordionItem.ChildContent), (RenderFragment)(c => c.AddMarkupContent(0, "<p class=\"un\">1</p>")));
            b.CloseComponent();
            b.OpenComponent<UiAccordionItem>(5);
            b.AddAttribute(6, nameof(UiAccordionItem.Title), "Second");
            b.AddAttribute(7, nameof(UiAccordionItem.ChildContent), (RenderFragment)(c => c.AddMarkupContent(0, "<p class=\"deux\">2</p>")));
            b.CloseComponent();
        }));
        Assert.Single(cut.FindAll(".un"));

        cut.FindAll("button.ui-accordion-header")[1].Click();

        Assert.Empty(cut.FindAll(".un"));
        Assert.Single(cut.FindAll(".deux"));
        Assert.False(premierOuvert);
    }
}
