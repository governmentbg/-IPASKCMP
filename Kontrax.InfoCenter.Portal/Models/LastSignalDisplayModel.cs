using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class LastSignalDisplayModel
    {
        public int ID { get; set; }
        [Display(Name = "timeStamp", ResourceType = typeof(ModelRes.LastSignalDisplayModel))]
        public DateTime timeStamp { get; set; }
        [Display(Name = "type", ResourceType = typeof(ModelRes.LastSignalDisplayModel))]
        public string type { get; set; }
        [Display(Name = "description", ResourceType = typeof(ModelRes.LastSignalDisplayModel))]
        public string description { get; set; }
        [Display(Name = "address", ResourceType = typeof(ModelRes.LastSignalDisplayModel))]
        public string address { get; set; }
        [Display(Name = "status", ResourceType = typeof(ModelRes.LastSignalDisplayModel))]
        public string status { get; set; }

        public string CATEGORY { get; set; }
        public string SCRIPT { get; set; }

        public string DISTRICT { get; set; }
        public string CITY { get; set; }
        public string NEIGHBOURHOOD { get; set; }
        public string RESIDENTIAL_DISTRICT { get; set; }
        public string STREET { get; set; }
        public string STREET_NO { get; set; }
        public string BUILDING_NO { get; set; }
        public string ENTRANCE { get; set; }
        public string FLOOR { get; set; }
        public string APARTMENT { get; set; }
    }
}