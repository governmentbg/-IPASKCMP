using Kontrax.InfoCenter.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.Spatial;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class SignalSearchModel
    {
        [Display(Name = "StartDate", ResourceType = typeof(ModelRes.SignalSearchModel))]
        [Required]
        [UIHint("Date")]
        public DateTime StartDate { get; set; }
        [Display(Name = "EndDate", ResourceType = typeof(ModelRes.SignalSearchModel))]
        [Required]
        [UIHint("Date")]
        public DateTime EndDate { get; set; }
        [Display(Name = "CategoryID", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public int? CategoryID { get; set; }
        [Display(Name = "Location", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public string Location { get; set; }
        [Display(Name = "StatusID", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public int? StatusID { get; set; }
        [Display(Name = "Distance", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public int Distance { get; set; }
        [Display(Name = "DistrictID", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public int? DistrictID { get; set; }
        [Display(Name = "TownID", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public int? TownID { get; set; }
        [Display(Name = "ScriptID", ResourceType = typeof(ModelRes.InfoRequestSearchModel))]
        public int? ScriptID { get; set; }
        public string SearchBy { get; set; }
        [Display(Name = "SubmitterName", ResourceType = typeof(ModelRes.SignalSearchModel) )]
        public string SubmitterName { get; set; }
        [Display(Name = "SubmitterPhone", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public string SubmitterPhone { get; set; }
        [Display(Name = "SubmitterEmail", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public string SubmitterEmail { get; set; }
        [Display(Name = "Name", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public string Name { get; set; }
        [Display(Name = "ID", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public int? ID { get; set; }
        [Display(Name = "DocumentManagementID", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public string DocumentManagementID { get; set; }
        [Display(Name = "AnswerStatusID", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public int? AnswerStatusID { get; set; }
        [Display(Name = "LocationID", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public int? LocationID { get; set; }

        [Display(Name = "AnswerChangeBy", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public string AnswerChangeBy { get; set; }
        [Display(Name = "AnswerDateFrom", ResourceType = typeof(ModelRes.SignalSearchModel))]
        [UIHint("Date")]
        public DateTime? AnswerDateFrom { get; set; }
        [Display(Name = "AnswerDateTo", ResourceType = typeof(ModelRes.SignalSearchModel))]
        [UIHint("Date")]
        public DateTime? AnswerDateTo { get; set; }

        [Display(Name = "HistoryChangeBy", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public string HistoryChangeBy { get; set; }
        [Display(Name = "HistoryState", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public int? HistoryStateID { get; set; }
        [Display(Name = "HistoryDateFrom", ResourceType = typeof(ModelRes.SignalSearchModel))]
        [UIHint("Date")]
        public DateTime? HistoryDateFrom { get; set; }
        [Display(Name = "HistoryDateTo", ResourceType = typeof(ModelRes.SignalSearchModel))]
        [UIHint("Date")]
        public DateTime? HistoryDateTo { get; set; }
        [Display(Name = "FeedbackID", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public int? FeedbackID { get; set; }
        [Display(Name = "Channel", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public int? Channel { get; set; }

        public bool IncludeSurveys { get; set; }
        public DbGeography Point
        {
            get
            {
                DbGeography point = null;
                if (Location != null)
                {
                    string[] points = Location.Split(',');
                    // 4326 e WGS84
                    point = DbGeography.PointFromText(String.Format("POINT({0} {1})", points[1], points[0]), 4326);
                }
                return point;
            }
        }

    }
}