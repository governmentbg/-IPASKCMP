using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Services
{
    public class SOAnswer
    {
        public string SignalGUID { get; set; }
        public string AnswerGUID { get; set; }
        public string RegistrationNumber { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Annotation { get; set; }
        public string StartURL { get; set; }
        public string Organization { get; set; }
        public string Employee { get; set; }
        public SOAttachedFile[] Files  { get; set; }
    }
}