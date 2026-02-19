using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class Question
    {
        public int index { get; set; }
        public string question { get; set; }
        public string modifier { get; set; }
        public string identifier { get; set; }
        public string answer { get; set; }
    }
}