using System.Globalization;
namespace GorselProgramlamaOdev2;

public partial class KrediPage : ContentPage
{
	public KrediPage()
	{
		InitializeComponent();
	}

    private void VadeSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        // Olay sayfa açılırken tetiklenirse etiket henüz yüklenmemiş olabilir.
        if (VadeLabel is null)
            return;

        int vadeAy = (int)Math.Round(e.NewValue);
        VadeLabel.Text = $"{vadeAy} ay";
    }

    private void HesaplaButton_Clicked(object sender, EventArgs e)
    {
        // Kredi türü seçilmediyse uyarı göster ve hesaplamayı durdur.
        if (KrediTuruPicker.SelectedItem is not string krediTuru)
        {
            SonucLabel.Text = "Lütfen kredi türünü seçin.";
            return;
        }

        var turkce = CultureInfo.GetCultureInfo("tr-TR");
        const NumberStyles sayiBicimi = NumberStyles.AllowDecimalPoint;

        // Virgül ve nokta ile girilen ondalık sayıları okuyabilmek için.
        string tutarMetni = (KrediTutariEntry.Text ?? "").Trim().Replace('.', ',');
        string faizMetni = (FaizOraniEntry.Text ?? "").Trim().Replace('.', ',');

        // Tutar sıfırdan büyük olmalı, faiz alanına geçerli bir sayı girilmeli.
        if (!double.TryParse(tutarMetni, sayiBicimi, turkce, out double tutar)
            || !double.IsFinite(tutar) || tutar <= 0)
        {
            SonucLabel.Text = "Kredi tutarını sıfırdan büyük girin. Örn. 50000";
            return;
        }

        if (!double.TryParse(faizMetni, sayiBicimi, turkce, out double yillikFaiz)
            || !double.IsFinite(yillikFaiz))
        {
            SonucLabel.Text = "Geçerli bir yıllık faiz oranı girin. Örn. 24,5";
            return;
        }

        int vadeAy = (int)Math.Round(VadeSlider.Value);

        // Yıllık yüzdeyi önce ondalık orana, sonra aylık orana çevir.
        double aylikFaiz = yillikFaiz / 100 / 12;

        // Faiz sıfırsa kredi tutarı aylara eşit bölünür.
        double taksit = aylikFaiz == 0
            ? tutar / vadeAy
            : tutar * aylikFaiz / (1 - Math.Pow(1 + aylikFaiz, -vadeAy));

        double toplamOdeme = taksit * vadeAy;

        if (!double.IsFinite(toplamOdeme))
        {
            SonucLabel.Text = "Bu değerlerle hesaplama yapılamadı.";
            return;
        }

        // Taksiti ve toplam ödemeyi iki ondalık basamakla göster.
        SonucLabel.Text =
            $"{krediTuru}\n" +
            $"Aylık taksit: {taksit.ToString("N2", turkce)} TL\n" +
            $"Toplam geri ödeme: {toplamOdeme.ToString("N2", turkce)} TL";
    }
}