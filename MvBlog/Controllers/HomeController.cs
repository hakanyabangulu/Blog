using MvBlog.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace MvBlog.Controllers
{
    public class HomeController : Controller
    {
        private BlogDBEntities db = new BlogDBEntities();
        public ActionResult Index()
        {
            var posts = db.Posts.ToList();  // Posts veritabanından alınan liste
            return View(posts);  // Modeli View'e gönder
        }
        public ActionResult Details(int id)
        {
            // Veritabanından "id" ile ilgili post'u bulalım
            var post = db.Posts
                         .Where(p => p.Id == id)
                         .FirstOrDefault();

            // Eğer post bulunamazsa, hata sayfasına yönlendirebiliriz
            if (post == null)
            {
                return HttpNotFound();  // veya başka bir hata sayfası
            }

            // Bulunan post'u view'a göndereceğiz
            return View(post);
        }


        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string Username, string Password)
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                ViewBag.ErrorMessage = "Kullanıcı adı ve şifre boş olamaz.";
                return View("Login");
            }


            var loginUser = db.AdminUsers
                .Where(a => a.Username == Username && a.PasswordHash == Password)
                .FirstOrDefault();

            if (loginUser != null)
            {

                Session["AdminUser"] = loginUser;

                return RedirectToAction("Index", "Admin");
            }
            else
            {
                ViewBag.ErrorMessage = "Geçersiz kullanıcı adı veya şifre.";
                return View("Login");
            }
        }
        private string GetSha256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
        public ActionResult AdminPanel()
        {

            return View();
        }
        public ActionResult Contact()
        {
            return View(); // İletişim formu sayfası
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(ContactMessages contactMessage)
        {
            if (ModelState.IsValid)
            {
                contactMessage.CreatedAt = DateTime.Now; // Tarih ekle
                db.ContactMessages.Add(contactMessage); // Mesajı veritabanına ekle
                db.SaveChanges(); // Veritabanına kaydet

                // Mesaj başarıyla gönderildi mesajı
                TempData["MessageSent"] = "Mesajınız başarıyla gönderildi.";
                return RedirectToAction("Contact"); // Formu temizleyip tekrar yönlendir
            }

            // Hata durumunda formu tekrar göster
            return View(contactMessage);
        }
        public ActionResult About()
        {
            return View();
        }

    }
    

    

    }
