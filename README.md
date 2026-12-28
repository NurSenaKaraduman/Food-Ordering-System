# İki Lezzet | C# Windows Forms

Pizza ve hamburger siparişini özelleştir, sepete ekle, nakit veya kart seçerek örnek ödeme yap. Uygulama kart bilgisi istemez ve para çekmez. Fişler bilgisayarda saklanır.

## Çalıştırma

Windows'ta Visual Studio 2022 (17.8 veya üzeri), .NET 8 SDK ve **.NET masaüstü geliştirme** iş yükünü kullan. Depoyu indir, ZIP dosyasını çıkar ve proje klasöründeki **YemekSiparis.csproj** dosyasını aç ve F5'e bas. Form, C# koduyla oluşturulur. Tüm denetimler ve olay bağlantıları SiparisFormu.cs içindedir.

## Sınav için kodu takip et

1. [Siparis.cs](Siparis.cs) içinde bir nesnenin nasıl oluşturulduğunu ve BirimFiyat ile Toplam arasındaki farkı incele. Küçük pizza 150 TL, küçük hamburger 120 TL. Orta boy 30 TL, büyük boy 60 TL fark ekler. Her ekstra ürün başına 15 TL.
2. [Sepet.cs](Sepet.cs) içinde List<Siparis> ve foreach ile toplamı bul. FisHazirla, StringBuilder kullanarak metni bellekte hazırlar.
3. [SiparisFormu.cs](SiparisFormu.cs) içinde SepeteEkle → SecimiOku → sepet.Ekle akışını izle. ComboBox tek seçim, CheckedListBox çoklu seçim, NumericUpDown adet, ListBox sepet satırları için kullanılır. UrunDegisti eski malzemeleri temizler.
4. OdemeYap içinde MessageBoxButtons.YesNo ile DialogResult.Yes ilişkisini bul. Kullanıcı Hayır derse return çalışır. Kayıt hata verirse catch çalışır. Her iki durumda da sepet korunur.
5. [FisDosyasi.cs](FisDosyasi.cs) içinde Kaydet ve Oku metotlarını karşılaştır. Eski fişi aç düğmesi OpenFileDialog ile dosya seçtirir.

| İşlem | Kullanılan yöntem | Neden? |
|---|---|---|
| Klasör hazırlama | Path.Combine ve Directory.CreateDirectory | Kullanıcıya ait veri klasöründe çalışmak |
| Yeni fiş | File.Open, FileMode.CreateNew, FileAccess.Write | Mevcut fişin üzerine yazmayı önlemek |
| Metni yazma | StreamWriter.WriteLine | Türkçe metni UTF-8 ile saklamak |
| Fişi okuma | File.Exists, FileMode.Open, FileAccess.Read, StreamReader.ReadToEnd | Var olan dosyayı değiştirmeden okumak |
| Kaynakları bırakma | using | Hata durumunda da akışı kapatmak |

Fiş klasörünü açmak için Windows + R tuşlarına basıp `%LOCALAPPDATA%\YemekSiparis\Fisler` yaz. Klasör ilk kayıtta oluşur.

## Kendini dene

- Orta pizza, mısır ve zeytin seç. Adedi 2 yap. Beklenen tutar 2 × (150 + 30 + 30) = 420 TL.
- Sepete ekle. Ardından 1 büyük hamburgeri ekstrasız ekle. Genel toplam 600 TL olmalı.
- Ödemede Hayır seç. Sepet korunmalı. Ardından Evet seç, fişi kapat ve Eski fişi aç ile tekrar oku.
- Boş sepetle ödeme dene. Yeni fiş oluşmamalı.

**Tekrar sorusu** — FileMode.CreateNew yerine FileMode.Create kullanırsan aynı isimdeki dosyaya ne olur?

<details><summary>Cevabı göster</summary>

Create mevcut dosyanın içeriğini silerek yeniden yazar. CreateNew ise dosya zaten varsa IOException oluşturur.

</details>
