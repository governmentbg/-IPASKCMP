using System;
using System.ComponentModel.DataAnnotations;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class InfoRequestSearchModel
    {
        [Display(Name = "StartDate", ResourceType = typeof(ModelRes.InfoRequestSearchModel))]
        [Required]
        [UIHint("Date")]
        public DateTime StartDate { get; set; }
        [Display(Name = "EndDate", ResourceType = typeof(ModelRes.InfoRequestSearchModel))]
        [Required]
        [UIHint("Date")]
        public DateTime EndDate { get; set; }
        [Display(Name = "CategoryID", ResourceType = typeof(ModelRes.InfoRequestSearchModel))]
        public int? CategoryID { get; set; }
        [Display(Name = "StatusID", ResourceType = typeof(ModelRes.InfoRequestSearchModel))]
        public int? StatusID { get; set; }
        [Display(Name = "ScriptID", ResourceType = typeof(ModelRes.InfoRequestSearchModel))]
        public int? ScriptID { get; set; }
        [Display(Name = "ID", ResourceType = typeof(ModelRes.InfoRequestSearchModel))]
        public int? ID { get; set; }
        public string SearchBy { get; set; }

        [Display(Name = "Name", ResourceType = typeof(ModelRes.InfoRequestSearchModel))]
        public string Name { get; set; }
        [Display(Name = "SubmitterName", ResourceType = typeof(ModelRes.InfoRequestSearchModel))]
        public string SubmitterName { get; set; }
        [Display(Name = "SubmitterPhone", ResourceType = typeof(ModelRes.InfoRequestSearchModel))]
        public string SubmitterPhone { get; set; }
        [Display(Name = "SubmitterEmail", ResourceType = typeof(ModelRes.InfoRequestSearchModel))]
        public string SubmitterEmail { get; set; }
    }
}