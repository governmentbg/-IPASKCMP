using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kontrax.InfoCenter.DAL;
using WebMatrix.WebData;
using System.Web.Security;
using Kontrax.InfoCenter.Portal.Models;
using System.Text;
using Kontrax.InfoCenter.Portal.Utils;
using Recaptcha.Web;
using Recaptcha.Web.Mvc;
using System.Threading.Tasks;
using Kontrax.InfoCenter.Portal.States;
using System.Data.Entity.Validation;
using CaptchaMvc.HtmlHelpers;
using Newtonsoft.Json;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class InfoRequestController : BaseController
    {
        public JsonResult GetScripts(int category)
        {
            var tmp_scripts = (from i in context.SCRIPTs
                              orderby i.POSITION
                              where i.CATEGORY_ID == category && i.EFECTIVE  && i.FOR_INFO_REQUEST 
                              select i).ToList();
            var scripts = from i in tmp_scripts
                          select new
                              {
                                  ID = i.ID,
                                  Value = i.LocalizedName.VALUE
                              };

            return Json(scripts, JsonRequestBehavior.AllowGet);
        }

        //
        // GET: /InfoRequest/Details/5

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return View("IRNotFound");
            }
            else
            {
                INFO_REQUEST info_request = context.INFO_REQUEST.Find(id);
                if (info_request != null)
                {
                    var userid = WebSecurity.GetUserId(User.Identity.Name);
                    var subscription = context.INFOREQUEST_SUBSCRIPTION.Where(i => i.INFOREQUEST_ID == id && i.UserID == userid).SingleOrDefault();
                    ViewBag.Subscription = (subscription != null) ? "hasSubscription" : "noSubscription";
                    ViewBag.Statuses = new SelectList(Select.IR_GetStates(info_request.ID), "ID", "NAME");
                    return View(info_request);
                }
                else
                {
                    return View("IRNotFound");
                }
            }

        }

        public ActionResult IRNotFound(string id)
        {
            ViewBag.ID = id;
            return View();
        }

        //
        // GET: /InfoRequest/Create
        [ValidateInput(false)]
        public ActionResult Create(string from = null, string fullname = null, string email = null, string ucid = null)
        {
            INFO_REQUEST infoRequest = new INFO_REQUEST();
            if (User.Identity.IsAuthenticated)
            {
                if (!User.IsElevated())
                {
                    var userid = WebSecurity.GetUserId(User.Identity.Name);
                    using (UsersContext db = new UsersContext())
                    {
                        var user = db.UserProfiles.Find(userid);

                        infoRequest.SUBMITTER.NAME = user.FullName;
                        infoRequest.SUBMITTER.PHONE = user.Phone;
                        infoRequest.SUBMITTER.EMAIL = user.Email;
                    }
                }

                if (from != null)
                {
                    infoRequest.SUBMITTER.PHONE = from;
                    infoRequest.SUBMITTER.NAME = fullname;
                    infoRequest.SUBMITTER.EMAIL = email;
                }
            }


            infoRequest.FREQUENCY_ID = context.SEVERITies.First().ID;
            infoRequest.RELIABILITY_ID = context.SEVERITies.First().ID;
            infoRequest.CID = ucid;

            ViewBag.CATEGORY_ID = new SelectList(
                from i in context.CATEGORies
                where i.SCRIPTs.Where(j => j.FOR_INFO_REQUEST).Count() > 0 && i.EFECTIVE
                    orderby i.POSITION
                    select i, 
                "ID", "LocalizedName.VALUE");
            return View(infoRequest);
        }

        //
        // GET: /InfoRequest/CreateSimilar

        public ActionResult CreateSimilar(string fullname = null, string phone = null, string email = null, string ucid = null)
        {
            INFO_REQUEST infoRequest = new INFO_REQUEST();
            infoRequest.SUBMITTER.NAME = fullname;
            infoRequest.SUBMITTER.EMAIL = email;
            infoRequest.SUBMITTER.PHONE = phone;
            infoRequest.FREQUENCY_ID = context.SEVERITies.First().ID;
            infoRequest.RELIABILITY_ID = context.SEVERITies.First().ID;
            infoRequest.CID = ucid;

            ViewBag.CATEGORY_ID = new SelectList(from i in context.CATEGORies
                                                 where i.SCRIPTs.Where(j => j.FOR_INFO_REQUEST).Count() > 0 && i.EFECTIVE
                                                 orderby i.POSITION
                                                 select i, "ID", "LocalizedName.VALUE");
            return View("Create", infoRequest);
        }

        //
        // POST: /InfoRequest/Create

        [HttpPost]
        [ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(INFO_REQUEST info_request)
        {
            string forwardedIP = Request.Headers["X-Forwarded-For"] ?? Request.UserHostAddress;
            if (forwardedIP != null)
            {
                var ipParts = forwardedIP.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (ipParts != null && ipParts.Length > 0)
                {
                    forwardedIP = ipParts[0].Trim().Substring(0, Math.Min(20, ipParts[0].Length));
                }
                else
                {
                    forwardedIP = "";
                }
            }
            else
            {
                forwardedIP = "";
            }

            if (Request != null)
            {
                if (!Request.IsAuthenticated)
                {
                    if (SystemSettings.Settings.HAS_RECAPTCHA)
                    {
                        RecaptchaVerificationHelper recaptchaHelper = this.GetRecaptchaVerificationHelper(SystemSettings.Settings.RECAPTCHA_PRIVATE_KEY);
                        if (String.IsNullOrEmpty(recaptchaHelper.Response))
                        {
                            ModelState.AddModelError("", ControllerRes.InfoRequest.InfoRequestController.EmptyCaptchaMessage);
                        }
                        else
                        {

                            RecaptchaVerificationResult recaptchaResult = await recaptchaHelper.VerifyRecaptchaResponseTaskAsync();
                            if (recaptchaResult != RecaptchaVerificationResult.Success)
                            {
                                ModelState.AddModelError("", ControllerRes.InfoRequest.InfoRequestController.IncorrectCaptchaMessage);
                            }
                        }
                    }
                    else
                    {
                        this.IsCaptchaValid(Resources.General.IncorrectCaptcha);
                    }
                }
            }

            // Служебна Категория "Не е избрано"
            info_request.CATEGORY_ID = -1;
            TryValidateModel(info_request);

            if (ModelState.IsValid)
            {
                if (Request.UserAgent != null)
                {
                    // Ограничаваме до първите 2000 знака
                    info_request.UserAgent = Request.UserAgent.Substring(0, Math.Min(2000, Request.UserAgent.Length));
                }
                info_request.IP = forwardedIP;

                info_request.TIMESTAMP = DateTime.Now;
                info_request.DISPLAY_NUMBER = Guid.NewGuid();
                info_request.STATUS = context.STATUS.Where(i => i.CODE == "New").FirstOrDefault();
                info_request.MODIFIED_ON = DateTime.Now;
                if (User.Identity.IsAuthenticated)
                {
                    var provider = ((SimpleMembershipProvider)Membership.Provider);
                    info_request.UserID = provider.GetUserId(User.Identity.Name);
                    info_request.MODIFIED_BY = User.Identity.Name;
                }

                context.INFO_REQUEST.Add(info_request);
                try{
                context.SaveChanges();
                }
                catch (DbEntityValidationException dbEx)
                {
                    string error = "";
                    foreach (var validationErrors in dbEx.EntityValidationErrors)
                    {
                        foreach (var validationError in validationErrors.ValidationErrors)
                        {
                            error = String.Format("\n{0} {1} {2}", DateTime.Now.ToString(), validationError.PropertyName, validationError.ErrorMessage);
                        }
                    }
                    throw;
                }

                if (User != null && User.IsElevated())
                {
                    IRStatusState state = new IRStatusState(info_request.ID, User.Identity.Name);
                    state.ChangeStatus(Status.Closed);
                }
                else
                {
                    IRStatusState state = new IRStatusState(info_request.ID, User.Identity.Name);
                    state.ChangeStatus(Status.New);
                }

                return RedirectToAction("Details", new { id = info_request.ID });
            }

            ViewBag.CATEGORY_ID = new SelectList(from i in context.CATEGORies
                                                 where i.SCRIPTs.Where(j => j.FOR_INFO_REQUEST).Count() > 0
                                                 orderby i.POSITION
                                                 select i, "ID", "LocalizedName.VALUE", info_request.CATEGORY_ID);
            return View();
        }

        //
        // GET: /InfoRequest/Edit/5
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public ActionResult Edit(int id = 0)
        {
            INFO_REQUEST info_request = context.INFO_REQUEST.Find(id);
            if (info_request == null)
            {
                return HttpNotFound();
            }
            ViewBag.CATEGORY_ID = new SelectList(from i in context.CATEGORies
                                                 where i.SCRIPTs.Where(j => j.FOR_INFO_REQUEST).Count() > 0 && i.EFECTIVE
                                                 orderby i.POSITION
                                                 select i, "ID", "LocalizedName.VALUE", info_request.CATEGORY_ID);
            ViewBag.STATUS_ID = new SelectList(context.STATUS, "ID", "NAME", info_request.STATUS_ID);
            ViewBag.UserID = new SelectList(context.UserProfiles, "UserId", "UserName", info_request.UserID);

            ViewBag.FREQUENCY_ID = new SelectList(context.SEVERITies, "ID", "VALUE", info_request.FREQUENCY_ID);
            ViewBag.RELIABILITY_ID = new SelectList(context.SEVERITies, "ID", "VALUE", info_request.RELIABILITY_ID); ;
            return View(info_request);
        }

        //
        // POST: /InfoRequest/Edit/5
        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        [ValidateInput(false)]
        public ActionResult Edit(INFO_REQUEST info_request)
        {
            if (ModelState.IsValid)
            {
                var dbInfoRequest = context.INFO_REQUEST.Find(info_request.ID);
                dbInfoRequest.SUBMITTER = info_request.SUBMITTER;
                dbInfoRequest.NAME = info_request.NAME;
                dbInfoRequest.DESCRIPTION = info_request.DESCRIPTION;
                dbInfoRequest.FREQUENCY_ID = info_request.FREQUENCY_ID;
                dbInfoRequest.RELIABILITY_ID = info_request.RELIABILITY_ID;
                dbInfoRequest.CATEGORY_ID = info_request.CATEGORY_ID;
                dbInfoRequest.SCRIPT_ID = info_request.SCRIPT_ID ?? dbInfoRequest.SCRIPT_ID;


                context.SaveChanges();
                return RedirectToAction("Details", new { id = dbInfoRequest.ID });
            }
            ViewBag.CATEGORY_ID = new SelectList(from i in context.CATEGORies
                                                 where i.SCRIPTs.Where(j => j.FOR_INFO_REQUEST).Count() > 0 && i.EFECTIVE
                                                 orderby i.POSITION
                                                 select i, "ID", "LocalizedName.VALUE", info_request.CATEGORY_ID);
            ViewBag.STATUS_ID = new SelectList(context.STATUS, "ID", "NAME", info_request.STATUS_ID);
            ViewBag.UserID = new SelectList(context.UserProfiles, "UserId", "UserName", info_request.UserID);
            return View(info_request);
        }

        //
        // GET: /InfoRequest/Delete/5
        [NonAction]
        public ActionResult Delete(int id = 0)
        {
            INFO_REQUEST info_request = context.INFO_REQUEST.Find(id);
            if (info_request == null)
            {
                return HttpNotFound();
            }
            return View(info_request);
        }

        //
        // POST: /InfoRequest/Delete/5
        [NonAction]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            INFO_REQUEST info_request = context.INFO_REQUEST.Find(id);
            context.INFO_REQUEST.Remove(info_request);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        public FileContentResult Export(string exportMenu, int infoRequestID)
        {
            FileContentResult file_result = null;
            var infoRequest = context.INFO_REQUEST.Find(infoRequestID);
            
            if (exportMenu == "xml")
            {
                var info_requestXML = infoRequest.ToXML(SystemSettings.Settings.SERVER_URL);
                file_result = File(Encoding.UTF8.GetBytes(info_requestXML), "text/xml", "infoRequest.xml");
            }
            if (exportMenu == "excel")
            {
                var info_requestXLSX = infoRequest.toExcel(false, SystemSettings.Settings.SERVER_URL);
                file_result = File(info_requestXLSX, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "infoRequest.xlsx");
            }
            if (exportMenu == "csv")
            {
                var info_requestlCSV = infoRequest.toExcel(true, SystemSettings.Settings.SERVER_URL);
                file_result = File(info_requestlCSV, "text/csv", "infoRequest.csv");
            }
            return file_result;
        }

        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public JsonResult ChangeStatus(int status, int signal_id, string description)
        {
            if (ModelState.IsValid)
            {
                IRStatusState state = new IRStatusState(signal_id, User.Identity.Name);
                state.ChangeStatus(status, description);
                 
                var infoRequest = context.INFO_REQUEST.Find(signal_id);
                /*
                infoRequest.REASON = description;
                infoRequest.MODIFIED_BY = User.Identity.Name;
                infoRequest.MODIFIED_ON = DateTime.Now;
                context.SaveChanges();
                 */ 
                return Json(infoRequest.STATUS.NAME);
            }

            return Json(null);
        }

        [HttpPost]
        public JsonResult GetStatuses(int id)
        {
            if (ModelState.IsValid)
            {
                var statusList = Select.IR_GetStates(id);
                return Json(statusList, JsonRequestBehavior.AllowGet);
            }

            return Json(null);
        }

        [AllowAnonymous]
        public JsonResult GetLink(int id)
        {
            UrlHelper u = new UrlHelper(this.ControllerContext.RequestContext);
            string action = u.Action("Details", "InfoRequest", new { ID = id });
            action = SystemSettings.Settings.SERVER_URL + action;
            return Json(action, JsonRequestBehavior.AllowGet);
        }


        public JsonResult Subscribe(bool Status, int InfoRequestID)
        {
            bool result = false;
            try
            {
                var userid = WebSecurity.GetUserId(User.Identity.Name);
                var subscription = context.INFOREQUEST_SUBSCRIPTION.Where(i => i.INFOREQUEST_ID == InfoRequestID && i.UserID == userid).SingleOrDefault();
                if (Status)
                {
                    if (subscription == null)
                    {
                        subscription = new INFOREQUEST_SUBSCRIPTION();
                        subscription.INFOREQUEST_ID = InfoRequestID;
                        subscription.UserID = WebSecurity.GetUserId(User.Identity.Name);
                        context.INFOREQUEST_SUBSCRIPTION.Add(subscription);
                        context.SaveChanges();
                    }
                }
                else
                {
                    if (subscription != null)
                    {
                        context.INFOREQUEST_SUBSCRIPTION.Remove(subscription);
                        context.SaveChanges();
                    }
                }
                result = true;
            }
            catch
            {
                result = false;
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult MyJson(int page, int rows, string sidx, string sord, string filters, string _search)
        {
            FilterToolbar filter = new FilterToolbar();
            if (filters != null)
            {
                try
                {
                    filter = JsonConvert.DeserializeObject<FilterToolbar>(filters);
                }
                catch
                {

                }
            }

            var provider = ((SimpleMembershipProvider)Membership.Provider);
            var userID = provider.GetUserId(User.Identity.Name);

            int rowstart = (page * rows) - rows;
            int rowend = page * rows;

            string sortExpression = string.Empty;
            if (!String.IsNullOrEmpty(sidx))
            {
                sortExpression = sidx + " " + sord;
            }
            else
            {
                sortExpression = "TIMESTAMP desc";
            }

            var signals = context.INFO_REQUEST.Where(i => i.UserID == userID).Include(i => i.INFOREQUEST_SUBSCRIPTION).Include(i => i.INFOREQUEST_NOTE).ToList();
            var records = (from s in signals
                           select new
                           {
                               ID = s.ID,
                               NAME = s.NAME,
                               DESCRIPTION = s.DESCRIPTION,
                               TIMESTAMP = s.TIMESTAMP,
                               SUBMITTER = s.SUBMITTER.NAME,
                               SUBMITTER_PHONE = s.SUBMITTER.PHONE,
                               EMAIL = s.SUBMITTER.EMAIL,
                               CATEGORY = s.CATEGORY.LocalizedName.VALUE,
                               TYPE = String.Empty,
                               STATUS = s.STATUS.NAME,
                               SUBSCRIPTION_COUNT = s.INFOREQUEST_SUBSCRIPTION.Count(),
                               NOTE_COUNT = s.INFOREQUEST_NOTE.Count()
                           }).OrderBy(sortExpression);

            if (_search != null && _search == "true")
            {
                var ruleName = filter.rules.FirstOrDefault(rule => rule.field == "NAME");
                if (ruleName != null)
                {
                    records = records.Where(i => i.NAME.ToLower().Contains(ruleName.data.ToLower()));
                }

                var ruleStatus = filter.rules.FirstOrDefault(rule => rule.field == "STATUS");
                if (ruleStatus != null)
                {
                    records = records.Where(i => i.STATUS.ToLower().Contains(ruleStatus.data.ToLower()));
                }
            }
            records = records.Skip(rowstart).Take(rows);
            var jsonData = new
            {
                total = (signals.Count > 0 ? (signals.Count + rows - 1) / rows : 1),
                page = page,
                records = signals.Count,
                rows = records
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            context.Dispose();
            base.Dispose(disposing);
        }
    }
}