using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class ClerkAnswerModel
    {
        public int ID { get; set; }
        public string RegistrationNumber { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Annotation { get; set; }
        public string Creater { get; set; }
        public string StartURL { get; set; }
        public int AttachedDocuments { get; set; }
        public string Status { get; set; }
        public DateTime StatusChangeOn { get; set; }
        public string StatusChangeBy { get; set; }
        public List<IDName> Documents { get; set; }
    }

    public class IDName
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

}