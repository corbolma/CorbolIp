# Enterprise deployment

CorbolIp installs **per user**, without administrator rights. It must therefore run in the user's context (logon script, Intune "User context", etc.), not as SYSTEM.

## Commands
| Operation | Command | Exit code |
|---|---|---|
| Silent install / update | `CorbolIp-Setup-X.Y.Z.exe /silent` | 0 = ok, 3 = skipped (a newer version is installed), 2 = error |
| Force a downgrade | `CorbolIp-Setup-X.Y.Z.exe /silent /force` | 0 = ok |
| Silent uninstall | `"%LOCALAPPDATA%\Programs\CorbolIp\Uninstall.exe" /uninstall /silent` | 0 = ok |

In silent mode:
- start with Windows is turned on at first install and kept as it is on updates;
- CorbolIp is started at the end;
- no desktop shortcut is created, but on updates an existing one is kept;
- if **AppIP** (the former name, up to 1.7.2) is installed, it is replaced by CorbolIp, keeping data and choices: see [[Installation|Installation#moving-from-appip-to-corbolip]].

## What is written
| Item | Path |
|---|---|
| Program | `%LOCALAPPDATA%\Programs\CorbolIp\CorbolIp.exe`, `Uninstall.exe` |
| Start menu | `%APPDATA%\Microsoft\Windows\Start Menu\Programs\CorbolIp.lnk` (AppUserModelID `AppIP.Widget`, kept from the former name) |
| Startup | `HKCU\Software\Microsoft\Windows\CurrentVersion\Run\CorbolIp` |
| Installed apps | `HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\CorbolIp` |
| Settings | `%APPDATA%\CorbolIp\settings.txt` |

## Language
CorbolIp and the installer follow the Windows language (Italian, English or another included language; otherwise English). To force a language write `lang=it` or `lang=en` in `%APPDATA%\CorbolIp\settings.txt` before installing: both the installer and the app use it. See [[Languages and translations|Languages-and-translations]].

## Detecting the installed version
```powershell
(Get-Item "$env:LOCALAPPDATA\Programs\CorbolIp\CorbolIp.exe").VersionInfo.FileVersion
# or
(Get-ItemProperty HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\CorbolIp).DisplayVersion
```

## Network
- Public IP: HTTPS to `api.ipify.org`, `icanhazip.com`, `checkip.amazonaws.com` (every 5 minutes and on every network change)
- Ping (only if turned on by the user): ICMP to the gateway, `1.1.1.1`, `8.8.8.8`
- Public IPv6 (only with *Details to show → IPv6*): HTTPS to `api6.ipify.org`, `ipv6.icanhazip.com`
- Updates (only on request or with the automatic check on): HTTPS to `api.github.com`; the installer download comes from `github.com` / `objects.githubusercontent.com`
- Speed test (only when the user presses *Start*): HTTPS to `speed.cloudflare.com` (or the configured server) and ICMP to the same host; downloads and uploads a few hundred MB on a fast line
- Network diagnostics (only when the user opens the window): ICMP to the gateway, `1.1.1.1`, `8.8.8.8`; one DNS query with a random name `corbolip-xxxxxxxxxx.msftconnecttest.com` and one for `www.msftconnecttest.com`; HTTP to `www.msftconnecttest.com/connecttest.txt` (the same NCSI check Windows does) and HTTPS to `www.cloudflare.com/cdn-cgi/trace`. Web requests use the system proxy
- AI assistant (off by default): the local assistant downloads the model once from `huggingface.co` and llama.cpp from `github.com` / `objects.githubusercontent.com` (only when the user presses *Download*), then works offline with `llama-server.exe` listening only on `127.0.0.1`; with Claude or an OpenAI-compatible service, HTTPS to `api.anthropic.com` or the configured address, only when the user presses *Explain*, *What happened?*, *Write support request* or *Ask*. Settings in `settings.txt`: `ai.enabled=0|1`, `ai.provider=local|claude|claudecode|openai`, `ai.local.model=qwen3.5-2b|qwen3.5-4b`, `ai.local.variant=auto|cpu|vulkan` (auto = GPU with processor fallback), `ai.anon=0|1`, `ai.openai.url=<url>`, `ai.openai.model=<name>` (API keys are encrypted per user and must be entered from the interface). With Claude or an OpenAI-compatible service the assistant can request up to 5 checks per answer (ICMP, traceroute, TCP connection, DNS, HTTP/HTTPS request to hosts chosen by the model or mentioned by the user)
- Event log: no connection; file `%APPDATA%\CorbolIp\events.log` (last 30 days), turned off with `events=0` in `settings.txt`
- Quality history (from 1.9.0): no connection, it uses the values the widget already measures (ping only if the user turned it on); file `%APPDATA%\CorbolIp\quality.log` (one line every 5 minutes, last 30 days). Turned off with `quality=0`; `qualityalert=0` turns off only the *network worse than usual* notification

To manage updates centrally leave the automatic check off (the default) and deploy new versions with `/silent`. Options can be preset in `%APPDATA%\CorbolIp\settings.txt`: `ipv6=0|1`, `mac=0|1`, `dhcp=0|1`, `wifiinfo=0|1`, `updates=0|1`, `speedtest=<url>` (speed test server: a company server compatible with the Cloudflare API or the URL of a file to download; empty = Cloudflare).

## Pinning the icon to the taskbar for everyone
This can be done with a taskbar layout file (group policy / Intune), using the Start menu shortcut shown above.
