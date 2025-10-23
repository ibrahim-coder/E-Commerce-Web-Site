using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ETicaret.Models;
using System.Web.Security;

namespace ETicaret.Controllers
{
    public class SecurityController : Controller
    {
        ETicaretDbEntities db = new ETicaretDbEntities();
        // GET: Security
        public ActionResult Giris()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Giris(AdminGiris admin)
        {
            var UserDb = db.AdminGiris.FirstOrDefault(x => x.kulllanici_adi == admin.kulllanici_adi && x.sifre == admin.sifre);
            if (UserDb != null)
            {
                FormsAuthentication.SetAuthCookie(admin.kulllanici_adi, false);
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                ViewBag.Mesaj = "Geçersiz Kullanıcı. Kullanıcı Adı veya Şifre Hatalı";
                return View();
            }
        }
        public ActionResult Cikis()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Giris", "Security");
        }
    }
}