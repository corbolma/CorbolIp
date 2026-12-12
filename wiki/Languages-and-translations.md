# Languages and translations

Since version **1.1.0** CorbolIp is available in **English** and **Italian**, and more languages can be added with a simple text file.

## Switching language
Right-click the widget or the icon next to the clock → **Lingua / Language**:

| Item | Effect |
|---|---|
| *Automatic (same as Windows)* | default: uses the Windows language if CorbolIp knows it, otherwise English |
| *Italiano*, *English*, ... | forces a language, regardless of Windows |

The change is immediate, without restarting, and applies to the menu, widget, notifications, *Copy all* and the Jump List.
The *Lingua / Language* item always shows its name in both languages, so you can find it even if the interface is in a language you don't understand.

The choice is saved in `%APPDATA%\CorbolIp\settings.txt` (`lang=auto`, `lang=it`, `lang=en`, ...). **The installer and the uninstaller** also use the language chosen in the app; on first install they use the Windows one.

Numbers (e.g. `1.6 MB/s`) follow the Windows regional settings, not the chosen language.

## Adding a language
CorbolIp is open source (MIT license): translations are welcome, **no programming needed**.

1. In the repository, copy [`lang/_template.txt`](https://github.com/corbolma/CorbolIp/blob/main/lang/_template.txt) to `lang/<code>.txt`, with the Windows language code: `de.txt` (German), `fr.txt` (French), `es.txt` (Spanish), `pt-BR.txt` (Brazilian Portuguese)...
2. On the first line write the name of the language in the language itself: `language = Deutsch`
3. Write each translation after ` = `:
   ```
   Refresh = Aktualisieren
   Every {0} seconds = Alle {0} Sekunden
   ```
4. Check with `lang-check.ps1`, build with `build.bat` and try it from the *Lingua / Language* menu.
5. Open a **pull request** with the new file.

Rules:
- the text on the left (English) is the key and **must not be changed**;
- keep the placeholders `{0}`, `{1}` and line breaks written as `\n`;
- an empty or missing line is shown in English;
- lines starting with `#` are comments; save the file as **UTF-8**;
- widget texts must stay short (e.g. `SPEED` is a column label).

To try the language without changing your own settings: `CorbolIp.exe /demo lang=de`.

## Keeping translations up to date
When texts are added or changed in the code, `lang-check.ps1`:
- regenerates `lang/_template.txt` with all phrases to translate;
- for each language lists the **missing** phrases (`missing`), the **obsolete** ones no longer used (`obsolete`) and wrong **placeholders** (`placeholder`, in which case it exits with an error).

```bat
powershell -ExecutionPolicy Bypass -File lang-check.ps1
```

For those changing the code: every new visible text must be written with `L.T("italiano", "english")`, or `L.F("Ogni {0} secondi", "Every {0} seconds", v)` if it has variable parts. Never build sentences from pieces (`"Ogni " + v + " secondi"`): they could not be translated.
