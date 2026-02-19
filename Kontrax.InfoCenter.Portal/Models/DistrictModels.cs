using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class District
    {
        public int ID { get; set; }
        [Localized(true)]
        [Display(Name = "Name", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.District))]
        public string Name { get; set; }
        [Display(Name = "LocalizedName", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.District))]
        public string LocalizedName { get; set; }
        [Display(Name = "Address", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.District))]
        public string Address { get; set; }
        [Display(Name = "ZIP", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.District))]
        public string Zip { get; set; }
        [Display(Name = "DistrictType", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.District))]
        public Nullable<int> DistrictTypeId { get; set; }
        [Display(Name = "Code", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.District))]
        public string Code { get; set; }
        [Display(Name = "Effective", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.District))]
        public bool Effective { get; set; }
    }
}