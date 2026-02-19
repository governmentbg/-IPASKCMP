using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kontrax.InfoCenter.DAL;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    [Authorize(Roles="Administrator")]
    public class SettingsController : BaseController
    {

        public ActionResult Details()
        {
            SETTING setting = context.SETTINGS.Single();
            if (setting == null)
            {
                return HttpNotFound();
            }
            return View(setting);
        }


        public ActionResult Edit()
        {
            SETTING setting = context.SETTINGS.Single();
            if (setting == null)
            {
                return HttpNotFound();
            }
            return View(setting);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SETTING setting)
        {
            if (ModelState.IsValid)
            {
                context.Entry(setting).State = EntityState.Modified;
                context.SaveChanges();
                SystemSettings.Settings = context.SETTINGS.Single();
                return RedirectToAction("Details");
            }
            return View(setting);
        }
    }
}