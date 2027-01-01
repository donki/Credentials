# Changelog — sOC Credentials

Todas las versiones siguen el esquema de fecha `AAAA.MM.DD.NN` (constitución 11).

## 2027.01.01.01 (2027010101)

### Añadido
- **Tres idiomas más: francés, italiano y portugués de Brasil**, además de español e inglés
  (constitución General 7). La primera vez se usa el idioma del sistema, si es uno de los cinco; se
  cambia en Ajustes. También la extensión del navegador y las fichas de las tiendas.

### Corregido
- El correo de contacto llevaba por asunto «Contacto desde Desinstalador».

## 2027.01.01.00 (2027010100)

### Corregido
- **Windows: al cerrar la ventana, el programa se quedaba vivo sin ventana** si la lista de
  autocompletar había salido alguna vez. Gastaba medio núcleo de CPU, mantenía la bóveda en memoria y
  no contestaba al volver a abrir la aplicación, que arrancaba por duplicado. Causa: la lista es una
  ventana que se esconde pero no se cerraba, y WinUI no termina el proceso mientras quede alguna.
  Ahora cerrar la principal (la X o «Salir» de la bandeja) suelta el autocompletar y la tubería de
  las extensiones y termina el proceso. Reproducido y comprobado con las dos formas de cerrar.

### Interno
- `global.json` fija el SDK 10.0.300: el 10.0.405 no tiene la carga de trabajo de MAUI.

## 2026.12.13.00 (2026121300)

### Cambiado
- **Código DEX reducido con R8** (aviso de Google Play del 2026-12-10: más de 10 MB de DEX sin
  optimizar, plazo 15-2-2027): `AndroidLinkTool=r8` en Release y reglas propias en
  `Platforms/Android/proguard.cfg`. El DEX pasa de 16,4 MB a 8,1 MB. Probada en un móvil real
  con Android 16 (crear la bóveda, desbloquear, entrada con TOTP, escáner de QR con la cámara, Ajustes y capturas): sin cierres.

## 2026.12.06.00 — Vuelve la pregunta de autocompletar al desbloquear

`versionCode`: 2026120600

- **Android: tras desbloquear no salía la pregunta de usar esta aplicación para autocompletar**
  cuando el servicio activo era otro (el de Google, por ejemplo). Causa: la pregunta se pedía sobre
  la página de la ventana, que es el `Shell`, y `ModernDialog` solo sabe pintar sobre una
  `ContentPage`; con el `Shell` no pintaba nada, no daba error y la pregunta se quedaba esperando
  (y ya contaba como hecha en esa sesión). Ahora se pinta sobre la página que se ve (la bóveda;
  `Helpers/DialogHost`), sin contar la puerta de desbloqueo que se está cerrando. Comprobado en un
  Vivo con Android 16 y el autocompletar de Google activo.
- **Android: rellenar en otra app con la bóveda cerrada y la aplicación abierta por detrás** dejaba
  la pantalla de autocompletar enseñando la bóveda, sin volver a la app ni rellenar. Causa: la
  puerta del autocompletar se ponía en la primera ventana de la aplicación (la de la pantalla
  principal, que no se ve) y se esperaba a que esa página se cerrara; el desbloqueo se hacía en la
  puerta de la ventana del autocompletar y la otra no se cerraba nunca. Ahora va en la ventana de la
  actividad que está delante y se espera a que la bóveda se abra o a que se cierre la puerta, lo que
  pase antes (`AndroidAutofillLogic.WaitGateAsync`).
- En la pregunta de autocompletar, el botón dice «Usar sOC Credentials» (el texto largo, «Usar sOC
  Credentials para autocompletar», no cabía en el botón y salía cortado).
- **Windows: el mismo fallo en la pregunta de instalar la extensión del navegador** tras
  desbloquear (se pedía también sobre el `Shell`): mismo arreglo, pendiente de ver en el PC.
- **Windows: un error dentro de algo encolado al hilo de la interfaz cerraba la aplicación de golpe**
  (0xc000027b, sin aviso): ahora se registra y se avisa como los demás. El gestor de excepciones es
  el común (`Mobile/Shared/CrashGuard.cs`) con su registro sin mensajes (solo tipo, HResult y pila;
  igual que hasta ahora), en vez del propio de la aplicación.
- Pruebas: 489 (la pregunta de Android va sobre la bóveda y no sobre el `Shell`; la puerta del autocompletar acaba aunque su página no se cierre; el diálogo real
  sobre el `Shell` se queda sin pintar y sobre la página a la vista sale y se contesta). Cobertura de
  toda la app: **90,8 %** (4312 de 4751) (General 8.6).

**English.** Android: after unlocking, the offer to use this app for autofill did not appear when
another autofill service was active (the dialog was drawn on the Shell, where it cannot be shown).
It now appears on the visible page. The same fix applies to the browser extension offer on Windows.
Autofilling another app with the vault locked and the app open in the background no longer gets
stuck on the vault screen.

## 2026.12.01.00 — Aviso al copiar, también en Windows; Chrome retirado

`versionCode`: 2026120100 · Windows `2026.12.1.0` · extensión `2026.12.1.0`

- **Cada botón de copiar avisa de qué ha copiado** y, si es algo sensible y el portapapeles se vacía
  solo (Ajustes › Vaciar el portapapeles a los…), de cuándo se borra: «Contraseña copiada · se
  borrará en 30 s», «Usuario copiado» (el usuario no se borra). Vale para todos: usuario, contraseña
  y código de la lista; usuario, contraseña, código, semilla, códigos de respaldo y contraseñas del
  historial en la ficha. En castellano y en inglés. Un único sitio para todos (`ClipboardHelper`,
  `Pages/ClipboardHelper.cs`).
- **Windows: los avisos no se veían.** Desde la primera versión, en Windows ningún aviso
  («Contraseña copiada», «Guardado», «Portapapeles vaciado»…) llegaba a pintarse: se pedían, pero no
  había nada que los enseñara. Ahora salen como en Android: una franja oscura abajo y centrada en la
  ventana, que se va sola a los 3 s, no se lleva los clics y, si llega otro, lo sustituye (un
  `Popup` de WinUI; sin notificaciones del sistema, que la versión EXE no puede registrar).
- Android 13 y posteriores enseñan además su propio aviso del sistema al copiar, pero no en todas
  las capas de los fabricantes y la app no puede saber si ha salido: el nuestro se queda siempre (es
  el único que dice qué se ha copiado y cuándo se borra).
- Pruebas: 488 (cada copia comprueba el texto de su aviso, en los dos idiomas; la franja de Windows,
  sobre una isla de XAML oculta). Cobertura de toda la app: **90,8 %** (4290 de 4727) (General 8.6).

**English.** Every copy button now shows a toast saying what was copied and, for sensitive items
when the clipboard is cleared automatically, when it will be cleared («Password copied · clears in
30 s»). On Windows, toasts were never displayed: they now appear as a short strip at the bottom of
the window.

Y lo que estaba sin publicar:

- **Chrome ya no se admite** (decisión del 2026-11-25: la Chrome Web Store cobra por publicar). La
  extensión es para **Edge y Firefox**, cada una desde su tienda. Fuera la opción de Chrome de
  Ajustes › Extensiones del navegador, de la oferta tras desbloquear y de la guía (con sus textos de
  «Modo de desarrollador» y «Cargar desempaquetada»), y de README, fichas y herramientas (se borran
  las fichas de la Chrome Web Store). La aplicación ya no registra el host de mensajería nativa para
  Chrome y, al arrancar, borra la clave `HKCU\Software\Google\Chrome\NativeMessagingHosts\com.socratic.credentials`
  que dejaron las versiones anteriores (solo esa: el manifiesto es el mismo que usa Edge y se queda).
  El paquete «chromium» de la extensión sigue siendo el de Edge. Los textos de Importar y del
  autocompletar de Android ya no nombran Chrome (el formato de CSV que se importa no cambia).
- Por dentro, sin cambios para el usuario: lo de Windows y lo de Android de `App`, Ajustes, la guía,
  la bóveda y la puerta de desbloqueo (antes en bloques `#if WINDOWS`/`#if ANDROID`) va detrás de
  `IDesktopIntegration` e `IAndroidIntegration`, registrados por plataforma en `MauiProgram`; la
  ventanita de la lista del autocompletar de escritorio usa `AutofillPopupState` (`PlatformLogic/`).
  Banco nuevo `Credentials.Tests/Windows` para `Platforms/Windows`. Cobertura de toda la app:
  80,7 % (3693 de 4579) → **90,7 %** (4237 de 4673; 484 pruebas) (General 8.6).

**English.** Chrome is no longer supported (its store charges to publish): the extension is for Edge
and Firefox, each from its own store. The app no longer registers the native messaging host for
Chrome and removes, at startup, the key that older versions left; the Chrome Web Store listings are
gone. Internally, the Windows and Android code of the pages moved behind platform services, with a new
Windows test bench; whole-app coverage 80.7 % → 90.7 %.

## 2026.11.16.00 — Windows: la versión de la Microsoft Store ya no promete las extensiones

`versionCode`: 2026111600 · Windows `2026.11.16.0` · extensión `2026.11.16.0`

Instalada desde la Microsoft Store (MSIX), la aplicación registraba el puente con el navegador,
ofrecía «Instalar…» tras desbloquear y enseñaba el paso de la extensión en la guía. Pero dentro del
paquete el registro va virtualizado y el navegador nunca encontraba el puente: la extensión no podía
conectar.

- La aplicación sabe si va empaquetada (`PackageIdentity.IsPackaged`, con `GetCurrentPackageFullName`;
  si la pregunta falla, se da por no empaquetada, como hasta ahora). Una sola comprobación para toda
  la aplicación (también la de la identidad de la barra de tareas).
- Empaquetada: no se registra el puente ni la ruta de la aplicación, no se ofrece instalar la
  extensión al desbloquear y «Instalar…» no hace nada.
- **Ajustes › Extensiones del navegador** y la **guía de configuración** explican que las extensiones
  necesitan la versión EXE y llevan, con un botón con icono, a la página de versiones de GitHub
  (https://github.com/donki/Credentials/releases).
- La versión EXE (con o sin lanzador) sigue igual.
- Pruebas nuevas: la lectura de `GetCurrentPackageFullName`, que empaquetada no escribe nada en el
  registro ni en disco, que no ofrece nada tras desbloquear y los textos en los dos idiomas.

**English.** When installed from the Microsoft Store (MSIX) the app no longer registers the browser
bridge (the registry is virtualized inside the package, so browsers never found it) nor offers to
install the extension. Settings › Browser extensions and the setup guide explain that the extensions
need the EXE version, with a button to the GitHub releases page. The EXE version is unchanged.

## 2026.11.14.00 — Lo que pidieron los probadores: borrar, bloquear, desbloqueo y notas

`versionCode`: 2026111400 · Windows `2026.11.14.0` · extensión `2026.11.14.0`

Cambios pedidos en los informes de la prueba cerrada, en Android y en Windows.

- **Borrar, solo desde la ficha.** La papelera roja de cada fila de la lista se pulsaba sin querer:
  ya no está. Se borra desde la ficha del elemento (papelera abajo a la izquierda), que siempre pide
  confirmación; tocar fuera del aviso no borra ni lo cierra, solo cuentan «Borrar» y «Cancelar».
- **Bloquear, arriba a la derecha.** El candado estaba entre «ordenar» y «añadir» y se pulsaba sin
  querer. Ahora va solo en la barra de arriba, a la derecha. El buscador gana ese hueco.
- **Contraseña maestra sin espacios en los bordes.** Al crearla o cambiarla, si empieza o termina con
  un espacio (o un tabulador), se avisa y no se acepta: no se ve al escribir y luego la bóveda no se
  abriría. No se recorta a escondidas. Al **abrir** no cambia nada: las bóvedas creadas antes con un
  espacio al final se siguen abriendo con su contraseña tal cual.
- **Pantalla de desbloqueo con ayuda.** Debajo del botón se explica cómo abrirla sin escribir la
  contraseña: en Android, con la huella o la cara (si el dispositivo las tiene, y dónde activarlo); en
  Windows, con «Confiar en este usuario y dispositivo». Nuevo botón **«¿Has olvidado la contraseña
  maestra?»**: dice con claridad que nadie puede recuperarla, qué se puede probar (la huella, u otro
  dispositivo que la abra) y, si no queda otra, permite borrar la bóveda de este dispositivo
  (escribiendo BORRAR) y crear una nueva vacía, sin tener que borrar los datos de la aplicación.
- **Capturas de pantalla.** El interruptor ya existía desde la 2026.11.02.00 (Ajustes › Seguridad,
  solo Android), pero no se encontraba: ahora es lo primero de Seguridad y la guía de configuración
  tiene un paso que lo explica. En Windows la aplicación no bloquea las capturas.
- **Notas seguras con un trozo en la lista.** Nuevo ajuste en Seguridad, **apagado por defecto**:
  «Enseñar el principio de las notas seguras en la lista» (hasta 80 caracteres, en una línea). Solo
  con la bóveda abierta; al bloquearse, la lista se vacía.
- Pruebas nuevas de todo lo anterior (reglas, pantallas y bóveda).

**English.** From the closed-test reports: no delete button on each list row any more (delete from the
item, always with confirmation; tapping outside does nothing); the lock button moved alone to the top
right; a new master password cannot start or end with a space (existing vaults still open as before);
the unlock screen explains fingerprint/face unlock (Android) or trusting the device (Windows) and has a
“Forgot your master password?” button that honestly explains it cannot be recovered and lets you delete
the vault and start again; the existing *Allow screenshots* switch is now first in Security and in the
setup guide; new opt-in setting to show the start of secure notes in the list.

## 2026.11.02.00 — Capturas de pantalla a elección y móviles de 32 bits

`versionCode`: 2026110200 · Windows `2026.11.2.0` · extensión `2026.11.2.0`

**Novedades (Android).** En Ajustes › Seguridad, **Permitir capturas de pantalla**: apagado por
defecto, como hasta ahora (la ventana no deja capturar ni sale en las apps recientes, porque enseña
contraseñas). Encendido, se puede capturar al momento, sin reiniciar la aplicación; sirve para
mandar una captura a quien te ayuda o a quien prueba la app.

- **Corregido (Android)**: la aplicación ya se puede instalar en móviles con Android de 32 bits
  (por ejemplo, el Samsung Galaxy A20e): solo se compilaba para 64 bits y Play no conseguía
  descargarla en ellos.

**English.** Android: new *Allow screenshots* switch in Settings › Security (off by default, takes
effect at once). The app now also installs on 32-bit Android phones such as the Galaxy A20e.

## 2026.10.22.00 — Sin fuga de memoria en la bandeja

`versionCode`: 2026102200 · Windows `2026.10.22.0` · extensión `2026.10.22.0`

**Corregido.** En Windows, la aplicación abierta en la bandeja iba ocupando cada vez más memoria
(más de 12 GB tras seis días). Ahora se queda estable.

- **Corregido (Windows)**: la sincronización automática con la nube (cada cinco minutos y al volver
  a la ventana) guardaba la bóveda y avisaba de cambios aunque la copia de la nube fuera igual que la
  local; cada aviso vaciaba y volvía a llenar la lista de la bóveda, y en Windows las filas viejas
  (sus vistas, iconos e identificadores) no se liberaban. Medido con una compilación de pruebas que
  avisa de cambios cada 2 s con 66 entradas y la ventana escondida: antes, +3,3 MB y +11
  identificadores por aviso sin parar; ahora, plano.
- La sincronización sin nada nuevo ya no reescribe el fichero ni avisa; la lista y las fichas de
  filtro solo se rehacen si cambia algo de lo que enseñan (entradas, orden, datos de la fila o
  idioma). Pruebas nuevas de las dos cosas.

**English.** On Windows, the app kept in the notification area kept growing in memory (over 12 GB
after six days); the automatic cloud sync rebuilt the vault list every five minutes even with
nothing new. Fixed: it now stays flat.

## 2026.10.16.00 — El menú del icono junto al reloj, como en el resto de aplicaciones sOC

`versionCode`: 2026101600 · Windows `2026.10.16.0` · extensión `2026.10.16.0`

**Novedades.** En Windows, el menú del icono junto al reloj tiene el mismo aspecto que en el resto de
aplicaciones sOC, con iconos, en tema claro y oscuro.

- **Windows**: el menú del icono de la bandeja tiene el aspecto común de las apps sOC (General 6.14):
  menú de WinUI con iconos, esquinas redondeadas y los colores de la app en claro y oscuro, en lugar
  del menú gris del sistema.

**English.** On Windows, the menu of the icon next to the clock now looks the same as in the other
sOC apps, with icons, in light and dark theme.

## 2026.10.03.00 — Las pantallas y el código de plataforma, también probados

`versionCode`: 2026100300 · Windows `2026.10.3.0` · extensión `2026.10.3.0`

- **Corregido**: los títulos de las secciones del menú lateral (Bóveda, Ajustes, Guía, Acerca de) se
  quedaban en castellano con la aplicación en inglés.
- **Corregido (Windows)**: una petición de la extensión del navegador con JSON válido pero con otra
  forma (una lista, o un tipo numérico) cortaba la conexión; ahora se contesta con un error y la
  conexión sigue. La tubería con la extensión ya no queda abierta al cancelar o fallar la espera.
- **Corregido**: el aviso de error del host de mensajería nativa ya no depende de cómo venga escrito
  el identificador de la petición. En el modo de pruebas de Debug (`SOC_SANDBOX`), el registro de la
  aplicación va a la carpeta de pruebas y no al del usuario.
- **Pruebas**: además de la lógica, ahora se prueban las páginas, la `App` y el Shell, y la lógica del
  autocompletar de Windows y de Android, la extensión, la bandeja, el host y el lanzador, que pasan a
  clases propias (`PlatformLogic/`); lo que ve y hace el usuario no cambia. 401 pruebas
  (`dotnet test Credentials.Pruebas.slnx`). La cobertura sobre toda la aplicación pasa del 36,7 % al
  **82,5 %**, contada de una forma nueva (solo sentencias; ver el README).

**English.** Fixed: the side menu section titles stayed in Spanish with the app in English; on
Windows, a well-formed but unexpected request from the browser extension dropped the connection (now
it gets an error reply), and the pipe is released when waiting is cancelled. The pages, the app shell
and the platform logic (desktop and Android autofill, extension bridge, tray, host, launcher) are now
covered by tests: 401 tests, whole-app line coverage from 36.7 % to **82.5 %** (statements only).

## 2026.10.01.00 — La lista de la extensión ya no sale en casillas de correo que no son de acceso

`versionCode`: 2026100100 · Windows `2026.10.1.0` · extensión `2026.10.1.0`

- **Extensión**: en un portal de administración salía la lista de contraseñas en las casillas de
  destinatarios de una alerta. Sin contraseña a la vista, una casilla de correo solo cuenta como
  usuario si la página lo declara (`autocomplete=username`) o si está junto a un botón de entrar
  («Iniciar sesión», «Siguiente»…), fuera de tablas y listas y sin ser de destinatarios, invitaciones
  o avisos. Con contraseña, el usuario se busca junto a ella y no en toda la página.
- **Pruebas**: `Extension/tests/deteccion.ps1` comprueba 15 casos (formulario de gestión,
  destinatarios de alertas, correo suelto, acceso en dos pasos y acceso clásico) en Edge sin ventana.

**English.** The extension no longer shows the password list in e-mail boxes that are not sign-in
fields (such as alert recipients in an admin portal); a new automated check covers 15 cases.

## 2026.09.30.01 — Extensión sin avisos en la revisión de Firefox

`versionCode`: 2026093001 · Windows `2026.9.30.1` · extensión `2026.9.30.1`

- **Extensión**: la lista pegada al campo, la barra «¿Guardar?» y los iconos del popup se construyen
  nodo a nodo, sin `innerHTML` (la validación de la tienda de complementos de Firefox lo avisaba). Se
  ven y funcionan igual.
- **Firefox**: versión mínima 140 (142 en Android), la primera que entiende la declaración de datos
  que recoge la extensión (ninguno), que la tienda exige.

**English.** The browser extension builds its list, save bar and popup icons node by node (no
`innerHTML`), and Firefox now requires version 140 (142 on Android), the first to understand the
data-collection declaration the add-on store requires. Same look and behaviour.

## 2026.09.30.00 — Tres fallos que encontró el banco de pruebas nuevo

`versionCode`: 2026093000 · Windows `2026.9.30.0` · extensión `2026.9.30.0` (sin cambios)

- Con la aplicación en inglés, «Sign-in was not completed in time» y el aviso de «Saved in
  Credentials» del autocompletar salían en castellano: esos dos textos estaban escritos en la tabla
  inglesa en vez de en la castellana.
- Una bóveda con saltos de línea de Windows (la que deja un editor o una copia que los convierte)
  se reconocía como bóveda, pero la contraseña correcta no la abría. Ahora se abre.
- Autocompletar: una entrada guardada sin usuario se quedaba duplicada al volver a guardar ese
  mismo sitio o esa app con usuario; ahora se completa la que había.
- Pruebas automatizadas (`Credentials.Tests`, 151 pruebas): ver el README.

**English.** With the app in English, "Sign-in was not completed in time" and the autofill "Saved in
Credentials" message showed in Spanish; a vault with Windows line endings was recognised but the
right password did not open it; and autofill duplicated an entry saved without a username instead
of completing it. All three were found by the new automated tests.

## 2026.09.29.01 — Al volver al escritorio, la contraseña se pide en la ventana pequeña (Windows)

`versionCode`: 2026092901 · Windows `2026.9.29.1` · extensión `2026.9.29.1`

- Tras bloquear Windows (Win+L) y volver al escritorio, la contraseña maestra salía en la ventana a
  su tamaño normal (o maximizada). Ahora sale en la ventana pequeña de abajo a la derecha, como al
  arrancar: al sacar la ventana de la bandeja se vuelve a poner en pequeño.

**English.** After locking Windows (Win+L) and coming back, the master password was asked in the
full-size (or maximized) window; it now appears in the small window at the bottom right.

## 2026.09.29.00 — Textos al día: la extensión de Firefox, desde su tienda

`versionCode`: 2026092900 · Windows `2026.9.29.0` · extensión `2026.9.29.0`

- Fuera los pasos del «complemento temporal» de Firefox: la extensión ya está en su tienda de
  complementos, y la guía y Ajustes › Extensiones del navegador lo dicen así, igual que para Edge
  («se abrirá su página: añádela y confirma»). En Windows el navegador sale como «Firefox».
- La ayuda de Importar ya no nombra otros gestores ni otras apps: «CSV de Chrome, Edge, Firefox,
  Brave u otros gestores de contraseñas; JSON de apps de códigos de verificación o de sOC
  Credentials; QR de exportación de Google Authenticator». El aviso al terminar de importar se
  titula «Importación terminada» en vez del nombre del programa de origen.

**English.** The Firefox "temporary add-on" steps are gone: the extension is in the Firefox add-ons
store, and the guide and Settings › Browser extensions now say so, as for Edge ("its page will open:
add it and confirm"). The Import hint no longer names other managers or apps, and the message after
importing is titled "Import finished" instead of the source program's name.

## 2026.09.28.04 — Ventana de desbloqueo solo con la casilla y el botón (Windows)

`versionCode`: 2026092804 · Windows `2026.9.28.4` · extensión `2026.9.28.4`

- Al desbloquear en Windows, la ventana ya no lleva el candado ni el título «Desbloquear»: solo la
  casilla de la contraseña maestra y el botón, y su alto se ajusta a eso. Al crear la bóveda siguen.

**English.** The Windows unlock window drops the padlock and the title: just the master password box
and the button, with the window height fitted to them.

## 2026.09.28.03 — Al desbloquear, la ventana se minimiza (Windows)

`versionCode`: 2026092803 · Windows `2026.9.28.3` · extensión `2026.9.28.3`

- Al escribir la contraseña maestra, la ventana pequeña se va directamente a la barra de tareas;
  al abrirla desde ahí sale la bóveda con el tamaño y el sitio de antes. Antes crecía y se movía
  con la pantalla de la contraseña todavía dentro.

**English.** After entering the master password on Windows the window goes straight to the taskbar,
and it opens again at its previous size and position, instead of growing with the password screen
still showing.

## 2026.09.28.02 — Ventana de desbloqueo más baja y casilla a todo lo ancho (Windows)

`versionCode`: 2026092802 · Windows `2026.9.28.2` · extensión `2026.9.28.2`

- La ventana pequeña que pide la contraseña maestra se ajusta al alto de lo que hay dentro, sin
  huecos arriba ni abajo, y crece sola si aparece Windows Hello o un error.
- La casilla de la contraseña y el botón ocupan todo el ancho (antes se encogían al centro).

**English.** The small unlock window on Windows now fits its content (no empty space above or
below, growing for Windows Hello or an error), and the password box and button use the full width.

## 2026.09.28.01 — La lista ya no sale en cualquier casilla y el desbloqueo cabe sin desplazarse

`versionCode`: 2026092801 · Windows `2026.9.28.1` · extensión `2026.9.28.1`

- **Extensión**: en páginas sin contraseña (aplicaciones de gestión como Business Central) la lista
  de sOC Credentials salía en la primera casilla de texto. Ahora, sin contraseña a la vista, solo
  sale en una casilla que se declara usuario o correo y en un formulario corto (el primer paso de
  un acceso en dos pasos). El aviso «Bóveda cerrada» solo sale donde se pide una contraseña.
- **Pantalla de desbloqueo**: fuera la presentación («Tus contraseñas y códigos…»); la casilla de
  la contraseña maestra y el botón se ven sin desplazar la pantalla.

**English.** The browser list no longer pops up in any text box on pages without a password (such
as Business Central). The unlock screen drops the intro text so the master password box and the
button fit without scrolling.

## 2026.09.28.00 — Errores que no cierran la aplicación y el botón de atrás en todas las pantallas

`versionCode`: 2026092800 · Windows `2026.9.28.0` · extensión `2026.9.28.0`

- **Gestor global de errores** (constitución General 6.12), en Android y en Windows, con la pieza
  común `CrashGuard`: un error inesperado ya no cierra la aplicación; sale un aviso en su idioma
  («Algo ha fallado… la aplicación sigue abierta») y el error queda en `crash.log`, en la carpeta de
  datos de la aplicación. Por ser un gestor de contraseñas, ni el aviso ni el registro llevan el
  mensaje del error: solo el tipo y la pila de llamadas, nunca contraseñas ni datos de la bóveda.
- **Botón de atrás** (Mobile 7): con el menú lateral abierto, lo cierra; en Ajustes, Guía y Acerca
  de vuelve a la bóveda (en la guía, antes un paso atrás); en la bóveda quita primero la búsqueda o
  el filtro y, sin nada de eso, oculta la aplicación; en la pantalla de desbloqueo la oculta (y, al
  rellenar otra app, cancela y vuelve a ella). Además se desactiva el «atrás predictivo» de
  Android 16, que no dejaba llegar el botón a la aplicación.

**English.** Unexpected errors no longer close the app: a notice in your language, and a log with
the error type and call stack only (never passwords or vault data). The back button now works on
every screen: closes the side menu, goes back to the vault, clears the search or filter, and hides
the app from the vault or the unlock screen.

## 2026.09.27.00 — La extensión de Firefox, desde su tienda

`versionCode`: 2026092700 · Windows `2026.9.27.0` · extensión `2026.9.27.0`

- **Firefox**: la extensión ya está publicada en Firefox Add-ons
  (https://addons.mozilla.org/firefox/addon/soc-credentials/). Al instalarla desde la aplicación se
  abre su ficha, como en Edge, en lugar de cargarla como complemento temporal en `about:debugging`
  (que se perdía al cerrar Firefox). El identificador es el mismo (`credentials@socratic.app`), así
  que el puente con la aplicación la reconoce sin cambios.

## 2026.09.25.03 — La sincronización con OneDrive vuelve a funcionar

`versionCode`: 2026092503 · Windows `2026.9.25.3` · extensión `2026.9.25.3`

- **Arreglo: «No se ha podido sincronizar: OneDrive: 400 Invalid request».** La bóveda se bajaba de
  OneDrive por su ruta dentro de la carpeta de la aplicación (`approot:/vault.soccred:/content`), y
  OneDrive no lo admite: contestaba 400. Ahora se baja por su identificador. Lo destapó el registro de
  la 2026.09.25.02. Con esto la sincronización automática (al abrir, al volver y cada 5 minutos) ya
  llega de verdad de un dispositivo a otro.

## 2026.09.25.02 — Registro de los fallos de la nube

`versionCode`: 2026092502 · Windows `2026.9.25.2` · extensión `2026.9.25.2`

- **Los fallos al sincronizar quedan registrados** con la petición que falló y la respuesta
  completa del servidor (sin contraseñas ni tokens): en Windows en
  `%LOCALAPPDATA%\sOCCredentials\logspp.log`, en Android en logcat (etiqueta `sOCCredentials`) y en
  la carpeta de la aplicación. Para averiguar el «400 invalid request» de OneDrive.
- El error de Microsoft al renovar la sesión se enseña con su motivo y su código (AADSTS…), no con
  el JSON entero.

## 2026.09.25.01 — Al abrirla, manda siempre la versión nueva

`versionCode`: 2026092501 · Windows `2026.9.25.1` · extensión `2026.9.25.1`

- **Arreglo (Windows): tras actualizar, seguía abierta la versión anterior.** Mientras se sustituía la
  aplicación, el navegador la relanzaba en segundo plano con la versión vieja, y al abrir la nueva
  esta le pasaba el turno a la vieja. Ahora, al arrancar, **cierra cualquier versión anterior que
  esté abierta y sigue ella** (constitución General 8.3).
- Si dos se abren a la vez (la abre el usuario y el navegador en el mismo segundo), la segunda espera
  a que la primera tenga ventana (hasta 10 s) y le pasa el turno: ya no quedan dos.
- La entrega vuelve a dejar la aplicación abierta y comprueba que la que corre es la nueva.

## 2026.09.25.00 — Sincroniza sola con la nube; QR del segundo factor

`versionCode`: 2026092500 · Windows `2026.9.25.0` · extensión `2026.9.25.0`

- **Arreglo: lo guardado en un dispositivo no llegaba al otro.** La aplicación subía cada cambio a
  la nube, pero **solo bajaba lo de la nube al pulsar «Sincronizar» en Ajustes**. Por eso los
  códigos de doble factor añadidos en Windows no aparecían en Android (y con «Confiar en este usuario
  y dispositivo», que deja la bóveda abierta, ni siquiera al volver a abrirla). Ahora sincroniza sola:
  al abrir la bóveda, al volver a la aplicación y cada cinco minutos mientras está abierta, sin
  molestar si no hay conexión.
- **QR del segundo factor.** Junto a la semilla sale su **código QR** (el enlace `otpauth://`
  completo: emisor, cuenta, algoritmo, dígitos y periodo), para darlo de alta en otra aplicación de
  autenticación escaneándolo.

## 2026.09.24.04 — La extensión de Edge, desde su tienda

`versionCode`: 2026092404 · Windows `2026.9.24.4` · extensión `2026.9.24.4`

- **La extensión ya está publicada en Edge Add-ons**
  (https://microsoftedge.microsoft.com/addons/detail/soc-credentials/pcilggpjodagihemfbimfbnnmlbfhfbk).
  Si en Edge no está instalada, la aplicación la propone desde la tienda —al desbloquear, en Ajustes
  y en la guía de configuración—: se abre su ficha y basta con «Obtener». Nada de modo de
  desarrollador ni de cargar carpetas.
- El puente con la aplicación autoriza su identificador (`pcilggpjodagihemfbimfbnnmlbfhfbk`) además
  del de la extensión cargada a mano, que sigue funcionando.
- En el README, el enlace de la tienda en «Dónde conseguirla».

## 2026.09.24.03 — La extensión, sin emoji; fichas e imágenes de las tiendas de extensiones

`versionCode`: 2026092403 · Windows `2026.9.24.3` · extensión `2026.9.24.3`

- **Extensión sin emoji** (constitución General 6.2): los botones del popup (rellenar, copiar
  usuario, copiar contraseña, copiar código) llevan iconos planos de línea, del mismo estilo que los
  de la aplicación; «Guardar lo escrito» ya no lleva 💾, y la insignia de bóveda cerrada es un «!»
  en rojo en vez del candado.
- **Fichas de las tiendas de extensiones** en castellano e inglés: Edge Add-ons
  (`store/edge/`, con la pestaña de privacidad), Chrome Web Store (`store/chrome/`, que remite a
  Edge) y Firefox Add-ons (`store/firefox/`). **Capturas 1280×800 y mosaicos 440×280 y 1400×560**
  por idioma en `store/edge/imagenes/`, hechas con el código real de la extensión y datos inventados.
- Política de privacidad en `PRIVACY.md` (castellano e inglés), para las URL de las tiendas.
- Las fichas de la Microsoft Store ya no anuncian Windows Hello y cuentan la semilla, los códigos de
  respaldo y «Confiar en este usuario y dispositivo».

## 2026.09.24.02 — Semilla y códigos de respaldo del segundo factor; banderas en el idioma

`versionCode`: 2026092402 · Windows `2026.9.24.2` · extensión `2026.9.24.2`

- **Ver la semilla del segundo factor.** Un ojo junto al código enseña la clave secreta (en grupos
  de cuatro, como la dan los sitios) con su botón de copiar, para dar de alta el mismo código en otra
  aplicación o recuperarlo.
- **Códigos de respaldo** en cada entrada con segundo factor: se pegan todos de una vez (uno por
  línea, o separados por comas; sin repetidos) y quedan ocultos hasta pulsar el ojo. Cada uno se
  copia, se borra o se **marca como usado** (queda tachado), y arriba se ve cuántos quedan sin usar.
  Van cifrados en la bóveda como todo lo demás y se sincronizan con la entrada.
- **Idioma con banderas** (icono plano de España y de EE. UU.) en vez de los emoji, que en Windows
  salían como «ES» y «US». Fuera también los emoji de color que quedaban en Ajustes, Acerca de, las
  carpetas de la bóveda (ahora «/Carpeta») y el autocompletar de Android.
- «Confiar en este dispositivo» pasa a llamarse **«Confiar en este usuario y dispositivo»**, que es lo
  que hace: la clave queda protegida por tu cuenta del sistema, así que otro usuario del mismo PC o
  móvil, u otro dispositivo, sigue necesitando la contraseña.
- Extensión: el zip de las tiendas va sin `key` y con la descripción en 132 caracteres como máximo
  (Edge Add-ons rechazaba las dos cosas), y la de Firefox declara que no recoge datos
  (`data_collection_permissions`), que AMO exige. Ficha para AMO en `store/firefox-amo.md`.

## 2026.09.24.01 — Confiar en el dispositivo, sin Windows Hello, y el doble factor que no se guardaba

`versionCode`: 2026092401 · Windows `2026.9.24.1` · extensión `2026.9.24.1`

- **Arreglo: el código de doble factor pegado no se guardaba.** El secreto («ABCD EFGH …», como lo
  dan los sitios) solo se aplicaba al pulsar Intro en su casilla; si se pegaba y se pulsaba
  «Guardar», se descartaba sin avisar y la entrada quedaba sin códigos. Ahora se aplica también al
  salir de la casilla y al guardar, y si no es un secreto válido se avisa en vez de perderlo. Acepta
  también guiones entre los grupos.
- **«Confiar en este dispositivo»** en Ajustes › Seguridad (Android y Windows): la bóveda se abre
  sola, sin pedir la contraseña maestra, con la clave guardada en el sistema (cuenta de Windows /
  Keystore de Android). Mientras está activado no se cierra por inactividad, ni al bloquear Windows,
  ni al apagar la pantalla, y la extensión y el autocompletar la encuentran abierta. Pide
  confirmación al activarlo.
- **Fuera Windows Hello.** En Windows la bóveda se abre con la contraseña maestra (o con «Confiar en
  este dispositivo»); si estaba activado, se quita al arrancar. En Android la huella sigue igual.
- **En Windows, la pantalla de la contraseña sale pequeña y abajo a la derecha** del escritorio;
  al abrir la bóveda, la ventana vuelve a su tamaño y a su sitio.
- Con la contraseña vacía, «Escribe tu contraseña maestra» en vez de un error técnico en inglés.
- Arreglo: comprobar si había clave guardada podía dejar la aplicación colgada con la ventana en
  negro (se esperaba en el hilo de la interfaz algo que necesitaba ese mismo hilo).

## 2026.09.24.00 — Guía de configuración y aviso de bóveda cerrada en la extensión

`versionCode`: 2026092400 · Windows `2026.9.24.0` · extensión `2026.9.24.0`

- **Guía de configuración paso a paso**, una para Windows y otra para Android, en el menú
  («Guía de configuración») y **sola la primera vez que se abre la bóveda**. Cada paso explica qué
  hay que hacer, tiene un botón que lo hace o abre la pantalla donde se hace, y se marca solo como
  hecho (se vuelve a mirar cada dos segundos):
  - **Windows:** arrancar con Windows y quedarse junto al reloj, autocompletar en las aplicaciones de
    escritorio, **la extensión en cada navegador instalado** (Edge, Chrome, Firefox: se da por hecha
    cuando conecta), apagar el gestor del navegador y, opcional, la nube.
  - **Android:** servicio de autocompletar, servicio preferido de contraseñas (Android 14+), el
    gestor propio de **cada navegador instalado**, la huella y, opcional, la nube.
  Los botones de avanzar van fijos abajo: con la letra del sistema en grande el texto del paso se
  desplaza, pero «Siguiente» siempre se ve.
- **Extensión: sin botón de abrir.** Con la bóveda cerrada, el popup y la lista que sale en los
  campos de la web ya no ofrecen «Abrir sOC Credentials»: dicen, en blanco sobre rojo, **«Hay que
  abrir la bóveda en sOC Credentials»**. El popup sigue avisando a la aplicación al abrirse y se
  actualiza solo cuando se desbloquea.
- Debug: con `SOC_SANDBOX`, la instancia de pruebas ya no choca con la real (no se queda la
  instancia única, ni registra el puente de los navegadores, ni engancha el autocompletar de
  escritorio).

## 2026.09.23.04 — Arreglo: Firefox decía «desconectado» tras cada versión nueva

`versionCode`: 2026092304 · Windows `2026.9.23.4` · extensión `2026.9.23.4`

- **El puente apuntaba a la carpeta de la versión.** El lanzador desempaqueta cada versión en
  `app\<versión>` y **borra la anterior**, así que el manifiesto que el navegador lee se quedaba
  señalando un `CredentialsHost.exe` que ya no existía: Firefox no distingue «no está» de «no
  arranca» y decía **«desconectado»**. Ahora el puente se copia a un sitio fijo
  (`%LOCALAPPDATA%\sOCCredentials\host\CredentialsHost.exe`) y es ahí donde apunta el manifiesto,
  así que sobrevive a las actualizaciones.
- **El puente deja un registro** en `%LOCALAPPDATA%\sOCCredentials\logs\host.log` (arranque,
  errores y cuándo tiene que levantar la aplicación): si algo vuelve a fallar, se ve qué pasó.
- En el popup, «desconectado» ya no sale en crudo: dice que abras sOC Credentials una vez, que es lo
  que hace falta (ella sola registra el puente).

## 2026.09.23.03 — La extensión va con la misma versión que la aplicación

`versionCode`: 2026092303 · Windows `2026.9.23.3` · extensión `2026.9.23.3`

- **La extensión lleva ahora el mismo número que la aplicación.** Iba por su cuenta (se quedó en
  2026.9.22.0) y en OneDrive no había forma de saber si la que había era la de la última entrega.
- En `OneDrive\Credentials\extension` quedan, solo de la versión entregada, los dos zips (Chromium y
  Firefox) y **las dos carpetas desempaquetadas**: la de Chromium se carga por carpeta y la de
  Firefox por su `manifest.json`. Antes solo se desempaquetaba la de Chromium y sobrevivían las
  versiones viejas.
- La que la aplicación deja en `%LOCALAPPDATA%\sOCCredentials\extension` lleva también ese
  número: se pone antes de compilar, así que el manifiesto que va dentro del paquete y el de los
  zips son el mismo (en la 2026.09.23.02 todavía no coincidían).

## 2026.09.23.01 — Arreglo: la extensión de Firefox no podía abrir la aplicación ni conectarse

`versionCode`: 2026092301 · Windows `2026.9.23.1` · extensión `2026.9.22.0`

- **El puente con el navegador se registra solo.** Hasta ahora, el manifiesto del host de mensajería
  nativa y su clave del registro solo se escribían al pulsar «Instalar» en la aplicación; quien
  cargaba la extensión a mano —lo normal en **Firefox**, que solo admite la carga temporal— se
  encontraba con que no podía abrir sOC Credentials ni conectarse con ella. Ahora, al arrancar, la
  aplicación deja la extensión desempaquetada y el host registrado para **todos los navegadores que
  haya en el PC** (Edge, Chrome, Brave, Firefox), y lo rehace en cada versión porque la carpeta
  cambia. Comprobado con el protocolo de Firefox: saludo, consulta y arranque de la aplicación
  estando cerrada.

## 2026.09.23.00 — Arreglo: en Windows la aplicación podía no abrirse

`versionCode`: 2026092300 · Windows `2026.9.23.0` · extensión `2026.9.22.0`

- **Abrir sOC Credentials y que no pasara nada.** Al arrancar, si ya había otra instancia (por
  ejemplo la que levanta el navegador para la extensión, escondida en el área de notificación), esta
  le pedía que se enseñara y se cerraba **sin comprobar que alguien contestara**. Si esa otra estaba
  colgada o era un proceso sin ventana que aún retenía el testigo, no salía ninguna ventana y parecía
  que la aplicación no se ejecutaba. Ahora se espera la confirmación: si no llega en dos segundos,
  arranca esta instancia igual (mejor dos ventanas que ninguna).

## 2026.09.22.01 — Que el gestor de contraseñas del móvil sea sOC Credentials, también en el navegador

`versionCode`: 2026092201 · Windows `2026.9.22.1` · extensión `2026.9.22.0`

- **Ajustes › Autocompletar** explica ahora los tres sitios donde se decide quién rellena las
  contraseñas en Android, y lleva a cada uno:
  - **El servicio de autocompletar** (lo que ya había): manda en las aplicaciones.
  - **El servicio preferido de contraseñas** (Android 14+, Credential Manager): es el que obedecen
    Edge y Chrome. Mientras ahí esté Google, en el navegador sale Google aunque el autocompletar sea
    sOC Credentials. Botón nuevo que abre esa pantalla del sistema.
  - **El gestor propio de cada navegador**: botón nuevo que enseña los pasos («Ajustes › Contraseñas
    → apagar guardar y rellenar») y abre los ajustes del navegador elegido (Edge, Chrome, Brave,
    Firefox, los que estén instalados).

## 2026.09.22.00 — La contraseña se pide una vez por sesión de escritorio; el gestor del navegador se puede volver a encender

`versionCode`: 2026092200 · Windows `2026.9.22.0` · extensión `2026.9.22.0`

- **Ya no pide la contraseña cada vez que se abre el navegador.** Lo hacía porque la extensión
  consulta la bóveda para cada pestaña (la insignia con el número de entradas) y, cerrada, la
  aplicación saltaba a pedir la contraseña. Ahora esas consultas pasivas (insignia, lista pegada al
  campo) solo reciben «bloqueada» (candado 🔒 en el icono); la contraseña se pide cuando el usuario
  actúa: abre el popup, pulsa «Desbloquear» en la lista, el menú contextual o «Guardar».
- **Una vez por sesión de escritorio (Windows)**: con «Arrancar con Windows», al iniciar sesión sale
  la pantalla de desbloqueo (Windows Hello si está activado) y, abierta la bóveda, la ventana se va
  a la bandeja. Al bloquear Windows (Win+L) la bóveda se cierra y se vuelve a pedir al volver a la
  sesión (otra vez con Windows Hello). Cuando la arranca el navegador (`--background`) se queda
  escondida sin pedir nada. El bloqueo por inactividad propio viene ahora apagado en Windows (la
  sesión de Windows ya manda); se puede encender en Ajustes. En Android sigue a 15 minutos.
- **Extensión › Navegador**: interruptor «El navegador guarda y rellena contraseñas» al pie del popup
  para volver a encender el gestor del navegador tras apagarlo (o apagarlo más tarde). Encenderlo
  suelta el ajuste y el navegador recupera el suyo.

## 2026.09.21.00 — Rellenar desde el propio campo, guardar lo escrito y la bóveda abierta mientras usas el PC

`versionCode`: 2026092100 · Windows `2026.9.21.0` · extensión `2026.9.21.0`

- **Lista pegada al campo (web)**: al entrar en el usuario o la contraseña de una página, la
  extensión enseña debajo las entradas del sitio; una pulsación rellena. Si hay algo escrito que no
  está en la bóveda, la primera opción es **«Guardar lo escrito en sOC Credentials»** (también
  como botón en el popup de la extensión). Con la bóveda bloqueada, la lista ofrece desbloquear.
- **Rellenar en las aplicaciones de Windows**: cuando un campo de contraseña de un programa recibe
  el foco, aparece a su lado la lista con las entradas que casan (por el nombre del ejecutable y el
  título de la ventana); al elegir una se teclean el usuario y la contraseña. La entrada aprende el
  programa (campo `windows`) y sale la primera la próxima vez. Los navegadores van por la
  extensión. Interruptor en Ajustes › Autocompletar. La lista no roba el foco y todo el trabajo con
  otros procesos va en un hilo aparte.
- **Un solo gestor de contraseñas**: la extensión propone (una vez) desactivar el guardado de
  contraseñas del navegador; en Android, al desbloquear se propone que sOC Credentials sea el
  servicio de autocompletar si otro gestor lo es (Android solo admite uno), y Ajustes ›
  Autocompletar enseña el estado y permite cambiarlo.
- **La bóveda sigue abierta mientras usas el PC**: la inactividad es la del sistema (teclado y
  ratón, `GetLastInputInfo`), no la de la aplicación; se cierra al bloquear la sesión de Windows
  (Win+L) y, en Android, al apagarse la pantalla. La cuenta atrás corre aunque la ventana esté en
  la bandeja. Ajuste por defecto: 15 min (antes 5).
- **Instancia única en Windows**: si la aplicación ya está abierta (aunque esté en el área de
  notificación), volver a ejecutarla la trae al frente en vez de abrir otra.
- **Borrar desde la lista**: botón de papelera en cada entrada, con confirmación (mismo borrado
  lógico que en la ficha). Los botones de la fila llevan pista (tooltip / pulsación larga).
- «Aparato» pasa a ser «dispositivo» en todos los textos.

## 2026.09.20.03 — Textos de biometría por plataforma

`versionCode`: 2026092003 · Windows `2026.9.20.3`
- En Android ya no se habla de Windows Hello: el botón de la pantalla de desbloqueo y el ajuste
  dicen «Desbloquear con huella o cara»; en Windows, «Desbloquear con Windows Hello».

## 2026.09.20.02 — Icono con el candado más pequeño y splash propio

`versionCode`: 2026092002 · Windows `2026.9.20.2`

- El candado del icono es más pequeño y está centrado (icono adaptativo de Android, icono de
  Windows, tienda y extensión, todos del mismo dibujo).
- La pantalla de arranque de Android enseñaba la papelera de Uninstaller (quedó del proyecto del
  que se partió); ahora es el candado.

## 2026.09.20.01 — Autocompletar de Android probado y con el nombre de la app

`versionCode`: 2026092001 · Windows `2026.9.20.1`

- **Guardar desde el autocompletar**, probado en el móvil de punta a punta: al escribir un usuario y
  contraseña que la bóveda no tiene (o con otra contraseña), Android pregunta «¿Guardar en
  Credentials?»; con la bóveda bloqueada pide desbloquear y guarda; si ya la tiene igual, no
  pregunta; y la entrada nueva sale después como sugerencia para rellenar.
- La entrada nueva lleva el **nombre de la app** («AutofillTest»), no su paquete
  («com.socratic.autofilltest»): el manifiesto declara la visibilidad de las apps con icono.

## 2026.09.20.00 — Extensiones para Edge, Chrome y Firefox

`versionCode`: 2026092000 · Windows `2026.9.20.0`

- **Extensión de navegador** (Windows): en Edge, Chrome y Firefox, el icono de la barra enseña las
  entradas del sitio con rellenar, copiar usuario y contraseña y el código de segundo factor en
  vivo; busca en toda la bóveda; genera contraseñas y las pone en la página; y al enviar un
  formulario nuevo ofrece **guardarlo** (o actualizar la contraseña). Habla con la aplicación del
  PC por mensajería nativa: nada sale del equipo. Con la bóveda bloqueada trae la aplicación y
  pide desbloquear; si está cerrada, la arranca en la bandeja.
- **Instalación desde la aplicación**: tras desbloquear, si algún navegador del PC no tiene la
  extensión, pregunta si instalarla (también en Ajustes › Extensiones del navegador, con el estado
  por navegador y un interruptor para no volver a preguntar). Registra el host y deja la extensión
  desempaquetada; el paso de cargarla en el navegador lo guía paso a paso (los navegadores no
  dejan hacerlo solo hasta que esté publicada en sus tiendas). En Firefox, temporal hasta firmarla.
- La versión de la Store (MSIX) no puede registrar el host: las extensiones necesitan el exe.

## 2026.09.19.10 — Android: guardar lo que escribes en apps y navegadores

`versionCode`: 2026091910 · Windows `2026.9.19.10`

- **Autocompletar: guardar.** Al enviar un formulario de usuario y contraseña en una app o en el
  navegador (con el servicio de autocompletar de Credentials activo), Android pregunta «¿Guardar la
  contraseña en Credentials?». Si aceptas, se guarda en la bóveda: entrada nueva con el dominio o
  el nombre de la app como título, o, si ya existía esa cuenta, se le cambia la contraseña (la
  anterior queda en el historial). Con la bóveda bloqueada pide desbloquear antes.

## 2026.09.19.09 — El logo de Google no cambia al conectar

`versionCode`: 2026091909 · Windows `2026.9.19.9`

- En Ajustes, el botón de Google Drive enseñaba el logo en blanco al estar conectado; ahora es
  siempre el logo en color, esté conectado o no.

## 2026.09.19.08 — Correcciones al entrar con OneDrive

`versionCode`: 2026091908 · Windows `2026.9.19.8`

- **Android**: la vuelta del navegador tras entrar con Microsoft no llegaba a la aplicación (el
  filtro `com.socratic.credentials://auth` se perdía al fusionar el manifiesto); ahora los dos
  filtros, el de Microsoft y el de Google, están declarados en el manifiesto.
- **Windows**: si la entrada tardaba más de la cuenta salía «Cannot access a disposed object
  (HttpListener)»; ahora hay diez minutos, el aviso es claro («La entrada no se completó a tiempo»)
  y el servidor local ignora peticiones del navegador que no son la vuelta (favicon, etc.).

## 2026.09.19.07 — Google con proyecto propio

`versionCode`: 2026091907 · Windows `2026.9.19.7`

- El cliente de Google es ahora del proyecto propio «sOC Credentials»: la pantalla de
  consentimiento enseña el nombre de la aplicación (antes salía el de RCManager, porque el
  cliente estaba en su proyecto).

## 2026.09.19.06 — OneDrive activado

`versionCode`: 2026091906 · Windows `2026.9.19.6`

- Compilada con el registro propio de Entra ID («sOC Credentials», multiinquilino y cuentas
  personales): la opción **OneDrive** de Ajustes ya entra con la cuenta y sincroniza la bóveda en la
  carpeta de la aplicación. Con esto los tres almacenes están operativos.

## 2026.09.19.05 — Cliente de Google correcto

`versionCode`: 2026091905 · Windows `2026.9.19.5`

- La 2026.09.19.04 llevaba un cliente OAuth de Google de tipo equivocado; esta lleva el de
  «Aplicación de escritorio». Si la anterior no dejaba entrar en Google Drive, esta sí.

## 2026.09.19.04 — Google Drive activado

`versionCode`: 2026091904 · Windows `2026.9.19.4`

- Compilada con el cliente OAuth propio de Google: la opción **Google Drive** de Ajustes ya entra
  con la cuenta y sincroniza la bóveda en la carpeta privada de la aplicación. OneDrive sigue
  pendiente del registro de Entra.

## 2026.09.19.03 — Ajustes: idioma, almacenamiento con botones, bandeja y arranque con Windows

`versionCode`: 2026091903 · Windows `2026.9.19.3`

- **Dónde vive la bóveda** ahora son tres botones (solo en este dispositivo, Google Drive, OneDrive),
  con el elegido resaltado, como los de entrar en Task Manager.
- El **idioma** se cambia en Ajustes (antes en «Acerca de»).
- **Windows**: al minimizar se queda en el área de notificación (clic para volver; botón derecho,
  Abrir o Salir) y hay interruptor para **arrancar con Windows** escondida en la bandeja. Los dos
  en la tarjeta «Windows» de Ajustes.
- En **Android** la aplicación se llama «Credentials» (icono, ajustes del sistema, autocompletar).
- Al bloquearse la bóveda (botón o inactividad) la lista se vacía y sale el desbloqueo en el acto.

## 2026.09.19.02 — Autocompletar en Android, fichas y registro de Entra

`versionCode`: 2026091902 · Windows `2026.9.19.2`

- **Autocompletar de Android**: servicio de autocompletar del sistema que, en apps y navegadores,
  propone las credenciales que casan con el sitio o la aplicación; si la bóveda está bloqueada,
  pide desbloquear (huella o contraseña) y rellena después.
- Fichas de Google Play y Microsoft Store (textos, logos, capturas provisionales) y el script
  `tools\Registrar-Entra.ps1` para dar de alta el cliente de Microsoft.

## 2026.09.19.01 — Anclaje a la barra de tareas

`versionCode`: 2026091901 · Windows `2026.9.19.1`

- La ventana lleva identidad y comando de relanzamiento hacia `sOCCredentials.exe`: se puede
  anclar a la barra de tareas y el anclaje sobrevive a las actualizaciones.

## 2026.09.19.00 — Primera versión

`versionCode`: 2026091900 · Windows `2026.9.19.0`

- **Bóveda cifrada** con contraseña maestra (Argon2id + AES-256-GCM), en el dispositivo o en la
  carpeta privada de la aplicación de tu Google Drive u OneDrive, con mezcla por entrada entre
  dispositivos. Desbloqueo con Windows Hello / huella (clave en la bóveda del sistema), bloqueo por
  inactividad y vaciado del portapapeles.
- Entradas de sitio web, aplicación, código de segundo factor y nota segura: usuario, contraseña
  con fortaleza e historial, URL, carpeta, etiquetas, favorita, notas y campos extra.
- **Segundo factor** (TOTP/HOTP) pegando el enlace, la clave o escaneando el QR; código vivo con
  cuenta atrás. **Generador** de contraseñas.
- **Importar** de Chrome, Edge, Brave, Opera, Vivaldi, Firefox, Safari, Bitwarden, KeePass,
  KeePassXC, Aegis, 2FAS y el QR de Google Authenticator. Exportar cifrado o en JSON.
- Android y Windows con el mismo proyecto; en Windows, un solo exe (lanzador) y MSIX.
