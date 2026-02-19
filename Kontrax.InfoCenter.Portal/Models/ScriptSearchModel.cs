using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class ScriptSearchModel
    {
        public string groupOp { get; set; }
        public List<SearchRule> rules { get; set; }
    }

    public class SearchRule
    {
        public string field { get; set; }
        public string op { get; set; }
        public object data { get; set; }
    }
}