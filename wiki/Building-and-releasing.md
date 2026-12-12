# Building and releasing

No Visual Studio or .NET SDK needed: it uses the .NET Framework 4.x C# compiler included in Windows (`csc.exe`). The code is therefore **C# 5** (no `$"..."`, `?.`, `=>` members, `nameof`).

## Files
| File | Content |
|---|---|
| `CorbolIp.cs` | the app (widget, tray, data collection, Jump List) |
| `Setup.cs` | the installer, which contains `CorbolIp.exe` as a resource |
| `Version.cs` | version shared by app and installer |
| `OldApp.cs` | move from the former name (AppIP): moves the data and removes the old installation |
| `Lang.cs` | interface language (`L.T`, `L.F`), shared by app and installer |
| `lang\*.txt` | translations into other languages, embedded automatically by the build; see [[Languages and translations|Languages-and-translations]] |
| `lang-check.ps1` | regenerates `lang\_template.txt` and checks the translations |
| `make-icon.ps1` | generates `corbolip.ico` and `icon-preview.png` |
| `build.bat` | builds `CorbolIp.exe` |
| `build-installer.bat` | builds app + installer into `dist\CorbolIp-Setup-X.Y.Z.exe` |
| `bump-version.ps1` | updates the version in `Version.cs` |

## Build
```bat
build.bat
build-installer.bat
```
Close CorbolIp before building (`CorbolIp.exe /exit`), otherwise the exe is locked.

Every visible text must be written with `L.T("italiano", "english")` (or `L.F(...)` with `{0}` placeholders); after adding or changing texts, run `lang-check.ps1`.

## New version
```bat
build-installer.bat patch     :: 1.0.1 -> 1.0.2
build-installer.bat minor     :: 1.0.1 -> 1.1.0
build-installer.bat 2.0.0     :: explicit version
```

## Publishing a release
```bat
git commit -am "CorbolIp 1.0.2: ..."
git tag v1.0.2
git push --follow-tags
gh release create v1.0.2 dist\CorbolIp-Setup-1.0.2.exe --title "CorbolIp 1.0.2" --notes "..."
```
In the notes write the line `SHA-256: <hash>` of the installer: the in-app update only runs the installer if the hash matches.

## App commands
| Argument | Effect |
|---|---|
| *(none)* / `/front` | starts, or brings the widget to the front if already running |
| `/topmost` | turns *Always on top* on/off |
| `/exit` | closes the running instance |
| `/demo [light] [vpn] [compact] [en] [lang=xx]` | window with fake data for screenshots, in the given language (Italian by default); it neither reads nor saves settings and does not disturb the normal instance |
