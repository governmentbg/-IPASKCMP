using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class FeedbackModel
    {
        public int feedback { get; set; }
        public int signal_id { get; set; }
        [AllowHtml]
        public string description { get; set; }
    }
}