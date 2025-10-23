using ETicaret.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using ETicaret.Helpers;

namespace ETicaret.Controllers
{
    public class HesapController : Controller
    {
        // GET: Hesap
        ETicaretDbEntities db = new ETicaretDbEntities();
        [HttpGet]
        public ActionResult Giris()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Giris(string eposta, string parola, string returnUrl, bool? isModal)
        {
            string hashParola = SifreHelper.SHA256Hash(parola);
            var kullanici = db.Kullanicilar
                .FirstOrDefault(x => x.eposta == eposta && x.parola == hashParola);

            if (kullanici == null)
            {
                if (isModal == true)
                {
                    TempData["LoginError"] = "E-posta veya şifre hatalı!";
                    return Redirect(returnUrl ?? Url.Action("Index", "Home"));
                }
                else
                {
                    ViewBag.Hata = "E-posta veya şifre hatalı!";
                    return View(); // Ana giriş sayfasında ViewBag üzerinden mesaj basar
                }
            }

            if (!kullanici.EmailConfirmed)
            {
                if (isModal == true)
                {
                    TempData["LoginError"] = "Lütfen önce e-postanızı doğrulayın.";
                    return Redirect(returnUrl ?? Url.Action("Index", "Home"));
                }
                else
                {
                    ViewBag.Hata = "Lütfen önce e-postanızı doğrulayın.";
                    return View();
                }
            }

            // ✅ Giriş başarılı
            Session["KullaniciID"] = kullanici.kul_id;
            Session["KullaniciAdi"] = kullanici.ad;

            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public ActionResult Kayit()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Kayit([Bind(Include = "ad,soyad,eposta,parola,olusturma_tarihi,telefon")] Kullanicilar kullanici)
        {


            // Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(kullanici.ad) ||
                string.IsNullOrWhiteSpace(kullanici.soyad) ||
                string.IsNullOrWhiteSpace(kullanici.eposta) ||
                string.IsNullOrWhiteSpace(kullanici.parola) ||
                string.IsNullOrWhiteSpace(kullanici.telefon))
            {
                ViewBag.Mesaj = "Lütfen tüm alanları doldurunuz.";
                return View(kullanici);
            }

            // Email kontrolü (aynı kullanıcı var mı?)
            var mevcut = db.Kullanicilar.FirstOrDefault(x => x.eposta == kullanici.eposta);
            if (mevcut != null)
            {
                ViewBag.Mesaj = "Bu e-posta adresi ile zaten kayıt yapılmış.";
                return View(kullanici);
            }
            if (ModelState.IsValid)
            {
                kullanici.olusturma_tarihi = DateTime.Now;
                kullanici.parola = SifreHelper.SHA256Hash(kullanici.parola);
                kullanici.EmailConfirmed = false;
                kullanici.EmailConfirmToken = Guid.NewGuid().ToString();
                db.Kullanicilar.Add(kullanici);
                db.SaveChanges();

                // ✅ Mail Gönder
                string confirmUrl = Url.Action("ConfirmEmail", "Hesap",
                    new { id = kullanici.kul_id, token = kullanici.EmailConfirmToken },
                    protocol: Request.Url.Scheme);

                string body = $"Merhaba {kullanici.ad},<br/>" +
                              $"Hesabınızı doğrulamak için <a href='{confirmUrl}'>buraya tıklayın</a>.";

                MailGonder(kullanici.eposta, "E-posta Doğrulama", body);

                ViewBag.Mesaj = "Kayıt başarılı! Lütfen e-postanızı kontrol edin.";
                TempData["Mesaj"] = "Kayıt başarılı! Lütfen e-postanızı kontrol edin.";
                return RedirectToAction("Giris");
            }
            return View(kullanici);
        }
        private void MailGonder(string alici, string konu, string mesaj)
        {
            MailMessage mail = new MailMessage();
            mail.To.Add(alici);
            mail.From = new MailAddress("ibrahimaydemir661@gmail.com", "Neo3D");
            mail.Subject = konu;
            mail.Body = mesaj;
            mail.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.gmail.com";  // Gmail için
            smtp.Port = 587;
            smtp.Credentials = new System.Net.NetworkCredential("ibrahimaydemir661@gmail.com", "dtedjwdpsbmnyeto");
            smtp.EnableSsl = true;
            smtp.Send(mail);

            string user = ConfigurationManager.AppSettings["EmailUser"];
            string pass = ConfigurationManager.AppSettings["EmailPass"];

            smtp.Credentials = new NetworkCredential(user, pass);
        }
        public ActionResult ConfirmEmail(int id, string token)
        {
            var kullanici = db.Kullanicilar.FirstOrDefault(x => x.kul_id == id && x.EmailConfirmToken == token);

            if (kullanici != null)
            {
                kullanici.EmailConfirmed = true;
                kullanici.EmailConfirmToken = null; // tek seferlik olsun
                db.SaveChanges();

                ViewBag.Mesaj = "E-posta başarıyla doğrulandı. Artık giriş yapabilirsiniz.";
            }
            else
            {
                ViewBag.Mesaj = "Geçersiz veya süresi dolmuş bağlantı.";
            }

            return View();
        }

        public ActionResult HesapDetay(int id)
        {
            var kullanici = db.Kullanicilar.FirstOrDefault(x => x.kul_id == id);

            if (kullanici == null)
            {
                return HttpNotFound();
            }

            return View(kullanici);
        }


        private bool ParolaGecerliMi(string parola)
        {
            if (parola.Length < 8) return false;
            if (!parola.Any(char.IsUpper)) return false;
            if (!parola.Any(char.IsLower)) return false;
            if (!parola.Any(char.IsDigit)) return false;
            if (!parola.Any(ch => "!@#$%^&*()_+=-{}[]|:;<>?".Contains(ch))) return false;

            return true;
        }

        public ActionResult Cikis()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }





        [HttpGet]
        public ActionResult EmailDegistir()
        {
            if (Session["KullaniciID"] == null)
                return RedirectToAction("Giris");

            int id = Convert.ToInt32(Session["KullaniciID"]);
            var kullanici = db.Kullanicilar.Find(id);

            return View(kullanici);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EmailDegistir(string yeniEmail)
        {
            if (Session["KullaniciID"] == null)
                return RedirectToAction("Giris");

            int id = Convert.ToInt32(Session["KullaniciID"]);
            var kullanici = db.Kullanicilar.Find(id);

            if (string.IsNullOrWhiteSpace(yeniEmail))
            {
                ViewBag.Hata = "E-posta boş olamaz.";
                return View(kullanici);
            }

            // Eğer başka kullanıcı aynı maili kullanıyorsa
            if (db.Kullanicilar.Any(x => x.eposta == yeniEmail && x.kul_id != id))
            {
                ViewBag.Hata = "Bu e-posta adresi zaten kullanılıyor.";
                return View(kullanici);
            }

            // Kullanıcının mailini güncelle
            kullanici.eposta = yeniEmail;
            kullanici.EmailConfirmed = false; // tekrar doğrulama gerekiyor
            kullanici.EmailConfirmToken = Guid.NewGuid().ToString();

            db.SaveChanges();

            // ✅ Doğrulama maili gönder
            string confirmUrl = Url.Action("ConfirmEmail", "Hesap",
                new { id = kullanici.kul_id, token = kullanici.EmailConfirmToken },
                protocol: Request.Url.Scheme);

            string body = $"Merhaba {kullanici.ad},<br/>" +
                          $"Yeni e-posta adresinizi doğrulamak için <a href='{confirmUrl}'>buraya tıklayın</a>.";

            MailGonder(kullanici.eposta, "Yeni E-posta Doğrulama", body);

            ViewBag.Mesaj = "Yeni e-posta adresinize doğrulama maili gönderildi. Lütfen kontrol edin.";
            return View(kullanici);
        }




        public ActionResult SifreDegistir(int id)
        {
            var kullanici = db.Kullanicilar.Find(id);
            if (kullanici == null) return HttpNotFound();

            return View(kullanici);
        }

        // POST: Hesap/SifreDegistir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SifreDegistir(int id, string mevcutSifre, string yeniSifre, string yeniSifreTekrar)
        {
            var kullanici = db.Kullanicilar.Find(id);
            if (kullanici == null) return HttpNotFound();

            // Mevcut şifre kontrolü
            string hashMevcut = SHA256Hash(mevcutSifre);
            if (kullanici.parola != hashMevcut)
            {
                ViewBag.Hata = "Mevcut şifreniz yanlış.";
                return View(kullanici);
            }

            // Yeni şifre eşleşme kontrolü
            if (yeniSifre != yeniSifreTekrar)
            {
                ViewBag.Hata = "Yeni şifreler uyuşmuyor.";
                return View(kullanici);
            }

            // ✅ Şifre kuralları
            if (string.IsNullOrWhiteSpace(yeniSifre) || yeniSifre.Length < 8 ||
                !yeniSifre.Any(char.IsUpper) ||
                !yeniSifre.Any(char.IsLower) ||
                !yeniSifre.Any(char.IsDigit) ||
                !yeniSifre.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                ViewBag.Hata = "Şifre en az 8 karakter, bir büyük harf, bir küçük harf, bir rakam ve bir özel karakter içermelidir.";
                return View(kullanici);
            }

            // ✅ Şifre güncelle
            kullanici.parola = SHA256Hash(yeniSifre);
            db.SaveChanges();

            TempData["Mesaj"] = "Şifreniz başarıyla güncellendi ✅";
            return RedirectToAction("HesapDetay", new { id = kullanici.kul_id });
        }
        private string SHA256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return string.Join("", bytes.Select(b => b.ToString("x2")));
            }
        }





        [HttpGet]
        public ActionResult SifremiUnuttum()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SifremiUnuttum(string eposta)
        {
            var kullanici = db.Kullanicilar.FirstOrDefault(x => x.eposta == eposta);

            if (kullanici == null)
            {
                ViewBag.Hata = "Bu e-posta adresi kayıtlı değil.";
                return View();
            }

            // ✅ Reset token oluştur
            string token = Guid.NewGuid().ToString();
            kullanici.SifreResetToken = token;
            kullanici.SifreResetTokenExpire = DateTime.Now.AddHours(1);
            db.SaveChanges();

            // ✅ Mail gönder (linkte token var)
            string resetLink = Url.Action("SifreSifirla", "Hesap", new { token = token }, protocol: Request.Url.Scheme);
            MailGonder(kullanici.eposta, "Şifre Sıfırlama",
                $"Şifrenizi sıfırlamak için aşağıdaki linke tıklayın:<br/><a href='{resetLink}'>Şifreyi Sıfırla</a>");

            ViewBag.Basarili = "Şifre sıfırlama linki e-postanıza gönderildi.";
            return View();
        }

        [HttpGet]
        public ActionResult SifreSifirla(string token)
        {
            var kullanici = db.Kullanicilar.FirstOrDefault(x => x.SifreResetToken == token && x.SifreResetTokenExpire > DateTime.Now);
            if (kullanici == null)
            {
                return HttpNotFound("Geçersiz veya süresi dolmuş bağlantı.");
            }

            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SifreSifirla(string token, string yeniSifre, string yeniSifreTekrar)
        {
            var kullanici = db.Kullanicilar.FirstOrDefault(x => x.SifreResetToken == token && x.SifreResetTokenExpire > DateTime.Now);
            if (kullanici == null)
            {
                ViewBag.Hata = "Geçersiz veya süresi dolmuş bağlantı.";
                return View();
            }

            if (yeniSifre != yeniSifreTekrar)
            {
                ViewBag.Hata = "Şifreler eşleşmiyor.";
                ViewBag.Token = token;
                return View();
            }

            // ✅ Şifre hashle
            kullanici.parola = SifreHelper.SHA256Hash(yeniSifre);
            kullanici.SifreResetToken = null;
            kullanici.SifreResetTokenExpire = null;
            db.SaveChanges();

            ViewBag.Basarili = "Şifreniz başarıyla güncellendi. Artık giriş yapabilirsiniz.";
            return View();
        }

    }
}