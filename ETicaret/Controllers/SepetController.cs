using ETicaret.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ETicaret.Controllers
{
    public class SepetController : Controller
    {
        ETicaretDbEntities db = new ETicaretDbEntities();
        // GET: Sepet
        public ActionResult Index()
        {
            if (Session["KullaniciID"] == null)
                return RedirectToAction("Giris", "Hesap");

            int kullaniciId = (int)Session["KullaniciID"];

            var sepet = db.Sepet_Urunleri
               .Where(x => x.kullanici_id == kullaniciId)
               .Include(x => x.Urun_Ozellikleri)   // 🔴 burası çok önemli
               .ToList();

            int sepetCount = db.Sepet_Urunleri
                       .Where(x => x.kullanici_id == kullaniciId)
                       .Sum(x => (int?)x.adet) ?? 0;

            ViewBag.SepetCount = sepetCount;

            return View(sepet);

        }
        [HttpPost]
        public ActionResult SepeteEkle(int ozellikId, int adet = 1)
        {
            try
            {
                if (Session["KullaniciID"] == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "login-required",
                        redirectUrl = Url.Action("Giris", "Hesap")
                    }, JsonRequestBehavior.AllowGet);
                }

                int kullaniciId = (int)Session["KullaniciID"];

                var sepetItem = db.Sepet_Urunleri
                                  .FirstOrDefault(x => x.kullanici_id == kullaniciId && x.ozellik_id == ozellikId);

                if (sepetItem != null)
                {
                    sepetItem.adet += adet; // burda seçilen adet kadar artır
                }
                else
                {
                    db.Sepet_Urunleri.Add(new Sepet_Urunleri
                    {
                        kullanici_id = kullaniciId,
                        ozellik_id = ozellikId,
                        adet = adet, // burda seçilen adet kaydediliyor
                        eklenme_tarihi = DateTime.Now
                    });
                }

                db.SaveChanges();

                int toplamAdet = db.Sepet_Urunleri
                                   .Where(x => x.kullanici_id == kullaniciId)
                                   .Sum(x => x.adet);

                return Json(new { success = true, count = toplamAdet }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Beklenmeyen bir hata oluştu: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public ActionResult AdetGuncelle(int id, string islem)
        {
            var sepetItem = db.Sepet_Urunleri.FirstOrDefault(x => x.sepet_id == id);
            if (sepetItem != null)
            {
                // Ürünün stok bilgisini al
                var urun = db.Urun_Ozellikleri.FirstOrDefault(u => u.ozellik_id == sepetItem.ozellik_id);

                if (islem == "arttir" && urun != null)
                {
                    if (sepetItem.adet < urun.stok_adet)  // stok kontrolü
                    {
                        sepetItem.adet++;
                        db.SaveChanges();
                    }
                    else
                    {
                        TempData["Mesaj"] = $"Maksimum stok adedine ulaştınız: {urun.stok_adet}";
                        TempData["MesajTipi"] = "hata";
                    }
                }
                else if (islem == "azalt" && sepetItem.adet > 1)
                {
                    sepetItem.adet--;
                    db.SaveChanges();
                }
            }
            return RedirectToAction("Index");
        }


        [HttpPost]
        public ActionResult Sil(int id)
        {
            var sepetItem = db.Sepet_Urunleri.FirstOrDefault(x => x.sepet_id == id);
            if (sepetItem != null)
            {
                db.Sepet_Urunleri.Remove(sepetItem);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public ActionResult SepetPartial()
        {
            try
            {
                // Kullanıcı giriş yapmamışsa boş sepet dön
                if (Session["KullaniciID"] == null)
                {
                    return PartialView("_SepetPartial", Enumerable.Empty<Sepet_Urunleri>());
                }

                int kullaniciId = (int)Session["KullaniciID"];

                // Kullanıcıya ait sepeti getir
                var sepet = db.Sepet_Urunleri
                              .Include(s => s.Urun_Ozellikleri.Urunler) // navigation property
                              .Where(s => s.kullanici_id == kullaniciId)
                              .ToList();

                return PartialView("_SepetPartial", sepet);
            }
            catch
            {
                // Hata olursa boş sepet dönsün
                return PartialView("_SepetPartial", Enumerable.Empty<Sepet_Urunleri>());
            }
        }
    }
}