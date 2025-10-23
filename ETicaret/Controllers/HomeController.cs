using ETicaret.Models;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList.Mvc;
using System.Data.Entity;

namespace ETicaret.Controllers
{

    public class HomeController : Controller
    {
        ETicaretDbEntities db = new ETicaretDbEntities();
        public ActionResult Index(string kategori="Fırsat Ürünleri")
        {
            var urunler=db.Urun_Ozellikleri.Where(u => u.Urunler.Kategoriler.ktgr_adi == kategori).OrderBy(u => u.urun_id).ToList();
            ViewBag.secilikategori = kategori;
            return View(urunler);
        }
        public ActionResult Hesap()
        {
            return View();
        }
        public ActionResult Sepet()
        {
            return View();
        }
        public ActionResult Urunler() // query string ile alıyoruz
        {
            var model = db.Urun_Ozellikleri.ToList();
            return View(model); // Partial değil, normal view
        }
        [HttpGet]
        public PartialViewResult Filtrele(string kategori, decimal? minFiyat, decimal? maxFiyat, string renk, string malzeme, string sirala)
        {
            var urunler = db.Urun_Ozellikleri.AsQueryable();

            // ✅ Kategori filtresi
            if (!string.IsNullOrEmpty(kategori))
            {
                urunler = urunler.Where(x => x.Urunler.Kategoriler.ktgr_adi.ToString() == kategori);
            }

            // ✅ Fiyat filtresi
            if (minFiyat.HasValue)
            {
                urunler = urunler.Where(x => x.Urunler.fiyat >= minFiyat.Value);
            }
            if (maxFiyat.HasValue)
            {
                urunler = urunler.Where(x => x.Urunler.fiyat <= maxFiyat.Value);
            }

            // ✅ Renk filtresi
            if (!string.IsNullOrEmpty(renk))
            {
                urunler = urunler.Where(x => x.renk == renk);
            }

            // ✅ Malzeme filtresi
            if (!string.IsNullOrEmpty(malzeme))
            {
                urunler = urunler.Where(x => x.malzeme == malzeme);
            }

            // ✅ Sıralama (her zaman filtrelemeden sonra)
            var s = (sirala ?? "").ToLowerInvariant();

            if (s == "fiyatartan")
                urunler = urunler.OrderBy(x => x.Urunler.fiyat);
            else if (s == "fiyatazalan")
                urunler = urunler.OrderByDescending(x => x.Urunler.fiyat);
            else if (s == "yeni")
                urunler = urunler.OrderByDescending(x => x.Urunler.olusturulma_tarihi); // kendi alanına göre

            return PartialView("_UrunListe", urunler.ToList());
        }

        public ActionResult Hakkimizda()
        {
            return View();
        }
        public ActionResult Iletisim()
        {
            return View();
        }
        public ActionResult UrunDetay(int id)
        {
            var urun = db.Urun_Ozellikleri.FirstOrDefault(x => x.ozellik_id == id);
            if (urun == null)
            {
                return HttpNotFound();
            }
            return View(urun);
        }
        public ActionResult Ara(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return RedirectToAction("Index", "Home"); // boşsa ana sayfaya dön
            }

            var urunler = db.Urun_Ozellikleri
                            .Where(u => u.Urunler.urun_ad.ToLower().Contains(q.ToLower()))
                            .ToList();

            return View("Urunler", urunler);
        }
    }
}