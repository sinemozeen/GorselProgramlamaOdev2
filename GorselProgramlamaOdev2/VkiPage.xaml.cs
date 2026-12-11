namespace GorselProgramlamaOdev2;

public partial class VkiPage : ContentPage
{
    public VkiPage()
    {
        InitializeComponent();

        // Boy veya kilo değiştiğinde aynı hesaplama çalışır.
        KiloSlider.ValueChanged += VkiDegeriDegisti;
        BoySlider.ValueChanged += VkiDegeriDegisti;

        VkiHesapla();
    }

    private void VkiDegeriDegisti(object? sender, ValueChangedEventArgs e)
    {
        VkiHesapla();
    }

    private void VkiHesapla()
    {
        int kilo = (int)Math.Round(KiloSlider.Value);
        int boyCm = (int)Math.Round(BoySlider.Value);

        // Boyu metreye çevir, ardından kiloyu boyun karesine böl.
        double boyMetre = boyCm / 100.0;
        double vki = kilo / (boyMetre * boyMetre);

        KiloLabel.Text = $"{kilo} kg";
        BoyLabel.Text = $"{boyCm} cm";

        // VKİ değerine göre uygun kategoriyi seç.
        string kategori = vki switch
        {
            < 18.5 => "Zayıf",
            < 25.0 => "Normal kilolu",
            < 30.0 => "Fazla kilolu",
            _ => "Obezite aralığı"
        };

        VkiSonucLabel.Text = $"VKİ: {vki:F2}\n{kategori}";
    }
}