using Microsoft.AspNetCore.Mvc;
using FreelancePlatform.BL;
using System.Data;

namespace FreelancePlatform.UI.Controllers
{
    public class KullaniciController : Controller
    {
        private KullaniciYonetici isYoneticisi = new KullaniciYonetici();

        [HttpGet]
        public IActionResult Listele()
        {
            DataTable tablo = isYoneticisi.TumKullanicilariGetir();
            return View(tablo);
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(string ad, string soyad, string email)
        {
            bool sonuc = isYoneticisi.YeniKullaniciEkle(ad, soyad, email);

            if (sonuc)
            {
                return RedirectToAction("Listele");
            }

            ViewBag.HataMesaji = "Kullanici ekleme islemi basarisiz oldu.";
            return View();
        }
    }
}
