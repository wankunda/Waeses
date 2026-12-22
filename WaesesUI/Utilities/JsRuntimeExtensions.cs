using Microsoft.JSInterop;

namespace WaesesUI;

internal static class JsRuntimeExtensions
{
    /// <summary>
    /// Appel JS ordinaire (mise en place d'écouteurs, positionnement, focus) protégé contre les deux erreurs
    /// attendues quand le navigateur n'est plus là : circuit Blazor Server fermé (<see cref="JSDisconnectedException"/>)
    /// ou appel interrompu (<see cref="TaskCanceledException"/>, par exemple un délai dépassé).
    /// </summary>
    /// <remarks>
    /// Les autres erreurs (fonction JS absente, exception levée côté JS…) remontent normalement :
    /// ce sont de vrais bogues qu'il ne faut pas masquer.
    /// </remarks>
    /// <returns><c>true</c> si l'appel a abouti, <c>false</c> s'il a été ignoré parce que la connexion n'existe plus.</returns>
    public static async ValueTask<bool> TryInvokeVoidAsync(this IJSRuntime js, string identifier, params object?[] args)
    {
        try
        {
            await js.InvokeVoidAsync(identifier, args);
            return true;
        }
        catch (JSDisconnectedException)
        {
            return false;
        }
        catch (TaskCanceledException)
        {
            return false;
        }
    }

    /// <summary>
    /// Appel JS de nettoyage (démontage) qui ne doit jamais faire échouer la libération d'un composant :
    /// circuit déjà fermé (<see cref="JSDisconnectedException"/>), prérendu statique (<see cref="InvalidOperationException"/> :
    /// « JavaScript interop calls cannot be issued at this time ») ou annulation.
    /// </summary>
    public static async ValueTask TryTeardownAsync(this IJSRuntime js, string identifier, params object?[] args)
    {
        try
        {
            await js.InvokeVoidAsync(identifier, args);
        }
        catch (JSDisconnectedException) { }
        catch (InvalidOperationException) { }
        catch (TaskCanceledException) { }
    }
}
