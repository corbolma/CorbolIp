// Finestra "Dispositivi in rete": chi c'è sulla rete locale del PC (vedi NetScan.cs).
// Si apre dal menu; l'elenco si riempie man mano che i dispositivi rispondono. Tasto destro su un dispositivo:
// cartelle condivise in Esplora file, Desktop remoto, pagina web, ping continuo, copia di IP / MAC / nome.
// In un dominio aziendale o con la VPN attiva la scansione non parte da sola: prima un avviso (chiedi all'IT).
// In modalità demo (CorbolIp.exe /demo netscan) mostra dispositivi di esempio, senza toccare la rete.
// Compatibile con il compilatore csc di .NET Framework 4.x (C# 5).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace CorbolIp
{
    class NetScanForm : Form
    {
        static NetScanForm open;
        public static NetScanForm Current { get { return open != null && !open.IsDisposed ? open : null; } }

        public static void ShowOnce(Icon icon, bool demo)
        {
            if (open == null || open.IsDisposed) open = new NetScanForm(icon, demo);
            open.Show();
            if (open.WindowState == FormWindowState.Minimized) open.WindowState = FormWindowState.Normal;
            open.Activate();
        }

        readonly bool demo;
        readonly ComboBox cbNet;
        readonly Label lblNet, lblWarn, lblStatus, lblEmpty;
        readonly ProgressBar bar;
        readonly Panel top, netRow;
        readonly ListView list;
        readonly Button btnScan, btnCopy;
        readonly ContextMenuStrip menu;
        readonly ImageList icons;
        List<ScanNet> nets = new List<ScanNet>();
        readonly Dictionary<string, ListViewItem> items = new Dictionary<string, ListViewItem>();
        volatile bool scanning, cancel;
        bool corporate;
        string corporateText = "";
        DateTime started;
        string netKey = "";                                   // rete scansionata, per i dispositivi già visti (NetDevices)
        HashSet<string> newKeys = new HashSet<string>();      // dispositivi mai visti prima su questa rete
        bool firstScan;
        readonly CheckBox chkWatch;
        readonly Dictionary<string, string> demoLabels = new Dictionary<string, string>();
        public bool Busy { get { return scanning; } }
        int sortCol = 1;
        bool sortDesc;

        static readonly Color Grey = Color.FromArgb(120, 120, 120);

        internal NetScanForm(Icon icon, bool demo) // internal: i test la fotografano fuori schermo
        {
            this.demo = demo;
            Text = L.T("Dispositivi in rete - CorbolIp", "Network devices - CorbolIp");
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", UiFont.Pt);
            BackColor = Color.White;
            if (icon != null) Icon = icon;

            // in alto: rete scelta, avviso, stato e avanzamento
            top = new Panel { Dock = DockStyle.Top, Height = 118, Padding = new Padding(12, 8, 12, 4) };
            netRow = new Panel { Dock = DockStyle.Top, Height = 30 };
            lblNet = new Label { Text = L.T("Rete:", "Network:"), AutoSize = true, Location = new Point(0, 5) };
            cbNet = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(60, 1), Width = 420 };
            cbNet.SelectedIndexChanged += delegate { if (!scanning && cbNet.Focused) StartScan(); };
            netRow.Controls.Add(cbNet);
            netRow.Controls.Add(lblNet);
            lblWarn = new Label { Dock = DockStyle.Top, Height = 40, ForeColor = Color.FromArgb(160, 90, 0), Visible = false };
            lblStatus = new Label { Dock = DockStyle.Top, Height = 24, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft };
            bar = new ProgressBar { Dock = DockStyle.Top, Height = 8, Maximum = 1000, Visible = false };
            top.Controls.Add(bar);
            top.Controls.Add(lblStatus);
            top.Controls.Add(lblWarn);
            top.Controls.Add(netRow);

            icons = new ImageList { ColorDepth = ColorDepth.Depth32Bit, ImageSize = new Size(Px(20), Px(20)) };
            foreach (DeviceKind k in Enum.GetValues(typeof(DeviceKind))) icons.Images.Add(k.ToString(), KindIcon(k, icons.ImageSize.Width));

            list = new ListView
            {
                View = View.Details, FullRowSelect = true, MultiSelect = false, HideSelection = false,
                Dock = DockStyle.Fill, SmallImageList = icons, ShowItemToolTips = true
            };
            list.Columns.Add(L.T("Nome", "Name"));
            list.Columns.Add("IP");
            list.Columns.Add(L.T("Tipo", "Type"));
            list.Columns.Add(L.T("Produttore", "Manufacturer"));
            list.Columns.Add("MAC");
            list.Columns.Add(L.T("Risposta", "Reply"));
            list.Columns.Add(L.T("Servizi", "Services"));
            list.Resize += delegate { FitColumns(); };
            list.ColumnClick += (s, e) =>
            {
                if (e.Column == sortCol) sortDesc = !sortDesc; else { sortCol = e.Column; sortDesc = false; }
                list.ListViewItemSorter = new Sorter(sortCol, sortDesc);
            };
            list.ListViewItemSorter = new Sorter(sortCol, sortDesc);
            list.DoubleClick += delegate { DefaultAction(); };
            list.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { DefaultAction(); e.Handled = true; }
                else if (e.Control && e.KeyCode == Keys.C) { CopyField(d => d.Ip.ToString()); e.Handled = true; }
            };
            lblEmpty = new Label { AutoSize = false, Height = 60, Dock = DockStyle.Bottom, TextAlign = ContentAlignment.TopCenter, ForeColor = Grey, Visible = false };
            list.Controls.Add(lblEmpty);

            menu = new ContextMenuStrip();
            menu.Opening += (s, e) => { e.Cancel = Selected() == null; if (!e.Cancel) FillMenu(); };
            list.ContextMenuStrip = menu;

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(10, 6, 10, 6) };
            btnScan = new Button { Size = new Size(130, 30) };
            btnCopy = new Button { Text = L.T("Copia tutto", "Copy all"), Size = new Size(120, 30), Enabled = false };
            var btnClose = new Button { Text = L.T("Chiudi", "Close"), Size = new Size(100, 30) };
            btnScan.Click += delegate { if (scanning) cancel = true; else StartScan(); };
            btnCopy.Click += delegate { try { Clipboard.SetText(ListText()); } catch { } };
            btnClose.Click += delegate { Close(); };
            CancelButton = btnClose;
            buttons.Controls.AddRange(new Control[] { btnScan, btnCopy, btnClose, Help.Button(this, Help.Devices, Point.Empty) });
            if (AiSettings.Enabled)
            {
                var btnAi = new Button { Text = L.T("Chiedi all'assistente...", "Ask the assistant..."), Size = new Size(190, 30), Margin = new Padding(16, 3, 3, 3) };
                btnAi.Click += delegate { if (list.Items.Count > 0 && !scanning) NetScanAiForm.ShowOnce(Icon, AiText(), AnonValues()); };
                buttons.Controls.Add(btnAi);
            }
            chkWatch = new CheckBox
            {
                Text = L.F("Avvisami dei dispositivi nuovi (ogni {0} minuti)", "Tell me about new devices (every {0} minutes)", NetDevices.WatchMinutes),
                AutoSize = true, Checked = NetDevices.Watch, Enabled = !demo, Location = new Point(500, 4)
            };
            chkWatch.CheckedChanged += delegate
            {
                NetDevices.Watch = chkWatch.Checked;
                if (NetDevices.SaveSettings != null) NetDevices.SaveSettings();
            };
            new ToolTip().SetToolTip(chkWatch, L.T("Con CorbolIp aperta, una scansione leggera ogni tanto: i dispositivi mai visti finiscono in una notifica e nello Storico rete. Non parte in un dominio o con la VPN.",
                                                   "While CorbolIp is open, a light scan now and then: devices never seen before show up in a notification and in the Network history. It does not run in a domain or with the VPN."));
            netRow.Controls.Add(chkWatch);

            Controls.Add(list);
            Controls.Add(top);
            Controls.Add(buttons);
            ClientSize = new Size(900, 500);
            MinimumSize = new Size(640, 360);
            Scale(new SizeF(UiFont.Scale, UiFont.Scale));
            SetScanButton();
            FormClosing += delegate { cancel = true; };
            Shown += delegate { FitColumns(); Prepare(); };
        }

        int Px(int v) { return (int)Math.Round(v * DeviceDpi / 96.0 * UiFont.Scale); }

        void FitColumns()
        {
            int w = list.Width - SystemInformation.VerticalScrollBarWidth - 2 * SystemInformation.Border3DSize.Width - 2;
            if (w <= 0) return;
            int[] pct = { 19, 12, 15, 13, 15, 10 };
            int used = 0;
            for (int i = 0; i < pct.Length; i++) { list.Columns[i].Width = w * pct[i] / 100; used += list.Columns[i].Width; }
            list.Columns[6].Width = w - used - 4;
        }

        void SetScanButton()
        {
            btnScan.Text = scanning ? L.T("Ferma", "Stop") : L.T("Scansiona", "Scan");
        }

        // Reti disponibili e avvisi; la prima scansione parte da sola, tranne in ufficio (dominio o VPN)
        void Prepare()
        {
            string domain = demo ? "" : NetScan.Domain();
            bool vpn = !demo && NetScan.VpnActive();
            corporate = domain.Length > 0 || vpn;
            nets = demo ? DemoNets() : NetScan.Networks();
            cbNet.Items.Clear();
            foreach (var n in nets) cbNet.Items.Add(NetText(n));
            if (cbNet.Items.Count > 0) cbNet.SelectedIndex = 0;
            cbNet.Enabled = cbNet.Items.Count > 1;
            corporateText = "";
            if (corporate)
                corporateText = ((domain.Length > 0 ? L.F("Questo PC è nel dominio {0}", "This PC is in the {0} domain", domain) : L.T("La VPN è attiva", "The VPN is on")) + ": " +
                         L.T("sulla rete dell'ufficio chiedi all'IT prima di scansionare, spesso queste attività sono controllate.",
                             "on an office network ask IT before scanning, these activities are often monitored."));
            ShowWarnings();
            if (nets.Count == 0)
            {
                lblStatus.Text = L.T("Nessuna rete da scansionare: il PC non è connesso, oppure c'è solo la VPN.",
                                     "No network to scan: the PC is not connected, or there is only the VPN.");
                btnScan.Enabled = false;
                return;
            }
            if (corporate) lblStatus.Text = L.T("Premi Scansiona per cercare i dispositivi.", "Press Scan to look for devices.");
            else StartScan();
        }

        // Avvisi sopra l'elenco: ufficio (dominio o VPN) e rete troppo grande
        void ShowWarnings()
        {
            var warn = new List<string>();
            if (corporateText.Length > 0) warn.Add(corporateText);
            var n = Net();
            if (n != null && n.Trimmed)
                warn.Add(L.F("La rete è grande (/{0}): vengono provati solo i 254 indirizzi attorno a questo PC.",
                             "The network is large (/{0}): only the 254 addresses around this PC are tried.", n.Prefix));
            lblWarn.Text = string.Join("\n", warn);
            lblWarn.Visible = warn.Count > 0;
            // il pannello in alto si accorcia quando non ci sono avvisi
            top.Height = top.Padding.Vertical + netRow.Height + lblStatus.Height + bar.Height + Px(6) + (lblWarn.Visible ? lblWarn.Height : 0);
        }

        static string NetText(ScanNet n)
        {
            return n.Adapter + "  ·  " + n.Local + "/" + n.Prefix + "  ·  " + L.F("{0} indirizzi", "{0} addresses", n.Count);
        }

        ScanNet Net()
        {
            int i = cbNet.SelectedIndex;
            return i >= 0 && i < nets.Count ? nets[i] : null;
        }

        void StartScan()
        {
            var net = Net();
            if (net == null || scanning) return;
            ShowWarnings();
            scanning = true;
            cancel = false;
            started = DateTime.Now;
            SetScanButton();
            btnCopy.Enabled = false;
            cbNet.Enabled = false;
            items.Clear();
            list.Items.Clear();
            lblEmpty.Visible = false;
            bar.Value = 0;
            bar.Visible = true;
            lblStatus.Text = L.T("Ricerca dei dispositivi...", "Looking for devices...");
            newKeys.Clear();
            firstScan = false;

            if (demo) { FillDemo(net); return; }
            netKey = NetDevices.NetKey(net);
            var t = new Thread(delegate ()
            {
                List<ScanDevice> res = null;
                try { res = NetScan.Scan(net, d => Ui(() => Show(d)), (st, a, b) => Ui(() => Progress(st, a, b)), () => cancel); }
                catch { }
                Ui(() => Finished(res));
            });
            t.IsBackground = true;
            t.Start();
        }

        void Ui(Action a)
        {
            try { if (!IsDisposed && IsHandleCreated) BeginInvoke(a); } catch { }
        }

        // La barra: il ping è la parte lunga (70%), l'ARP 5%, i dettagli il resto
        void Progress(ScanStage st, int done, int total)
        {
            double f = total > 0 ? (double)done / total : 0;
            double v = st == ScanStage.Ping ? f * 0.7 : st == ScanStage.Arp ? 0.7 + f * 0.05 : st == ScanStage.Details ? 0.75 + f * 0.25 : 1;
            bar.Value = Math.Max(bar.Value, Math.Min(1000, (int)(v * 1000)));
            string what = st == ScanStage.Ping ? L.F("Ping agli indirizzi: {0} di {1}", "Pinging addresses: {0} of {1}", done, total)
                        : st == ScanStage.Arp ? L.T("Ricerca di chi non risponde al ping...", "Looking for devices that don't answer ping...")
                        : st == ScanStage.Details ? L.F("Nomi e servizi: {0} di {1}", "Names and services: {0} of {1}", done, total)
                        : "";
            if (what.Length > 0) lblStatus.Text = what + "  ·  " + L.F("trovati {0}", "found {0}", list.Items.Count);
        }

        void Finished(List<ScanDevice> res)
        {
            scanning = false;
            SetScanButton();
            bar.Visible = false;
            cbNet.Enabled = nets.Count > 1;
            btnCopy.Enabled = list.Items.Count > 0;
            // dispositivi già visti: solo con una scansione completa (una fermata a metà farebbe sembrare spariti gli altri)
            if (res != null && !cancel && !demo)
            {
                var fresh = NetDevices.Record(netKey, res, DateTime.Now, out firstScan);
                foreach (var d in fresh)
                {
                    newKeys.Add(NetDevices.DeviceKey(d));
                    NetEvents.Add("NEWDEV", L.F("Nuovo dispositivo in rete: {0}", "New device on the network: {0}", NetDevices.Describe(d, null)));
                }
            }
            if (res != null) foreach (var d in res) Show(d);
            double secs = (DateTime.Now - started).TotalSeconds;
            lblStatus.Text = (cancel ? L.T("Scansione fermata", "Scan stopped") + ": " : "") +
                L.F("{0} dispositivi trovati in {1:0.0} s  ·  {2}", "{0} devices found in {1:0.0} s  ·  {2}", list.Items.Count, secs, DateTime.Now.ToString("HH:mm")) +
                (newKeys.Count > 0 ? "  ·  " + NewText(newKeys.Count) : "") +
                (firstScan ? "  ·  " + L.T("prima scansione di questa rete: da ora i dispositivi nuovi verranno evidenziati", "first scan of this network: from now on new devices will be highlighted") : "");
            lblEmpty.Text = L.T("Nessun dispositivo trovato", "No devices found");
            lblEmpty.Visible = list.Items.Count == 0;
            if (lblEmpty.Visible) lblEmpty.Height = Math.Max(40, list.ClientSize.Height - 40);
            list.Sort();
        }

        // Aggiunge o aggiorna la riga di un dispositivo
        void Show(ScanDevice d)
        {
            string key = d.Ip.ToString();
            ListViewItem it;
            if (!items.TryGetValue(key, out it))
            {
                it = new ListViewItem(new string[7]) { UseItemStyleForSubItems = false };
                items[key] = it;
                list.Items.Add(it);
                lblEmpty.Visible = false;
            }
            it.Tag = d;
            // durante il ping il tipo non si sa ancora: "..." finché non arrivano produttore, nome e porte
            var kind = d.Kind == DeviceKind.Unknown ? NetScan.Classify(d) : d.Kind;
            bool pending = scanning && kind == DeviceKind.Unknown;
            string dkey = NetDevices.DeviceKey(d);
            var known = Known(d);
            string label = known != null ? known.Label : "";
            bool isNew = newKeys.Contains(dkey);
            it.Text = label.Length > 0 ? label : NetScan.ShortName(d.Name);
            it.ImageKey = kind.ToString();
            it.SubItems[1].Text = key;
            it.SubItems[2].Text = pending ? "..." : NetScan.KindText(kind);
            it.SubItems[3].Text = d.Vendor.Length > 0 ? d.Vendor : d.RandomMac ? L.T("MAC casuale", "random MAC") : "";
            it.SubItems[3].ForeColor = d.Vendor.Length > 0 ? list.ForeColor : Grey;
            it.SubItems[4].Text = d.Mac;
            it.SubItems[5].Text = d.Self ? "" : d.Rtt >= 0 ? d.Rtt + " ms" : L.T("niente ping", "no ping");
            it.SubItems[5].ForeColor = d.Rtt >= 0 ? list.ForeColor : Grey;
            List<int> ports;
            lock (d.Ports) ports = d.Ports.ToList();
            it.SubItems[6].Text = string.Join(", ", ports.Select(NetScan.PortText).Distinct());
            for (int i = 0; i < it.SubItems.Count; i++) if (i != 3 && i != 5) it.SubItems[i].ForeColor = list.ForeColor;
            if (d.Self || d.Router)
                foreach (ListViewItem.ListViewSubItem s in it.SubItems) s.Font = new Font(list.Font, FontStyle.Bold);
            foreach (ListViewItem.ListViewSubItem s in it.SubItems) s.BackColor = isNew ? NewColor : list.BackColor;
            var tip = new List<string>();
            if (isNew) tip.Add(L.T("Nuovo: mai visto prima su questa rete", "New: never seen before on this network"));
            if (label.Length > 0) tip.Add(L.F("Nome dato da te: {0}", "Name you gave: {0}", label));
            if (d.Name.Length > 0) tip.Add(d.Name + (d.NameFrom == "netbios" ? " (NetBIOS)" : d.NameFrom == "dns" ? " (DNS)" : ""));
            if (known != null && !isNew && known.First > DateTime.MinValue)
                tip.Add(L.F("Visto la prima volta: {0}", "First seen: {0}", known.First.ToString("g")));
            if (d.Self) tip.Add(L.T("Questo PC", "This PC"));
            if (d.Router) tip.Add(L.T("Router (gateway della rete)", "Router (network gateway)"));
            if (d.RandomMac) tip.Add(L.T("MAC casuale: telefoni e PC lo usano per la privacy sul Wi-Fi, il produttore non si sa.",
                                         "Random MAC: phones and PCs use it for privacy on Wi-Fi, the manufacturer is unknown."));
            if (d.Rtt < 0 && !d.Self) tip.Add(L.T("Non risponde al ping (firewall): trovato con ARP.", "Doesn't answer ping (firewall): found with ARP."));
            it.ToolTipText = string.Join("\n", tip);
            if (!scanning) list.Sort();
        }

        static readonly Color NewColor = Color.FromArgb(255, 246, 196);

        static string NewText(int n)
        {
            return n == 1 ? L.T("1 nuovo, evidenziato in giallo", "1 new, highlighted in yellow")
                          : L.F("{0} nuovi, evidenziati in giallo", "{0} new, highlighted in yellow", n);
        }

        // Il dispositivo nel file dei già visti (in demo: i nomi di esempio)
        KnownDevice Known(ScanDevice d)
        {
            if (demo)
            {
                string l;
                return demoLabels.TryGetValue(d.Ip.ToString(), out l) ? new KnownDevice { Label = l, First = new DateTime(2026, 11, 3, 18, 20, 0) } : null;
            }
            return netKey.Length > 0 ? NetDevices.Find(netKey, NetDevices.DeviceKey(d)) : null;
        }

        ScanDevice Selected()
        {
            return list.SelectedItems.Count > 0 ? list.SelectedItems[0].Tag as ScanDevice : null;
        }

        // Menu del tasto destro: le voci che non servono a quel dispositivo restano grigie
        void FillMenu()
        {
            var d = Selected();
            menu.Items.Clear();
            string host = Host(d);
            Add(L.T("Apri le cartelle condivise", "Open shared folders"), d.HasPort(445) && !d.Self, delegate { Run("explorer.exe", "\\\\" + host); }, true);
            Add(L.T("Desktop remoto", "Remote Desktop"), d.HasPort(3389) && !d.Self, delegate { Run("mstsc.exe", "/v:" + d.Ip); }, false);
            Add(L.T("Apri la pagina web", "Open the web page"), d.HasPort(80) || d.HasPort(443),
                delegate { Run((d.HasPort(443) && !d.HasPort(80) ? "https://" : "http://") + d.Ip + "/", null); }, false);
            // le cartelle condivise anche in CorbolFile, se è installata
            if (d.HasPort(445) && !d.Self && Corbol.Link.FindExe("CorbolFile") != null)
                Add(L.T("Apri in CorbolFile", "Open in CorbolFile"), true, delegate
                {
                    if (demo) return;
                    try { Corbol.Link.Open("CorbolFile", new[] { "\\\\" + host }); }
                    catch (Exception e) { MessageBox.Show(this, e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                }, false);
            Add(L.T("Ping continuo", "Continuous ping"), !d.Self, delegate { Run("cmd.exe", "/k ping -t " + d.Ip); }, false);
            menu.Items.Add(new ToolStripSeparator());
            var known = Known(d);
            Add(L.T("Dai un nome...", "Name it..."), !scanning && (demo || netKey.Length > 0), delegate { Rename(d); }, false);
            Add(L.T("Dimentica questo dispositivo", "Forget this device"), !scanning && !demo && known != null && !d.Self, delegate { Forget(d); }, false);
            menu.Items.Add(new ToolStripSeparator());
            Add(L.T("Copia IP", "Copy IP"), true, delegate { CopyField(x => x.Ip.ToString()); }, false).ShortcutKeyDisplayString = "Ctrl+C";
            Add(L.T("Copia MAC", "Copy MAC"), d.Mac.Length > 0, delegate { CopyField(x => x.Mac); }, false);
            Add(L.T("Copia nome", "Copy name"), d.Name.Length > 0, delegate { CopyField(x => x.Name); }, false);
            Add(L.T("Copia riga", "Copy row"), true, delegate { CopyField(x => string.Join("\t", Row(list.SelectedItems[0]))); }, false);
        }

        // Un nome scelto dall'utente ("Stampante ufficio"): resta nel file dei dispositivi già visti, vuoto = torna il nome di rete
        void Rename(ScanDevice d)
        {
            var known = Known(d);
            string cur = known != null ? known.Label : "";
            string label = AskText(L.T("Dai un nome", "Name it"),
                L.F("Nome per {0} (vuoto = quello di rete):", "Name for {0} (empty = the network name):", d.Ip + (d.Name.Length > 0 ? ", " + NetScan.ShortName(d.Name) : "")), cur);
            if (label == null) return;
            if (demo) demoLabels[d.Ip.ToString()] = label.Trim();
            else NetDevices.SetLabel(netKey, d, label, DateTime.Now);
            Show(d);
        }

        void Forget(ScanDevice d)
        {
            if (MessageBox.Show(this, L.F("Dimenticare {0}? Alla prossima scansione risulterà nuovo.", "Forget {0}? It will show as new at the next scan.", NetDevices.Describe(d, Known(d).Label)),
                                Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK) return;
            NetDevices.Forget(netKey, NetDevices.DeviceKey(d));
            Show(d);
        }

        string AskText(string title, string prompt, string value)
        {
            using (var f = new Form
            {
                Text = title, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false,
                AutoScaleDimensions = new SizeF(96f, 96f), AutoScaleMode = AutoScaleMode.Dpi, Font = Font, BackColor = Color.White
            })
            {
                var lbl = new Label { Text = prompt, AutoSize = false, Location = new Point(16, 12), Size = new Size(380, 40) };
                var tb = new TextBox { Text = value, Location = new Point(16, 56), Size = new Size(380, 26), MaxLength = 60 };
                var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(200, 96), Size = new Size(96, 30) };
                var cancel = new Button { Text = L.T("Annulla", "Cancel"), DialogResult = DialogResult.Cancel, Location = new Point(300, 96), Size = new Size(96, 30) };
                f.Controls.AddRange(new Control[] { lbl, tb, ok, cancel });
                f.AcceptButton = ok;
                f.CancelButton = cancel;
                f.ClientSize = new Size(412, 140);
                f.Scale(new SizeF(UiFont.Scale, UiFont.Scale));
                return f.ShowDialog(this) == DialogResult.OK ? tb.Text.Trim() : null;
            }
        }

        // ---------- assistente AI ----------

        // L'elenco per l'assistente, in inglese (come gli altri dati che riceve)
        string AiText()
        {
            var sb = new StringBuilder();
            var net = Net();
            if (net != null) sb.AppendLine("Network: " + net.Adapter + ", this PC is " + net.Local + "/" + net.Prefix + (net.Gateway != null ? ", router " + net.Gateway : "") + ".");
            sb.AppendLine("Scan: " + lblStatus.Text);
            if (firstScan) sb.AppendLine("This was the first scan of this network, so no device can be marked as new yet.");
            sb.AppendLine();
            sb.AppendLine("Devices (IP | name | name given by the user | type guessed by CorbolIp | manufacturer from MAC | MAC | ping reply | open services | first seen | new):");
            foreach (ListViewItem it in list.Items)
            {
                var d = it.Tag as ScanDevice;
                if (d == null) continue;
                var known = Known(d);
                List<int> ports;
                lock (d.Ports) ports = d.Ports.ToList();
                sb.AppendLine(string.Join(" | ", new[]
                {
                    d.Ip.ToString() + (d.Self ? " (this PC)" : d.Router ? " (router)" : ""),
                    d.Name.Length > 0 ? d.Name : "-",
                    known != null && known.Label.Length > 0 ? known.Label : "-",
                    d.Kind.ToString(),
                    d.Vendor.Length > 0 ? d.Vendor : d.RandomMac ? "random MAC (privacy)" : "unknown",
                    d.Mac.Length > 0 ? d.Mac : "-",
                    d.Self ? "-" : d.Rtt >= 0 ? d.Rtt + " ms" : "no ping reply (found with ARP)",
                    ports.Count > 0 ? string.Join(", ", ports.Select(p => p + (p == 445 ? " SMB" : p == 3389 ? " RDP" : p == 22 ? " SSH" : p == 80 ? " HTTP" : p == 443 ? " HTTPS" : p == 9100 || p == 631 ? " printing" : ""))) : "-",
                    known != null && known.First > DateTime.MinValue ? known.First.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) : "-",
                    newKeys.Contains(NetDevices.DeviceKey(d)) ? "NEW" : "-"
                }));
            }
            return sb.ToString();
        }

        // Da nascondere con l'anonimizzazione: i MAC (identificano i dispositivi) e i nomi dati dall'utente (spesso nomi di persone)
        List<KeyValuePair<string, string>> AnonValues()
        {
            var res = new List<KeyValuePair<string, string>>();
            foreach (ListViewItem it in list.Items)
            {
                var d = it.Tag as ScanDevice;
                if (d == null) continue;
                var known = Known(d);
                if (known != null && known.Label.Length > 0) res.Add(new KeyValuePair<string, string>(known.Label, "DEVICE_NAME"));
                if (d.Self && d.Name.Length > 0) res.Add(new KeyValuePair<string, string>(d.Name, "PC"));
                if (d.Mac.Length > 0) res.Add(new KeyValuePair<string, string>(d.Mac, "MAC"));
            }
            return res;
        }

        ToolStripMenuItem Add(string text, bool enabled, EventHandler click, bool bold)
        {
            var m = new ToolStripMenuItem(text, null, click) { Enabled = enabled };
            if (bold && enabled) m.Font = new Font(m.Font, FontStyle.Bold);
            menu.Items.Add(m);
            return m;
        }

        // Nome da usare per \\PC: quello NetBIOS o DNS se c'è (le condivisioni si aprono meglio per nome), altrimenti l'IP
        static string Host(ScanDevice d)
        {
            string n = NetScan.ShortName(d.Name);
            return n.Length > 0 && n != d.Ip.ToString() ? n : d.Ip.ToString();
        }

        // Doppio clic / Invio: cartelle condivise, altrimenti pagina web, altrimenti Desktop remoto
        void DefaultAction()
        {
            var d = Selected();
            if (d == null || d.Self) return;
            if (d.HasPort(445)) Run("explorer.exe", "\\\\" + Host(d));
            else if (d.HasPort(80) || d.HasPort(443)) Run((d.HasPort(443) && !d.HasPort(80) ? "https://" : "http://") + d.Ip + "/", null);
            else if (d.HasPort(3389)) Run("mstsc.exe", "/v:" + d.Ip);
        }

        void Run(string file, string args)
        {
            if (demo) return;
            try { Process.Start(new ProcessStartInfo(file, args ?? "") { UseShellExecute = true }); }
            catch (Exception e) { MessageBox.Show(this, e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        void CopyField(Func<ScanDevice, string> get)
        {
            var d = Selected();
            if (d == null) return;
            string s = get(d);
            if (string.IsNullOrEmpty(s)) return;
            try { Clipboard.SetText(s); } catch { }
        }

        static IEnumerable<string> Row(ListViewItem it)
        {
            return it.SubItems.Cast<ListViewItem.ListViewSubItem>().Select(s => s.Text);
        }

        // Copia tutto: una tabella separata da tabulazioni (si incolla in Excel, CorbolCalc, "Apri in")
        string ListText()
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join("\t", list.Columns.Cast<ColumnHeader>().Select(c => c.Text)));
            foreach (ListViewItem it in list.Items) sb.AppendLine(string.Join("\t", Row(it)));
            return sb.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n");
        }

        // Ordina per colonna: IP e risposta come numeri, il resto come testo
        class Sorter : IComparer
        {
            readonly int col;
            readonly bool desc;
            public Sorter(int col, bool desc) { this.col = col; this.desc = desc; }
            public int Compare(object x, object y)
            {
                var a = (ListViewItem)x;
                var b = (ListViewItem)y;
                var da = a.Tag as ScanDevice;
                var db = b.Tag as ScanDevice;
                int r;
                if (da != null && db != null && col == 1) r = NetScan.ToUint(da.Ip).CompareTo(NetScan.ToUint(db.Ip));
                else if (da != null && db != null && col == 5) r = (da.Rtt < 0 ? int.MaxValue : da.Rtt).CompareTo(db.Rtt < 0 ? int.MaxValue : db.Rtt);
                else
                {
                    r = string.Compare(a.SubItems[col].Text, b.SubItems[col].Text, StringComparison.CurrentCultureIgnoreCase);
                    if (r == 0 && da != null && db != null) r = NetScan.ToUint(da.Ip).CompareTo(NetScan.ToUint(db.Ip));
                }
                return desc ? -r : r;
            }
        }

        // ---------- icone per tipo: simboli di Segoe Fluent Icons (Windows 11) o Segoe MDL2 Assets (Windows 10) ----------
        static string iconFont;

        static string IconFont()
        {
            if (iconFont != null) return iconFont;
            iconFont = "";
            using (var fonts = new InstalledFontCollection())
                foreach (var name in new[] { "Segoe Fluent Icons", "Segoe MDL2 Assets" })
                    if (fonts.Families.Any(f => f.Name == name)) { iconFont = name; break; }
            return iconFont;
        }

        static char Glyph(DeviceKind k, out Color c)
        {
            switch (k)
            {
                case DeviceKind.ThisPc: c = Color.FromArgb(0, 120, 212); return '';     // portatile
                case DeviceKind.Router: c = Color.FromArgb(0, 120, 212); return '';     // Wi-Fi
                case DeviceKind.WindowsPc: c = Color.FromArgb(50, 50, 50); return '';   // PC
                case DeviceKind.Server: c = Color.FromArgb(50, 50, 50); return '';      // prompt dei comandi
                case DeviceKind.Printer: c = Color.FromArgb(90, 90, 90); return '';     // stampante
                case DeviceKind.Nas: c = Color.FromArgb(90, 90, 90); return '';         // disco
                case DeviceKind.Phone: c = Color.FromArgb(16, 124, 16); return '';      // telefono
                case DeviceKind.Media: c = Color.FromArgb(135, 100, 184); return '';    // TV
                case DeviceKind.Iot: c = Color.FromArgb(202, 80, 16); return '';        // lampadina
                case DeviceKind.Camera: c = Color.FromArgb(90, 90, 90); return '';      // fotocamera
                case DeviceKind.Voip: c = Color.FromArgb(16, 124, 16); return '';       // telefono fisso
                case DeviceKind.Console: c = Color.FromArgb(135, 100, 184); return '';  // controller
                case DeviceKind.Virtual: c = Color.FromArgb(90, 90, 90); return '';     // schermo
                case DeviceKind.Network: c = Color.FromArgb(0, 120, 212); return '';    // rete
                case DeviceKind.Web: c = Color.FromArgb(0, 120, 212); return '';        // globo
                default: c = Color.FromArgb(150, 150, 150); return '';                  // punto di domanda
            }
        }

        static Bitmap KindIcon(DeviceKind k, int size)
        {
            var bmp = new Bitmap(size, size);
            Color c;
            char g = Glyph(k, out c);
            using (var gr = Graphics.FromImage(bmp))
            {
                gr.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                string font = IconFont();
                using (var br = new SolidBrush(c))
                {
                    if (font.Length > 0)
                        using (var f = new Font(font, size * 0.62f, GraphicsUnit.Pixel))
                        using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                            gr.DrawString(g.ToString(), f, br, new RectangleF(0, 0, size, size), sf);
                    else
                    {
                        gr.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        gr.FillEllipse(br, size / 4f, size / 4f, size / 2f, size / 2f);
                    }
                }
            }
            return bmp;
        }

        // ---------- modalità demo: dati di esempio per gli screenshot ----------
        static List<ScanNet> DemoNets()
        {
            var n = new ScanNet { Adapter = "Wi-Fi", Local = IPAddress.Parse("192.168.1.50"), Mask = IPAddress.Parse("255.255.255.0"),
                                  Gateway = IPAddress.Parse("192.168.1.1"), Prefix = 24 };
            uint f, l;
            bool tr;
            NetScan.Range(NetScan.ToUint(n.Local), 24, out f, out l, out tr);
            n.First = f; n.Last = l;
            return new List<ScanNet> { n };
        }

        void FillDemo(ScanNet net)
        {
            var demoList = new[]
            {
                D("192.168.1.1", "fritz.box", "3C:A6:2F:4E:10:22", 2, true, false, 80, 443),
                D("192.168.1.50", "PC-STUDIO", "A4:4E:31:8B:22:10", 0, false, true, 445),
                D("192.168.1.12", "UFFICIO-PC", "00:1B:21:5A:33:91", 3, false, false, 445, 3389),
                D("192.168.1.20", "DiskStation", "00:11:32:7C:AA:05", 1, false, false, 445, 22, 443),
                D("192.168.1.31", "EPSON5B1C2D", "E0:BB:9E:5B:1C:2D", 6, false, false, 80, 443, 9100, 631),
                D("192.168.1.40", "LGwebOSTV", "4C:BC:E9:12:34:56", 9, false, false),
                D("192.168.1.42", "Google-Home-Mini", "00:F6:20:B2:42:96", 14, false, false),
                D("192.168.1.55", "iPhone-di-Anna", "6A:1F:22:90:3B:7E", 48, false, false),
                D("192.168.1.61", "shelly-plug", "84:CC:A8:01:9F:3A", 11, false, false, 80),
                D("192.168.1.77", "", "B8:27:EB:44:21:0C", -1, false, false, 22),
            };
            // un nome dato dall'utente e un dispositivo nuovo, per mostrare come appaiono
            if (!demoLabels.ContainsKey("192.168.1.77")) demoLabels["192.168.1.77"] = L.T("Raspberry del garage", "Garage Raspberry");
            newKeys.Add("84:CC:A8:01:9F:3A");
            foreach (var d in demoList) Show(d);
            Finished(null);
            lblStatus.Text = L.F("{0} dispositivi trovati in {1:0.0} s  ·  {2}", "{0} devices found in {1:0.0} s  ·  {2}", list.Items.Count, 2.4, "10:30") +
                             "  ·  " + NewText(newKeys.Count);
        }

        static ScanDevice D(string ip, string name, string mac, int rtt, bool router, bool self, params int[] ports)
        {
            var d = new ScanDevice { Ip = IPAddress.Parse(ip), Name = name, NameFrom = self ? "pc" : name.Length > 0 ? "dns" : "", Mac = mac, Rtt = rtt, Router = router, Self = self };
            string hint;
            d.Vendor = NetScan.Vendor(mac, out hint);
            d.Hint = hint;
            d.RandomMac = NetScan.IsRandomMac(mac);
            d.Ports.AddRange(ports);
            d.Kind = NetScan.Classify(d);
            return d;
        }
    }
}
