# YMH219-NotepadApp — Not Defteri Uygulaması

Notları bilgisayarda kalıcı olarak saklayan bir Windows Forms not defteri uygulaması.
Notlar **JSON** biçiminde bir dosyaya serileştirilir ve uygulama her açıldığında otomatik olarak geri yüklenir.
Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi kapsamında geliştirilmiştir.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms
- `System.IO` (`File`, `Directory`, `StreamReader`, `StreamWriter`)
- `System.Text.Json` (serileştirme; .NET ile birlikte gelir)
- Harici NuGet paketi **kullanılmamıştır**.

## Kurulum ve Çalıştırma

1. Visual Studio 2026'yi (".NET masaüstü geliştirme" iş yükü yüklü olmalı) açın.
2. Depoyu klonlayın:
   ```
   git clone https://github.com/mehmetbztp123/YMH219-NotepadApp.git
   ```
3. `YMH219-NotepadApp.slnx` (veya `.sln`) dosyasını Visual Studio ile açın.
4. `F5` (veya **Başlat**) ile projeyi derleyip çalıştırın.

Notlar şu dosyada saklanır:
`%AppData%\YMH219-NotepadApp\notlar.json`
(Uygulamada **Dosya → Veri Klasörünü Aç** menüsüyle bu klasöre ulaşılabilir.)

## Temel Özellikler

- Başlık, içerik ve isteğe bağlı kategoriden oluşan not **ekleme, listeleme, düzenleme ve silme**
- Notların JSON dosyasına **serileştirilerek kaydedilmesi** ve açılışta **otomatik yüklenmesi**
- Her ekleme/güncelleme/silme işleminden sonra **otomatik kaydetme**
- Seçili notu **düz metin (.txt)** olarak dışa aktarma
- Her not için **oluşturma ve son düzenleme tarihi**
- Başlık, içerik veya kategoriye göre **anlık arama/filtreleme**
- Kategori desteği (ör. `[Ders] Vize konuları`)
- Hata yönetimi:
  - Not dosyası yoksa boş liste ile başlanır
  - Dosya bozuksa yedeği alınır ve kullanıcı uyarılır
  - Okuma/yazma hatalarında kullanıcıya anlaşılır mesaj gösterilir
- Kullanıcı geri bildirimi: durum çubuğu mesajları, silme onayı, kaydedilmemiş değişiklik uyarısı
- Klavye kısayolları: `Ctrl+N` yeni not, `Ctrl+S` kaydet, `Ctrl+E` dışa aktar

## Proje Yapısı

| Dosya | Açıklama |
|---|---|
| `Not.cs` | Not modeli (başlık, içerik, kategori, tarihler) |
| `NotDeposu.cs` | `List<Not>` koleksiyonunu yönetir; JSON kaydet/yükle, .txt dışa aktarma |
| `MainForm.cs` | Ana pencere, kontroller ve olaylar |
| `Program.cs` | Uygulamanın giriş noktası |

## Ekran Görüntüleri

### Ana ekran
![Ana ekran](screenshots/ana-ekran.png)

### Not düzenleme ve arama
![Arama](screenshots/arama.png)

### .txt olarak dışa aktarma
![Dışa aktarma](screenshots/disa-aktar.png)

### Hata yönetimi
![Bozuk dosya uyarısı](screenshots/hata.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Notlar kaydedilmeden listede başka bir nota geçilirse editördeki değişiklikler kaybolur
  (uygulamayı kapatırken ise uyarı verilir).
- İçerik düz metin olarak saklanır; RichTextBox biçimlendirmesi (kalın, renk vb.) kaydedilmez.
- Tüm notlar tek bir JSON dosyasında tutulur; çok sayıda not için veritabanı daha uygun olur.
- İleride: etiket (çoklu) desteği, biçimli metin (RTF) kaydı, notları tarihe göre sıralama seçenekleri.

## Öğrenci Bilgileri

- **Ad Soyad:** Mehmet Boztepe
- **Öğrenci No:** 240541084
