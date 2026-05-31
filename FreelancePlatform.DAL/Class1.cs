using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace FreelancePlatform.DAL
{
    public class VeritabaniBaglantisi
    {
        private string baglantiCumlesi = "Server=localhost;Port=3305;Database=FreelanceVeritabanı;Uid=root;Pwd=dgrz0548;AllowPublicKeyRetrieval=True;";

        public MySqlConnection BaglantiAl()
        {
            return new MySqlConnection(baglantiCumlesi);
        }
    }

    public class KullaniciVeriErisim
    {
        private VeritabaniBaglantisi baglantiYeticisi = new VeritabaniBaglantisi();

        public bool Ekle(string ad, string soyad, string email)
        {
            using (MySqlConnection baglanti = baglantiYeticisi.BaglantiAl())
            {
                using (MySqlCommand komut = new MySqlCommand("KullaniciEkle", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@p_Ad", ad);
                    komut.Parameters.AddWithValue("@p_Soyad", soyad);
                    komut.Parameters.AddWithValue("@p_Email", email);

                    baglanti.Open();
                    int sonuc = komut.ExecuteNonQuery();
                    return sonuc > 0;
                }
            }
        }

        public DataTable Listele()
        {
            DataTable tablo = new DataTable();
            using (MySqlConnection baglanti = baglantiYeticisi.BaglantiAl())
            {
                using (MySqlCommand komut = new MySqlCommand("KullaniciListele", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    using (MySqlDataAdapter adapte = new MySqlDataAdapter(komut))
                    {
                        adapte.Fill(tablo);
                    }
                }
            }
            return tablo;
        }
    }
}