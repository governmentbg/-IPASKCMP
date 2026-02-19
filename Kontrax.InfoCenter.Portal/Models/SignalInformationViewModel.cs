using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class SignalInformationViewModel
    {
        [Display(Name = "TimestampFrom", ResourceType = typeof(ModelRes.SignalInformationViewModel))]
        public DateTime TimestampFrom { get; set; }
        [Display(Name = "TimestampTo", ResourceType = typeof(ModelRes.SignalInformationViewModel))]
        public DateTime? TimestampTo { get; set; }
        [Display(Name = "Username", ResourceType = typeof(ModelRes.SignalInformationViewModel))]
        public string Username { get; set; }
        [Display(Name = "Reason", ResourceType = typeof(ModelRes.SignalInformationViewModel))]
        public string Reason { get; set; }
        [Display(Name = "Change", ResourceType = typeof(ModelRes.SignalInformationViewModel))]
        public string Change { get; set; }
    }
}