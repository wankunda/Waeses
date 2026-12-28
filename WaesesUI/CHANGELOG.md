# Changelog

Format inspiré de [Keep a Changelog](https://keepachangelog.com/fr/1.1.0/). Les versions suivent [SemVer](https://semver.org/lang/fr/).

## [Non publié]

## [1.4.2] - 2026-12-28

### Corrigé
- `UiButton` avec `Href` (rendu en lien `<a>`) : au survol, le style global des liens (`a:hover`) remplaçait la couleur du texte du bouton. Un bouton plein primaire avait alors un texte gris foncé sur fond bleu foncé, illisible (contraste 1,2:1). Les styles globaux des liens passent par `:where()` (spécificité nulle) : toute classe garde sa couleur, au repos comme au survol. Les boutons ne prennent plus la lueur (`text-shadow`) des liens. Les liens simples ne changent pas.
- Mode sombre, couleur primaire par défaut un peu plus claire (`--primary` 65 % → 70 % de luminosité, survol 77 %, actif 63 %) : le texte foncé des boutons pleins atteint 4,9:1 au lieu de 3,8:1 (WCAG AA). Sans effet si vous fixez la palette avec `UiThemeProvider Primary=…` ou une `UiThemeDefinition`.

## [1.4.1] - 2026-12-23

### Corrigé
- `UiAutocomplete` sans `UiPopoverProvider` : la liste de suggestions s'ouvrait par-dessus le libellé et le champ et cachait le texte saisi. Elle s'affiche maintenant juste sous le champ. Avec un `UiPopoverProvider`, rien ne change.

## [1.4.0] - 2026-12-22

### Ajouté
- Classes utilitaires flexbox, affichage et position complètes : `d-inline`, `d-inline-block`, `d-inline-flex`, `d-grid`, `d-inline-grid`, `d-table`, `d-table-row`, `d-table-cell`, `d-flow-root`, `d-contents` ; `flex-row`, `flex-row-reverse`, `flex-column-reverse`, `flex-nowrap`, `flex-wrap-reverse` ; `justify-space-evenly`, `justify-stretch` ; `align-start`, `align-end`, `align-stretch`, `align-baseline` ; `align-content-*` (start, end, space-between, space-around, space-evenly, stretch) ; `align-self-*` (auto, start, center, end, stretch, baseline) ; `flex-1`, `flex-auto`, `flex-initial`, `flex-none`, `flex-grow-0/1`, `flex-shrink-0/1` ; `order-first`, `order-0` à `order-5`, `order-last` ; `position-static`. Les classes existantes ne changent pas.

## [1.3.7]

Regroupe les changements publiés entre 1.2.0 et 1.3.7, sans les séparer par version.

### Ajouté
- Style « verre dépoli » (glassmorphism) en option : `<UiThemeProvider VisualStyle="UiVisualStyle.Glass" />` pose `data-ui-style="glass"` sur `<html>`. Cartes, dialogues, tiroir, menus, popovers et toasts deviennent translucides et floutés, en clair comme en sombre, sur un fond de page d'une seule couleur, une teinte de la couleur principale (`--glass-page-bg`). Boutons, cases à cocher, boutons radio, interrupteurs, curseurs, champs et alertes prennent aussi l'apparence verre : fond translucide teinté de leur couleur, bordure fine, lueur en mode sombre ; le texte coloré est mêlé à `--text-main` pour garder un contraste d'au moins 4,5:1. Les champs de texte et listes de choix sont en verre clair avec une ombre douce (liseré lumineux en sombre) et une flèche dessinée, les listes déroulantes et menus ont un survol teinté, les barres de progression un rail creusé et une barre lumineuse, et les toasts un verre teinté de leur type. Tous les autres composants suivent : statistiques, listes, accordéon, tableaux et grilles, calendrier, aperçu de fichier (panneaux en verre flouté) ; badges, puces, encadrés et état d'erreur (verre teinté de leur couleur) ; onglets, pagination, étapes, jours choisis, liens actifs de la barre et du menu latéral (verre teinté avec lueur au lieu d'un aplat) ; barre de navigation, menu latéral, pied de page et barre d'onglets ; infobulle, bloc de code, avatars, frise, squelettes, voile de chargement, indicateurs, anneau de progression, graphiques, séparateurs, images, carrousel et dépôt de fichiers. Retour à des surfaces pleines si le navigateur ne gère pas `backdrop-filter` ou si l'utilisateur demande moins de transparence. Le style par défaut ne change pas.
- `UiCommandPalette` : recherche d'actions groupées, raccourci global (`Ctrl+K` par défaut), navigation clavier et commandes asynchrones. `IUiCommandPaletteService.OpenAsync` permet de l'ouvrir depuis n'importe quel composant.
- `UiTreeView<TItem>` / `UiTreeNode<TItem>` : arborescence hiérarchique avec sélection liée, modèles de rendu, états désactivés, expansion et navigation clavier accessible.
- `IsOpen` / `IsOpenChanged` sur `UiNavMenu` et `UiNavBar` pour gérer leur état d'ouverture depuis le parent (`@bind-IsOpen`).
- Service de dialogues complet (`IUiDialogService`, `IUiDialogInstance`, `UiDialogOptions`...) :
  - `UiDialog` : `TitleContent`, `DialogContent`, `DialogActions`, `ContentClass`, `ActionsClass`, `TitleClass`, `Gutters`, `OnBackdropClick`. Dans un composant affiché par `IUiDialogService`, il dessine l'en-tête, le contenu et le pied. Déclaré dans une page avec `@bind-Visible`, il ouvre un dialogue « en ligne » qui suit les rendus de la page.
  - `IUiDialogInstance`, reçu en cascade : `Close(UiDialogResult)`, `Cancel()`, `CancelAll()`, `SetTitle()`, `SetOptions()`, `StateHasChanged()`, `Options`. `UiDialogInstance` l'implémente : les composants existants continuent de fonctionner.
  - `UiDialogOptions` : `Position` (`UiDialogPosition`, neuf positions), `FullScreen`, `NoHeader`, `DefaultFocus` (`UiDefaultFocus`), `BackdropClass`, `Style`, `MergeWith()`.
  - `UiDialogProvider` : paramètres `Position`, `Size`, `FullScreen`, `NoHeader`, `ShowCloseButton`, `CloseOnBackdropClick`, `CloseOnEscape`, `DefaultFocus` et `BackdropClass`, valeurs par défaut de tous les dialogues.
  - `IUiDialogService` : `ShowAsync(Type, ...)`, `ShowMessageBoxAsync` (oui → `true`, non → `false`, annuler ou fermeture → `null`), `Close(reference, résultat)` et `CancelAll()`.
  - `IUiDialogReference` : `Dialog` (instance du composant affiché), `Close(UiDialogResult)` et `GetReturnValueAsync<T>()`.
  - `UiDialogParameters<TComponent>` : `Add(x => x.Param, valeur)`, nom vérifié à la compilation ; `UiDialogParameters.Get<T>()`.
  - `UiDialogResult.Ok<T>()` et `DataType`.
- `UiModal` : `Position`, `FullScreen`, `DefaultFocus` et `BackdropClass`, comme les dialogues.
- `UiLayoutBase` : classe de base des layouts (`UiLayout`, `UiSimpleLayout`, `UiTabLayout`). Elle regroupe les paramètres communs (`BrandText`, `BrandIcon`, `ShowThemeToggle`, `IsDarkMode`, `IsDarkModeChanged`, `MainBody`, `Footer`, `ShowFooter`, `FooterText`) et la gestion du mode clair/sombre. Un layout personnalisé peut en hériter (`@inherits UiLayoutBase`).
- `UiTabLayout` accepte `Class`, `Style` et les attributs HTML libres, comme les autres layouts.
- `UiTabLayout` : layout à onglets, sur le modèle de `UiLayout` et `UiSimpleLayout` (en-tête avec nom et bouton clair/sombre, `MainBody`, pied de page optionnel). La navigation est une barre d'onglets `NavigationItem` (icône et libellé, onglet actif en couleur primaire), placée en bas de l'écran ou sous l'en-tête avec `TabsPosition` (`UiTabBarPosition.Bottom` par défaut, ou `Top`). Sans JavaScript.
- `UiNavBar` : barre de navigation horizontale (nom ou logo, liens `NavigationItem`, zone `EndContent`). Sous la largeur `CollapseBelow` (`UiBreakpoint` : 640, 768 ou 1024 px ; 768 par défaut), les liens se replient derrière un bouton hamburger. Sans JavaScript.
- `UiToastContainer.Position` : position par défaut des toasts qui n'en précisent pas une. Un toast affiché avec `position:` (ou `ToastModel.Position`) garde la sienne. Ordre de priorité : position du toast, puis `UiToastContainer.Position`, puis `UiOptions.ToastPosition`.
- `UiAccordionItem.IsOpenChanged` : l'élément prévient son parent quand il s'ouvre ou se ferme (clic, ou fermeture par l'accordéon), ce qui permet `@bind-IsOpen`.
- `UiForm.ValidateAsync()` : valide le formulaire en attendant les validateurs asynchrones éventuels (`EditContext.ValidateAsync` de .NET 11 ; en .NET 10, même résultat que `Validate()`). `SubmitAsync()` l'utilise. `Validate()` reste disponible.

### Modifié
- `UiNavMenu` démarre fermé sur mobile ; le drawer reste visible sur grand écran selon le comportement responsive existant.
- `UiNavBar` ferme son menu replié lors d'un changement de point de rupture.
- Le pipeline client de `UiDataGrid` est extrait dans `UiGridViewProcessor` pour séparer filtre/recherche/tri du rendu.
- `UiNavMenu`, `UiLayout` et `UiSimpleLayout` utilisent `UiComponentBase` pour fusionner `Class`, `Style` et les attributs HTML libres.
- Les propriétés de `UiDialogOptions` sont nullables (`UiSize?`, `bool?`) : `null` signifie « valeur du `UiDialogProvider` ». Écrire une option ne change pas ; le code qui lisait une option doit gérer `null`.
- `ToastModel.Position` est maintenant nullable (`ToastPosition?`, null par défaut) : `null` signifie « position par défaut du conteneur ». `IToastService.ShowToast` ne remplace plus un `position` absent par `UiOptions.ToastPosition` ; c'est le conteneur qui le fait à l'affichage. Le code qui lisait `toast.Position` doit gérer `null`.

### Corrigé
- Style verre : contraste du texte sur le fond de page teinté. En mode clair, le texte gris (aide, compteurs, frise, étapes) et les couleurs d'état sont un peu assombris pour garder au moins 4,5:1 ; en sombre, la valeur du curseur et les puces de la sélection multiple sont éclaircies.
- `UiAccordionItem` se refermait quand son parent se redessinait : le clic changeait le paramètre `IsOpen` lui-même, que le parent remettait ensuite à sa propre valeur (souvent `false`). L'état affiché est maintenant gardé à part ; `IsOpen` ne s'applique qu'au départ, quand sa valeur change, ou en continu avec `@bind-IsOpen`.
- Compilation .NET 11 sans avertissement : `EditContext.Validate()` obsolète remplacé par `ValidateAsync`, appels JavaScript protégés contre la perte de connexion (BL0016) par une méthode commune `TryInvokeVoidAsync`, qui ignore seulement `JSDisconnectedException` et `TaskCanceledException`.
- `UiSimpleLayout` ne se désabonnait pas du service du thème à sa destruction (il n'implémentait pas `IDisposable`). C'est maintenant fait par `UiLayoutBase`.
- `waeses.min.css` n'était plus à jour depuis la fusion de `UiTabLayout` (deux versions du fichier s'y suivaient) : il est régénéré.
- `UiModal` et les dialogues en taille `Xs` gardaient la largeur `Md` (540 px) : le style inline écrasait la classe `ui-modal-xs`. Ils mesurent maintenant 320 px.
- `ui-grid-cols-2`, `ui-grid-cols-3` et `ui-grid-cols-4` : sur un petit écran, la colonne gardait sa largeur minimale (320, 280 ou 220 px) même quand le conteneur était plus étroit. Les champs placés dans la grille, comme `UiDatePicker`, dépassaient alors de leur carte. La largeur minimale est maintenant plafonnée à celle du conteneur.
- `UiThemeProvider` : changer `Theme` (ou la densité, les palettes) pouvait ne jamais réappliquer le thème. L'indicateur « configuration changée » était recalculé à chaque `OnParametersSet` ; si le parent se re-rendait deux fois avant `OnAfterRenderAsync` (courant dans un BlazorWebView), le second appel l'écrasait. Le composant compare maintenant la configuration voulue à celle déjà appliquée.

## [1.2.0]

### Ajouté
- `UiCalendar` et `UiDatePicker`.
- `UiComponentBase` (`Class`, `Style`, attributs libres), `CssBuilder` et `StyleBuilder`.
- `AddWaesesUIServices(o => ...)` avec `UiOptions` (durée et nombre de toasts, textes par défaut).
- `IUiDialogService` / `UiDialogProvider` : afficher n'importe quel composant dans un dialogue et récupérer son résultat (dialogues empilables).
- `UiPopoverProvider` / `UiPopoverPanel` : popovers rendus à la racine, jamais rognés, repositionnés automatiquement.
- `UiTable` : source `ServerData` (tri, recherche et pagination côté serveur, requêtes périmées ignorées), tri multi-colonnes (`MultiSort`, Maj + clic), lignes extensibles (`ChildRowContent`), `RowClass`, `ReloadServerDataAsync()`.
- `UiThemeDefinition.Accessible()` : préréglage dont chaque couleur atteint 4,5:1 (WCAG AA) en texte sur la surface, sur sa teinte claire et sous le texte d'un bouton plein, en modes clair et sombre ; vérifié par des tests de contraste. `UiColorMath.ContrastRatio`.
- `NavigationItem.Group` et `UiNavMenu.HeaderContent` : titres de section dans le menu de navigation et zone d'en-tête (recherche, sélecteur de version…).
- `UiSelect.Items` (avec `ItemText` et `ItemDisabled`) : génère les options depuis une liste de valeurs ; énumérations libellées par `[Description]`.
- `UiSelectOption<TValue>` : option typée pour `UiSelect` (`Value`, `Text`, `Disabled`) ; les éléments `<option>` natifs restent acceptés et peuvent être mélangés.
- `UiDataGrid` / `UiColumn` : grille de données à colonnes déclaratives — tri multi-colonnes, filtres par colonne (11 opérateurs, comparaison typée), recherche globale, menu de masquage des colonnes, regroupement repliable (`GroupBy`), lignes dépliables, sélection, édition de ligne (copie + `OnRowCommit` / `OnRowCancel`), en-tête collant, virtualisation (`Virtualize`) et source serveur (`ServerData` avec `UiGridState`). `UiFilterEvaluator` est public.
- `Variant` (`UiVariant`) sur `UiChip`, `UiBadge`, `UiAlert` et `UiCallout` ; `Color` sur `UiCheckbox`, `UiSwitch`, `UiSlider`, `UiRadioOption` / `UiRadioGroup` ; `Variant` et `Color` sur `UiTagInput`, `UiMultiSelect` et `UiDateRangePicker`.
- `UiThemeDefinition` : thème décrit en C# (palettes claire et sombre avec teintes dérivées automatiquement, typographie, rayon de référence), appliqué par `UiThemeProvider.Definition` ou `UiOptions.Theme`. Les valeurs sont validées (liste blanche) avant d'être injectées dans la feuille de style.
- `Color` (`UiColor`) et `Appearance` / `Variant` (`UiVariant` : Filled, Outlined, Text) : boutons (`UiButton`, `UiButtonIcon`) et champs (`UiInput`, `UiSelect`, `UiTextArea`, `UiCombobox`, `UiAutocomplete`, `UiDatePicker`, `UiDateTimePicker`). Nouveaux paramètres de `UiButton` : `EndIcon`, `FullWidth`.
- `UiForm` : formulaire avec validation globale (`Validate()`, `ResetValidation()`, `SubmitAsync()`, `IsValid`, `Errors`, `IsTouched`, `IsSubmitting`, `OnValidSubmit` / `OnInvalidSubmit`).
- `UiInputBase<TValue>` : base commune de `UiInput`, `UiSelect`, `UiTextArea`, `UiCheckbox`, `UiSwitch`, `UiSlider`, `UiTimePicker`, `UiColorPicker`, `UiCombobox`, `UiAutocomplete`, `UiDatePicker` et `UiDateTimePicker` (`Id`, `Label`, `HelperText`, `ErrorMessage`, `Error`, `Required`, `Disabled`, `ReadOnly`, `Class`, `Style`).
- `Validation` (`Func<TValue?, string?>`) : règle personnalisée, prise en compte par `EditContext.Validate()` et la soumission d'un `EditForm`.
- `Immediate` et `DebounceInterval` sur `UiInput` et `UiTextArea` (mise à jour à la frappe, à la validation du champ, ou après un délai).
- `UiInputMessages` : zone d'erreur/aide partagée ; `aria-invalid`, `aria-describedby` et `aria-required` sur les champs.
- `UiCarousel` : `AutoCycle`, `Loop`, `Transition` (Slide, Fade, None), clavier, glissement tactile, `ItemTemplate`.

### Modifié
- `UiColorMath.Contrast` (et donc la couleur de texte dérivée des thèmes) choisit le texte, blanc ou `#0f172a`, qui a le meilleur rapport de contraste au lieu d'un seuil de luminance fixe : sur un vert ou un ambre, le blanc ne donnait que 2,5:1.
- `--text-muted` : `#606f85` en mode clair (était `#94a3b8`, 2,6:1) et `#8b9ab3` en mode sombre (était `#64748b`, 3,7:1) pour atteindre 4,5:1 sur les surfaces du thème.
- `UiCombobox`, `UiMultiSelect` et `UiAutocomplete` rendent leur liste via `UiPopoverProvider` quand il est présent (jamais rognée), et se ferment au clic extérieur et sur Échap. Sans provider, ils gardent leur rendu en place.
- 57 composants héritent de `UiComponentBase` et acceptent `Style`.
- `UiButton` : un seul rendu pour `<button>` et `<a>` ; un lien désactivé perd son `href` et expose `aria-disabled`.
- `UiTable` : la vue filtrée/triée est calculée une fois par rendu (au lieu de plusieurs) ; la page courante est bornée.
- Accessibilité : `UiTabs` (tablist/tab/tabpanel, flèches), `UiAccordionItem` (bouton, `aria-expanded`), `UiRadioGroup` (radiogroup, flèches), `UiProgress` (progressbar), `UiSpinner` (status), `UiTooltip` (role tooltip, focus clavier), en-têtes de table triables (`aria-sort`, Entrée).
- Les paramètres `durationMs`, `position` (toasts) et `confirmText`, `cancelText` (boîtes de message) sont nullables et suivent `UiOptions`.

### Corrigé
- `aria-checked` (`UiCheckbox`, `UiSwitch`), `aria-expanded` (`UiPopover`, `UiNavMenu`), `aria-pressed` (bouton « afficher le mot de passe ») et `aria-selected` (`UiCombobox`) disparaissaient quand la valeur était `false` : Blazor retire un attribut booléen faux. Ils valent maintenant toujours `"true"` ou `"false"` (un `role="checkbox"` sans `aria-checked` est invalide).
- `UiCodeBlock` : la zone de code défilable est atteignable au clavier (`tabindex="0"`, `role="region"`, nom accessible).
- `IMessageBoxService.ShowAsync` n'affichait pas « Annuler » quand le type n'était pas `Confirm` : une confirmation stylée en `Danger` ou `Warning` ne pouvait pas être refusée. Une confirmation propose toujours d'annuler ; le type ne change que l'icône et la couleur.
- Libérer `UiThemeProvider`, `UiPopover` ou `UiAutocomplete` pendant le prérendu statique levait « JavaScript interop calls cannot be issued at this time » (journalisé en erreur non gérée à chaque requête de page). Le démontage JS tolère désormais prérendu, circuit fermé et annulation.
- `UiSelect` formatait ses valeurs avec la culture courante mais les relisait en culture invariante : un `decimal` (ex. `1,5` en français) ne pouvait plus être sélectionné. Le format est maintenant invariant des deux côtés.
- `UiProgress` n'avait aucun style pour `Secondary` et `Neutral` (barre invisible) ; `UiTimeline` n'en avait que pour trois couleurs ; `UiChip` pour trois ; `UiCallout` pour quatre. Toutes les couleurs sont maintenant couvertes.
- `UiCombobox` et `UiMultiSelect` ne se fermaient pas au clic extérieur.
- `UiDateRangePicker` et `UiTagInput` relient leur message d'erreur au champ (`aria-invalid`, `aria-describedby`).
- `UiCarousel` revenait à la première image à chaque rendu du parent.
- Le verrouillage du défilement de la page n'était pas compté : fermer une modale imbriquée déverrouillait la page.
- Le focus est rendu à l'élément déclencheur à la fermeture d'une modale.
- `UiTh` : une colonne avec `SortKey` seul paraissait triable sans l'être (côté client).

- `UiRadioGroup` / `UiRadioOption` : l'ancienne option restait cochée après un changement de valeur (options non redessinées).
- `UiCopyButton` : l'état « Copié » n'était jamais affiché ; un refus du navigateur (permission) est géré sans annoncer une copie.
- `UiModal` : le focus revient au déclencheur même quand le parent ferme la modale (`IsOpen = false`).
- `UiMultiSelect` : plus de bouton imbriqué dans un bouton (zone conteneur + bouton de bascule, résumé pour lecteurs d'écran) ; inactif, il ne s'ouvre plus.
- `UiCheckbox` / `UiSwitch` : `aria-disabled` quand désactivés ; `UiInputFile` : nom accessible du champ ; `UiAlert` : `CloseLabel` (« Fermer » par défaut).
- `UiImage` : l'image n'est plus en `display: none` pendant le chargement (une image `loading="lazy"` sans boîte de rendu ne se chargeait jamais, ni `FallbackSrc`) ; changer `Src` relance le chargement.

### Notes de migration
- Avec `UiThemeProvider.Definition` (ou `UiOptions.Theme`), les paramètres `Primary`, `Secondary`… ne sont plus appliqués : la définition les remplace.
- Les colonnes triables côté serveur doivent fournir `SortKey` ; côté client, `SortBy`.
- Ajouter `<UiDialogProvider />` et `<UiPopoverProvider />` au layout pour utiliser les dialogues et les popovers déportés. `UiPopover` garde son rendu en place sans provider.
- Une seule feuille de style est livrée : remplacer les `<link>` vers `css/theme.css` et `css/components-extended.css` par `css/waeses.min.css`. `css/fonts-google.css` est supprimé : chargez les polices Google par votre propre `<link>` (voir README).
- Doublons CSS supprimés (`.ui-form-group`, `.ui-label`, `.ui-helper-text`, `.ui-error-text`, `.ui-drawer-left`, `.ui-carousel-caption`, `.ui-fileupload-overlay`, déclarations de taille de `.ui-btn-xs`, `.ui-input`, `.ui-select`, `.ui-icon-xs` réparties dans deux fichiers) ; taille `0.775rem` ramenée à `0.75rem`.

## [1.1.6]
- `UiMenu`, styles de menus, `UiAvatarMenu` et `UiDropdownMenu` améliorés.
