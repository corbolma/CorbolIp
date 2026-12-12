# Distribuzione aziendale

CorbolIp si installa **per utente**, senza permessi di amministratore. Va quindi eseguita nel contesto dell'utente (script di logon, Intune "User context", ecc.), non come SYSTEM.

## Comandi
| Operazione | Comando | Exit code |
|---|---|---|
| Installazione / aggiornamento silenzioso | `CorbolIp-Setup-X.Y.Z.exe /silent` | 0 = ok, 3 = saltata (installata una versione più recente), 2 = errore |
| Forzare un downgrade | `CorbolIp-Setup-X.Y.Z.exe /silent /force` | 0 = ok |
| Disinstallazione silenziosa | `"%LOCALAPPDATA%\Programs\CorbolIp\Uninstall.exe" /uninstall /silent` | 0 = ok |

In modalità silenziosa:
- l'avvio con Windows viene attivato alla prima installazione e mantenuto com'è negli aggiornamenti;
- CorbolIp viene avviata al termine;
- il collegamento sul desktop non viene creato, ma negli aggiornamenti resta se c'era già;
- se è installata **AppIP** (il nome precedente, fino alla 1.7.2) viene sostituita da CorbolIp, mantenendo dati e scelte: vedi [[Installazione|Installazione#passaggio-da-appip-a-corbolip]].

## Cosa viene scritto
| Elemento | Percorso |
|---|---|
| Programma | `%LOCALAPPDATA%\Programs\CorbolIp\CorbolIp.exe`, `Uninstall.exe` |
| Menu Start | `%APPDATA%\Microsoft\Windows\Start Menu\Programs\CorbolIp.lnk` (AppUserModelID `AppIP.Widget`, rimasto dal nome precedente) |
| Avvio automatico | `HKCU\Software\Microsoft\Windows\CurrentVersion\Run\CorbolIp` |
| App installate | `HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\CorbolIp` |
| Impostazioni | `%APPDATA%\CorbolIp\settings.txt` |

## Lingua
CorbolIp e l'installer seguono la lingua di Windows (italiano, inglese o un'altra lingua inclusa; altrimenti inglese). Per imporre una lingua scrivi `lang=it` o `lang=en` in `%APPDATA%\CorbolIp\settings.txt` prima dell'installazione: la usano sia l'installer sia l'app. Vedi [[Lingue e traduzioni|Lingue-e-traduzioni]].

## Rilevare la versione installata
```powershell
(Get-Item "$env:LOCALAPPDATA\Programs\CorbolIp\CorbolIp.exe").VersionInfo.FileVersion
# oppure
(Get-ItemProperty HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\CorbolIp).DisplayVersion
```

## Rete
- IP pubblico: HTTPS verso `api.ipify.org`, `icanhazip.com`, `checkip.amazonaws.com` (ogni 5 minuti e a ogni cambio di rete)
- Ping (solo se attivato dall'utente): ICMP verso il gateway, `1.1.1.1`, `8.8.8.8`
- IP pubblico IPv6 (solo con *Dettagli da mostrare → IPv6*): HTTPS verso `api6.ipify.org`, `ipv6.icanhazip.com`
- Aggiornamenti (solo su richiesta o con il controllo automatico attivo): HTTPS verso `api.github.com`; il download dell'installer arriva da `github.com` / `objects.githubusercontent.com`
- Test velocità (solo quando l'utente preme *Avvia*): HTTPS verso `speed.cloudflare.com` (o il server configurato) e ICMP verso lo stesso host; scarica e invia alcune centinaia di MB su una linea veloce
- Diagnosi rete (solo quando l'utente apre la finestra): ICMP verso il gateway, `1.1.1.1`, `8.8.8.8`; una query DNS con un nome casuale `corbolip-xxxxxxxxxx.msftconnecttest.com` e una per `www.msftconnecttest.com`; HTTP verso `www.msftconnecttest.com/connecttest.txt` (lo stesso controllo NCSI di Windows) e HTTPS verso `www.cloudflare.com/cdn-cgi/trace`. Le richieste web usano il proxy di sistema
- Assistente AI (spento di default): l'assistente locale scarica una volta il modello da `huggingface.co` e llama.cpp da `github.com` / `objects.githubusercontent.com` (solo quando l'utente preme *Scarica*), poi lavora senza rete con `llama-server.exe` in ascolto solo su `127.0.0.1`; con Claude o un servizio compatibile OpenAI, HTTPS verso `api.anthropic.com` o l'indirizzo configurato, solo quando l'utente preme *Spiega*, *Cosa è successo?*, *Prepara segnalazione* o *Chiedi*. Impostazioni in `settings.txt`: `ai.enabled=0|1`, `ai.provider=local|claude|claudecode|openai`, `ai.local.model=qwen3.5-2b|qwen3.5-4b`, `ai.local.variant=auto|cpu|vulkan` (auto = GPU con riserva sul processore), `ai.anon=0|1`, `ai.openai.url=<url>`, `ai.openai.model=<nome>` (le chiavi API sono cifrate per utente e vanno inserite dall'interfaccia). Con Claude o un servizio compatibile OpenAI l'assistente può chiedere fino a 5 controlli per risposta (ICMP, traceroute, connessione TCP, DNS, richiesta HTTP/HTTPS verso host scelti dal modello o citati dall'utente)
- Registro eventi: nessuna connessione; file `%APPDATA%\CorbolIp\events.log` (ultimi 30 giorni), si spegne con `events=0` in `settings.txt`
- Storico della qualità (dalla 1.9.0): nessuna connessione, usa i valori che il widget misura già (il ping solo se l'utente l'ha attivato); file `%APPDATA%\CorbolIp\quality.log` (una riga ogni 5 minuti, ultimi 30 giorni). Si spegne con `quality=0`; `qualityalert=0` spegne solo la notifica *rete peggio del solito*

Per gestire gli aggiornamenti centralmente lascia spento il controllo automatico (è il default) e distribuisci le nuove versioni con `/silent`. Le opzioni si possono preimpostare in `%APPDATA%\CorbolIp\settings.txt`: `ipv6=0|1`, `mac=0|1`, `dhcp=0|1`, `wifiinfo=0|1`, `updates=0|1`, `speedtest=<url>` (server del test velocità: un server aziendale compatibile con le API di Cloudflare oppure l'URL di un file da scaricare; vuoto = Cloudflare).

## Fissare l'icona sulla barra per tutti
Si può fare con un file di layout della barra delle applicazioni (criterio di gruppo / Intune), usando il collegamento del menu Start indicato sopra.
