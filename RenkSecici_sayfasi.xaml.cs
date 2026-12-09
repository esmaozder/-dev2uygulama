namespace ödev2uygulama;

public partial class RenkSecici_sayfasi : ContentPage
{
	public RenkSecici_sayfasi()
	{
		InitializeComponent();
	}

    private void sliderRenk_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        int kirmizi = (int)sliderKirmizi.Value;
        int yesil = (int)sliderYesil.Value;
        int mavi = (int)sliderMavi.Value;
        renkKodu = $"#{kirmizi:X2}{yesil:X2}{mavi:X2}";
        lblHex.Text = renkKodu;
       
        this.BackgroundColor = Color.FromArgb(renkKodu);
        lblKirmizi.Text = "Kırmızı (R): " + kirmizi;
        lblYesil.Text = "Yeşil (G): " + yesil;
        lblMavi.Text = "Mavi (B): " + mavi;
    }
    string renkKodu = "#000000";
    private async void btnKopyala_Clicked(object sender, EventArgs e)
    {
        string renk_kodu = renkKodu;

        await Clipboard.SetTextAsync(renk_kodu);

        await DisplayAlert("Kopyalandı", $"{renk_kodu}", "OK");
    }


    private void btnRastgele_Clicked(object sender, EventArgs e)
    {
        Random rastgele = new Random();

        sliderKirmizi.Value = rastgele.Next(0, 256);
        sliderYesil.Value = rastgele.Next(0, 256);
        sliderMavi.Value = rastgele.Next(0, 256);
    }
}