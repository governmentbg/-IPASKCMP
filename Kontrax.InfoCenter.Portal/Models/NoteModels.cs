using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class NoteModel
    {
        public int? Id { get; set; }
        [AllowHtml]
        [Display(Name ="Описание")]
        public string Description { get; set; }
        [Display(Name ="№")]
        public int SignalID { get; set; }
    }
}