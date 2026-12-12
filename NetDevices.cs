// Dispositivi già visti nella rete locale (finestra "Dispositivi in rete" e avviso dei dispositivi nuovi).
// File %APPDATA%\CorbolIp\devices.txt, una riga per dispositivo e per rete, separata da tabulazioni:
//   rete, chiave, IP, MAC, nome, nome dato dall'utente, prima volta visto, ultima volta visto.
// La rete si riconosce dal MAC del router (stesso router = stessa rete anche se cambia l'indirizzo), il dispositivo dal suo MAC.
// I telefoni con il MAC casuale "a rotazione" possono risultare nuovi più volte: è un limite del MAC casuale.
// Avviso (spento di default): ogni 15 minuti una scansione leggera (ping, ARP e nomi, niente porte);
// i dispositivi mai visti finiscono nel registro eventi e in una notifica.
// Compatibile con il compilatore csc di .NET Framework 4.x (C# 5).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace CorbolIp
{
    class KnownDevice
    {
        public string Net = "", Key = "", Ip = "", Mac = "", Name = "", Label = "";
        public DateTime First, Last;
    }

    static class NetDevices
    {
        public static bool Watch;                 // avviso dei dispositivi nuovi (impostazione devwatch)
        public const int WatchMinutes = 15;
        public const int KeepDays = 365;          // chi non si vede da un anno viene dimenticato
        public static Action SaveSettings;        // il widget salva l'impostazione Watch

        static readonly object gate = new object();
        static List<KnownDevice> cache;
        const string TimeFmt = "yyyy-MM-dd HH:mm";

        public static string FilePath { get { return Path.Combine(NetEvents.DataDir, "devices.txt"); } }

        // ---------- chiavi ----------

        // La rete: "gw <MAC del router>"; senza MAC del router, "net <indirizzo di rete>/<prefisso>"
        public static string NetKey(ScanNet net, string routerMac)
        {
            routerMac = NetScan.NormalizeMac(routerMac);
            if (routerMac.Length > 0) return "gw " + routerMac;
            uint mask = net.Prefix <= 0 ? 0 : 0xFFFFFFFFu << (32 - net.Prefix);
            return "net " + NetScan.FromUint(NetScan.ToUint(net.Local) & mask) + "/" + net.Prefix;
        }

        // Prima della scansione: il MAC del router è già nella tabella ARP (il PC gli parla di continuo)
        public static string NetKey(ScanNet net)
        {
            string mac = "";
            if (net.Gateway != null)
                try
                {
                    var arp = NetScan.ArpTable(net.IfIndex);
                    arp.TryGetValue(NetScan.ToUint(net.Gateway), out mac);
                }
                catch { }
            return NetKey(net, mac);
        }

        public static string DeviceKey(ScanDevice d)
        {
            return d.Mac.Length > 0 ? d.Mac : "ip " + d.Ip;
        }

        // ---------- file ----------

        static string Clean(string s) { return (s ?? "").Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ').Trim(); }

        public static string Format(KnownDevice k)
        {
            return string.Join("\t", new[] { Clean(k.Net), Clean(k.Key), Clean(k.Ip), Clean(k.Mac), Clean(k.Name), Clean(k.Label),
                k.First.ToString(TimeFmt, CultureInfo.InvariantCulture), k.Last.ToString(TimeFmt, CultureInfo.InvariantCulture) });
        }

        public static KnownDevice Parse(string line)
        {
            if (string.IsNullOrEmpty(line)) return null;
            var p = line.TrimEnd('\r').Split('\t');
            if (p.Length < 8 || p[0].Length == 0 || p[1].Length == 0) return null;
            DateTime f, l;
            if (!DateTime.TryParseExact(p[6], TimeFmt, CultureInfo.InvariantCulture, DateTimeStyles.None, out f)) return null;
            if (!DateTime.TryParseExact(p[7], TimeFmt, CultureInfo.InvariantCulture, DateTimeStyles.None, out l)) return null;
            return new KnownDevice { Net = p[0], Key = p[1], Ip = p[2], Mac = p[3], Name = p[4], Label = p[5], First = f, Last = l };
        }

        static List<KnownDevice> Load()
        {
            if (cache != null) return cache;
            cache = new List<KnownDevice>();
            try
            {
                if (File.Exists(FilePath))
                    foreach (var l in File.ReadAllLines(FilePath, Encoding.UTF8))
                    {
                        var k = Parse(l);
                        if (k != null) cache.Add(k);
                    }
            }
            catch { }
            return cache;
        }

        static void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                var limit = DateTime.Now.AddDays(-KeepDays);
                cache.RemoveAll(k => k.Last < limit && k.Label.Length == 0);
                string tmp = FilePath + ".new";
                File.WriteAllLines(tmp, cache.Select(Format), new UTF8Encoding(false));
                if (File.Exists(FilePath)) File.Replace(tmp, FilePath, null); else File.Move(tmp, FilePath);
            }
            catch { }
        }

        // Rilegge il file alla prossima richiesta (per i test)
        public static void Reload() { lock (gate) cache = null; }

        // ---------- uso ----------

        public static KnownDevice Find(string net, string key)
        {
            lock (gate) return Load().FirstOrDefault(k => k.Net == net && k.Key == key);
        }

        public static List<KnownDevice> OfNet(string net)
        {
            lock (gate) return Load().Where(k => k.Net == net).ToList();
        }

        // Registra una scansione: aggiorna i dispositivi già visti e aggiunge quelli nuovi, che restituisce.
        // firstScan: la rete non era mai stata scansionata, quindi nessuno è "nuovo" (si memorizzano e basta).
        public static List<ScanDevice> Record(string net, IList<ScanDevice> found, DateTime now, out bool firstScan)
        {
            var fresh = new List<ScanDevice>();
            lock (gate)
            {
                var all = Load();
                firstScan = !all.Any(k => k.Net == net);
                foreach (var d in found)
                {
                    string key = DeviceKey(d);
                    var k = all.FirstOrDefault(x => x.Net == net && x.Key == key);
                    if (k == null)
                    {
                        k = new KnownDevice { Net = net, Key = key, First = now };
                        all.Add(k);
                        if (!firstScan && !d.Self) fresh.Add(d);
                    }
                    k.Ip = d.Ip.ToString();
                    k.Mac = d.Mac;
                    if (d.Name.Length > 0) k.Name = d.Name;
                    k.Last = now;
                }
                Save();
            }
            return fresh;
        }

        public static void SetLabel(string net, ScanDevice d, string label, DateTime now)
        {
            lock (gate)
            {
                var all = Load();
                string key = DeviceKey(d);
                var k = all.FirstOrDefault(x => x.Net == net && x.Key == key);
                if (k == null)
                {
                    k = new KnownDevice { Net = net, Key = key, Ip = d.Ip.ToString(), Mac = d.Mac, Name = d.Name, First = now, Last = now };
                    all.Add(k);
                }
                k.Label = Clean(label);
                Save();
            }
        }

        public static void Forget(string net, string key)
        {
            lock (gate)
            {
                if (Load().RemoveAll(k => k.Net == net && k.Key == key) > 0) Save();
            }
        }

        // Testo per una notifica o il registro eventi: "moto-g34-5G (192.168.1.15, Samsung)"
        public static string Describe(ScanDevice d, string label)
        {
            string name = !string.IsNullOrEmpty(label) ? label : NetScan.ShortName(d.Name);
            var extra = new List<string> { d.Ip.ToString() };
            if (d.Vendor.Length > 0) extra.Add(d.Vendor);
            else if (d.RandomMac) extra.Add(L.T("MAC casuale", "random MAC"));
            return (name.Length > 0 ? name + " (" : "(") + string.Join(", ", extra) + ")";
        }

        // ---------- avviso ----------

        public static bool Corporate() { return NetScan.Domain().Length > 0 || NetScan.VpnActive(); }

        // Una scansione leggera della rete principale; restituisce i dispositivi nuovi (null = scansione non fatta).
        // Non parte in un dominio o con la VPN (rete dell'ufficio) e mentre la finestra sta già scansionando.
        public static List<ScanDevice> WatchOnce(Func<bool> cancelled)
        {
            if (Corporate()) return null;
            var nets = NetScan.Networks();
            if (nets.Count == 0) return null;
            var net = nets[0];
            string netKey = NetKey(net);
            var found = NetScan.Scan(net, null, null, cancelled, true);
            if (cancelled != null && cancelled()) return null;
            bool first;
            var fresh = Record(netKey, found, DateTime.Now, out first);
            foreach (var d in fresh) NetEvents.Add("NEWDEV", L.F("Nuovo dispositivo in rete: {0}", "New device on the network: {0}", Describe(d, null)));
            return fresh;
        }
    }
}
