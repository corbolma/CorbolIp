# Lingue e traduzioni

*English: [[Languages and translations|Languages-and-translations]].*

Dalla versione **1.1.0** CorbolIp è disponibile in **italiano** e **inglese**, e altre lingue si possono aggiungere con un semplice file di testo.

## Cambiare lingua
Tasto destro sul widget o sull'icona vicino all'orologio → **Lingua / Language**:

| Voce | Effetto |
|---|---|
| *Automatica (come Windows)* | predefinita: usa la lingua di Windows se CorbolIp la conosce, altrimenti l'inglese |
| *Italiano*, *English*, ... | forza una lingua, indipendentemente da Windows |

Il cambio è immediato, senza riavviare, e vale per menu, widget, notifiche, *Copia tutto* e Jump List.
La voce *Lingua / Language* ha sempre il nome in entrambe le lingue, così si trova anche se l'interfaccia è in una lingua che non si capisce.

La scelta è salvata in `%APPDATA%\CorbolIp\settings.txt` (`lang=auto`, `lang=it`, `lang=en`, ...). Anche **l'installer e la disinstallazione** usano la lingua scelta nell'app; alla prima installazione usano quella di Windows.

I numeri (es. `1,6 MB/s`) seguono le impostazioni internazionali di Windows, non la lingua scelta.

## Aggiungere una lingua
CorbolIp è open source (licenza MIT): le traduzioni sono benvenute, **non serve saper programmare**.

1. Nel repository, copia [`lang/_template.txt`](https://github.com/corbolma/CorbolIp/blob/main/lang/_template.txt) in `lang/<codice>.txt`, con il codice di lingua di Windows: `de.txt` (tedesco), `fr.txt` (francese), `es.txt` (spagnolo), `pt-BR.txt` (portoghese brasiliano)...
2. Nella prima riga scrivi il nome della lingua nella lingua stessa: `language = Deutsch`
3. Scrivi ogni traduzione dopo ` = `:
   ```
   Refresh = Aktualisieren
   Every {0} seconds = Alle {0} Sekunden
   ```
4. Controlla con `lang-check.ps1`, compila con `build.bat` e prova dal menu *Lingua / Language*.
5. Apri una **pull request** con il nuovo file.

Regole:
- il testo a sinistra (inglese) è la chiave e **non va modificato**;
- mantieni i segnaposto `{0}`, `{1}` e gli a capo scritti come `\n`;
- una riga vuota o mancante viene mostrata in inglese;
- le righe che iniziano con `#` sono commenti; salva il file in **UTF-8**;
- i testi del widget devono restare brevi (es. `SPEED` è un'etichetta di colonna).

Per provare la lingua senza cambiare le proprie impostazioni: `CorbolIp.exe /demo lang=de`.

## Mantenere aggiornate le traduzioni
Quando nel codice si aggiungono o cambiano testi, `lang-check.ps1`:
- rigenera `lang/_template.txt` con tutte le frasi da tradurre;
- per ogni lingua elenca le frasi **mancanti** (`missing`), quelle **obsolete** non più usate (`obsolete`) e i **segnaposto** sbagliati (`placeholder`, in questo caso esce con errore).

```bat
powershell -ExecutionPolicy Bypass -File lang-check.ps1
```

Per chi modifica il codice: ogni nuovo testo visibile va scritto con `L.T("italiano", "english")`, oppure `L.F("Ogni {0} secondi", "Every {0} seconds", v)` se contiene parti variabili. Mai costruire frasi a pezzi (`"Ogni " + v + " secondi"`): non sarebbero traducibili.
