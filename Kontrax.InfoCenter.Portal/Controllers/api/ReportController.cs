using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Filters;
using Kontrax.InfoCenter.Portal.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Spatial;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Kontrax.InfoCenter.Portal.Controllers.api
{
    [Authorize]
    [JwtAuthentication]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class ReportController: BaseApiController
    {
        private readonly InfoCenterEntities context;

        public ReportController()
        {
            context = new InfoCenterEntities();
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

        [HttpGet]
        public IEnumerable<SimpleSignalModel> FindNearestSignals(string location)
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
                                  Distance = (int)(i.LOCATION.Distance(signalModel.Point) ?? 0),
                                  Timestamp = i.TIMESTAMP
                              }).OrderBy(i => i.Distance).Take(10).ToList();

                return points;
            }
            else
            {
                return null;
            }
        }
    }
}