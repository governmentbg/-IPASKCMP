using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Kontrax.InfoCenter.Models
{
    public class MessageModel
    {
        public int? Id { get; set; }
        [Required]
        [Display(Name = "Заглавие")]
        public string Title { get; set; }
        [Display(Name = "Подзаглавие")]
        public string Subtitle { get; set; }

        [AllowHtml]
        [Required]
        [Display(Name ="Съдържание")]
        public string Contents { get; set; }
        [Display(Name ="Вид")]
        public int Severity { get; set; }
        [Display(Name = "Валидно от дата")]
        [UIHint("Date")]
        public DateTime ValidFrom { get; set; }
        [Display(Name = "Валидно до дата")]
        [UIHint("Date")]
        public DateTime? ValidTo { get; set; }
        [Display(Name = "Да се показва")]
        public bool IsValid { get; set; }
        [Display(Name = "За район")]
        public int? DistrictId { get; set; }
        [Display(Name = "Потребител")]
        public int UserId { get; set; }
        [Display(Name = "Скрий допълнителните елементи")]
        public bool IsOutlineHidden { get; set; }
    }

    public class MessageViewModel: MessageModel
    {
        [Display(Name = "Район")]
        public string District { get; set; }
        [Display(Name = "Потребител")]
        public string User { get; set; }
    }
}
