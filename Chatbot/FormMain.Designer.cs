namespace Chatbot
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpAyarlar     = new System.Windows.Forms.GroupBox();
            this.lblModel       = new System.Windows.Forms.Label();
            this.cmbModel       = new System.Windows.Forms.ComboBox();
            this.lblEndpoint    = new System.Windows.Forms.Label();
            this.txtEndpoint    = new System.Windows.Forms.TextBox();
            this.lblSistem      = new System.Windows.Forms.Label();
            this.txtSistem      = new System.Windows.Forms.TextBox();
            this.rtbSohbet      = new System.Windows.Forms.RichTextBox();
            this.txtMesaj       = new System.Windows.Forms.TextBox();
            this.btnGonder      = new System.Windows.Forms.Button();
            this.btnTemizle     = new System.Windows.Forms.Button();
            this.btnKaydet      = new System.Windows.Forms.Button();
            this.btnYukle       = new System.Windows.Forms.Button();
            this.pnlStatus      = new System.Windows.Forms.Panel();
            this.lblStatus      = new System.Windows.Forms.Label();
            this.lblStudent     = new System.Windows.Forms.Label();

            this.SuspendLayout();

            // ===== Ayarlar GroupBox =====
            this.grpAyarlar.Text     = "LLM Model ve Sistem Talimatı (Bağlam Ayarları)";
            this.grpAyarlar.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpAyarlar.Location = new System.Drawing.Point(14, 10);
            this.grpAyarlar.Size     = new System.Drawing.Size(872, 100);

            this.lblModel.Text     = "Model:";
            this.lblModel.Font     = new System.Drawing.Font("Segoe UI", 9F);
            this.lblModel.Location = new System.Drawing.Point(12, 26);
            this.lblModel.Size     = new System.Drawing.Size(50, 22);

            this.cmbModel.Location = new System.Drawing.Point(65, 23);
            this.cmbModel.Size     = new System.Drawing.Size(170, 26);
            this.cmbModel.Font     = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbModel.Items.AddRange(new object[] { "llama3.2", "mistral", "gemma2", "qwen2.5", "gpt-4o-mini" });
            this.cmbModel.SelectedIndex = 0;

            this.lblEndpoint.Text     = "API URL:";
            this.lblEndpoint.Font     = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEndpoint.Location = new System.Drawing.Point(250, 26);
            this.lblEndpoint.Size     = new System.Drawing.Size(60, 22);

            this.txtEndpoint.Location = new System.Drawing.Point(314, 23);
            this.txtEndpoint.Size     = new System.Drawing.Size(544, 24);
            this.txtEndpoint.Font     = new System.Drawing.Font("Consolas", 9F);
            this.txtEndpoint.Text     = "http://localhost:11434/api/chat";

            this.lblSistem.Text     = "Sistem Rolü:";
            this.lblSistem.Font     = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSistem.Location = new System.Drawing.Point(12, 62);
            this.lblSistem.Size     = new System.Drawing.Size(82, 22);

            this.txtSistem.Location = new System.Drawing.Point(98, 59);
            this.txtSistem.Size     = new System.Drawing.Size(760, 24);
            this.txtSistem.Font     = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSistem.Text     = "Sen YMH219 Nesne Tabanlı Programlama dersi için yardımcı bir C# ve yazılım asistanısın. Kısa, net ve Türkçe yanıt ver.";

            this.grpAyarlar.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblModel, this.cmbModel, this.lblEndpoint, this.txtEndpoint,
                this.lblSistem, this.txtSistem
            });

            // ===== Sohbet Alanı =====
            this.rtbSohbet.Location    = new System.Drawing.Point(14, 118);
            this.rtbSohbet.Size        = new System.Drawing.Size(872, 345);
            this.rtbSohbet.Font        = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rtbSohbet.ReadOnly    = true;
            this.rtbSohbet.BackColor   = System.Drawing.Color.White;
            this.rtbSohbet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // ===== Mesaj Giriş & Butonlar =====
            this.txtMesaj.Location        = new System.Drawing.Point(14, 474);
            this.txtMesaj.Size            = new System.Drawing.Size(732, 36);
            this.txtMesaj.Font            = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMesaj.PlaceholderText = "Mesajınızı yazın ve Enter'a basın...";

            this.btnGonder.Text      = "📤 Gönder";
            this.btnGonder.Location  = new System.Drawing.Point(756, 473);
            this.btnGonder.Size      = new System.Drawing.Size(130, 36);
            this.btnGonder.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGonder.BackColor = System.Drawing.Color.FromArgb(63, 81, 181);
            this.btnGonder.ForeColor = System.Drawing.Color.White;
            this.btnGonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGonder.Cursor    = System.Windows.Forms.Cursors.Hand;

            this.btnKaydet.Text      = "💾 Geçmişi Kaydet (.json)";
            this.btnKaydet.Location  = new System.Drawing.Point(14, 518);
            this.btnKaydet.Size      = new System.Drawing.Size(200, 32);
            this.btnKaydet.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Cursor    = System.Windows.Forms.Cursors.Hand;

            this.btnYukle.Text      = "📂 Geçmişi Yükle";
            this.btnYukle.Location  = new System.Drawing.Point(224, 518);
            this.btnYukle.Size      = new System.Drawing.Size(160, 32);
            this.btnYukle.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.btnYukle.BackColor = System.Drawing.Color.FromArgb(230, 232, 245);
            this.btnYukle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYukle.Cursor    = System.Windows.Forms.Cursors.Hand;

            this.btnTemizle.Text      = "🧹 Sohbeti Temizle";
            this.btnTemizle.Location  = new System.Drawing.Point(726, 518);
            this.btnTemizle.Size      = new System.Drawing.Size(160, 32);
            this.btnTemizle.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Cursor    = System.Windows.Forms.Cursors.Hand;

            // ===== Durum Çubuğu =====
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(63, 81, 181);
            this.pnlStatus.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatus.Height    = 28;

            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.Location  = new System.Drawing.Point(8, 5);
            this.lblStatus.Size      = new System.Drawing.Size(540, 18);
            this.lblStatus.Text      = "Hazır — Yerel Ollama (http://localhost:11434/api/chat)";

            this.lblStudent.ForeColor = System.Drawing.Color.White;
            this.lblStudent.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStudent.Dock      = System.Windows.Forms.DockStyle.Right;
            this.lblStudent.Width     = 320;
            this.lblStudent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblStudent.Text      = "Meryem Melek Şimşek | 250541017  ";

            this.pnlStatus.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblStatus, this.lblStudent
            });

            // ===== Form =====
            this.ClientSize    = new System.Drawing.Size(900, 590);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.grpAyarlar, this.rtbSohbet, this.txtMesaj, this.btnGonder,
                this.btnKaydet, this.btnYukle, this.btnTemizle, this.pnlStatus
            });
            this.Name          = "FormMain";
            this.Text          = "YMH219 - LLM ile Sohbet Botu (Chatbot) | Meryem Melek Şimşek";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor     = System.Drawing.Color.WhiteSmoke;
            this.MinimumSize   = new System.Drawing.Size(916, 625);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox    grpAyarlar;
        private System.Windows.Forms.Label       lblModel, lblEndpoint, lblSistem;
        private System.Windows.Forms.ComboBox    cmbModel;
        private System.Windows.Forms.TextBox     txtEndpoint, txtSistem, txtMesaj;
        private System.Windows.Forms.RichTextBox rtbSohbet;
        private System.Windows.Forms.Button      btnGonder, btnTemizle, btnKaydet, btnYukle;
        private System.Windows.Forms.Panel       pnlStatus;
        private System.Windows.Forms.Label       lblStatus, lblStudent;
    }
}
