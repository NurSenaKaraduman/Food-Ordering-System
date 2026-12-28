using System;
using System.Collections.Generic;
using System.Text;

namespace YemekSiparis;

public class Sepet
{
    private readonly List<Siparis> satirlar = new List<Siparis>();

    public int Adet => satirlar.Count;
    public void Ekle(Siparis siparis) => satirlar.Add(siparis);
    public void Sil(int index) => satirlar.RemoveAt(index);
    public void Temizle() => satirlar.Clear();

    public decimal Toplam()
    {
        decimal toplam = 0;
        foreach (Siparis satir in satirlar)
            toplam += satir.Toplam();
        return toplam;
    }

    public string FisHazirla(string odeme)
    {
        if (Adet == 0) throw new InvalidOperationException("Sepet boş.");

        StringBuilder fis = new StringBuilder();
        fis.AppendLine("İKİ LEZZET  /  SİPARİŞ FİŞİ");
        fis.AppendLine(DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
        fis.AppendLine(new string('-', 38));
        foreach (Siparis satir in satirlar)
        {
            fis.AppendLine($"{satir.Adet} × {satir.Boy} {satir.Urun}");
            fis.AppendLine($"Birim fiyat: {satir.BirimFiyat():N2} TL");
            if (satir.Ekstralar.Count > 0)
                fis.AppendLine("Ekstra: " + string.Join(", ", satir.Ekstralar));
            fis.AppendLine($"Ara toplam: {satir.Toplam():N2} TL");
            fis.AppendLine();
        }
        fis.AppendLine($"TOPLAM: {Toplam():N2} TL");
        fis.AppendLine($"Ödeme: {odeme} (simülasyon)");
        fis.Append("Gerçek tahsilat yapılmadı. Mali değeri yoktur.");
        return fis.ToString();
    }
}
