using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Models;
using Kontrax.InfoCenter.Portal.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity.Spatial;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity.SqlServer;
using System.Globalization;
using System.Web.UI;
using OfficeOpenXml;
using System.Transactions;
using WebMatrix.WebData;
using System.Drawing;
using System.IO;
using Microsoft.Ajax.Utilities;
using Kontrax.InfoCenter.Models;
using Kontrax.InfoCenter.DAL.Resources;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class ReportController : BaseController
    {
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public JsonResult GetAdditionalInformation(int script)
        {
            var info = context.SCRIPTs.Find(script).ADDITIONAL_INFORMATION;

            return Json(info, JsonRequestBehavior.AllowGet);
        }

        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public JsonResult GetResponsibleEntity(int script)
        {
            var info = context.SCRIPTs.Find(script).RESPONSIBLE_ENTITY;

            return Json(info, JsonRequestBehavior.AllowGet);
        }

        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public JsonResult GetContactInformation(int script)
        {
            var info = context.SCRIPTs.Find(script).CONTACT_INFORMATION;

            return Json(info, JsonRequestBehavior.AllowGet);
        }

        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public JsonResult GetScriptModifier(int script)
        {

            var q = context.SCRIPTs.Find(script).MODIFIER;

            bool modifier = false;
            if (q != null)
                modifier = q.Equals("district");

            return Json(modifier, JsonRequestBehavior.AllowGet);
        }

        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRolesAndDistrict)]
        public ActionResult FindSignal()
        {
            ViewBag.StatusID = new SelectList(context.STATUS, "ID", "NAME");
            ViewBag.AnswerStatusID = new SelectList(context.ANSWER_STATUS, "ID", "NAME");
            ViewBag.HistoryStateID = new SelectList(context.STATUS, "ID", "NAME");
            ViewBag.FeedbackID = new SelectList(new FeedbackSearchModel[] { new FeedbackSearchModel(0, "Доволен"), new FeedbackSearchModel(1, "Неутрален"), new FeedbackSearchModel(2, "Недоволен") }, "ID", "Name");

            ViewBag.LocationID = new SelectList(new List<IDName>() { new IDName(0, "С Местоположение"), new IDName(1, "Без местоположение") }, "ID", "NAME");
            ViewBag.Channel = new SelectList(new List<IDName>() { new IDName(0, "Web"), new IDName(1, "Мобилно приложение") }, "ID", "NAME");

            ViewBag.CATEGORYID = new SelectList(
                                        from i in context.CATEGORies
                                        where i.SCRIPTs.Where(j => (j.FOR_SIGNAL || j.FOR_WITHOUT_ADDRESS)).Count() > 0
                                        orderby i.POSITION
                                        select i,
                                        "ID", "LocalizedName.Value");

            var model = new SignalSearchModel();

            var today = DateTime.Today;
            model.StartDate = new DateTime(today.Year, today.Month, 1, 0, 0, 0);
            model.EndDate = new DateTime(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month), 23, 59, 59);
            if (User.IsDistrict())
            {
                using (Kontrax.InfoCenter.Portal.Models.UsersContext ucontext = new Kontrax.InfoCenter.Portal.Models.UsersContext())
                {
                    var user = ucontext.UserProfiles.Find(WebSecurity.GetUserId(User.Identity.Name));
                    ViewBag.DistrictID = new SelectList(context.DISTRICTs.Where(i => i.DISTRICT_TYPE.CODE == "DISTRICT" && i.ID == user.DistrictId), "ID", "LocalizedName.VALUE", null);
                    ViewBag.UserDistrictID = user.DistrictId;
                }
            }
            else
            {
                ViewBag.DistrictID = new SelectList(context.DISTRICTs.Where(i => i.DISTRICT_TYPE.CODE == "DISTRICT"), "ID", "LocalizedName.VALUE", null);
            }
            ViewBag.TownID = new SelectList(context.DISTRICTs.Where(i => i.DISTRICT_TYPE.CODE == "TOWN"), "ID", "LocalizedName.VALUE", null);
            return View(model);
        }


        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public ActionResult FindInfoRequest()
        {
            ViewBag.StatusID = new SelectList(context.STATUS, "ID", "NAME");

            ViewBag.CATEGORYID = new SelectList(
                                    from i in context.CATEGORies
                                    where i.SCRIPTs.Where(j => j.FOR_INFO_REQUEST).Count() > 0
                                    orderby i.POSITION
                                    select i,
                                    "ID", "LocalizedName.VALUE");

            var model = new InfoRequestSearchModel();

            var today = DateTime.Today;
            model.StartDate = new DateTime(today.Year, today.Month, 1, 0, 0, 0);
            model.EndDate = new DateTime(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month), 23, 59, 59);
            return View(model);
        }

        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public ActionResult FindPetition()
        {
            ViewBag.StatusID = new SelectList(context.PETITION_STATUS, "ID", "NAME");
            ViewBag.HistoryStateID = new SelectList(context.PETITION_STATUS, "ID", "NAME");
            ViewBag.AnswerStatusID = new SelectList(context.ANSWER_STATUS, "ID", "NAME");
            ViewBag.CATEGORYID = new SelectList(
                                        from i in context.CATEGORies
                                        where i.SCRIPTs.Where(j => j.FOR_PETITION).Count() > 0
                                        orderby i.POSITION
                                        select i,
                                        "ID", "LocalizedName.Value");


            var model = new PetitionSearchModel();

            var today = DateTime.Today;
            model.StartDate = new DateTime(today.Year, today.Month, 1, 0, 0, 0);
            model.EndDate = new DateTime(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month), 23, 59, 59);
            return View(model);
        }

        [HttpPost]
        public JsonResult FindInfoRequestJson(string model, int page, int rows, string sidx, string sord)
        {
            InfoRequestSearchModel InfoRequestModel = (InfoRequestSearchModel)JsonConvert.DeserializeObject(model, typeof(InfoRequestSearchModel),

             new JsonConverter[] { new JSONCustomDateConverter("dd.MM.yyyy") }
             );
            List<INFO_REQUEST> searchResult = Search(InfoRequestModel);

            //int rowstart = (page * rows + 1) - rows;
            int rowstart = (page * rows) - rows;
            int rowend = page * rows;

            string sortExpression = string.Empty;
            if (!String.IsNullOrEmpty(sidx))
            {
                sortExpression = sidx + " " + sord;
            }
            else
            {
                //sord = "id " + sord;
                sortExpression = "TIMESTAMP asc";
            }

            var localizedCategories = (from i in context.CATEGORies.ToList()
                                       select new
                                       {
                                           ID = i.ID,
                                           LocalizedName = i.LocalizedName.VALUE
                                       }).ToList();
            var localizedScripts = (from i in context.SCRIPTs.ToList()
                                    select new
                                    {
                                        ID = i.ID,
                                        LocalizedName = i.LocalizedName.VALUE
                                    }).ToList();

            var records = (from s in searchResult
                           select new
                           {
                               ID = s.ID,
                               NAME = s.NAME,
                               DESCRIPTION = s.DESCRIPTION,
                               TIMESTAMP = s.TIMESTAMP,
                               SUBMITTER = s.SUBMITTER.NAME,
                               SUBMITTER_PHONE = s.SUBMITTER.PHONE,
                               EMAIL = s.SUBMITTER.EMAIL,
                               CATEGORY = localizedCategories.Where(i => i.ID == s.CATEGORY_ID).FirstOrDefault().LocalizedName, //s.CATEGORY.LocalizedName.VALUE,
                               CATEGORY_POSITION = s.CATEGORY.POSITION,
                               SCRIPT = s.SCRIPT_ID != null ? localizedScripts.Where(i => i.ID == s.SCRIPT_ID).FirstOrDefault().LocalizedName : "", //s.SCRIPT.LocalizedName.VALUE,
                               STATUS = s.STATUS.NAME
                           }).OrderBy(sortExpression).Skip(rowstart).Take(rows);


            var jsonData = new
            {
                total = (searchResult.Count > 0 ? (searchResult.Count + rows - 1) / rows : 1),
                page = page,
                records = searchResult.Count,
                rows = records
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        private List<INFO_REQUEST> Search(InfoRequestSearchModel model)
        {
            IQueryable<INFO_REQUEST> all_signals;
            List<INFO_REQUEST> templist = new List<INFO_REQUEST>();

            if (!model.ID.HasValue)
            {
                if (model.SearchBy != null)
                {
                    TimeSpan tm = new TimeSpan(23, 59, 59);
                    model.EndDate = model.EndDate.Add(tm);
                }

                all_signals = from i in context.INFO_REQUEST
                              where i.TIMESTAMP >= model.StartDate && i.TIMESTAMP <= model.EndDate
                              && (!model.CategoryID.HasValue || i.CATEGORY_ID == model.CategoryID)
                              && (model.StatusID == null || i.STATUS_ID == model.StatusID)
                              && (String.IsNullOrEmpty(model.SubmitterEmail) || i.SUBMITTER.EMAIL == null || i.SUBMITTER.EMAIL.Contains(model.SubmitterEmail))
                              && (String.IsNullOrEmpty(model.SubmitterPhone) || i.SUBMITTER.PHONE == null || i.SUBMITTER.PHONE.Contains(model.SubmitterPhone))
                              && (String.IsNullOrEmpty(model.Name) || i.NAME.Contains(model.Name) || i.DESCRIPTION.Contains(model.Name))
                              && (String.IsNullOrEmpty(model.SubmitterName) || i.SUBMITTER.NAME.Contains(model.SubmitterName))
                              select i;
                templist = all_signals.ToList();
            }
            else
            {
                all_signals = from i in context.INFO_REQUEST
                              where (!model.ID.HasValue || i.ID == model.ID)
                              select i;
                templist = all_signals.ToList();
            }

            if (model.CategoryID != null)
            {
                var signals = from i in templist
                              where (model.ScriptID == 0 || i.SCRIPT_ID == model.ScriptID)
                              select i;

                return signals.ToList();
            }

            return templist;
        }

        public JsonResult FindNearestSignalsJson(string location, int? signalId = null)
        {
            if (location != null && location.Trim().Length > 0)
            {
                SignalSearchModel signalModel = new SignalSearchModel();
                signalModel.Location = location;
                signalModel.EndDate = DateTime.Now;
                signalModel.StartDate = signalModel.EndDate.AddDays(-SystemSettings.Settings.NEAREST_SIGNAL_TIME);
                signalModel.Distance = SystemSettings.Settings.NEAR_DISTANCE;
                signalModel.SearchBy = "LOCATION";

                var points = (from i in Search(signalModel)
                              where i.ASSOC_SIGNAL_ID == null && i.CLERK_ID != null && i.STATUS.CODE != "Closed"
                              select new SimpleSignalModel
                              {
                                  Lat = i.LOCATION.Latitude.Value,
                                  Lng = i.LOCATION.Longitude.Value,
                                  Name = i.NAME,
                                  ID = i.ID,
                                  Category = i.CATEGORY.LocalizedName.VALUE,
                                  Distance = (int)(i.LOCATION.Distance(signalModel.Point) ?? 0)
                              }).OrderBy(i => i.Distance).Take(10).ToList();

                if (signalId.HasValue)
                {
                    var signal = context.SIGNALs.Find(signalId);
                    if (signal != null && signal.ASSOC_SIGNAL_ID != null && !points.Any(i => i.ID == signal.ASSOC_SIGNAL_ID))
                    {
                        var i = context.SIGNALs.Find(signal.ASSOC_SIGNAL_ID);
                        points.Insert(0, new SimpleSignalModel()
                        {
                            Lat = i.LOCATION.Latitude.Value,
                            Lng = i.LOCATION.Longitude.Value,
                            Name = i.NAME,
                            ID = i.ID,
                            Category = i.CATEGORY.LocalizedName.VALUE,
                            Distance = (int)(i.LOCATION.Distance(signalModel.Point) ?? 0)
                        });
                    }
                }

                return Json(points, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }

        [Authorize(Roles = "Administrator, Operator,Superuser,District")]
        [HttpPost]
        public JsonResult FindSignalJson(string model, int page, int rows, string sidx, string sord)
        {
            Logger.Info("Search for " + User.Identity.Name + " params: " + model);

            SignalSearchModel signalModel = (SignalSearchModel)JsonConvert.DeserializeObject(model, typeof(SignalSearchModel),

             new JsonConverter[] { new JSONCustomNullDateConverter("dd.MM.yyyy"), new JSONCustomDateConverter("dd.MM.yyyy") }
             );
            List<SIGNAL> searchResult = Search(signalModel);

            //int rowstart = (page * rows + 1) - rows;
            int rowstart = (page * rows) - rows;
            int rowend = page * rows;

            string sortExpression = string.Empty;
            if (!String.IsNullOrEmpty(sidx))
            {
                sortExpression = sidx + " " + sord;
            }
            else
            {
                //sord = "id " + sord;
                sortExpression = "TIMESTAMP asc";
            }

            var localizedCategories = (from i in context.CATEGORies.ToList()
                                       select new
                                       {
                                           ID = i.ID,
                                           LocalizedName = i.LocalizedName.VALUE
                                       }).ToList();
            var localizedDistricts = (from i in context.DISTRICTs.ToList()
                                      select new
                                      {
                                          ID = i.ID,
                                          LocalizedName = i.LocalizedName.VALUE
                                      }).ToList();
            var localizedScripts = (from i in context.SCRIPTs.ToList()
                                    select new
                                    {
                                        ID = i.ID,
                                        LocalizedName = i.LocalizedName.VALUE
                                    }).ToList();

            var records = (from s in searchResult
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
                               CATEGORY = localizedCategories.Where(i => i.ID == s.CATEGORY_ID).FirstOrDefault().LocalizedName, //s.CATEGORY.LocalizedName.VALUE,
                               CATEGORY_POSITION = s.CATEGORY.POSITION,
                               SCRIPT = s.SCRIPT_ID != null ? localizedScripts.Where(i => i.ID == s.SCRIPT_ID).FirstOrDefault().LocalizedName : "", //s.SCRIPT.LocalizedName.VALUE,
                               ResponsibleEntity = s.SCRIPT.RESPONSIBLE_ENTITY,
                               TYPE = String.Empty,
                               ADDRESS = s.ADDRESS,
                               CITY = s.CITY,
                               DISTRICT_ID = s.DISTRICT_ID,
                               DISTRICT = s.DISTRICT_ID != null ? localizedDistricts.Where(i => i.ID == s.DISTRICT_ID).FirstOrDefault().LocalizedName : "", //s.DISTRICT != null ? s.DISTRICT.LocalizedName.VALUE : "",
                               APARTMENT = s.APARTMENT,
                               BUILDING_NO = s.BUILDING_NO,
                               ENTRANCE = s.ENTRANCE,
                               FLOOR = s.FLOOR,
                               NEIGHBOURHOOD = s.NEIGHBOURHOOD,
                               RESIDENTIAL_DISTRICT = s.RESIDENTIAL_DISTRICT,
                               STREET = s.STREET,
                               STREET_NO = s.STREET_NO,
                               STATUS = s.STATUS.NAME,
                               CategoryColor = s.CATEGORY.COLOR,
                               CategoryCode = s.CATEGORY.CODE,

                           }).OrderBy(sortExpression).Skip(rowstart).Take(rows);

            var jsonData = new
            {
                total = (searchResult.Count > 0 ? (searchResult.Count + rows - 1) / rows : 1),
                page = page,
                records = searchResult.Count,
                rows = records
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult FindPetitionJson(string model, int page, int rows, string sidx, string sord)
        {
            PetitionSearchModel petitionModel = (PetitionSearchModel)JsonConvert.DeserializeObject(model, typeof(PetitionSearchModel),

             new JsonConverter[] { new JSONCustomDateConverter("dd.MM.yyyy"), new JSONCustomNullDateConverter("dd.MM.yyyy") }
             );
            List<PETITION> searchResult = Search(petitionModel);

            //int rowstart = (page * rows + 1) - rows;
            int rowstart = (page * rows) - rows;
            int rowend = page * rows;

            string sortExpression = string.Empty;
            if (!String.IsNullOrEmpty(sidx))
            {
                sortExpression = sidx + " " + sord;
            }
            else
            {
                //sord = "id " + sord;
                sortExpression = "TIMESTAMP asc";
            }

            var records = (from s in searchResult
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
                               CATEGORY_POSITION = s.CATEGORY.POSITION,
                               SCRIPT = s.SCRIPT.LocalizedName.VALUE,
                               TYPE = String.Empty,
                               CITY = s.CITY,
                               DISTRICT = s.DISTRICT != null ? s.DISTRICT.LocalizedName.VALUE : "",
                               APARTMENT = s.APARTMENT,
                               BUILDING_NO = s.BUILDING_NO,
                               ENTRANCE = s.ENTRANCE,
                               FLOOR = s.FLOOR,
                               NEIGHBOURHOOD = s.NEIGHBOURHOOD,
                               RESIDENTIAL_DISTRICT = s.RESIDENTIAL_DISTRICT,
                               STREET = s.STREET,
                               STREET_NO = s.STREET_NO,
                               STATUS = s.PETITION_STATUS.NAME
                           }).OrderBy(sortExpression).Skip(rowstart).Take(rows);


            var jsonData = new
            {
                total = (searchResult.Count > 0 ? (searchResult.Count + rows - 1) / rows : 1),
                page = page,
                records = searchResult.Count,
                rows = records
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        public PartialViewResult SignalMap()
        {
            return PartialView();
        }

        [ChildActionOnly]
        public PartialViewResult InfoPanel()
        {
            return PartialView();
        }

        [ChildActionOnly]
        [OutputCache(Duration = 600)]
        public PartialViewResult Stats()
        {
            var model = new StatsViewModel()
            {
                Days = SystemSettings.Settings.ShowStatsForDays
            };

            var today = DateTime.Now;
            var start_date = model.Days > 0 ? today.AddDays(-model.Days) : DateTime.MinValue;
            try
            {
                model.AllSignals = context.SIGNALs.Where(i => i.TIMESTAMP >= start_date).Count();

                model.ResolvedSignals =
                    (from i in context.SIGNALs
                     where i.MODIFIED_ON >= start_date
                     && i.STATUS_ID == States.Status.Resolved
                     select i.ID).Count();

                model.ClosedSignals =
                    (from i in context.SIGNALs
                     where i.MODIFIED_ON >= start_date
                     && i.STATUS_ID == States.Status.Closed
                     select i.ID).Count();
            }
            catch
            {
                model.AllSignals = 0;
                model.ResolvedSignals = 0;
                model.ClosedSignals = 0;
            }

            return PartialView(model);
        }

        public JsonResult GetScriptsForIR(int category)
        {
            var tmp_scripts = (from i in context.SCRIPTs
                               orderby i.POSITION
                               where i.CATEGORY_ID == category && i.FOR_INFO_REQUEST
                               select i).ToList();


            var scripts = from i in tmp_scripts
                          select new
                          {
                              ID = i.ID,
                              Value = i.LocalizedName.VALUE ?? String.Empty
                          };

            return Json(scripts, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetScriptsForSignal(int category)
        {
            var tmp_scripts = (from i in context.SCRIPTs.AsNoTracking()
                               orderby i.POSITION
                               where i.CATEGORY_ID == category && (i.FOR_SIGNAL || i.FOR_WITHOUT_ADDRESS)
                               select i).ToList();


            var scripts = from i in tmp_scripts
                          select new
                          {
                              ID = i.ID,
                              Value = i.EFECTIVE ? i.LocalizedName.VALUE ?? String.Empty : "(неактивен) " + i.LocalizedName.VALUE ?? String.Empty
                          };

            return Json(scripts, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetScriptsForPetition(int category)
        {
            var tmp_scripts = (from i in context.SCRIPTs.AsNoTracking()
                               orderby i.POSITION
                               where i.CATEGORY_ID == category && i.FOR_PETITION
                               select i).ToList();


            var scripts = from i in tmp_scripts
                          select new
                          {
                              ID = i.ID,
                              Value = i.EFECTIVE ? i.LocalizedName.VALUE ?? String.Empty : "(неактивен) " + i.LocalizedName.VALUE ?? String.Empty
                          };

            return Json(scripts, JsonRequestBehavior.AllowGet);
        }

        [ChildActionOnly]
        public ActionResult LastSignals()
        {
            return PartialView();
        }

        [HttpPost]
        public JsonResult LastSignalsJson(int page, int rows, string sidx, string sord, int? category = null)
        {
            int signalNum = SystemSettings.Settings.HOMEPAGE_DISP_SIGNALS ?? 5;
            //rows = signalNum;
            int rowstart = (page * rows) - rows;
            int rowend = page * rows;

            List<SIGNAL> tmp_signals = (from s in context.SIGNALs
                                        where (!category.HasValue || s.CATEGORY_ID == category)
                                        select s).OrderByDescending(s => s.TIMESTAMP).Skip(rowstart).Take(rows).ToList();
            var signals = (from ts in tmp_signals
                           select new LastSignalDisplayModel
                           {
                               ID = ts.ID,
                               timeStamp = ts.TIMESTAMP,
                               // type = SqlFunctions.StringConvert((double)(s.CATEGORY.POSITION ?? 0)) + " " + s.SCRIPT.NAME,
                               type = String.Concat("<strong>", ts.CATEGORY.LocalizedName.VALUE, "</strong> ", ts.SCRIPT.LocalizedName.VALUE),
                               CATEGORY = ts.CATEGORY.LocalizedName.VALUE,
                               SCRIPT = ts.SCRIPT.LocalizedName.VALUE,
                               description = ts.NAME,
                               status = ts.STATUS.NAME,
                               CITY = ts.CITY,
                               DISTRICT = ts.DISTRICT != null ? ts.DISTRICT.LocalizedName.VALUE : "",
                               NEIGHBOURHOOD = ts.NEIGHBOURHOOD,
                               RESIDENTIAL_DISTRICT = ts.RESIDENTIAL_DISTRICT,
                               STREET = ts.STREET,
                               STREET_NO = ts.STREET_NO,
                               BUILDING_NO = ts.BUILDING_NO,
                               ENTRANCE = ts.ENTRANCE,
                               FLOOR = ts.FLOOR,
                               APARTMENT = ts.FLOOR
                           }).ToList();
            foreach (var signal in signals)
            {
                signal.address = makeAddress(signal);
            }

            var jsonData = new
            {
                total = (signalNum > 0 ? (signalNum + rows - 1) / rows : 1),
                page = page,
                records = signalNum,
                rows = signals
            };

            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        private string makeAddress(LastSignalDisplayModel last_signal)
        {
            string adr = string.Empty;

            if (last_signal.CITY != null && !last_signal.CITY.Equals("София") && !last_signal.CITY.Equals("Sofia"))
            {
                adr = "н.м. " + last_signal.CITY;
            }
            else
            {
                adr = "р-н " + last_signal.DISTRICT;
            }

            if (last_signal.NEIGHBOURHOOD != null)
            {
                adr = adr + ", " + last_signal.NEIGHBOURHOOD;
            }

            if (last_signal.RESIDENTIAL_DISTRICT != null)
            {
                adr = adr + ", " + last_signal.RESIDENTIAL_DISTRICT;
            }
            if (last_signal.STREET != null)
            {
                adr = adr + " " + last_signal.STREET;
            }
            if (last_signal.STREET_NO != null)
            {
                adr = adr + " № " + last_signal.STREET_NO;
            }
            if (last_signal.BUILDING_NO != null)
            {
                adr = adr + " бл. " + last_signal.BUILDING_NO;
            }
            if (last_signal.ENTRANCE != null)
            {
                adr = adr + " вх. " + last_signal.ENTRANCE;
            }
            if (last_signal.FLOOR != null)
            {
                adr = adr + " ет. " + last_signal.FLOOR;
            }
            if (last_signal.APARTMENT != null)
            {
                adr = adr + " ап. " + last_signal.APARTMENT;
            }

            return adr;
        }

        public JsonResult SignalsByCategory()
        {
            var signals = from i in context.SIGNALs
                          group i by i.CATEGORY into g
                          select new
                          {
                              NAME = g.Key.NAME,
                              COUNT = g.Count()
                          };

            return Json(signals, JsonRequestBehavior.AllowGet);
        }

        [ChildActionOnly]
        public ActionResult TrackSignal()
        {
            return View();
        }

        [HttpPost]
        public ActionResult TrackSignal(string id)
        {
            try
            {
                return RedirectToAction("Details", "Signal", new { id = Convert.ToInt32(id) });
            }
            catch
            {
                return RedirectToAction("SignalNotFound", "Signal", new { id = id });
            }

        }

        [ChildActionOnly]
        public ActionResult TrackIR()
        {
            return View();
        }

        [HttpPost]
        public ActionResult TrackIR(string id)
        {
            try
            {
                return RedirectToAction("Details", "InfoRequest", new { id = Convert.ToInt32(id) });
            }
            catch
            {
                return RedirectToAction("IRNotFound", "InfoRequest", new { id = id });
            }

        }

        public ActionResult CategoryStats()
        {
            var month_before = DateTime.Now.AddDays(-30);
            var signals = from i in context.SIGNALs
                          where i.TIMESTAMP > month_before
                          group i by i.CATEGORY into g
                          select new
                          {
                              ID = g.Key.ID,
                              Category = g.Key,
                              NAME = g.Key.NAME,
                              COUNT = g.Count()
                          };

            var next_signals = from i in signals.ToList()
                               select new CategoryChartModel
                               {
                                   ID = i.ID,
                                   NAME = i.Category.LocalizedName.VALUE,
                                   // .Substring(0, Math.Min(i.Category.LocalizedName.VALUE.Length, 15)),
                                   COUNT = i.COUNT
                               };


            ViewBag.SignalData = JsonConvert.SerializeObject(next_signals.ToList());
            return View();
        }

        private List<PETITION> Search(PetitionSearchModel model)
        {
            List<PETITION> templist = new List<PETITION>();

            IQueryable<PETITION> all_petitions;

            if (!model.ID.HasValue && String.IsNullOrEmpty(model.DocumentManagementID))
            {
                if (model.SearchBy != null)
                {
                    TimeSpan tm = new TimeSpan(23, 59, 59);
                    model.EndDate = model.EndDate.Add(tm);
                }
                all_petitions = from i in context.PETITIONs
                                where (i.TIMESTAMP >= model.StartDate && i.TIMESTAMP <= model.EndDate)
                                && (!model.CategoryID.HasValue || i.CATEGORY_ID == model.CategoryID)
                                && (model.StatusID == null || i.STATUS_ID == model.StatusID)
                                && (String.IsNullOrEmpty(model.SubmitterEmail) || i.SUBMITTER.EMAIL == model.SubmitterEmail)
                                && (String.IsNullOrEmpty(model.SubmitterPhone) || i.SUBMITTER.PHONE == model.SubmitterPhone)
                                && (String.IsNullOrEmpty(model.Name) || i.NAME.Contains(model.Name) || i.DESCRIPTION.Contains(model.Name))
                                && (String.IsNullOrEmpty(model.SubmitterName) || i.SUBMITTER.NAME.Contains(model.SubmitterName))

                                && (model.AnswerStatusID == null || (i.PETITION_ANSWER.Where(h => h.STATUS_ID == model.AnswerStatusID).Any()))
                                && (String.IsNullOrEmpty(model.AnswerChangeBy) || (i.PETITION_ANSWER.Where(h => h.Employee == model.AnswerChangeBy).Any()))
                                && ((model.AnswerDateFrom == null || model.AnswerDateFrom == null) || (i.PETITION_ANSWER.Where(h => h.RegistrationDate >= model.AnswerDateFrom && h.RegistrationDate <= model.AnswerDateTo).Any()))

                                && (model.HistoryStateID == null || (i.PETITION_STATUS_HISTORY.Where(h => h.STATUS_ID == model.HistoryStateID).Any()))
                                && (String.IsNullOrEmpty(model.HistoryChangeBy) || (i.PETITION_STATUS_HISTORY.Where(h => h.MODIFIED_BY == model.HistoryChangeBy).Any()))
                                && ((model.HistoryDateFrom == null || model.HistoryDateTo == null) || (i.PETITION_STATUS_HISTORY.Where(h => h.TIMESTAMP >= model.HistoryDateFrom && h.TIMESTAMP <= model.HistoryDateTo).Any()))
                                select i;
                templist = all_petitions.ToList();
            }
            else
            {
                all_petitions = from i in context.PETITIONs
                                where (!model.ID.HasValue || i.ID == model.ID)
                                    && (String.IsNullOrEmpty(model.DocumentManagementID) || i.CLERK_NUMBER == model.DocumentManagementID)
                                    && (String.IsNullOrEmpty(model.Name) || i.NAME.Contains(model.Name) || i.DESCRIPTION.Contains(model.Name))
                                select i;
                templist = all_petitions.ToList();
            }


            if (model.CategoryID != null)
            {
                var sub_signals = from i in templist.ToList()
                                  where (model.ScriptID == 0 || i.SCRIPT_ID == model.ScriptID)
                                  select i;

                templist = sub_signals.ToList();
            }

            return templist.ToList();
        }

        private List<SIGNAL> Search(SignalSearchModel model)
        {
            using (var dbContextTransaction = context.Database.BeginTransaction(System.Data.IsolationLevel.Snapshot))
            {
                context.Database.CommandTimeout = 120;

                DbGeography location = null;
                if (!String.IsNullOrWhiteSpace(model.Location))
                {
                    string[] points = model.Location.Split(',');
                    // 4326 e WGS84
                    location = DbGeography.PointFromText(String.Format("POINT({0} {1})", points[1], points[0]), 4326);
                }

                List<SIGNAL> templist = new List<SIGNAL>();

                IQueryable<SIGNAL> all_signals;

                if (!model.ID.HasValue && String.IsNullOrEmpty(model.DocumentManagementID))
                {
                    if (model.SearchBy != null)
                    {
                        TimeSpan tm = new TimeSpan(23, 59, 59);
                        model.EndDate = model.EndDate.Add(tm);
                    }
                    all_signals = from i in context.SIGNALs
                                  where (i.TIMESTAMP >= model.StartDate && i.TIMESTAMP <= model.EndDate)
                                  && (model.LocationID == null || (i.LocationType == model.LocationID))
                                  && (!model.CategoryID.HasValue || i.CATEGORY_ID == model.CategoryID)
                                  && (model.StatusID == null || i.STATUS_ID == model.StatusID)
                                  && (String.IsNullOrEmpty(model.SubmitterEmail) || i.SUBMITTER.EMAIL == model.SubmitterEmail)
                                  && (String.IsNullOrEmpty(model.SubmitterPhone) || i.SUBMITTER.PHONE == model.SubmitterPhone)
                                  && (String.IsNullOrEmpty(model.Name) || i.NAME.Contains(model.Name) || i.DESCRIPTION.Contains(model.Name))
                                  && (String.IsNullOrEmpty(model.SubmitterName) || i.SUBMITTER.NAME.Contains(model.SubmitterName))

                                  && (model.AnswerStatusID == null || (i.CLERK_ANSWER.Where(h => h.STATUS_ID == model.AnswerStatusID).Any()))
                                  && (String.IsNullOrEmpty(model.AnswerChangeBy) || (i.CLERK_ANSWER.Where(h => h.StatusChangeBy == model.AnswerChangeBy).Any()))
                                  && ((model.AnswerDateFrom == null || model.AnswerDateFrom == null) || (i.CLERK_ANSWER.Where(h => h.RegistrationDate >= model.AnswerDateFrom && h.RegistrationDate <= model.AnswerDateTo).Any()))

                                  && (model.HistoryStateID == null || (i.STATUS_HISTORY.Where(h => h.STATUS_ID == model.HistoryStateID).Any()))
                                  && (String.IsNullOrEmpty(model.HistoryChangeBy) || (i.STATUS_HISTORY.Where(h => h.MODIFIED_BY == model.HistoryChangeBy).Any()))
                                  && ((model.HistoryDateFrom == null || model.HistoryDateTo == null) || (i.STATUS_HISTORY.Where(h => h.TIMESTAMP >= model.HistoryDateFrom && h.TIMESTAMP <= model.HistoryDateTo).Any()))
                                  && (model.FeedbackID == null || i.FEEDBACK == model.FeedbackID)
                                  && (model.Channel == null || i.CHANNEL == model.Channel)
                                  select i;

                    templist = all_signals.ToList();
                }
                else
                {
                    all_signals = from i in context.SIGNALs
                                  where (!model.ID.HasValue || i.ID == model.ID)
                                      && (String.IsNullOrEmpty(model.DocumentManagementID) || i.CLERK_NUMBER == model.DocumentManagementID)
                                      && (String.IsNullOrEmpty(model.Name) || i.NAME.Contains(model.Name) || i.DESCRIPTION.Contains(model.Name))
                                  select i;
                    templist = all_signals.ToList();
                }


                if (model.CategoryID != null)
                {
                    var sub_signals = from i in templist.ToList()
                                      where (model.ScriptID == 0 || i.SCRIPT_ID == model.ScriptID)
                                      select i;

                    templist = sub_signals.ToList();
                }

                //if (!string.IsNullOrWhiteSpace(model.AnswerChangeBy))
                //{
                //    var sub_signals = from i in templist.ToList()
                //                      where (i.CLERK_ANSWER.Any(s=>s.StatusChangeBy==model.AnswerChangeBy))
                //                      select i;

                //    templist = sub_signals.ToList();
                //}

                //if (!string.IsNullOrWhiteSpace(model.HistoryChangeBy))
                //{
                //    var sub_signals = from i in templist.ToList()
                //                      where (i.STATUS_HISTORY.Any(s => s.MODIFIED_BY == model.HistoryChangeBy))
                //                      select i;

                //    templist = sub_signals.ToList();
                //}

                if (model.SearchBy == "DISTRICT")
                {
                    var signals = from i in templist
                                  where (model.DistrictID == null || i.DISTRICT_ID == model.DistrictID)
                                  select i;

                    return signals.ToList();
                }

                if (model.SearchBy == "TOWN")
                {
                    var signals = from i in templist
                                  where (model.TownID == null || i.TOWN_ID == model.TownID)
                                  select i;

                    return signals.ToList();
                }

                if (model.SearchBy == "LOCATION")
                {
                    var signals = from i in templist
                                  where (location == null ||
                                  i.LOCATION.Distance(location) < model.Distance)
                                  select i;

                    return signals.ToList();
                }

                return templist.ToList();
            }
        }

        [HttpPost]
        public JsonResult GetSignals(string model)
        {
            SignalSearchModel signalModel = (SignalSearchModel)JsonConvert.DeserializeObject(model, typeof(SignalSearchModel),
              new JsonConverter[] { new JSONCustomNullDateConverter("dd.MM.yyyy"), new JSONCustomDateConverter("dd.MM.yyyy") }
              );

            var localizedCategories = (from i in context.CATEGORies.ToList()
                                       select new
                                       {
                                           ID = i.ID,
                                           LocalizedName = i.LocalizedName.VALUE
                                       }).ToList();

            var searchResult = Search(signalModel);
            string guid = Guid.NewGuid().ToString();
            HttpContext.Cache.Insert(guid, searchResult, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);

            var points = (from i in searchResult
                              // Генерираме заявка, която връща единствено ID на първото изображение. 
                              //let firstImage = context.IMAGEs.Where(k => k.SIGNAL_ID == i.ID).Select(k => k.ID).FirstOrDefault()
                          select new SimpleSignalModel
                          {
                              Lat = i.LOCATION.Latitude.Value,
                              Lng = i.LOCATION.Longitude.Value,
                              Name = i.NAME,
                              ID = i.ID,
                              Category = localizedCategories.Where(s => s.ID == i.CATEGORY_ID).FirstOrDefault().LocalizedName,
                              Status = i.STATUS.NAME,
                              Timestamp = i.TIMESTAMP,
                              CategoryColor = i.CATEGORY.COLOR,
                              CategoryCode = i.CATEGORY.CODE
                              //ImageID = firstImage
                          }).ToList();

            var jsonResult = Json(new { points = points, guid = guid }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public FileResult GetSignalsExport(string model, string guid)
        {
            SignalSearchModel signalModel = (SignalSearchModel)JsonConvert.DeserializeObject(model, typeof(SignalSearchModel),
              new JsonConverter[] { new JSONCustomDateConverter("dd.MM.yyyy") }
              );

            List<SIGNAL> searchResult = new List<SIGNAL>();
            if (!String.IsNullOrWhiteSpace(guid) && HttpContext.Cache[guid] != null)
            {
                searchResult = (List<SIGNAL>)HttpContext.Cache[guid];
            }
            else
            {
                searchResult = Search(signalModel);
            }

            var localizedCategories = (from i in context.CATEGORies.ToList()
                                       select new
                                       {
                                           ID = i.ID,
                                           LocalizedName = i.LocalizedName.VALUE
                                       }).ToList();
            var localizedDistricts = (from i in context.DISTRICTs.ToList()
                                      select new
                                      {
                                          ID = i.ID,
                                          LocalizedName = i.LocalizedName.VALUE
                                      }).ToList();
            var localizedScripts = (from i in context.SCRIPTs.ToList()
                                    select new
                                    {
                                        ID = i.ID,
                                        LocalizedName = i.LocalizedName.VALUE,
                                        i.RESPONSIBLE_ENTITY
                                    }).ToList();

            var specifier = "G";
            var culture = CultureInfo.CreateSpecificCulture("en-US");
            var records = ((from s in searchResult
                            select new SearchResultModel
                            {
                                ID = s.ID,
                                NAME = s.NAME,
                                DESCRIPTION = s.DESCRIPTION,
                                TIMESTAMP = s.TIMESTAMP,
                                SUBMITTER = s.SUBMITTER.NAME,
                                NOTIFICATION_PHONE = s.NOTIFICATION_PHONE,
                                SUBMITTER_PHONE = s.SUBMITTER.PHONE,
                                EMAIL = s.SUBMITTER.EMAIL,
                                CATEGORY = localizedCategories.Where(i => i.ID == s.CATEGORY_ID).FirstOrDefault().LocalizedName, //s.CATEGORY.LocalizedName.VALUE,
                                CATEGORY_POSITION = s.CATEGORY.POSITION,
                                SCRIPT = s.SCRIPT_ID.HasValue ? localizedScripts.Where(i => i.ID == s.SCRIPT_ID).FirstOrDefault().LocalizedName : "", //s.SCRIPT.LocalizedName.VALUE,
                                ResponsibleEntity = s.SCRIPT_ID.HasValue ? localizedScripts.Where(i => i.ID == s.SCRIPT_ID).FirstOrDefault().RESPONSIBLE_ENTITY: "",
                                ADDRESS = s.ADDRESS,
                                CITY = s.CITY,
                                DISTRICT = s.DISTRICT_ID.HasValue ? localizedDistricts.Where(i => i.ID == s.DISTRICT_ID).FirstOrDefault().LocalizedName : "", //s.DISTRICT != null ? s.DISTRICT.LocalizedName.VALUE : "",
                                APARTMENT = s.APARTMENT,
                                BUILDING_NO = s.BUILDING_NO,
                                ENTRANCE = s.ENTRANCE,
                                FLOOR = s.FLOOR,
                                NEIGHBOURHOOD = s.NEIGHBOURHOOD,
                                RESIDENTIAL_DISTRICT = s.RESIDENTIAL_DISTRICT,
                                STREET = s.STREET,
                                STREET_NO = s.STREET_NO,
                                STATUS = s.STATUS.NAME,
                                CLERK_NUMBER = s.CLERK_NUMBER,
                                LOCATION = s.LOCATION.Latitude.Value.ToString(specifier, culture) + "," + s.LOCATION.Longitude.Value.ToString(specifier, culture)
                            }).OrderBy(i => i.TIMESTAMP)).ToList();

            if (signalModel.IncludeSurveys)
            {
                foreach (var signal in records)
                {
                    var survey = context.Surveys.Where(i => i.SIGNAL_ID == signal.ID).OrderByDescending(i => i.StartDateTime).FirstOrDefault();
                    if (survey != null)
                    {
                        var surveyAnswersList = (from sa in survey.Survey_Answer
                                                 select sa.Question + " : " + sa.Answer).ToList();
                        signal.SURVEY = String.Join("\r\n", surveyAnswersList);
                    }
                }
            }

            FileContentResult file_result = File(ExcelUtils.DumpExcel(records), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SignalSearchExport.xlsx");

            return file_result;
        }

        [HttpPost]
        public FileResult GetPetitionsExport(string model)
        {
            PetitionSearchModel petitionModel = (PetitionSearchModel)JsonConvert.DeserializeObject(model, typeof(PetitionSearchModel),
             new JsonConverter[] { new JSONCustomDateConverter("dd.MM.yyyy") });

            List<PETITION> searchResult = Search(petitionModel);

            var records = (from s in searchResult
                           select new SearchPetitionResultModel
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
                               CATEGORY_POSITION = s.CATEGORY.POSITION,
                               SCRIPT = s.SCRIPT.LocalizedName.VALUE,
                               CITY = s.CITY,
                               DISTRICT = s.DISTRICT != null ? s.DISTRICT.LocalizedName.VALUE : "",
                               APARTMENT = s.APARTMENT,
                               BUILDING_NO = s.BUILDING_NO,
                               ENTRANCE = s.ENTRANCE,
                               FLOOR = s.FLOOR,
                               NEIGHBOURHOOD = s.NEIGHBOURHOOD,
                               RESIDENTIAL_DISTRICT = s.RESIDENTIAL_DISTRICT,
                               STREET = s.STREET,
                               STREET_NO = s.STREET_NO,
                               STATUS = s.PETITION_STATUS.NAME,
                               CLERK_NUMBER = s.CLERK_NUMBER
                           }).OrderBy(i => i.TIMESTAMP).ToList();

            foreach (var petition in records)
            {
                var survey = context.PETITION_SURVEY.Where(i => i.Petition_ID == petition.ID).OrderByDescending(i => i.StartDateTime).FirstOrDefault();
                if (survey != null)
                {
                    var surveyAnswersList = (from sa in survey.PETITION_SURVEY_ANSWER
                                             select sa.Question + " : " + sa.Answer).ToList();
                    petition.SURVEY = String.Join("\r\n", surveyAnswersList);
                }
            }

            FileContentResult file_result = File(ExcelUtils.DumpExcel(records), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PetitionSearchExport.xlsx");

            return file_result;
        }

        [HttpPost]
        public FileResult GetIRExport(string model)
        {
            InfoRequestSearchModel InfoRequestModel = (InfoRequestSearchModel)JsonConvert.DeserializeObject(model, typeof(InfoRequestSearchModel),
             new JsonConverter[] { new JSONCustomDateConverter("dd.MM.yyyy") });

            List<INFO_REQUEST> searchResult = Search(InfoRequestModel);

            string sortExpression = "TIMESTAMP asc";

            var records = (from s in searchResult
                           select new SearchIRResultModel
                           {
                               ID = s.ID,
                               NAME = s.NAME,
                               DESCRIPTION = s.DESCRIPTION,
                               TIMESTAMP = s.TIMESTAMP,
                               SUBMITTER = s.SUBMITTER.NAME,
                               SUBMITTER_PHONE = s.SUBMITTER.PHONE,
                               EMAIL = s.SUBMITTER.EMAIL,
                               CATEGORY = s.CATEGORY.NAME,
                               SCRIPT = s.SCRIPT.NAME,
                               STATUS = s.STATUS.NAME
                           }).OrderBy(sortExpression);

            FileContentResult file_result = File(ExcelUtils.DumpExcel(records), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "IRSearchExport.xlsx");

            return file_result;
        }

        [HttpPost]
        public ContentResult GetAllSignals()
        {
            var all_signals = HttpContext.Cache["all_signals"];
            if (all_signals == null)
            {
                SignalSearchModel model = new SignalSearchModel();
                var today = DateTime.Now;
                var last_month = today.AddDays(-30);

                model.StartDate = last_month;
                model.EndDate = today;

                var categoryLocalizedValues = context.GetLocalizedValues(CultureInfo.CurrentCulture.LCID, "CATEGORY", "NAME", null).ToList();

                var points = (from i in Search(model)
                              let categoryLocalization = categoryLocalizedValues.Where(j => j.KEY == i.CATEGORY_ID).FirstOrDefault()
                              // Генерираме заявка, която връща единствено ID на първото изображение. 
                              let firstImage = context.IMAGEs.Where(k => k.SIGNAL_ID == i.ID).Select(k => k.ID).FirstOrDefault()
                              select new SimpleSignalModel
                              {
                                  Lat = i.LOCATION.Latitude.Value,
                                  Lng = i.LOCATION.Longitude.Value,
                                  Name = i.NAME,
                                  ID = i.ID,
                                  Category = categoryLocalization == null ? i.CATEGORY.NAME : categoryLocalization.VALUE,
                                  Status = i.STATUS.NAME,
                                  Timestamp = i.TIMESTAMP,
                                  ImageID = firstImage,
                                  CategoryColor = i.CATEGORY.COLOR,
                                  CategoryCode = i.CATEGORY.CODE
                              }).ToList();

                HttpContext.Cache.Insert("all_signals", points, null, DateTime.Now.AddMinutes(5), System.Web.Caching.Cache.NoSlidingExpiration);
                string allPointsString = JsonConvert.SerializeObject(points);
                return Content(allPointsString, "application/json");
            }
            else
            {
                IEnumerable<SimpleSignalModel> points = (IEnumerable<SimpleSignalModel>)all_signals;
                string allPointsString = JsonConvert.SerializeObject(points);
                return Content(allPointsString, "application/json");
            }
        }

        [HttpPost]
        public JsonResult GetSignalsByCategory(int Category)
        {
            SignalSearchModel model = new SignalSearchModel();
            var today = DateTime.Now;
            var last_month = today.AddDays(-30);

            model.StartDate = last_month;
            model.EndDate = today;

            var points = from i in Search(model)
                         where (Category == 0 ? true : i.CATEGORY_ID == Category)
                         select new SimpleSignalModel
                         {
                             Lat = i.LOCATION.Latitude.Value,
                             Lng = i.LOCATION.Longitude.Value,
                             Name = i.NAME,
                             ID = i.ID,
                             Category = i.CATEGORY.NAME,
                             Timestamp = i.TIMESTAMP,
                             Status = i.STATUS.NAME,
                             CategoryColor = i.CATEGORY.COLOR,
                             CategoryCode = i.CATEGORY.CODE,
                             ImageID = (i.IMAGEs.FirstOrDefault() == null) ?
                                0 :
                                i.IMAGEs.FirstOrDefault().ID
                         };

            return Json(points, JsonRequestBehavior.AllowGet);
        }

        public ActionResult My()
        {
            return View();
        }

        public ActionResult AssignedToMe()
        {
            return View();
        }

        public FileContentResult Statistics(int? district, string foreColor, string backgroundColor, string font, int? fontSize, bool? showLogo)
        {
            bool _showLogo = true;
            if (showLogo.HasValue)
            {
                _showLogo = showLogo.Value;
            }
            var sofiaLogoImage = System.Drawing.Image.FromFile(Server.MapPath("~/Images/Sofia_Logo_small.png"));


            var today = DateTime.Now;
            var lastMonth = today.AddDays(-30);
            System.Drawing.Image image;
            Color _foreColor = Color.Black;
            Color _backgroundColor = Color.Beige;
            ColorConverter colorConverter = new ColorConverter();
            Font _font = new Font("Arial", fontSize ?? 12);
            if (font != null)
            {
                _font = new Font(font, fontSize ?? 12);
            }

            if (foreColor != null)
            {
                _foreColor = (Color)colorConverter.ConvertFromString("#" + foreColor);
            }

            if (backgroundColor != null)
            {
                _backgroundColor = (Color)colorConverter.ConvertFromString("#" + backgroundColor);
            }

            if (district.HasValue)
            {
                var region = (
                    from r in context.DISTRICTs
                    where r.ID == district.Value
                    select new
                    {
                        Name = r.NAME,
                        Submitted = r.SIGNALs.Where(i => i.TIMESTAMP >= lastMonth).Count(),
                        Resolved = r.SIGNALs.Where(i => i.MODIFIED_ON >= lastMonth && i.STATUS_ID == States.Status.Resolved).Count(),
                        Closed = r.SIGNALs.Where(i => i.MODIFIED_ON >= lastMonth && i.STATUS_ID == States.Status.Closed).Count()
                    }).FirstOrDefault();

                string regionName = $"Район {region?.Name}";
                if (region != null)
                {
                    if (region.Name.Contains("район")) { regionName = $"{region?.Name}"; }
                }
                image = ImageUtils.DrawText(new string[] { regionName, $"Подадени:{region?.Submitted}", $"Разрешени: {region?.Closed}", $"Получили отговор: {region?.Resolved}" }, _font, _foreColor, _backgroundColor);
            }
            else
            {
                var submittedSignals = (
                    from r in context.SIGNALs
                    where r.TIMESTAMP >= lastMonth
                    select r
                ).Count();
                var resolvedSignals =
                    context.SIGNALs.Where(i => i.MODIFIED_ON >= lastMonth && i.STATUS_ID == States.Status.Resolved).Count();
                var closedSignals =
                    context.SIGNALs.Where(i => i.MODIFIED_ON >= lastMonth && i.STATUS_ID == States.Status.Closed).Count();

                image = ImageUtils.DrawText(new string[] { "София", $"Подадени:{submittedSignals}", $"Разрешени: {closedSignals}", $"Получили отговор: {resolvedSignals}" }, _font, _foreColor, _backgroundColor);
            }

            if (_showLogo)
            {
                var sofiaLogoResized = ImageUtils.ResizeImage(sofiaLogoImage, image.Width, image.Height);
                sofiaLogoResized = ImageUtils.SetImageOpacity(sofiaLogoResized, 0.2f);
                image = ImageUtils.Overlap(image, sofiaLogoResized);
            }
            return File(ImageUtils.ImageToByteArray(image), "image/png");
        }
    }


    public class IDName
    {
        public IDName(int ID, string Name)
        {
            this.ID = ID;
            this.Name = Name;
        }

        public int ID { get; set; }
        public string Name { get; set; }
    }
}
