using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Kontrax.InfoCenter.Models
{
    public class FeedbackModel
    {
        public int? Id { get; set; }
        [Display(Name = "Статус")]
        public int Status { get; set; }
        [AllowHtml]
        [Required]
        [Display(Name = "Съдържание")]
        public string Contents { get; set; }
        [Display(Name = "Потребител")]
        public int UserId { get; set; }
        [Display(Name = "Дата на създаване")]
        public DateTime CreateDate { get; set; }
    }

    public class FeedbackViewModel: FeedbackModel
    {
        [Display(Name = "Статус")]
        public string StatusName { get; set; }
        [Display(Name = "Потребител")]
        public string User { get; set; }
    }
}
