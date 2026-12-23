using Microsoft.Playwright;

namespace WaesesUIDocs.E2E;

/// <summary>
/// UiAutocomplete sans UiPopoverProvider : la liste est rendue en place et doit s'ouvrir sous le champ, sans recouvrir
/// le libellé ni le texte saisi. Le site de doc a un provider, donc le test reproduit dans la page le balisage que le
/// composant rend sans provider (voir UiAutocomplete.razor) et mesure la position réelle avec la feuille livrée.
/// </summary>
[Collection(DocsSiteCollection.Name)]
public sealed class AutocompleteLayoutTests(DocsSiteFixture site)
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task La_liste_sans_provider_s_ouvre_sous_le_champ_sans_deplacer_la_suite(bool withHelperText)
    {
        await using var session = await DocsSession.OpenAsync(site, "guides/classes-utilitaires");

        var m = await session.Page.EvaluateAsync<double[]>(
            """
            (withHelper) => {
                const group = document.createElement('div');
                group.className = 'ui-form-group ui-autocomplete';
                group.innerHTML =
                    '<label class="ui-label">Ville</label>' +
                    '<div class="ui-input-wrapper ui-autocomplete-wrapper"><input class="ui-input ui-input-has-suffix" value="Par"></div>' +
                    (withHelper ? '<div class="ui-helper-text">Tapez le début du nom</div>' : '');
                document.querySelector('.docs-content').prepend(group);

                const heightClosed = group.getBoundingClientRect().height;
                const anchor = document.createElement('div');
                anchor.className = 'ui-autocomplete-inline';
                anchor.innerHTML = '<div class="ui-autocomplete-dropdown" role="listbox"><div class="ui-autocomplete-option">Paris</div></div>';
                group.querySelector('.ui-autocomplete-wrapper').after(anchor);

                const input = group.querySelector('input').getBoundingClientRect();
                const list = group.querySelector('.ui-autocomplete-dropdown').getBoundingClientRect();
                const result = [input.bottom, list.top, input.left, list.left, input.width, list.width,
                                heightClosed, group.getBoundingClientRect().height];
                group.remove();
                return result;
            }
            """,
            withHelperText);

        double inputBottom = m[0], listTop = m[1], inputLeft = m[2], listLeft = m[3], inputWidth = m[4], listWidth = m[5];
        double heightClosed = m[6], heightOpen = m[7];

        Assert.True(listTop >= inputBottom, $"La liste commence à {listTop}px, au-dessus du bas du champ ({inputBottom}px) : elle cache la saisie.");
        Assert.True(listTop <= inputBottom + 12, $"La liste commence à {listTop}px, trop loin sous le champ ({inputBottom}px).");
        Assert.True(Math.Abs(listLeft - inputLeft) < 1, $"La liste est décalée : {listLeft}px au lieu de {inputLeft}px.");
        Assert.True(Math.Abs(listWidth - inputWidth) < 1, $"La liste fait {listWidth}px de large au lieu de {inputWidth}px.");
        Assert.True(Math.Abs(heightOpen - heightClosed) < 0.5, $"Ouvrir la liste change la hauteur du groupe : {heightClosed}px puis {heightOpen}px.");
        Assert.Empty(session.Problems);
    }
}
