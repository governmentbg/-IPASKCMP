using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class FeedbackSearchModel
    {
        public FeedbackSearchModel(int? _ID, string _Name)
        {
            this.ID = _ID;
            this.Name = _Name;
        }

        public int? ID { get; set; }
        public string Name { get; set; }
    }
}