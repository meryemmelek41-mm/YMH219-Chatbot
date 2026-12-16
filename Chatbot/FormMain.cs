using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chatbot
{
    public partial class FormMain : Form
    {
        private readonly ChatServisi _chatServisi;

        public FormMain()
        {
            InitializeComponent();
            _chatServisi = new ChatServisi();

            _chatServisi.OnDurumDegisti += (msg) => SafeInvoke(() => lblStatus.Text = msg);
            _chatServisi.OnHata += (msg) => SafeInvoke(() =>
            {
                lblStatus.Text = "⚠ " + msg;
                EkranaSistemMesajiYaz($"⚠ Hata: {msg}", Color.Firebrick);
                MessageBox.Show(msg, "Bağlantı / Servis Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });

            WireEvents();
            EkranaSistemMesajiYaz("Merhaba! Bir mesaj yazarak LLM sohbet botuyla konuşmaya başlayabilirsiniz.", Color.DimGray);
        }

        private void WireEvents()
        {
            btnGonder.Click  += async (s, e) => await GonderAsync();
            btnTemizle.Click += (s, e) =>
            {
                _chatServisi.GecmisiTemizle();
                rtbSohbet.Clear();
                EkranaSistemMesajiYaz("Sohbet geçmişi temizlendi. Yeni konuşma başlatıldı.", Color.DimGray);
            };
            btnKaydet.Click  += BtnKaydet_Click;
            btnYukle.Click   += BtnYukle_Click;

            txtMesaj.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && !e.Shift)
                {
                    e.SuppressKeyPress = true;
                    await GonderAsync();
                }
            };

            this.FormClosing += (s, e) => _chatServisi.Dispose();
        }

        private async Task GonderAsync()
        {
            string metin = txtMesaj.Text.Trim();
            if (string.IsNullOrEmpty(metin)) return;

            _chatServisi.SeciliModel     = cmbModel.Text.Trim();
            _chatServisi.EndpointUrl     = txtEndpoint.Text.Trim();
            _chatServisi.SistemTalimati  = txtSistem.Text.Trim();
            _chatServisi.OpenAiUyumluMod = _chatServisi.EndpointUrl.Contains("/v1/chat/completions", StringComparison.OrdinalIgnoreCase);

            txtMesaj.Clear();
            btnGonder.Enabled = false;
            btnGonder.Text    = "⏳ Yanıt...";

            EkranaMesajEkle(new SohbetMesaji("user", metin));

            try
            {
                var yanit = await _chatServisi.MesajGonderAsync(metin);
                if (yanit != null)
                {
                    EkranaMesajEkle(yanit);
                }
            }
            finally
            {
                btnGonder.Enabled = true;
                btnGonder.Text    = "📤 Gönder";
                txtMesaj.Focus();
            }
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (_chatServisi.Gecmis.Count == 0)
            {
                MessageBox.Show("Kaydedilecek sohbet geçmişi yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new SaveFileDialog
            {
                Filter   = "JSON Dosyası (*.json)|*.json",
                FileName = $"sohbet_gecmisi_{DateTime.Now:yyyyMMdd_HHmmss}.json",
                Title    = "Sohbet Geçmişini Kaydet"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
                _chatServisi.GecmisiKaydet(dlg.FileName);
        }

        private void BtnYukle_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "JSON Dosyası (*.json)|*.json",
                Title  = "Sohbet Geçmişi Yükle"
            };

            if (dlg.ShowDialog() == DialogResult.OK && _chatServisi.GecmisiYukle(dlg.FileName))
            {
                rtbSohbet.Clear();
                foreach (var m in _chatServisi.Gecmis)
                    EkranaMesajEkle(m);
            }
        }

        private void EkranaMesajEkle(SohbetMesaji m)
        {
            bool kullanici = m.Rol == "user";
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionColor = kullanici ? Color.FromArgb(63, 81, 181) : Color.FromArgb(0, 121, 107);
            rtbSohbet.SelectionFont  = new Font(rtbSohbet.Font, FontStyle.Bold);
            rtbSohbet.AppendText($"[{m.Zaman:HH:mm:ss}] {m.GetGorunenEtiket()}:\n");

            rtbSohbet.SelectionColor = Color.Black;
            rtbSohbet.SelectionFont  = new Font(rtbSohbet.Font, FontStyle.Regular);
            rtbSohbet.AppendText($"{m.Icerik}\n\n");
            rtbSohbet.ScrollToCaret();
        }

        private void EkranaSistemMesajiYaz(string msg, Color renk)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionColor = renk;
            rtbSohbet.SelectionFont  = new Font(rtbSohbet.Font, FontStyle.Italic);
            rtbSohbet.AppendText($"{msg}\n\n");
            rtbSohbet.ScrollToCaret();
        }

        private void SafeInvoke(Action action)
        {
            if (InvokeRequired) Invoke(action);
            else action();
        }
    }
}
