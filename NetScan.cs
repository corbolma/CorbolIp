// NetScan: trova i dispositivi della rete locale (finestra "Dispositivi in rete", vedi NetScanForm.cs).
//
// Come funziona, solo sulla subnet della scheda di rete del PC (mai reti esterne, mai le schede VPN):
//  1. ping in parallelo a tutti gli indirizzi (al massimo 64 alla volta, 500 ms di attesa);
//  2. tabella ARP di Windows: chi ha un MAC ma non risponde al ping (firewall) viene confermato con SendARP;
//  3. per ogni dispositivo: produttore dal MAC (tabella interna, niente servizi online), nome dal DNS inverso
//     o da NetBIOS, e poche porte fisse per capire che cos'è (condivisioni, Desktop remoto, pagina web, stampante, SSH).
// Le reti più grandi di /24 sono ristrette ai 254 indirizzi attorno al PC: niente scansioni da 65.000 indirizzi.
// Compatibile con il compilatore csc di .NET Framework 4.x (C# 5).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace CorbolIp
{
    enum DeviceKind { Unknown, ThisPc, Router, WindowsPc, Server, Printer, Nas, Phone, Media, Iot, Camera, Voip, Console, Virtual, Network, Web }

    enum ScanStage { Ping, Arp, Details, Done }

    // Una rete da scansionare: la subnet IPv4 di una scheda attiva.
    class ScanNet
    {
        public string Adapter = "";
        public int IfIndex;
        public IPAddress Local, Mask, Gateway;
        public PhysicalAddress LocalMac;
        public int Prefix;
        public uint First, Last;    // primo e ultimo indirizzo da provare (valori numerici, vedi NetScan.ToUint)
        public bool Trimmed;        // rete più grande di /24, ristretta ai 254 indirizzi attorno al PC
        public int Count { get { return Last >= First ? (int)(Last - First + 1) : 0; } }
        public string RangeText { get { return NetScan.FromUint(First) + " - " + NetScan.FromUint(Last); } }
    }

    class ScanDevice
    {
        public IPAddress Ip;
        public string Mac = "";         // "AA:BB:CC:DD:EE:FF" oppure vuoto
        public string Name = "";
        public string NameFrom = "";    // "dns", "netbios", "pc"
        public string Vendor = "", Hint = "";
        public bool RandomMac;          // MAC "locale": telefoni e PC con l'indirizzo casuale per la privacy
        public int Rtt = -1;            // ms; -1 = non risponde al ping (trovato con ARP)
        public bool Self, Router;
        public List<int> Ports = new List<int>();
        public DeviceKind Kind;
        public bool HasPort(int p) { lock (Ports) return Ports.Contains(p); }
    }

    static class NetScan
    {
        public static readonly int[] ProbePorts = { 445, 3389, 22, 80, 443, 9100, 631 };
        public const int MaxParallel = 64, PingTimeout = 500, PortTimeout = 400, DnsTimeout = 1500, NetbiosTimeout = 700;

        // ===================== logica pura (provata da tests\NetScanTests.cs) =====================

        // IPv4 come numero (192.168.1.10 -> 0xC0A8010A), per contare e confrontare gli indirizzi
        public static uint ToUint(IPAddress a)
        {
            var b = a.GetAddressBytes();
            if (b.Length != 4) throw new ArgumentException("IPv4");
            return ((uint)b[0] << 24) | ((uint)b[1] << 16) | ((uint)b[2] << 8) | b[3];
        }

        public static IPAddress FromUint(uint v)
        {
            return new IPAddress(new[] { (byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v });
        }

        // 255.255.255.0 -> 24; -1 se la maschera non è valida (bit non contigui)
        public static int PrefixFromMask(IPAddress mask)
        {
            if (mask == null || mask.AddressFamily != AddressFamily.InterNetwork) return -1;
            uint m = ToUint(mask);
            int n = 0;
            while (n < 32 && (m & (0x80000000u >> n)) != 0) n++;
            uint expect = n == 0 ? 0u : 0xFFFFFFFFu << (32 - n);
            return m == expect ? n : -1;
        }

        // Indirizzi da provare per un PC con IP "ip" e prefisso "prefix": tutti gli host della subnet,
        // oppure, se la rete è più grande di /24, solo il /24 che contiene il PC. Falso se non c'è niente da provare (/31, /32).
        public static bool Range(uint ip, int prefix, out uint first, out uint last, out bool trimmed)
        {
            first = last = 0;
            trimmed = false;
            if (prefix < 0 || prefix > 30) return false;
            if (prefix < 24) { prefix = 24; trimmed = true; }
            uint mask = 0xFFFFFFFFu << (32 - prefix);
            uint net = ip & mask, bcast = net | ~mask;
            first = net + 1;
            last = bcast - 1;
            return last >= first;
        }

        // "aa-bb-cc-dd-ee-ff", "AABBCCDDEEFF", "aa:bb:..." -> "AA:BB:CC:DD:EE:FF";
        // vuoto se non è un MAC di un dispositivo (tutti zeri, broadcast, multicast)
        public static string NormalizeMac(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var hex = new StringBuilder();
            foreach (char c in s)
            {
                if (Uri.IsHexDigit(c)) hex.Append(char.ToUpperInvariant(c));
                else if (c != ':' && c != '-' && c != '.' && c != ' ') return "";
            }
            if (hex.Length != 12) return "";
            string h = hex.ToString();
            if (h == "000000000000" || h == "FFFFFFFFFFFF") return "";
            if ((Convert.ToInt32(h.Substring(0, 2), 16) & 1) != 0) return ""; // multicast
            var sb = new StringBuilder();
            for (int i = 0; i < 12; i += 2) { if (i > 0) sb.Append(':'); sb.Append(h, i, 2); }
            return sb.ToString();
        }

        public static string MacFromBytes(byte[] b, int len)
        {
            if (b == null || len < 6) return "";
            return NormalizeMac(BitConverter.ToString(b, 0, 6));
        }

        // MAC "amministrato localmente" (secondo bit del primo byte): Android, iPhone e Windows lo usano
        // come indirizzo casuale per la privacy sul Wi-Fi. Le macchine virtuali QEMU (52:54:00) hanno un produttore e restano fuori.
        public static bool IsRandomMac(string mac)
        {
            mac = NormalizeMac(mac);
            if (mac.Length == 0) return false;
            string hint;
            if (Vendor(mac, out hint).Length > 0) return false;
            return (Convert.ToInt32(mac.Substring(0, 2), 16) & 2) != 0;
        }

        // Produttore dai primi 3 byte del MAC (OUI). Tabella ridotta alle marche più comuni in casa e in ufficio:
        // un prefisso sconosciuto lascia il produttore vuoto. "hint" dice che tipo di dispositivo fa di solito quella marca.
        // Formato di ogni riga: "Produttore|suggerimento|OUI OUI ...".
        static readonly string[] VendorRows =
        {
            "Raspberry Pi||B827EB DCA632 E45F01 D83ADD 28CDC1 2CCF67",
            "VMware|vm|005056 000C29 000569",
            "VirtualBox|vm|080027",
            "Hyper-V|vm|00155D",
            "QEMU/KVM|vm|525400",
            "Synology|nas|001132",
            "QNAP|nas|245EBE 00089B",
            "Western Digital|nas|0090A9 0014EE",
            "Ubiquiti|net|24A43C 44D9E7 687251 788A20 802AA8 F09FC2 FCECDA 7483C2 E063DA 18E829",
            "AVM (FRITZ!Box)|net|00040E 246511 3CA62F 2C91AB C80E14 3810D5 7CFF4D 444E6D E0286D 0896D7 989BCB",
            "TP-Link|net|50C7BF 14CC20 C04A00 F4F26D 98DAC4 60E327 EC086B A0F3C1 30B5C2 B0BE76 AC84C6 54AF97",
            "Netgear|net|00146C 001E2A 204E7F A040A0 C03F0E 9C3DCF 28C68E E091F5",
            "ASUS||001A92 2C56DC 04D4C4 AC220B 107B44 60456C F07959 50465D",
            "D-Link|net|00055D 001B11 1C7EE5 28107B B8A386 C4A81D 00265A",
            "Zyxel|net|001349 00A0C5 5CF4AB B8ECA3",
            "MikroTik|net|4C5E0C 64D154 6C3B6B B869F4 CC2DE0 D4CA6D E48D8C 488F5A",
            "Cisco|net|001B54 001AA1 00000C 004096 58971E F4CFE2",
            "Aruba|net|000B86 24DEC6 94B40F 9C1C12",
            "Fortinet|net|00090F 906CAC 704CA5 E81CBA",
            "Huawei||00E0FC 001882 4846FB 286ED4 ACE215 70723C",
            "Apple|phone|000393 001B63 3C0754 28CFE9 F01898 ACBC32 8C8590 A483E7 F40F24 002500 7CD1C3 88665A",
            "Samsung|phone|001632 5C0A5B 8C7712 0012FB 78471D F025B7 BC72B1",
            "Xiaomi|phone|286C07 640980 34CE00 50642B 7811DC 7C49EB F8A45F",
            "Google|media|F4F5D8 546009 3C5AB4 F88FCA 001A11 D86C63 1CF29A 00F620",
            "Amazon|media|74C246 F0272D 44650D 6837E9 FC65DE 0C47C9 84D6D0 40B4CD",
            "Sonos|media|000E58 5CAAFD 949F3E 48A6B8 B8E937",
            "Roku|media|B0A737 DC3A5E CC6DA0",
            "LG|media|001C62 10683F A823FE 64BC0C CC2D8C 4CBCE9",
            "Sony|media|00041F 001315 F8461C 709E29 FC0FE6 00D9D1 280DFC",
            "Nintendo|console|0009BF 001F32 98B6E9 7CBB8A",
            "Microsoft||7C1E52 281878 6045BD 985FD3",
            "Espressif (IoT)|iot|240AC4 30AEA4 84CCA8 A4CF12 246F28 3C71BF 8CAAB5 ECFABC CC50E3 5CCF7F 18FE34 600194",
            "Philips Hue|iot|001788 ECB5FA",
            "Hikvision|camera|4419B6 C056E3 4CBD8F BCAD28",
            "Dahua|camera|9002A9 3CEF8C E0508B",
            "HP||001B78 3CD92B 9C8E99 00215A 101F74 A0D3C1 705A0F 3863BB 0017A4",
            "Brother|printer|008077 001BA9 30055C 3C2AF4",
            "Canon|printer|001E8F 000085 180CAC F48139",
            "Epson|printer|0026AB 64EB8C 000048 44D244 A4EE57 381A52 E0BB9E",
            "Xerox|printer|0000AA",
            "Kyocera|printer|00C0EE",
            "Lexmark|printer|000400 0021B7",
            "Ricoh|printer|002673 000074",
            "Dell||001422 180373 F8B156 B8CA3A D4BED9 001E4F 14FEB5 3417EB 1866DA",
            "Lenovo||54EE75 8C1645 98FA9B 507B9D",
            "Intel||001B21 001E67 3CA9F4 A44E31 7C5CF8 3413E8 F81654 00216A A0A8CD",
            "Realtek||00E04C",
            "Polycom|voip|0004F2 64167F",
            "Yealink|voip|805EC0 001565",
            "Grandstream|voip|000B82",
            "Snom|voip|000413",
        };

        static Dictionary<string, string[]> vendors;

        public static string Vendor(string mac, out string hint)
        {
            hint = "";
            mac = NormalizeMac(mac);
            if (mac.Length == 0) return "";
            if (vendors == null)
            {
                var d = new Dictionary<string, string[]>();
                foreach (var row in VendorRows)
                {
                    var p = row.Split('|');
                    foreach (var oui in p[2].Split(' '))
                        if (oui.Length == 6) d[oui] = new[] { p[0], p[1] };
                }
                vendors = d;
            }
            string[] v;
            if (!vendors.TryGetValue(mac.Substring(0, 8).Replace(":", ""), out v)) return "";
            hint = v[1];
            return v[0];
        }

        // Che cos'è, dai dati raccolti. L'ordine conta: prima ciò che è sicuro (questo PC, il router),
        // poi le porte, poi il produttore, infine il MAC casuale.
        public static DeviceKind Classify(ScanDevice d)
        {
            if (d.Self) return DeviceKind.ThisPc;
            if (d.Router) return DeviceKind.Router;
            string h = d.Hint ?? "";
            if (h.Length == 0) h = NameHint(d.Name);
            if (h == "vm") return DeviceKind.Virtual;
            if (d.HasPort(9100) || d.HasPort(631) || h == "printer") return DeviceKind.Printer;
            if (h == "nas") return DeviceKind.Nas;
            if (h == "camera") return DeviceKind.Camera;
            if (h == "voip") return DeviceKind.Voip;
            if (h == "console") return DeviceKind.Console;
            if (d.HasPort(3389)) return DeviceKind.WindowsPc;
            if (d.HasPort(445)) return d.HasPort(22) ? DeviceKind.Server : DeviceKind.WindowsPc;
            if (d.HasPort(22)) return DeviceKind.Server;
            if (h == "media") return DeviceKind.Media;
            if (h == "iot") return DeviceKind.Iot;
            if (h == "net") return DeviceKind.Network;
            if (h == "phone" || d.RandomMac) return DeviceKind.Phone;
            if (d.HasPort(80) || d.HasPort(443)) return DeviceKind.Web;
            return DeviceKind.Unknown;
        }

        // Suggerimento dal nome, quando il produttore non basta (MAC sconosciuto o casuale): molti dispositivi
        // si annunciano con nomi riconoscibili ("Google-Home-Mini", "LGwebOSTV", "moto-g34-5G", "EPSON1A2B3C").
        static readonly string[][] NameHints =
        {
            new[] { "printer", "epson", "brother", "canon", "kyocera", "lexmark", "ricoh", "xerox", "printer", "stampante", "laserjet", "officejet", "deskjet" },
            new[] { "nas", "synology", "diskstation", "qnap", "mycloud", "readynas" },
            new[] { "media", "google-home", "googlehome", "chromecast", "nest", "webos", "smarttv", "bravia", "sonos", "roku", "firetv", "fire-tv", "echo", "alexa", "appletv", "apple-tv", "-tv", "tv-" },
            new[] { "console", "playstation", "ps4", "ps5", "xbox", "nintendo" }, // non "switch": è anche un apparato di rete
            new[] { "camera", "ipcam", "camera", "hikvision", "dahua", "reolink" },
            new[] { "iot", "shelly", "tasmota", "esp_", "esp-", "esp32", "esp8266", "tuya", "sonoff", "hue", "meross", "tapo-p", "smartplug" },
            new[] { "phone", "iphone", "ipad", "android", "galaxy", "pixel", "moto-", "moto_", "xiaomi", "redmi", "poco", "oneplus", "oppo", "huawei-", "honor" },
        };

        public static string NameHint(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            string n = ShortName(name).ToLowerInvariant();
            foreach (var row in NameHints)
                for (int i = 1; i < row.Length; i++)
                    if (n.Contains(row[i])) return row[0];
            return "";
        }

        public static string KindText(DeviceKind k)
        {
            switch (k)
            {
                case DeviceKind.ThisPc: return L.T("Questo PC", "This PC");
                case DeviceKind.Router: return L.T("Router", "Router");
                case DeviceKind.WindowsPc: return L.T("PC Windows", "Windows PC");
                case DeviceKind.Server: return L.T("Computer o server", "Computer or server");
                case DeviceKind.Printer: return L.T("Stampante", "Printer");
                case DeviceKind.Nas: return L.T("NAS", "NAS");
                case DeviceKind.Phone: return L.T("Telefono o tablet", "Phone or tablet");
                case DeviceKind.Media: return L.T("TV, multimedia", "TV, media");
                case DeviceKind.Iot: return L.T("Domotica", "Smart home");
                case DeviceKind.Camera: return L.T("Telecamera", "Camera");
                case DeviceKind.Voip: return L.T("Telefono VoIP", "VoIP phone");
                case DeviceKind.Console: return L.T("Console di gioco", "Game console");
                case DeviceKind.Virtual: return L.T("Macchina virtuale", "Virtual machine");
                case DeviceKind.Network: return L.T("Apparato di rete", "Network device");
                case DeviceKind.Web: return L.T("Dispositivo con pagina web", "Device with a web page");
                default: return L.T("Sconosciuto", "Unknown");
            }
        }

        public static string PortText(int p)
        {
            switch (p)
            {
                case 445: return L.T("condivisioni", "shares");
                case 3389: return L.T("Desktop remoto", "Remote Desktop");
                case 22: return "SSH";
                case 80: case 443: return "web";
                case 9100: case 631: return L.T("stampa", "printing");
                default: return p.ToString();
            }
        }

        // Richiesta NetBIOS "node status" (NBSTAT) per il nome "*": la risposta elenca i nomi del PC.
        public static byte[] NbstatRequest(ushort id)
        {
            var b = new List<byte> { (byte)(id >> 8), (byte)id, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0x20 };
            // "*" seguito da 15 zeri, codificato a metà byte ('A' + nibble)
            for (int i = 0; i < 16; i++)
            {
                byte c = i == 0 ? (byte)'*' : (byte)0;
                b.Add((byte)('A' + (c >> 4)));
                b.Add((byte)('A' + (c & 15)));
            }
            b.AddRange(new byte[] { 0, 0, 0x21, 0, 1 });
            return b.ToArray();
        }

        // Nome del computer dalla risposta NBSTAT: il primo nome unico (non di gruppo) con suffisso 0x00.
        public static string ParseNbstat(byte[] r, int len)
        {
            try
            {
                if (r == null || len < 12) return "";
                int o = 12;
                // nome della domanda ripetuto: etichette fino allo zero, oppure un puntatore di 2 byte
                while (o < len)
                {
                    int l = r[o];
                    if ((l & 0xC0) == 0xC0) { o += 2; break; }
                    o++;
                    if (l == 0) break;
                    o += l;
                }
                if (o + 10 > len) return "";
                int type = (r[o] << 8) | r[o + 1];
                if (type != 0x21) return "";
                o += 10; // tipo, classe, TTL, lunghezza dei dati
                if (o >= len) return "";
                int n = r[o++];
                for (int i = 0; i < n && o + 18 <= len; i++, o += 18)
                {
                    int suffix = r[o + 15];
                    int flags = (r[o + 16] << 8) | r[o + 17];
                    if (suffix != 0 || (flags & 0x8000) != 0) continue;
                    string name = Encoding.ASCII.GetString(r, o, 15).TrimEnd(' ', '\0');
                    if (name.Length > 0) return name;
                }
            }
            catch { }
            return "";
        }

        // Nome corto per l'elenco: "nas.fritz.box" -> "nas"; gli indirizzi restano interi
        public static string ShortName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            IPAddress ip;
            if (IPAddress.TryParse(name, out ip)) return name;
            int dot = name.IndexOf('.');
            return dot > 0 ? name.Substring(0, dot) : name;
        }

        // ===================== rete =====================

        static bool ContainsAny(string s, string[] words)
        {
            s = s.ToLowerInvariant();
            foreach (var w in words) if (s.Contains(w)) return true;
            return false;
        }

        // C'è una VPN attiva? Insieme al dominio serve all'avviso "chiedi all'IT prima di scansionare".
        public static bool VpnActive()
        {
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                    if (ni.OperationalStatus == OperationalStatus.Up &&
                        (ni.NetworkInterfaceType == NetworkInterfaceType.Ppp || ContainsAny(ni.Name + " " + ni.Description, WidgetForm.VpnWords)))
                        return true;
            }
            catch { }
            return false;
        }

        public static string Domain()
        {
            try { return IPGlobalProperties.GetIPGlobalProperties().DomainName ?? ""; }
            catch { return ""; }
        }

        // Le reti che si possono scansionare: schede attive, niente VPN, tunnel e schede virtuali; prima quelle con il gateway.
        public static List<ScanNet> Networks()
        {
            var res = new List<ScanNet>();
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    var t = ni.NetworkInterfaceType;
                    if (t == NetworkInterfaceType.Loopback || t == NetworkInterfaceType.Tunnel || t == NetworkInterfaceType.Ppp) continue;
                    string text = ni.Name + " " + ni.Description;
                    if (ContainsAny(text, WidgetForm.VpnWords) || ContainsAny(text, WidgetForm.VirtualWords)) continue;
                    var props = ni.GetIPProperties();
                    int index = 0;
                    try { var v4 = props.GetIPv4Properties(); if (v4 != null) index = v4.Index; } catch { }
                    var gw = props.GatewayAddresses.Select(g => g.Address)
                        .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork && !a.Equals(IPAddress.Any));
                    foreach (var u in props.UnicastAddresses)
                    {
                        if (u.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                        var bytes = u.Address.GetAddressBytes();
                        if (bytes[0] == 169 && bytes[1] == 254) continue; // APIPA: niente DHCP, niente rete vera
                        int prefix = PrefixFromMask(u.IPv4Mask);
                        uint first, last;
                        bool trimmed;
                        if (!Range(ToUint(u.Address), prefix, out first, out last, out trimmed)) continue;
                        res.Add(new ScanNet
                        {
                            Adapter = ni.Name, IfIndex = index, Local = u.Address, Mask = u.IPv4Mask, Gateway = gw,
                            LocalMac = ni.GetPhysicalAddress(), Prefix = prefix, First = first, Last = last, Trimmed = trimmed
                        });
                    }
                }
            }
            catch { }
            return res.OrderBy(n => n.Gateway != null ? 0 : 1).ToList();
        }

        [DllImport("iphlpapi.dll")] static extern int GetIpNetTable(IntPtr table, ref int size, bool sort);
        [DllImport("iphlpapi.dll")] static extern int SendARP(uint dest, uint src, byte[] mac, ref uint len);

        static uint NetOrder(IPAddress a) { return BitConverter.ToUInt32(a.GetAddressBytes(), 0); }

        // Tabella ARP di Windows per una scheda: IP -> MAC (solo voci valide)
        public static Dictionary<uint, string> ArpTable(int ifIndex)
        {
            var res = new Dictionary<uint, string>();
            int size = 0;
            GetIpNetTable(IntPtr.Zero, ref size, false);
            if (size <= 0) return res;
            IntPtr buf = Marshal.AllocHGlobal(size);
            try
            {
                if (GetIpNetTable(buf, ref size, false) != 0) return res;
                int n = Marshal.ReadInt32(buf);
                var mac = new byte[8];
                for (int i = 0; i < n; i++)
                {
                    IntPtr row = buf + 4 + i * 24; // MIB_IPNETROW: indice, lunghezza MAC, MAC[8], indirizzo, tipo
                    int index = Marshal.ReadInt32(row);
                    int macLen = Marshal.ReadInt32(row, 4);
                    Marshal.Copy(row + 8, mac, 0, 8);
                    uint addr = (uint)Marshal.ReadInt32(row, 16);
                    int type = Marshal.ReadInt32(row, 20);
                    if (type == 2 || (ifIndex != 0 && index != ifIndex)) continue; // 2 = non valida
                    string m = MacFromBytes(mac, macLen);
                    if (m.Length == 0) continue;
                    var b = BitConverter.GetBytes(addr);
                    res[ToUint(new IPAddress(b))] = m;
                }
            }
            finally { Marshal.FreeHGlobal(buf); }
            return res;
        }

        // Chiede il MAC di un indirizzo con una richiesta ARP vera (risponde anche chi blocca il ping)
        static string Arp(IPAddress ip, IPAddress src)
        {
            try
            {
                var mac = new byte[8];
                uint len = 8;
                if (SendARP(NetOrder(ip), src != null ? NetOrder(src) : 0, mac, ref len) != 0) return "";
                return MacFromBytes(mac, (int)len);
            }
            catch { return ""; }
        }

        // Esegue "work" su ogni elemento con al massimo "parallel" thread; si ferma se cancelled() diventa vero
        static void ForEachParallel<T>(IList<T> items, int parallel, Func<bool> cancelled, Action<T> work, Action done)
        {
            if (items.Count == 0) return;
            int next = -1;
            int n = Math.Min(parallel, items.Count);
            var threads = new List<Thread>();
            for (int t = 0; t < n; t++)
            {
                var th = new Thread(() =>
                {
                    int i;
                    while ((i = Interlocked.Increment(ref next)) < items.Count)
                    {
                        if (cancelled()) return;
                        try { work(items[i]); } catch { }
                        if (done != null) done();
                    }
                }, 256 * 1024) { IsBackground = true, Name = "NetScan" };
                th.Start();
                threads.Add(th);
            }
            foreach (var th in threads) th.Join();
        }

        static string ReverseDns(IPAddress ip)
        {
            try
            {
                var ar = Dns.BeginGetHostEntry(ip, null, null);
                if (!ar.AsyncWaitHandle.WaitOne(DnsTimeout)) return "";
                var e = Dns.EndGetHostEntry(ar);
                string n = e.HostName ?? "";
                return n == ip.ToString() ? "" : n;
            }
            catch { return ""; }
        }

        static string Netbios(IPAddress ip)
        {
            try
            {
                using (var u = new UdpClient())
                {
                    u.Client.ReceiveTimeout = NetbiosTimeout;
                    var req = NbstatRequest((ushort)Environment.TickCount);
                    u.Send(req, req.Length, new IPEndPoint(ip, 137));
                    var from = new IPEndPoint(IPAddress.Any, 0);
                    var r = u.Receive(ref from);
                    return ParseNbstat(r, r.Length);
                }
            }
            catch { return ""; }
        }

        // Prova tutte le porte insieme; aperte = quelle che accettano la connessione entro PortTimeout
        static List<int> OpenPorts(IPAddress ip, Func<bool> cancelled)
        {
            var open = new List<int>();
            var tries = new List<KeyValuePair<int, Socket>>();
            var results = new List<IAsyncResult>();
            foreach (int p in ProbePorts)
            {
                try
                {
                    var s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    results.Add(s.BeginConnect(new IPEndPoint(ip, p), null, null));
                    tries.Add(new KeyValuePair<int, Socket>(p, s));
                }
                catch { }
            }
            var until = DateTime.UtcNow.AddMilliseconds(PortTimeout);
            for (int i = 0; i < tries.Count; i++)
            {
                int left = Math.Max(0, (int)(until - DateTime.UtcNow).TotalMilliseconds);
                try
                {
                    if (!cancelled() && results[i].AsyncWaitHandle.WaitOne(left))
                    {
                        tries[i].Value.EndConnect(results[i]);
                        if (tries[i].Value.Connected) open.Add(tries[i].Key);
                    }
                }
                catch { }
            }
            foreach (var t in tries) { try { t.Value.Close(); } catch { } }
            return open;
        }

        // Scansione completa di una rete. "changed" riceve ogni dispositivo trovato o aggiornato (da thread diversi),
        // "progress" la fase e quanti passi sono fatti su quanti. Restituisce i dispositivi ordinati per indirizzo.
        // light: scansione leggera per l'avviso dei dispositivi nuovi (niente NetBIOS e niente porte)
        public static List<ScanDevice> Scan(ScanNet net, Action<ScanDevice> changed, Action<ScanStage, int, int> progress, Func<bool> cancelled, bool light = false)
        {
            if (changed == null) changed = d => { };
            if (progress == null) progress = (s, a, b) => { };
            if (cancelled == null) cancelled = () => false;
            var found = new Dictionary<uint, ScanDevice>();
            uint self = ToUint(net.Local);
            uint gw = net.Gateway != null ? ToUint(net.Gateway) : 0;

            // questo PC
            var me = new ScanDevice { Ip = net.Local, Self = true, Rtt = 0, Name = Environment.MachineName, NameFrom = "pc" };
            if (net.LocalMac != null) me.Mac = NormalizeMac(net.LocalMac.ToString());
            found[self] = me;
            changed(me);

            // 1. ping
            var targets = new List<uint>();
            for (uint a = net.First; a <= net.Last; a++) if (a != self) targets.Add(a); // Last < 255.255.255.255: il contatore non può ripartire da zero
            int done = 0, total = targets.Count;
            progress(ScanStage.Ping, 0, total);
            ForEachParallel(targets, MaxParallel, cancelled, a =>
            {
                using (var p = new Ping())
                {
                    var r = p.Send(FromUint(a), PingTimeout);
                    if (r.Status != IPStatus.Success) return;
                    var d = new ScanDevice { Ip = FromUint(a), Rtt = (int)r.RoundtripTime, Router = a == gw };
                    lock (found) found[a] = d;
                    changed(d);
                }
            }, () => progress(ScanStage.Ping, Interlocked.Increment(ref done), total));
            if (cancelled()) { progress(ScanStage.Done, 0, 0); return Sorted(found); }

            // 2. tabella ARP: MAC di chi ha risposto, e chi non risponde al ping ma c'è (confermato con SendARP)
            progress(ScanStage.Arp, 0, 1);
            Dictionary<uint, string> arp;
            try { arp = ArpTable(net.IfIndex); } catch { arp = new Dictionary<uint, string>(); }
            var silent = new List<uint>();
            foreach (var kv in arp)
            {
                if (kv.Key < net.First || kv.Key > net.Last || kv.Key == self) continue;
                ScanDevice d;
                lock (found) found.TryGetValue(kv.Key, out d);
                if (d != null) d.Mac = kv.Value;
                else silent.Add(kv.Key);
            }
            ForEachParallel(silent, MaxParallel, cancelled, a =>
            {
                string mac = Arp(FromUint(a), net.Local);
                if (mac.Length == 0) return;
                var d = new ScanDevice { Ip = FromUint(a), Mac = mac, Router = a == gw };
                lock (found) found[a] = d;
                changed(d);
            }, null);
            progress(ScanStage.Arp, 1, 1);
            if (cancelled()) { progress(ScanStage.Done, 0, 0); return Sorted(found); }

            // 3. dettagli: produttore, nome, porte
            List<ScanDevice> all;
            lock (found) all = found.Values.ToList();
            done = 0;
            total = all.Count;
            progress(ScanStage.Details, 0, total);
            ForEachParallel(all, MaxParallel, cancelled, d =>
            {
                string hint;
                d.Vendor = Vendor(d.Mac, out hint);
                d.Hint = hint;
                d.RandomMac = IsRandomMac(d.Mac);
                if (!d.Self)
                {
                    string n = ReverseDns(d.Ip);
                    if (n.Length > 0) { d.Name = n; d.NameFrom = "dns"; }
                    else if (!light && !cancelled()) { n = Netbios(d.Ip); if (n.Length > 0) { d.Name = n; d.NameFrom = "netbios"; } }
                }
                if (!light && !cancelled())
                {
                    var ports = OpenPorts(d.Ip, cancelled);
                    lock (d.Ports) { d.Ports.Clear(); d.Ports.AddRange(ports); }
                }
                d.Kind = Classify(d);
                changed(d);
            }, () => progress(ScanStage.Details, Interlocked.Increment(ref done), total));
            progress(ScanStage.Done, 0, 0);
            return Sorted(found);
        }

        static List<ScanDevice> Sorted(Dictionary<uint, ScanDevice> found)
        {
            lock (found) return found.OrderBy(kv => kv.Key).Select(kv => kv.Value).ToList();
        }
    }
}
