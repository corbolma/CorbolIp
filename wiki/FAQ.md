# FAQ

### Windows says "Windows protected your PC"
That is SmartScreen: it appears because the installer is **not digitally signed** (a code-signing certificate costs money). Click **More info → Run anyway**.
You can check that the file is the original one by comparing its SHA-256 hash with the one in the [release](https://github.com/corbolma/CorbolIp/releases) notes:
```powershell
Get-FileHash .\CorbolIp-Setup-X.Y.Z.exe -Algorithm SHA256
```

### The widget disappeared
It was probably hidden. **Double-click** the "IP" icon next to the clock, or start CorbolIp again from the Start menu: if it is already running, the widget comes back.

### I can't find the icon next to the clock
On Windows 11 new icons end up under the **^** arrow. Drag it onto the taskbar, or go to *Settings → Personalization → Taskbar → Other system tray icons → CorbolIp*.

### Right-clicking the pinned icon does not show the CorbolIp items
- CorbolIp is not running: the items only exist while it is running.
- Or the icon was pinned by dragging the exe: unpin it and pin it again from **Start → CorbolIp → right-click → Pin to taskbar**.

### The public IP is "unavailable"
CorbolIp asks `api.ipify.org`, `icanhazip.com` or `checkip.amazonaws.com` for it. If a firewall or a company proxy blocks these sites, the public IP cannot be read. CorbolIp retries about every minute.

### Wi-Fi shows "name hidden (turn on Location)"
Since Windows 11 24H2 the Wi-Fi network name is treated as location data. Turn on *Settings → Privacy & security → Location* and allow access for desktop apps.

### How do I update CorbolIp?
Right-click → **Updates → Check now**. If there is a new version, CorbolIp downloads the installer from the [Releases](https://github.com/corbolma/CorbolIp/releases) page, checks that its SHA-256 matches the one published in the release notes and runs it: the installer closes CorbolIp, updates it and keeps the settings. With **Check automatically** the check runs once a day and a notification tells you: click the notification or the *Update to CorbolIp X.Y.Z...* item at the top of the menu. Alternatively download and run the latest version by hand: the installer updates the one you have.

### I used to have AppIP: where did it go?
AppIP was renamed CorbolIp in version 1.8.0. Updating AppIP installs CorbolIp, keeping all settings: see [[Moving from AppIP to CorbolIp|Installation#moving-from-appip-to-corbolip]].

### I can't see IPv6 / PUB6 is "unavailable"
Turn IPv6 on from **Details to show → IPv6**. If the adapter has no global IPv6 address (many company networks use IPv4 only) the IPv6 row does not appear, and **PUB6** says *unavailable*: your Internet connection does not use IPv6.

### The Wi-Fi row does not show band or speed
This data comes from the Wi-Fi adapter driver. If Windows hides the network name (see above), these are missing too: turn on Location.

### There is no ping
It is **off by default** so as not to generate traffic. Turn it on from the **Ping** menu.

### The speed test says "too many tests from this network"
Cloudflare limits repeated tests from the same public IP; in an office the public IP is shared by all colleagues. Wait for the time shown in the message (usually up to an hour), or use another server in the **Server** field.

### The speed test gives lower values than the contract
The result is the real speed at that moment, measured from the PC: Wi-Fi (a cable is better), other devices using the network, the VPN and the company proxy or firewall all count. An ADSL line usually reaches 70-90% of its nominal speed, and less if the PC is far from the exchange. Repeat the test at different times before drawing conclusions.

### The speed test shows "HTTP" next to the jitter
The network blocks ping (ICMP), as often happens on company networks, so latency is measured with HTTP requests. It is usually a few tens of ms higher than a ping.

### Network diagnostics says "Browser sign-in required"
The network asks you to sign in from a web page, as in hotels, on trains or on guest networks. Open the browser: usually the page appears by itself, otherwise try opening any site. After signing in press **Run again**.

### Network diagnostics says "Secure connections rejected"
Sites answer but their certificates are not accepted. First check that the PC date and time are correct; in a company it can depend on the proxy or antivirus inspecting the traffic: send the report to support with **Copy report**.

### I see network adapters I don't care about
Right-click → **Network adapters** and uncheck them. Virtual adapters are already hidden by default.

### CorbolIp is in English (or Italian) but I want the other language
By default it follows the Windows language. Right-click → **Lingua / Language** and choose the one you prefer. Want another language? See [[Languages and translations|Languages-and-translations]].

### The local assistant says it is not downloaded yet
Open **AI assistant...**, choose the model and press **Download**. If the PC has little RAM, choose Qwen3.5 2B.

### The local assistant is slow
On the processor an answer can take a minute and a half; with **Use the graphics card (GPU)** (on by default) about half a minute even with integrated graphics. If it stays slow, try the 2B model.

### The speed test says "possible problems" but the Internet works
The comment looks at what video calls need: with jitter above 30 ms or upload below 3 Mbit/s browsing works, but audio and video in Teams or Zoom may stutter. Try a cable instead of Wi-Fi and repeat the test at another time.

### What is in the event log?
Only what CorbolIp already sees: network connected or disconnected, network, IP, Wi-Fi and VPN changes, weak signal, PC sleep and, with ping on, router or Internet not answering. No visited sites and no personal data other than network names. Open it from **Event log → Open the log**.

### The history says "latency not measured (ping was off)"
Latency is measured only with ping on, which is off by default so as not to generate traffic. Turn it on from the **Ping** menu (every 60 seconds is enough): from then on the history also records router and Internet ping and, after a couple of hours, can notice when the line is slower than usual.

### I got the "network worse than usual" notification
For at least 10 minutes the network was much worse than its usual values (higher ping, lost pings or a much weaker Wi-Fi signal). Click the notification to open **Network history** and see what changed; if you don't need it, turn off **Event log → Notify when the network is worse than usual**.

### Can I use my Claude subscription instead of an API key?
Yes, if Claude Code is on the PC and you are signed in: in **AI assistant...** choose **Claude Code**. It is meant for personal use; if it is not found, the window says it is not installed.

### I have two Claude subscriptions on different accounts: can I choose which one to use?
Yes: in **AI assistant...**, under Claude Code, the **Account** row chooses the login. *Add...* creates a second account and opens Claude Code to log in; *Log in again...* redoes the login of the chosen account. The email of the account in use is shown in the list. See [[User guide|User-guide#several-claude-code-accounts]].

### Network devices: can I use it at the office?
Technically yes, but **ask IT first**: many companies monitor network scans and might take it for suspicious activity. That is why, when the PC is in a domain or the VPN is on, CorbolIp does not scan by itself (neither when the window opens nor for the new-device notification) and waits for you to press *Scan*. At home there is no problem: the scan stays on the local network and tries only a few ports.

### Network devices: a device shows as new but I know it
Many phones use a **random MAC** and some change it now and then: for CorbolIp it becomes a different device. Give it a name with right-click → *Name it...*; if it comes back with another MAC, in the phone's Wi-Fi settings you can choose a fixed private address for that network.

### Network devices: a device that is there does not show up
Some devices do not answer ping and are not even in the ARP table when they are asleep (phones with the screen off, PCs on standby). Try again with the device on and active. Only the addresses of the PC's network are tried: a device on another network (guest network, VPN) cannot be seen.

### Does CorbolIp send data anywhere?
No. The only connections are reading the public IP and, only if you turn them on: ping to `1.1.1.1` / `8.8.8.8` and the router, the public IPv6 (`api6.ipify.org`) and the update check (`api.github.com`). The speed test contacts `speed.cloudflare.com` (or the server you set) only when you press *Start*; network diagnostics runs pings, one DNS query and two web requests (`www.msftconnecttest.com` and `www.cloudflare.com`) only when you open it. The network history generates no traffic: it saves to a file what the widget already measures. *Network devices* only talks to the devices on the local network, when you open the window (or every 15 minutes if you turn on the new-device notification). The AI assistant is off by default: the local one works on the PC; Claude, Claude Code or an OpenAI-compatible service receive the diagnostics results or the history, with personal data replaced by placeholders, only when you press *Explain*, *What happened?*, *Write support request* or *Ask*. No telemetry.
