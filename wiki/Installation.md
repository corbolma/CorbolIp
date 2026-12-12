# Installation

## Requirements
- Windows 10 or Windows 11
- .NET Framework 4.x (already included in Windows)
- **No administrator rights needed**

## Install
1. Download `CorbolIp-Setup-X.Y.Z.exe` from the [Releases](https://github.com/corbolma/CorbolIp/releases/latest) page.
2. Run it. If Windows shows *"Windows protected your PC"*, click **More info → Run anyway** (see [[FAQ]]).
3. Choose the options:
   - **Start CorbolIp when Windows starts** (recommended)
   - **Create a desktop shortcut**
   - **Launch CorbolIp when finished**
4. Click **Install**.

CorbolIp is installed in `%LOCALAPPDATA%\Programs\CorbolIp` and appears in the Start menu.

## Pin it to the taskbar
Windows does not let installers do this automatically:

1. Open **Start** and search for **CorbolIp**
2. Right-click → **Pin to taskbar**

> Pin it **from the Start menu**, not by dragging the exe from File Explorer: only then does right-clicking the icon show *Bring to front*, *Always on top* and *Exit*.

## Update
From the menu: **Updates → Check now** (see [[FAQ]]), or download the new installer and run it. The button tells you what will happen:

| Button | Meaning |
|---|---|
| **Install** | CorbolIp is not installed |
| **Update** | an older version is installed |
| **Reinstall** | the same version is already installed |
| **Install anyway** | a **newer** version is installed: careful, you will go back |

The installer closes CorbolIp if it is running, replaces the files and **keeps the settings**.

## Moving from AppIP to CorbolIp
Up to version 1.7.2 the app was called **AppIP**. To move to the new name just update as usual: in AppIP **Updates → Check now**, or run the CorbolIp installer. The installer:
- closes AppIP and moves settings, event log and local assistant files to the new folders (`%APPDATA%\CorbolIp`, `%LOCALAPPDATA%\CorbolIp`);
- removes the old installation: program folder, shortcuts, entry in *Installed apps*;
- keeps your choices: start with Windows and desktop shortcut;
- makes the icon pinned to the taskbar open CorbolIp.

The assistant's API keys stay valid. If the pinned icon still shows the name AppIP, unpin it and pin CorbolIp again from the Start menu.

## Uninstall
**Settings → Apps → Installed apps → CorbolIp → Uninstall**.

This removes the program, shortcuts, startup entry and settings.
