using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class SimpleSignalModel
    {
        public int ID { get; set; }
        public double Lat { get; set; }
        public double Lng { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public int Distance { get; set; }
        public int ImageID { get; set; }
        public string Status { get; set; }
        public DateTime Timestamp { get; set; }
        public string CategoryCode { get; set; }
        public string CategoryColor { get; set; }
    }
}