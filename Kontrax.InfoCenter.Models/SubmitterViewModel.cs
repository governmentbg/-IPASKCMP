using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.Models
{
    public class SubmitterViewModel
    {
        [Display(Name ="Име")]
        public string NAME { get; set; }
        [Display(Name = "Телефон")]
        public string PHONE { get; set; }
        [Display(Name = "Email адрес за известяване")]
        public string EMAIL { get; set; }
    }
}
