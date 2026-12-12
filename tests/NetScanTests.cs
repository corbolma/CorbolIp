// Test automatici della scansione della rete (NetScan.cs).
// Si lanciano con test-netscan.bat, che compila questo file insieme ai sorgenti dell'app (non entra in CorbolIp.exe).
// Provano la parte che non ha bisogno della rete: subnet, MAC, produttori, tipo di dispositivo, NetBIOS.
// "test-netscan.bat --live" fa anche una scansione vera della rete del PC e stampa cosa trova.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;

namespace CorbolIp
{
    static class NetScanTests
    {
        static int fail, total;
        static string section;

        static void Section(string name) { section = name; }

        static void Check(string what, object got, object expected)
        {
            total++;
            string g = got == null ? "null" : got.ToString(), e = expected == null ? "null" : expected.ToString();
            if (g == e) return;
            fail++;
            Console.WriteLine("FALLITO [" + section + "] " + what);
            Console.WriteLine("    dato:   " + g);
            Console.WriteLine("    atteso: " + e);
        }

        static uint U(string ip) { return NetScan.ToUint(IPAddress.Parse(ip)); }

        static string RangeOf(string ip, int prefix)
        {
            uint first, last;
            bool trimmed;
            if (!NetScan.Range(U(ip), prefix, out first, out last, out trimmed)) return "nessuno";
            return NetScan.FromUint(first) + "-" + NetScan.FromUint(last) + (trimmed ? " ristretta" : "");
        }

        static DeviceKind Kind(string mac, params int[] ports)
        {
            var d = new ScanDevice { Mac = NetScan.NormalizeMac(mac) };
            string hint;
            d.Vendor = NetScan.Vendor(d.Mac, out hint);
            d.Hint = hint;
            d.RandomMac = NetScan.IsRandomMac(d.Mac);
            d.Ports.AddRange(ports);
            return NetScan.Classify(d);
        }

        // Risposta NBSTAT costruita a mano: nomi (15 caratteri + suffisso + flag)
        static byte[] NbstatReply(bool pointer, params object[] names)
        {
            var b = new List<byte> { 0x12, 0x34, 0x84, 0, 0, 0, 0, 1, 0, 0, 0, 0 };
            if (pointer) { b.Add(0xC0); b.Add(0x0C); }
            else
            {
                b.Add(0x20);
                for (int i = 0; i < 32; i++) b.Add((byte)(i < 2 ? (i == 0 ? 'C' : 'K') : 'A'));
                b.Add(0);
            }
            b.AddRange(new byte[] { 0, 0x21, 0, 1, 0, 0, 0, 0 });
            int n = names.Length / 3;
            int rdlen = 1 + n * 18;
            b.Add((byte)(rdlen >> 8)); b.Add((byte)rdlen);
            b.Add((byte)n);
            for (int i = 0; i < n; i++)
            {
                string name = (string)names[i * 3];
                b.AddRange(Encoding.ASCII.GetBytes(name.PadRight(15)));
                b.Add((byte)(int)names[i * 3 + 1]);
                int flags = (int)names[i * 3 + 2];
                b.Add((byte)(flags >> 8)); b.Add((byte)flags);
            }
            return b.ToArray();
        }

        static int Main(string[] args)
        {
            L.Set("it");

            Section("indirizzi");
            Check("ToUint", NetScan.ToUint(IPAddress.Parse("192.168.1.10")).ToString("X8"), "C0A8010A");
            Check("FromUint", NetScan.FromUint(0x0A000001), "10.0.0.1");
            Check("andata e ritorno", NetScan.FromUint(U("172.16.254.3")), "172.16.254.3");

            Section("maschera");
            Check("/24", NetScan.PrefixFromMask(IPAddress.Parse("255.255.255.0")), 24);
            Check("/16", NetScan.PrefixFromMask(IPAddress.Parse("255.255.0.0")), 16);
            Check("/22", NetScan.PrefixFromMask(IPAddress.Parse("255.255.252.0")), 22);
            Check("/32", NetScan.PrefixFromMask(IPAddress.Parse("255.255.255.255")), 32);
            Check("/0", NetScan.PrefixFromMask(IPAddress.Parse("0.0.0.0")), 0);
            Check("non contigua", NetScan.PrefixFromMask(IPAddress.Parse("255.0.255.0")), -1);
            Check("null", NetScan.PrefixFromMask(null), -1);

            Section("intervallo");
            Check("/24", RangeOf("192.168.1.37", 24), "192.168.1.1-192.168.1.254");
            Check("/25 parte alta", RangeOf("192.168.1.200", 25), "192.168.1.129-192.168.1.254");
            Check("/28", RangeOf("10.0.0.20", 28), "10.0.0.17-10.0.0.30");
            Check("/30", RangeOf("10.0.0.5", 30), "10.0.0.5-10.0.0.6");
            Check("/31", RangeOf("10.0.0.5", 31), "nessuno");
            Check("/32", RangeOf("10.0.0.5", 32), "nessuno");
            Check("/16 ristretta al /24 del PC", RangeOf("172.16.5.9", 16), "172.16.5.1-172.16.5.254 ristretta");
            Check("/8 ristretta", RangeOf("10.20.30.40", 8), "10.20.30.1-10.20.30.254 ristretta");
            Check("prefisso non valido", RangeOf("10.0.0.1", -1), "nessuno");

            Section("MAC");
            Check("trattini", NetScan.NormalizeMac("b8-27-eb-12-34-56"), "B8:27:EB:12:34:56");
            Check("senza separatori", NetScan.NormalizeMac("B827EB123456"), "B8:27:EB:12:34:56");
            Check("due punti", NetScan.NormalizeMac("b8:27:eb:12:34:56"), "B8:27:EB:12:34:56");
            Check("zeri", NetScan.NormalizeMac("00-00-00-00-00-00"), "");
            Check("broadcast", NetScan.NormalizeMac("FF-FF-FF-FF-FF-FF"), "");
            Check("multicast", NetScan.NormalizeMac("01-00-5E-00-00-FB"), "");
            Check("troppo corto", NetScan.NormalizeMac("B8:27:EB"), "");
            Check("caratteri strani", NetScan.NormalizeMac("B8:27:EB:12:34:5G"), "");
            Check("vuoto", NetScan.NormalizeMac(null), "");
            Check("da byte", NetScan.MacFromBytes(new byte[] { 0xDC, 0xA6, 0x32, 1, 2, 3, 0, 0 }, 6), "DC:A6:32:01:02:03");
            Check("da byte, lunghezza 0", NetScan.MacFromBytes(new byte[8], 0), "");

            Section("MAC casuale");
            Check("Android/iPhone (x2)", NetScan.IsRandomMac("12:34:56:78:9A:BC"), true);
            Check("x6", NetScan.IsRandomMac("D6:11:22:33:44:55"), true);
            Check("xA", NetScan.IsRandomMac("FA:11:22:33:44:55"), true);
            Check("xE", NetScan.IsRandomMac("AE:11:22:33:44:55"), true);
            Check("globale", NetScan.IsRandomMac("B8:27:EB:12:34:56"), false);
            Check("QEMU non è casuale", NetScan.IsRandomMac("52:54:00:12:34:56"), false);
            Check("vuoto", NetScan.IsRandomMac(""), false);

            Section("produttore");
            string hint;
            Check("Raspberry Pi", NetScan.Vendor("DC:A6:32:00:00:01", out hint), "Raspberry Pi");
            Check("Synology", NetScan.Vendor("00-11-32-AA-BB-CC", out hint) + "/" + hint, "Synology/nas");
            Check("Brother", NetScan.Vendor("00:80:77:01:02:03", out hint) + "/" + hint, "Brother/printer");
            Check("FRITZ!Box", NetScan.Vendor("3C:A6:2F:01:02:03", out hint), "AVM (FRITZ!Box)");
            Check("sconosciuto", NetScan.Vendor("12:34:56:78:9A:BC", out hint) + "/" + hint, "/");
            Check("MAC non valido", NetScan.Vendor("xyz", out hint), "");

            Section("tabella dei produttori");
            // ogni OUI deve essere di 6 cifre esadecimali e comparire una volta sola
            var seen = new Dictionary<string, string>();
            var rows = (string[])typeof(NetScan).GetField("VendorRows", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).GetValue(null);
            var hints = new[] { "", "vm", "nas", "net", "phone", "media", "console", "iot", "camera", "printer", "voip" };
            foreach (var row in rows)
            {
                var p = row.Split('|');
                Check("tre campi: " + row, p.Length, 3);
                if (p.Length != 3) continue;
                Check("suggerimento noto: " + p[0], hints.Contains(p[1]), true);
                foreach (var oui in p[2].Split(' '))
                {
                    Check("OUI valido: " + p[0] + " " + oui, oui.Length == 6 && oui.All(Uri.IsHexDigit) && oui == oui.ToUpperInvariant(), true);
                    if (seen.ContainsKey(oui)) Check("OUI ripetuto " + oui, seen[oui], p[0]);
                    seen[oui] = p[0];
                }
            }

            Section("tipo di dispositivo");
            Check("questo PC", NetScan.Classify(new ScanDevice { Self = true, Router = true }), DeviceKind.ThisPc);
            Check("router", NetScan.Classify(new ScanDevice { Router = true, Hint = "printer" }), DeviceKind.Router);
            Check("stampante dalla porta 9100", Kind("12:34:56:78:9A:BC", 9100, 80), DeviceKind.Printer);
            Check("stampante dalla porta 631", Kind("", 631), DeviceKind.Printer);
            Check("stampante dalla marca", Kind("00:80:77:01:02:03"), DeviceKind.Printer);
            Check("NAS Synology con condivisioni", Kind("00:11:32:01:02:03", 445, 22, 443), DeviceKind.Nas);
            Check("PC Windows (445)", Kind("00:1B:21:01:02:03", 445), DeviceKind.WindowsPc);
            Check("PC Windows (3389)", Kind("", 3389), DeviceKind.WindowsPc);
            Check("Linux con Samba", Kind("B8:27:EB:01:02:03", 445, 22), DeviceKind.Server);
            Check("SSH", Kind("", 22), DeviceKind.Server);
            Check("macchina virtuale", Kind("00:15:5D:01:02:03", 445, 3389), DeviceKind.Virtual);
            Check("telecamera", Kind("44:19:B6:01:02:03", 80), DeviceKind.Camera);
            Check("telefono VoIP", Kind("80:5E:C0:01:02:03", 80), DeviceKind.Voip);
            Check("console", Kind("98:B6:E9:01:02:03"), DeviceKind.Console);
            Check("Chromecast", Kind("F4:F5:D8:01:02:03"), DeviceKind.Media);
            Check("domotica", Kind("24:0A:C4:01:02:03", 80), DeviceKind.Iot);
            Check("access point", Kind("24:A4:3C:01:02:03", 443), DeviceKind.Network);
            Check("iPhone", Kind("F0:18:98:01:02:03"), DeviceKind.Phone);
            Check("Mac con condivisioni", Kind("F0:18:98:01:02:03", 445), DeviceKind.WindowsPc);
            Check("MAC casuale", Kind("12:34:56:78:9A:BC"), DeviceKind.Phone);
            Check("solo pagina web", Kind("", 80), DeviceKind.Web);
            Check("niente di niente", Kind(""), DeviceKind.Unknown);
            Check("nome: Google Home", NetScan.Classify(new ScanDevice { Name = "Google-Home-Mini.home" }), DeviceKind.Media);
            Check("nome: TV LG", NetScan.Classify(new ScanDevice { Name = "LGwebOSTV" }), DeviceKind.Media);
            Check("nome: telefono", NetScan.Classify(new ScanDevice { Name = "moto-g34-5G" }), DeviceKind.Phone);
            Check("nome: stampante", NetScan.Classify(new ScanDevice { Name = "EPSONAADD56" }), DeviceKind.Printer);
            Check("nome: switch di rete non è una console", NetScan.NameHint("switch-ufficio"), "");
            Check("nome: le porte vincono", NetScan.Classify(new ScanDevice { Name = "iphone-di-mario", Ports = { 3389 } }), DeviceKind.WindowsPc);
            Check("nome: la marca vince", NetScan.Classify(new ScanDevice { Name = "nas-tv", Hint = "printer" }), DeviceKind.Printer);
            Check("nome vuoto", NetScan.NameHint(null), "");
            Check("testo", NetScan.KindText(DeviceKind.Nas), "NAS");
            Check("testo sconosciuto", NetScan.KindText(DeviceKind.Unknown), "Sconosciuto");
            foreach (DeviceKind k in Enum.GetValues(typeof(DeviceKind)))
                Check("testo per " + k, NetScan.KindText(k).Length > 0 && (k == DeviceKind.Unknown || NetScan.KindText(k) != "Sconosciuto"), true);

            Section("NetBIOS");
            var req = NetScan.NbstatRequest(0x1234);
            Check("lunghezza richiesta", req.Length, 50);
            Check("id", req[0].ToString("X2") + req[1].ToString("X2"), "1234");
            Check("nome codificato", Encoding.ASCII.GetString(req, 13, 32), "CK" + new string('A', 30));
            Check("tipo NBSTAT", req[47].ToString("X2"), "21");
            var reply = NbstatReply(false, "WORKGROUP", 0x00, 0x8400, "UFFICIO-PC", 0x00, 0x0400, "UFFICIO-PC", 0x20, 0x0400);
            Check("salta il gruppo", NetScan.ParseNbstat(reply, reply.Length), "UFFICIO-PC");
            var reply2 = NbstatReply(true, "NAS", 0x20, 0x0400, "NAS", 0x00, 0x0400);
            Check("con puntatore, salta il suffisso 0x20", NetScan.ParseNbstat(reply2, reply2.Length), "NAS");
            var reply3 = NbstatReply(false, "GRUPPO", 0x00, 0x8000);
            Check("solo gruppo", NetScan.ParseNbstat(reply3, reply3.Length), "");
            Check("troncata", NetScan.ParseNbstat(reply, 40), "");
            Check("vuota", NetScan.ParseNbstat(new byte[0], 0), "");
            Check("null", NetScan.ParseNbstat(null, 0), "");

            Section("nome corto");
            Check("dominio", NetScan.ShortName("nas.fritz.box"), "nas");
            Check("senza dominio", NetScan.ShortName("PC-MAURO"), "PC-MAURO");
            Check("indirizzo", NetScan.ShortName("192.168.1.5"), "192.168.1.5");
            Check("vuoto", NetScan.ShortName(null), "");

            DevicesTests();

            Console.WriteLine(fail == 0 ? "Tutti i " + total + " controlli passati." : fail + " controlli falliti su " + total + ".");

            if (args.Contains("--live")) Live();
            int shot = Array.IndexOf(args, "--shot");
            if (shot >= 0 && shot + 1 < args.Length) Shots(args[shot + 1]);
            return fail == 0 ? 0 : 1;
        }

        // "--shot cartella": fotografa la finestra fuori schermo (demo in italiano e inglese, e una scansione vera)
        static void Shots(string dir)
        {
            System.Windows.Forms.Application.EnableVisualStyles();
            // la scansione vera registra i dispositivi: in una cartella temporanea, non nei file dell'app installata
            NetEvents.DataDirOverride = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "CorbolIpShots-" + Guid.NewGuid().ToString("N"));
            NetEvents.Enabled = false;
            NetDevices.Reload();
            AiSettings.Enabled = true;   // per vedere anche il pulsante dell'assistente (le impostazioni non si salvano: nei test non c'è chi salva)
            Shot(System.IO.Path.Combine(dir, "netscan-demo-it.png"), "it", true);
            Shot(System.IO.Path.Combine(dir, "netscan-demo-en.png"), "en", true);
            Shot(System.IO.Path.Combine(dir, "netscan-live.png"), "it", false);
            // finestra dell'assistente con l'elenco di esempio
            L.Set("it");
            var data = "Network: Wi-Fi, this PC is 192.168.1.50/24, router 192.168.1.1.\n192.168.1.12 | UFFICIO-PC | - | WindowsPc | Intel | 00:1B:21:5A:33:91 | 3 ms | 445 SMB | - | -";
            var ai = (System.Windows.Forms.Form)Activator.CreateInstance(typeof(NetScanAiForm), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance, null,
                new object[] { null, data, new List<KeyValuePair<string, string>>() }, null);
            ai.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            ai.Location = new System.Drawing.Point(-4000, -4000);
            ai.ShowInTaskbar = false;
            ai.Show();
            for (int i = 0; i < 10; i++) { System.Windows.Forms.Application.DoEvents(); System.Threading.Thread.Sleep(30); }
            using (var bmp = new System.Drawing.Bitmap(ai.Width, ai.Height))
            {
                ai.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, ai.Width, ai.Height));
                bmp.Save(System.IO.Path.Combine(dir, "netscan-ai.png"), System.Drawing.Imaging.ImageFormat.Png);
            }
            ai.Close();
            Console.WriteLine("Foto in " + dir);
        }

        static void Shot(string path, string lang, bool demo)
        {
            L.Set(lang);
            var f = new NetScanForm(null, demo) { StartPosition = System.Windows.Forms.FormStartPosition.Manual, Location = new System.Drawing.Point(-4000, -4000), ShowInTaskbar = false };
            f.Show();
            var sw = Stopwatch.StartNew();
            // aspetta la fine della scansione (al massimo 30 s)
            while (sw.ElapsedMilliseconds < 30000)
            {
                System.Windows.Forms.Application.DoEvents();
                System.Threading.Thread.Sleep(50);
                if (sw.ElapsedMilliseconds > 500 && !(bool)typeof(NetScanForm).GetField("scanning", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(f)) break;
            }
            using (var bmp = new System.Drawing.Bitmap(f.Width, f.Height))
            {
                f.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, f.Width, f.Height));
                bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            }
            f.Close();
            f.Dispose();
        }

        static ScanDevice Dev(string ip, string mac, string name, bool self = false)
        {
            return new ScanDevice { Ip = IPAddress.Parse(ip), Mac = mac, Name = name, Self = self };
        }

        // Dispositivi già visti (NetDevices.cs), in una cartella temporanea: i file dell'app installata non si toccano
        static void DevicesTests()
        {
            string dir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "CorbolIpTests-" + Guid.NewGuid().ToString("N"));
            System.IO.Directory.CreateDirectory(dir);
            NetEvents.DataDirOverride = dir;
            NetEvents.Enabled = false;
            NetDevices.Reload();
            try
            {
                Section("dispositivi: file");
                var k = new KnownDevice { Net = "gw AA:BB:CC:00:00:01", Key = "B8:27:EB:01:02:03", Ip = "192.168.1.7", Mac = "B8:27:EB:01:02:03",
                                          Name = "pi.home", Label = "Raspberry\tdel\ngarage", First = new DateTime(2026, 12, 1, 9, 5, 0), Last = new DateTime(2026, 12, 12, 18, 30, 0) };
                string line = NetDevices.Format(k);
                Check("tabulazioni e a capo tolti dal nome", line.Split('\t').Length, 8);
                var back = NetDevices.Parse(line);
                Check("andata e ritorno: nome", back.Label, "Raspberry del garage");
                Check("andata e ritorno: date", back.First.ToString("yyyy-MM-dd HH:mm") + " " + back.Last.ToString("yyyy-MM-dd HH:mm"), "2026-12-01 09:05 2026-12-12 18:30");
                Check("andata e ritorno: rete", back.Net, "gw AA:BB:CC:00:00:01");
                Check("riga corta", NetDevices.Parse("a\tb\tc") == null, true);
                Check("data sbagliata", NetDevices.Parse("n\tk\t\t\t\t\tieri\toggi") == null, true);
                Check("riga vuota", NetDevices.Parse("") == null, true);

                Section("dispositivi: chiavi");
                var net = new ScanNet { Local = IPAddress.Parse("192.168.1.4"), Prefix = 24 };
                Check("rete dal MAC del router", NetDevices.NetKey(net, "7c-7d-21-b8-75-5e"), "gw 7C:7D:21:B8:75:5E");
                Check("rete senza MAC del router", NetDevices.NetKey(net, ""), "net 192.168.1.0/24");
                Check("rete /16 senza MAC", NetDevices.NetKey(new ScanNet { Local = IPAddress.Parse("10.1.2.3"), Prefix = 16 }, null), "net 10.1.0.0/16");
                Check("dispositivo dal MAC", NetDevices.DeviceKey(Dev("192.168.1.9", "E0:BB:9E:AA:DD:56", "")), "E0:BB:9E:AA:DD:56");
                Check("dispositivo senza MAC", NetDevices.DeviceKey(Dev("192.168.1.9", "", "")), "ip 192.168.1.9");

                Section("dispositivi: scansioni");
                string n1 = "gw 7C:7D:21:B8:75:5E";
                var t0 = new DateTime(2026, 12, 12, 10, 0, 0);
                var scan1 = new List<ScanDevice> { Dev("192.168.1.4", "58:96:71:C5:EB:84", "PC", true), Dev("192.168.1.1", "7C:7D:21:B8:75:5E", "router"), Dev("192.168.1.9", "E0:BB:9E:AA:DD:56", "EPSON") };
                bool first;
                var fresh = NetDevices.Record(n1, scan1, t0, out first);
                Check("prima scansione della rete", first, true);
                Check("alla prima scansione nessuno è nuovo", fresh.Count, 0);
                Check("memorizzati", NetDevices.OfNet(n1).Count, 3);
                var scan2 = new List<ScanDevice> { Dev("192.168.1.4", "58:96:71:C5:EB:84", "PC", true), Dev("192.168.1.1", "7C:7D:21:B8:75:5E", "router"),
                                                   Dev("192.168.1.22", "E0:BB:9E:AA:DD:56", ""), Dev("192.168.1.15", "AA:E2:5A:5B:9C:34", "moto-g34-5G") };
                fresh = NetDevices.Record(n1, scan2, t0.AddHours(1), out first);
                Check("seconda scansione", first, false);
                Check("un nuovo", string.Join(",", fresh.Select(d => d.Ip.ToString())), "192.168.1.15");
                var epson = NetDevices.Find(n1, "E0:BB:9E:AA:DD:56");
                Check("IP cambiato, stesso dispositivo", epson.Ip, "192.168.1.22");
                Check("nome vecchio tenuto se ora manca", epson.Name, "EPSON");
                Check("prima volta invariata", epson.First, t0);
                Check("ultima volta aggiornata", epson.Last, t0.AddHours(1));
                fresh = NetDevices.Record("net 10.0.0.0/24", new List<ScanDevice> { Dev("10.0.0.5", "AA:E2:5A:5B:9C:34", "") }, t0, out first);
                Check("altra rete: è la sua prima scansione", first, true);
                var self2 = NetDevices.Record(n1, new List<ScanDevice> { Dev("192.168.1.50", "11:22:33:44:55:66", "PC2", true) }, t0, out first);
                Check("questo PC con un MAC nuovo non è 'nuovo'", self2.Count, 0);

                Section("dispositivi: nomi");
                NetDevices.SetLabel(n1, Dev("192.168.1.15", "AA:E2:5A:5B:9C:34", ""), "  Telefono di Anna ", t0);
                Check("nome dato", NetDevices.Find(n1, "AA:E2:5A:5B:9C:34").Label, "Telefono di Anna");
                NetDevices.SetLabel(n1, Dev("192.168.1.99", "02:00:00:00:00:99", ""), "Mai visto", t0);
                Check("nome a un dispositivo non ancora memorizzato", NetDevices.Find(n1, "02:00:00:00:00:99").Label, "Mai visto");
                NetDevices.Reload();
                Check("il nome resta nel file", NetDevices.Find(n1, "AA:E2:5A:5B:9C:34").Label, "Telefono di Anna");
                NetDevices.SetLabel(n1, Dev("192.168.1.15", "AA:E2:5A:5B:9C:34", ""), "", t0);
                Check("nome tolto", NetDevices.Find(n1, "AA:E2:5A:5B:9C:34").Label, "");

                Section("dispositivi: dimentica");
                NetDevices.Forget(n1, "AA:E2:5A:5B:9C:34");
                Check("dimenticato", NetDevices.Find(n1, "AA:E2:5A:5B:9C:34") == null, true);
                fresh = NetDevices.Record(n1, scan2, t0.AddHours(2), out first);
                Check("dimenticato: torna nuovo", string.Join(",", fresh.Select(d => d.Ip.ToString())), "192.168.1.15");

                Section("dispositivi: descrizione");
                L.Set("it");
                var dd = Dev("192.168.1.15", "AA:E2:5A:5B:9C:34", "moto-g34-5G.home");
                dd.RandomMac = true;
                Check("con MAC casuale", NetDevices.Describe(dd, null), "moto-g34-5G (192.168.1.15, MAC casuale)");
                var de = Dev("192.168.1.9", "E0:BB:9E:AA:DD:56", "");
                de.Vendor = "Epson";
                Check("senza nome", NetDevices.Describe(de, null), "(192.168.1.9, Epson)");
                Check("con il nome dato", NetDevices.Describe(de, "Stampante ufficio"), "Stampante ufficio (192.168.1.9, Epson)");
            }
            finally
            {
                NetEvents.DataDirOverride = null;
                NetDevices.Reload();
                try { System.IO.Directory.Delete(dir, true); } catch { }
            }
        }

        // Scansione vera della rete del PC: non è un test, serve a vedere cosa trova
        static void Live()
        {
            var nets = NetScan.Networks();
            Console.WriteLine();
            Console.WriteLine("Reti: " + nets.Count + (NetScan.VpnActive() ? " (VPN attiva)" : "") + (NetScan.Domain().Length > 0 ? " (dominio " + NetScan.Domain() + ")" : ""));
            foreach (var n in nets)
                Console.WriteLine("  " + n.Adapter + ": " + n.Local + "/" + n.Prefix + " gw " + n.Gateway + " -> " + n.RangeText + " (" + n.Count + ")" + (n.Trimmed ? " ristretta" : ""));
            if (nets.Count == 0) return;
            var sw = Stopwatch.StartNew();
            var stages = new Dictionary<ScanStage, long>();
            var list = NetScan.Scan(nets[0], null, (s, a, b) => { lock (stages) if (!stages.ContainsKey(s)) stages[s] = sw.ElapsedMilliseconds; }, null);
            Console.WriteLine("Trovati " + list.Count + " dispositivi in " + sw.ElapsedMilliseconds + " ms (" +
                string.Join(", ", stages.Select(kv => kv.Key + " da " + kv.Value + " ms")) + ")");
            foreach (var d in list)
                Console.WriteLine(string.Format("  {0,-15} {1,-17} {2,5} {3,-22} {4,-18} {5,-26} {6}",
                    d.Ip, d.Mac.Length > 0 ? d.Mac : "-", d.Rtt >= 0 ? d.Rtt + "ms" : "-",
                    NetScan.ShortName(d.Name) + (d.NameFrom.Length > 0 ? " (" + d.NameFrom + ")" : ""),
                    d.Vendor + (d.RandomMac ? "MAC casuale" : ""), NetScan.KindText(d.Kind),
                    string.Join(",", d.Ports.Select(p => p.ToString()))));

            // la risposta del verbo "scan" di CorbolLink (due volte: la seconda non ha più la "prima scansione")
            NetEvents.DataDirOverride = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "CorbolIpLive-" + Guid.NewGuid().ToString("N"));
            NetEvents.Enabled = false;
            NetDevices.Reload();
            var m = typeof(WidgetForm).GetMethod("NetScanText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            m.Invoke(null, null);
            Console.WriteLine();
            Console.WriteLine("Verbo scan:");
            Console.Write(m.Invoke(null, null));
            var sw2 = Stopwatch.StartNew();
            var fresh = NetDevices.WatchOnce(null);
            Console.WriteLine("Scansione leggera dell'avviso: " + (fresh == null ? "non fatta" : fresh.Count + " nuovi") + " in " + sw2.ElapsedMilliseconds + " ms" +
                              (fresh != null && fresh.Count > 0 ? ": " + string.Join(", ", fresh.Select(d => NetDevices.Describe(d, null))) : ""));
        }
    }
}
