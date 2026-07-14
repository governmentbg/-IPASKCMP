using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class SearchIRResultModel
    {
        [DisplayName("Номер")]
        public int ID { get; set; }
        [Display(Name = "ShortDescription", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string NAME { get; set; }
        [Display(Name = "Description", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string DESCRIPTION { get; set; }
        [Display(Name = "TimeStamp", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public System.DateTime TIMESTAMP { get; set; }
        [Display(Name = "Submitter", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string SUBMITTER { get; set; }
        [Display(Name = "Phone", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Submitter))]
        public string SUBMITTER_PHONE { get; set; }
        [Display(Name = "Email", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Submitter))]
        public string EMAIL { get; set; }
        [Display(Name = "Category", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string CATEGORY { get; set; }
        [Display(Name = "Script", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string SCRIPT { get; set; }
        [Display(Name = "Status", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string STATUS { get; set; }          
    }
}