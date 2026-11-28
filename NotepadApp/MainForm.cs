using System.Diagnostics;

namespace NotepadApp
{
    /// <summary>
    /// Uygulamanın ana penceresi. Arayüz Designer yerine kodla oluşturulur,
    /// böylece tüm kontroller ve olaylar tek dosyada okunabilir.
    /// </summary>
    public class MainForm : Form
    {
        private const string UygulamaAdi = "YMH219 Not Defteri";

        private readonly NotDeposu depo = new NotDeposu();
        private Not? seciliNot;            // null ise "yeni not" modundayız
        private bool degisiklikVar;        // editörde kaydedilmemiş değişiklik var mı
        private bool alanlarDolduruluyor;  // kod alanları doldururken TextChanged'i yok saymak için
        private bool listeYenileniyor;     // liste yenilenirken SelectedIndexChanged'i yok saymak için

        // ---- Kontroller ----
        private readonly SplitContainer bolme = new SplitContainer();
        private readonly TextBox txtArama = new TextBox();
        private readonly ListBox lstNotlar = new ListBox();
        private readonly TextBox txtBaslik = new TextBox();
        private readonly TextBox txtKategori = new TextBox();
        private readonly RichTextBox rtbIcerik = new RichTextBox();
        private readonly Label lblTarih = new Label();
        private readonly Button btnYeni = new Button();
        private readonly Button btnKaydet = new Button();
        private readonly Button btnSil = new Button();
        private readonly Button btnDisaAktar = new Button();
        private readonly ToolStripStatusLabel lblDurum = new ToolStripStatusLabel();

        public MainForm()
        {
            Text = UygulamaAdi;
            Size = new Size(950, 620);
            MinimumSize = new Size(720, 460);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);

            ArayuzuOlustur();
            OlaylariBagla();

            NotlariYukle();   // uygulama açılırken notlar otomatik yüklenir
            YeniNotModu();
        }

        // =====================================================================
        //  ARAYÜZ
        // =====================================================================
        private void ArayuzuOlustur()
        {
            // --- Sol taraf: arama kutusu + not listesi ---
            txtArama.Dock = DockStyle.Top;
            txtArama.PlaceholderText = "🔍 Başlık, içerik veya kategoride ara...";

            lstNotlar.Dock = DockStyle.Fill;
            lstNotlar.IntegralHeight = false;

            bolme.Dock = DockStyle.Fill;
            bolme.FixedPanel = FixedPanel.Panel1;
            bolme.Panel1.Padding = new Padding(8, 8, 4, 8);
            bolme.Panel1.Controls.Add(lstNotlar);  // Fill olan önce eklenir
            bolme.Panel1.Controls.Add(txtArama);
            lstNotlar.BringToFront();

            // --- Sağ taraf: not düzenleme alanı ---
            txtBaslik.Dock = DockStyle.Fill;
            txtBaslik.MaxLength = 150;
            txtKategori.Dock = DockStyle.Fill;
            txtKategori.PlaceholderText = "(isteğe bağlı) ör. Ders, İş, Kişisel";
            rtbIcerik.Dock = DockStyle.Fill;
            rtbIcerik.Font = new Font("Segoe UI", 11);
            rtbIcerik.AcceptsTab = true;

            lblTarih.Dock = DockStyle.Fill;
            lblTarih.ForeColor = Color.DimGray;
            lblTarih.TextAlign = ContentAlignment.MiddleLeft;

            ButonHazirla(btnYeni, "Yeni Not");
            ButonHazirla(btnKaydet, "Kaydet");
            ButonHazirla(btnSil, "Sil");
            ButonHazirla(btnDisaAktar, ".txt Dışa Aktar");

            var butonPaneli = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            butonPaneli.Controls.AddRange(new Control[] { btnYeni, btnKaydet, btnSil, btnDisaAktar });

            var tablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 5,
                Padding = new Padding(4, 8, 8, 8)
            };
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tablo.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // başlık
            tablo.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // kategori
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));      // içerik
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));      // tarih bilgisi
            tablo.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // butonlar

            tablo.Controls.Add(Etiket("Başlık:"), 0, 0);
            tablo.Controls.Add(txtBaslik, 1, 0);
            tablo.Controls.Add(Etiket("Kategori:"), 0, 1);
            tablo.Controls.Add(txtKategori, 1, 1);
            tablo.Controls.Add(rtbIcerik, 0, 2);
            tablo.SetColumnSpan(rtbIcerik, 2);
            tablo.Controls.Add(lblTarih, 0, 3);
            tablo.SetColumnSpan(lblTarih, 2);
            tablo.Controls.Add(butonPaneli, 0, 4);
            tablo.SetColumnSpan(butonPaneli, 2);

            bolme.Panel2.Controls.Add(tablo);

            // --- Menü ---
            var menu = new MenuStrip();
            var dosyaMenu = new ToolStripMenuItem("&Dosya");
            dosyaMenu.DropDownItems.Add(new ToolStripMenuItem("Yeni Not", null, (s, e) => YeniNotModu(), Keys.Control | Keys.N));
            dosyaMenu.DropDownItems.Add(new ToolStripMenuItem("Kaydet", null, (s, e) => NotuKaydet(), Keys.Control | Keys.S));
            dosyaMenu.DropDownItems.Add(new ToolStripMenuItem("Seçili Notu Sil", null, (s, e) => NotuSil()));
            dosyaMenu.DropDownItems.Add(new ToolStripMenuItem("Düz Metin (.txt) Olarak Dışa Aktar...", null, (s, e) => DisaAktar(), Keys.Control | Keys.E));
            dosyaMenu.DropDownItems.Add(new ToolStripSeparator());
            dosyaMenu.DropDownItems.Add(new ToolStripMenuItem("Notları Dosyadan Yeniden Yükle", null, (s, e) => YenidenYukle()));
            dosyaMenu.DropDownItems.Add(new ToolStripMenuItem("Veri Klasörünü Aç", null, (s, e) => VeriKlasorunuAc()));
            dosyaMenu.DropDownItems.Add(new ToolStripSeparator());
            dosyaMenu.DropDownItems.Add(new ToolStripMenuItem("Çıkış", null, (s, e) => Close(), Keys.Alt | Keys.F4));
            menu.Items.Add(dosyaMenu);

            // --- Durum çubuğu (kullanıcı geri bildirimi) ---
            var durumCubugu = new StatusStrip();
            lblDurum.Text = "Hazır";
            durumCubugu.Items.Add(lblDurum);

            Controls.Add(bolme);       // Fill olan önce eklenir
            Controls.Add(durumCubugu);
            Controls.Add(menu);
            MainMenuStrip = menu;
            bolme.BringToFront();
        }

        private static Label Etiket(string metin)
        {
            return new Label
            {
                Text = metin,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(3, 6, 6, 3)
            };
        }

        private static void ButonHazirla(Button buton, string metin)
        {
            buton.Text = metin;
            buton.AutoSize = true;
            buton.Padding = new Padding(8, 2, 8, 2);
            buton.Margin = new Padding(0, 0, 8, 0);
        }

        // =====================================================================
        //  OLAYLAR
        // =====================================================================
        private void OlaylariBagla()
        {
            Load += (s, e) => bolme.SplitterDistance = 290;
            FormClosing += MainForm_FormClosing;

            btnYeni.Click += (s, e) => YeniNotModu();
            btnKaydet.Click += (s, e) => NotuKaydet();
            btnSil.Click += (s, e) => NotuSil();
            btnDisaAktar.Click += (s, e) => DisaAktar();

            lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
            txtArama.TextChanged += (s, e) => ListeyiYenile(seciliNot);

            txtBaslik.TextChanged += Alan_TextChanged;
            txtKategori.TextChanged += Alan_TextChanged;
            rtbIcerik.TextChanged += Alan_TextChanged;
        }

        private void Alan_TextChanged(object? sender, EventArgs e)
        {
            if (alanlarDolduruluyor) return;
            DegisiklikDurumunuAyarla(true);
        }

        private void LstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listeYenileniyor) return;
            if (lstNotlar.SelectedItem is Not not)
                NotuGoster(not);
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!degisiklikVar) return;

            DialogResult cevap = MessageBox.Show(
                "Kaydedilmemiş değişiklikler var. Çıkmadan önce kaydedilsin mi?",
                "Çıkış", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (cevap == DialogResult.Cancel)
                e.Cancel = true;
            else if (cevap == DialogResult.Yes && !NotuKaydet())
                e.Cancel = true; // kaydetme başarısızsa pencereyi kapatma
        }

        // =====================================================================
        //  İŞLEMLER
        // =====================================================================
        private void NotlariYukle()
        {
            try
            {
                Durum(depo.Yukle());
            }
            catch (NotDosyasiBozukException ex)
            {
                MessageBox.Show(ex.Message, "Bozuk Dosya", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Durum("Bozuk not dosyası yedeklendi, boş liste ile başlandı.");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Notlar okunamadı:\n" + ex.Message, "Okuma Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Durum("Notlar okunamadı.");
            }

            ListeyiYenile();
        }

        private void YenidenYukle()
        {
            if (degisiklikVar &&
                MessageBox.Show("Kaydedilmemiş değişiklikler kaybolacak. Devam edilsin mi?", "Yeniden Yükle",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            NotlariYukle();
            YeniNotModu();
        }

        /// <summary>Tüm notları JSON dosyasına yazar. Başarılıysa true döner.</summary>
        private bool DepoyuKaydet()
        {
            try
            {
                depo.Kaydet();
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Notlar dosyaya kaydedilemedi:\n" + ex.Message, "Kayıt Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Durum("Kayıt başarısız!");
                return false;
            }
        }

        /// <summary>Yeni notu ekler veya seçili notu günceller, ardından otomatik olarak dosyaya kaydeder.</summary>
        private bool NotuKaydet()
        {
            string baslik = txtBaslik.Text.Trim();
            if (baslik.Length == 0)
            {
                MessageBox.Show("Lütfen not için bir başlık girin.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return false;
            }

            string mesaj;
            if (seciliNot == null)
            {
                seciliNot = new Not(baslik, rtbIcerik.Text, txtKategori.Text.Trim());
                depo.Ekle(seciliNot);
                mesaj = "Not eklendi";
            }
            else
            {
                seciliNot.Guncelle(baslik, rtbIcerik.Text, txtKategori.Text.Trim());
                mesaj = "Not güncellendi";
            }

            bool basarili = DepoyuKaydet();   // her işlemden sonra otomatik kayıt
            if (basarili)
            {
                DegisiklikDurumunuAyarla(false);
                Durum($"{mesaj} ve kaydedildi ({DateTime.Now:HH:mm:ss}).");
            }

            ListeyiYenile(seciliNot);
            NotuGoster(seciliNot);
            return basarili;
        }

        private void NotuSil()
        {
            if (seciliNot == null)
            {
                Durum("Silmek için önce listeden bir not seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                $"\"{seciliNot.Baslik}\" başlıklı not silinsin mi?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            depo.Sil(seciliNot);
            if (DepoyuKaydet())
                Durum("Not silindi.");

            YeniNotModu();
            ListeyiYenile();
        }

        private void DisaAktar()
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Dışa aktarmak için önce bir notu kaydedin veya listeden seçin.", "Dışa Aktar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (degisiklikVar && !NotuKaydet())
                return; // önce güncel hali kaydet

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Notu düz metin olarak kaydet";
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";
                dialog.FileName = GecerliDosyaAdi(seciliNot.Baslik) + ".txt";

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    NotDeposu.TxtOlarakDisaAktar(seciliNot, dialog.FileName);
                    Durum("Dışa aktarıldı: " + dialog.FileName);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show("Dosya yazılamadı:\n" + ex.Message, "Dışa Aktarma Hatası",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void VeriKlasorunuAc()
        {
            try
            {
                string klasor = Path.GetDirectoryName(depo.DosyaYolu)!;
                Directory.CreateDirectory(klasor);
                Process.Start("explorer.exe", klasor);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klasör açılamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        //  YARDIMCI METOTLAR
        // =====================================================================
        private void YeniNotModu()
        {
            seciliNot = null;

            listeYenileniyor = true;
            lstNotlar.ClearSelected();
            listeYenileniyor = false;

            AlanlariDoldur("", "", "");
            lblTarih.Text = "Yeni not — başlık ve içerik yazıp \"Kaydet\"e basın.";
            btnSil.Enabled = false;
            btnDisaAktar.Enabled = false;
            DegisiklikDurumunuAyarla(false);
            txtBaslik.Focus();
        }

        private void NotuGoster(Not not)
        {
            seciliNot = not;
            AlanlariDoldur(not.Baslik, not.Kategori, not.Icerik);
            lblTarih.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}    "
                          + $"Son düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            btnSil.Enabled = true;
            btnDisaAktar.Enabled = true;
            DegisiklikDurumunuAyarla(false);
        }

        private void AlanlariDoldur(string baslik, string kategori, string icerik)
        {
            alanlarDolduruluyor = true;
            txtBaslik.Text = baslik;
            txtKategori.Text = kategori;
            rtbIcerik.Text = icerik;
            alanlarDolduruluyor = false;
        }

        /// <summary>Listeyi arama kutusuna göre yeniden doldurur; verilen notu tekrar seçer.</summary>
        private void ListeyiYenile(Not? secilecek = null)
        {
            listeYenileniyor = true;
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (Not not in depo.Ara(txtArama.Text))
                lstNotlar.Items.Add(not);
            lstNotlar.EndUpdate();

            if (secilecek != null && lstNotlar.Items.Contains(secilecek))
                lstNotlar.SelectedItem = secilecek;
            listeYenileniyor = false;
        }

        private void DegisiklikDurumunuAyarla(bool deger)
        {
            degisiklikVar = deger;
            Text = UygulamaAdi + $"  —  {depo.Notlar.Count} not" + (deger ? "  (kaydedilmedi *)" : "");
        }

        private void Durum(string mesaj) => lblDurum.Text = mesaj;

        private static string GecerliDosyaAdi(string ad)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                ad = ad.Replace(c, '_');
            return string.IsNullOrWhiteSpace(ad) ? "not" : ad;
        }
    }
}
