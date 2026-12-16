# Guida utente

## Il widget
Il widget resta **incollato al desktop**: sta sotto le finestre aperte, rimane visibile quando premi **Win+D** e non compare in Alt+Tab.

- **Spostarlo:** trascinalo col mouse; la posizione viene ricordata.
- **Copiare un valore:** clic sul nome macchina o su qualsiasi valore (IP, IPv6, IP pubblico, gateway, DNS, MAC, Wi-Fi) → compare *"copiato ✓"*.
- **Menu:** tasto destro sul widget.

### Le righe
| Riga | Contenuto |
|---|---|
| Titolo | nome macchina (clic per copiarlo) e dominio, se presente |
| **PUB** | IP pubblico, aggiornato ogni 5 minuti e quando cambia la rete |
| **PUB6** | IP pubblico IPv6; solo con *Dettagli da mostrare → IPv6* |
| **PING** | latenza verso il router (**GW**) e Internet (**NET**); solo se il ping è attivo |
| **VPN** | IP e nome della VPN, solo se una VPN è attiva |
| **RETE** (in inglese **SPEED**) | velocità di download ↓ e upload ↑, con grafico degli ultimi 60 secondi |
| Schede | per ogni scheda: nome (e per il Wi-Fi: rete e segnale), **IP**, **IPv6**, **GW**, **DNS**, **MAC**, **Wi-Fi** (vedi sotto) |

### Dettagli delle schede
Dal menu **Dettagli da mostrare** scegli quali righe vedere:

| Dettaglio | Cosa mostra | Default |
|---|---|---|
| IPv6 | indirizzo IPv6 della scheda (globale, quello stabile e non quelli temporanei) e la riga **PUB6**; il widget si allarga | spento |
| Indirizzo MAC | riga **MAC** | acceso |
| DHCP o statico | a destra dell'IP: *DHCP · 7h* (tempo alla scadenza del lease) oppure *statico* | acceso |
| Dettagli Wi-Fi | riga **Wi-Fi**: banda (2.4 / 5 / 6 GHz), canale, standard (Wi-Fi 4/5/6/6E/7) e velocità del collegamento | acceso |

*Copia tutto* include sempre tutti i dettagli, anche quelli nascosti: IPv6 e DNS IPv6, server DHCP e data di scadenza del lease, potenza del segnale Wi-Fi in dBm.

Colori del ping: **verde** sotto 60 ms, **giallo** fino a 150 ms, **rosso** oltre o in timeout.
Quando c'è una VPN attiva compaiono il badge arancione **VPN** e la barra laterale arancione.

## L'icona vicino all'orologio
- **Passaggio del mouse:** nome macchina, IP e IP pubblico
- **Clic:** notifica con IP, DNS e VPN
- **Doppio clic:** mostra/nasconde il widget
- **Tasto destro:** stesso menu del widget

Su Windows 11 l'icona può finire sotto la freccia **^**: trascinala sulla barra per tenerla sempre visibile.

## Il menu
| Voce | Cosa fa |
|---|---|
| *CorbolIp X.Y.Z* | versione in uso |
| Mostra widget | mostra o nasconde il widget |
| Aggiorna | rilegge subito tutte le informazioni |
| *Aggiorna a CorbolIp X.Y.Z...* | compare solo quando c'è una nuova versione |
| Copia tutto | copia negli appunti tutti i dati, MAC compresi |
| Test velocità... | apre la finestra del test di velocità della linea (vedi sotto) |
| Diagnosi rete... | controlla la connessione e spiega dov'è il problema (vedi sotto) |
| Dispositivi in rete... | chi c'è sulla rete locale: PC, stampanti, telefoni, TV... (dalla 1.16.0, vedi sotto) |
| Storico rete... | grafico ed eventi degli ultimi giorni, per capire cosa è successo alla connessione (dalla 1.9.0, vedi sotto) |
| Assistente AI... | attiva e configura l'assistente che spiega la diagnosi e scrive le segnalazioni (vedi sotto) |
| Registro eventi | *Registra gli eventi di rete*, *Impara la qualità normale delle reti*, *Avvisa se la rete è peggio del solito* (tutti accesi di default) e *Apri il registro* (vedi sotto) |
| Schede di rete | scegli quali schede mostrare; *Nascondi schede virtuali* (Hyper-V, WSL, VMware, VirtualBox, Docker, Bluetooth) è attivo di default |
| Dettagli da mostrare | IPv6, indirizzo MAC, DHCP o statico, dettagli Wi-Fi (vedi sopra) |
| Aspetto | tema automatico/scuro/chiaro, opacità, modalità compatta |
| Ping | disattivato (default) oppure ogni 2, 5, 10, 30, 60 secondi |
| Lingua / Language | automatica (come Windows), italiano, inglese o altre lingue disponibili: vedi [[Lingue e traduzioni|Lingue-e-traduzioni]] |
| Sempre in primo piano | il widget resta sopra a tutte le finestre |
| Avvia con Windows | avvio automatico all'accesso |
| Aggiornamenti | *Controlla ora*, oppure *Controlla automaticamente* una volta al giorno (spento di default). Vedi [[Domande frequenti|Domande-frequenti]] |
| Guida | apre questa guida (in italiano, oppure in inglese con le altre lingue) |
| Benvenuto... | riapre la presentazione del primo avvio (vedi sotto) |
| Informazioni su CorbolIp | versione, autore, licenza MIT e link al progetto su GitHub |
| Esci | chiude CorbolIp |

### Presentazione e guida
*Dalla versione 1.10.0.* Al primo avvio compare una presentazione in 4 schede: il widget, il menu col tasto destro, *Internet non va?* (la diagnosi) e *Cosa è successo?* (lo storico, con un pulsante per accendere il ping ogni 60 secondi, solo se lo premi). Si scorre con **Avanti** / **Indietro** o con le frecce, **Salta** o Esc la chiudono; compare una volta sola e si riapre da **Benvenuto...** nel menu.

Nelle finestre Diagnosi rete, Storico rete, Dispositivi in rete, Test velocità e Assistente AI il pulsante **?** (o il tasto **F1**) apre la sezione di questa guida che parla di quella finestra.

## Test velocità
Dal menu **Test velocità...** si apre una finestra che misura la connessione a Internet (ADSL, fibra, 4G...). Il test parte solo quando premi **Avvia** e dura circa 20 secondi; **Interrompi** lo ferma.

| Valore | Cosa misura |
|---|---|
| **Latenza** | tempo di andata e ritorno verso il server, in ms (mediana di 10 misure). Sotto c'è il **jitter**, cioè quanto varia la latenza da una misura all'altra, e il metodo usato: **ICMP** (ping) oppure **HTTP** se la rete blocca il ping |
| **Download** | velocità di ricezione in Mbit/s, con 6 connessioni in parallelo per 10 secondi |
| **Upload** | velocità di invio in Mbit/s, con 4 connessioni in parallelo per 10 secondi |

**Copia risultato** copia una riga pronta da incollare in una mail o in un ticket, ad esempio:
*Test velocità 07/11/2026 17:14 - Download 373 Mbit/s · Upload 437 Mbit/s · Latenza 87 ms (jitter 38,1 ms, ICMP) - speed.cloudflare.com (MXP)*.
La sigla tra parentesi è il centro dati che ha risposto (MXP = Milano).

Sotto i risultati una riga dice per cosa basta la linea: ad esempio *Adatta a videochiamate HD, streaming 4K e lavoro da remoto*, oppure *Videochiamate: possibili problemi (jitter alto…)*. Le soglie: per le videochiamate HD circa 4 Mbit/s in download e 3 in upload, latenza sotto 100 ms e jitter sotto 30 ms; per lo streaming 4K circa 25 Mbit/s. La riga è inclusa anche in **Copia risultato**.

### Server
Di default il test usa `speed.cloudflare.com`. Nel campo **Server** puoi scrivere:
- l'indirizzo base di un server compatibile con le API di Cloudflare (`/__down`, `/__up`), ad esempio `https://speed.example.com`: test completo;
- l'indirizzo di un **file** da scaricare, ad esempio su un server aziendale (`https://server/test.bin`): solo latenza e download. Il file deve essere abbastanza grande da non finire prima di 10 secondi (con una linea veloce servono centinaia di MB).

Il server scelto viene ricordato; **Predefinito** torna a Cloudflare.

### Da sapere
- Il test usa tutta la banda disponibile: durante la misura le altre attività di rete rallentano, e altri download in corso abbassano il risultato.
- Con il Wi-Fi il risultato dipende anche dal segnale: per misurare la linea usa il cavo, se puoi.
- Se la latenza è più alta del previsto, può dipendere dal percorso IPv6, che su alcune linee è più lento di IPv4.

## Diagnosi rete
Quando *"Internet non va"*, dal menu **Diagnosi rete...** si apre una finestra che in pochi secondi fa una serie di controlli e dice, in parole semplici, dove sta probabilmente il problema e cosa fare. Parte da sola all'apertura; **Ripeti** la rifà, **Interrompi** la ferma.

| Controllo | Cosa verifica |
|---|---|
| **Connessione** | che ci sia una scheda attiva (Wi-Fi o cavo) con un gateway |
| **Indirizzo IP** | che il PC abbia un indirizzo valido. Un indirizzo **169.254.x.x** vuol dire che il router non ha assegnato l'indirizzo (DHCP) |
| **Wi-Fi** | qualità del segnale, banda e canale (sotto il 50% è debole, sotto il 25% molto debole) |
| **Router (gateway)** | 4 ping al router: risposte perse o tempi alti indicano problemi di Wi-Fi o cavo |
| **Ping Internet** | 4 ping a `1.1.1.1` (o `8.8.8.8`) |
| **DNS** | che il server DNS risponda davvero, con un nome inventato che non può essere già nella memoria di Windows |
| **Accesso a Internet** | lo stesso controllo che fa Windows (`www.msftconnecttest.com`): scopre le reti con pagina di accesso (hotel, treni, reti ospiti) |
| **Navigazione HTTPS** | una richiesta a un sito sicuro (`www.cloudflare.com/cdn-cgi/trace`), che mostra anche l'IP pubblico |
| **VPN** | se c'è una VPN attiva |

Ogni riga ha un pallino: **verde** tutto bene, **arancione** funziona ma con qualche problema, **rosso** errore, **grigio** solo informazione. Passando con il mouse su una riga si legge il dettaglio completo.

Sotto i controlli c'è la **conclusione**, ad esempio *Nessun problema trovato*, *Segnale Wi-Fi troppo debole*, *Il router non risponde*, *Nessuna uscita su Internet*, *Problema DNS*, *Serve un accesso dal browser*, *Connessioni sicure rifiutate*, *Navigazione bloccata*.

**Copia report** copia negli appunti la conclusione, l'esito di tutti i controlli e i dettagli delle schede di rete: è pronto da incollare in una mail o in un ticket per l'assistenza.

### Da sapere
- Molti router e reti aziendali bloccano il ping: se il ping non risponde ma la navigazione funziona, la riga diventa grigia e non viene considerata un problema.
- La diagnosi guarda la scheda di rete principale anche se l'hai nascosta dal widget.
- Il report contiene nome del PC, indirizzi IP e MAC: mandalo solo a chi deve aiutarti.
- Il report contiene anche gli eventi di rete delle ultime 24 ore (vedi *Registro eventi*) e, dalla 1.9.0, lo storico della qualità: i valori normali della rete in uso e un riassunto degli ultimi 7 giorni (vedi *Storico rete*). Così l'assistenza vede subito se il problema è nuovo o ricapita.

## Assistente AI
Facoltativo e **spento di default**. Si attiva da **Assistente AI...** nel menu, con la spunta *Usa l'assistente IA nella diagnosi rete*. Da quel momento nella finestra Diagnosi rete (e, dalla 1.9.0, in Storico rete) compaiono:
- **Spiega**: l'assistente legge i risultati e spiega in parole semplici cosa significano e cosa fare (in Storico rete il pulsante si chiama **Cosa è successo?**);
- **Prepara segnalazione**: scrive un testo per l'assistenza. La descrizione del problema si può scrivere nella casella delle domande; se manca e non hai ancora chiesto niente, la finestra la chiede (facoltativa). **Copia report** copia la segnalazione insieme a tutti i dati tecnici;
- la casella **Chiedi**: fai una domanda con parole tue, ad esempio *perché Teams si blocca?* o *il problema è il Wi-Fi o il provider?*. Invio manda la domanda, Maiusc+Invio va a capo. La conversazione continua: Spiega, Prepara segnalazione e le domande tengono conto di quello che è già stato detto;
- **Nuova conversazione**: riparte da zero (lo fa anche una nuova diagnosi);
- **Cosa viene inviato**: mostra il testo esatto che riceve l'assistente.

### Quale assistente
| Scelta | Cosa serve | Dove vanno i dati |
|---|---|---|
| **Assistente locale sul PC (Qwen)** - predefinito | niente chiave. Si scarica una volta sola con **Scarica**: Qwen3.5 2B (1,2 GB, PC con 8 GB di RAM) o 4B (2,6 GB, PC con 16 GB di RAM, consigliato se c'è abbastanza memoria) più llama.cpp (25-38 MB) | restano sul PC |
| **Claude (Anthropic)** | una chiave API da console.anthropic.com (a pagamento, a consumo) | `api.anthropic.com` |
| **Claude Code** | Claude Code installato sul PC e il login con il proprio account Claude: usa il tuo abbonamento, **solo per uso personale** | Anthropic, tramite Claude Code |
| **Servizio compatibile OpenAI** | indirizzo, modello ed eventuale chiave (OpenAI, OpenRouter, oppure Ollama / LM Studio sul PC) | il servizio indicato |

**Prova connessione** controlla che l'assistente risponda.

### Controlli in più
- Se in una domanda o in **Prepara segnalazione** citi un sito, un indirizzo web o un IP (ad esempio *non si apre intranet.azienda.it*), CorbolIp lo controlla prima di chiamare l'assistente (risoluzione DNS e risposta del sito, oppure ping) e gli passa i risultati.
- Con **Claude** o un **servizio compatibile OpenAI** l'assistente può chiedere da sé fino a 5 controlli per risposta: ping, percorso (traceroute), porta TCP, DNS, risposta di un sito, eventi di rete recenti. Nel riquadro compaiono mentre li esegue (*» ping 8.8.8.8 → ...*) e *Copia report* li elenca in fondo alla risposta.
- L'assistente locale e Claude Code non scelgono i controlli da sé (Claude Code parte senza strumenti). L'assistente locale poi è un modello piccolo e nelle prove diceva di aver controllato cose che non aveva controllato.

### Assistente locale
- Modello e llama.cpp si scaricano in `%LOCALAPPDATA%\CorbolIp\ai`, con controllo SHA-256; un download interrotto riprende da dove era arrivato.
- Se **CorbolPad** ha già scaricato l'assistente locale, CorbolIp usa i suoi file senza scaricarli di nuovo (e non li cancella mai).
- Parte alla prima richiesta (la prima volta può volerci fino a un minuto) e si chiude da solo dopo 5 minuti senza richieste, liberando 2-4 GB di RAM.
- **Usa la scheda video (GPU)** (attiva di default) lo rende circa 3 volte più veloce anche con la scheda integrata di un portatile. Se llama-server si chiude all'improvviso, CorbolIp riparte da solo sul processore e rifà la risposta; se succede spesso, togli la spunta.
- **Elimina i file scaricati da CorbolIp** libera lo spazio; anche la disinstallazione di CorbolIp li cancella.

### Claude Code
Per chi ha già Claude Code e un abbonamento Claude: niente chiave API e niente costi a consumo, le richieste rientrano nei limiti dell'abbonamento. CorbolIp avvia `claude -p` **senza strumenti** (non può leggere file né eseguire comandi), senza server MCP e senza salvare la sessione, da una cartella vuota, e gli passa solo il testo della diagnosi (anonimizzato, se l'opzione è attiva). Il modello può essere quello predefinito di Claude Code oppure opus, sonnet o haiku. L'abbonamento è personale: non è una soluzione da distribuire ai colleghi, per loro c'è l'assistente locale.

#### Più account Claude Code
Se hai due abbonamenti con due utenze diverse, la riga **Account** sotto il modello sceglie con quale login gira Claude Code in CorbolIp (dalla versione 1.11.0):
- **Predefinito**: l'account con cui hai fatto il login in Claude Code, lo stesso del terminale;
- **Aggiungi...**: scrivi un nome (es. `lavoro`); CorbolIp crea la cartella `%USERPROFILE%\.claude-lavoro` e apre Claude Code in una finestra: fai il login con l'altra utenza e chiudi la finestra. Riaprendo l'elenco compare l'email;
- **Accedi di nuovo...**: riapre Claude Code sull'account scelto per rifare il login o cambiare utenza (scrivi `/login`). Se il browser entra con l'account sbagliato, esci da claude.ai o apri il link in una finestra in incognito.

Ogni account è una cartella di configurazione di Claude Code (variabile `CLAUDE_CONFIG_DIR`, impostata solo per il `claude -p` di CorbolIp): le cartelle sono condivise con le altre app Corbol e ogni app ricorda la sua scelta. L'email dell'account in uso si vede nel menu *Account* e nella riga "Claude Code · email sta scrivendo..."; se il login non è fatto c'è scritto "login non fatto". L'email non viene mandata all'assistente.

### Privacy
Con **Nascondi nome del PC, dominio, utente, rete Wi-Fi, MAC e IP pubblico** (attiva di default) quei dati, e gli indirizzi IPv6, vengono sostituiti da segnaposti come `[WIFI]` o `[PUBLIC_IP]` prima dell'invio; nella risposta i valori veri vengono rimessi solo sul PC. Le chiavi API sono salvate in `settings.txt` cifrate per l'utente Windows (DPAPI): copiate su un altro PC non funzionano.

## Registro eventi
CorbolIp annota in un file gli eventi di rete che vede: cadute e ritorno della rete, cambi di rete, indirizzo IP, gateway, rete Wi-Fi o VPN, segnale Wi-Fi debole, sospensione e ripresa del PC, IP pubblico cambiato e, **solo con il ping attivo**, router o Internet che non rispondono (due ping persi di fila) e quando tornano. Non genera traffico in più.

- Il file è `%APPDATA%\CorbolIp\events.log` e tiene gli ultimi 30 giorni; **Registro eventi → Apri il registro** lo apre nel Blocco note.
- **Registro eventi → Registra gli eventi di rete** lo spegne o lo riaccende.
- Gli eventi delle ultime 24 ore finiscono nel report della diagnosi e nei dati per l'assistente AI (senza l'IP pubblico), così si capisce se la connessione è caduta anche prima.
- Dalla 1.9.0 il registro annota anche quando la rete è **peggio del solito** e quando torna **nella norma** (vedi *Storico rete*).

## Storico rete
*Dalla versione 1.9.0.* Serve a rispondere a domande come *"stamattina alle 10 Teams si bloccava: cosa è successo?"* o *"la rete di casa è peggiorata?"*. Si apre dal menu **Storico rete...** oppure cliccando l'avviso *rete peggio del solito*.

- **Periodo**: ultime 24 ore, oggi, ieri, ultimi 7 o 30 giorni.
- **Grafico**: ping verso Internet (o verso il router), segnale Wi-Fi ed eventi. I tratti rossi sotto la linea del ping sono ping persi; le tacche degli eventi sono rosse per le cadute, arancioni per *peggio del solito*, verdi per il ritorno alla norma. Passando il mouse sul grafico si leggono i valori di quel momento.
- **Eventi**: l'elenco del periodo, dal più recente. Cliccando un evento il grafico ne segna l'ora.
- In alto, un riassunto per rete (ping, ping persi, router, segnale, velocità media) e il conto di cadute ed episodi peggiori del solito.
- Con l'assistente AI attivo: **Cosa è successo?** riassume il periodo, la casella **Chiedi** risponde a domande su un'ora precisa, **Prepara segnalazione** scrive il testo per l'assistenza con la storia del problema (da quando succede, su quale rete, a che ora).
- **Copia report** copia lo storico del periodo, con la segnalazione in cima se c'è.

### Come impara la rete normale
- Ogni 5 minuti CorbolIp salva i valori della rete in uso: ping al router e a Internet, ping persi, segnale Wi-Fi, velocità media. Usa solo quello che il widget misura già: **non genera traffico in più**, e aprire la finestra legge solo i file sul PC.
- Ogni rete ha i suoi valori normali, calcolati sugli ultimi 14 giorni: il Wi-Fi si riconosce dal nome, il cavo dalla scheda e dal router. Servono almeno 2 ore di dati prima dei confronti.
- **La latenza si misura solo con il ping acceso** (menu **Ping**, spento di default). Con il ping spento lo storico vede segnale Wi-Fi, cadute e velocità, ma non si accorge di una linea lenta o di pacchetti persi: per lo storico completo basta il ping ogni 60 secondi, circa 200 byte al minuto.

### Avvisi
Quando per 10 minuti la rete è molto peggio del solito (ad esempio ping a Internet 185 ms invece di 15, ping persi, segnale Wi-Fi crollato) CorbolIp lo scrive nel registro eventi e mostra una notifica vicino all'orologio, al massimo una ogni 2 ore per rete. Un picco isolato non basta. Quando la rete torna normale lo annota nel registro.

### Spegnere
Dal menu **Registro eventi**:
- **Impara la qualità normale delle reti** spegne la registrazione (e quindi anche gli avvisi);
- **Avvisa se la rete è peggio del solito** spegne solo la notifica: i dati si salvano e le anomalie restano nel registro.

Il file è `%APPDATA%\CorbolIp\quality.log` e tiene gli ultimi 30 giorni.

## Dispositivi in rete
*Dalla versione 1.16.0.* Dal menu **Dispositivi in rete...** si apre l'elenco dei dispositivi collegati alla rete locale del PC: altri PC, stampanti, NAS, telefoni, TV, prese smart. La scansione parte all'apertura e dura pochi secondi; l'elenco si riempie man mano. **Scansiona** la rifà, **Ferma** la interrompe.

| Colonna | Cosa mostra |
|---|---|
| **Nome** | il nome che hai dato tu (vedi sotto), altrimenti il nome di rete del dispositivo (dal DNS del router o da NetBIOS) |
| **IP** | l'indirizzo nella rete locale |
| **Tipo** | cosa è probabilmente, con un'icona: router, questo PC, PC Windows, computer o server, stampante, NAS, telefono o tablet, TV e multimedia, domotica, telecamera, telefono VoIP, console, macchina virtuale, apparato di rete, dispositivo con pagina web |
| **Produttore** | la marca, dai primi caratteri del MAC (una tabella interna con le marche più comuni: vuoto se non c'è); *MAC casuale* per telefoni e PC che usano un indirizzo casuale per la privacy sul Wi-Fi |
| **MAC** | l'indirizzo fisico |
| **Risposta** | il tempo di risposta al ping; *niente ping* se il dispositivo non risponde (firewall) ed è stato trovato in un altro modo |
| **Servizi** | cosa offre, tra poche porte fisse: *condivisioni* (cartelle condivise di Windows), *Desktop remoto*, *SSH*, *web*, *stampa* |

Il router e questo PC sono in grassetto. Un clic sull'intestazione ordina le colonne; passando il mouse su una riga si leggono il nome completo, da dove viene e quando il dispositivo è stato visto la prima volta.

### Il tasto destro
- **Apri le cartelle condivise**: apre `\\NOMEPC` in Esplora file (anche con doppio clic o Invio);
- **Desktop remoto**, **Apri la pagina web** (per esempio la pagina di configurazione di una stampante o del router), **Ping continuo** (in una finestra del prompt);
- **Apri in CorbolFile**: le cartelle condivise nel file manager CorbolFile, se è installato;
- **Dai un nome...**: un nome tuo, ad esempio *Stampante ufficio* o *Telefono di Anna*; vuoto torna il nome di rete;
- **Dimentica questo dispositivo**: alla prossima scansione risulterà nuovo;
- **Copia IP** (anche Ctrl+C), **Copia MAC**, **Copia nome**, **Copia riga**.

**Copia tutto** copia l'elenco come tabella (colonne separate da tabulazioni): si incolla così com'è in Excel o in CorbolCalc.

### Dispositivi nuovi
CorbolIp ricorda i dispositivi di ogni rete: la rete si riconosce dal router, il dispositivo dal MAC (se cambia indirizzo IP resta lo stesso). Alla prima scansione di una rete li memorizza e basta; dalla seconda, quelli **mai visti prima sono evidenziati in giallo** e finiscono nello Storico rete. I telefoni che cambiano spesso il MAC casuale possono risultare nuovi più di una volta.

Con **Avvisami dei dispositivi nuovi** (in alto a destra, spento di default), mentre CorbolIp è aperta fa una scansione leggera ogni 15 minuti (senza controllare i servizi) e mostra una notifica quando compare un dispositivo nuovo; cliccandola si apre la finestra.

### Con l'assistente AI
Se l'assistente è attivo compare **Chiedi all'assistente...**: apre una finestra con l'elenco di quel momento, il pulsante **Chi c'è in rete?** (raggruppa i dispositivi, indica i nuovi o sconosciuti e come capire cosa sono) e la casella per le domande, ad esempio *cos'è il dispositivo .5?*. Con l'anonimizzazione attiva i MAC, il nome del PC e i nomi che hai dato diventano segnaposti; *Cosa viene inviato* mostra il testo esatto.

### Da sapere
- La scansione prova solo la rete della scheda del PC (al massimo 254 indirizzi: le reti più grandi sono ristrette a quelli attorno al PC), mai le reti VPN o altre reti.
- **In un dominio aziendale o con la VPN attiva** la scansione non parte da sola: la finestra lo segnala e aspetta che premi *Scansiona*. Sulla rete dell'ufficio chiedi prima all'IT: spesso queste attività sono controllate. Anche l'avviso dei dispositivi nuovi lì non parte.
- Cosa fa: un ping a ogni indirizzo, la lettura della tabella ARP di Windows, una richiesta del nome (DNS e NetBIOS) e un tentativo di connessione a 7 porte per dispositivo (445, 3389, 22, 80, 443, 9100, 631). Niente esce dalla rete locale e nessun servizio online viene usato.
- Il tipo è una stima: un dispositivo che non risponde a niente resta *Sconosciuto*.
- Il file dei dispositivi già visti è `%APPDATA%\CorbolIp\devices.txt`; chi non si vede da un anno viene dimenticato (se non gli hai dato un nome).

## La barra delle applicazioni
Se hai fissato CorbolIp dal menu Start, il tasto destro sulla sua icona mostra (solo mentre è in esecuzione):
- **Mostra in primo piano**: porta il widget sopra le finestre finché non clicchi altrove
- **Sempre in primo piano (sì/no)**
- **Esci da CorbolIp**

Se le voci non ci sono, CorbolIp non è in esecuzione. Un clic sull'icona la avvia, oppure, se è già aperta, porta il widget in primo piano.

## Dove sono le impostazioni
`%APPDATA%\CorbolIp\settings.txt`. Cancellando il file CorbolIp riparte con le impostazioni predefinite.

## Memoria (tutte le app Corbol)
*Dalla 1.18.1.* Nelle impostazioni dell'assistente la casella **Ricorda le risposte e riusale senza richiederle all'IA** accende o spegne la memoria. È una sola per tutte le app e tutti i servizi, ed è accesa all'inizio.

Per ora la usa soltanto la scheda Lisp di **CorbolPrompt**, con `(know "domanda")`: CorbolIp non salva e non riusa risposte. Le risposte restano su questo PC, in file leggibili (`%LOCALAPPDATA%\Corbol\brain`); password e chiavi riconosciute non si salvano. Spegnerla non cancella niente. Vedi [la memoria](https://github.com/corbolma/CorbolPrompt/wiki/Lisp#la-memoria) nella wiki di CorbolPrompt.
