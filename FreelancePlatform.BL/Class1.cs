using System;
using System.Data;
using FreelancePlatform.DAL;

namespace FreelancePlatform.BL
{
    public class  KullaniciYonetici
    {
        private KullaniciVeriErisim veriErisim = new KullaniciVeriErisim();
         public bool YeniKullaniciEkle(string ad, string soyad, string email)
        {
            if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(soyad) || string.IsNullOrEmpty(email))
            {
                return false;
            }
            if (!email.Contains("@"))
            {
                return false;
            }
            return veriErisim.Ekle(ad, soyad, email);
        }
        public DataTable TumKullanicilariGetir()
        {
            return veriErisim.Listele();
        }
    }
}