# Store listing — English (United States)

Paste as is into the Partner Center form. See `ficha-es-ES.md` for the package notes.

---

## Product name

```
sOC Credentials
```

## Description

```
sOC Credentials keeps your passwords and two-factor codes in a vault encrypted with a master
password only you know. No server of ours, no account of ours, no analytics: the vault lives on your
PC or, if you choose so, in the private app folder of your own Google Drive or OneDrive.

HOW IT IS PROTECTED
• The key is derived from your master password with Argon2id and everything is encrypted with
  AES-256-GCM on your own machine. What goes to the cloud is already encrypted; nobody — not even
  us — can read it or recover the password.
• If you want, “Trust this user on this device”: the vault opens on its own, but only for your
  Windows user on this PC; the key is protected by the system (DPAPI).
• Automatic lock after inactivity and clipboard cleared after the seconds you choose.

WHAT IT STORES
• Websites and apps: user name, password (with strength meter and history), address, folder, tags,
  favourites, notes and extra fields that can be hidden.
• Two-factor codes (TOTP/HOTP), like an authenticator app: paste the link or the key, or scan the
  QR with the camera; the code is displayed with its countdown and copied with one click. It also
  keeps the secret key (to move the code to another app) and your backup codes, marking the used ones.
• Secure notes.

ON ALL YOUR DEVICES
• Pick the same Google or Microsoft account on your PC and on your phone (there is an Android app)
  and use the same master password: changes are merged entry by entry, newest wins.

BRING WHAT YOU ALREADY HAVE
• Import the CSV from Edge, Brave, Firefox or Safari, Bitwarden, KeePass and KeePassXC; the
  JSON from Aegis or 2FAS; and your Google Authenticator accounts from its export QR.
• Export the encrypted vault whenever you want.

Password generator to your liking. Free software under the MIT license. In English and Spanish,
light and dark.
```

## What's new in this version

```
Fixed: after closing the window, the program could keep running with no window, using the processor and keeping the vault in memory. Closing it now ends it completely.
```

## Product features

```
Vault encrypted with a master password (Argon2id + AES-256-GCM)
On your PC or in the private folder of your Google Drive or OneDrive
Lock after inactivity, or no password if you trust the PC
Passwords, apps, secure notes and 2FA codes (TOTP)
Two-factor QR with the camera; code with countdown
Password generator and strength meter
Import from Edge, Firefox, Bitwarden, KeePass, Aegis, 2FAS, Google Authenticator
The same vault on Android
Free software, English and Spanish, light and dark
```

## Search terms

```
passwords, password manager, 2fa, totp, authenticator, vault, encryption, credentials
```

## Category

Security (or Utilities & tools).

## Privacy statement

"sOC Credentials collects no data. The vault is stored encrypted on the device or, if the user
chooses so, in the private app folder of their own Google Drive or OneDrive; the app has no server
of its own and sends nothing to third parties."
