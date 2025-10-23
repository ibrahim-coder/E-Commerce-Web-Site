using ETicaret.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace ETicaret.Controllers
{
    public class AdminController : Controller
    {
        private ETicaretDbEntities db = new ETicaretDbEntities();
        // GET: Admin
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Index()
        {
            var siparisler = db.Siparisler.Include("Kullanicilar").ToList();

            ViewBag.ToplamSatis = siparisler.Sum(s => s.toplam_tutar);
            ViewBag.ToplamSiparis = siparisler.Count();
            ViewBag.ToplamMusteri = db.Kullanicilar.Count();
            ViewBag.ToplamUrun = db.Urun_Ozellikleri.Sum(u => u.stok_adet);

            // Aylık satış grafiği (son 6 ay)
            var aylikEtiketler = new List<string>();
            var aylikSatis = new List<decimal>();
            for (int i = 5; i >= 0; i--)
            {
                var ay = DateTime.Now.AddMonths(-i);
                var ayBaslangic = new DateTime(ay.Year, ay.Month, 1);
                var ayBitis = ayBaslangic.AddMonths(1).AddSeconds(-1); // ayın son günü, 23:59:59

                var aySiparisleri = siparisler
                    .Where(s => s.siparis_tarihi >= ayBaslangic && s.siparis_tarihi <= ayBitis);

                aylikEtiketler.Add(ay.ToString("MMM"));
                aylikSatis.Add(aySiparisleri.Sum(s => s.toplam_tutar));
            }
            ViewBag.AylikEtiketler = aylikEtiketler;
            ViewBag.AylikSatis = aylikSatis;

            return View(siparisler);
        }
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Musteriler(string search, string durum, DateTime? baslangic, DateTime? bitis)
        {
            // Müşteri listesi
            var musteriList = db.Kullanicilar.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                musteriList = musteriList.Where(x => x.ad.Contains(search)
                                                   || x.soyad.Contains(search)
                                                   || x.eposta.Contains(search)
                                                   || x.telefon.Contains(search));

            if (baslangic.HasValue)
                musteriList = musteriList.Where(x => x.olusturma_tarihi >= baslangic.Value);

            if (bitis.HasValue)
                musteriList = musteriList.Where(x => x.olusturma_tarihi <= bitis.Value);

            var model = musteriList.ToList();

            // Her müşteri için sipariş sayısı ve toplam harcama
            var musteriStats = model.Select(m => new
            {
                Id = m.kul_id,
                SiparisSayisi = db.Siparisler.Count(s => s.kullanici_id == m.kul_id),
                ToplamHarcama = db.Siparisler.Where(s => s.kullanici_id == m.kul_id).Sum(s => (decimal?)s.toplam_tutar) ?? 0
            })
            .ToDictionary(x => x.Id, x => new { x.SiparisSayisi, x.ToplamHarcama }); // <-- value ekledik

            ViewBag.MusteriStats = musteriStats;

            // Toplamlar
            ViewBag.ToplamSatis = db.Siparisler.Sum(s => (decimal?)s.toplam_tutar) ?? 0;
            ViewBag.ToplamSiparis = db.Siparisler.Count();
            ViewBag.ToplamMusteri = db.Kullanicilar.Count();

            // Bu ayın yeni kayıtları
            ViewBag.YeniKayit = db.Kullanicilar
                .Count(x => DbFunctions.TruncateTime(x.olusturma_tarihi).Value.Month == DateTime.Now.Month
                         && DbFunctions.TruncateTime(x.olusturma_tarihi).Value.Year == DateTime.Now.Year);

            // Toplam harcama (müşteri bazlı değil, genel)
            ViewBag.ToplamHarcama = db.Siparisler.Sum(s => (decimal?)s.toplam_tutar) ?? 0;

            // Grafik verisi: aylık yeni müşteri sayısı
            var aylik = db.Kullanicilar
                .GroupBy(x => new
                {
                    Ay = DbFunctions.TruncateTime(x.olusturma_tarihi).Value.Month,
                    Yil = DbFunctions.TruncateTime(x.olusturma_tarihi).Value.Year
                })
                .Select(g => new
                {
                    Ay = g.Key.Ay,
                    Yil = g.Key.Yil,
                    Sayi = g.Count()
                })
                .OrderBy(x => x.Yil)
                .ThenBy(x => x.Ay)
                .ToList();

            ViewBag.MusteriAylar = JsonConvert.SerializeObject(aylik.Select(x => $"{x.Ay}/{x.Yil}"));
            ViewBag.MusteriSayi = JsonConvert.SerializeObject(aylik.Select(x => x.Sayi));

            return View(model);
        }
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Urunler()
        {
            ViewBag.Kategoriler = db.Kategoriler.ToList();
            var urunler = db.Urunler.Include(u => u.Kategoriler).ToList();
            return View(urunler);
        }
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Faturalar()
        {
            return View();
        }
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Raporlar()
        {
            return View();
        }
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Siparisler()
        {
            return View();
        }
        public ActionResult Filtrele(string search, int? kategoriId)
        {
            var urunler = db.Urunler.Include(u => u.Kategoriler).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                urunler = urunler.Where(u => u.urun_ad.Contains(search));
            }

            if (kategoriId.HasValue)
            {
                urunler = urunler.Where(u => u.kategori_id == kategoriId.Value);
            }

            return PartialView("_UrunListPartial", urunler.ToList());
        }

    }
}