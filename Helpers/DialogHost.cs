namespace Credentials.Helpers;

/// <summary>
/// Sobre que pagina se puede pintar un dialogo. <c>ModernDialog</c> superpone su tarjeta en el
/// contenido de una <see cref="ContentPage"/>: si recibe el <see cref="Shell"/> de la ventana
/// (<c>window.Page</c>) no pinta nada y la pregunta se queda esperando para siempre, sin error.
/// Es lo que pasaba con la pregunta de usar esta aplicacion para autocompletar tras desbloquear
/// (2026-12-06).
/// </summary>
public static class DialogHost
{
    /// <summary>
    /// La pagina que se ve encima de todo partiendo de <paramref name="root"/>: el ultimo modal (si no
    /// es uno de <paramref name="ignore"/>, como la puerta que se esta cerrando) y, dentro del Shell o
    /// de una pila de navegacion, la pagina a la vista. Si no se encuentra otra, la misma.
    /// </summary>
    public static Page Visible(Page root, Func<Page, bool>? ignore = null)
    {
        var page = root;
        var modals = root.Navigation.ModalStack;
        for (var i = modals.Count - 1; i >= 0; i--)
        {
            if (modals[i] is { } modal && ignore?.Invoke(modal) != true)
            {
                page = modal;
                break;
            }
        }
        for (var depth = 0; depth < 8; depth++)
        {
            Page? inner = page switch
            {
                Shell shell => InShell(shell),
                NavigationPage navigation => navigation.CurrentPage,
                FlyoutPage flyout => flyout.Detail,
                _ => null,
            };
            if (inner is null || ReferenceEquals(inner, page))
                break;
            page = inner;
        }
        return page;
    }

    /// <summary>
    /// La pagina de la seccion actual del Shell, sin modales (<see cref="Shell.CurrentPage"/> devuelve
    /// el modal de arriba, y la puerta que se ignora volveria a salir por ahi).
    /// </summary>
    private static Page? InShell(Shell shell)
    {
        if (shell.CurrentItem?.CurrentItem is not { } section)
            return null;
        if (section.Stack.Count > 1 && section.Stack[^1] is { } pushed)
            return pushed;
        return (section.CurrentItem as IShellContentController)?.Page;
    }
}
