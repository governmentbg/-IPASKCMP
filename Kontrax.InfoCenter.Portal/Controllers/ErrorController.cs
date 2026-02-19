using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class ErrorController : Controller
    {
        // GET: /Error/HttpError404
        public ActionResult HttpError404(string aspxerrorpath)
        {
            ViewBag.aspxerrorpath = aspxerrorpath;
            return View();
        }

        // GET: /Error/HttpError500
        public ActionResult HttpError500(string message)
        {
            return View(message);
        }


        // GET: /Error/HttpError
        public ActionResult HttpError()
        {
            return View();
        }

    }
}
