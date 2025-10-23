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
    public class Urun_OzelliklerisController : Controller
    {
        private ETicaretDbEntities db = new ETicaretDbEntities();

        // GET: Urun_Ozellikleri
        // GET: Urun_Ozellikleri/Index/5
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Index(int id)
        {
            var urun_Ozellikleri = db.Urun_Ozellikleri
                                      .Include(u => u.Urunler)
                                      .Where(u => u.urun_id == id)
                                      .ToList();

            ViewBag.Urun = db.Urunler.Find(id); // ürün bilgilerini başlıkta göstermek için
            return View(urun_Ozellikleri);
        }


        // GET: Urun_Ozellikleri/Details/5
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Urun_Ozellikleri urun_Ozellikleri = db.Urun_Ozellikleri.Find(id);
            if (urun_Ozellikleri == null)
            {
                return HttpNotFound();
            }
            return View(urun_Ozellikleri);
        }

        // GET: Urun_Ozellikleri/Create
        // GET: Urun_Ozellikleri/Create/5
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Create(int id)
        {
            ViewBag.urun_id = new SelectList(db.Urunler, "urun_id", "urun_ad", id);

            var model = new Urun_Ozellikleri
            {
                urun_id = id
            };

            return View(model);
        }


        // POST: Urun_Ozellikleri/Create
        // Aşırı gönderim saldırılarından korunmak için bağlamak istediğiniz belirli özellikleri etkinleştirin. 
        // Daha fazla bilgi için bkz. https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Create([Bind(Include = "ozellik_id,malzeme,renk,boyutlar,stok_adet,urun_id")] Urun_Ozellikleri urun_Ozellikleri)
        {
            if (ModelState.IsValid)
            {

                db.Urun_Ozellikleri.Add(urun_Ozellikleri);
                db.SaveChanges();
                return RedirectToAction("Urunler", "Admin");
            }

            ViewBag.urun_id = new SelectList(db.Urunler, "urun_id", "urun_ad", urun_Ozellikleri.urun_id);
            return View(urun_Ozellikleri);
        }

        // GET: Urun_Ozellikleri/Edit/5
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Urun_Ozellikleri urun_Ozellikleri = db.Urun_Ozellikleri.Find(id);
            if (urun_Ozellikleri == null)
            {
                return HttpNotFound();
            }
            ViewBag.urun_id = new SelectList(db.Urunler, "urun_id", "urun_ad", urun_Ozellikleri.urun_id);
            return View(urun_Ozellikleri);
        }

        // POST: Urun_Ozellikleri/Edit/5
        // Aşırı gönderim saldırılarından korunmak için bağlamak istediğiniz belirli özellikleri etkinleştirin. 
        // Daha fazla bilgi için bkz. https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Edit([Bind(Include = "ozellik_id,malzeme,renk,boyutlar,stok_adet,urun_id")] Urun_Ozellikleri urun_Ozellikleri)
        {
            if (ModelState.IsValid)
            {
                db.Entry(urun_Ozellikleri).State = EntityState.Modified;
                db.SaveChanges();

                // Güncellemeden sonra ürün bazlı özellik listesine yönlendir
                return RedirectToAction("Index", "Urun_Ozellikleris", new { id = urun_Ozellikleri.urun_id });
            }

            ViewBag.urun_id = new SelectList(db.Urunler, "urun_id", "urun_ad", urun_Ozellikleri.urun_id);
            return View(urun_Ozellikleri);
        }

        // GET: Urun_Ozellikleri/Delete/5
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Urun_Ozellikleri urun_Ozellikleri = db.Urun_Ozellikleri.Find(id);
            if (urun_Ozellikleri == null)
            {
                return HttpNotFound();
            }
            return View(urun_Ozellikleri);
        }

        // POST: Urun_Ozellikleri/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult DeleteConfirmed(int id)
        {
            Urun_Ozellikleri urun_Ozellikleri = db.Urun_Ozellikleri.Find(id);

            if (urun_Ozellikleri == null)
                return HttpNotFound();

            var urunId = urun_Ozellikleri.urun_id; // ilişkili ürünün id’sini sakla

            db.Urun_Ozellikleri.Remove(urun_Ozellikleri);
            db.SaveChanges();

            return RedirectToAction("Index", "Urun_Ozellikleris", new { id = urunId });
        }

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
