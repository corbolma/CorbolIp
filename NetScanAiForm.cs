// Assistente AI per "Dispositivi in rete": riceve l'elenco della scansione e risponde a domande come
// "cos'è questo dispositivo?" o "c'è qualcuno di sconosciuto in rete?". Si apre dal pulsante della finestra
// Dispositivi in rete con i dati di quel momento; con l'anonimizzazione i MAC, il nome del PC e i nomi dati
// dall'utente diventano segnaposti. I pulsanti, lo streaming e "Cosa viene inviato" sono in AiChat.cs.
// Compatibile con il compilatore csc di .NET Framework 4.x (C# 5).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Corbol;

namespace CorbolIp
{
    class NetScanAiForm : AiChatForm
    {
        static NetScanAiForm open;

        public static void ShowOnce(Icon icon, string data, List<KeyValuePair<string, string>> anonValues)
        {
            // dati nuovi: la conversazione ricomincia (a meno che l'assistente stia ancora scrivendo)
            if (open != null && !open.IsDisposed && open.aiCts == null) open.Close();
            if (open == null || open.IsDisposed) open = new NetScanAiForm(icon, data, anonValues);
            open.Show();
            open.WindowState = FormWindowState.Normal;
            open.Activate();
        }

        readonly string data;
        readonly List<KeyValuePair<string, string>> anonValues;
        readonly Label lblStatus;

        NetScanAiForm(Icon icon, string data, List<KeyValuePair<string, string>> anonValues)
        {
            this.data = data;
            this.anonValues = anonValues;
            Text = L.T("Assistente - Dispositivi in rete - CorbolIp", "Assistant - Network devices - CorbolIp");
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            AutoScaleMode = AutoScaleMode.None;   // scala calcolata qui, come nello Storico rete
            Font = new Font("Segoe UI", UiFont.Pt);
            BackColor = Color.White;
            if (icon != null) Icon = icon;

            const int W = 620;
            var lblIntro = new Label
            {
                Text = L.T("Chiedi all'assistente dei dispositivi trovati, ad esempio \"cos'è il dispositivo .5?\" o \"c'è qualcuno di sconosciuto in rete?\".",
                           "Ask the assistant about the devices found, for example \"what is the .5 device?\" or \"is there anyone unknown on the network?\"."),
                AutoSize = false, Location = new Point(16, 12), Size = new Size(W, 40), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(lblIntro);
            ai = true;
            int by = AddAiControls(58, W, L.T("Chi c'è in rete?", "Who is on the network?"), 160, 260);
            txtAi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtQuestion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAsk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lnkSent.Location = new Point(16, by + 5);
            lnkSent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatus = new Label { AutoSize = false, AutoEllipsis = true, Location = new Point(190, by + 5), Size = new Size(W - 330, 22), ForeColor = Color.DimGray,
                                    Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            var btnClose = new Button { Text = L.T("Chiudi", "Close"), Size = new Size(90, 30), Location = new Point(16 + W - 90, by), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            btnClose.Click += delegate { Close(); };
            CancelButton = btnClose;
            var btnHelp = Help.Button(this, Help.Devices, new Point(16 + W - 128, by));
            btnHelp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Controls.AddRange(new Control[] { lblStatus, btnClose, btnHelp });

            var anchors = Controls.Cast<Control>().ToDictionary(c => c, c => c.Anchor);
            float k = UiFont.Scale * ScreenDpi() / 96f;
            foreach (Control c in Controls) { c.Anchor = AnchorStyles.Top | AnchorStyles.Left; c.Scale(new SizeF(k, k)); }
            ClientSize = new Size((int)Math.Round((W + 32) * k), (int)Math.Round((by + 44) * k));
            foreach (var kv in anchors) kv.Key.Anchor = kv.Value;
            MinimumSize = Size;
            var wa = Screen.FromPoint(Cursor.Position).WorkingArea;
            if (Height > wa.Height) { MinimumSize = new Size(Width, wa.Height); Height = wa.Height; }
            SetAiButtons(true);
            ResetConversation(true);
            Shown += delegate { ActiveControl = txtQuestion; };
        }

        protected override void OnTicketReady()
        {
            try { Clipboard.SetText(Crlf(ticketText.Trim() + "\n\n----------\n" + data)); } catch { }
            lblStatus.Text = L.T("Segnalazione copiata negli appunti, con l'elenco dei dispositivi.", "Support request copied to the clipboard, with the device list.");
        }

        protected override string AiData() { return data; }
        protected override string DataIntro { get { return "Devices found by a scan of my local network:"; } }
        protected override string ExplainHeader { get { return L.T("Chi c'è in rete", "Who is on the network"); } }
        protected override string ExplainLogTitle { get { return L.T("Dispositivi in rete secondo l'assistente", "Network devices according to the assistant"); } }
        protected override string ReportName { get { return "the device list"; } }

        protected override string SystemPrompt(bool tools)
        {
            return "You are the network assistant built into CorbolIp, a small network widget for Windows. The first message lists the devices " +
                   "that CorbolIp found on the user's local network: IP, name (from DNS or NetBIOS), a name the user may have given, the type " +
                   "CorbolIp guessed, the manufacturer from the MAC address (a small built-in table: \"unknown\" often only means the table does not " +
                   "have it), whether the MAC is random (phones and some PCs use a random MAC for privacy on Wi-Fi), ping reply time, open services " +
                   "among a few fixed ports (SMB file sharing, RDP, SSH, HTTP/HTTPS, printing), when it was first seen and whether it is NEW (never " +
                   "seen before on this network). Help a non-technical user understand what each device probably is, which ones are worth a check " +
                   "and how to find out (the device list in the router's web page, the name on the device label, turning a device off and scanning " +
                   "again). Be calm: most unknown devices are phones, TVs, speakers, smart plugs and similar. Point out real risks only when the data " +
                   "shows them (for example file sharing or Remote Desktop open on an unknown device). Never help to access, attack or break into " +
                   "devices the user does not own. Keep answers short (under about 200 words) unless the user asks for more. " +
                   Common + (tools ? " " + ToolsHelp : "") + " Answer in " + LangName() + ".";
        }

        protected override string ExplainRequest
        {
            get
            {
                return "Tell me who is on my network: group the devices by what they probably are, point out the new or unknown ones and " +
                       "anything worth checking, and how to check it. Keep it under about 200 words.";
            }
        }

        protected override Anonymizer BuildAnon()
        {
            var a = AiSettings.NewAnonymizer();
            foreach (var kv in anonValues) a.Add(kv.Key, kv.Value);
            try { a.Add(Environment.MachineName, "PC"); a.Add(Environment.UserName, "USER"); } catch { }
            NetStats.AddPrivateNames(a);
            return a;
        }
    }
}
