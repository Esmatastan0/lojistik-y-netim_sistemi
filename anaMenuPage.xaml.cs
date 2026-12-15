namespace Lojistik_yönetim_sistemi
{
    public partial class anaMenuPage : ContentPage
    {
        private KullaniciModel _aktifKullanici;

        // Parametresiz Kurucu (Diğer sayfalardan geçiş hatalarını önler)
        public anaMenuPage()
        {
            InitializeComponent();
        }

        // Kullanıcı nesnesi alan esas Kurucu
        public anaMenuPage(KullaniciModel kullanici)
        {
            InitializeComponent();
            _aktifKullanici = kullanici;

            if (_aktifKullanici != null)
            {
                lblKarsilama.Text = $"Hoş Geldin, {_aktifKullanici.Ad} {_aktifKullanici.Soyad}";
                lblPuan.Text = $"Puan: {_aktifKullanici.Puan}";

                double progress = Math.Min(1.0, _aktifKullanici.Puan / 100.0);
                pnlProgress.Progress = progress;

                if (_aktifKullanici.Puan < 50)
                    lblSeviye.Text = "Seviye 1: Çırak şoför";
                else if (_aktifKullanici.Puan < 100)
                    lblSeviye.Text = "Seviye 2: Usta şoför";
                else
                    lblSeviye.Text = "Seviye 3: Baş Şoför";
            }
        }

        private async void OnSimulasyonTapped(object sender, EventArgs e)
        {
            await DisplayAlert("Simülasyon", "Görev simülasyonu başlatılıyor...", "Tamam");
        }

        private async void OnLiderlikTapped(object sender, EventArgs e)
        {
            await DisplayAlert("Liderlik Tablosu", "En yüksek puanlı sürücüler sıralanıyor.", "Tamam");
        }

        private async void OnKullaniciYonetimiTapped(object sender, EventArgs e)
        {
            if (_aktifKullanici != null && _aktifKullanici.Rol == "Admin")
            {
                await Navigation.PushAsync(new adminPage());
            }
            else
            {
                await DisplayAlert("Erişim Engellendi", "Kullanıcı yönetimi alanına sadece Admin yetkisi olanlar erişebilir!", "Tamam");
            }
        }

        private async void OnNasilOynanirTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new nasilOynanirPage());
        }

        private async void OnCikisYapClicked(object sender, EventArgs e)
        {
            await Navigation.PopToRootAsync();
        }
    }
}