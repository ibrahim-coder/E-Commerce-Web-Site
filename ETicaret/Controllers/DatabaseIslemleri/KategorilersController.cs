using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ETicaret.Models;

namespace ETicaret.Controllers.DatabaseIslemleri
{
    public class KategorilersController : Controller
    {
        private ETicaretDbEntities db = new ETicaretDbEntities();

        // GET: Kategorilers
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Index()
        {
            return View(db.Kategoriler.ToList());
        }
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        // GET: Kategorilers/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Kategorilers/Create
        // Aşırı gönderim saldırılarından korunmak için bağlamak istediğiniz belirli özellikleri etkinleştirin. 
        // Daha fazla bilgi için bkz. https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Create([Bind(Include = "ktgr_id,ktgr_adi,aciklama")] Kategoriler kategoriler)
        {
            if (kategoriler.aciklama != null && kategoriler.ktgr_adi != null)
            {
                if (ModelState.IsValid)
                {
                    db.Kategoriler.Add(kategoriler);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }

                return View(kategoriler);
            }
            else
            {
                ViewBag.Mesaj = "Boş Bırakmayınız";
                return View();
            }

        }

        // GET: Kategorilers/Edit/5
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Kategoriler kategoriler = db.Kategoriler.Find(id);
            if (kategoriler == null)
            {
                return HttpNotFound();
            }
            return View(kategoriler);
        }

        // POST: Kategorilers/Edit/5
        // Aşırı gönderim saldırılarından korunmak için bağlamak istediğiniz belirli özellikleri etkinleştirin. 
        // Daha fazla bilgi için bkz. https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Edit([Bind(Include = "ktgr_id,ktgr_adi,aciklama")] Kategoriler kategoriler)
        {

            if (kategoriler.aciklama != null && kategoriler.ktgr_adi != null)
            {
                if (ModelState.IsValid)
                {
                    db.Entry(kategoriler).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                return View(kategoriler);
            }
            else
            {
                ViewBag.Mesaj = "Boş Bırakmayınız";
                return View();
            }


        }

        // GET: Kategorilers/Delete/5
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Delete(int? id, Kategoriler kategoriler)
        {

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            kategoriler = db.Kategoriler.Find(id);
            if (kategoriler == null)
            {
                return HttpNotFound();
            }
            return View(kategoriler);


        }

        // POST: Kategorilers/Delete/5
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            // Kategori + ürünlerini çek
            var kategori = db.Kategoriler.Include("Urunler").FirstOrDefault(x => x.ktgr_id == id);

            if (kategori == null)
            {
                return HttpNotFound();
            }

            // Ürün varsa silme, ViewBag mesajını doldur
            if (kategori.Urunler != null && kategori.Urunler.Any())
            {
                ViewBag.mesaj = "❌ Bu kategoriye ait ürünler bulunmaktadır. Önce ürünleri siliniz.";
                return View("Delete", kategori);
            }

            db.Kategoriler.Remove(kategori);
            db.SaveChanges();

            return RedirectToAction("Index","Kategorilers");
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
