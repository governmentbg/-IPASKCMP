using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kontrax.InfoCenter.DAL;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class LocalizationController : Controller
    {
        private InfoCenterEntities db = new InfoCenterEntities();

        //
        // GET: /Localization/

        public ActionResult Index(string returnUrl)
        {
            if (!String.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return View(db.LOCALIZATIONs.ToList());
        }

        //
        // GET: /Localization/Details/5

        public ActionResult Details(int id = 0)
        {
            LOCALIZATION localization = db.LOCALIZATIONs.Find(id);
            if (localization == null)
            {
                return HttpNotFound();
            }
            return View(localization);
        }

        //
        // GET: /Localization/Create

        //public ActionResult Create()
        //{
        //    return View();
        //}

        public ActionResult Create(int locale, string table, string column, int key, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new LOCALIZATION() { LOCALE = locale, TABLE = table, COLUMN = column, KEY = key});
        }

        //
        // POST: /Localization/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(LOCALIZATION localization, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                db.LOCALIZATIONs.Add(localization);
                db.SaveChanges();
                if (Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Index");
            }

            return View(localization);
        }

        //
        // GET: /Localization/Edit/5

        public ActionResult Edit(int locale, string table, string column, int key, string returnUrl)
        {
            LOCALIZATION localization = db.LOCALIZATIONs.Find(locale, table, column, key);
            ViewBag.ReturnUrl = returnUrl;

            if (localization == null)
            {
                return RedirectToAction("Create", new { locale = locale, table = table, column = column, key = key, returnUrl = returnUrl });
            }
            return View(localization);
        }

        //
        // POST: /Localization/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(LOCALIZATION localization, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                db.Entry(localization).State = EntityState.Modified;
                db.SaveChanges();
                if (Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                
                return RedirectToAction("Index");
            }
            return View(localization);
        }

        //
        // GET: /Localization/Delete/5

        public ActionResult Delete(int id = 0)
        {
            LOCALIZATION localization = db.LOCALIZATIONs.Find(id);
            if (localization == null)
            {
                return HttpNotFound();
            }
            return View(localization);
        }

        //
        // POST: /Localization/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            LOCALIZATION localization = db.LOCALIZATIONs.Find(id);
            db.LOCALIZATIONs.Remove(localization);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}