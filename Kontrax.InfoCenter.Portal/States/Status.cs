using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.States
{
    public static class Status
    {
        public static int New { get; set; }
        //public static int SendForExamination { get; set; }
        public static int InProgress { get; set; }
        public static int Rejected { get; set; }
        public static int AwaitingResponse { get; set; }
        public static int Resolved { get; set; }
        public static int Closed { get; set; }
    }
}