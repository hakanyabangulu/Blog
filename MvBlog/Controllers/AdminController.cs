using MvBlog.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace MvBlog.Controllers
{
    public class AdminController : Controller
    {
        private BlogDBEntities db = new BlogDBEntities();
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Create()
        {
            // Kategorileri ViewBag'e ekliyoruz
            ViewBag.Categories = new SelectList(db.Categories, "Id", "Name");

            return View();
        }



        [HttpPost]
        public ActionResult Create(Posts post)
        {
            // Eğer ModelState geçerliyse, veriyi ekleyelim
            if (ModelState.IsValid)
            {
                post.CreatedAt = DateTime.Now;
                post.UpdatedAt = null;  // Eğer güncellenmiş bir tarih yoksa null

                // Veritabanına ekle
                db.Posts.Add(post);
                db.SaveChanges();  // Değişiklikleri kaydet

                // Başka bir sayfaya yönlendir
                return RedirectToAction("Blogs");  // İstenilen aksiyon ismi
            }

            // Eğer model geçerli değilse, kullanıcıya hata mesajları göster
            return View(post);
        }



        public ActionResult Blogs()
        {
            var posts = db.Posts.ToList();  // Posts veritabanından alınan liste
            return View(posts);  // Modeli View'e gönder
        }
        // "Details" sayfasına yönlendirecek metod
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
        public ActionResult Delete(int id)
        {
            // Silinecek post'u veritabanından alıyoruz
            var post = db.Posts.Find(id);

            // Eğer post bulunamazsa, 404 hata sayfasına yönlendirilir
            if (post == null)
            {
                return HttpNotFound();
            }

            // Post bulunursa, silme onayı sayfasını görüntülüyoruz
            return View(post);
        }

        // Silme için POST aksiyonu (gerçek silme işlemi burada yapılır)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            // Silinecek post'u veritabanından alıyoruz
            var post = db.Posts.Find(id);

            if (post == null)
            {
                return HttpNotFound();
            }

            // Post'u veritabanından siliyoruz
            db.Posts.Remove(post);
            db.SaveChanges();

            // Silme işlemi başarılıysa, blog yazıları sayfasına yönlendiriyoruz
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var blogPost = db.Posts.SingleOrDefault(b => b.Id == id);
            if (blogPost == null)
            {
                return HttpNotFound();
            }
            return View(blogPost);
        }

        // Blog güncelleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Posts model)
        {
            if (ModelState.IsValid)
            {
                var blogPostInDb = db.Posts.SingleOrDefault(b => b.Id == model.Id);
                if (blogPostInDb == null)
                {
                    return HttpNotFound();
                }

                blogPostInDb.Title = model.Title;
                blogPostInDb.Content = model.Content;
                blogPostInDb.UpdatedAt = model.UpdatedAt;

                db.SaveChanges();

                TempData["SuccessMessage"] = "Blog başarıyla güncellendi.";
                return RedirectToAction("Blogs", "Admin"); // Blog listesini gösteren sayfaya yönlendir
            }

            return View(model); // Eğer doğrulama başarısızsa, formu yeniden göster
        }





    }
}