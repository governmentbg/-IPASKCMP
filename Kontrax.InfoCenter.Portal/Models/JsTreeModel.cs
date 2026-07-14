using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class JsTreeModel
    {
        public string data;
        public JsTreeAttribute attr;
        public string state = "close";
        public List<JsTreeModel> children;

    }

    public class JsTreeAttribute
    {
        public string id;
        public string rel;
        public string url;
    }
}