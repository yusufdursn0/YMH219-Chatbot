namespace Chatbot
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            mnuDosya = new ToolStripMenuItem();
            mnuKaydet = new ToolStripMenuItem();
            mnuAc = new ToolStripMenuItem();
            mnuTemizle = new ToolStripMenuItem();
            mnuAyrac = new ToolStripSeparator();
            mnuCikis = new ToolStripMenuItem();
            grpAyarlar = new GroupBox();
            lblModel = new Label();
            cmbModel = new ComboBox();
            btnYenile = new Button();
            lblRol = new Label();
            cmbRol = new ComboBox();
            lblSistem = new Label();
            txtSistem = new TextBox();
            rtbSohbet = new RichTextBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            btnIptal = new Button();
            btnTemizle = new Button();
            statusStrip = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            prgIstek = new ToolStripProgressBar();
            menuStrip.SuspendLayout();
            grpAyarlar.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // menuStrip
            //
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuDosya });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(820, 24);
            //
            // mnuDosya
            //
            mnuDosya.DropDownItems.AddRange(new ToolStripItem[] { mnuKaydet, mnuAc, mnuTemizle, mnuAyrac, mnuCikis });
            mnuDosya.Name = "mnuDosya";
            mnuDosya.Text = "&Dosya";
            //
            // mnuKaydet
            //
            mnuKaydet.Name = "mnuKaydet";
            mnuKaydet.ShortcutKeys = Keys.Control | Keys.S;
            mnuKaydet.Text = "Sohbeti Kaydet...";
            mnuKaydet.Click += mnuKaydet_Click;
            //
            // mnuAc
            //
            mnuAc.Name = "mnuAc";
            mnuAc.ShortcutKeys = Keys.Control | Keys.O;
            mnuAc.Text = "Sohbet Ac...";
            mnuAc.Click += mnuAc_Click;
            //
            // mnuTemizle
            //
            mnuTemizle.Name = "mnuTemizle";
            mnuTemizle.Text = "Sohbeti Temizle";
            mnuTemizle.Click += mnuTemizle_Click;
            //
            // mnuCikis
            //
            mnuCikis.Name = "mnuCikis";
            mnuCikis.Text = "Cikis";
            mnuCikis.Click += mnuCikis_Click;
            //
            // grpAyarlar
            //
            grpAyarlar.Controls.Add(lblModel);
            grpAyarlar.Controls.Add(cmbModel);
            grpAyarlar.Controls.Add(btnYenile);
            grpAyarlar.Controls.Add(lblRol);
            grpAyarlar.Controls.Add(cmbRol);
            grpAyarlar.Controls.Add(lblSistem);
            grpAyarlar.Controls.Add(txtSistem);
            grpAyarlar.Location = new Point(12, 30);
            grpAyarlar.Name = "grpAyarlar";
            grpAyarlar.Size = new Size(796, 88);
            grpAyarlar.Text = "Ayarlar";
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.Location = new Point(10, 26);
            lblModel.Name = "lblModel";
            lblModel.Text = "Model:";
            //
            // cmbModel
            //
            cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModel.Location = new Point(70, 22);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new Size(200, 23);
            cmbModel.SelectedIndexChanged += cmbModel_SelectedIndexChanged;
            //
            // btnYenile
            //
            btnYenile.Location = new Point(276, 21);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(70, 25);
            btnYenile.Text = "Yenile";
            btnYenile.Click += btnYenile_Click;
            //
            // lblRol
            //
            lblRol.AutoSize = true;
            lblRol.Location = new Point(370, 26);
            lblRol.Name = "lblRol";
            lblRol.Text = "Bot rolu:";
            //
            // cmbRol
            //
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.Location = new Point(430, 22);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(200, 23);
            cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;
            //
            // lblSistem
            //
            lblSistem.AutoSize = true;
            lblSistem.Location = new Point(10, 58);
            lblSistem.Name = "lblSistem";
            lblSistem.Text = "Talimat:";
            //
            // txtSistem
            //
            txtSistem.Location = new Point(70, 54);
            txtSistem.Name = "txtSistem";
            txtSistem.Size = new Size(716, 23);
            //
            // rtbSohbet
            //
            rtbSohbet.BackColor = Color.White;
            rtbSohbet.Font = new Font("Segoe UI", 10F);
            rtbSohbet.Location = new Point(12, 126);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new Size(796, 360);
            //
            // txtMesaj
            //
            txtMesaj.Font = new Font("Segoe UI", 10F);
            txtMesaj.Location = new Point(12, 494);
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.ScrollBars = ScrollBars.Vertical;
            txtMesaj.Size = new Size(600, 70);
            txtMesaj.KeyDown += txtMesaj_KeyDown;
            //
            // btnGonder
            //
            btnGonder.Enabled = false;
            btnGonder.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnGonder.Location = new Point(620, 494);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(90, 34);
            btnGonder.Text = "Gonder";
            btnGonder.Click += btnGonder_Click;
            //
            // btnIptal
            //
            btnIptal.Enabled = false;
            btnIptal.Location = new Point(620, 530);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(90, 34);
            btnIptal.Text = "Iptal";
            btnIptal.Click += btnIptal_Click;
            //
            // btnTemizle
            //
            btnTemizle.Location = new Point(716, 494);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(92, 70);
            btnTemizle.Text = "Sohbeti Temizle";
            btnTemizle.Click += btnTemizle_Click;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum, prgIstek });
            statusStrip.Location = new Point(0, 572);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(820, 22);
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Spring = true;
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            // prgIstek
            //
            prgIstek.MarqueeAnimationSpeed = 30;
            prgIstek.Name = "prgIstek";
            prgIstek.Size = new Size(120, 16);
            prgIstek.Style = ProgressBarStyle.Marquee;
            prgIstek.Visible = false;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 594);
            Controls.Add(grpAyarlar);
            Controls.Add(rtbSohbet);
            Controls.Add(txtMesaj);
            Controls.Add(btnGonder);
            Controls.Add(btnIptal);
            Controls.Add(btnTemizle);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Chatbot (Ollama)";
            Load += MainForm_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            grpAyarlar.ResumeLayout(false);
            grpAyarlar.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuDosya;
        private ToolStripMenuItem mnuKaydet;
        private ToolStripMenuItem mnuAc;
        private ToolStripMenuItem mnuTemizle;
        private ToolStripSeparator mnuAyrac;
        private ToolStripMenuItem mnuCikis;
        private GroupBox grpAyarlar;
        private Label lblModel;
        private ComboBox cmbModel;
        private Button btnYenile;
        private Label lblRol;
        private ComboBox cmbRol;
        private Label lblSistem;
        private TextBox txtSistem;
        private RichTextBox rtbSohbet;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Button btnIptal;
        private Button btnTemizle;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;
        private ToolStripProgressBar prgIstek;
    }
}
