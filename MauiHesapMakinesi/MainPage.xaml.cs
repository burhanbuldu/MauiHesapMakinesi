using System;
using Microsoft.Maui.Controls;

namespace MauiHesapMakinesi
{
    public partial class MainPage : ContentPage
    {
        double ilkSayi = 0;
        string islem = "";
        bool yeniSayi = true;
        double hafiza = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Sayi_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (lblSonuc.Text == "0" || yeniSayi)
            {
                lblSonuc.Text = "";
                yeniSayi = false;
            }

            lblSonuc.Text += btn.Text;
        }

        private void Operator_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            ilkSayi = Convert.ToDouble(lblSonuc.Text);

            islem = btn.Text;

            lblGecmis.Text = $"{ilkSayi} {islem}";

            yeniSayi = true;
        }

        private void Esittir_Clicked(object sender, EventArgs e)
        {
            try
            {
                double ikinciSayi = Convert.ToDouble(lblSonuc.Text);

                double sonuc = 0;

                switch (islem)
                {
                    case "+":
                        sonuc = ilkSayi + ikinciSayi;
                        break;

                    case "-":
                        sonuc = ilkSayi - ikinciSayi;
                        break;

                    case "×":
                        sonuc = ilkSayi * ikinciSayi;
                        break;

                    case "÷":
                        sonuc = ilkSayi / ikinciSayi;
                        break;
                }

                string gecmis =
                    $"{ilkSayi} {islem} {ikinciSayi} = {sonuc}\n";

                lblTumGecmis.Text =
                    gecmis + lblTumGecmis.Text;

                lblSonuc.Text = sonuc.ToString();

                lblGecmis.Text = "";

                yeniSayi = true;
            }
            catch
            {
                DisplayAlert("Hata",
                    "İşlem yapılamadı",
                    "Tamam");
            }
        }

        private void Temizle_Clicked(object sender, EventArgs e)
        {
            lblSonuc.Text = "0";
            lblGecmis.Text = "";
            ilkSayi = 0;
            islem = "";
        }

        private void Sil_Clicked(object sender, EventArgs e)
        {
            if (lblSonuc.Text.Length > 1)
            {
                lblSonuc.Text =
                    lblSonuc.Text.Substring(
                        0,
                        lblSonuc.Text.Length - 1);
            }
            else
            {
                lblSonuc.Text = "0";
            }
        }

        private void Karekok_Clicked(object sender, EventArgs e)
        {
            double sayi =
                Convert.ToDouble(lblSonuc.Text);

            if (sayi >= 0)
            {
                double sonuc = Math.Sqrt(sayi);

                string gecmis =
                    $"√{sayi} = {sonuc}\n";

                lblTumGecmis.Text =
                    gecmis + lblTumGecmis.Text;

                lblSonuc.Text = sonuc.ToString();
            }
            else
            {
                DisplayAlert("Hata",
                    "Negatif sayı",
                    "Tamam");
            }
        }

        private void Yuzde_Clicked(object sender, EventArgs e)
        {
            double sayi =
                Convert.ToDouble(lblSonuc.Text);

            double sonuc = sayi / 100;

            string gecmis =
                $"{sayi}% = {sonuc}\n";

            lblTumGecmis.Text =
                gecmis + lblTumGecmis.Text;

            lblSonuc.Text = sonuc.ToString();
        }

        private void HafizaEkle_Clicked(object sender, EventArgs e)
        {
            hafiza =
                Convert.ToDouble(lblSonuc.Text);

            DisplayAlert("Hafıza",
                "Sayı hafızaya kaydedildi",
                "Tamam");
        }

        private void TemizleHafiza_Clicked(object sender, EventArgs e)
        {
            hafiza = 0;

            DisplayAlert("Hafıza",
                "Hafıza temizlendi",
                "Tamam");
        }

        private void GecmisGoster_Clicked(object sender, EventArgs e)
        {
            GecmisPanel.IsVisible =
                !GecmisPanel.IsVisible;
        }

        private void GecmisiTemizle_Clicked(object sender, EventArgs e)
        {
            lblTumGecmis.Text = "";
        }
    }
}