using Kontrax.InfoCenter.Models;
using Kontrax.InfoCenter.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebMatrix.WebData;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class FeedbackController : BaseController
    {
        protected readonly FeedbackService _feedbackService;

        public FeedbackController()
        {
            this._feedbackService = new FeedbackService();
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(FeedbackModel model)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.UserId = WebSecurity.GetUserId(User.Identity.Name);
                int feedbackId = _feedbackService.Add(model);
                Success("Успешно подадохте обратна връзка!");
                return RedirectToAction("Details", "Feedback", new { id = feedbackId });

            }
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Details(int id)
        {
            var feedback = _feedbackService.GetById(id);
            return View(feedback);
        }

        [HttpGet]
        public ActionResult Index()
        {
            // Result needs to be IQueryable in database scenarios, to make use of database side paging.
            if (User.Identity.IsAuthenticated)
            {
                int? userId = WebSecurity.GetUserId(User.Identity.Name); 
                if (User.IsElevated())
                {
                    userId = null;
                }
                return View(_feedbackService.List(userId));
            }
            else
            {
                return RedirectToAction("Unauthorized");
            }

        }
    }
}