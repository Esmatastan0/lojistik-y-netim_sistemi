using MySqlConnector;
using System.Collections.ObjectModel;

namespace Lojistik_yönetim_sistemi
{
    public class Veritabani
    {
        private string sunucuBaglantisi = "Server=localhost;Port=3307;Uid=root;Pwd=;";
        private string veritabaniBaglantisi = "Server=localhost;Port=3307;Database=LojistikDB;Uid=root;Pwd=;";

        public Veritabani()
        {
            VeritabaniniHazirla();
        }

        public void VeritabaniniHazirla()
        {
            try
            {
                using (var baglanti = new MySqlConnection(sunucuBaglantisi))
                {
                    baglanti.Open();
                    string dbSorgu = "CREATE DATABASE IF NOT EXISTS LojistikDB;";
                    using (var komut = new MySqlCommand(dbSorgu, baglanti))
                    {
                        komut.ExecuteNonQuery();
                    }
                }

                using (var baglanti = new MySqlConnection(veritabaniBaglantisi))
                {
                    baglanti.Open();
                    string tabloSorgu = @"
                        CREATE TABLE IF NOT EXISTS Kullanicilar (
                            Id INT AUTO_INCREMENT PRIMARY KEY,
                            Ad VARCHAR(50) NOT NULL,
                            Soyad VARCHAR(50) NOT NULL,
                            Sifre VARCHAR(50) NOT NULL,
                            Rol VARCHAR(30) NOT NULL,
                            Puan INT DEFAULT 0
                        );";

                    using (var komut = new MySqlCommand(tabloSorgu, baglanti))
                    {
                        komut.ExecuteNonQuery();
                    }

                    string kontrolSorgu = "SELECT COUNT(*) FROM Kullanicilar";
                    using (var komut = new MySqlCommand(kontrolSorgu, baglanti))
                    {
                        long sayi = Convert.ToInt64(komut.ExecuteScalar());
                        if (sayi == 0)
                        {
                            string veriEkleSorgu = @"
                                INSERT INTO Kullanicilar (Ad, Soyad, Sifre, Rol, Puan) VALUES
                                ('Ahmet', 'Yılmaz', '1234', 'Admin', 120),
                                ('Ali', 'Demir', '4321', 'Sürücü', 85),
                                ('Mehmet', 'Kaya', '1111', 'Sürücü', 64),
                                ('Emre', 'Çelik', '2222', 'Depo', 92);";

                            using (var ekleKomut = new MySqlCommand(veriEkleSorgu, baglanti))
                            {
                                ekleKomut.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Veritabanı Kurulum Hatası: " + ex.Message);
            }
        }

        public ObservableCollection<KullaniciModel> KullanicilariGetir()
        {
            var liste = new ObservableCollection<KullaniciModel>();

            try
            {
                using (var baglanti = new MySqlConnection(veritabaniBaglantisi))
                {
                    baglanti.Open();
                    string sorgu = "SELECT * FROM Kullanicilar";
                    using (var komut = new MySqlCommand(sorgu, baglanti))
                    using (var oku = komut.ExecuteReader())
                    {
                        while (oku.Read())
                        {
                            liste.Add(new KullaniciModel
                            {
                                Id = Convert.ToInt32(oku["Id"]),
                                Ad = oku["Ad"].ToString(),
                                Soyad = oku["Soyad"].ToString(),
                                Sifre = oku["Sifre"].ToString(),
                                Rol = oku["Rol"].ToString(),
                                Puan = Convert.ToInt32(oku["Puan"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Veri Çekme Hatası: " + ex.Message);
            }

            return liste;
        }

        public bool KullaniciEkle(KullaniciModel k)
        {
            using (var baglanti = new MySqlConnection(veritabaniBaglantisi))
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Kullanicilar (Ad, Soyad, Sifre, Rol, Puan) VALUES (@ad, @soyad, @sifre, @rol, @puan)";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", k.Ad);
                    komut.Parameters.AddWithValue("@soyad", k.Soyad);
                    komut.Parameters.AddWithValue("@sifre", k.Sifre);
                    komut.Parameters.AddWithValue("@rol", k.Rol);
                    komut.Parameters.AddWithValue("@puan", k.Puan);
                    return komut.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool PuanGuncelle(int id, int yeniPuan)
        {
            using (var baglanti = new MySqlConnection(veritabaniBaglantisi))
            {
                baglanti.Open();
                string sorgu = "UPDATE Kullanicilar SET Puan = @puan WHERE Id = @id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@puan", yeniPuan);
                    komut.Parameters.AddWithValue("@id", id);
                    return komut.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool KullaniciSil(int id)
        {
            using (var baglanti = new MySqlConnection(veritabaniBaglantisi))
            {
                baglanti.Open();
                string sorgu = "DELETE FROM Kullanicilar WHERE Id = @id";
                using (var komut = new MySqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", id);
                    return komut.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}