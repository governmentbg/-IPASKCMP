using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kontrax.InfoCenter.DAL;
using WebMatrix.WebData;
using Kontrax.InfoCenter.Portal.Models;
using System.IO;
using System.Web.Security;
using System.Web.Script.Serialization;
using Kontrax.InfoCenter.Portal.States;
using System.Threading.Tasks;
using Kontrax.InfoCenter.Portal.Utils;
using System.Text;
using Newtonsoft.Json;
using System.Data.Entity.Validation;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class PetitionController : BaseController
    {
        [Authorize]
        public JsonResult GetScripts(int category)
        {
            var tmp_scripts = (from i in context.SCRIPTs
                               orderby i.POSITION
                               where i.CATEGORY_ID == category && i.EFECTIVE && i.FOR_PETITION
                               select i).ToList();
            var scripts = from i in tmp_scripts
                          select new
                          {
                              ID = i.ID,
                              Value = i.LocalizedName.VALUE
                          };

            return Json(scripts, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public JsonResult ChangeStatus(int status, int signal_id, string description)
        {
            if (ModelState.IsValid)
            {
                PetitionStatusState state = new PetitionStatusState(signal_id, User.Identity.Name);
                state.ChangeStatus(status, description);

                var signal = context.PETITIONs.Find(signal_id);

                return Json(signal.PETITION_STATUS.NAME);
            }

            return Json(null);
        }

        [HttpPost]
        public JsonResult GetStatuses(int id)
        {
            if (ModelState.IsValid)
            {
                var statusList = Select.Petition_GetStates(id);
                return Json(statusList, JsonRequestBehavior.AllowGet);
            }

            return Json(null);
        }

        private bool CanView(int id)
        {
            try
            {
                if (User.IsElevated())
                    return true;


                var userid = WebSecurity.GetUserId(User.Identity.Name);
                var petition = context.PETITIONs.Where(i => i.UserID == userid && i.ID == id);

                return petition.Any();
            }
            catch (Exception ex)
            {
                Logger.Error("Error can view check.", ex);
                return false;
            }
        }

        //
        // GET: /Petition/Details/5
        [Authorize]
        public ActionResult Details(int id = 0)
        {
            if (id == 0)
            {
                return HttpNotFound();
            }
            else
            {
                if (!CanView(id))
                {
                    return View("NotAuthorized");
                }

                PETITION petition = context.PETITIONs.Find(id);

                //Тестове на трансформацията
                //var q = petition.ToXML(SystemSettings.Settings.SERVER_URL);
                //var w = XsltTransformation.Transform(q, System.IO.File.ReadAllText(System.Web.HttpContext.Current.Request.MapPath("~/Schema/petition.xslt")));

                if (petition == null)
                {
                    return HttpNotFound();
                }

                var userid = WebSecurity.GetUserId(User.Identity.Name);
                ViewBag.Statuses = new SelectList(Select.Petition_GetStates(petition.ID), "ID", "NAME");
                return View(petition);
            }


        }

        public ActionResult CheckUser()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Create");
            }
            return View("NotAuthenticated");
        }

        //
        // GET: /Petition/Create
        [Authorize]
        public ActionResult Create()
        {
            PETITION petition = new PETITION();
            if (User.Identity.IsAuthenticated)
            {

                var userid = WebSecurity.GetUserId(User.Identity.Name);
                using (UsersContext db = new UsersContext())
                {
                    var user = db.UserProfiles.Find(userid);

                    petition.SUBMITTER.NAME = user.FullName;
                    petition.SUBMITTER.PHONE = user.Phone;
                    petition.SUBMITTER.EMAIL = user.Email;
                }
            }

            ViewBag.CATEGORY_ID = new SelectList(
                from i in context.CATEGORies
                where i.SCRIPTs.Where(j => j.FOR_PETITION).Count() > 0 && i.EFECTIVE
                orderby i.POSITION
                select i,
                "ID", "LocalizedName.Value");
            return View(petition);
        }

        [Authorize]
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

            var petition = context.PETITIONs.Where(i => i.UserID == userID).Include(i => i.PETITION_NOTE).ToList();
            var records = (from s in petition
                           select new
                           {
                               ID = s.ID,
                               NAME = s.NAME,
                               DESCRIPTION = s.DESCRIPTION,
                               TIMESTAMP = s.TIMESTAMP,
                               SUBMITTER = s.SUBMITTER.NAME,
                               NOTIFICATION_PHONE = s.NOTIFICATION_PHONE,
                               SUBMITTER_PHONE = s.SUBMITTER.PHONE,
                               EMAIL = s.SUBMITTER.EMAIL,
                               CATEGORY = s.CATEGORY.LocalizedName.VALUE,
                               TYPE = String.Empty,
                               CITY = s.CITY,
                               APARTMENT = s.APARTMENT,
                               BUILDING_NO = s.BUILDING_NO,
                               ENTRANCE = s.ENTRANCE,
                               FLOOR = s.FLOOR,
                               NEIGHBOURHOOD = s.NEIGHBOURHOOD,
                               RESIDENTIAL_DISTRICT = s.RESIDENTIAL_DISTRICT,
                               STREET = s.STREET,
                               STREET_NO = s.STREET_NO,
                               STATUS = s.PETITION_STATUS.NAME,
                               NOTE_COUNT = s.PETITION_NOTE.Count()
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
                total = (petition.Count > 0 ? (petition.Count + rows - 1) / rows : 1),
                page = page,
                records = petition.Count,
                rows = records
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        //
        // POST: /Petition/Create
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(PETITION petition, string results, IEnumerable<HttpPostedFileBase> files, int savetype)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    bool isBad = false;
                    if (string.IsNullOrEmpty(petition.NEIGHBOURHOOD) && string.IsNullOrEmpty(petition.STREET))
                    {
                        ModelState.AddModelError(String.Empty, Resources.Help.BildingStreetTooltip);
                        ModelState.AddModelError("NEIGHBOURHOOD", "Задължително поле.");
                        ModelState.AddModelError("STREET", "Задължително поле.");
                        isBad = true;
                    }

                    if (string.IsNullOrEmpty(petition.STREET_NO) && string.IsNullOrEmpty(petition.BUILDING_NO))
                    {
                        ModelState.AddModelError(String.Empty, Resources.Help.NumberTooltip);
                        ModelState.AddModelError("BUILDING_NO", "Задължително поле.");
                        ModelState.AddModelError("STREET_NO", "Задължително поле.");
                        isBad = true;
                    }

                    if (isBad)
                    {
                        ViewBag.CATEGORY_ID = new SelectList(from i in context.CATEGORies
                                                             where i.SCRIPTs.Where(j => j.FOR_PETITION).Count() > 0 && i.EFECTIVE
                                                             orderby i.POSITION
                                                             select i, "ID", "LocalizedName.Value", petition.CATEGORY_ID);

                        return View(petition);
                    }

                    petition.DESCRIPTION = Utils.HtmlSanitizer.sanitize(petition.DESCRIPTION);

                    if (Request.UserAgent != null)
                    {
                        // Ограничаваме до първите 2000 знака
                        petition.UserAgent = Request.UserAgent.Substring(0, Math.Min(2000, Request.UserAgent.Length));
                    }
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

                    petition.IP = forwardedIP;
                    petition.TIMESTAMP = DateTime.Now;

                    var script = context.SCRIPTs.Find(petition.SCRIPT_ID);
                    petition.PETITION_STATUS = context.PETITION_STATUS.Where(i => i.CODE == "New").FirstOrDefault();
                    petition.MODIFIED_ON = DateTime.Now;

                    if (User != null && User.Identity.IsAuthenticated)
                    {
                        var provider = ((SimpleMembershipProvider)Membership.Provider);
                        petition.UserID = provider.GetUserId(User.Identity.Name);
                        petition.MODIFIED_BY = User.Identity.Name;
                    }

                    context.PETITIONs.Add(petition);


                    QuestionnaireViewModel questionnaireViewModel = JsonConvert.DeserializeObject<QuestionnaireViewModel>(results);

                    if (files != null)
                    {
                        foreach (var file in files)
                        {
                            if (file != null && file.ContentLength > 0)
                            {
                                ATTACHMENT img = new ATTACHMENT();
                                img.FILENAME = Path.GetFileName(file.FileName);
                                MemoryStream target = new MemoryStream();
                                file.InputStream.CopyTo(target);
                                img.DATA = target.ToArray();
                                img.CONTENT_TYPE = file.ContentType;
                                img.DESCRIPTION = questionnaireViewModel.vm.images.Where(i => file.FileName.EndsWith(i.fileData.file.name)).FirstOrDefault().imageDescription;
                                petition.ATTACHMENTS.Add(img);
                            }
                        }
                    }

                    if (questionnaireViewModel.progress != null && questionnaireViewModel.progress.Count > 0)
                    {
                        var survey = new PETITION_SURVEY();
                        survey.StartDateTime = DateTime.Now;
                        survey.EndDateTime = DateTime.Now;

                        string fullCode = string.Empty;
                        foreach (Question question in questionnaireViewModel.progress)
                        {
                            var answer = new PETITION_SURVEY_ANSWER();
                            answer.Number = question.index;
                            answer.Question = question.question;
                            answer.Answer = question.answer;
                            answer.modifier = question.modifier;
                            if (question.identifier != null && question.identifier.Trim().Length > 0)
                            {
                                fullCode += "." + question.identifier;
                            }
                            survey.PETITION_SURVEY_ANSWER.Add(answer);
                        }
                        survey.Identifier = script.MARK + fullCode;
                        survey.Petition_ID = petition.ID;

                        context.PETITION_SURVEY.Add(survey);

                        petition.HasSurvey = true;
                    }
                    else
                    {
                        petition.HasSurvey = false;
                    }

                    context.SaveChanges();
                    if (User != null && User.IsElevated())
                    {
                        if (savetype == 1)
                        {
                            PetitionStatusState state = new PetitionStatusState(petition.ID, User.Identity.Name);
                            try
                            {
                                state.ChangeStatus(PetitionStatus.InProgress);

                            }
                            catch
                            {
                                // Настъпила е грешка при смяна на статуса. Запазваме в TempData, че е настъпила грешка.
                                TempData["Title"] = ControllerRes.Signal.SignalController.AcstreErrorTitle;
                                TempData["Message"] = ControllerRes.Signal.SignalController.AcstreErrorMessagePetition;
                                TempData["Type"] = "warning";
                            }
                        }
                    }
                    else
                    {
                        PetitionStatusState state = new PetitionStatusState(petition.ID, User.Identity.Name);
                        state.ChangeStatus(PetitionStatus.New);
                    }

                    return RedirectToAction("Details", new { id = petition.ID });

                }
                else
                {
                    ViewBag.CATEGORY_ID = new SelectList(from i in context.CATEGORies
                                                         where i.SCRIPTs.Where(j => j.FOR_PETITION).Count() > 0 && i.EFECTIVE
                                                         orderby i.POSITION
                                                         select i, "ID", "LocalizedName.Value", petition.CATEGORY_ID);

                    var errors = ModelState.Select(x => new
                    {
                        Name = x.Key,
                        Errors = x.Value.Errors
                    })
                       .Where(y => y.Errors != null && y.Errors.Count > 0)
                       .ToList();

                    String modelErrors = string.Empty;

                    if (errors != null && errors.Count > 0)
                    {
                        foreach (var error in errors)
                        {
                            string modelError = error.Name + " ";
                            foreach (var e in error.Errors)
                            {
                                modelError += e.ErrorMessage;
                            }
                            modelErrors += modelError;
                        }
                    }

                    ModelState.AddModelError("", "Не са попълнени всички задължителни полета! " + modelErrors);

                    return View(petition);
                }
            }
            catch (DbEntityValidationException e)
            {
                StringBuilder errors = new StringBuilder();
                foreach (var eve in e.EntityValidationErrors)
                {
                    //errors.Append(String.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                    //    eve.Entry.Entity.GetType().Name, eve.Entry.State));
                    foreach (var ve in eve.ValidationErrors)
                    {
                        errors.Append(String.Format("- Поле: \"{0}\", Стойност: \"{1}\", Грешка: \"{2}\"",
                            ve.PropertyName,
                            eve.Entry.CurrentValues.GetValue<object>(ve.PropertyName),
                            ve.ErrorMessage));
                    }
                }
                ViewBag.CATEGORY_ID = new SelectList(
                    from i in context.CATEGORies
                    where i.SCRIPTs.Where(j => j.FOR_PETITION).Count() > 0 && i.EFECTIVE
                    orderby i.POSITION
                    select i, "ID", "LocalizedName.Value");

                ModelState.AddModelError("", errors.ToString());
                return View(petition);

            }
            catch (Exception ex)
            {
                ViewBag.CATEGORY_ID = new SelectList(
                    from i in context.CATEGORies
                    where i.SCRIPTs.Where(j => j.FOR_PETITION).Count() > 0 && i.EFECTIVE
                    orderby i.POSITION
                    select i, "ID", "LocalizedName.Value");

                ModelState.AddModelError("", ex.Message);
                return View(petition);
            }
        }

        //
        // GET: /Petition/Edit/5
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public ActionResult Edit(int id = 0)
        {
            if (!CanView(id))
            {
                return View("NotAuthorized");
            }

            PETITION petition = context.PETITIONs.Find(id);
            if (petition.STATUS_ID == States.PetitionStatus.New || User.IsAdminGroup())
            {
                ViewBag.CATEGORY_ID = new SelectList(
                    from i in context.CATEGORies
                    where i.SCRIPTs.Where(j => j.FOR_PETITION).Count() > 0 && i.EFECTIVE
                    orderby i.POSITION
                    select i, "ID", "LocalizedName.Value", petition.CATEGORY_ID);

                return View(petition);
            }
            else
            {
                return HttpNotFound();
            }
        }

        //
        // POST: /Petition/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        [ValidateInput(false)]
        public ActionResult Edit(PETITION petition, string results, IEnumerable<HttpPostedFileBase> files)
        {
            if (ModelState.IsValid)
            {
                if (!CanView(petition.ID))
                {
                    return View("NotAuthorized");
                }

                bool isBad = false;
                if (string.IsNullOrEmpty(petition.NEIGHBOURHOOD) && string.IsNullOrEmpty(petition.STREET))
                {
                    ModelState.AddModelError(String.Empty, Resources.Help.BildingStreetTooltip);
                    ModelState.AddModelError("NEIGHBOURHOOD", "Задължително поле.");
                    ModelState.AddModelError("STREET", "Задължително поле.");
                    isBad = true;
                }

                if (string.IsNullOrEmpty(petition.STREET_NO) && string.IsNullOrEmpty(petition.BUILDING_NO))
                {
                    ModelState.AddModelError(String.Empty, Resources.Help.NumberTooltip);
                    ModelState.AddModelError("BUILDING_NO", "Задължително поле.");
                    ModelState.AddModelError("STREET_NO", "Задължително поле.");
                    isBad = true;
                }

                if (isBad)
                {
                    ViewBag.CATEGORY_ID = new SelectList(
                            from i in context.CATEGORies
                            where i.SCRIPTs.Where(j => j.FOR_PETITION).Count() > 0 && i.EFECTIVE
                            orderby i.POSITION
                            select i, "ID", "LocalizedName.Value", petition.CATEGORY_ID);

                    return View(petition);
                }

                var dbPetition = context.PETITIONs.Find(petition.ID);
                int originalCategoryID = dbPetition.CATEGORY_ID;
                int? originalScriptID = dbPetition.SCRIPT_ID;

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                QuestionnaireViewModel questionnaireViewModel = serializer.Deserialize<QuestionnaireViewModel>(results);

                if (files != null)
                {
                    foreach (var file in files)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            ATTACHMENT img = new ATTACHMENT();
                            img.FILENAME = Path.GetFileName(file.FileName);
                            MemoryStream target = new MemoryStream();
                            file.InputStream.CopyTo(target);
                            img.DATA = target.ToArray();
                            img.CONTENT_TYPE = file.ContentType;
                            img.DESCRIPTION = questionnaireViewModel.vm.images.Where(i => file.FileName.EndsWith(i.imageFile.name)).FirstOrDefault().imageDescription;
                            dbPetition.ATTACHMENTS.Add(img);
                        }
                    }
                }

                dbPetition.SUBMITTER = petition.SUBMITTER;
                dbPetition.NAME = petition.NAME;
                dbPetition.DESCRIPTION = petition.DESCRIPTION;
                dbPetition.NEIGHBOURHOOD = petition.NEIGHBOURHOOD;
                dbPetition.RESIDENTIAL_DISTRICT = petition.RESIDENTIAL_DISTRICT;
                dbPetition.STREET = petition.STREET;
                dbPetition.STREET_NO = petition.STREET_NO;
                dbPetition.CITY = petition.CITY;
                dbPetition.FLOOR = petition.FLOOR;
                dbPetition.ENTRANCE = petition.ENTRANCE;
                dbPetition.BUILDING_NO = petition.BUILDING_NO;
                dbPetition.APARTMENT = petition.APARTMENT;
                dbPetition.CATEGORY_ID = petition.CATEGORY_ID;
                dbPetition.SCRIPT_ID = petition.SCRIPT_ID ?? dbPetition.SCRIPT_ID;

                var script = context.SCRIPTs.Find(petition.SCRIPT_ID);

                if (questionnaireViewModel.progress != null && questionnaireViewModel.progress.Count() > 0)
                {
                    var survey = new PETITION_SURVEY();
                    survey.StartDateTime = DateTime.Now;
                    survey.EndDateTime = DateTime.Now;

                    string fullCode = string.Empty;
                    foreach (Question question in questionnaireViewModel.progress)
                    {
                        var answer = new PETITION_SURVEY_ANSWER();
                        answer.Number = question.index;
                        answer.Question = question.question;
                        answer.Answer = question.answer;
                        answer.modifier = question.modifier;
                        if (question.identifier != null && question.identifier.Trim().Length > 0)
                        {
                            fullCode += "." + question.identifier;
                        }
                        survey.PETITION_SURVEY_ANSWER.Add(answer);
                    }
                    survey.Identifier = script.MARK + fullCode;
                    survey.Petition_ID = petition.ID;

                    context.PETITION_SURVEY.Add(survey);
                    dbPetition.HasSurvey = true;
                }
                else
                {
                    if (originalCategoryID == petition.CATEGORY_ID && originalScriptID == petition.SCRIPT_ID)
                    {
                        // Няма промяна в категория/ скрипт
                    }
                    else
                    {
                        // Има промяна - значи нямаме въпросник
                        dbPetition.HasSurvey = false;
                    }

                }

                context.SaveChanges();

                return RedirectToAction("Details", new { id = dbPetition.ID });
            }
            else
            {
                ViewBag.CATEGORY_ID = new SelectList(
                                            from i in context.CATEGORies
                                            where i.SCRIPTs.Where(j => j.FOR_PETITION).Count() > 0 && i.EFECTIVE
                                            orderby i.POSITION
                                            select i, "ID", "LocalizedName.Value", petition.CATEGORY_ID);

                return View(petition);
            }
        }

        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public JsonResult RejectAnswer(int id)
        {
            if (!SystemSettings.Settings.PREVIEW_ANSWERS)
                return Json(null);

            try
            {
                var ans = context.PETITION_ANSWER.Find(id);

                if (ans.STATUS_ID == AnswerStatus.Rejected)
                {
                    return Json(false);
                }

                DateTime StatusChangeOn = DateTime.Now;

                if (ans != null)
                {
                    ans.STATUS_ID = AnswerStatus.Rejected;
                    context.SaveChanges();
                }
                Logger.Info("Agent " + User.Identity.Name + " has reject answer " + id);

                return Json(true);
            }
            catch (Exception ex)
            {
                Logger.Error("Error rejecting answer " + id, ex);
                return Json(null);
            }
        }

        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public JsonResult ApproveAnswer(int id)
        {
            if (!SystemSettings.Settings.PREVIEW_ANSWERS)
                return Json(null);

            try
            {
                var ans = context.PETITION_ANSWER.Find(id);

                if (ans.STATUS_ID == AnswerStatus.Аpproved)
                {
                    return Json(false);
                }

                DateTime StatusChangeOn = DateTime.Now;
                if (ans != null)
                {
                    ans.STATUS_ID = AnswerStatus.Аpproved;
                    context.SaveChanges();
                }
                Logger.Info("Agent " + User.Identity.Name + " has approved petition answer " + id);

                PetitionStatusState state = new PetitionStatusState(ans.PETITION_ID, User.Identity.Name);
                state.ChangeStatus(PetitionStatus.Resolved, "Получено уведомление");

                return Json(true);
            }
            catch (Exception ex)
            {
                Logger.Error("Error approving answer " + id, ex);
                return Json(null);
            }
        }

        protected override void Dispose(bool disposing)
        {
            context.Dispose();
            base.Dispose(disposing);
        }

        public FileContentResult Export(string exportMenu, int signalID)
        {
            FileContentResult file_result = null;
            var petition = context.PETITIONs.Find(signalID);

            if (exportMenu == "xml")
            {
                var signalXML = petition.ToXML(SystemSettings.Settings.SERVER_URL);
                file_result = File(Encoding.UTF8.GetBytes(signalXML), "text/xml", "petition.xml");
            }
            if (exportMenu == "excel")
            {
                var signalXLSX = petition.toExcel(false, SystemSettings.Settings.SERVER_URL);
                file_result = File(signalXLSX, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "petition.xlsx");
            }
            if (exportMenu == "csv")
            {
                var signalCSV = petition.toExcel(true, SystemSettings.Settings.SERVER_URL);
                file_result = File(signalCSV, "text/csv", "petition.csv");
            }
            if (exportMenu == "html")
            {
                var signalHTML = Encoding.UTF8.GetBytes(XsltTransformation.Transform(petition.ToXML(SystemSettings.Settings.SERVER_URL), System.IO.File.ReadAllText(System.Web.HttpContext.Current.Request.MapPath("~/Schema/petition.xslt"))));
                file_result = File(signalHTML, "text/html", "signal.html");
            }
            return file_result;
        }
    }



}
