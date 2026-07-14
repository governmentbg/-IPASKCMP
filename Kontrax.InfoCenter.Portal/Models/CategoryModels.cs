using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class Category
    {
        public int ID { get; set; }
        [Localized(true)]
        [Display(Name = "Name", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Category))]
        public string Name { get; set; }
        [Display(Name = "LocalizedName", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Category))]
        public string LocalizedName { get; set; }
        [Display(Name = "Position", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Category))]
        public string Position { get; set; }
        [Display(Name = "Code", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Category))]
        public string Code { get; set; }
        [Display(Name = "Color", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Category))]
        public string Color { get; set; }
        [Display(Name = "Effective", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Category))]
        public bool Effective { get; set; }
    }
}