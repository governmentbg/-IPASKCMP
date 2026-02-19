using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class TextModel
    {
        [Required(ErrorMessageResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Messages), ErrorMessageResourceName = "Required")]
        [Display(Name = "Locale", ResourceType = typeof(ModelRes.Text))]
        public string Locale { get; set; }
        [AllowHtml]
        [Required(ErrorMessageResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Messages), ErrorMessageResourceName = "Required")]
        [Display(Name = "Value", ResourceType = typeof(ModelRes.Text))]
        public string Value { get; set; }
        [Required(ErrorMessageResourceType = typeof(Kontrax.InfoCenter.DAL.Resources.Messages), ErrorMessageResourceName = "Required")]
        [Display(Name = "Code", ResourceType = typeof(ModelRes.Text))]
        public string Code { get; set; }
        [Display(Name = "Description", ResourceType = typeof(ModelRes.Text))]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }
    }

    public class TextCreateModel: TextModel
    {

    }

    public class TextEditModel : TextModel
    {
        public int ID { get; set; }
    }

    public class TextViewModel : TextModel
    {
        public int ID { get; set; }
    }
}