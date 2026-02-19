using CaptchaMvc.HtmlHelpers;
using Kontrax.InfoCenter.Models;
using Kontrax.InfoCenter.Services;
using Recaptcha.Web;
using Recaptcha.Web.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebMatrix.WebData;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class VaccinationController : BaseController
    {
        private readonly VaccinationService _vaccinationService;

        public VaccinationController()
        {
            this._vaccinationService = new VaccinationService();
        }

        // GET: Vaccination
        public ActionResult Index()
        {
            int userId = WebSecurity.GetUserId(User.Identity.Name);
            var vaccinations = _vaccinationService.List().Where(i => i.UserId == userId);
            return View(vaccinations);
        }

        public ActionResult Create()
        {
            var model = new VaccinationModel();
            model.StartDate = DateTime.Now.Date;
            model.Time = "09:00";
            return View(model);
        }

        [HttpPost]
        public async Task<ActionResult> Create(VaccinationModel model)
        {
            if (Request != null)
            {
                if (!Request.IsAuthenticated)
                {
                    if (SystemSettings.Settings.HAS_RECAPTCHA)
                    {
                        RecaptchaVerificationHelper recaptchaHelper = this.GetRecaptchaVerificationHelper(SystemSettings.Settings.RECAPTCHA_PRIVATE_KEY);
                        if (String.IsNullOrEmpty(recaptchaHelper.Response))
                        {
                            ModelState.AddModelError("", ControllerRes.Signal.SignalController.EmptyCaptchaMessage);
                        }
                        else
                        {
                            RecaptchaVerificationResult recaptchaResult = await recaptchaHelper.VerifyRecaptchaResponseTaskAsync();
                            if (recaptchaResult != RecaptchaVerificationResult.Success)
                            {
                                ModelState.AddModelError("", ControllerRes.Signal.SignalController.IncorrectCaptchaMessage);
                            }
                        }
                    }
                    else
                    {
                        this.IsCaptchaValid(Resources.General.IncorrectCaptcha);
                    }
                }
            }

            if (ModelState.IsValid)
            {
                model.UserId = WebSecurity.GetUserId(User.Identity.Name);
                if (model.UserId == -1)
                {
                    model.UserId = null;
                }
                var id = _vaccinationService.Add(model);
                return RedirectToAction("Details", new { id = id });
            }
            else
            {
                return View(model);
            }
        }

        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        [HttpPost]
        public ActionResult Send(int id)
        {
            var vaccination = _vaccinationService.Get(id);
            string description = RenderViewToString(ControllerContext, "~/views/vaccination/description.cshtml", vaccination, true);
            int petitionId = _vaccinationService.Send(id, description);
            return RedirectToAction("Details", "Petition", new { id = petitionId });
        }

        public ActionResult Details(int id)
        {
            var vaccination = _vaccinationService.Get(id);
            if (vaccination != null)
            {
                return View(vaccination);
            }
            else
            {
                ViewBag.ID = id;
                return View("VaccinationNotFound");
            }

        }

        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public ActionResult All()
        {
            var vaccinations = _vaccinationService.List();
            return View(vaccinations);
        }
    }
}