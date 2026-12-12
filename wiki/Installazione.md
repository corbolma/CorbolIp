# Installazione

## Requisiti
- Windows 10 o Windows 11
- .NET Framework 4.x (già incluso in Windows)
- **Non servono permessi di amministratore**

## Installare
1. Scarica `CorbolIp-Setup-X.Y.Z.exe` dalla pagina [Releases](https://github.com/corbolma/CorbolIp/releases/latest).
2. Avvialo. Se Windows mostra *"Windows ha protetto il PC"*, clicca **Ulteriori informazioni → Esegui comunque** (vedi [[Domande frequenti|Domande-frequenti]]).
3. Scegli le opzioni:
   - **Avvia CorbolIp all'accensione del PC** (consigliato)
   - **Crea un collegamento sul desktop**
   - **Avvia CorbolIp al termine**
4. Clicca **Installa**.

CorbolIp viene installata in `%LOCALAPPDATA%\Programs\CorbolIp` e compare nel menu Start.

## Fissarla alla barra delle applicazioni
Windows non permette agli installer di farlo in automatico:

1. Apri **Start** e cerca **CorbolIp**
2. Tasto destro → **Aggiungi alla barra delle applicazioni**

> Fissala **dal menu Start**, non trascinando l'exe da Esplora file: solo così il tasto destro sull'icona mostra le voci *Mostra in primo piano*, *Sempre in primo piano* ed *Esci*.

## Aggiornare
Scarica il nuovo installer e avvialo. Il pulsante indica cosa succederà:

| Pulsante | Significato |
|---|---|
| **Installa** | CorbolIp non è installata |
| **Aggiorna** | è installata una versione più vecchia |
| **Reinstalla** | è già installata la stessa versione |
| **Installa comunque** | è installata una versione **più recente**: attenzione, tornerai indietro |

L'installer chiude CorbolIp se è aperta, sostituisce i file e **mantiene le impostazioni**.

## Passaggio da AppIP a CorbolIp
Fino alla versione 1.7.2 l'app si chiamava **AppIP**. Per passare al nome nuovo basta aggiornare come al solito: in AppIP **Aggiornamenti → Controlla ora**, oppure avviando l'installer di CorbolIp. L'installer:
- chiude AppIP e sposta impostazioni, registro eventi e file dell'assistente locale nelle cartelle nuove (`%APPDATA%\CorbolIp`, `%LOCALAPPDATA%\CorbolIp`);
- toglie la vecchia installazione: cartella del programma, collegamenti, voce in *App installate*;
- mantiene le scelte fatte: avvio con Windows e collegamento sul desktop;
- fa aprire CorbolIp all'icona fissata sulla barra delle applicazioni.

Le chiavi API dell'assistente restano valide. Se l'icona fissata mostra ancora il nome AppIP, toglila e fissa di nuovo CorbolIp dal menu Start.

## Disinstallare
**Impostazioni → App → App installate → CorbolIp → Disinstalla**.

Vengono rimossi programma, collegamenti, avvio automatico e impostazioni.
