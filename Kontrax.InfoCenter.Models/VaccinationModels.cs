using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Kontrax.InfoCenter.Models
{
    public class VaccinationModel
    {
        public int? Id { get; set; }
        [Required]
        [MaxLength(200)]
        [Display(Name = "Имена")]
        public string FullName { get; set; }
        [Required]
        public int RepresentativeType { get; set; }
        [Required]
        [MaxLength(400)]
        [Display(Name = "Дружество")]
        public string CompanyName { get; set; }
        [Required]
        [MaxLength(13)]
        [Display(Name = "ЕИК")]
        public string EIK { get; set; }
        [Required]
        [MaxLength(200)]
        [Display(Name = "Лице за контакт")]
        public string ContactName { get; set; }
        [Required]
        [MaxLength(200)]
        [Display(Name = "Телефон за връзка")]
        public string Phone { get; set; }
        [MaxLength(200)]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Ел. поща за кореспонденция")]
        public string Email { get; set; }

        [Display(Name = "Общ брой на желаещите ваксина")]
        public int Employees { get; set; }
        [Display(Name = "Comirnaty/Pfizer")]
        public int Comirnaty { get; set; }
        [Display(Name = "Vaxzevrial")]
        public int Vaxzevrial { get; set; }
        [Display(Name = "Jansen")]
        public int Jansen { get; set; }
        [Display(Name = "Moderna")]
        public int Moderna { get; set; }

        [Display(Name = "Подходящо помещение")]
        [UIHint("BoolRadio")]
        public bool HasAppropriatePremises { get; set; }
        [Display(Name = "Адрес")]
        public string PremisesAddress { get; set; }
        [UIHint("BoolRadio")]
        public bool HasComputer { get; set; }
        [UIHint("BoolRadio")]
        public bool HasPrinter { get; set; }
        [UIHint("BoolRadio")]
        public bool HasFridge { get; set; }

        [Required]
        [UIHint("Date")]
        [Display(Name = "Дата и начален час")]
        public DateTime StartDate { get; set; }
        [AllowHtml]
        [Display(Name = "Допълнителна информация")]
        public string AdditionalInformation { get; set; }
        public int? UserId { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        [Required]
        public string Time { get; set; }

    }

    public class VaccinationViewModel: VaccinationModel
    {
        public int? PetitionId { get; set; }
        public string Petition { get; set; }
    }
}
