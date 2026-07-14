using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Spatial;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Web.Security;
using CaptchaMvc.HtmlHelpers;
using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Models;
using Kontrax.InfoCenter.Models.Signal;
using Kontrax.InfoCenter.Portal.AcstreWebReference;
using Kontrax.InfoCenter.Portal.Models;
using Kontrax.InfoCenter.Portal.States;
using Kontrax.InfoCenter.Portal.Utils;
using Kontrax.InfoCenter.Services;
using Newtonsoft.Json;
using Recaptcha.Web;
using Recaptcha.Web.Mvc;
using WebMatrix.WebData;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class SignalController : BaseController
    {
        private const int MaxSignalsFromAnonymous = 10;
        private const int MaxSignalsFromAnonymousFor20Minutes = 3;
        private const int MaxSignalsFromUser = 30;
        private const int MaxSignalsFromUserFor20Minutes = 10;
        private const int MaxSimilarSignals = 1;
        private readonly SignalService _signalService;

        public SignalController()
        {
            _signalService = new SignalService();
        }

        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public JsonResult ChangeStatus(int status, int signal_id, string description)
        {
            if (ModelState.IsValid)
            {
                StatusState state = new StatusState(signal_id, User.Identity.Name);
                state.ChangeStatus(status, description);

                var signal = context.SIGNALs.Find(signal_id);

                if (SystemSettings.Settings.ACSTRE_INTEGRATION)
                {
                    if (
                        signal.STATUS_ID == Status.InProgress
                        || signal.STATUS_ID >= Status.Resolved
                    )
                    {
                        if (signal.ASSOC_SIGNAL_ID != null && signal.CLERK_ID != null)
                        {
                            var parent_signal = context.SIGNALs.Find(signal.ASSOC_SIGNAL_ID);

                            try
                            {
                                // Имаме асоцииран сигнал, асоциираме и номера от Акстър
                                signal.CLERK_PARENT_ID = parent_signal.CLERK_ID;

                                foreach (CLERK_ANSWER cl in parent_signal.CLERK_ANSWER)
                                {
                                    var check = context
                                        .CLERK_ANSWER.Where(i =>
                                            i.AnswerGUID == cl.AnswerGUID && i.ID == signal.ID
                                        )
                                        .Select(i => i.ID);

                                    if (!check.Any())
                                    {
                                        CLERK_ANSWER lnk = new CLERK_ANSWER();
                                        lnk.SignalGUID = signal.CLERK_ID;
                                        lnk.AnswerGUID = cl.AnswerGUID;
                                        lnk.RegistrationNumber = cl.RegistrationNumber;
                                        lnk.RegistrationDate = cl.RegistrationDate;
                                        lnk.Annotation = cl.Annotation;
                                        lnk.StartURL = cl.StartURL;
                                        lnk.SIGNAL_ID = signal.ID;
                                        lnk.Organization = cl.Organization;
                                        lnk.Employee = cl.Employee;
                                        lnk.STATUS_ID = cl.STATUS_ID;
                                        lnk.StatusChangeBy = User.Identity.Name;
                                        lnk.StatusChangeOn = DateTime.Now;

                                        context.CLERK_ANSWER.Add(lnk);

                                        foreach (var f in cl.CLERK_FILES)
                                        {
                                            CLERK_FILE cf = new CLERK_FILE();
                                            cf.NAME = f.NAME;
                                            cf.FILE_ID = f.FILE_ID;

                                            lnk.CLERK_FILES.Add(cf);
                                        }
                                    }
                                }

                                context.SaveChanges();
                            }
                            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
                            {
                                Exception raise = dbEx;
                                foreach (var validationErrors in dbEx.EntityValidationErrors)
                                {
                                    foreach (
                                        var validationError in validationErrors.ValidationErrors
                                    )
                                    {
                                        string message = string.Format(
                                            "{0}:{1}",
                                            validationErrors.Entry.Entity.ToString(),
                                            validationError.ErrorMessage
                                        );
                                        Logger.Error(
                                            "Error saving answer to signal "
                                                + signal_id
                                                + ". Error msg: "
                                                + message,
                                            dbEx
                                        );
                                        raise = new InvalidOperationException(message, raise);
                                    }
                                }
                                throw raise;
                            }
                            catch (Exception ex)
                            {
                                Logger.Error("Error adding answer to the signal " + signal.ID, ex);
                            }

                            try
                            {
                                if (parent_signal.STATUS_ID != signal.STATUS_ID)
                                {
                                    state.ChangeStatus(parent_signal.STATUS_ID, "Служебно.");
                                }
                            }
                            catch (Exception ex)
                            {
                                Logger.Error("Error changing state for signal " + signal.ID, ex);
                            }
                        }
                    }
                }
                /*
                signal.MODIFIED_BY = User.Identity.Name;
                signal.MODIFIED_ON = DateTime.Now;
                context.SaveChanges();
                 */
                return Json(signal.STATUS.NAME);
            }

            return Json(null);
        }

        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public JsonResult AssignToUser(string user, int signal_id)
        {
            if (ModelState.IsValid)
            {
                var signal = context.SIGNALs.Find(signal_id);
                try
                {
                    var userId = WebSecurity.GetUserId(user);
                    signal.AssignedUserID = userId;
                    context.SaveChanges();
                    return Json(user);
                }
                catch (Exception ex)
                {
                    return Json(null);
                }
            }

            return Json(null);
        }

        [HttpPost]
        [Authorize]
        public JsonResult Feedback(Models.FeedbackModel model)
        {
            if (ModelState.IsValid)
            {
                var signal = context.SIGNALs.Find(model.signal_id);
                if (
                    signal.STATUS_ID == Status.Closed
                    && signal.UserID == WebSecurity.GetUserId(User.Identity.Name)
                )
                {
                    signal.FEEDBACK = model.feedback;
                    signal.FEEDBACK_REASON = model.description;
                    context.SaveChanges();
                    return Json(true);
                }
                return Json(false);
            }

            return Json(false);
        }

        [HttpPost]
        public JsonResult GetStatuses(int id)
        {
            if (ModelState.IsValid)
            {
                var statusList = Select.GetStates(id);
                return Json(statusList, JsonRequestBehavior.AllowGet);
            }

            return Json(null);
        }

        public ActionResult My()
        {
            var provider = ((SimpleMembershipProvider)Membership.Provider);
            var userID = provider.GetUserId(User.Identity.Name);

            var signals = context.SIGNALs.Where(i => i.UserID == userID).ToList();
            return View(signals);
        }

        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public JsonResult AssignedToMeJson(
            int page,
            int rows,
            string sidx,
            string sord,
            string filters,
            string _search
        )
        {
            FilterToolbar filter = new FilterToolbar();
            if (filters != null)
            {
                try
                {
                    filter = JsonConvert.DeserializeObject<FilterToolbar>(filters);
                }
                catch { }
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

            //var signals = context.SIGNALs.Where(i => i.AssignedUserID == userID).Include(i => i.SUBSCRIPTIONs).Include(i => i.NOTEs).ToList();
            var records = (
                from s in context.SIGNALs
                where s.AssignedUserID == userID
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
                    CATEGORY = s.CATEGORY.NAME,
                    TYPE = String.Empty,
                    ADDRESS = s.ADDRESS,
                    STATUS = s.STATUS.NAME,
                    SUBSCRIPTION_COUNT = s.SUBSCRIPTIONs.Count(),
                    NOTE_COUNT = s.NOTEs.Count(),
                    ANSWERS = s
                        .CLERK_ANSWER.Where(i => i.ANSWER_STATUS.ID == AnswerStatus.Аpproved)
                        .Count(),
                }
            ).OrderBy(sortExpression);
            if (_search != null && _search == "true")
            {
                var ruleName = filter.rules.FirstOrDefault(rule => rule.field == "NAME");
                if (ruleName != null)
                {
                    records = records.Where(i =>
                        i.NAME.ToLower().Contains(ruleName.data.ToLower())
                    );
                }

                var ruleStatus = filter.rules.FirstOrDefault(rule => rule.field == "STATUS");
                if (ruleStatus != null)
                {
                    records = records.Where(i =>
                        i.STATUS.ToLower().Contains(ruleStatus.data.ToLower())
                    );
                }

                var ruleAddress = filter.rules.FirstOrDefault(rule => rule.field == "ADDRESS");
                if (ruleAddress != null)
                {
                    records = records.Where(i =>
                        i.ADDRESS.ToLower().Contains(ruleAddress.data.ToLower())
                    );
                }
            }
            records = records.Skip(rowstart).Take(rows);
            var jsonData = new
            {
                total = (records.Count() > 0 ? (records.Count() + rows - 1) / rows : 1),
                page = page,
                records = records.Count(),
                rows = records,
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        public JsonResult MyJson(
            int page,
            int rows,
            string sidx,
            string sord,
            string filters,
            string _search
        )
        {
            FilterToolbar filter = new FilterToolbar();
            if (filters != null)
            {
                try
                {
                    filter = JsonConvert.DeserializeObject<FilterToolbar>(filters);
                }
                catch { }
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

            var signals = context
                .SIGNALs.Where(i => i.UserID == userID)
                .Include(i => i.SUBSCRIPTIONs)
                .Include(i => i.NOTEs)
                .ToList();
            var records = (
                from s in signals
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
                    ADDRESS = s.ADDRESS,
                    STATUS = s.STATUS.NAME,
                    SUBSCRIPTION_COUNT = s.SUBSCRIPTIONs.Count(),
                    NOTE_COUNT = s.NOTEs.Count(),
                    ANSWERS = s
                        .CLERK_ANSWER.Where(i => i.ANSWER_STATUS.ID == AnswerStatus.Аpproved)
                        .Count(),
                }
            ).OrderBy(sortExpression);
            if (_search != null && _search == "true")
            {
                var ruleName = filter.rules.FirstOrDefault(rule => rule.field == "NAME");
                if (ruleName != null)
                {
                    records = records.Where(i =>
                        i.NAME.ToLower().Contains(ruleName.data.ToLower())
                    );
                }

                var ruleStatus = filter.rules.FirstOrDefault(rule => rule.field == "STATUS");
                if (ruleStatus != null)
                {
                    records = records.Where(i =>
                        i.STATUS.ToLower().Contains(ruleStatus.data.ToLower())
                    );
                }

                var ruleAddress = filter.rules.FirstOrDefault(rule => rule.field == "ADDRESS");
                if (ruleAddress != null)
                {
                    records = records.Where(i =>
                        i.ADDRESS.ToLower().Contains(ruleAddress.data.ToLower())
                    );
                }
            }
            records = records.Skip(rowstart).Take(rows);
            var jsonData = new
            {
                total = (signals.Count > 0 ? (signals.Count + rows - 1) / rows : 1),
                page = page,
                records = signals.Count,
                rows = records,
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetScripts(int category)
        {
            var tmp_scripts = (
                from i in context.SCRIPTs
                orderby i.POSITION
                where i.CATEGORY_ID == category && i.EFECTIVE && i.FOR_SIGNAL
                select i
            ).ToList();
            var scripts =
                from i in tmp_scripts
                select new { ID = i.ID, Value = i.LocalizedName.VALUE };

            return Json(scripts, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllScripts(int category)
        {
            var tmp_scripts =
                from i in context.SCRIPTs
                orderby i.POSITION
                where i.CATEGORY_ID == category
                select i;
            var scripts =
                from i in tmp_scripts
                select new
                {
                    ID = i.ID,
                    Value = "(" + i.EFECTIVE.ToString() + ") " + i.LocalizedName.VALUE,
                };

            return Json(scripts, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCategoryWithoutAddress()
        {
            var categories =
                from i in context.CATEGORies.ToList()
                where i.SCRIPTs.Where(j => j.FOR_WITHOUT_ADDRESS).Count() > 0 && i.EFECTIVE
                orderby i.POSITION
                select new { ID = i.ID, Value = i.LocalizedName.VALUE };

            return Json(categories, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCategoryScriptWithoutAddress()
        {
            var category_scripts =
                from i in context.CATEGORies
                join s in context.SCRIPTs on i.ID equals s.CATEGORY_ID
                where i.EFECTIVE && s.EFECTIVE && s.FOR_WITHOUT_ADDRESS
                orderby i.POSITION
                select new { ID = i.ID * 10000 + s.ID, Value = i.NAME + "-" + s.NAME };

            return Json(category_scripts, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCategoryScript()
        {
            var category_scripts =
                from i in context.CATEGORies
                join s in context.SCRIPTs on i.ID equals s.CATEGORY_ID
                where i.EFECTIVE && s.EFECTIVE && s.FOR_SIGNAL
                orderby i.POSITION
                select new { ID = i.ID * 10000 + s.ID, Value = i.NAME + "-" + s.NAME };

            return Json(category_scripts, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCategory()
        {
            var categories =
                from i in context.CATEGORies.ToList()
                where i.SCRIPTs.Where(j => j.FOR_SIGNAL).Count() > 0 && i.EFECTIVE
                orderby i.POSITION
                select new { ID = i.ID, Value = i.LocalizedName.VALUE };

            return Json(categories, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCategoryWithCount()
        {
            var today = DateTime.Now;
            var last30Days = today.AddDays(-30);
            var categories =
                from i in context.CATEGORies
                where i.SCRIPTs.Where(j => j.FOR_SIGNAL).Count() > 0 && i.EFECTIVE
                orderby i.POSITION
                select new
                {
                    ID = i.ID,
                    Value = i.NAME,
                    Icon = i.CODE,
                    Color = i.COLOR,
                    Count = i.SIGNALs.Where(x => x.TIMESTAMP >= last30Days).Count(),
                };

            return Json(categories, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetScriptsWithoutAddress(int category)
        {
            var tmp_scripts = (
                from i in context.SCRIPTs
                orderby i.POSITION
                where i.CATEGORY_ID == category && i.EFECTIVE && i.FOR_WITHOUT_ADDRESS
                select i
            ).ToList();
            var scripts =
                from i in tmp_scripts
                select new { ID = i.ID, Value = i.LocalizedName.VALUE };

            return Json(scripts, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLocation(int id)
        {
            var point =
                from i in context.SIGNALs
                where i.ID == id
                select new SinglePoint
                {
                    Lat = i.LOCATION.Latitude.Value,
                    Lng = i.LOCATION.Longitude.Value,
                };

            return Json(point.Single(), JsonRequestBehavior.AllowGet);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return View("SignalNotFound");
            }
            else
            {
                SignalViewModel signal = (
                    from s in context.SIGNALs
                    where s.ID == id
                    select new SignalViewModel()
                    {
                        ID = s.ID,
                        UserAgent = s.UserAgent,
                        TIMESTAMP = s.TIMESTAMP,
                        IP = s.IP,
                        DESCRIPTION = s.DESCRIPTION,
                        NAME = s.NAME,
                        STATUS_ID = s.STATUS_ID,
                        LocationType = s.LocationType,
                        LOCATION = s.LOCATION,
                        POLYGON = s.POLYGON,
                        POLYLINE = s.POLYLINE,
                        CHANNEL = s.CHANNEL,
                        ADDRESS = s.ADDRESS,
                        APARTMENT = s.APARTMENT,
                        FLOOR = s.FLOOR,
                        BUILDING_NO = s.BUILDING_NO,
                        ENTRANCE = s.ENTRANCE,
                        NEIGHBOURHOOD = s.NEIGHBOURHOOD,
                        RESIDENTIAL_DISTRICT = s.RESIDENTIAL_DISTRICT,
                        STREET = s.STREET,
                        STREET_NO = s.STREET_NO,
                        AssignedUserID = s.AssignedUserID,
                        UserID = s.UserID,
                        CATEGORY_ID = s.CATEGORY_ID,
                        DISTRICT_ID = s.DISTRICT_ID,
                        CLERK_NUMBER = s.CLERK_NUMBER,
                        NOTIFICATION_PHONE = s.NOTIFICATION_PHONE,
                        ASSOC_SIGNAL_ID = s.ASSOC_SIGNAL_ID,
                        CLERK_DATE = s.CLERK_DATE,
                        CLERK_LINK = s.CLERK_LINK,
                        CLERK_ID = s.CLERK_ID,
                        CLERK_PARENT_ID = s.CLERK_PARENT_ID,
                        CATEGORY = new CategoryViewModel()
                        {
                            NAME = s.CATEGORY.NAME,
                            CODE = s.CATEGORY.CODE,
                            COLOR = s.CATEGORY.COLOR,
                        },
                        SCRIPT_ID = s.SCRIPT_ID,
                        SCRIPT = new ScriptViewModel()
                        {
                            NAME = s.SCRIPT.NAME,
                            CODE = s.SCRIPT.CODE,
                            COLOR = s.SCRIPT.COLOR,
                            RESPONSIBLE_ENTITY = s.SCRIPT.RESPONSIBLE_ENTITY,
                            CONTACT_INFORMATION = s.SCRIPT.CONTACT_INFORMATION,
                        },
                        IMAGEs = s
                            .IMAGEs.Select(i => new ImageViewModel()
                            {
                                ID = i.ID,
                                DESCRIPTION = i.DESCRIPTION,
                                FILENAME = i.FILENAME,
                            })
                            .ToList(),
                        UserProfile = new UserProfileViewModel()
                        {
                            UserName = s.UserProfile.UserName,
                        },
                        SUBMITTER = new SubmitterViewModel()
                        {
                            NAME = s.SUBMITTER.NAME,
                            PHONE = s.SUBMITTER.PHONE,
                            EMAIL = s.SUBMITTER.EMAIL,
                        },
                        VIEWS = s.VIEWS,
                        FEEDBACK = s.FEEDBACK,
                        FEEDBACK_REASON = s.FEEDBACK_REASON,
                        STATUS = new StatusViewModel() { ID = s.STATUS.ID, NAME = s.STATUS.NAME },
                        HasSurvey = s.HasSurvey,
                        Surveys = s
                            .Surveys.Select(sur => new SurveyViewModel()
                            {
                                StartDateTime = sur.StartDateTime,
                                Survey_Answer = sur
                                    .Survey_Answer.Select(sa => new SurveyAnswerViewModel()
                                    {
                                        Answer = sa.Answer,
                                        Question = sa.Question,
                                    })
                                    .ToList(),
                            })
                            .ToList(),
                        CITY = s.CITY,
                        DISTRICT = new DistrictViewModel() { NAME = s.DISTRICT.NAME },
                        Town = new TownViewModel() { NAME = s.Town.NAME },
                        ParentSignal =
                            s.ParentSignal != null
                                ? new SimpleSignalViewModel()
                                {
                                    ID = s.ParentSignal.ID,
                                    NAME = s.ParentSignal.NAME,
                                }
                                : null,
                    }
                ).FirstOrDefault();
                if (signal == null)
                {
                    return View("SignalNotFound");
                }
                var dbSignal = context.SIGNALs.FirstOrDefault(i => i.ID == id);
                if (dbSignal != null)
                {
                    dbSignal.VIEWS += 1;
                    context.SaveChanges();
                }
                signal.VIEWS += 1;

                if (signal != null)
                {
                    var userid = WebSecurity.GetUserId(User.Identity.Name);
                    var subscription = context
                        .SUBSCRIPTIONs.Where(i => i.SIGNAL_ID == id && i.UserID == userid)
                        .SingleOrDefault();

                    DAL.UserProfile currentUser = context.UserProfiles.FirstOrDefault(x =>
                        x.UserId == userid
                    );
                    ViewBag.CurrentUserProfile = currentUser;

                    if (!SystemSettings.Settings.ShowPublicAttachedDocuments)
                    {
                        // Ако отметката да показва публично прикачените файлове е изключена, то не се подават прикачени файлове
                        if (!(User.IsSuperUser() || userid == signal.UserID))
                        {
                            signal.IMAGEs = new List<ImageViewModel>();
                        }
                    }
                    ViewBag.Subscription =
                        (subscription != null) ? "hasSubscription" : "noSubscription";
                    //Това е по искане на СО. Крие се статус "Получил отговор"
                    var q = Select.GetStates(signal.ID);

                    List<StateItem> tmp = q.ToList();

                    foreach (var itm in tmp)
                    {
                        if (
                            itm.NAME.Equals("Получил отговор")
                            || itm.NAME.Equals("Получил уведомление")
                        )
                        {
                            q.Remove(itm);
                        }
                    }
                    ViewBag.Statuses = new SelectList(q, "ID", "NAME");
                    // ViewBag.Statuses = new SelectList(Select.WebStatusList(signal.STATUS.ID), "ID", "NAME");

                    string[] allOperators = Roles.GetUsersInRole(InfoCenterRoles.Operator);
                    var allOperatorsQuery =
                        from op in allOperators
                        select new StateStringItem() { ID = op, NAME = op };
                    ViewBag.Operators = new SelectList(allOperatorsQuery, "ID", "NAME");

                    if (signal.AssignedUserID != null)
                    {
                        var assignedUser = context.UserProfiles.FirstOrDefault(i =>
                            i.UserId == signal.AssignedUserID
                        );
                        signal.AssignedUserName = assignedUser.UserName;
                    }

                    return View(signal);
                }
                else
                {
                    return View("SignalNotFound");
                }
            }
        }

        public ActionResult SignalNotFound(string id)
        {
            ViewBag.ID = id;
            return View();
        }

        [AllowAnonymous]
        public ActionResult NotAuthorized()
        {
            return View("NotAuthorized");
        }

        [ValidateInput(false)]
        public ActionResult Create(
            string from = null,
            string fullname = null,
            string notificationPhone = null,
            string email = null,
            string ucid = null
        )
        {
            SIGNAL signal = new SIGNAL();
            if (User.Identity.IsAuthenticated)
            {
                if (!User.IsElevated())
                {
                    var userid = WebSecurity.GetUserId(User.Identity.Name);
                    using (UsersContext db = new UsersContext())
                    {
                        var user = db.UserProfiles.Find(userid);

                        signal.SUBMITTER.NAME = user.FullName;
                        signal.SUBMITTER.PHONE = user.Phone;
                        signal.SUBMITTER.EMAIL = user.Email;
                    }
                }

                if (from != null)
                {
                    signal.SUBMITTER.PHONE = from;
                    signal.SUBMITTER.NAME = fullname;
                    signal.SUBMITTER.EMAIL = email;
                    signal.NOTIFICATION_PHONE = notificationPhone;
                }
            }

            signal.CRITICAL_ID = context.SEVERITies.First().ID;
            signal.FREQUENCY_ID = context.SEVERITies.First().ID;
            signal.RELIABILITY_ID = context.SEVERITies.First().ID;
            signal.CID = ucid;

            ViewBag.CATEGORY_ID = new SelectList(
                from i in context.CATEGORies
                where i.SCRIPTs.Where(j => j.FOR_SIGNAL).Count() > 0 && i.EFECTIVE
                orderby i.POSITION
                select i,
                "ID",
                "LocalizedName.Value"
            );

            ViewBag.CATEGORY_SCRIPT_ID = new SelectList(
                from i in context.CATEGORies
                join s in context.SCRIPTs on i.ID equals s.CATEGORY_ID
                where
                    i.SCRIPTs.Where(j => j.FOR_SIGNAL).Count() > 0
                    && i.EFECTIVE
                    && s.EFECTIVE
                    && s.FOR_SIGNAL
                orderby i.POSITION
                select new { ID = i.ID * 10000 + s.ID, NAME = i.NAME + "-" + s.NAME },
                "ID",
                "NAME"
            );
            //ViewBag.DISTRICT_ID = new SelectList(context.DISTRICTs.Where(d => d.DISTRICT_TYPE.CODE == "DISTRICT"), "ID", "NAME");
            return View(signal);
        }

        public ActionResult CreateSimilar(
            string fullname = null,
            string phone = null,
            string notificationPhone = null,
            string email = null,
            string ucid = null
        )
        {
            SIGNAL signal = new SIGNAL();

            signal.SUBMITTER.NAME = fullname;
            signal.SUBMITTER.PHONE = phone;
            signal.SUBMITTER.EMAIL = email;
            signal.NOTIFICATION_PHONE = notificationPhone;
            signal.CRITICAL_ID = context.SEVERITies.First().ID;
            signal.FREQUENCY_ID = context.SEVERITies.First().ID;
            signal.RELIABILITY_ID = context.SEVERITies.First().ID;
            signal.CID = ucid;

            ViewBag.CATEGORY_ID = new SelectList(
                from i in context.CATEGORies
                where i.SCRIPTs.Where(j => j.FOR_SIGNAL).Count() > 0 && i.EFECTIVE
                orderby i.POSITION
                select i,
                "ID",
                "LocalizedName.Value"
            );
            ViewBag.CATEGORY_SCRIPT_ID = new SelectList(
                from i in context.CATEGORies
                join s in context.SCRIPTs on i.ID equals s.CATEGORY_ID
                where
                    i.SCRIPTs.Where(j => j.FOR_SIGNAL).Count() > 0
                    && i.EFECTIVE
                    && s.EFECTIVE
                    && s.FOR_SIGNAL
                orderby i.POSITION
                select new { ID = i.ID * 10000 + s.ID, NAME = i.NAME + "-" + s.NAME },
                "ID",
                "NAME"
            );
            //ViewBag.DISTRICT_ID = new SelectList(context.DISTRICTs.Where(d => d.DISTRICT_TYPE.CODE == "DISTRICT"), "ID", "NAME");
            return View("Create", signal);
        }

        private int SignalsByIP(DateTime startDate, DateTime endDate, string ipAddress)
        {
            var signals = (
                from i in context.SIGNALs.AsNoTracking()
                where i.TIMESTAMP >= startDate && i.TIMESTAMP <= endDate && i.IP == ipAddress.Trim()
                select i.ID
            ).Count();

            return signals;
        }

        private int SignalsByUser(DateTime startDate, DateTime endDate, int userId)
        {
            var signals = (
                from i in context.SIGNALs.AsNoTracking()
                where i.TIMESTAMP >= startDate && i.TIMESTAMP <= endDate && i.UserID == userId
                select i.ID
            ).Count();

            return signals;
        }

        private int SimilarSignals(SIGNAL signal, DateTime startDate, DateTime endDate)
        {
            var signals = (
                from i in context.SIGNALs.AsNoTracking()
                where
                    i.TIMESTAMP >= startDate
                    && i.TIMESTAMP <= endDate
                    && i.NAME.Trim() == signal.NAME.Trim()
                    && i.DESCRIPTION.Trim() == signal.DESCRIPTION.Trim()
                    && i.CATEGORY_ID == signal.CATEGORY_ID
                    && i.SCRIPT_ID == i.SCRIPT_ID
                    && i.LOCATION.Distance(signal.LOCATION) < 50
                select i.ID
            ).Count();

            return signals;
        }

        public ActionResult Unauthorized()
        {
            return View();
        }

        public ActionResult SimilarSignal()
        {
            return View();
        }

        //
        // POST: /Signal/Create

        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> Create(
            SIGNAL signal,
            string GPSLOCATION,
            string GPSPOLYLINE,
            string GPSPOLYGON,
            string results,
            IEnumerable<HttpPostedFileBase> files,
            int savetype
        )
        {
            string forwardedIP = Request.Headers["X-Forwarded-For"] ?? Request.UserHostAddress;
            if (forwardedIP != null)
            {
                var ipParts = forwardedIP.Split(
                    new char[] { ',' },
                    StringSplitOptions.RemoveEmptyEntries
                );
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

            try
            {
                if (Request != null)
                {
                    if (!Request.IsAuthenticated)
                    {
                        // За последния ден
                        int signalsForLastDay = SignalsByIP(
                            DateTime.Now.AddDays(-1),
                            DateTime.Now,
                            forwardedIP.Trim()
                        );
                        if (signalsForLastDay >= MaxSignalsFromAnonymous)
                            return RedirectToAction("Unauthorized");
                        // За последните 20 минути
                        int signalsForLast20Minutes = SignalsByIP(
                            DateTime.Now.AddMinutes(-20),
                            DateTime.Now,
                            forwardedIP.Trim()
                        );
                        if (signalsForLast20Minutes >= MaxSignalsFromAnonymousFor20Minutes)
                            return RedirectToAction("Unauthorized");

                        if (SystemSettings.Settings.HAS_RECAPTCHA)
                        {
                            RecaptchaVerificationHelper recaptchaHelper =
                                this.GetRecaptchaVerificationHelper(
                                    SystemSettings.Settings.RECAPTCHA_PRIVATE_KEY
                                );
                            if (String.IsNullOrEmpty(recaptchaHelper.Response))
                            {
                                ModelState.AddModelError(
                                    "",
                                    ControllerRes.Signal.SignalController.EmptyCaptchaMessage
                                );
                            }
                            else
                            {
                                RecaptchaVerificationResult recaptchaResult =
                                    await recaptchaHelper.VerifyRecaptchaResponseTaskAsync();
                                if (recaptchaResult != RecaptchaVerificationResult.Success)
                                {
                                    ModelState.AddModelError(
                                        "",
                                        ControllerRes
                                            .Signal
                                            .SignalController
                                            .IncorrectCaptchaMessage
                                    );
                                }
                            }
                        }
                        else
                        {
                            this.IsCaptchaValid(Resources.General.IncorrectCaptcha);
                        }
                    }
                    else
                    {
                        if (User.IsUser())
                        {
                            int userId = WebSecurity.GetUserId(User.Identity.Name);
                            // За последния ден
                            int signalsForLastDay = SignalsByUser(
                                DateTime.Now.AddDays(-1),
                                DateTime.Now,
                                userId
                            );
                            if (signalsForLastDay >= MaxSignalsFromUser)
                                return RedirectToAction("Unauthorized");
                            // За последните 20 минути
                            int signalsForLast20Minutes = SignalsByUser(
                                DateTime.Now.AddMinutes(-20),
                                DateTime.Now,
                                userId
                            );
                            if (signalsForLast20Minutes >= MaxSignalsFromUserFor20Minutes)
                                return RedirectToAction("Unauthorized");
                        }
                    }
                }

                switch (signal.LocationType)
                {
                    // Ако е сложена отметка "С местоположение", трябва да има сложена точна локация върху картата
                    case 0:
                        if (String.IsNullOrWhiteSpace(GPSLOCATION))
                        {
                            ModelState.AddModelError(
                                "",
                                "Изберете точно местоположение на сигнала върху картата"
                            );
                        }
                        ;
                        break;
                    case 1:
                        break;
                }

                if (ModelState.IsValid)
                {
                    // Сигналът идва през Web
                    signal.CHANNEL = 0;
                    QuestionnaireViewModel questionnaireViewModel =
                        JsonConvert.DeserializeObject<QuestionnaireViewModel>(results);

                    signal.DESCRIPTION = Utils.HtmlSanitizer.sanitize(signal.DESCRIPTION);
                    if (files != null)
                    {
                        if (files.Any(i => i == null))
                        {
                            // Ако има нулев прикачен файл, сигурно той е бил довлачен -използваме алтернативен вариант за четене
                            foreach (var image in questionnaireViewModel.vm.images)
                            {
                                if (image?.fileData?.file != null)
                                {
                                    IMAGE img = new IMAGE();
                                    img.FILENAME = Path.GetFileName(image.fileData.file.name);
                                    Match m = Regex.Match(
                                        image.fileData.file.name,
                                        @"([A-za-z0-9]*).(.*)\?id=(.+)&ext=(.+)"
                                    );
                                    if (m.Success)
                                    {
                                        // името на файла е от сорта на asset.JPG?id=2E8A281D-60B1-4745-BD19-2F45B66C550F&ext=JPG
                                        if (m.Groups != null && m.Groups.Count == 5)
                                        {
                                            // би трябвало да стане asset.JPG
                                            img.FILENAME =
                                                m.Groups[1].Value + "." + m.Groups[4].Value;
                                        }
                                    }

                                    string extension = Path.GetExtension(img.FILENAME);
                                    if (string.IsNullOrWhiteSpace(extension))
                                    {
                                        switch (image.fileData.file.type.ToLower())
                                        {
                                            case "image/jpeg":
                                                img.FILENAME += ".jpeg";
                                                break;
                                            case "image/png":
                                                img.FILENAME += ".png";
                                                break;
                                            case "application/pdf":
                                                img.FILENAME += ".pdf";
                                                break;
                                            case "video/mp4":
                                                img.FILENAME += ".mp4";
                                                break;
                                        }
                                    }
                                    var resizedData = image.fileData.Data;
                                    img.CONTENT_TYPE = image.fileData.file.type;
                                    img.DESCRIPTION = image.imageDescription;
                                    if (image.fileData.file.type == "image/jpeg")
                                    {
                                        resizedData = ImageUtils.Resize(
                                            image.fileData.Data,
                                            1024,
                                            1024
                                        );
                                        img.CONTENT_TYPE = "image/jpeg";
                                    }
                                    img.DATA = resizedData;
                                    signal.IMAGEs.Add(img);
                                }
                            }
                        }
                        else
                        {
                            foreach (var file in files)
                            {
                                if (file != null && file.ContentLength > 0)
                                {
                                    IMAGE img = new IMAGE();
                                    img.FILENAME = Path.GetFileName(file.FileName);
                                    Match m = Regex.Match(
                                        file.FileName,
                                        @"([A-za-z0-9]*).(.*)\?id=(.+)&ext=(.+)"
                                    );
                                    if (m.Success)
                                    {
                                        // името на файла е от сорта на asset.JPG?id=2E8A281D-60B1-4745-BD19-2F45B66C550F&ext=JPG
                                        if (m.Groups != null && m.Groups.Count == 5)
                                        {
                                            // би трябвало да стане asset.JPG
                                            img.FILENAME =
                                                m.Groups[1].Value + "." + m.Groups[4].Value;
                                        }
                                    }
                                    MemoryStream target = new MemoryStream();
                                    file.InputStream.CopyTo(target);

                                    var resizedData = target.ToArray();
                                    img.CONTENT_TYPE = file.ContentType;
                                    img.DESCRIPTION = questionnaireViewModel
                                        .vm.images.Where(i =>
                                            file.FileName.EndsWith(i.fileData.file.name)
                                        )
                                        .FirstOrDefault()
                                        .imageDescription;
                                    if (img.CONTENT_TYPE == "image/jpeg")
                                    {
                                        resizedData = ImageUtils.Resize(resizedData, 1024, 1024);
                                    }
                                    img.DATA = resizedData;
                                    signal.IMAGEs.Add(img);
                                }
                            }
                        }
                    }

                    if (Request.UserAgent != null)
                    {
                        // Ограничаваме до първите 2000 знака
                        signal.UserAgent = Request.UserAgent.Substring(
                            0,
                            Math.Min(2000, Request.UserAgent.Length)
                        );
                    }

                    signal.IP = forwardedIP;
                    // Сигнали през уеб сайта са автоматично за уведомяване
                    signal.NOTIFICATION = true;

                    signal.TIMESTAMP = DateTime.Now;
                    signal.DISPLAY_NUMBER = Guid.NewGuid();
                    if (signal.LocationType == 1)
                    {
                        // Сигнал без местоположение
                        switch (System.Configuration.ConfigurationManager.AppSettings["Tenant"])
                        {
                            case "Samokov":
                                GPSLOCATION = "42.3373711,23.5572073";
                                signal.ADDRESS = "ул. Македония 34, Самоков, България";
                                signal.CITY = "Самоков";
                                signal.STREET = "ул. „Македония“";
                                signal.STREET_NO = "34";
                                break;
                            default:
                                GPSLOCATION = "42.6969093,23.3316778999999";
                                signal.ADDRESS = "улица „Московска“ 33, 1000 София, България";
                                signal.CITY = "София";
                                signal.STREET = "улица „Московска“";
                                signal.STREET_NO = "33";
                                break;
                        }
                    }
                    string[] points = GPSLOCATION.Split(',');
                    // 4326 e WGS84
                    signal.LOCATION = DbGeography.PointFromText(
                        String.Format("POINT({0} {1})", points[1], points[0]),
                        4326
                    );

                    Geography geo = new Geography();
                    DISTRICT selectedDistrict = geo.Contains(GPSLOCATION, "DISTRICT");
                    if (selectedDistrict != null)
                    {
                        signal.DISTRICT_ID = selectedDistrict.ID;
                    }

                    DISTRICT selectedTOWN = geo.Contains(GPSLOCATION, "TOWN");
                    if (selectedTOWN != null)
                    {
                        signal.TOWN_ID = selectedTOWN.ID;
                    }

                    if (GPSPOLYGON != null && GPSPOLYGON.Length > 0)
                    {
                        try
                        {
                            var pts = (string[])
                                JsonConvert.DeserializeObject(GPSPOLYGON, typeof(string[]));

                            var isClockWise = geo.IsClockwisePolygon(pts);
                            if (!isClockWise)
                            {
                                pts = pts.Reverse().ToArray();
                            }

                            var mem_points =
                                from i in pts.ToList()
                                select String
                                    .Format("{0} {1}", i.Split(',')[1], i.Split(',')[0])
                                    .Replace(",", ".");

                            var list_points = mem_points.ToList();
                            list_points.Add(list_points[0]);

                            var array_points = String.Join(",", list_points.ToArray());
                            var polygon = DbGeography.PolygonFromText(
                                "POLYGON((" + array_points + "))",
                                4326
                            );
                            signal.POLYGON = polygon;
                        }
                        catch
                        {
                            ModelState.AddModelError(
                                string.Empty,
                                "Полигонът не може да бъде записан в този вид"
                            );
                        }
                    }

                    if (GPSPOLYLINE != null && GPSPOLYLINE.Length > 0)
                    {
                        try
                        {
                            var pts = (string[])
                                JsonConvert.DeserializeObject(GPSPOLYLINE, typeof(string[]));

                            var mem_points =
                                from i in pts.ToList()
                                select String
                                    .Format("{0} {1}", i.Split(',')[1], i.Split(',')[0])
                                    .Replace(",", ".");

                            var list_points = mem_points.ToList();

                            var array_points = String.Join(",", list_points.ToArray());
                            var polyline = DbGeography.LineFromText(
                                "LINESTRING(" + array_points + ")",
                                4326
                            );
                            signal.POLYLINE = polyline;
                        }
                        catch
                        {
                            ModelState.AddModelError(
                                string.Empty,
                                "Поредицата от отсечки не може да бъде записан в този вид"
                            );
                        }
                    }

                    bool assoc_signal_question = true;

                    if (signal.ASSOC_SIGNAL_ID != null)
                    {
                        assoc_signal_question = false;

                        var parent_signal = context.SIGNALs.Find(signal.ASSOC_SIGNAL_ID);
                        // Имаме асоцииран сигнал, асоциираме и номера от Акстър
                        signal.CLERK_PARENT_ID = parent_signal.CLERK_ID;

                        //По искане на СО асоциираният сигнал придобива категорията и типа/насочване на родителя
                        //Тази промяна трябва да преди реда var script

                        signal.CATEGORY_ID = parent_signal.CATEGORY_ID;
                        signal.SCRIPT_ID = parent_signal.SCRIPT_ID;
                    }

                    var script = context.SCRIPTs.Find(signal.SCRIPT_ID);
                    signal.RELIABILITY_ID = script.RELIABILITY_ID;
                    signal.FREQUENCY_ID = script.FREQUENCY_ID;
                    signal.CRITICAL_ID = script.CRITICAL_ID;

                    signal.STATUS = context.STATUS.Where(i => i.CODE == "New").FirstOrDefault();
                    signal.MODIFIED_ON = DateTime.Now;

                    if (User != null && User.Identity.IsAuthenticated)
                    {
                        var provider = ((SimpleMembershipProvider)Membership.Provider);
                        signal.UserID = provider.GetUserId(User.Identity.Name);
                        signal.MODIFIED_BY = User.Identity.Name;
                    }
                    context.SIGNALs.Add(signal);

                    if (assoc_signal_question)
                    {
                        if (
                            questionnaireViewModel.progress != null
                            && questionnaireViewModel.progress.Count > 0
                        )
                        {
                            var survey = new Survey();
                            survey.StartDateTime = DateTime.Now;
                            survey.EndDateTime = DateTime.Now;

                            string fullCode = string.Empty;
                            foreach (Question question in questionnaireViewModel.progress)
                            {
                                var answer = new Survey_Answer();
                                answer.Number = question.index;
                                answer.Question = question.question;
                                answer.Answer = question.answer;
                                answer.modifier = question.modifier;
                                if (
                                    question.identifier != null
                                    && question.identifier.Trim().Length > 0
                                )
                                {
                                    fullCode += "." + question.identifier;
                                }
                                survey.Survey_Answer.Add(answer);
                            }
                            survey.Identifier = script.MARK + fullCode;
                            survey.SIGNAL_ID = signal.ID;

                            context.Surveys.Add(survey);

                            signal.HasSurvey = true;
                        }
                        else
                        {
                            signal.HasSurvey = false;
                        }
                    }
                    else
                    {
                        var parent_signal = context.SIGNALs.Find(signal.ASSOC_SIGNAL_ID);

                        if (parent_signal.HasSurvey)
                        {
                            var parent_survey = parent_signal
                                .Surveys.OrderByDescending(i => i.StartDateTime)
                                .FirstOrDefault();
                            //var parent_survey = (from i in context.Surveys
                            //                     where i.SIGNAL_ID == parent_signal.ID
                            //                     select i).OrderBy(i=>i.StartDateTime).LastOrDefault();

                            parent_survey.SIGNAL_ID = signal.ID;

                            context.Surveys.Add(parent_survey);

                            signal.HasSurvey = true;
                        }
                        else
                        {
                            signal.HasSurvey = false;
                        }
                    }

                    // Проверка колко подобни сигнала са подадени
                    //int similarSignals = SimilarSignals(signal, DateTime.Now.AddDays(-1), DateTime.Now);
                    //if (similarSignals >= MaxSimilarSignals)
                    //{
                    //    ModelState.AddModelError("", "Подобен сигнал вече е бил подаван в системата на Контактния център");
                    //    ViewBag.CATEGORY_ID = new SelectList(from i in context.CATEGORies
                    //                                         where i.SCRIPTs.Where(j => j.FOR_SIGNAL).Count() > 0 && i.EFECTIVE
                    //                                         orderby i.POSITION
                    //                                         select i, "ID", "LocalizedName.Value");
                    //    ViewBag.GPSLOCATION = GPSLOCATION;
                    //    ViewBag.CATEGORY_SCRIPT_ID = new SelectList(
                    //        from i in context.CATEGORies
                    //        join s in context.SCRIPTs on i.ID equals s.CATEGORY_ID
                    //        where i.SCRIPTs.Where(j => j.FOR_SIGNAL).Count() > 0 && i.EFECTIVE && s.EFECTIVE && s.FOR_SIGNAL
                    //        orderby i.POSITION
                    //        select new { ID = i.ID * 10000 + s.ID, NAME = i.NAME + "-" + s.NAME },
                    //        "ID", "NAME");

                    //    return View();
                    //}

                    context.SaveChanges();
                    if (User != null && User.IsElevated())
                    {
                        if (savetype == 1)
                        {
                            StatusState state = new StatusState(signal.ID, User.Identity.Name);
                            try
                            {
                                state.ChangeStatus(Status.InProgress);
                                // Опресняваме данните за сигнала, за да се актуализира номера от Акстър
                                signal = context
                                    .SIGNALs.AsNoTracking()
                                    .FirstOrDefault(i => i.ID == signal.ID);
                                Logger.InfoFormat(
                                    "Сигнал {0} с ClerkID {1}",
                                    signal.ID,
                                    signal.CLERK_ID
                                );
                                if (signal.ASSOC_SIGNAL_ID != null)
                                {
                                    var parent_signal = context.SIGNALs.Find(
                                        signal.ASSOC_SIGNAL_ID
                                    );
                                    // Имаме асоцииран сигнал, асоциираме и номера от Акстър
                                    signal.CLERK_PARENT_ID = parent_signal.CLERK_ID;

                                    foreach (CLERK_ANSWER cl in parent_signal.CLERK_ANSWER)
                                    {
                                        CLERK_ANSWER lnk = new CLERK_ANSWER()
                                        {
                                            SignalGUID = signal.CLERK_ID,
                                            AnswerGUID = cl.AnswerGUID,
                                            RegistrationNumber = cl.RegistrationNumber,
                                            RegistrationDate = cl.RegistrationDate,
                                            Annotation = cl.Annotation,
                                            StartURL = cl.StartURL,
                                            SIGNAL_ID = signal.ID,
                                            Organization = cl.Organization,
                                            Employee = cl.Employee,
                                            STATUS_ID = cl.STATUS_ID,
                                            StatusChangeBy = cl.StatusChangeBy,
                                            StatusChangeOn = cl.StatusChangeOn,
                                        };

                                        context.CLERK_ANSWER.Add(lnk);

                                        foreach (var f in cl.CLERK_FILES)
                                        {
                                            CLERK_FILE cf = new CLERK_FILE()
                                            {
                                                NAME = f.NAME,
                                                FILE_ID = f.FILE_ID,
                                            };

                                            lnk.CLERK_FILES.Add(cf);
                                        }
                                    }

                                    context.SaveChanges();

                                    try
                                    {
                                        if (parent_signal.STATUS_ID != signal.STATUS_ID)
                                        {
                                            state.ChangeStatus(
                                                parent_signal.STATUS_ID,
                                                "Служебно."
                                            );
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Logger.Error(
                                            "Error changing state for the signal " + signal.ID,
                                            ex
                                        );
                                    }
                                }
                            }
                            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
                            {
                                Exception raise = dbEx;
                                foreach (var validationErrors in dbEx.EntityValidationErrors)
                                {
                                    StringBuilder message = new StringBuilder();
                                    foreach (
                                        var validationError in validationErrors.ValidationErrors
                                    )
                                    {
                                        message.Append(
                                            string.Format(
                                                "{0}:{1}",
                                                validationErrors.Entry.Entity.ToString(),
                                                validationError.ErrorMessage
                                            )
                                        );
                                    }
                                    Logger.ErrorFormat(
                                        "Грешка при смяна на статус и запис на сигнал {0}",
                                        message.ToString()
                                    );
                                    TempData["Title"] = "Грешка при запис";
                                    TempData["Message"] =
                                        "Грешка при запис на отговори към сигнала";
                                    TempData["Type"] = "warning";
                                }
                            }
                            catch (Exception ex)
                            {
                                // Настъпила е грешка при смяна на статуса. Запазваме в TempData, че е настъпила грешка.
                                TempData["Title"] = ControllerRes
                                    .Signal
                                    .SignalController
                                    .AcstreErrorTitle;
                                TempData["Message"] = ControllerRes
                                    .Signal
                                    .SignalController
                                    .AcstreErrorMessage;
                                TempData["Type"] = "warning";
                                Logger.ErrorFormat(
                                    "Грешка при смяна на статус и запис на сигнал {0}",
                                    ex.Message
                                );
                            }
                        }
                    }
                    else
                    {
                        StatusState state = new StatusState(signal.ID, User.Identity.Name);
                        state.ChangeStatus(Status.New);
                    }

                    Logger.Info(
                        "Signal "
                            + signal.ID
                            + " was created; Details: ASSOC_SIGNAL_ID: "
                            + signal.ASSOC_SIGNAL_ID
                            + "; CLERK_PARENT_ID: "
                            + signal.CLERK_PARENT_ID
                    );

                    return RedirectToAction("Details", new { id = signal.ID });
                }
                else
                {
                    ViewBag.CATEGORY_ID = new SelectList(
                        from i in context.CATEGORies
                        where i.SCRIPTs.Where(j => j.FOR_SIGNAL).Count() > 0 && i.EFECTIVE
                        orderby i.POSITION
                        select i,
                        "ID",
                        "LocalizedName.Value"
                    );
                    ViewBag.GPSLOCATION = GPSLOCATION;
                    ViewBag.CATEGORY_SCRIPT_ID = new SelectList(
                        from i in context.CATEGORies
                        join s in context.SCRIPTs on i.ID equals s.CATEGORY_ID
                        where
                            i.SCRIPTs.Where(j => j.FOR_SIGNAL).Count() > 0
                            && i.EFECTIVE
                            && s.EFECTIVE
                            && s.FOR_SIGNAL
                        orderby i.POSITION
                        select new { ID = i.ID * 10000 + s.ID, NAME = i.NAME + "-" + s.NAME },
                        "ID",
                        "NAME"
                    );

                    return View();
                }
            }
            catch (DbEntityValidationException e)
            {
                string errors = "";
                foreach (var eve in e.EntityValidationErrors)
                {
                    errors += String.Format(
                        "Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name,
                        eve.Entry.State
                    );
                    foreach (var ve in eve.ValidationErrors)
                    {
                        errors += String.Format(
                            "- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName,
                            ve.ErrorMessage
                        );
                    }
                }
                Logger.Error($"Грешка при запис на сигнал и валидация {errors}");
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error("Грешка при подаване на сигнал", ex);
                ViewBag.CATEGORY_ID = new SelectList(
                    from i in context.CATEGORies
                    where i.SCRIPTs.Where(j => j.FOR_SIGNAL).Count() > 0 && i.EFECTIVE
                    orderby i.POSITION
                    select i,
                    "ID",
                    "LocalizedName.Value"
                );
                ViewBag.GPSLOCATION = GPSLOCATION;
                ViewBag.CATEGORY_SCRIPT_ID = new SelectList(
                    from i in context.CATEGORies
                    join s in context.SCRIPTs on i.ID equals s.CATEGORY_ID
                    where
                        i.SCRIPTs.Where(j => j.FOR_SIGNAL).Count() > 0
                        && i.EFECTIVE
                        && s.EFECTIVE
                        && s.FOR_SIGNAL
                    orderby i.POSITION
                    select new { ID = i.ID * 10000 + s.ID, NAME = i.NAME + "-" + s.NAME },
                    "ID",
                    "NAME"
                );

                return View();
            }
        }

        [AllowAnonymous]
        public JsonResult GetPolygon(int id)
        {
            var signal = context.SIGNALs.Find(id);

            if (signal.POLYGON != null)
            {
                return Json(signal.POLYGON.AsText(), JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }

        [AllowAnonymous]
        public JsonResult GetPolyline(int id)
        {
            var signal = context.SIGNALs.Find(id);

            if (signal.POLYLINE != null)
            {
                return Json(signal.POLYLINE.AsText(), JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }

        [AllowAnonymous]
        public JsonResult GetLink(int? id)
        {
            UrlHelper u = new UrlHelper(this.ControllerContext.RequestContext);
            string action = u.Action("Details", "Signal", new { ID = id });
            action = SystemSettings.Settings.SERVER_URL + action;
            return Json(action, JsonRequestBehavior.AllowGet);
        }

        // GET: Message/Delete/5
        [Authorize(Roles = Utils.InfoCenterRoles._Administrator)]
        public ActionResult Delete(int id)
        {
            var model = _signalService.GetDeleteModel(id);
            return View(model);
        }

        // POST: Message/Delete/5
        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles._Administrator)]
        public ActionResult Delete(SignalDeleteModel model)
        {
            try
            {
                _signalService.Delete(model.Id);
                Success($"Сигнал {model.Id} е изтрит");
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                Danger(ex.Message);
                return View();
            }
        }

        //
        // GET: /Signal/Edit/5
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public ActionResult Edit(int id)
        {
            SIGNAL signal = context.SIGNALs.Find(id);
            if (signal.STATUS_ID == States.Status.New || User.IsAdminGroup())
            {
                if (signal.LocationType == 0)
                {
                    ViewBag.CATEGORY_ID = new SelectList(
                        from i in context.CATEGORies
                        where i.SCRIPTs.Where(j => j.FOR_SIGNAL).Count() > 0 && i.EFECTIVE
                        orderby i.POSITION
                        select i,
                        "ID",
                        "LocalizedName.Value",
                        signal.CATEGORY_ID
                    );
                }
                else
                {
                    ViewBag.CATEGORY_ID = new SelectList(
                        from i in context.CATEGORies
                        where i.SCRIPTs.Where(j => j.FOR_WITHOUT_ADDRESS).Count() > 0 && i.EFECTIVE
                        orderby i.POSITION
                        select i,
                        "ID",
                        "LocalizedName.Value",
                        signal.CATEGORY_ID
                    );
                }

                ViewBag.GPSLOCATION = String.Format(
                    "{0},{1}",
                    signal.LOCATION.Latitude,
                    signal.LOCATION.Longitude
                );
                ViewBag.DISTRICT_ID = new SelectList(
                    context.DISTRICTs.Where(i =>
                        i.DISTRICT_TYPE.CODE == "DISTRICT" && i.EFECTIVE == true
                    ),
                    "ID",
                    "LocalizedName.VALUE",
                    signal.DISTRICT_ID
                );

                ViewBag.CRITICAL_ID = new SelectList(
                    context.SEVERITies,
                    "ID",
                    "VALUE",
                    signal.CRITICAL_ID
                );
                ViewBag.FREQUENCY_ID = new SelectList(
                    context.SEVERITies,
                    "ID",
                    "VALUE",
                    signal.FREQUENCY_ID
                );
                ViewBag.RELIABILITY_ID = new SelectList(
                    context.SEVERITies,
                    "ID",
                    "VALUE",
                    signal.RELIABILITY_ID
                );
                ;
                return View(signal);
            }
            else
            {
                return View("NotAuthorized");
            }
        }

        //
        // POST: /Signal/Edit/5

        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        [ValidateInput(false)]
        public ActionResult Edit(
            SIGNAL signal,
            string results,
            string GPSLOCATION,
            IEnumerable<HttpPostedFileBase> files
        )
        {
            if (ModelState.IsValid)
            {
                var dbSignal = context.SIGNALs.Find(signal.ID);
                int originalCategoryID = dbSignal.CATEGORY_ID;
                int? originalScriptID = dbSignal.SCRIPT_ID;

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                QuestionnaireViewModel questionnaireViewModel =
                    serializer.Deserialize<QuestionnaireViewModel>(results);

                if (files != null)
                {
                    foreach (var file in files)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            IMAGE img = new IMAGE();
                            img.FILENAME = Path.GetFileName(file.FileName);
                            MemoryStream target = new MemoryStream();
                            file.InputStream.CopyTo(target);
                            img.DATA = target.ToArray();
                            img.CONTENT_TYPE = file.ContentType;
                            img.DESCRIPTION = questionnaireViewModel
                                .vm.images.Where(i => file.FileName.EndsWith(i.imageFile.name))
                                .FirstOrDefault()
                                .imageDescription;
                            dbSignal.IMAGEs.Add(img);
                        }
                    }
                }

                dbSignal.SUBMITTER = signal.SUBMITTER;
                dbSignal.NAME = signal.NAME;
                dbSignal.DESCRIPTION = signal.DESCRIPTION;
                dbSignal.FREQUENCY_ID = signal.FREQUENCY_ID;
                dbSignal.RELIABILITY_ID = signal.RELIABILITY_ID;
                dbSignal.CRITICAL_ID = signal.CRITICAL_ID;

                if (dbSignal.LocationType == 0)
                {
                    dbSignal.DISTRICT_ID = signal.DISTRICT_ID;

                    dbSignal.NEIGHBOURHOOD = signal.NEIGHBOURHOOD;
                    dbSignal.RESIDENTIAL_DISTRICT = signal.RESIDENTIAL_DISTRICT;
                    dbSignal.STREET = signal.STREET;
                    dbSignal.STREET_NO = signal.STREET_NO;
                    dbSignal.CITY = signal.CITY;
                    dbSignal.FLOOR = signal.FLOOR;
                    dbSignal.ENTRANCE = signal.ENTRANCE;
                    dbSignal.BUILDING_NO = signal.BUILDING_NO;
                    dbSignal.APARTMENT = signal.APARTMENT;
                }

                dbSignal.CATEGORY_ID = signal.CATEGORY_ID;
                dbSignal.SCRIPT_ID = signal.SCRIPT_ID ?? dbSignal.SCRIPT_ID;
                dbSignal.ASSOC_SIGNAL_ID = signal.ASSOC_SIGNAL_ID;
                var script = context.SCRIPTs.Find(signal.SCRIPT_ID);

                if (dbSignal.ASSOC_SIGNAL_ID != null)
                {
                    // Имаме асоцииран сигнал, асоциираме и номера от Акстър
                    var parent_signal = context.SIGNALs.Find(dbSignal.ASSOC_SIGNAL_ID);
                    dbSignal.CLERK_PARENT_ID = dbSignal.ParentSignal.CLERK_ID;
                }
                else
                {
                    // Нямаме асоцииран сигнал, за всеки случай изчистваме номера от Акстър
                    dbSignal.CLERK_PARENT_ID = null;
                }

                if (
                    questionnaireViewModel.progress != null
                    && questionnaireViewModel.progress.Count() > 0
                )
                {
                    var survey = new Survey();
                    survey.StartDateTime = DateTime.Now;
                    survey.EndDateTime = DateTime.Now;

                    string fullCode = string.Empty;
                    foreach (Question question in questionnaireViewModel.progress)
                    {
                        var answer = new Survey_Answer();
                        answer.Number = question.index;
                        answer.Question = question.question;
                        answer.Answer = question.answer;
                        answer.modifier = question.modifier;
                        if (question.identifier != null && question.identifier.Trim().Length > 0)
                        {
                            fullCode += "." + question.identifier;
                        }
                        survey.Survey_Answer.Add(answer);
                    }
                    survey.Identifier = script.MARK + fullCode;
                    survey.SIGNAL_ID = signal.ID;

                    context.Surveys.Add(survey);
                    dbSignal.HasSurvey = true;
                }
                else
                {
                    if (
                        originalCategoryID == signal.CATEGORY_ID
                        && originalScriptID == signal.SCRIPT_ID
                    )
                    {
                        // Няма промяна в категория/ скрипт
                    }
                    else
                    {
                        // Има промяна - значи нямаме въпросник
                        dbSignal.HasSurvey = false;
                    }
                }

                context.SaveChanges();

                return RedirectToAction("Details", new { id = dbSignal.ID });
            }
            else
            {
                ViewBag.CRITICAL_ID = new SelectList(
                    context.SEVERITies,
                    "ID",
                    "VALUE",
                    signal.CRITICAL_ID
                );
                ViewBag.FREQUENCY_ID = new SelectList(
                    context.SEVERITies,
                    "ID",
                    "VALUE",
                    signal.FREQUENCY_ID
                );
                ;
                ViewBag.RELIABILITY_ID = new SelectList(
                    context.SEVERITies,
                    "ID",
                    "VALUE",
                    signal.RELIABILITY_ID
                );
                ;
                return View();
            }
        }

        public FileContentResult Export(string exportMenu, int signalID)
        {
            Logger.Info("Exporting signal " + signalID + " to " + exportMenu);

            FileContentResult file_result = null;
            var signal = context.SIGNALs.Find(signalID);

            try
            {
                if (exportMenu == "xml")
                {
                    var signalXML = signal.ToXML(SystemSettings.Settings.SERVER_URL);
                    file_result = File(Encoding.UTF8.GetBytes(signalXML), "text/xml", "signal.xml");
                }
                if (exportMenu == "excel")
                {
                    var signalXLSX = signal.toExcel(false, SystemSettings.Settings.SERVER_URL);
                    file_result = File(
                        signalXLSX,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "signal.xlsx"
                    );
                }
                if (exportMenu == "csv")
                {
                    var signalCSV = signal.toExcel(true, SystemSettings.Settings.SERVER_URL);
                    file_result = File(signalCSV, "text/csv", "signal.csv");
                }
                if (exportMenu == "html")
                {
                    var signalHTML = Encoding.UTF8.GetBytes(
                        XsltTransformation.Transform(
                            signal.ToXML(SystemSettings.Settings.SERVER_URL),
                            System.IO.File.ReadAllText(
                                System.Web.HttpContext.Current.Request.MapPath(
                                    "~/Schema/signal.xslt"
                                )
                            )
                        )
                    );
                    file_result = File(signalHTML, "text/html", "signal.html");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Error exporting signal " + signalID + " to " + exportMenu, ex);
                throw;
            }

            Logger.Info("Finished the export of signal " + signalID + " to " + exportMenu);
            return file_result;
        }

        public JsonResult Subscribe(bool Status, int SignalID)
        {
            bool result = false;
            try
            {
                var userid = WebSecurity.GetUserId(User.Identity.Name);
                var subscription = context
                    .SUBSCRIPTIONs.Where(i => i.SIGNAL_ID == SignalID && i.UserID == userid)
                    .SingleOrDefault();
                if (Status)
                {
                    if (subscription == null)
                    {
                        subscription = new SUBSCRIPTION();
                        subscription.SIGNAL_ID = SignalID;
                        subscription.UserID = WebSecurity.GetUserId(User.Identity.Name);
                        context.SUBSCRIPTIONs.Add(subscription);
                        context.SaveChanges();
                    }
                }
                else
                {
                    if (subscription != null)
                    {
                        context.SUBSCRIPTIONs.Remove(subscription);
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

        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public JsonResult RejectAnswer(int id)
        {
            if (!SystemSettings.Settings.PREVIEW_ANSWERS)
                return Json(null);

            try
            {
                var ans = context.CLERK_ANSWER.Find(id);

                if (ans.STATUS_ID == AnswerStatus.Rejected)
                {
                    return Json(false);
                }

                DateTime StatusChangeOn = DateTime.Now;

                if (ans != null)
                {
                    ans.STATUS_ID = AnswerStatus.Rejected;
                    ans.StatusChangeBy = User.Identity.Name;
                    ans.StatusChangeOn = StatusChangeOn;
                    context.SaveChanges();
                }
                Logger.Info("Agent " + User.Identity.Name + " has reject answer " + id);

                bool log = false;
                try
                {
                    var checkSignal = (
                        from i in context.SIGNALs
                        where i.ASSOC_SIGNAL_ID == ans.SIGNAL_ID
                        select i.ID
                    ).ToList();

                    var list = (
                        from i in context.CLERK_ANSWER
                        where i.AnswerGUID == ans.AnswerGUID && i.ID != id
                        select i
                    ).ToList();

                    foreach (var a in list)
                    {
                        if (checkSignal.Contains(a.SIGNAL_ID))
                        {
                            log = true;

                            a.STATUS_ID = AnswerStatus.Rejected;
                            a.StatusChangeBy = User.Identity.Name;
                            a.StatusChangeOn = StatusChangeOn;
                            context.SaveChanges();
                            Logger.Info(
                                "Answer status for the signal "
                                    + a.SIGNAL_ID
                                    + " linked to "
                                    + ans.SIGNAL_ID
                                    + " for answer "
                                    + id
                                    + " with clerk number "
                                    + ans.AnswerGUID
                                    + " was changed to reject."
                            );
                        }
                    }
                }
                catch (Exception e)
                {
                    Logger.Error(
                        "Error changing answer's status for the signals linked to "
                            + ans.SIGNAL_ID
                            + " for answer "
                            + id
                            + " with clerk number "
                            + ans.AnswerGUID
                            + " to reject",
                        e
                    );
                }

                if (log)
                    Logger.Info(
                        "Answer status for all tha answers linked to signal "
                            + ans.SIGNAL_ID
                            + " for answer "
                            + id
                            + " with clerk number "
                            + ans.AnswerGUID
                            + " was changed to reject."
                    );

                var check =
                    from i in context.CLERK_ANSWER
                    where i.SIGNAL_ID == ans.SIGNAL_ID && i.STATUS_ID == AnswerStatus.Аpproved
                    select i;

                if (!check.Any())
                {
                    StatusState state = new StatusState(ans.SIGNAL_ID, "Оператор");
                    state.ChangeStatus(Status.AwaitingResponse, "Очакващ отговор");
                }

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
                var ans = context.CLERK_ANSWER.Find(id);

                if (ans.STATUS_ID == AnswerStatus.Аpproved)
                {
                    return Json(false);
                }

                DateTime StatusChangeOn = DateTime.Now;
                if (ans != null)
                {
                    ans.STATUS_ID = AnswerStatus.Аpproved;
                    ans.StatusChangeBy = User.Identity.Name;
                    ans.StatusChangeOn = StatusChangeOn;
                    context.SaveChanges();
                }
                Logger.Info("Agent " + User.Identity.Name + " has approved answer " + id);

                bool log = false;
                try
                {
                    var checkSignal = (
                        from i in context.SIGNALs
                        where i.ASSOC_SIGNAL_ID == ans.SIGNAL_ID
                        select i.ID
                    ).ToList();

                    var list = (
                        from i in context.CLERK_ANSWER
                        where i.AnswerGUID == ans.AnswerGUID && i.ID != id
                        select i
                    ).ToList();

                    foreach (var a in list)
                    {
                        if (checkSignal.Contains(a.SIGNAL_ID))
                        {
                            log = true;

                            a.STATUS_ID = AnswerStatus.Аpproved;
                            a.StatusChangeBy = User.Identity.Name;
                            a.StatusChangeOn = StatusChangeOn;
                            context.SaveChanges();
                            Logger.Info(
                                "Answer status for the signal "
                                    + a.SIGNAL_ID
                                    + " linked to "
                                    + ans.SIGNAL_ID
                                    + " for answer "
                                    + id
                                    + " with clerk number "
                                    + ans.AnswerGUID
                                    + " was changed to approve."
                            );
                        }
                    }
                }
                catch (Exception e)
                {
                    Logger.Error(
                        "Error changing answer's status for the signals linked to "
                            + ans.SIGNAL_ID
                            + " for answer "
                            + id
                            + " with clerk number "
                            + ans.AnswerGUID
                            + " to approve",
                        e
                    );
                }

                if (log)
                    Logger.Info(
                        "Answer status for all tha answers linked to signal "
                            + ans.SIGNAL_ID
                            + " for answer "
                            + id
                            + " with clerk number "
                            + ans.AnswerGUID
                            + " was changed to approve."
                    );

                StatusState state = new StatusState(ans.SIGNAL_ID, User.Identity.Name);
                state.ChangeStatus(Status.Resolved, "Получено уведомление");

                return Json(true);
            }
            catch (Exception ex)
            {
                Logger.Error("Error approving answer " + id, ex);
                return Json(null);
            }
        }

        /// <summary>
        /// Изпращане на сигнал към Акстър без да променяме статуса на сигнала
        /// </summary>
        /// <param name="id">Id на сигнал</param>
        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public JsonResult SendToAcstre(int id)
        {
            var signal = context
                .SIGNALs.Include("UserProfile")
                .Where(i => i.ID == id)
                .FirstOrDefault();
            string clerkNumber = null;

            if (String.IsNullOrEmpty(signal.CLERK_NUMBER))
            {
                if (SystemSettings.Settings.ACSTRE_INTEGRATION)
                {
                    if (signal.DISTRICT == null)
                    {
                        Logger.Info($"За сигнал {id} липсва DISTRICT");
                        return Json(null);
                    }

                    if (signal.ASSOC_SIGNAL_ID != null)
                    {
                        var parent_signal = context.SIGNALs.Find(signal.ASSOC_SIGNAL_ID);
                        // Имаме асоцииран сигнал, асоциираме и номера от Акстър
                        signal.CLERK_PARENT_ID = parent_signal.CLERK_ID;
                        context.SaveChanges();
                    }

                    try
                    {
                        bool good = false;
                        Logger.Info($"Creating document in Acstre for signal {id}");

                        string SignalType = "Unknown";

                        var scriptMark = context.SCRIPTs.Find(signal.SCRIPT_ID).MARK;

                        Survey survey = null;
                        if (signal.HasSurvey)
                        {
                            survey = signal
                                .Surveys.OrderByDescending(i => i.StartDateTime)
                                .FirstOrDefault();

                            if (survey == null)
                            {
                                SignalType = scriptMark;
                            }
                            else
                            {
                                SignalType = survey.Identifier;
                            }
                        }
                        else
                        {
                            SignalType = signal.SCRIPT.MARK;
                        }

                        Logger.Info($"SignalType for signal {id} is {SignalType}");

                        using (CallRegistrationService crs = new CallRegistrationService())
                        {
                            Logger.Info($"Creating SOSignal signal {id}");
                            SOSignal aSignal = new SOSignal();

                            Logger.Info($"Calculating UseDistrict for signal {id}");
                            Logger.Info(
                                $"SCRIPT.MODIFIER for signal {id} is  {signal.SCRIPT.MODIFIER}"
                            );

                            if (
                                signal.SCRIPT.MODIFIER != null
                                && signal.SCRIPT.MODIFIER.Equals("district")
                            )
                            {
                                aSignal.UseDistrict = true;
                                Logger.Info($"UseDistrict for signal {id} is set to true");
                            }
                            else
                            {
                                if (survey != null)
                                {
                                    aSignal.UseDistrict = survey
                                        .Modifiers.Where(i => i == "district")
                                        .Any();
                                    Logger.Info(
                                        $"Survey.Modifiers for signal {id} is  {survey.Modifiers.Where(i => i == "district").Any()}"
                                    );
                                    Logger.Info(
                                        $"UseDistrict for signal {id} is set to {survey.Modifiers.Where(i => i == "district").Any()}"
                                    );
                                }
                                else
                                {
                                    aSignal.UseDistrict = false;
                                    Logger.Info($"UseDistrict for signal {id} is set to false");
                                }
                            }
                            aSignal.CallerName = signal.SUBMITTER.NAME;
                            aSignal.CallerLocation = string.Empty;
                            aSignal.CallerAddress = string.Empty;
                            aSignal.CallerEmail = signal.SUBMITTER.EMAIL;
                            aSignal.CallerPhone = signal.SUBMITTER.PHONE;
                            aSignal.CallerID = string.Empty;
                            aSignal.SignalType = SignalType;
                            aSignal.SignalSubject = signal.NAME;
                            aSignal.CallCenterID = signal.ID.ToString();
                            aSignal.ParentDocumentGUID = signal.CLERK_PARENT_ID;
                            aSignal.OfficerName = User.Identity.Name;

                            Logger.Info($"Creating SignalAddress signal {id}");

                            AcstreWebReference.SignalAddress sa =
                                new AcstreWebReference.SignalAddress();
                            sa.Location = signal.CITY;
                            sa.District = signal.DISTRICT.NAME;
                            sa.Residental = signal.NEIGHBOURHOOD;
                            sa.Neighborhood = signal.RESIDENTIAL_DISTRICT;
                            sa.Street = signal.STREET;
                            sa.StreetNumber = signal.STREET_NO;
                            sa.Block = signal.BUILDING_NO;
                            sa.Entrance = signal.ENTRANCE;
                            sa.Floor = signal.FLOOR;
                            sa.Apartment = signal.APARTMENT;

                            aSignal.Address = sa;
                            RegisteredDocument regDoc = crs.RegisterCall(aSignal);

                            if (regDoc != null)
                            {
                                try
                                {
                                    good = true;
                                    Logger.Info(
                                        $"Document with number {regDoc.RegistrationNumber} was created for signal {id}"
                                    );
                                    //Променям статуса чак тук за да съм сигурен, че е регистриран сигнала в Акстър. Иначе new.
                                    // signal.STATUS_ID = Status.InProgress;
                                    signal.CLERK_ID = regDoc.GUID;
                                    signal.CLERK_LINK = regDoc.StartURL;
                                    signal.CLERK_NUMBER = regDoc.RegistrationNumber;
                                    signal.CLERK_DATE = regDoc.RegistrationDate;
                                    context.SaveChanges();
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error(
                                        $"Problem saving record for document for signal {id}",
                                        ex
                                    );
                                }
                            }
                            else
                            {
                                good = false;
                                signal.STATUS_ID = Status.New;
                                context.SaveChanges();
                                Logger.Error($"Problem for creating document for signal {id}");
                            }

                            if (good)
                            {
                                try
                                {
                                    int res = 0;
                                    bool ss = false;

                                    FileDescription fdSignalHTML = new FileDescription();
                                    fdSignalHTML.DocumentGUID = regDoc.GUID;
                                    fdSignalHTML.Name = "Signal.html";

                                    fdSignalHTML.Content = Encoding.UTF8.GetBytes(
                                        XsltTransformation.Transform(
                                            signal.ToXML(SystemSettings.Settings.SERVER_URL),
                                            System.IO.File.ReadAllText(
                                                System.Web.HttpContext.Current.Request.MapPath(
                                                    "~/Schema/signal.xslt"
                                                )
                                            )
                                        )
                                    );

                                    crs.AttachFile(fdSignalHTML, out res, out ss);
                                    if (ss)
                                    {
                                        Logger.Info(
                                            $"SignalHTML was attached to the document {regDoc.RegistrationNumber} for the signal {id}"
                                        );
                                    }
                                    else
                                    {
                                        Logger.Error(
                                            $"Problem {res} with attaching SignalHTML to the document {regDoc.RegistrationNumber} for the signal {id}"
                                        );
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error(
                                        $"Error attaching SignalHTML to document {regDoc.RegistrationNumber} for signal {id}",
                                        ex
                                    );
                                }

                                try
                                {
                                    if (signal.IMAGEs.Any())
                                    {
                                        foreach (IMAGE img in signal.IMAGEs)
                                        {
                                            FileDescription fd = new FileDescription();
                                            fd.DocumentGUID = regDoc.GUID;
                                            string extension = Path.GetExtension(img.FILENAME);
                                            if (String.IsNullOrEmpty(extension))
                                            {
                                                if (img.CONTENT_TYPE.ToLower() == "image/jpeg")
                                                {
                                                    fd.Name = img.FILENAME + ".jpeg";
                                                }
                                            }
                                            else
                                            {
                                                fd.Name = img.FILENAME;
                                            }
                                            fd.Content = img.DATA;

                                            int result = 0;
                                            bool ss = true;

                                            crs.AttachFile(fd, out result, out ss);
                                            if (ss)
                                            {
                                                Logger.Info(
                                                    $"Image {img.FILENAME} was attached to the document {regDoc.RegistrationNumber} for the signal {id}"
                                                );
                                            }
                                            else
                                            {
                                                Logger.Error(
                                                    $"Problem {result} with attaching image {img.FILENAME} to the document {regDoc.RegistrationNumber} for the signal {id}"
                                                );
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error(
                                        $"Error attaching images to document {regDoc.RegistrationNumber} for signal {id}",
                                        ex
                                    );
                                }
                                clerkNumber = signal.CLERK_NUMBER;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        signal.STATUS_ID = Status.New;
                        context.SaveChanges();
                        Logger.Error($"Error creating document in Acstre for signal {id}", ex);
                        throw;
                    }
                }
                else
                {
                    return Json(null);
                }
            }
            else
            {
                Logger.Error($"Сигнал {id} вече има получен деловоден номер");
                clerkNumber = null;
            }

            return Json(clerkNumber);
        }
    }

    public class QuestionnaireViewModel
    {
        public List<Question> progress { get; set; }
        public Vm vm { get; set; }
    }

    public class ImageFile
    {
        public int size { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string path { get; set; }
        public string lastModifiedDate { get; set; }
        public string mozFullPath { get; set; }
    }

    public class FileData
    {
        public ImageFile file { get; set; }
        public string dataURL { get; set; }

        public byte[] Data
        {
            get
            {
                if (String.IsNullOrWhiteSpace(dataURL))
                {
                    return null;
                }
                else
                {
                    var base64Data = Regex
                        .Match(dataURL, @"data:(?<type>.+?),(?<data>.+)")
                        .Groups["data"]
                        .Value;
                    var binData = Convert.FromBase64String(base64Data);
                    return binData;
                }
            }
        }
    }

    public class ImageBinary { }

    public class Image
    {
        public string Name { get; set; }
        public ImageFile imageFile { get; set; }
        public FileData fileData { get; set; }
        public string imageObjectURL { get; set; }
        public ImageBinary imageBinary { get; set; }
        public string imageAuthor { get; set; }
        public string imageDescription { get; set; }
        public int fileSize { get; set; }
        public string fileSizeHuman { get; set; }
        public string firstBytes { get; set; }
    }

    public class Vm
    {
        public List<Image> images { get; set; }
        public int totalSize { get; set; }
    }
}
