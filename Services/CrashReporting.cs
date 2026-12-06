using SocShared;

namespace Credentials.Services;

/// <summary>
/// Gestor global de excepciones (constitucion General 6.12) con la pieza comun
/// <c>SocShared.CrashGuard</c>: un error inesperado no cierra la aplicacion, se registra y se avisa
/// al usuario en su idioma, sin ningun detalle del error, y la aplicacion sigue.
///
/// Esto es un gestor de contraseñas y el mensaje de una excepcion puede llevar dentro lo que se estaba
/// tratando (p. ej. «The input string 'xxx' was not in a correct format»): CrashGuard se instala con
/// <c>redactMessages</c>, y de cada error solo registra tipos, HResult y pila de llamadas
/// (<see cref="CrashGuard.Redact"/>), NUNCA los mensajes ni los datos. Asi ni crash.log ni logcat
/// guardan contraseñas, claves o contenido de la boveda. Los ganchos (AppDomain, tareas, Android,
/// WinUI y, en Windows, los despachos a la cola de la interfaz) son los de CrashGuard.
/// </summary>
public static class CrashReporting
{
    private static int _installed;

    /// <summary>Primera linea de <c>MauiProgram.CreateMauiApp</c> (en Windows la Application de WinUI ya existe).</summary>
    public static void Install()
    {
        if (Interlocked.Exchange(ref _installed, 1) == 1)
            return;

        // El aviso con los textos de la aplicacion (idioma elegido en Ajustes, cambio en caliente).
        CrashGuard.Alert = async (page, title, message, ok) =>
        {
            try
            {
                var l = Helpers.ServiceHelper.GetRequiredService<ILocalizationService>();
                (title, message, ok) = (l["CrashTitle"], l["CrashText"], l["Ok"]);
            }
            catch (Exception) { /* sin servicios todavia: el texto por defecto de CrashGuard */ }
            await ModernDialog.AlertAsync(page, title, message, ok);
        };

        CrashGuard.Install("sOC Credentials", redactMessages: true);
    }
}
