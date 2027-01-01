using System.Runtime.InteropServices;
using Credentials.Services;
using Microsoft.UI.Windowing;

namespace Credentials.Platforms.Windows;

/// <summary>
/// Las piezas de Windows de <see cref="DesktopIntegration"/> (<see cref="IDesktopHost"/>): la ventana
/// nativa de WinUI de la ventana de MAUI, el icono de bandeja, el autocompletar de escritorio, la
/// tuberia de las extensiones, la barra de tareas y el registro de verdad.
/// </summary>
public sealed class DesktopHost : IDesktopHost
{
    private ExtensionServer? _extensions;
    private DesktopAutofill? _desktopAutofill;

    /// <summary>La tuberia de los navegadores (las pruebas usan otra, para no cruzarse con la aplicacion abierta).</summary>
    internal string PipeName { get; init; } = ExtensionServer.PipeName;

    public string[] CommandLine => Environment.GetCommandLineArgs();

    public bool IsPackaged => PackageIdentity.IsPackaged();

    public ExtensionInstallerCore Extensions => ExtensionInstaller.Core;

    public StartupRegistration Startup => WindowsStartup.Registration;

    public TimeSpan? SystemIdle() => TrayIcon.SystemIdle();

    /// <summary>La ventana de WinUI de una ventana de MAUI (cuando ya tiene).</summary>
    internal static Microsoft.UI.Xaml.Window? Native(Window? window) => window?.Handler?.PlatformView as Microsoft.UI.Xaml.Window;

    public TrayController? CreateTray(Window window, Func<string, string> text)
    {
        if (Native(window) is not { } native)
            return null;
        return new TrayIcon(WinRT.Interop.WindowNative.GetWindowHandle(native), text, () => native.Close());
    }

    // Envuelta en CrashGuard: un error dentro de TryEnqueue cerraria la app (0xc000027b) sin pasar por el gestor.
    public void Post(Window window, Action action)
    {
        if (Native(window)?.DispatcherQueue is { } queue)
            SocShared.CrashGuard.TryEnqueueGuarded(queue, action, "DesktopHost.Post");
    }

    public void StartDesktopAutofill(VaultStore store, ISettingsService settings, ILocalizationService l)
    {
        _desktopAutofill = new DesktopAutofill(store, settings, l);
        _desktopAutofill.Start();
    }

    public void ApplyTaskbarIdentity(Window window)
    {
        if (Native(window) is { } native)
            TaskbarIdentity.Apply(WinRT.Interop.WindowNative.GetWindowHandle(native), "sOCratic.sOCCredentials", "sOC Credentials", Environment.GetEnvironmentVariable("SOC_LAUNCHER"));
    }

    public void StartExtensionServer(VaultStore store, ISettingsService settings, Action requestUnlock, Action<string> browserConnected)
    {
        _extensions = new ExtensionServer(store, settings, requestUnlock, PipeName);
        _extensions.BrowserConnected += browserConnected;
        _extensions.Start();
    }

    public void BringToFront(Window? window)
    {
        if (Native(window) is not { } native)
            return;
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(native);
        ShowWindow(hwnd, 9 /* SW_RESTORE */);
        SetForegroundWindow(hwnd);
    }

    /// <summary>Como termina el proceso (las pruebas ponen otra cosa).</summary>
    internal Action ExitProcess { get; init; } = Exit;

    public void Shutdown()
    {
        try { _desktopAutofill?.Dispose(); } catch (Exception) { }
        _desktopAutofill = null;
        try { _extensions?.Stop(); } catch (Exception) { }
        _extensions = null;
        ExitProcess();
    }

    private static void Exit()
    {
        // Por si el bucle de mensajes no llega a salir: a los cinco segundos, fuera igualmente. La
        // boveda se guarda en un fichero temporal que luego se cambia de nombre: no queda a medias.
        new Thread(() => { Thread.Sleep(5000); Environment.Exit(0); }) { IsBackground = true, Name = "sOC exit" }.Start();
        // Despues de que la ventana acabe de cerrarse, no en medio.
        if (Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread()?.TryEnqueue(() => Microsoft.UI.Xaml.Application.Current.Exit()) != true)
            Environment.Exit(0);
    }

    public IWindowFrame? FrameOf(Window? window) => Native(window) is { } native ? new WinUIFrame(native) : null;

    /// <summary>La AppWindow de WinUI vista como <see cref="IWindowFrame"/>.</summary>
    internal sealed class WinUIFrame(Microsoft.UI.Xaml.Window native) : IWindowFrame
    {
        private AppWindow App => native.AppWindow;

        private OverlappedPresenter? Presenter => App.Presenter as OverlappedPresenter;

        public FrameRect Bounds => new(App.Position.X, App.Position.Y, App.Size.Width, App.Size.Height);

        public int ClientHeight => App.ClientSize.Height;

        public double Scale => native.Content?.XamlRoot?.RasterizationScale ?? 1.0;

        public FrameRect WorkArea => Rect(DisplayArea.GetFromWindowId(App.Id, DisplayAreaFallback.Primary).WorkArea);

        public bool IsMaximized => Presenter?.State == OverlappedPresenterState.Maximized;

        public void Restore() => Presenter?.Restore();

        public void Maximize() => Presenter?.Maximize();

        public void MoveAndResize(FrameRect r) => App.MoveAndResize(new global::Windows.Graphics.RectInt32(r.X, r.Y, r.Width, r.Height));

        public void MinimizeWithRestoreBounds(FrameRect restoreBounds, bool restoreMaximized)
        {
            var saved = new global::Windows.Graphics.RectInt32(restoreBounds.X, restoreBounds.Y, restoreBounds.Width, restoreBounds.Height);
            var display = DisplayArea.GetFromRect(saved, DisplayAreaFallback.Primary);
            WindowPlacement.MinimizeWithRestoreBounds(WinRT.Interop.WindowNative.GetWindowHandle(native), saved,
                display.WorkArea.X - display.OuterBounds.X, display.WorkArea.Y - display.OuterBounds.Y, restoreMaximized);
        }

        private static FrameRect Rect(global::Windows.Graphics.RectInt32 r) => new(r.X, r.Y, r.Width, r.Height);
    }

    [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hWnd, int cmd);
    [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hWnd);
}
