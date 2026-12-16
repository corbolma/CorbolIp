# User guide

## The widget
The widget stays **stuck to the desktop**: it sits below open windows, stays visible when you press **Win+D** and does not appear in Alt+Tab.

- **Move it:** drag it with the mouse; the position is remembered.
- **Copy a value:** click the computer name or any value (IP, IPv6, public IP, gateway, DNS, MAC, Wi-Fi) → *"copied ✓"* appears.
- **Menu:** right-click the widget.

### The rows
| Row | Content |
|---|---|
| Title | computer name (click to copy it) and domain, if any |
| **PUB** | public IP, refreshed every 5 minutes and whenever the network changes |
| **PUB6** | public IPv6; only with *Details to show → IPv6* |
| **PING** | latency to the router (**GW**) and the Internet (**NET**); only if ping is on |
| **VPN** | IP and name of the VPN, only when a VPN is active |
| **SPEED** | download ↓ and upload ↑ speed, with a graph of the last 60 seconds |
| Adapters | for each adapter: name (and for Wi-Fi: network and signal), **IP**, **IPv6**, **GW**, **DNS**, **MAC**, **Wi-Fi** (see below) |

### Adapter details
From the **Details to show** menu choose which rows to see:

| Detail | What it shows | Default |
|---|---|---|
| IPv6 | the adapter's IPv6 address (global, the stable one and not the temporary ones) and the **PUB6** row; the widget gets wider | off |
| MAC address | **MAC** row | on |
| DHCP or static | to the right of the IP: *DHCP · 7h* (time left on the lease) or *static* | on |
| Wi-Fi details | **Wi-Fi** row: band (2.4 / 5 / 6 GHz), channel, standard (Wi-Fi 4/5/6/6E/7) and link speed | on |

*Copy all* always includes every detail, even hidden ones: IPv6 and IPv6 DNS, DHCP server and lease expiry date, Wi-Fi signal strength in dBm.

Ping colors: **green** below 60 ms, **yellow** up to 150 ms, **red** above that or on timeout.
When a VPN is active, the orange **VPN** badge and the orange side bar appear.

## The icon next to the clock
- **Mouse over:** computer name, IP and public IP
- **Click:** notification with IP, DNS and VPN
- **Double-click:** shows/hides the widget
- **Right-click:** same menu as the widget

On Windows 11 the icon may end up under the **^** arrow: drag it onto the taskbar to keep it always visible.

## The menu
| Item | What it does |
|---|---|
| *CorbolIp X.Y.Z* | version in use |
| Show widget | shows or hides the widget |
| Refresh | reads all information again right away |
| *Update to CorbolIp X.Y.Z...* | appears only when there is a new version |
| Copy all | copies all data to the clipboard, MAC addresses included |
| Speed test... | opens the line speed test window (see below) |
| Network diagnostics... | checks the connection and explains where the problem is (see below) |
| Network devices... | who is on the local network: PCs, printers, phones, TVs... (from 1.16.0, see below) |
| Network history... | graph and events of the last days, to understand what happened to the connection (from 1.9.0, see below) |
| AI assistant... | turns on and sets up the assistant that explains the diagnostics and writes support requests (see below) |
| Event log | *Record network events*, *Learn the usual quality of networks*, *Notify when the network is worse than usual* (all on by default) and *Open the log* (see below) |
| Network adapters | choose which adapters to show; *Hide virtual adapters* (Hyper-V, WSL, VMware, VirtualBox, Docker, Bluetooth) is on by default |
| Details to show | IPv6, MAC address, DHCP or static, Wi-Fi details (see above) |
| Appearance | automatic/dark/light theme, opacity, compact mode |
| Ping | off (default) or every 2, 5, 10, 30, 60 seconds |
| Lingua / Language | automatic (same as Windows), Italian, English or other available languages: see [[Languages and translations|Languages-and-translations]] |
| Always on top | the widget stays above all windows |
| Start with Windows | starts automatically when you sign in |
| Updates | *Check now*, or *Check automatically (once a day)* (off by default). See [[FAQ]] |
| Help | opens this guide (in Italian when the app is in Italian, otherwise in English) |
| Welcome tour... | reopens the first-start tour (see below) |
| About CorbolIp | version, author, MIT license and link to the project on GitHub |
| Exit | closes CorbolIp |

### Welcome tour and help
*From version 1.10.0.* On first start a 4-page tour appears: the widget, the right-click menu, *The Internet is down?* (diagnostics) and *What happened?* (the history, with a button to turn on ping every 60 seconds, only if you press it). Move with **Next** / **Back** or the arrow keys, **Skip** or Esc closes it; it appears only once and can be reopened from **Welcome tour...** in the menu.

In the Network diagnostics, Network history, Network devices, Speed test and AI assistant windows the **?** button (or the **F1** key) opens the section of this guide about that window.

## Speed test
**Speed test...** in the menu opens a window that measures the Internet connection (ADSL, fiber, 4G...). The test starts only when you press **Start** and takes about 20 seconds; **Stop** stops it.

| Value | What it measures |
|---|---|
| **Latency** | round-trip time to the server, in ms (median of 10 measurements). Below it there is the **jitter**, i.e. how much the latency varies from one measurement to the next, and the method used: **ICMP** (ping) or **HTTP** if the network blocks ping |
| **Download** | receive speed in Mbit/s, with 6 parallel connections for 10 seconds |
| **Upload** | send speed in Mbit/s, with 4 parallel connections for 10 seconds |

**Copy result** copies a line ready to paste into an email or a ticket, for example:
*Speed test 07/11/2026 17:14 - Download 373 Mbit/s · Upload 437 Mbit/s · Latency 87 ms (jitter 38.1 ms, ICMP) - speed.cloudflare.com (MXP)*.
The code in brackets is the data center that answered (MXP = Milan).

Below the results a line says what the line is good for: for example *Good for HD video calls, 4K streaming and remote work*, or *Video calls: possible problems (high jitter…)*. The thresholds: for HD video calls about 4 Mbit/s download and 3 upload, latency below 100 ms and jitter below 30 ms; for 4K streaming about 25 Mbit/s. The line is also included in **Copy result**.

### Server
By default the test uses `speed.cloudflare.com`. In the **Server** field you can write:
- the base address of a server compatible with the Cloudflare API (`/__down`, `/__up`), for example `https://speed.example.com`: full test;
- the address of a **file** to download, for example on a company server (`https://server/test.bin`): latency and download only. The file must be big enough not to finish before 10 seconds (a fast line needs hundreds of MB).

The chosen server is remembered; **Default** goes back to Cloudflare.

### Good to know
- The test uses all the available bandwidth: other network activity slows down during the measurement, and other downloads in progress lower the result.
- On Wi-Fi the result also depends on the signal: to measure the line use a cable, if you can.
- If the latency is higher than expected, it may be due to the IPv6 route, which on some lines is slower than IPv4.

## Network diagnostics
When *"the Internet is down"*, **Network diagnostics...** in the menu opens a window that runs a series of checks in a few seconds and says, in plain words, where the problem probably is and what to do. It starts by itself when opened; **Run again** repeats it, **Stop** stops it.

| Check | What it verifies |
|---|---|
| **Connection** | that there is an active adapter (Wi-Fi or cable) with a gateway |
| **IP address** | that the PC has a valid address. A **169.254.x.x** address means the router did not assign an address (DHCP) |
| **Wi-Fi** | signal quality, band and channel (below 50% is weak, below 25% very weak) |
| **Router (gateway)** | 4 pings to the router: lost replies or high times point to Wi-Fi or cable problems |
| **Internet ping** | 4 pings to `1.1.1.1` (or `8.8.8.8`) |
| **DNS** | that the DNS server really answers, with a made-up name that cannot already be in the Windows cache |
| **Internet access** | the same check Windows does (`www.msftconnecttest.com`): detects networks with a sign-in page (hotels, trains, guest networks) |
| **HTTPS browsing** | a request to a secure site (`www.cloudflare.com/cdn-cgi/trace`), which also shows the public IP |
| **VPN** | whether a VPN is active |

Each row has a dot: **green** all good, **orange** works but with some issues, **red** error, **gray** information only. Hovering over a row shows the full detail.

Below the checks there is the **conclusion**, for example *No problems found*, *Wi-Fi signal too weak*, *The router does not answer*, *No Internet connection*, *DNS problem*, *Browser sign-in required*, *Secure connections rejected*, *Browsing blocked*.

**Copy report** copies the conclusion, the result of every check and the network adapter details to the clipboard: ready to paste into an email or a support ticket.

### Good to know
- Many routers and company networks block ping: if ping does not answer but browsing works, the row turns gray and is not counted as a problem.
- The diagnostics look at the main network adapter even if you hid it from the widget.
- The report contains the PC name, IP and MAC addresses: send it only to whoever needs to help you.
- The report also contains the network events of the last 24 hours (see *Event log*) and, from 1.9.0, the quality history: the usual values of the network in use and a summary of the last 7 days (see *Network history*). This way support sees at once whether the problem is new or keeps coming back.

## AI assistant
Optional and **off by default**. Turn it on from **AI assistant...** in the menu, by checking *Use the AI assistant in network diagnostics*. From then on the Network diagnostics window (and, from 1.9.0, Network history) shows:
- **Explain**: the assistant reads the results and explains in plain words what they mean and what to do (in Network history the button is called **What happened?**);
- **Write support request**: writes a text for support. You can type the description of the problem in the question box; if it is empty and you have not asked anything yet, the window asks for it (optional). **Copy report** copies the request together with all the technical data;
- the **Ask** box: ask a question in your own words, for example *why does Teams freeze?* or *is the problem the Wi-Fi or the provider?*. Enter sends the question, Shift+Enter starts a new line. The conversation goes on: Explain, Write support request and the questions take into account what has already been said;
- **New conversation**: starts over (a new diagnosis does it too);
- **What is sent**: shows the exact text the assistant receives.

### Which assistant
| Choice | What you need | Where the data goes |
|---|---|---|
| **Local assistant on this PC (Qwen)** - default | no key. Downloaded once with **Download**: Qwen3.5 2B (1.2 GB, PCs with 8 GB of RAM) or 4B (2.6 GB, PCs with 16 GB of RAM, recommended if there is enough memory) plus llama.cpp (25-38 MB) | stays on the PC |
| **Claude (Anthropic)** | an API key from console.anthropic.com (paid, pay-as-you-go) | `api.anthropic.com` |
| **Claude Code** | Claude Code installed on the PC and signed in with your own Claude account: uses your subscription, **personal use only** | Anthropic, through Claude Code |
| **OpenAI-compatible service** | address, model and optional key (OpenAI, OpenRouter, or Ollama / LM Studio on the PC) | the configured service |

**Test connection** checks that the assistant answers.

### Extra checks
- If in a question or in **Write support request** you mention a site, a web address or an IP (for example *intranet.company.com won't open*), CorbolIp checks it before calling the assistant (DNS resolution and site response, or ping) and passes it the results.
- With **Claude** or an **OpenAI-compatible service** the assistant can request up to 5 checks per answer by itself: ping, route (traceroute), TCP port, DNS, a site's response, recent network events. They appear in the panel while they run (*» ping 8.8.8.8 → ...*) and *Copy report* lists them at the end of the answer.
- The local assistant and Claude Code do not choose checks by themselves (Claude Code starts without tools). The local assistant is also a small model, and in tests it claimed to have checked things it had not checked.

### Local assistant
- Model and llama.cpp are downloaded to `%LOCALAPPDATA%\CorbolIp\ai`, with SHA-256 verification; an interrupted download resumes where it stopped.
- If **CorbolPad** has already downloaded the local assistant, CorbolIp uses its files without downloading them again (and never deletes them).
- It starts at the first request (the first time it can take up to a minute) and closes by itself after 5 minutes without requests, freeing 2-4 GB of RAM.
- **Use the graphics card (GPU)** (on by default) makes it about 3 times faster even with a laptop's integrated graphics. If llama-server closes suddenly, CorbolIp restarts it on the processor and redoes the answer; if it happens often, uncheck it.
- **Delete downloaded files** frees the space; uninstalling CorbolIp deletes them too.

### Claude Code
For those who already have Claude Code and a Claude subscription: no API key and no pay-as-you-go costs, requests count toward the subscription limits. CorbolIp runs `claude -p` **without tools** (it cannot read files or run commands), without MCP servers and without saving the session, from an empty folder, and passes it only the diagnostics text (anonymized, if the option is on). The model can be Claude Code's default or opus, sonnet or haiku. The subscription is personal: it is not a solution to roll out to colleagues; for them there is the local assistant.

#### Several Claude Code accounts
If you have two subscriptions on two different accounts, the **Account** row below the model chooses which login Claude Code runs with in CorbolIp (since version 1.11.0):
- **Default**: the account you logged in with in Claude Code, the same as in the terminal;
- **Add...**: type a name (e.g. `work`); CorbolIp creates the folder `%USERPROFILE%\.claude-work` and opens Claude Code in a window: log in with the other account and close the window. When you reopen the list the email appears;
- **Log in again...**: reopens Claude Code on the chosen account to log in again or switch user (type `/login`). If the browser signs in with the wrong account, sign out of claude.ai or open the link in a private window.

Each account is a Claude Code configuration folder (`CLAUDE_CONFIG_DIR` variable, set only for CorbolIp's `claude -p`): the folders are shared with the other Corbol apps and each app remembers its own choice. The email of the account in use is shown in the *Account* menu and in the line "Claude Code · email is writing..."; if you are not logged in it says "not logged in". The email is not sent to the assistant.

### Privacy
With **Hide PC name, domain, user, Wi-Fi network, MAC and public IP** (on by default) that data, and IPv6 addresses, are replaced by placeholders such as `[WIFI]` or `[PUBLIC_IP]` before sending; in the answer the real values are put back only on the PC. API keys are saved in `settings.txt` encrypted for the Windows user (DPAPI): copied to another PC they do not work.

## Event log
CorbolIp writes to a file the network events it sees: network drops and recoveries, network changes, IP address, gateway, Wi-Fi network or VPN, weak Wi-Fi signal, PC sleep and resume, public IP changes and, **only with ping on**, router or Internet not answering (two lost pings in a row) and when they come back. It generates no extra traffic.

- The file is `%APPDATA%\CorbolIp\events.log` and keeps the last 30 days; **Event log → Open the log** opens it in Notepad.
- **Event log → Record network events** turns it off or on again.
- Events of the last 24 hours end up in the diagnostics report and in the data for the AI assistant (without the public IP), so you can tell whether the connection had dropped earlier too.
- From 1.9.0 the log also records when the network is **worse than usual** and when it is **back to normal** (see *Network history*).

## Network history
*From version 1.9.0.* It answers questions like *"this morning at 10 Teams kept freezing: what happened?"* or *"has my home network got worse?"*. Open it from **Network history...** in the menu, or by clicking the *network worse than usual* notification.

- **Period**: last 24 hours, today, yesterday, last 7 or 30 days.
- **Graph**: Internet ping (or router ping), Wi-Fi signal and events. Red marks under the ping line are lost pings; event marks are red for drops, orange for *worse than usual*, green for back to normal. Hover over the graph to read the values of that moment.
- **Events**: the list for the period, newest first. Clicking an event marks its time on the graph.
- At the top, a summary per network (ping, lost pings, router, signal, average speed) and the count of drops and worse-than-usual episodes.
- With the AI assistant on: **What happened?** summarizes the period, the **Ask** box answers questions about a precise time, **Write support request** writes the text for support with the history of the problem (since when, on which network, at what time).
- **Copy report** copies the history of the period, with the support request on top if there is one.

### How it learns the usual network
- Every 5 minutes CorbolIp saves the values of the network in use: router and Internet ping, lost pings, Wi-Fi signal, average speed. It only uses what the widget already measures: **no extra traffic**, and opening the window only reads files on the PC.
- Each network has its own usual values, computed over the last 14 days: Wi-Fi is recognized by name, cable by adapter and router. At least 2 hours of data are needed before comparing.
- **Latency is measured only with ping on** (**Ping** menu, off by default). With ping off the history sees Wi-Fi signal, drops and speed, but cannot notice a slow line or lost packets: for the full history ping every 60 seconds is enough, about 200 bytes per minute.

### Notifications
When the network is much worse than usual for 10 minutes (for example Internet ping 185 ms instead of 15, lost pings, Wi-Fi signal collapsed) CorbolIp writes it in the event log and shows a notification next to the clock, at most one every 2 hours per network. A single spike is not enough. When the network is back to normal it is recorded in the log.

### Turning it off
From the **Event log** menu:
- **Learn the usual quality of networks** turns recording off (and the notifications with it);
- **Notify when the network is worse than usual** turns off only the notification: data is still saved and anomalies stay in the log.

The file is `%APPDATA%\CorbolIp\quality.log` and keeps the last 30 days.

## Network devices
*From version 1.16.0.* **Network devices...** in the menu opens the list of devices connected to the PC's local network: other PCs, printers, NAS, phones, TVs, smart plugs. The scan starts when the window opens and takes a few seconds; the list fills in as devices answer. **Scan** runs it again, **Stop** stops it.

| Column | What it shows |
|---|---|
| **Name** | the name you gave it (see below), otherwise the device's network name (from the router's DNS or NetBIOS) |
| **IP** | the address on the local network |
| **Type** | what it probably is, with an icon: router, this PC, Windows PC, computer or server, printer, NAS, phone or tablet, TV and media, smart home, camera, VoIP phone, game console, virtual machine, network device, device with a web page |
| **Manufacturer** | the brand, from the first characters of the MAC (a built-in table of the most common brands: empty if it is not there); *random MAC* for phones and PCs that use a random address for privacy on Wi-Fi |
| **MAC** | the physical address |
| **Reply** | the ping reply time; *no ping* if the device does not answer (firewall) and was found another way |
| **Services** | what it offers, among a few fixed ports: *shares* (Windows shared folders), *Remote Desktop*, *SSH*, *web*, *printing* |

The router and this PC are in bold. Click a header to sort by that column; hover over a row to read the full name, where it comes from and when the device was first seen.

### Right-click
- **Open shared folders**: opens `\\PCNAME` in File Explorer (also with double-click or Enter);
- **Remote Desktop**, **Open the web page** (for example the setup page of a printer or the router), **Continuous ping** (in a command prompt window);
- **Open in CorbolFile**: the shared folders in the CorbolFile file manager, if it is installed;
- **Name it...**: your own name, for example *Office printer* or *Anna's phone*; empty brings back the network name;
- **Forget this device**: it will show as new at the next scan;
- **Copy IP** (also Ctrl+C), **Copy MAC**, **Copy name**, **Copy row**.

**Copy all** copies the list as a table (tab-separated columns): paste it as it is into Excel or CorbolCalc.

### New devices
CorbolIp remembers the devices of each network: the network is recognized by its router, a device by its MAC (if its IP address changes it is still the same device). The first scan of a network only stores them; from the second one, devices **never seen before are highlighted in yellow** and recorded in the Network history. Phones that often change their random MAC may show as new more than once.

With **Tell me about new devices** (top right, off by default), while CorbolIp is open it runs a light scan every 15 minutes (without checking services) and shows a notification when a new device appears; clicking it opens the window.

### With the AI assistant
When the assistant is on, **Ask the assistant...** appears: it opens a window with the current list, the **Who is on the network?** button (groups the devices, points out new or unknown ones and how to find out what they are) and the box for questions, for example *what is the .5 device?*. With anonymization on, MAC addresses, the PC name and the names you gave become placeholders; *What is sent* shows the exact text.

### Good to know
- The scan only tries the network of the PC's adapter (at most 254 addresses: larger networks are narrowed to the ones around the PC), never VPN or other networks.
- **In a company domain or with the VPN on** the scan does not start by itself: the window says so and waits for you to press *Scan*. On an office network ask IT first: these activities are often monitored. The new-device notification does not run there either.
- What it does: a ping to each address, reading the Windows ARP table, a name request (DNS and NetBIOS) and a connection attempt to 7 ports per device (445, 3389, 22, 80, 443, 9100, 631). Nothing leaves the local network and no online service is used.
- The type is a guess: a device that answers nothing stays *Unknown*.
- The file of known devices is `%APPDATA%\CorbolIp\devices.txt`; a device not seen for a year is forgotten (unless you gave it a name).

## The taskbar
If you pinned CorbolIp from the Start menu, right-clicking its icon shows (only while it is running):
- **Bring to front**: brings the widget above the windows until you click elsewhere
- **Always on top (on/off)**
- **Exit CorbolIp**

If the items are not there, CorbolIp is not running. Clicking the icon starts it or, if it is already running, brings the widget to the front.

## Where the settings are
`%APPDATA%\CorbolIp\settings.txt`. Deleting the file makes CorbolIp start again with the default settings.

## Memory (all Corbol apps)
*Since 1.18.1.* In the assistant settings the box **Remember the answers and reuse them without asking the AI again** turns the memory on or off. There is one switch for all the apps and services, and it is on at first.

For now only **CorbolPrompt**'s Lisp tab uses it, with `(know "question")`: CorbolIp neither saves nor reuses answers. The answers stay on this PC, in readable files (`%LOCALAPPDATA%\Corbol\brain`); recognized passwords and keys are not saved. Turning it off deletes nothing. See [the memory](https://github.com/corbolma/CorbolPrompt/wiki/Lisp-guide#the-memory) in CorbolPrompt's wiki.
