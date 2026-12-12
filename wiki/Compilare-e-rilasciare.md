# Compilare e rilasciare

Non serve Visual Studio né l'SDK .NET: si usa il compilatore C# di .NET Framework 4.x incluso in Windows (`csc.exe`). Il codice è quindi in **C# 5** (niente `$"..."`, `?.`, `=>` nei membri, `nameof`).

## File
| File | Contenuto |
|---|---|
| `CorbolIp.cs` | l'app (widget, tray, raccolta dati, Jump List) |
| `Setup.cs` | l'installer, che contiene `CorbolIp.exe` come risorsa |
| `Version.cs` | versione condivisa da app e installer |
| `OldApp.cs` | passaggio dal nome precedente (AppIP): sposta i dati e toglie la vecchia installazione |
| `Lang.cs` | lingua dell'interfaccia (`L.T`, `L.F`), condiviso da app e installer |
| `lang\*.txt` | traduzioni in altre lingue, incorporate automaticamente dalla build; vedi [[Lingue e traduzioni|Lingue-e-traduzioni]] |
| `lang-check.ps1` | rigenera `lang\_template.txt` e controlla le traduzioni |
| `make-icon.ps1` | genera `corbolip.ico` e `icon-preview.png` |
| `build.bat` | compila `CorbolIp.exe` |
| `build-installer.bat` | compila app + installer in `dist\CorbolIp-Setup-X.Y.Z.exe` |
| `bump-version.ps1` | aggiorna la versione in `Version.cs` |

## Compilare
```bat
build.bat
build-installer.bat
```
Chiudi CorbolIp prima di compilare (`CorbolIp.exe /exit`), altrimenti l'exe è bloccato.

Ogni testo visibile va scritto con `L.T("italiano", "english")` (o `L.F(...)` con segnaposto `{0}`); dopo aver aggiunto o cambiato testi, lancia `lang-check.ps1`.

## Nuova versione
```bat
build-installer.bat patch     :: 1.0.1 -> 1.0.2
build-installer.bat minor     :: 1.0.1 -> 1.1.0
build-installer.bat 2.0.0     :: versione esplicita
```

## Pubblicare una release
```bat
git commit -am "CorbolIp 1.0.2: ..."
git tag v1.0.2
git push --follow-tags
gh release create v1.0.2 dist\CorbolIp-Setup-1.0.2.exe --title "CorbolIp 1.0.2" --notes "..."
```

## Comandi dell'app
| Argomento | Effetto |
|---|---|
| *(nessuno)* / `/front` | avvia, o porta in primo piano il widget se già aperta |
| `/topmost` | attiva/disattiva *Sempre in primo piano* |
| `/exit` | chiude l'istanza aperta |
| `/demo [light] [vpn] [compact] [en] [lang=xx]` | finestra con dati fittizi per gli screenshot, nella lingua indicata (predefinito italiano); non legge né salva impostazioni e non disturba l'istanza normale |
