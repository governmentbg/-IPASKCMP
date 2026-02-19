using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.Models
{
    public class SignalViewModel
    {
        public int ID { get; set; }
        public string IP { get; set; }
        public string UserAgent { get; set; }
        [Display(Name = "Време на подаване")]
        public System.DateTime TIMESTAMP { get; set; }
        [Display(Name = "Подробно описание")]
        [MaxLength]
        public string DESCRIPTION { get; set; }
        [Display(Name = "Приблизителен адрес")]
        public string ADDRESS { get; set; }
        [Display(Name = "Кратко описание")]
        [Required(ErrorMessage = "Задължително поле")]
        [StringLength(200)]
        public string NAME { get; set; }
        [Display(Name = "Статус")]
        public int STATUS_ID { get; set; }
        [Display(Name = "Категория")]
        [Required(ErrorMessage = "Задължително поле")]
        public int CATEGORY_ID { get; set; }
        [Display(Name = "Call ID")]
        public string CID { get; set; }
        [Display(Name = "Известяване")]
        public Nullable<bool> NOTIFICATION { get; set; }
        [Display(Name = "Преписка номер")]
        public string CLERK_ID { get; set; }
        [Display(Name = "Преписка родител")]
        public string CLERK_PARENT_ID { get; set; }
        [Display(Name = "Деловоден номер")]
        public string CLERK_NUMBER { get; set; }
        [Display(Name = "Деловоден линк")]
        public string CLERK_LINK { get; set; }
        [Display(Name = "Връзка")]
        public Nullable<System.Guid> DISPLAY_NUMBER { get; set; }
        [Display(Name = "Потребител")]
        public Nullable<int> UserID { get; set; }
        [Display(Name = "Подател")]
        public SubmitterViewModel SUBMITTER { get; set; }
        [Display(Name = "Район")]
        public int? DISTRICT_ID { get; set; }
        [Display(Name = "Зона")]
        public int TOWN_ID { get; set; }
        [Display(Name = "Причина")]
        public string REASON { get; set; }
        [Display(Name = "Тип")]
        [Required]
        public int? SCRIPT_ID { get; set; }
        [Display(Name = "Назначен на")]
        public int? AssignedUserID { get; set; }
        public string AssignedUserName { get; set; }
        [Display(Name = "Променено от")]
        public string MODIFIED_BY { get; set; }
        [Display(Name = "Тел. за известяване")]
        public string NOTIFICATION_PHONE { get; set; }
        [Display(Name = "Честота")]
        public int FREQUENCY_ID { get; set; }
        [Display(Name = "Критичност")]
        public int CRITICAL_ID { get; set; }
        [Display(Name = "Достоверност")]
        public int RELIABILITY_ID { get; set; }
        [Display(Name = "Улица")]
        public string STREET { get; set; }
        [Display(Name = "№")]
        public string STREET_NO { get; set; }
        [Display(Name = "Нас. място")]
        public string CITY { get; set; }
        [Display(Name = "ж.к.")]
        public string NEIGHBOURHOOD { get; set; }
        [Display(Name = "Свързан сигнал")]
        public Nullable<int> ASSOC_SIGNAL_ID { get; set; }
        [Display(Name = "Причина за приключване")]
        public string CLOSE_REASON { get; set; }
        [Display(Name = "Блок №")]
        public string BUILDING_NO { get; set; }
        [Display(Name = "Вход")]
        public string ENTRANCE { get; set; }
        [Display(Name = "кв.")]
        public string RESIDENTIAL_DISTRICT { get; set; }
        [Display(Name = "Етаж")]
        public string FLOOR { get; set; }
        [Display(Name = "Апартамент")]
        public string APARTMENT { get; set; }
        [Display(Name = "Променено на")]
        public Nullable<System.DateTime> MODIFIED_ON { get; set; }
        [Display(Name = "Заведен на")]
        public Nullable<System.DateTime> CLERK_DATE { get; set; }
        [Display(Name = "Преглеждания")]
        public int VIEWS { get; set; }
        public List<ImageViewModel> IMAGEs { get; set; }
        public UserProfileViewModel UserProfile { get; set; }
        public short LocationType { get; set; }
        [Display(Name ="Местоположение")]
        public System.Data.Entity.Spatial.DbGeography LOCATION { get; set; }
        public System.Data.Entity.Spatial.DbGeography POLYGON { get; set; }
        public System.Data.Entity.Spatial.DbGeography POLYLINE { get; set; }
        public int CHANNEL { get; set; }
        public int? FEEDBACK { get; set; }
        public StatusViewModel STATUS { get; set; }
        [Display(Name = "Категория")]
        public CategoryViewModel CATEGORY { get; set; }
        public ScriptViewModel SCRIPT { get; set; }
        public string FEEDBACK_REASON { get; set; }
        public bool HasSurvey { get; set; }
        public List<SurveyViewModel> Surveys { get; set; }
        public DistrictViewModel DISTRICT { get; set; }
        public TownViewModel Town { get; set; }
        public SimpleSignalViewModel ParentSignal { get; set; }
    }
}
