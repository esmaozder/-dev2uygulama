namespace ödev2uygulama;

public partial class vkiHesaplama_sayfasi : ContentPage
{
	public vkiHesaplama_sayfasi()
	{
		InitializeComponent();
	}


	private void slider_ValueChanged(object sender, ValueChangedEventArgs e)
	{

		double kilo = sliderKilo.Value;
		double boy = SliderBoy.Value / 100;

		lblKilo.Text = "Kilo:" + kilo + "kg";
		lblBoy.Text = "Boy:" + (boy * 100) + "cm";

		double vki = kilo / (boy * boy);

		lblSonuc.Text = "vücut kitle indeksiniz:" + vki.ToString("N2");

		if (vki < 16)
		{
			lblDurum.Text = "durumunuz:ileri düzeyde zayıf";

		}
		else if
			(vki >= 16 && vki <= 16.99)
		{
			lblDurum.Text = "DURUMUNUZ:ORTA DÜZEYDE ZAYIF";
		}
		else if (vki >= 17 && vki <= 18.49)
		{
			lblDurum.Text = "hafif düzeyde zayıf";
		}
		else if (vki >= 18.50 && vki <= 24.9)
		{
			lblDurum.Text = "normal kilolu";

		} else if (vki >= 25 && vki <= 29.99)
		{
			lblDurum.Text = "fazla kilolu";

		}
		else if (vki >= 30 && vki <= 34.99) {
			lblDurum.Text = "1.derece obez";

		}
		else if (vki <= 35 && vki < 39.99)
		{
			lblDurum.Text = "2.derece obez";
		}
		else if (vki > 40){
			lblDurum.Text = "3.derece obez";
		}
	} }
