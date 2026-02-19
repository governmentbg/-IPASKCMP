using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.Models
{
    public class ScriptViewModel
    {
        public string NAME { get; set; }
        public string CODE { get; set; }
        public string COLOR { get; set; }
        [Display(Name = "Отговорно звено")]
        public string RESPONSIBLE_ENTITY { get; set; }
        [Display(Name = "Контактна информация")]
        public string CONTACT_INFORMATION { get; set; }
    }
}
