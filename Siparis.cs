using System;
using System.Collections.Generic;

namespace YemekSiparis;

public class Siparis
{
    public string Urun { get; }
    public string Boy { get; }
    public int Adet { get; }
    public List<string> Ekstralar { get; }

    public Siparis(string urun, string boy, int adet, List<string> ekstralar)
    {
        if (adet < 1) throw new ArgumentOutOfRangeException(nameof(adet));
        Urun = urun;
        Boy = boy;
        Adet = adet;
        Ekstralar = new List<string>(ekstralar);
    }

    // Tüm fiyatlar TL. Para hesaplarında decimal kullanıyoruz.
    public decimal BirimFiyat()
    {
        decimal fiyat = Urun == "Pizza" ? 150m : 120m;
        if (Boy == "Orta") fiyat += 30m;
        if (Boy == "Büyük") fiyat += 60m;

        // Seçilen her malzeme, her ürün için ayrı ücretlendirilir.
        return fiyat + Ekstralar.Count * 15m;
    }

    public decimal Toplam()
    {
        return BirimFiyat() * Adet;
    }

    public override string ToString()
    {
        string ekler = Ekstralar.Count == 0 ? "Ekstra yok" : string.Join(", ", Ekstralar);
        return $"{Adet} × {Boy} {Urun} • {ekler} • {Toplam():N2} TL";
    }
}
