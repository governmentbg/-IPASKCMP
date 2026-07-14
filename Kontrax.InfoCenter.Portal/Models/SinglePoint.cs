using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class SinglePoint
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
        public string Name { get; set; }
        public int id { get; set; }
    }

    public class SingleDistrict
    {
        public SingleDistrict()
        {
            Points = new List<SinglePoint>();
        }
        public string Name { get; set; }
        public List<SinglePoint> Points { get; set;}
    }
}