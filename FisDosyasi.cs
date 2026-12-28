using System;
using System.IO;
using System.Text;

namespace YemekSiparis;

public static class FisDosyasi
{
    public static readonly string Klasor = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "YemekSiparis", "Fisler");

    public static string Kaydet(string metin)
    {
        Directory.CreateDirectory(Klasor);
        string ad = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss-fff") + ".txt";
        string yol = Path.Combine(Klasor, ad);

        // CreateNew, aynı isimde bir fiş varsa eski fişin üzerine yazmaz.
        using (FileStream akis = File.Open(yol, FileMode.CreateNew, FileAccess.Write))
        using (StreamWriter yazar = new StreamWriter(akis, Encoding.UTF8))
        {
            yazar.WriteLine(metin);
        }
        return yol;
    }

    public static string Oku(string yol)
    {
        if (!File.Exists(yol))
            throw new FileNotFoundException("Seçilen fiş bulunamadı.");

        using (FileStream akis = File.Open(yol, FileMode.Open, FileAccess.Read))
        using (StreamReader okuyucu = new StreamReader(akis, Encoding.UTF8))
        {
            return okuyucu.ReadToEnd();
        }
    }
}
