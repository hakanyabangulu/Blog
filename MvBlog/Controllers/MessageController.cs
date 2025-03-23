using MvBlog.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvBlog.Controllers
{
    public class MessageController : Controller
    {
        private BlogDBEntities db = new BlogDBEntities();
        public ActionResult Messages()
        {
            var messages = db.ContactMessages.OrderByDescending(m => m.CreatedAt).ToList(); // Mesajları zaman sırasına göre çekiyoruz
            return View(messages);
        }
        public ActionResult Delete(int id)
        {
            var message = db.ContactMessages.Find(id); // Mesajı id ile buluyoruz
            if (message == null)
            {
                return HttpNotFound();
            }
            return View(message); // Mesajı View'a gönderiyoruz
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var message = db.ContactMessages.Find(id);
            db.ContactMessages.Remove(message);
            db.SaveChanges();
            return RedirectToAction("Messages","Message");
        }





    }
}