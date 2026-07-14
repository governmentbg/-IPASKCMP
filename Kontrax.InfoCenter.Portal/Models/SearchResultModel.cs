using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class SearchResultModel
    {
        [DisplayName("Номер")]
        public int ID { get; set; }
        [Display(Name = "ShortDescription", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string NAME { get; set; }
        [Display(Name = "Description", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string DESCRIPTION { get; set; }
        [Display(Name = "TimeStamp", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public System.DateTime TIMESTAMP { get; set; }
        [Display(Name = "Submitter", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string SUBMITTER { get; set; }
        [Display(Name = "NotificationPhone", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string NOTIFICATION_PHONE { get; set; }
        [Display(Name = "Phone", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Submitter))]
        public string SUBMITTER_PHONE { get; set; }
        [Display(Name = "Email", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Submitter))]
        public string EMAIL { get; set; }
        [Display(Name = "Category", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string CATEGORY { get; set; }
        [Display(Name = "CategoryPosition", ResourceType = typeof(ModelRes.SignalSearchModel))]
        public string CATEGORY_POSITION { get; set; }
        [Display(Name = "Script", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string SCRIPT { get; set; }
        [Display(Name = "Address", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string ADDRESS { get; set; }
        [Display(Name = "City", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string CITY { get; set; }
        [Display(Name = "DistrictID", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string DISTRICT { get; set; }
        [Display(Name = "Apartment", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string APARTMENT { get; set; }
        [Display(Name = "BuildingNumber", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string BUILDING_NO { get; set; }
        [Display(Name = "Entrance", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string ENTRANCE { get; set; }
        [Display(Name = "Floor", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string FLOOR { get; set; }
        [Display(Name = "Neighbourhood", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string NEIGHBOURHOOD { get; set; }
        [Display(Name = "ResidentialDistrict", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string RESIDENTIAL_DISTRICT { get; set; }
        [Display(Name = "Street", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string STREET { get; set; }
        [Display(Name = "StreetNo", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string STREET_NO { get; set; }
        [Display(Name = "Status", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string STATUS { get; set; }
        [Display(Name = "ClerkNumber", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Signal))]
        public string CLERK_NUMBER { get; set; }
        [Display(Name ="Въпросник")]
        public string SURVEY { get; set; }
        [Display(Name ="Местоположение")]
        public string LOCATION { get; set; }
        [Display(Name = "Отговорно звено")]
        public string ResponsibleEntity { get; set; }
    }
}