namespace GorselProgramlamaOdev2;

public partial class RenkPage : ContentPage
{
    public RenkPage()
    {
        InitializeComponent();
        // Üç kaydırıcıdan biri değişince renk yeniden hesaplanır.
        KirmiziSlider.ValueChanged += RenkDegeriDegisti;
        YesilSlider.ValueChanged += RenkDegeriDegisti;
        MaviSlider.ValueChanged += RenkDegeriDegisti;

        RengiGuncelle();
    }

    private void RenkDegeriDegisti(object? sender, ValueChangedEventArgs e)
    {
        RengiGuncelle();
    }

    private void RengiGuncelle()
    {
        // Kaydırıcılardan gelen değerleri en yakın tam sayıya yuvarla.
        int kirmizi = (int)Math.Round(KirmiziSlider.Value);
        int yesil = (int)Math.Round(YesilSlider.Value);
        int mavi = (int)Math.Round(MaviSlider.Value);

        KirmiziLabel.Text = kirmizi.ToString();
        YesilLabel.Text = yesil.ToString();
        MaviLabel.Text = mavi.ToString();

        // Her renk kanalını iki basamaklı onaltılık sayı olarak yaz.
        RenkKoduLabel.Text = $"#{kirmizi:X2}{yesil:X2}{mavi:X2}";
        BackgroundColor = Color.FromRgb(kirmizi, yesil, mavi);

        // Açık zeminde koyu, koyu zeminde açık yazı kullan.
        double parlaklik = 0.299 * kirmizi + 0.587 * yesil + 0.114 * mavi;
        Color yaziRengi = parlaklik >= 128 ? Colors.Black : Colors.White;

        KirmiziBaslikLabel.TextColor = yaziRengi;
        YesilBaslikLabel.TextColor = yaziRengi;
        MaviBaslikLabel.TextColor = yaziRengi;

        KirmiziLabel.TextColor = yaziRengi;
        YesilLabel.TextColor = yaziRengi;
        MaviLabel.TextColor = yaziRengi;
        RenkKoduLabel.TextColor = yaziRengi;
    }

    private async void KopyalaButton_Clicked(object? sender, EventArgs e)
    {
        string renkKodu = RenkKoduLabel.Text;

        // Ekrandaki kodu panoya kopyala, ardından kullanıcıya bilgi ver.
        await Clipboard.Default.SetTextAsync(renkKodu);
        await DisplayAlertAsync("Kopyalandı", $"{renkKodu} panoya kopyalandı.", "Tamam");
    }

    private void RastgeleRenkButton_Clicked(object? sender, EventArgs e)
    {
        // Her kaydırıcıya 0–255 arasında değer ver. Değişen değerler rengi günceller.
        KirmiziSlider.Value = Random.Shared.Next(0, 256);
        YesilSlider.Value = Random.Shared.Next(0, 256);
        MaviSlider.Value = Random.Shared.Next(0, 256);
    }
}