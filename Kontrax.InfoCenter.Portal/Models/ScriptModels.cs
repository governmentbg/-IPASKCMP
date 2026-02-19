using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class Script
    {
        public int ID { get; set; }
        [Required(ErrorMessageResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Messages), ErrorMessageResourceName = "Required")]
        [Display(Name = "Name", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        [Localized(true)]
        public string Name { get; set; }
        [Display(Name = "LocalizedName", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public string LocalizedName { get; set; }
        [Required(ErrorMessageResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Messages), ErrorMessageResourceName = "Required")]
        [Display(Name = "Data", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        [DataType(DataType.MultilineText)]
        public string Data { get; set; }
        [Display(Name = "CreationDate", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public System.DateTime CreationDate { get; set; }
        [Required(ErrorMessageResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Messages), ErrorMessageResourceName = "Required")]
        [Display(Name = "CreatedBy", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public string CreatedBy { get; set; }
        [Display(Name = "Mark", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public string Mark { get; set; }
        [Display(Name = "ResolveMeanDuration", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public Nullable<int> ResolveMeanDuration { get; set; }
        [Display(Name = "ResponsibleEntity", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public string ResponsibleEntity { get; set; }
        [DataType(DataType.MultilineText)]
        [Display(Name = "AdditionalInformation", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public string AdditionalInformation { get; set; }
        [DataType(DataType.MultilineText)]
        [Display(Name = "ContactInformation", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public string ContactInformation { get; set; }
        [Required(ErrorMessageResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Messages), ErrorMessageResourceName = "Required")]
        [Display(Name = "Category", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public Nullable<int> CategoryId { get; set; }
        [Display(Name = "Frequency", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public int FrequencyId { get; set; }
        [Display(Name = "Critical", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public int CriticalId { get; set; }
        [Display(Name = "Reliability", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public int ReliabilityId { get; set; }
        [Display(Name = "Effective", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public bool Effective { get; set; }
        [Display(Name = "Position", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public string Position { get; set; }
        [Display(Name = "URL", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public string Url { get; set; }
        [Display(Name = "ForSignal", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public bool ForSignal { get; set; }
        [Display(Name = "ForInfoRequest", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public bool ForInfoRequest { get; set; }
        [Display(Name = "ForPetition", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public bool ForPetition { get; set; }
        [Display(Name = "ForWithoutAddress", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public bool ForWithoutAddress { get; set; }

        [Display(Name = "Modifiers", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public bool? Modifiers { get; set; }
        [Display(Name = "Code", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public string Code { get; set; }
        [Display(Name = "Color", ResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Script))]
        public string Color { get; set; }

    }
}