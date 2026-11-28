using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace NotepadApp
{
    /// <summary>
    /// Not koleksiyonunu (List&lt;Not&gt;) yönetir; notları JSON dosyasına kaydeder ve geri yükler.
    /// Form bu sınıfı kullanır, dosya işlemlerini kendisi yapmaz (sorumlulukların ayrılması).
    /// </summary>
    public class NotDeposu
    {
        private readonly List<Not> notlar = new List<Not>();

        // Dışarıya salt okunur liste verilir; ekleme/silme yalnızca bu sınıfın metotlarıyla yapılır.
        public IReadOnlyList<Not> Notlar => notlar;

        public string DosyaYolu { get; }

        private static readonly JsonSerializerOptions JsonSecenekleri = new JsonSerializerOptions
        {
            WriteIndented = true,                                  // okunabilir, girintili JSON
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping  // Türkçe karakterler \u00e7 gibi kaçışlanmasın
        };

        public NotDeposu(string? dosyaYolu = null)
        {
            // Varsayılan konum: C:\Users\<kullanıcı>\AppData\Roaming\YMH219-NotepadApp\notlar.json
            DosyaYolu = dosyaYolu ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-NotepadApp",
                "notlar.json");
        }

        public void Ekle(Not not) => notlar.Add(not);

        public bool Sil(Not not) => notlar.Remove(not);

        /// <summary>Arama metnine uyan notları, en son düzenlenen en üstte olacak şekilde döndürür.</summary>
        public IEnumerable<Not> Ara(string aranan)
        {
            return notlar.Where(n => n.Eslesir(aranan))
                         .OrderByDescending(n => n.DuzenlemeTarihi);
        }

        /// <summary>Tüm notları JSON olarak dosyaya yazar (serileştirme).</summary>
        public void Kaydet()
        {
            string? klasor = Path.GetDirectoryName(DosyaYolu);
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor); // klasör yoksa oluşturur, varsa bir şey yapmaz

            string json = JsonSerializer.Serialize(notlar, JsonSecenekleri);

            using (StreamWriter yazici = new StreamWriter(DosyaYolu, false, Encoding.UTF8))
            {
                yazici.Write(json);
            }
        }

        /// <summary>
        /// Notları dosyadan okur (ters serileştirme) ve kullanıcıya gösterilecek durum mesajını döndürür.
        /// Dosya yoksa boş listeyle başlar. Dosya bozuksa yedeğini alıp NotDosyasiBozukException fırlatır.
        /// </summary>
        public string Yukle()
        {
            notlar.Clear();

            if (!File.Exists(DosyaYolu))
                return "Kayıtlı not dosyası bulunamadı, boş liste ile başlandı.";

            string json;
            using (StreamReader okuyucu = new StreamReader(DosyaYolu, Encoding.UTF8))
            {
                json = okuyucu.ReadToEnd();
            }

            if (string.IsNullOrWhiteSpace(json))
                return "Not dosyası boş, boş liste ile başlandı.";

            try
            {
                List<Not>? yuklenen = JsonSerializer.Deserialize<List<Not>>(json, JsonSecenekleri);
                if (yuklenen != null)
                    notlar.AddRange(yuklenen);

                return $"{notlar.Count} not yüklendi.";
            }
            catch (JsonException)
            {
                // Bozuk dosyanın üzerine yazılmadan önce yedeğini al.
                string yedekYolu = DosyaYolu + ".bozuk_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                File.Copy(DosyaYolu, yedekYolu, true);
                throw new NotDosyasiBozukException(yedekYolu);
            }
        }

        /// <summary>Tek bir notu düz metin (.txt) dosyası olarak dışa aktarır.</summary>
        public static void TxtOlarakDisaAktar(Not not, string hedefYol)
        {
            using (StreamWriter yazici = new StreamWriter(hedefYol, false, Encoding.UTF8))
            {
                yazici.Write(not.DuzMetneCevir());
            }
        }
    }

    /// <summary>JSON dosyası okunamayacak kadar bozuk olduğunda fırlatılan özel hata.</summary>
    public class NotDosyasiBozukException : Exception
    {
        public string YedekYolu { get; }

        public NotDosyasiBozukException(string yedekYolu)
            : base("Not dosyası bozuk olduğu için okunamadı. Boş liste ile başlanıyor.\n\n"
                 + "Bozuk dosyanın yedeği şuraya alındı:\n" + yedekYolu)
        {
            YedekYolu = yedekYolu;
        }
    }
}
