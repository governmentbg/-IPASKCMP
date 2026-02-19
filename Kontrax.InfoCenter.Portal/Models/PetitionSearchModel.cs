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
    public class PetitionSearchModel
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
        [Display(Name = "StatusID", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public int? StatusID { get; set; }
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


    }
}