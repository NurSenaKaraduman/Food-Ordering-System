using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YemekSiparis;

public class SiparisFormu : Form
{
    private readonly Sepet sepet = new Sepet();
    private readonly ComboBox urun = new(), boy = new(), odeme = new();
    private readonly NumericUpDown adet = new() { Minimum = 1, Maximum = 20 };
    private readonly CheckedListBox ekler = new() { CheckOnClick = true };
    private readonly ListBox liste = new() { HorizontalScrollbar = true };
    private readonly Label fiyat = new(), toplam = new();

    [STAThread]
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new SiparisFormu());
    }

    public SiparisFormu()
    {
        Text = "İki Lezzet  |  Sipariş";
        Font = new Font("Segoe UI", 11);
        BackColor = Color.FromArgb(250, 247, 239);
        ForeColor = Color.FromArgb(29, 58, 51);
        ClientSize = new Size(870, 530);
        AutoScaleMode = AutoScaleMode.Dpi;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        ArayuzuKur();

        urun.SelectedIndexChanged += UrunDegisti;
        boy.SelectedIndexChanged += (s, e) => FiyatGoster();
        adet.ValueChanged += (s, e) => FiyatGoster();
        // ItemCheck, kutunun durumu değişmeden hemen önce çalışır.
        ekler.ItemCheck += (s, e) => BeginInvoke(new Action(FiyatGoster));
        urun.SelectedIndex = 0;
    }

    private void ArayuzuKur()
    {
        Baslik("01    Siparişini oluştur", 26, 22, 320);
        Baslik("02    Sepet", 380, 22, 220);
        Ekle(new Label { Text = "Ürün" }, 26, 78, 200);
        Ekle(new Label { Text = "Adet" }, 262, 78, 80);
        Ekle(urun, 26, 106, 222);
        Ekle(adet, 262, 106, 80);
        Ekle(new Label { Text = "Boy" }, 26, 154, 300);
        Ekle(boy, 26, 182, 316);
        Ekle(new Label { Text = "Ekstra malzeme  •  Her biri 15 TL" }, 26, 232, 320);
        Ekle(ekler, 26, 265, 316, 108);
        Ekle(fiyat, 26, 392, 316);
        Buton("Sepete ekle", 26, 448, 316, SepeteEkle);

        Buton("Eski fişi aç", 685, 20, 158, FisAc);
        Ekle(liste, 380, 84, 463, 202);
        Buton("Seçileni sil", 380, 292, 160, SatirSil);
        Ekle(toplam, 552, 299, 291);
        Ekle(new Label { Text = "Ödeme yöntemi  •  Simülasyon" }, 380, 356, 450);
        Ekle(odeme, 380, 389, 463);
        Buton("Ödemeyi onayla ve fiş oluştur", 380, 448, 463, OdemeYap);

        urun.DropDownStyle = boy.DropDownStyle = odeme.DropDownStyle = ComboBoxStyle.DropDownList;
        urun.Items.AddRange(new string[] { "Pizza", "Hamburger" });
        boy.Items.AddRange(new string[] { "Küçük", "Orta (+30 TL)", "Büyük (+60 TL)" });
        odeme.Items.AddRange(new string[] { "Nakit", "Kart" });
        boy.SelectedIndex = odeme.SelectedIndex = 0;
        SepetGoster();
    }

    private void Ekle(Control kontrol, int x, int y, int en, int yukseklik = 32)
    {
        kontrol.SetBounds(x, y, en, yukseklik);
        Controls.Add(kontrol);
    }

    private void Baslik(string metin, int x, int y, int en)
    {
        Ekle(new Label { Text = metin, Font = new Font(Font.FontFamily, 16, FontStyle.Bold) },
            x, y, en, 42);
    }

    private void Buton(string metin, int x, int y, int en, EventHandler tiklama)
    {
        Button dugme = new Button { Text = metin, FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(24, 88, 70), ForeColor = Color.White };
        dugme.Click += tiklama;
        Ekle(dugme, x, y, en, 50);
    }

    private void UrunDegisti(object? sender, EventArgs e)
    {
        ekler.Items.Clear();
        if (urun.Text == "Pizza")
            ekler.Items.AddRange(new string[] { "Mısır", "Mantar", "Zeytin", "Mozzarella" });
        else
            ekler.Items.AddRange(new string[] { "Çedar", "Turşu", "Karamelize soğan", "Barbekü sos" });
        FiyatGoster();
    }

    private Siparis SecimiOku()
    {
        List<string> secilenler = new List<string>();
        foreach (string malzeme in ekler.CheckedItems)
            secilenler.Add(malzeme);

        // Boy kutusunda görünen fiyat açıklamasını fişe taşımıyoruz.
        string boyAdi = boy.Text.Split(' ')[0];
        return new Siparis(urun.Text, boyAdi, (int)adet.Value, secilenler);
    }

    private void FiyatGoster() => fiyat.Text = $"Seçim tutarı   {SecimiOku().Toplam():N2} TL";
    private void SepetGoster() => toplam.Text = $"Toplam   {sepet.Toplam():N2} TL";

    private void SepeteEkle(object? sender, EventArgs e)
    {
        Siparis siparis = SecimiOku();
        sepet.Ekle(siparis);
        liste.Items.Add(siparis);
        liste.SelectedIndex = liste.Items.Count - 1;
        SepetGoster();
    }

    private void SatirSil(object? sender, EventArgs e)
    {
        int index = liste.SelectedIndex;
        if (index < 0) return;
        sepet.Sil(index);
        liste.Items.RemoveAt(index);
        SepetGoster();
    }

    private void OdemeYap(object? sender, EventArgs e)
    {
        if (sepet.Adet == 0)
        {
            MessageBox.Show("Önce sepete bir ürün ekleyin.");
            return;
        }

        string soru = $"{odeme.Text} ile {sepet.Toplam():N2} TL ödeme onaylansın mı?\nGerçek ödeme alınmaz.";
        if (MessageBox.Show(soru, "Ödeme simülasyonu", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        try
        {
            string fis = sepet.FisHazirla(odeme.Text);
            string yol = FisDosyasi.Kaydet(fis);
            // Kayıt başarısız olursa kullanıcı siparişini kaybetmez.
            sepet.Temizle();
            liste.Items.Clear();
            SepetGoster();
            FisGoster(fis, yol);
        }
        catch (Exception hata) when (hata is IOException || hata is UnauthorizedAccessException)
        {
            MessageBox.Show("Fiş kaydedilemedi. " + hata.Message);
        }
    }

    private void FisAc(object? sender, EventArgs e)
    {
        using OpenFileDialog sec = new OpenFileDialog();
        sec.InitialDirectory = FisDosyasi.Klasor;
        sec.Filter = "Metin fişleri (*.txt)|*.txt";
        if (sec.ShowDialog() != DialogResult.OK) return;
        try
        {
            FisGoster(FisDosyasi.Oku(sec.FileName), sec.FileName);
        }
        catch (Exception hata) when (hata is IOException || hata is UnauthorizedAccessException)
        {
            MessageBox.Show("Fiş okunamadı. " + hata.Message);
        }
    }

    private void FisGoster(string fis, string yol)
    {
        using Form pencere = new Form { Text = Path.GetFileName(yol),
            StartPosition = FormStartPosition.CenterParent, Size = new Size(530, 510) };
        pencere.Controls.Add(new TextBox { Multiline = true, ReadOnly = true,
            ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill,
            Font = new Font("Consolas", 11), Text = fis + Environment.NewLine + Environment.NewLine + yol });
        pencere.ShowDialog(this);
    }
}
