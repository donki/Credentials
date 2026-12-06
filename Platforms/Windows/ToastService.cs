using Credentials.Services;
using Microsoft.UI.Xaml.Controls.Primitives;
using Border = Microsoft.UI.Xaml.Controls.Border;
using SolidColorBrush = Microsoft.UI.Xaml.Media.SolidColorBrush;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using XamlRoot = Microsoft.UI.Xaml.XamlRoot;

namespace Credentials.Platforms.Windows;

/// <inheritdoc cref="IToastService"/>
/// <remarks>
/// Windows no tiene «toast» de aplicacion sin registrar notificaciones (y la version EXE no tiene
/// identidad de paquete): se enseña como una franja breve abajo, dentro de la propia ventana
/// (<see cref="ToastStrip"/>), que se va sola a los pocos segundos y no se lleva los clics.
/// </remarks>
public class ToastService : IToastService
{
    /// <summary>Cada aviso pedido, ya en el hilo de la interfaz (para las pruebas).</summary>
    public static event Action<string>? ToastRequested;

    /// <summary>Donde se pinta: la raiz de XAML de la ventana de la aplicacion (las pruebas ponen otra).</summary>
    internal Func<XamlRoot?> Root { get; init; } = MainRoot;

    public void Show(string message) =>
        SocShared.CrashGuard.BeginInvokeOnMainThread(() =>
        {
            ToastRequested?.Invoke(message);
            ToastStrip.Show(Root(), message);
        }, "ToastService.Show");

    /// <summary>La raiz de XAML de la primera ventana de MAUI que ya tenga ventana de WinUI con contenido.</summary>
    internal static XamlRoot? MainRoot() =>
        Microsoft.Maui.Controls.Application.Current?.Windows
            .Select(w => DesktopHost.Native(w)?.Content?.XamlRoot)
            .FirstOrDefault(r => r is not null);
}

/// <summary>
/// La franja del aviso: un <see cref="Popup"/> de WinUI con el texto, centrado abajo en la ventana.
/// Uno a la vez: el siguiente sustituye al que hubiera.
/// </summary>
internal static class ToastStrip
{
    /// <summary>Lo que dura a la vista (las pruebas lo acortan).</summary>
    internal static TimeSpan Duration { get; set; } = TimeSpan.FromSeconds(3);

    /// <summary>Separacion del borde de abajo de la ventana.</summary>
    public const double BottomMargin = 40;

    private static Popup? _current;
    private static Microsoft.UI.Dispatching.DispatcherQueueTimer? _timer;

    /// <summary>El aviso a la vista ahora mismo, si lo hay.</summary>
    public static Popup? Current => _current;

    /// <summary>Lo enseña sobre <paramref name="root"/>; sin raiz (sin ventana todavia) no hace nada.</summary>
    public static bool Show(XamlRoot? root, string message)
    {
        if (root is null || string.IsNullOrEmpty(message))
            return false;
        Hide();
        var width = Math.Max(0, root.Size.Width);
        var strip = Build(message, Math.Min(480, Math.Max(120, width - 32)));
        strip.Measure(new global::Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
        var (x, y) = Place(root.Size.Width, root.Size.Height, strip.DesiredSize.Width, strip.DesiredSize.Height);
        _current = new Popup
        {
            XamlRoot = root,
            Child = strip,
            HorizontalOffset = x,
            VerticalOffset = y,
            IsHitTestVisible = false,
            IsLightDismissEnabled = false,
        };
        _current.IsOpen = true;
        if (Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread() is { } queue)
        {
            _timer = queue.CreateTimer();
            _timer.Interval = Duration;
            _timer.IsRepeating = false;
            _timer.Tick += (_, _) => Hide();
            _timer.Start();
        }
        return true;
    }

    /// <summary>Quita el aviso que hubiera.</summary>
    public static void Hide()
    {
        _timer?.Stop();
        _timer = null;
        if (_current is not null)
            _current.IsOpen = false;
        _current = null;
    }

    /// <summary>La franja: texto blanco sobre gris oscuro, redondeada, como el toast de Android.</summary>
    internal static Border Build(string message, double maxWidth) => new()
    {
        Background = new SolidColorBrush(global::Windows.UI.Color.FromArgb(0xEE, 0x30, 0x30, 0x30)),
        CornerRadius = new global::Microsoft.UI.Xaml.CornerRadius(18),
        Padding = new global::Microsoft.UI.Xaml.Thickness(18, 10, 18, 10),
        MaxWidth = maxWidth,
        IsHitTestVisible = false,
        Child = new TextBlock
        {
            Text = message,
            Foreground = new SolidColorBrush(global::Windows.UI.Color.FromArgb(0xFF, 0xFF, 0xFF, 0xFF)),
            FontSize = 14,
            TextWrapping = global::Microsoft.UI.Xaml.TextWrapping.Wrap,
            TextAlignment = global::Microsoft.UI.Xaml.TextAlignment.Center,
        },
    };

    /// <summary>Donde va la franja dentro de la ventana: centrada y a <see cref="BottomMargin"/> del borde de abajo.</summary>
    internal static (double X, double Y) Place(double rootWidth, double rootHeight, double width, double height) =>
        (Math.Max(0, (rootWidth - width) / 2), Math.Max(0, rootHeight - height - BottomMargin));
}
