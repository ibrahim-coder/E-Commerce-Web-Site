using ETicaret.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ETicaret.Controllers
{
    public class OdemeController : Controller
    {
        ETicaretDbEntities db = new ETicaretDbEntities();
        // GET: Odeme
        public ActionResult Odeme()
        {
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Giris", "Hesap");
            }

            int kullaniciId = (int)Session["KullaniciID"];

            // Kullanıcının adreslerini getir
            var adresler = db.Adresler.Where(x => x.kullanici_id == kullaniciId).ToList();

            return View(adresler);
        }
        // Adres seçme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AdresSec(int adresId)
        {
            Session["SecilenAdresId"] = adresId; // ödeme yaparken kullanılacak

            return RedirectToAction("Odeme");
        }
        // Ödeme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult OdemeYap(string kartIsim, string kartNo, string sonAy, string sonYil, string cvv)
        {
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Giris", "Hesap");
            }

            int kullaniciId = (int)Session["KullaniciID"];
            int adresId = Session["SecilenAdresId"] != null ? (int)Session["SecilenAdresId"] : 0;

            if (adresId == 0)
            {
                TempData["Mesaj"] = "Lütfen bir adres seçin!";
                return RedirectToAction("Odeme");
            }
            // Sepeti al
            var sepetUrunleri = db.Sepet_Urunleri
                                  .Where(x => x.kullanici_id == kullaniciId)
                                  .ToList();


            // Toplam fiyat hesapla
            decimal toplamFiyat = sepetUrunleri.Sum(x => x.adet * x.Urun_Ozellikleri.Urunler.fiyat);

            // KDV hesapla (%20)
            decimal kdv = toplamFiyat * 0.20m;
            // Basit bir ödeme simülasyonu
            //
            // Ödeme başarılı varsayalım
            bool odemeBasarili = true;

            if (odemeBasarili)
            {              

                if (!sepetUrunleri.Any())
                {
                    TempData["Mesaj"] = "Sepetiniz boş, ödeme yapılamaz.";
                    return RedirectToAction("Odeme");
                }

                // 1 adet sipariş oluştur
                var siparis = new Siparisler
                {
                    kullanici_id = kullaniciId,
                    teslimat_adres_id = adresId,
                    fatura_adres_id = adresId,
                    siparis_tarihi = DateTime.Now,
                    durum = "Hazırlanıyor",
                    toplam_tutar = toplamFiyat,
                    kdv = (int?)kdv
                };

                db.Siparisler.Add(siparis);
                db.SaveChanges(); // sipariş ID almak için kaydediyoruz

                // Sepet ürünlerini siparişe taşı
                foreach (var item in sepetUrunleri)
                {
                    var siparisUrun = new Siparis_Urunleri
                    {
                        siparis_id = siparis.siparis_id,
                        ozellik_id = item.ozellik_id,
                        adet = item.adet,
                        fiyat = item.Urun_Ozellikleri.Urunler.fiyat
                    };
                    db.Siparis_Urunleri.Add(siparisUrun);
                    // Stok adedini güncelle
                    var urunOzellik = db.Urun_Ozellikleri.FirstOrDefault(u => u.ozellik_id == item.ozellik_id);
                    if (urunOzellik != null)
                    {
                        urunOzellik.stok_adet -= item.adet;
                        if (urunOzellik.stok_adet < 0) urunOzellik.stok_adet = 0; // stok 0’ın altına düşmesin
                    }
                }

                db.Sepet_Urunleri.RemoveRange(sepetUrunleri);
                db.SaveChanges();

                TempData["Mesaj"] = "Ödemeniz başarıyla alındı! Siparişiniz hazırlanıyor. Siparişlerim Sayfasına Giderek Görebilirsiniz";
                return RedirectToAction("Index", "Home");
            }
            else
            {
                TempData["Mesaj"] = "Ödeme başarısız oldu. Lütfen tekrar deneyin.";
                return RedirectToAction("Odeme");
            }
        }
    }
}

