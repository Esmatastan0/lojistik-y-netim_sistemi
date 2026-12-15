using System.Linq;

namespace Lojistik_yönetim_sistemi
{
    public partial class MainPage : ContentPage
    {
        Veritabani db = new Veritabani();

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnGirisYapClicked(object sender, EventArgs e)
        {
            string girilenAd = txtAd.Text?.Trim();
            string girilenSoyad = txtSoyad.Text?.Trim();
            string girilenSifre = txtSifre.Text?.Trim();
            string secilenRol = pckGirisTuru.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(girilenAd) ||
                string.IsNullOrWhiteSpace(girilenSoyad) ||
                string.IsNullOrWhiteSpace(girilenSifre) ||
                secilenRol == null)
            {
                await DisplayAlert("Giriş Engellendi", "Lütfen tüm bilgileri doldurun ve rol seçin!", "Tamam");
                return;
            }

            var kullanicilar = db.KullanicilariGetir();
            var eslesenKullanici = kullanicilar.FirstOrDefault(k =>
                k.Ad.Equals(girilenAd, StringComparison.OrdinalIgnoreCase) &&
                k.Soyad.Equals(girilenSoyad, StringComparison.OrdinalIgnoreCase) &&
                k.Sifre == girilenSifre &&
                k.Rol.Equals(secilenRol, StringComparison.OrdinalIgnoreCase));

            if (eslesenKullanici == null)
            {
                await DisplayAlert("Erişim Reddedildi", "Veritabanında böyle bir kullanıcı bulunamadı!", "Tamam");
                return;
            }

            if (eslesenKullanici.Rol == "Admin")
            {
                await Navigation.PushAsync(new adminPage());
            }
            else
            {
                await Navigation.PushAsync(new anaMenuPage(eslesenKullanici));
            }
        }
    }
}