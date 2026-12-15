namespace Lojistik_yönetim_sistemi
{
    public partial class nasilOynanirPage : ContentPage
    {
        public nasilOynanirPage()
        {
            InitializeComponent();
        }

        // Seviye butonlarına tıklandığında çalışır
        private void BtnSeviye_Clicked(object sender, EventArgs e)
        {
            Button tiklananButon = (Button)sender;
            string seviyeNo = tiklananButon.ClassId;

            switch (seviyeNo)
            {
                case "1":
                    LblSeviyeBaslik.Text = "Seviye 1: Çırak Şoför";
                    LblSeviyeKurallar.Text = "• Ünvan: Çırak Şoför (0 - 100 XP)\n• Hedef: Gereksiz hızlanmalardan kaçınarak yakıt tasarrufu sağlamak.\n• Kural: Motor devrini ideal yeşil aralıkta tutun, rölantide uzun süre beklemeyin.\n• Puanlama: Depo başına %10 yakıt tasarrufu +50 XP kazandırır.";
                    break;
                case "2":
                    LblSeviyeBaslik.Text = "Seviye 2: Muavin / Yedek Şoför";
                    LblSeviyeKurallar.Text = "• Ünvan: Muavin / Yedek Şoför (100 - 250 XP)\n• Hedef: Yasal sürüş sürelerine uymak ve kaza riskini azaltmak.\n• Kural: 4.5 saatlik sürüş sonrası 45 dakika zorunlu mola verin.\n• Puanlama: Zamanında mola vermek +40 XP, kural ihlali -60 XP ceza getirir.";
                    break;
                case "3":
                    LblSeviyeBaslik.Text = "Seviye 3: Kamyon Kaptanı";
                    LblSeviyeKurallar.Text = "• Ünvan: Kamyon Kaptanı (250 - 500 XP)\n• Hedef: En kısa ve uygun tır rotasını kullanarak zaman kazanmak.\n• Kural: Tır yasaklı şehir içi yollara girmeden akıllı rotayı takip edin.\n• Puanlama: %15 erken teslimat +60 XP kazandırır.";
                    break;
                case "4":
                    LblSeviyeBaslik.Text = "Seviye 4: Yol Kaptanı";
                    LblSeviyeKurallar.Text = "• Ünvan: Yol Kaptanı (500 - 850 XP)\n• Hedef: Yola çıkmadan önce teknik kontrolleri tamamlayarak verim artırmak.\n• Kural: Yola çıkmadan lastik basıncı ve yağ seviyesi kontrolü yapın.\n• Puanlama: Eksiksiz kontrol +30 XP, lastik patlaması riskini sıfırlar.";
                    break;
                case "5":
                    LblSeviyeBaslik.Text = "Seviye 5: Kıdemli Tırcı";
                    LblSeviyeKurallar.Text = "• Ünvan: Kıdemli Tırcı (850 - 1300 XP)\n• Hedef: Yükün kaymasını önleyip yakıt ve sürüş dengesini korumak.\n• Kural: Tonaj limitlerini aşmayın ve yükü dorseye eşit dağıtın.\n• Puanlama: Hasarsız ve dengeli teslimat +70 XP kazandırır.";
                    break;
                case "6":
                    LblSeviyeBaslik.Text = "Seviye 6: Gece Sürücüsü";
                    LblSeviyeKurallar.Text = "• Ünvan: Gece Sürücüsü (1300 - 1800 XP)\n• Hedef: Trafiğin az olduğu saatlerde daha az dur-kalk yaparak ilerlemek.\n• Kural: Gece görüş kurallarına uyun, hız sabitleyiciyi (Cruise Control) aktif kullanın.\n• Puanlama: Düzgün sabit hız sürüşü +80 XP kazandırır.";
                    break;
                case "7":
                    LblSeviyeBaslik.Text = "Seviye 7: Yolların Kurdu";
                    LblSeviyeKurallar.Text = "• Ünvan: Yolların Kurdu (1800 - 2400 XP)\n• Hedef: Yağmurlu ve karlı yollarda ani fren yapmadan verimli ilerlemek.\n• Kural: Retarder (Motor Freni) kullanarak balata aşınmasını ve kaymayı önleyin.\n• Puanlama: Sıfır ani fren +90 XP kazandırır.";
                    break;
                case "8":
                    LblSeviyeBaslik.Text = "Seviye 8: Uluslararası Tırcı (TIR Master)";
                    LblSeviyeKurallar.Text = "• Ünvan: TIR Master (2400 - 3100 XP)\n• Hedef: Gümrük ve bekleme sürelerini minimuma indirmek.\n• Kural: Sınır geçişinde dijital takograf ve beyannameleri önceden hazırlayın.\n• Puanlama: Bekleme yapmadan hızlı geçiş +100 XP kazandırır.";
                    break;
                case "9":
                    LblSeviyeBaslik.Text = "Seviye 9: Filo Kaptanı";
                    LblSeviyeKurallar.Text = "• Ünvan: Filo Kaptanı (3100 - 4000 XP)\n• Hedef: Frigorifik (soğutuculu) dorsede yakıtı verimli kullanarak ürünü korumak.\n• Kural: Dorsenin kapısını gereksiz açmayın, soğutucu motorunu optimumda çalıştırın.\n• Puanlama: Tam ısı koruması ve tasarruf +120 XP kazandırır.";
                    break;
                case "10":
                    LblSeviyeBaslik.Text = "Seviye 10: Efsane Sürücü 👑";
                    LblSeviyeKurallar.Text = "• Ünvan: Efsane Sürücü / Lojistik Kralı (4000+ XP)\n• Hedef: Tüm verimlilik kriterlerini maksimum seviyede uygulamak.\n• Kural: Minimum yakıt, sıfır ihlal, %100 zamanında teslimat ve sıfır hasar.\n• Puanlama: Kusursuz tur tamamlama +200 XP ve Altın Direksiyon Rozeti kazandırır.";
                    break;
            }
        }

        // Ana menüye dönme butonu
        private void BtnGeri_Clicked(object sender, EventArgs e)
        {
            anaMenuPage anaSayfa = new anaMenuPage();
            Application.Current.MainPage = anaSayfa;
        }
    }
}