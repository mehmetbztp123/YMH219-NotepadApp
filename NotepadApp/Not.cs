namespace NotepadApp
{
    /// <summary>
    /// Tek bir notu temsil eden model sınıfı.
    /// JSON'a serileştirilebilmesi için public özellikler ve parametresiz yapıcı içerir.
    /// </summary>
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = "";
        public string Icerik { get; set; } = "";
        public string Kategori { get; set; } = "";
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        // JsonSerializer nesneyi geri oluştururken bu yapıcıyı kullanır.
        public Not() { }

        public Not(string baslik, string icerik, string kategori)
        {
            Baslik = baslik;
            Icerik = icerik;
            Kategori = kategori;
            OlusturmaTarihi = DateTime.Now;
            DuzenlemeTarihi = OlusturmaTarihi;
        }

        /// <summary>Notun alanlarını değiştirir ve düzenleme tarihini günceller.</summary>
        public void Guncelle(string baslik, string icerik, string kategori)
        {
            Baslik = baslik;
            Icerik = icerik;
            Kategori = kategori;
            DuzenlemeTarihi = DateTime.Now;
        }

        /// <summary>Başlık, içerik veya kategoride arama metni geçiyor mu? (büyük/küçük harf duyarsız)</summary>
        public bool Eslesir(string aranan)
        {
            if (string.IsNullOrWhiteSpace(aranan))
                return true;

            aranan = aranan.Trim();
            return Baslik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
                || Icerik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
                || Kategori.Contains(aranan, StringComparison.CurrentCultureIgnoreCase);
        }

        /// <summary>Notu .txt dosyasına yazılacak düz metne çevirir.</summary>
        public string DuzMetneCevir()
        {
            return $"Başlık   : {Baslik}{Environment.NewLine}"
                 + $"Kategori : {(string.IsNullOrEmpty(Kategori) ? "-" : Kategori)}{Environment.NewLine}"
                 + $"Oluşturma: {OlusturmaTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}"
                 + $"Düzenleme: {DuzenlemeTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}"
                 + new string('-', 40) + Environment.NewLine
                 + Icerik;
        }

        // ListBox, öğeyi ekranda göstermek için ToString() kullanır.
        public override string ToString()
        {
            return string.IsNullOrEmpty(Kategori) ? Baslik : $"[{Kategori}] {Baslik}";
        }
    }
}
