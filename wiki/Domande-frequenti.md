# Domande frequenti

### Windows dice "Windows ha protetto il PC"
È SmartScreen: compare perché l'installer **non è firmato digitalmente** (un certificato di firma ha un costo). Clicca **Ulteriori informazioni → Esegui comunque**.
Puoi verificare che il file sia quello originale confrontando l'hash SHA-256 riportato nelle note della [release](https://github.com/corbolma/CorbolIp/releases):
```powershell
Get-FileHash .\CorbolIp-Setup-X.Y.Z.exe -Algorithm SHA256
```

### Il widget è sparito
Probabilmente è stato nascosto. Fai **doppio clic** sull'icona "IP" vicino all'orologio, oppure riavvia CorbolIp dal menu Start: se è già aperta, il widget ricompare.

### Non trovo l'icona vicino all'orologio
Su Windows 11 le icone nuove finiscono sotto la freccia **^**. Trascinala sulla barra, oppure *Impostazioni → Personalizzazione → Barra delle applicazioni → Altre icone della barra delle applicazioni → CorbolIp*.

### Il tasto destro sull'icona fissata non mostra le voci di CorbolIp
- CorbolIp non è in esecuzione: le voci esistono solo mentre è aperta.
- Oppure l'icona è stata fissata trascinando l'exe: toglila dalla barra e rifissala da **Start → CorbolIp → tasto destro → Aggiungi alla barra delle applicazioni**.

### L'IP pubblico è "non disponibile"
CorbolIp lo chiede a `api.ipify.org`, `icanhazip.com` o `checkip.amazonaws.com`. Se un firewall o un proxy aziendale blocca questi siti, l'IP pubblico non può essere letto. CorbolIp riprova ogni minuto circa.

### Il Wi-Fi mostra "nome nascosto (attiva Posizione)"
Da Windows 11 24H2 il nome della rete Wi-Fi è considerato un dato di posizione. Attiva *Impostazioni → Privacy e sicurezza → Posizione* e consenti l'accesso alle app desktop.

### Come aggiorno CorbolIp?
Tasto destro → **Aggiornamenti → Controlla ora**. Se c'è una versione nuova, CorbolIp scarica l'installer dalla pagina [Releases](https://github.com/corbolma/CorbolIp/releases), controlla che lo SHA-256 sia quello pubblicato nelle note della release e lo avvia: l'installer chiude CorbolIp, la aggiorna e mantiene le impostazioni. Con **Controlla automaticamente** il controllo avviene una volta al giorno e una notifica ti avvisa: clicca la notifica o la voce *Aggiorna a CorbolIp X.Y.Z...* in cima al menu. In alternativa scarica e avvia a mano l'ultima versione: l'installer aggiorna quella presente.

### Avevo AppIP: dov'è finita?
Dalla versione 1.8.0 AppIP si chiama CorbolIp. Aggiornando AppIP si installa CorbolIp, con tutte le impostazioni: vedi [[Passaggio da AppIP a CorbolIp|Installazione#passaggio-da-appip-a-corbolip]].

### Non vedo l'IPv6 / PUB6 è "non disponibile"
L'IPv6 si attiva da **Dettagli da mostrare → IPv6**. Se la scheda non ha un indirizzo IPv6 globale (molte reti aziendali usano solo IPv4) la riga IPv6 non compare, e **PUB6** dice *non disponibile*: la tua connessione a Internet non usa IPv6.

### La riga Wi-Fi non mostra banda o velocità
Questi dati arrivano dal driver della scheda Wi-Fi. Se Windows nasconde il nome della rete (vedi sopra), mancano anche questi: attiva la Posizione.

### Il ping non c'è
È **disattivato di default** per non generare traffico. Attivalo dal menu **Ping**.

### Il test velocità dice "troppi test in poco tempo da questa rete"
Cloudflare limita i test ripetuti dallo stesso IP pubblico; in ufficio l'IP pubblico è condiviso da tutti i colleghi. Aspetta il tempo indicato nel messaggio (di solito fino a un'ora), oppure usa un altro server dal campo **Server**.

### Il test velocità dà valori più bassi di quelli del contratto
Il risultato è la velocità reale in quel momento, misurata dal PC: contano il Wi-Fi (meglio il cavo), gli altri dispositivi che usano la rete, la VPN e il proxy o firewall aziendale. Una linea ADSL raggiunge di solito il 70-90% della velocità nominale, e meno se il PC è lontano dalla centrale. Ripeti il test in momenti diversi prima di trarre conclusioni.

### Il test velocità mostra "HTTP" accanto al jitter
La rete blocca il ping (ICMP), come capita spesso nelle reti aziendali, quindi la latenza è misurata con richieste HTTP. È di solito qualche decina di ms più alta di quella di un ping.

### La diagnosi rete dice "Serve un accesso dal browser"
La rete chiede di accedere da una pagina web, come negli hotel, sui treni o nelle reti ospiti. Apri il browser: di solito la pagina compare da sola, altrimenti prova ad aprire un sito qualsiasi. Dopo l'accesso premi **Ripeti**.

### La diagnosi rete dice "Connessioni sicure rifiutate"
I siti rispondono ma i loro certificati non vengono accettati. Controlla prima che data e ora del PC siano giuste; in azienda può dipendere dal proxy o dall'antivirus che controllano il traffico: manda il report all'assistenza con **Copia report**.

### Vedo schede di rete che non mi interessano
Tasto destro → **Schede di rete** e togli la spunta. Le schede virtuali sono già nascoste di default.

### CorbolIp è in inglese (o in italiano) ma voglio l'altra lingua
Di default segue la lingua di Windows. Tasto destro → **Lingua / Language** e scegli quella che preferisci. Vuoi un'altra lingua? Vedi [[Lingue e traduzioni|Lingue-e-traduzioni]].

### L'assistente locale dice che non è ancora scaricato
Apri **Assistente AI...**, scegli il modello e premi **Scarica**. Se il PC ha poca RAM, scegli Qwen3.5 2B.

### L'assistente locale è lento
Sul processore una risposta può richiedere un minuto e mezzo; con **Usa la scheda video (GPU)** (attiva di default) circa mezzo minuto anche con la scheda integrata. Se resta lento, prova il modello 2B.

### Il test velocità dice "possibili problemi" ma Internet va
Il commento guarda cosa serve alle videochiamate: con jitter sopra 30 ms o upload sotto 3 Mbit/s la navigazione funziona, ma audio e video in Teams o Zoom possono scattare. Prova con il cavo invece del Wi-Fi e ripeti il test in un altro momento.

### Cosa c'è nel registro eventi?
Solo quello che CorbolIp vede già: rete collegata o scollegata, cambi di rete, IP, Wi-Fi e VPN, segnale debole, sospensione del PC e, con il ping attivo, router o Internet che non rispondono. Nessun sito visitato e nessun dato personale oltre ai nomi delle reti. Si apre da **Registro eventi → Apri il registro**.

### Lo storico dice "latenza non misurata (ping spento)"
La latenza si misura solo con il ping acceso, che è spento di default per non generare traffico. Attivalo dal menu **Ping** (ogni 60 secondi basta): da quel momento lo storico registra anche il ping verso router e Internet e, dopo un paio d'ore, può accorgersi quando la linea è più lenta del solito.

### Ho ricevuto l'avviso "rete peggio del solito"
Per almeno 10 minuti la rete è andata molto peggio dei suoi valori normali (ping più alto, ping persi o segnale Wi-Fi molto più debole). Clicca l'avviso per aprire **Storico rete** e vedere cosa è cambiato; se non ti interessa, spegni **Registro eventi → Avvisa se la rete è peggio del solito**.

### Posso usare il mio abbonamento Claude invece di una chiave API?
Sì, se sul PC c'è Claude Code e hai fatto il login: in **Assistente AI...** scegli **Claude Code**. È pensato per uso personale; se non lo trova, la finestra dice che non è installato.

### Ho due abbonamenti Claude con utenze diverse: posso scegliere quale usare?
Sì: in **Assistente AI...**, sotto Claude Code, la riga **Account** sceglie il login. *Aggiungi...* crea un secondo account e apre Claude Code per il login; *Accedi di nuovo...* rifà il login dell'account scelto. L'email dell'account in uso si vede nell'elenco. Vedi [[Guida utente|Guida-utente#più-account-claude-code]].

### Dispositivi in rete: posso usarlo in ufficio?
Tecnicamente sì, ma **chiedi prima all'IT**: molte aziende controllano le scansioni della rete e potrebbero scambiarla per un'attività sospetta. Per questo, se il PC è in un dominio o la VPN è attiva, CorbolIp non scansiona da solo (né all'apertura della finestra né con l'avviso dei dispositivi nuovi) e aspetta che premi *Scansiona*. A casa non c'è problema: la scansione resta nella rete locale e prova solo poche porte.

### Dispositivi in rete: un dispositivo risulta nuovo ma lo conosco
Molti telefoni usano un **MAC casuale** e alcuni lo cambiano di tanto in tanto: per CorbolIp diventa un dispositivo diverso. Dagli un nome con il tasto destro → *Dai un nome...*; se ricompare con un altro MAC, nelle impostazioni Wi-Fi del telefono puoi scegliere un indirizzo privato fisso per quella rete.

### Dispositivi in rete: un dispositivo che c'è non compare
Alcuni dispositivi non rispondono al ping e non compaiono nemmeno nella tabella ARP se sono in sospensione (telefoni con lo schermo spento, PC in standby). Riprova con il dispositivo acceso e attivo. Vengono provati solo gli indirizzi della rete del PC: un dispositivo su un'altra rete (rete ospiti, VPN) non si vede.

### CorbolIp invia dati da qualche parte?
No. Le uniche connessioni sono la lettura dell'IP pubblico e, solo se le attivi tu: il ping verso `1.1.1.1` / `8.8.8.8` e il router, l'IP pubblico IPv6 (`api6.ipify.org`) e il controllo degli aggiornamenti (`api.github.com`). Il test velocità contatta `speed.cloudflare.com` (o il server che indichi) solo quando premi *Avvia*; la diagnosi rete fa ping, una richiesta DNS e due richieste web (`www.msftconnecttest.com` e `www.cloudflare.com`) solo quando la apri. Lo storico della rete non genera traffico: salva su file quello che il widget misura già. *Dispositivi in rete* parla solo con i dispositivi della rete locale, quando apri la finestra (o ogni 15 minuti se accendi l'avviso dei dispositivi nuovi). L'assistente AI è spento di default: quello locale lavora sul PC; Claude, Claude Code o un servizio compatibile OpenAI ricevono i risultati della diagnosi o lo storico, con i dati personali sostituiti da segnaposti, solo quando premi *Spiega*, *Cosa è successo?*, *Prepara segnalazione* o *Chiedi*. Nessuna telemetria.
