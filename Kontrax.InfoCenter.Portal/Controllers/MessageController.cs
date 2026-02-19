using Kontrax.InfoCenter.Models;
using Kontrax.InfoCenter.Portal.Utils;
using Kontrax.InfoCenter.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebMatrix.WebData;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    [Authorize(Roles = Utils.InfoCenterRoles.AdminRoles)]
    public class MessageController : BaseController
    {
        private List<IDName> Severities = new List<IDName>()
        {
            new IDName(1,"Информация"),
            new IDName(2,"Предупреждение"),
            new IDName(3,"Важно"),
            new IDName(4,"Успешно"),
        };

        private readonly MessageService _messageService;
        public MessageController()
        {
            _messageService = new MessageService();
        }
        // GET: Message
        public ActionResult IndexAdmin()
        {
            var messages = _messageService.List();
            return View(messages);
        }

        // GET: Message
        [AllowAnonymous]
        public ActionResult Index()
        {
            var messages = _messageService.List().Where(i=>i.IsValid);
            return View(messages);
        }

        // GET: Message/Details/5
        [AllowAnonymous]
        public ActionResult Details(int id)
        {
            var message = _messageService.Get(id);
            return View(message);
        }

        // GET: Message/Create
        public ActionResult Create()
        {
            PopulateLists();
            return View();
        }

        private void PopulateLists()
        {
            ViewBag.Districts = new SelectList(context.DISTRICTs.Where(i => i.DISTRICT_TYPE.CODE == "DISTRICT"), "ID", "NAME", null);
            ViewBag.Severities = new SelectList(Severities, "Id", "Name", null);
        }

        [ValidateInput(false)]
        // POST: Message/Create
        [HttpPost]
        public ActionResult Create(MessageModel model)
        {
            try
            {
                model.UserId = WebSecurity.GetUserId(User.Identity.Name);
                var id = _messageService.Add(model);
                if (model.IsValid)
                {
                    FCMUtils.SendFCMNotification(Server.MapPath("~/contactcenterfcm.json"), model.Title, model.Subtitle, new Dictionary<string, string>()
                {
                    { "type", "news" },
                    { "id", id.ToString() }
                });
                }

                return RedirectToAction("Details", new { id = id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message + ex.ToString());
                PopulateLists();
                return View(model);
            }
        }

        [ChildActionOnly]
        [AllowAnonymous]
        public PartialViewResult Show()
        {
            var messages = _messageService.List().Where(i => i.IsValid && i.ValidFrom <= DateTime.Now && (!i.ValidTo.HasValue || i.ValidTo.Value >= DateTime.Now));

            return PartialView(messages);
        }

        // GET: Message/Edit/5
        public ActionResult Edit(int id)
        {
            var message = _messageService.Get(id);
            ViewBag.Districts = new SelectList(context.DISTRICTs.Where(i => i.DISTRICT_TYPE.CODE == "DISTRICT").ToList(), "ID", "NAME", message.DistrictId);
            ViewBag.Severities = new SelectList(Severities, "Id", "Name", message.Severity);
            return View(message);
        }

        // POST: Message/Edit/5
        [HttpPost]
        public ActionResult Edit(MessageModel model)
        {
            try
            {
               _messageService.Update(model);

                return RedirectToAction("Index");
            }
            catch
            {
                PopulateLists();
                return View();
            }
        }

        // GET: Message/Delete/5
        public ActionResult Delete(int id)
        {
            var model = _messageService.Get(id);
            return View(model);
        }

        // POST: Message/Delete/5
        [HttpPost]
        public ActionResult Delete(MessageModel model)
        {
            try
            {
                _messageService.Delete(model.Id.Value);

                return RedirectToAction("IndexAdmin");
            }
            catch
            {
                return View();
            }
        }
    }

}
