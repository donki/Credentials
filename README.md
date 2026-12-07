# sOC Credentials

Gestor de credenciales y de códigos de segundo factor (TOTP) para **Android y Windows**, en .NET
MAUI (el mismo proyecto para los dos). Todo va en una **bóveda cifrada con tu contraseña maestra**
que vive en tu dispositivo o, si lo eliges, en la carpeta privada de la aplicación de **tu propio Google
Drive u OneDrive**. Sin servidor nuestro, sin cuenta nuestra, sin analítica. Cumple la Constitución
de Proyectos de Software de sOCratic.

## Dónde conseguirla

- **Google Play:** https://play.google.com/store/apps/details?id=com.socratic.credentials (en
  producción desde la 2026.12.01.00).
- **Microsoft Store:** https://apps.microsoft.com/detail/9NDVHX1H2739 (sin las extensiones del
  navegador: para ellas hace falta el EXE de las releases de GitHub).
- **Extensión para Edge** (Edge Add-ons): https://microsoftedge.microsoft.com/addons/detail/soc-credentials/pcilggpjodagihemfbimfbnnmlbfhfbk
- **Extensión para Firefox** (Firefox Add-ons): https://addons.mozilla.org/firefox/addon/soc-credentials/
- **Releases de GitHub** (APK / EXE / MSIX de cada versión): https://github.com/donki/Credentials/releases

## Qué hace

- **Bóveda cifrada**: clave derivada de la contraseña maestra con **Argon2id** (3 pasadas, 64 MB)
  y cifrado **AES-256-GCM**; la cabecera (parámetros de derivación) va autenticada. Formato de
  fichero de texto (`soccred1` + cabecera JSON + base64), `Services/VaultCrypto.cs`.
- **Dónde vive**: solo en el dispositivo, o en **Google Drive** (`appDataFolder`, ámbito
  `drive.appdata`) o **OneDrive** (`special/approot`, ámbito `Files.ReadWrite.AppFolder`). La copia
  de trabajo es siempre el fichero local; la nube se baja al abrir y se sube tras cada cambio, y se
  **mezcla por entrada** (gana la más nueva; las bajas se propagan como borrado lógico 90 días).
- **Desbloqueo** con contraseña maestra o, en Android, con **huella o cara**: la clave derivada queda
  en el Keystore de Android (`SecureStorage`) y solo se lee tras la verificación del sistema. Bloqueo por inactividad y vaciado del portapapeles.
- **Entradas**: sitio web, aplicación, código de segundo factor y nota segura; usuario, contraseña
  (con fortaleza e historial), URL, carpeta, etiquetas, favorita, notas y campos extra ocultables.
- **TOTP/HOTP** (RFC 6238/4226, SHA-1/256/512, 6–10 dígitos, periodo): pegando el `otpauth://`,
  la clave o **escaneando el QR** con la cámara (ZXing). Código vivo con cuenta atrás y copiar.
- **Generador de contraseñas** con longitud y juegos de caracteres, aleatoriedad criptográfica.
- **Importar** de los navegadores y otros gestores (`Services/Importers.cs`): CSV de **Edge,
  Brave, Opera, Vivaldi** («Exportar contraseñas»), **Firefox**, **Safari**, **Bitwarden**
  (CSV y JSON), **KeePass 2** y **KeePassXC**; JSON de **Aegis** y **2FAS**; el QR de exportación de
  **Google Authenticator** (`otpauth-migration://`, protobuf decodificado a mano); y el JSON en
  claro de la propia aplicación. Las repetidas se saltan.
- **Exportar** la bóveda cifrada (`.soccred`) o en JSON en claro (con aviso).
- **Autocompletar de Android** (`Platforms/Android/AutofillService.cs`): en apps y navegadores
  ofrece las entradas que casan con el dominio o con el paquete; con la bóveda bloqueada, la
  sugerencia abre la puerta de desbloqueo (biometría o contraseña) y luego rellena. Se activa en
  Ajustes de Android › Servicio de autocompletar.
- **Autocompletar de Android: guardar**: al enviar un formulario con usuario y contraseña, Android
  pregunta «¿Guardar la contraseña en Credentials?»; entrada nueva o cambio de contraseña (la
  anterior al historial), con desbloqueo previo si hace falta.
- **Extensiones de navegador (Windows)** para **Edge y Firefox** (`Extension/`): el icono
  de la barra enseña las entradas del sitio con **rellenar**, copiar usuario/contraseña y el
  **código TOTP** en vivo, busca en toda la bóveda, genera contraseñas y, al enviar un formulario
  nuevo, **ofrece guardarlo** (o actualizar la contraseña). Sin servidor: la extensión habla por
  **mensajería nativa** con `CredentialsHost.exe`, que pasa cada petición a la aplicación por una
  tubería con nombre solo accesible por el mismo usuario (`Platforms/Windows/ExtensionBridge.cs`);
  si la aplicación está cerrada, la arranca en la bandeja, y si la bóveda está bloqueada, trae la
  ventana y pide desbloquear. La aplicación la instala desde **Ajustes › Extensiones del navegador**
  (o lo ofrece tras desbloquear): registra el host en `HKCU`, deja la extensión desempaquetada en
  `%LOCALAPPDATA%\sOCCredentials\extension` (para cargarla a mano en pruebas) y abre su ficha en la
  tienda del navegador (Edge Add-ons, Firefox Add-ons) para instalarla; en cuanto conecta, sale como
  instalada. **Chrome no se admite** desde el 2026-11-25 (su tienda cobra por publicar): la app ya
  no registra el host para Chrome y, al arrancar, borra la clave que dejaron las versiones anteriores.
  El MSIX de la Store no puede registrar el host (virtualización del registro): las extensiones
  necesitan la versión exe. Desde la 2026.11.16.00 la app lo detecta (`PlatformLogic/PackageIdentity.cs`,
  `GetCurrentPackageFullName`): empaquetada no registra el puente ni ofrece instalar la extensión, y
  Ajustes y la guía explican que hace falta el EXE con un botón a las releases de GitHub. En la página, al entrar en el usuario o la contraseña sale una **lista
  pegada al campo** con las entradas del sitio (una pulsación rellena) y, si hay algo escrito que
  no está en la bóveda, **«Guardar lo escrito»**. La extensión propone una vez **desactivar el
  gestor de contraseñas del navegador** (`privacy.services.passwordSavingEnabled`).
- **Rellenar en las aplicaciones de Windows** (`Platforms/Windows/DesktopAutofill.cs`): un gancho
  de foco del escritorio (`SetWinEventHook`) detecta por accesibilidad (MSAA: texto + protegido)
  los campos de contraseña de otros programas y enseña al lado una ventana que no se activa
  (`WS_EX_NOACTIVATE`) con las entradas que casan por ejecutable y título de ventana; al elegir se
  teclean usuario y contraseña con `SendInput`. La entrada aprende el programa (campo `windows`).
  Todo el trabajo con otros procesos va en un hilo aparte para que la interfaz no se quede colgada.
- **Un solo gestor**: en Android, tras desbloquear, si otro gestor es el servicio de autocompletar
  se propone cambiar a este (`Platforms/Android/AutofillSetup.cs`, `ACTION_REQUEST_SET_AUTOFILL_SERVICE`).
- **Bloqueo**: la bóveda se cierra por inactividad real del sistema (Windows: `GetLastInputInfo`;
  Android: uso de la app) o al bloquear la sesión (Win+L: `WM_WTSSESSION_CHANGE`; Android:
  `ACTION_SCREEN_OFF`). La cuenta atrás vive en `VaultStore` y corre aunque la ventana esté en la
  bandeja. **Instancia única** en Windows (`Platforms/Windows/SingleInstance.cs`): un mutex y un
  mensaje de ventana registrado que la instancia abierta atiende para ponerse delante.
- En Android la ventana va con `FLAG_SECURE` (sin capturas ni miniatura en recientes).
- Fichas de las tiendas en `store/google-play/` y `store/microsoft/` (espejo en
  `Mobile/GooglePlayConsole/Credentials/` y `Mobile/MicrosoftStore/Credentials/`).

## Estructura (constitución 5, 7 y anexo A.1)

- `Pages/`: `UnlockPage` (crear/desbloquear), `VaultPage` (lista, buscador, filtros por favoritas,
  clase, carpeta y etiqueta), `EntryPage` (detalle/edición), `ScanPage` (QR), `SettingsPage`,
  `AboutPage`. Code-behind delgado, sin ViewModels.
- `Services/`: `VaultCrypto`, `VaultStore` (fichero local, clave, sincronización), `Cloud`
  (OAuth PKCE sin bibliotecas, Google Drive, OneDrive), `Totp` (+ `PasswordGenerator`),
  `Importers`, `OAuthSecrets`, localización y ajustes.
- `Platforms/Android/` y `Platforms/Windows/`: biometría (`BiometricPrompt` / `UserConsentVerifier`),
  navegador OAuth (WebAuthenticator con esquema propio / servidor local en 127.0.0.1) y toast.
- `Launcher/`: el exe de un solo fichero para Windows (WinUI no admite el single-file de .NET); lo
  genera `tools\publicar-windows.ps1 -Msix` junto con el zip y el MSIX.
- `Host/`: `CredentialsHost.exe`, el host de mensajería nativa (un solo exe, sin ventana) que va
  dentro de la carpeta de la aplicación. `Extension/`: la extensión (Manifest V3; `common/` +
  `chromium/manifest.json` con la clave fija, id `hbimfdiggibkbjnmkagdcnddpghhckho`, y
  `firefox/manifest.json`, id `credentials@socratic.app`); se copia tal cual a la salida Windows.
- `Services/AutofillLogic.cs`: lo común al autocompletar de Android y a las extensiones (qué
  entradas casan con un dominio o una app; cómo se guarda lo que el usuario acaba de escribir).
- Los identificadores OAuth van en `oauth.local.props` (ignorado; ver `oauth.local.props.example`)
  y llegan al binario como `AssemblyMetadata`; sin ellos, el proveedor no se ofrece.

## Compilar

```powershell
dotnet build -f net10.0-android36.0 -c Debug          # Android
dotnet build -f net10.0-windows10.0.19041.0 -c Debug  # Windows
.\tools\publicar-windows.ps1 -Msix                     # exe de un solo fichero + zip + MSIX
```

En Debug, `Credentials.exe --master <clave> --demo` crea o abre la bóveda con esa clave y siembra
entradas inventadas (solo para probar y capturar pantallas; no existe en Release). Con la variable
`SOC_SANDBOX=<carpeta>` la bóveda y los ajustes van a esa carpeta y no se tocan los del usuario.
El host de las extensiones se compila aparte (`dotnet publish Host\Host.csproj -c Release`) y el
proyecto lo copia a la salida si existe. `tools\empaquetar-extension.ps1` deja en `bin\extension\`
los zips para Edge Add-ons (chromium) y AMO (firefox). En Android (Debug), los
mismos ganchos van como extras del intent: `am start … --es master <clave> --ez demo true --es lang es
--es page settings`; y en Debug no hay `FLAG_SECURE`, para poder capturar.

## Pruebas

El banco entero se lanza con un solo `dotnet test Credentials.Pruebas.slnx` (tres proyectos xUnit):

- `Credentials.Tests` prueba la lógica: bóveda (Argon2id + AES-GCM, cabecera autenticada, clave
  recordada, desbloqueo de confianza, bloqueo por inactividad, borrado con lápida, cambio de
  contraseña maestra), mezcla por entrada con la nube (Google Drive y OneDrive contra un servidor
  HTTP falso), entrada OAuth con PKCE, TOTP/HOTP con los vectores de los RFC 6238 y 4226, generador y
  fortaleza de contraseñas, importadores, coincidencia de sitios y apps del autocompletar, ajustes y
  traducciones; y la lógica de plataforma sacada a `PlatformLogic/`: el autocompletar de escritorio
  y el de Android, el protocolo con la extensión del navegador y su instalación (registro en memoria),
  la bandeja, la instancia única, la entrada por 127.0.0.1, el host de mensajería nativa y el lanzador.
  Los ficheros se enlazan tal cual en `Credentials.Tests/Logic`.
- `Credentials.Tests/Ui` construye de verdad la `App`, el Shell y todas las páginas MAUI (el proyecto
  de la app compila también para `net10.0`, solo para esto) y pulsa sus botones: desbloqueo, bóveda,
  ficha, ajustes, guía, Acerca de y lector QR. Diálogos, navegación, portapapeles, compartir,
  biometría y cámara van por interfaces con un doble. Lo de cada plataforma va detrás de
  `IDesktopIntegration` (Windows: bandeja, arranque, extensiones, autocompletar de escritorio, la
  ventanita de la contraseña) e `IAndroidIntegration` (autocompletar del sistema, servicio preferido,
  navegadores, capturas, atrás): las páginas no llevan `#if` y el banco monta la app «como si fuera»
  la de Windows (`DesktopIntegration` de verdad sobre un escritorio y un registro de mentira) o la de
  Android, y recorre cada rama.
- `Credentials.Tests/Windows` compila `Platforms/Windows` para `net10.0-windows` (enlazado en
  `Credentials.Tests/Windows/Lib`) con WinUI en un hilo STA propio: el icono de bandeja y su menú de
  WinUI (construido y pulsado sin enseñarse), minimizar con el tamaño de vuelta, la identidad de la
  barra de tareas, la ventana de WinUI vista desde `DesktopHost`, la tubería de los navegadores, la
  accesibilidad del autocompletar de escritorio y el gestor de errores de WinUI, sobre una ventana
  Win32 oculta de prueba. Lo que se vería o movería el primer plano (poner el icono, enseñar o
  minimizar ventanas) pasa por costuras; la tubería usa otro nombre para no cruzarse con la app abierta.

Nada toca la bóveda real, los ajustes, el registro ni la red, ni abre ventanas visibles: cada prueba
usa una carpeta temporal (también como `SOC_SANDBOX`), SecureStorage, Preferences y registro en
memoria y servidores falsos.

| Fecha | Pruebas | Cobertura de lo instrumentado | Cobertura sobre toda la app | Tiempo del banco |
|---|---|---|---|---|
| 2026-12-06 | 489 (pasan todas: 298 + 177 + 14) | 96,1 % (4312 de 4485 líneas) | **90,8 %** (4312 de 4751 líneas) | ≈64 s (13 s + 44 s + 7 s) |
| 2026-11-25 | 484 (pasan todas: 298 + 173 + 13) | 96,1 % (4237 de 4407 líneas) | **90,7 %** (4237 de 4673 líneas) | ≈42 s (8 s + 33 s + 1 s) |
| 2026-11-16 | 449 (pasan todas: 291 + 158) | 91,7 % (3684 de 4016 líneas) | **80,5 %** (3684 de 4575 líneas) | ≈40 s (9 s + 30 s) |
| 2026-11-14 | 442 (pasan todas: 284 + 158) | 91,9 % (3658 de 3980 líneas) | **80,7 %** (3658 de 4535 líneas) | ≈44 s (10 s + 34 s) |
| 2026-10-03 | 401 (pasan todas: 280 + 121) | 92,1 % (3545 de 3851 líneas) | **82,5 %** (3545 de 4295 líneas) | ≈37 s (8 s + 29 s) |
| 2026-09-30 | 151 (pasan todas) | 99,4 % (1813 de 1823 líneas) | ≈36 % (1813 de ≈5060 líneas) | ≈7 s |

**Cómo se cuenta «toda la app»** (`tools/cobertura-app.py`, desde el 2026-10-03): todos los `.cs`
de la app, `Host/` y `Launcher/` (fuera `obj/`, `bin/`, `*.g.cs`, `*.Designer.cs` y las pruebas).
Solo cuentan las líneas con **sentencias**, que es lo que coverlet mide: no cuentan llaves sueltas,
`using`, `namespace`, atributos, constantes, campos sin valor, declaraciones `extern`, firmas de
métodos ni el interior de interfaces y enum. De lo que compila el banco se toman las líneas que marca
coverlet (sin excluir `CompilerGeneratedAttribute`: cuentan los métodos `async` y las lambdas); lo que
no compila ningún banco (`Platforms/Android`, el arranque de WinUI y lo que vaya bajo `#if ANDROID`/
`#if WINDOWS` en un fichero común) se cuenta con esas reglas y entra como **no cubierto**. Con esta cuenta, el
banco del 2026-09-30 daba el 36,7 %. En lo instrumentado, las reglas y coverlet difieren en un 1 %.

Lo que queda sin cubrir (≈440 líneas) es casi todo código que solo corre en el dispositivo o que
se vería en el escritorio: `Platforms/Android` (servicio de autocompletar, actividad, huella; ≈240),
lo de Win32/WinUI que enseñaría ventanas o engancharía el foco del PC (la ventanita de la lista y los
ganchos del autocompletar de escritorio, abrir el menú de la bandeja, el registro de verdad; ≈150) y
los `Main` de `Host/` y `Launcher/`.

```powershell
dotnet test Credentials.Pruebas.slnx
dotnet test Credentials.Pruebas.slnx --collect:"XPlat Code Coverage" --results-directory cobertura
python tools/cobertura-app.py cobertura --detalle
```

## Licencia

MIT. Terceros: ZXing.Net.Maui (Apache 2.0 / MIT), Konscious.Security.Cryptography.Argon2 (MIT),
AndroidX.Biometric (Apache 2.0).
