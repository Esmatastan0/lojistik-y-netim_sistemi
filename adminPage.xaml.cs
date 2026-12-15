using System.Collections.ObjectModel;

namespace Lojistik_yönetim_sistemi
{
    public partial class adminPage : ContentPage
    {
        Veritabani db = new Veritabani();
        ObservableCollection<KullaniciModel> kullanicilar;

        public adminPage()
        {
            InitializeComponent();
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            kullanicilar = db.KullanicilariGetir();
            KullaniciListesi.ItemsSource = kullanicilar;
        }

        private void OnKullaniciEkleClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtSifre.Text) ||
                pckRol.SelectedItem == null)
            {
                DisplayAlert("Hata", "Lütfen tüm alanları doldurun!", "Tamam");
                return;
            }

            var yeniKullanici = new KullaniciModel
            {
                Ad = txtAd.Text,
                Soyad = txtSoyad.Text,
                Sifre = txtSifre.Text,
                Rol = pckRol.SelectedItem.ToString(),
                Puan = 0
            };

            if (db.KullaniciEkle(yeniKullanici))
            {
                DisplayAlert("Başarılı", "Kullanıcı eklendi.", "Tamam");
                txtAd.Text = "";
                txtSoyad.Text = "";
                txtSifre.Text = "";
                pckRol.SelectedIndex = -1;
                VerileriYukle();
            }
        }

        // Puan Güncelle Butonu
        private void OnPuanGuncelleClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var kullanici = button?.BindingContext as KullaniciModel;

            // Kutudaki puan değerini alıyoruz
            var parentGrid = button?.Parent as HorizontalStackLayout;
            var entry = parentGrid?.Children.FirstOrDefault(c => c is Entry) as Entry;

            if (kullanici != null && entry != null && int.TryParse(entry.Text, out int yeniPuan))
            {
                if (db.PuanGuncelle(kullanici.Id, yeniPuan))
                {
                    DisplayAlert("Başarılı", $"{kullanici.Ad} isimli kullanıcının puanı {yeniPuan} olarak güncellendi.", "Tamam");
                    VerileriYukle();
                }
            }
            else
            {
                DisplayAlert("Hata", "Lütfen geçerli bir sayı girin!", "Tamam");
            }
        }

        private async void OnKullaniciSilClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var kullanici = button?.BindingContext as KullaniciModel;

            if (kullanici != null)
            {
                bool cevap = await DisplayAlert("Silme Onayı", $"{kullanici.Ad} kullanıcısını silmek istiyor musunuz?", "Evet", "Hayır");
                if (cevap)
                {
                    if (db.KullaniciSil(kullanici.Id))
                    {
                        VerileriYukle();
                    }
                }
            }
        }

        private async void OnCikisYapClicked(object sender, EventArgs e)
        {
            await Navigation.PopToRootAsync();
        }
    }
}