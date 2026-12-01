using Credentials.Helpers;
using Credentials.Services;

namespace Credentials.Pages;

/// <summary>
/// Todo boton de copiar pasa por aqui: copia, avisa con un toast de que se ha copiado (y, si es
/// sensible y el portapapeles se vacia solo, en cuantos segundos) y lo vacia a su hora.
/// </summary>
/// <remarks>
/// Android 13 y posteriores enseñan ademas su propio aviso del sistema al copiar, pero no en todos
/// los fabricantes (algunas capas lo quitan) y no hay forma de saber si ha salido: el nuestro se
/// queda siempre, que ademas dice que se ha copiado y cuando se borra.
/// </remarks>
public static class ClipboardHelper
{
    /// <summary>El texto del aviso: «Contraseña copiada», o «Contraseña copiada · se borrará en 30 s».</summary>
    public static string Message(ILocalizationService l, string copiedKey, bool sensitive, int clearSeconds) =>
        sensitive && clearSeconds > 0
            ? string.Format(l.CurrentCulture, l["CopiedWillClear"], l[copiedKey], clearSeconds)
            : l[copiedKey];

    /// <summary>
    /// Copia <paramref name="text"/> (si no esta vacio) y avisa con el texto de <paramref name="copiedKey"/>.
    /// Lo sensible (contraseñas, codigos, semillas) se vacia a los segundos de los Ajustes si sigue ahi.
    /// </summary>
    public static async Task CopyAsync(string text, ISettingsService settings, IToastService toast, ILocalizationService l, string copiedKey, bool sensitive)
    {
        if (text.Length == 0)
            return;
        var clipboard = ServiceHelper.GetRequiredService<IClipboard>();
        await clipboard.SetTextAsync(text);
        var seconds = settings.ClipboardSeconds;
        toast.Show(Message(l, copiedKey, sensitive, seconds));
        if (!sensitive || seconds <= 0)
            return;
        var cleared = l["ClipboardCleared"];
        _ = Task.Run(async () =>
        {
            await Task.Delay(TimeSpan.FromSeconds(seconds));
            try
            {
                if (await clipboard.GetTextAsync() == text)
                {
                    await clipboard.SetTextAsync(" ");
                    toast.Show(cleared);
                }
            }
            catch (Exception) { }
        });
    }
}
