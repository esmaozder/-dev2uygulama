
using System;
using System.Globalization;
using Microsoft.Maui.Controls;
namespace ödev2uygulama
{
    public partial class KrediHesaplama_sayfasi : ContentPage
    {
        public KrediHesaplama_sayfasi()
        {
            InitializeComponent();
        }

        
        private void sliderVade_ValueChanged(
            object sender, ValueChangedEventArgs e)
        {
            int vade = (int)Math.Round(e.NewValue);

            lblVade.Text = "Seçilen Vade: " + vade + " Ay";
        }

        private async void btnHesapla_Clicked(
            object sender, EventArgs e)
        {
            
            if (pickerKrediTuru.SelectedIndex == -1)
            {
                await DisplayAlert(
                    "Uyarı",
                    "Lütfen kredi türünü seçiniz.",
                    "Tamam");
                return;
            }

          
            bool tutarGecerli = decimal.TryParse(
                txtKrediTutari.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal tutar);

            if (!tutarGecerli || tutar <= 0)
            {
                await DisplayAlert(
                    "Uyarı",
                    "Geçerli bir kredi tutarı giriniz.",
                    "Tamam");
                return;
            }

           
            bool faizGecerli = decimal.TryParse(
                txtFaizOrani.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal faiz);

            if (!faizGecerli || faiz < 0)
            {
                await DisplayAlert(
                    "Uyarı",
                    "Geçerli bir faiz oranı giriniz.",
                    "Tamam");
                return;
            }

            
            int vade = (int)Math.Round(sliderVade.Value);

           
            decimal aylikFaiz = faiz / 100m / 12m;

            decimal aylikTaksit;
            decimal toplamOdeme;

            
            if (aylikFaiz == 0)
            {
                aylikTaksit = tutar / vade;
            }
            else
            {
                
                double r = (double)aylikFaiz;

                double taksit = (double)tutar * r *
                    Math.Pow(1 + r, vade) /
                    (Math.Pow(1 + r, vade) - 1);

                aylikTaksit = (decimal)taksit;
            }

            toplamOdeme = aylikTaksit * vade;

            lblAylikTaksit.Text =
                "Aylık Taksit: " +
                aylikTaksit.ToString("N2") + " TL";

            lblToplamOdeme.Text =
                "Toplam Geri Ödeme: " +
                toplamOdeme.ToString("N2") + " TL";

            lblSonucMesaji.Text =
                pickerKrediTuru.SelectedItem +
                " başarıyla hesaplandı.";
        }
    }
}
