using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ETicaret.Models;
using System.Data.SqlTypes;

namespace ETicaret.Controllers.DatabaseIslemleri
{
    public class UrunlersController : Controller
    {
        private ETicaretDbEntities db = new ETicaretDbEntities();

        // GET: Urunlers/Details/5
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Urunler urunler = db.Urunler.Find(id);
            if (urunler == null)
            {
                return HttpNotFound();
            }
            return View(urunler);
        }

        // GET: Urunlers/Create
        [HttpGet]
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Create()
        {
            ViewBag.kategori_id = new SelectList(db.Kategoriler, "ktgr_id", "ktgr_adi");
            return View();
        }

        // POST: Urunlers/Create
        // Aşırı gönderim saldırılarından korunmak için bağlamak istediğiniz belirli özellikleri etkinleştirin. 
        // Daha fazla bilgi için bkz. https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Create([Bind(Include = "urun_id,urun_ad,aciklama,stok_kod,kategori_id,fiyat,resim_url,olusturulma_tarihi")] Urunler urunler, HttpPostedFileBase resim_url)
        {
            if (ModelState.IsValid)
            {
                if (Request.Files.Count > 0)
                {
                    string image = Path.GetFileName(Request.Files[0].FileName);
                    string path = Path.GetExtension(Request.Files[0].FileName);
                    string yol = "~/Resimler/" + image + path;
                    Request.Files[0].SaveAs(Server.MapPath(yol));
                    urunler.resim_url = "/Resimler/" + image + path;
                }
                urunler.olusturulma_tarihi = DateTime.Now;
                db.Urunler.Add(urunler);
                db.SaveChanges();
                return RedirectToAction("Urunler", "Admin");

            }
            ViewBag.kategori_id = new SelectList(db.Kategoriler, "ktgr_id", "ktgr_adi", urunler.kategori_id);
            return View(urunler);
        }

        // GET: Urunlers/Edit/5
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Urunler urunler = db.Urunler.Find(id);
            if (urunler == null)
            {
                return HttpNotFound();
            }
            ViewBag.kategori_id = new SelectList(db.Kategoriler, "ktgr_id", "ktgr_adi", urunler.kategori_id);
            return View(urunler);
        }

        // POST: Urunlers/Edit/5
        // Aşırı gönderim saldırılarından korunmak için bağlamak istediğiniz belirli özellikleri etkinleştirin. 
        // Daha fazla bilgi için bkz. https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Edit([Bind(Include = "urun_id,urun_ad,aciklama,stok_kod,kategori_id,fiyat,resim_url,olusturulma_tarihi")] Urunler urunler, HttpPostedFileBase resim_url)
        {
            if (ModelState.IsValid)
            {
                if (Request.Files.Count > 0 && Request.Files[0].ContentLength > 0)
                {

                    string image = Path.GetFileName(Request.Files[0].FileName);
                    string path = Path.GetExtension(Request.Files[0].FileName);
                    string yol = "~/Resimler/" + image + path;
                    Request.Files[0].SaveAs(Server.MapPath(yol));
                    urunler.resim_url = "/Resimler/" + image + path;
                }
                urunler.olusturulma_tarihi = DateTime.Now;
                db.Entry(urunler).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Urunler","Admin");
            }
            ViewBag.kategori_id = new SelectList(db.Kategoriler, "ktgr_id", "ktgr_adi", urunler.kategori_id);
            return View(urunler);
        }

        // GET: Urunlers/Delete/5
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Urunler urunler = db.Urunler.Find(id);
            if (urunler == null)
            {
                return HttpNotFound();
            }
            return View(urunler);
        }

        // POST: Urunlers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult DeleteConfirmed(int id)
        {
            var urun = db.Urunler.Find(id);

            if (urun != null)
            {
                // İlgili tüm özellikleri sil
                var ozellikler = db.Urun_Ozellikleri
                                   .Where(o => o.urun_id == id)
                                   .ToList();

                if (ozellikler.Any())
                {
                    db.Urun_Ozellikleri.RemoveRange(ozellikler);
                }

                // Ürünü sil
                db.Urunler.Remove(urun);
                db.SaveChanges();
            }

            return RedirectToAction("Urunler","Admin");
        }

        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
