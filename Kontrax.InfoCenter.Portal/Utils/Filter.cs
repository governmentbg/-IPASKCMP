using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Utils
{

    public class FilterToolbar
    {
        public string groupOp { get; set; }
        public Rule[] rules { get; set; }
    }

    public class Rule
    {
        public string field { get; set; }
        public string op { get; set; }
        public string data { get; set; }
    }
}