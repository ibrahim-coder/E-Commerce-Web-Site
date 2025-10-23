using ETicaret.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ETicaret.Controllers
{
    public class AdresController : Controller
    {
        ETicaretDbEntities db = new ETicaretDbEntities();
        // GET: Adres
        public ActionResult Adreslerim()
        {
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Giris", "Hesap");
            }

            int kullaniciId = (int)Session["KullaniciID"];
            var adresler = db.Adresler.Where(a => a.kullanici_id == kullaniciId).ToList();

            return View(adresler);
        }
        [HttpGet]
        public ActionResult AdresEkle()
        {
            return View();
        }
        [HttpPost]

        public ActionResult AdresEkle(Adresler model,string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Giris", "Hesap");
            }

            int kullaniciId = (int)Session["KullaniciID"];
            model.kullanici_id = kullaniciId;

            db.Adresler.Add(model);
            db.SaveChanges();

            // Eğer returnUrl geldiyse oraya dön
            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }

            // Default: Adreslerim sayfası
            return RedirectToAction("Adreslerim");
        }

        // Adres silme
        [HttpPost]
        public ActionResult AdresSil(int id)
        {
            var adres = db.Adresler.Find(id);
            if (adres != null)
            {
                db.Adresler.Remove(adres);
                db.SaveChanges();
            }
            return RedirectToAction("Adreslerim");
        }

        // Adres düzenleme sayfası
        public ActionResult AdresDuzenle(int id)
        {
            var adres = db.Adresler.Find(id);
            if (adres == null)
                return RedirectToAction("Adreslerim");

            return View(adres);
        }

        [HttpPost]
        public ActionResult AdresDuzenle(Adresler model)
        {
            if (ModelState.IsValid)
            {
                var adres = db.Adresler.Find(model.id);
                if (adres != null)
                {
                    adres.baslik = model.baslik;
                    adres.adres_satir1 = model.adres_satir1;
                    adres.adres_satir2 = model.adres_satir2;
                    adres.sehir = model.sehir;
                    adres.ilce = model.ilce;
                    adres.posta_kodu = model.posta_kodu;
                    adres.ulke = model.ulke;

                    db.SaveChanges();
                }
                return RedirectToAction("Adreslerim");
            }
            return View(model);
        }
    }
}