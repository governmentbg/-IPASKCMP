using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public class AssignedSignal
    {
        public AssignedSignal()
        {
            Timestamp = DateTime.Now;
        }

        public int SignalID { get; set; }
        public int UserID { get; set; }
        public DateTime Timestamp { get; set; }
    }
}