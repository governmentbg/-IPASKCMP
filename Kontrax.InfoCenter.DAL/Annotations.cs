using Kontrax.InfoCenter.DAL.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.DAL
{
    [MetadataType(typeof(CLERK_ANSWERMetadata))]
    public partial class CLERK_ANSWER
    {
    }

    [MetadataType(typeof(CLERK_FILEMetadata))]
    public partial class CLERK_FILE
    {
    }

    [MetadataType(typeof(SIGNALMetadata))]
    public partial class SIGNAL
    {
    }

    [MetadataType(typeof(INFO_REQUESTMetadata))]
    public partial class INFO_REQUEST
    {
    }

    [MetadataType(typeof(SCRIPTMetadata))]
    public partial class SCRIPT
    {
    }

    [MetadataType(typeof(SUBMITTERMetadata))]
    public partial class SUBMITTER
    {
    }

    [MetadataType(typeof(PETITION_SUBMITTERMetadata))]
    public partial class PETITION_SUBMITTER
    {
    }

    [MetadataType(typeof(DISTRICTMetadata))]
    public partial class DISTRICT
    {
    }

    [MetadataType(typeof(NOTEMetadata))]
    public partial class NOTE
    {
    }

    [MetadataType(typeof(CATEGORYMetadata))]
    public partial class CATEGORY
    {
    }

    [MetadataType(typeof(SettingMetadata))]
    public partial class SETTING
    {
    }

    [MetadataType(typeof(LOCALIZATIONMetadata))]
    public partial class LOCALIZATION
    {
    }

    [MetadataType(typeof(PETITIONMetadata))]
    public partial class PETITION
    {
    }

    [MetadataType(typeof(PETITION_ANSWERMetadata))]
    public partial class PETITION_ANSWER
    {
    }

    [MetadataType(typeof(PETITION_ANSWER_FILESMetadata))]
    public partial class PETITION_ANSWER_FILES
    {
    }

    public partial class SettingMetadata
    {
        [Display(Name = "TwitterKey", ResourceType = typeof(Settings))]
        public string TWITTER_KEY { get; set; }
        [Display(Name = "TwitterSecret", ResourceType = typeof(Settings))]
        public string TWITTER_SECRET { get; set; }
        [Display(Name = "FacebookID", ResourceType = typeof(Settings))]
        public string FACEBOOK_ID { get; set; }
        [Display(Name = "FacebookSecret", ResourceType = typeof(Settings))]
        public string FACEBOOK_SECRET { get; set; }
        [Display(Name = "HasGoogleAuth", ResourceType = typeof(Settings))]
        public bool HAS_GOOGLE_AUTH { get; set; }
        [Display(Name = "GoogleID", ResourceType = typeof(Settings))]
        public string GOOGLE_ID { get; set; }
        [Display(Name = "GoogleSecret", ResourceType = typeof(Settings))]
        public string GOOGLE_SECRET { get; set; }
        [Display(Name = "HasYahooAuth", ResourceType = typeof(Settings))]
        public bool HAS_YAHOO_AUTH { get; set; }
        [Display(Name = "HasMicrosoftAuth", ResourceType = typeof(Settings))]
        public bool HAS_MICROSOFT_AUTH { get; set; }
        [Display(Name = "GoogleMapsKey", ResourceType = typeof(Settings))]
        public string GOOGLE_MAPS_KEY { get; set; }
        [Display(Name = "HasTwitterAuth", ResourceType = typeof(Settings))]
        public bool HAS_TWITTER_AUTH { get; set; }
        [Display(Name = "HasFacebookAuth", ResourceType = typeof(Settings))]
        public bool HAS_FACEBOOK_AUTH { get; set; }
        [Display(Name = "Logo", ResourceType = typeof(Settings))]
        public byte[] LOGO { get; set; }
        [Display(Name = "Name", ResourceType = typeof(Settings))]
        public string NAME { get; set; }
        [Display(Name = "MicrosoftID", ResourceType = typeof(Settings))]
        public string MICROSOFT_ID { get; set; }
        [Display(Name = "MicrosoftSecret", ResourceType = typeof(Settings))]
        public string MICROSOFT_SECRET { get; set; }
        [Display(Name = "HasLinkedinAuth", ResourceType = typeof(Settings))]
        public bool HAS_LINKEDIN_AUTH { get; set; }
        [Display(Name = "LinkedinKey", ResourceType = typeof(Settings))]
        public string LINKEDIN_KEY { get; set; }
        [Display(Name = "LinkedinSecret", ResourceType = typeof(Settings))]
        public string LINKEDIN_SECRET { get; set; }
        public int ID { get; set; }
        [Display(Name = "ActiveDirectoryDomainName", ResourceType = typeof(Settings))]
        public string AD_DOMAIN_NAME { get; set; }
        [Display(Name = "ActiveDirectoryContainer", ResourceType = typeof(Settings))]
        public string AD_CONTAINER { get; set; }
        [Display(Name = "ActiveDirectoryContextOptions", ResourceType = typeof(Settings))]
        public byte AD_CONTEXT_OPTIONS { get; set; }
        [Display(Name = "ActiveDirectoryStoreUsername", ResourceType = typeof(Settings))]
        public string AD_STORE_USERNAME { get; set; }
        [Display(Name = "ActiveDirectoryStorePassword", ResourceType = typeof(Settings))]
        public string AD_STORE_PASSWORD { get; set; }
        [Display(Name = "HasActiveDirectoryAuth", ResourceType = typeof(Settings))]
        public bool HAS_AD_AUTH { get; set; }
        [Display(Name = "HasRecaptcha", ResourceType = typeof(Settings))]
        public bool HAS_RECAPTCHA { get; set; }
        [Display(Name = "RecaptchaPublicKey", ResourceType = typeof(Settings))]
        public string RECAPTCHA_PUBLIC_KEY { get; set; }
        [Display(Name = "RecaptchaPrivateKey", ResourceType = typeof(Settings))]
        public string RECAPTCHA_PRIVATE_KEY { get; set; }
        [Display(Name = "NearDistance", ResourceType = typeof(Settings))]
        public int NEAR_DISTANCE { get; set; }
        [Display(Name = "ServerURL", ResourceType = typeof(Settings))]
        public int SERVER_URL { get; set; }
        [Display(Name = "DispSignals", ResourceType = typeof(Settings))]
        public int HOMEPAGE_DISP_SIGNALS { get; set; }
        [Display(Name = "AcstreIntegration", ResourceType = typeof(Settings))]
        public bool ACSTRE_INTEGRATION { get; set; }
        [Display(Name = "AllowNoLocationSignal", ResourceType = typeof(Settings))]
        public bool AllowNoLocationSignal { get; set; }
        [Display(Name = "MailFrom", ResourceType = typeof(Settings))]
        [DataType(DataType.EmailAddress)]
        public string MAIL_FROM { get; set; }
        [Display(Name = "Phone", ResourceType = typeof(Settings))]
        public string PHONE { get; set; }
        [Display(Name = "NearestSignalTime", ResourceType = typeof(Settings))]
        public int NEAREST_SIGNAL_TIME { get; set; }
        [Display(Name = "NameEN", ResourceType = typeof(Settings))]
        public string NAME_EN { get; set; }
        [Display(Name = "PreviewAnswers", ResourceType = typeof(Settings))]
        public bool PREVIEW_ANSWERS { get; set; }
        [Display(Name = "PhotoURL", ResourceType = typeof(Settings))]
        public string PhotoURL { get; set; }
        [Display(Name = "PhotoURLLink", ResourceType = typeof(Settings))]
        public string PhotoURLLink { get; set; }
        [Display(Name = "AllowPetition", ResourceType = typeof(Settings))]
        public bool ALLOW_PETITION { get; set; }
        [Display(Name = "BannerServicesURL", ResourceType = typeof(Settings))]
        public string BannerServicesURL { get; set; }
        [Display(Name = "Показвай прикачените файлове публично")]
        public string ShowPublicAttachedDocuments { get; set; }
        [Display(Name = "Показвай статистики за брой дни назад")]
        public string ShowStatsForDays { get; set; }
    }

    public partial class NOTEMetadata
    {
        public int ID { get; set; }
        [Display(Name = "Description", ResourceType = typeof(Note))]
        public string DESCRIPTION { get; set; }
        [Display(Name = "UserID", ResourceType = typeof(Note))]
        public int UserID { get; set; }
        [Display(Name = "Timestamp", ResourceType = typeof(Note))]
        public System.DateTime TIMESTAMP { get; set; }
        public int SIGNAL_ID { get; set; }
    }

    public partial class DISTRICTMetadata
    {
        public int ID { get; set; }
        [Display(Name = "Name", ResourceType = typeof(District))]
        public string NAME { get; set; }
        [Display(Name = "Address", ResourceType = typeof(District))]
        public string ADDRESS { get; set; }
        [Display(Name = "ZIP", ResourceType = typeof(District))]
        public string ZIP { get; set; }
        [Display(Name = "DistrictType", ResourceType = typeof(District))]
        public Nullable<int> DISTRICT_TYPE_ID { get; set; }
        [Display(Name = "Code", ResourceType = typeof(District))]
        public string CODE { get; set; }
        [Display(Name = "Effective", ResourceType = typeof(District))]
        public bool EFECTIVE { get; set; }
        [Display(Name = "LocalizedName", ResourceType = typeof(District))]
        public string LocalizedName { get; set; }
    }

    public partial class PETITION_SUBMITTERMetadata
    {
        [Display(Name = "Phone", ResourceType = typeof(Submitter))]
        [DataType(DataType.PhoneNumber)]
        //[RegularExpression("^(\\+\\d *)?(\\d+)$", ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Phone")]
        [MaxLength(100)]
        public string PHONE { get; set; }
        [Display(Name = "Petition_Name", ResourceType = typeof(Submitter))]
        [Required(ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Required")]
        [MaxLength(100)]
        public string NAME { get; set; }
        //[Required(ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Required")]
        [Display(Name = "Email", ResourceType = typeof(Submitter))]
        [DataType(DataType.EmailAddress)]
        [MaxLength(100)]
        public string EMAIL { get; set; }
    }

    public partial class SUBMITTERMetadata
    {
        [Display(Name = "Phone", ResourceType = typeof(Submitter))]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression("^(\\+\\d *)?(\\d+)$", ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Phone")]
        [StringLength(100)]
        public string PHONE { get; set; }
        [Display(Name = "Name", ResourceType = typeof(Submitter))]
        [Required(ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Required")]
        [StringLength(100)]
        public string NAME { get; set; }
        [Display(Name = "Email", ResourceType = typeof(Submitter))]
        [DataType(DataType.EmailAddress)]
        [StringLength(100)]
        public string EMAIL { get; set; }
    }

    public partial class SIGNALMetadata
    {
        public int ID { get; set; }
        [Display(Name = "TimeStamp", ResourceType = typeof(Signal))]
        public System.DateTime TIMESTAMP { get; set; }
        [Display(Name = "Description", ResourceType = typeof(Signal))]
        [MaxLength]
        public string DESCRIPTION { get; set; }
        [Display(Name = "Location", ResourceType = typeof(Signal))]
        public System.Data.Entity.Spatial.DbGeography LOCATION { get; set; }
        [Display(Name = "Address", ResourceType = typeof(Signal))]
        public string ADDRESS { get; set; }
        [Display(Name = "ShortDescription", ResourceType = typeof(Signal))]
        [Required(ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Required")]
        [StringLength(200)]
        public string NAME { get; set; }
        [Display(Name = "Status", ResourceType = typeof(Signal))]
        public string STATUS_ID { get; set; }
        [Display(Name = "Category", ResourceType = typeof(Signal))]
        [Required(ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Required")]
        public int CATEGORY_ID { get; set; }
        [Display(Name = "Category", ResourceType = typeof(Signal))]
        public int CATEGORY { get; set; }
        [Display(Name = "CID", ResourceType = typeof(Signal))]
        public string CID { get; set; }
        [Display(Name = "Notification", ResourceType = typeof(Signal))]
        public Nullable<bool> NOTIFICATION { get; set; }
        [Display(Name = "ClerkID", ResourceType = typeof(Signal))]
        public string CLERK_ID { get; set; }
        [Display(Name = "ClerkParent", ResourceType = typeof(Signal))]
        public string CLERK_PARENT_ID { get; set; }
        [Display(Name = "ClerkNumber", ResourceType = typeof(Signal))]
        public string CLERK_NUMBER { get; set; }
        [Display(Name = "ClerkLink", ResourceType = typeof(Signal))]
        public string CLERK_LINK { get; set; }
        [Display(Name = "DisplayLink", ResourceType = typeof(Signal))]
        public Nullable<System.Guid> DISPLAY_NUMBER { get; set; }
        [Display(Name = "UserID", ResourceType = typeof(Signal))]
        public Nullable<int> UserID { get; set; }
        [Display(Name = "Submitter", ResourceType = typeof(Signal))]
        public SUBMITTER SUBMITTER { get; set; }
        [Display(Name = "DistrictID", ResourceType = typeof(Signal))]
        public int DISTRICT_ID { get; set; }
        [Display(Name = "TownID", ResourceType = typeof(Signal))]
        public int TOWN_ID { get; set; }
        [Display(Name = "Reason", ResourceType = typeof(Signal))]
        public string REASON { get; set; }
        [Display(Name = "Script", ResourceType = typeof(Signal))]
        [Required]
        public int SCRIPT_ID { get; set; }
        [Display(Name = "Назначен на")]
        public string AssignedUserID { get; set; }
        [Display(Name = "ModifiedBy", ResourceType = typeof(Signal))]
        public string MODIFIED_BY { get; set; }
        [Display(Name = "NotificationPhone", ResourceType = typeof(Signal))]
        public string NOTIFICATION_PHONE { get; set; }
        [Display(Name = "Frequency", ResourceType = typeof(Signal))]
        public int FREQUENCY_ID { get; set; }
        [Display(Name = "Critical", ResourceType = typeof(Signal))]
        public int CRITICAL_ID { get; set; }
        [Display(Name = "Reliability", ResourceType = typeof(Signal))]
        public int RELIABILITY_ID { get; set; }
        [Display(Name = "Street", ResourceType = typeof(Signal))]
        public string STREET { get; set; }
        [Display(Name = "StreetNo", ResourceType = typeof(Signal))]
        public string STREET_NO { get; set; }
        [Display(Name = "City", ResourceType = typeof(Signal))]
        public string CITY { get; set; }
        [Display(Name = "Neighbourhood", ResourceType = typeof(Signal))]
        public string NEIGHBOURHOOD { get; set; }
        [Display(Name = "AssociatedSignal", ResourceType = typeof(Signal))]
        public Nullable<int> ASSOC_SIGNAL_ID { get; set; }
        [Display(Name = "CloseReason", ResourceType = typeof(Signal))]
        public string CLOSE_REASON { get; set; }
        [Display(Name = "BuildingNumber", ResourceType = typeof(Signal))]
        public string BUILDING_NO { get; set; }
        [Display(Name = "Entrance", ResourceType = typeof(Signal))]
        public string ENTRANCE { get; set; }
        [Display(Name="ResidentialDistrict", ResourceType=typeof(Signal))]
        public string RESIDENTIAL_DISTRICT { get; set; }
        [Display(Name = "Floor", ResourceType = typeof(Signal))]
        public string FLOOR { get; set; }
        [Display(Name = "Apartment", ResourceType = typeof(Signal))]
        public string APARTMENT { get; set; }
        [Display(Name = "ModifiedOn", ResourceType = typeof(Signal))]
        public Nullable<System.DateTime> MODIFIED_ON { get; set; }
        [Display(Name = "ClerkDate", ResourceType = typeof(Signal))]
        public Nullable<System.DateTime> CLERK_DATE { get; set; }
    }

    public partial class INFO_REQUESTMetadata
    {
        public int ID { get; set; }
        [Display(Name = "Category", ResourceType = typeof(InfoRequest))]
        [Required(ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Required")]
        public int CATEGORY_ID { get; set; }
        [Display(Name = "Category", ResourceType = typeof(InfoRequest))]
        public int CATEGORY { get; set; }
        [Display(Name = "TimeStamp", ResourceType = typeof(InfoRequest))]
        public System.DateTime TIMESTAMP { get; set; }
        [Display(Name = "Description", ResourceType = typeof(InfoRequest))]
        [MaxLength]
        public string DESCRIPTION { get; set; }
        [Display(Name = "Status", ResourceType = typeof(InfoRequest))]
        public int STATUS_ID { get; set; }
        [Display(Name = "ShortDescription", ResourceType = typeof(InfoRequest))]
        [Required(ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Required")]
        [StringLength(200)]
        public string NAME { get; set; }
        [Display(Name = "CID", ResourceType = typeof(InfoRequest))]
        public string CID { get; set; }
        [Display(Name = "Notification", ResourceType = typeof(InfoRequest))]
        public Nullable<bool> NOTIFICATION { get; set; }
        [Display(Name = "DisplayLink", ResourceType = typeof(Signal))]
        public Nullable<System.Guid> DISPLAY_NUMBER { get; set; }
        [Display(Name = "Script", ResourceType = typeof(InfoRequest))]
        //Типът не е задължителен
        //[Required]
        public int? SCRIPT_ID { get; set; }
        [Display(Name = "Frequency", ResourceType = typeof(InfoRequest))]
        public int FREQUENCY_ID { get; set; }
        [Display(Name = "Reliability", ResourceType = typeof(InfoRequest))]
        public int RELIABILITY_ID { get; set; }
        [Display(Name = "UserID", ResourceType = typeof(InfoRequest))]
        public Nullable<int> UserID { get; set; }
        [Display(Name = "Reason", ResourceType = typeof(InfoRequest))]
        public string REASON { get; set; }
        [Display(Name = "ModifiedBy", ResourceType = typeof(InfoRequest))]
        public string MODIFIED_BY { get; set; }
        [Display(Name = "ModifiedOn", ResourceType = typeof(InfoRequest))]
        public Nullable<System.DateTime> MODIFIED_ON { get; set; }
    }

    public partial class SCRIPTMetadata
    {
        public int ID { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Required")]
        [Display(Name = "Name", ResourceType = typeof(Script))]
        public string NAME { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Required")]
        [Display(Name = "Data", ResourceType = typeof(Script))]
        [DataType(DataType.MultilineText)]
        public string DATA { get; set; }
        [Display(Name = "CreationDate", ResourceType = typeof(Script))]
        public System.DateTime CREATION_DATE { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Required")]
        [Display(Name = "CreatedBy", ResourceType = typeof(Script))]
        public string CREATED_BY { get; set; }
        [Display(Name = "Mark", ResourceType = typeof(Script))]
        public string MARK { get; set; }
        [Display(Name = "ResolveMeanDuration", ResourceType = typeof(Script))]
        public Nullable<int> RESOLVE_MEAN_DURATION { get; set; }
        [Display(Name = "ResponsibleEntity", ResourceType = typeof(Script))]
        public string RESPONSIBLE_ENTITY { get; set; }
        [DataType(DataType.MultilineText)]
        [Display(Name = "AdditionalInformation", ResourceType = typeof(Script))]
        public string ADDITIONAL_INFORMATION { get; set; }
        [DataType(DataType.MultilineText)]
        [Display(Name = "ContactInformation", ResourceType = typeof(Script))]
        public string CONTACT_INFORMATION { get; set; }
        [Display(Name = "Category", ResourceType = typeof(Script))]
        public Nullable<int> CATEGORY_ID { get; set; }
        [Display(Name = "Frequency", ResourceType = typeof(Script))]
        public int FREQUENCY_ID { get; set; }
        [Display(Name = "Critical", ResourceType = typeof(Script))]
        public int CRITICAL_ID { get; set; }
        [Display(Name = "Reliability", ResourceType = typeof(Script))]
        public int RELIABILITY_ID { get; set; }
        [Display(Name = "Effective", ResourceType = typeof(Script))]
        public int EFECTIVE { get; set; }
        [Display(Name = "Position", ResourceType = typeof(Script))]
        public string POSITION { get; set; }
        [Display(Name = "URL", ResourceType = typeof(Script))]
        public string URL { get; set; }
        [Display(Name = "ForSignal", ResourceType = typeof(Script))]
        public bool FOR_SIGNAL { get; set; }
        [Display(Name = "ForInfoRequest", ResourceType = typeof(Script))]
        public bool FOR_INFO_REQUEST { get; set; }
        [Display(Name = "ForPetition", ResourceType = typeof(Script))]
        public bool FOR_PETITION { get; set; }
        [Display(Name = "ForWithoutAddress", ResourceType = typeof(Script))]
        public bool FOR_WITHOUT_ADDRESS { get; set; }
        [Display(Name = "LocalizedName", ResourceType = typeof(Script))]
        public string LocalizedName { get; set; }
        [Display(Name = "Modifiers", ResourceType = typeof(Script))]
        public string MODIFIER { get; set; }
    }
    
    public partial class CATEGORYMetadata
    {
        public int ID { get; set; }
        [Display(Name = "Name", ResourceType = typeof(Category))]
        public string NAME { get; set; }
        [Display(Name = "Position", ResourceType = typeof(Category))]
        public string POSITION { get; set; }
        [Display(Name = "Code", ResourceType = typeof(Category))]
        public string CODE { get; set; }
        [Display(Name = "LocalizedName", ResourceType = typeof(Category))]
        public string LocalizedName { get; set; }
        [Display(Name = "Effective", ResourceType = typeof(Category))]
        public bool EFECTIVE { get; set; }
    }

    public partial class CLERK_ANSWERMetadata
    {
        public int ID { get; set; }
        public int SIGNAL_ID { get; set; }
        [Display(Name = "SignalGUID", ResourceType = typeof(ClearkAnswer))]
        public string SignalGUID { get; set; }
        [Display(Name = "AnswerGUID", ResourceType = typeof(ClearkAnswer))]
        public string AnswerGUID { get; set; }
        [Display(Name = "RegistrationNumber", ResourceType = typeof(ClearkAnswer))]
        public string RegistrationNumber { get; set; }
        [Display(Name = "Annotation", ResourceType = typeof(ClearkAnswer))]
        public string Annotation { get; set; }
        [Display(Name = "StartURL", ResourceType = typeof(ClearkAnswer))]
        public string StartURL { get; set; }
        [Display(Name = "RegistrationDate", ResourceType = typeof(ClearkAnswer))]
        public System.DateTime RegistrationDate { get; set; }
        [Display(Name = "Organization", ResourceType = typeof(ClearkAnswer))]
        public string Organization { get; set; }
        [Display(Name = "Employee", ResourceType = typeof(ClearkAnswer))]
        public string Employee { get; set; }
        [Display(Name = "Status", ResourceType = typeof(ClearkAnswer))]
        public int STATUS_ID { get; set; }
        [Display(Name = "ChangeOn", ResourceType = typeof(ClearkAnswer))]
        public System.DateTime StatusChangeOn { get; set; }
        [Display(Name = "ChangeBy", ResourceType = typeof(ClearkAnswer))]
        public string StatusChangeBy { get; set; }

    }

    public partial class CLERK_FILEMetadata
    {
        public int ID { get; set; }
        [Display(Name = "Name", ResourceType = typeof(ClearkFiles))]
        public string NAME { get; set; }
        [Display(Name = "FileID", ResourceType = typeof(ClearkFiles))]
        public int FILE_ID { get; set; }
        public int ANSWER_ID { get; set; }
    }

    public partial class LOCALIZATIONMetadata
    {
        [Display(Name = "Locale", ResourceType = typeof(Localization))]
        public int LOCALE { get; set; }
        [Display(Name = "OriginalValue", ResourceType = typeof(Localization))]
        public int OriginalValue { get; set; }
        [Display(Name = "Table", ResourceType = typeof(Localization))]
        public string TABLE { get; set; }
        [Display(Name = "Column", ResourceType = typeof(Localization))]
        public string COLUMN { get; set; }
        [Display(Name = "Key", ResourceType = typeof(Localization))]
        public int KEY { get; set; }
        [Display(Name = "Value", ResourceType = typeof(Localization))]
        public string VALUE { get; set; }
    }

    public partial class PETITION_ANSWERMetadata
    {
        public int ID { get; set; }
        public int PETITION_ID { get; set; }
        [Display(Name = "PetitionGUID", ResourceType = typeof(PetitionAnswer))]
        public string PetitionGUID { get; set; }
        [Display(Name = "AnswerGUID", ResourceType = typeof(PetitionAnswer))]
        public string AnswerGUID { get; set; }
        [Display(Name = "RegistrationNumber", ResourceType = typeof(PetitionAnswer))]
        public string RegistrationNumber { get; set; }
        [Display(Name = "Annotation", ResourceType = typeof(PetitionAnswer))]
        public string Annotation { get; set; }
        [Display(Name = "StartURL", ResourceType = typeof(PetitionAnswer))]
        public string StartURL { get; set; }
        [Display(Name = "RegistrationDate", ResourceType = typeof(PetitionAnswer))]
        public System.DateTime RegistrationDate { get; set; }
        [Display(Name = "Organization", ResourceType = typeof(PetitionAnswer))]
        public string Organization { get; set; }
        [Display(Name = "Employee", ResourceType = typeof(PetitionAnswer))]
        public string Employee { get; set; }
    }

    public partial class PETITION_ANSWER_FILESMetadata
    {
        public int ID { get; set; }
        [Display(Name = "Name", ResourceType = typeof(PetitionFiles))]
        public string NAME { get; set; }
        [Display(Name = "FileID", ResourceType = typeof(PetitionFiles))]
        public int FILE_ID { get; set; }
        public int ANSWER_ID { get; set; }
    }

    public partial class PETITIONMetadata
    {
        public int ID { get; set; }
        [Display(Name = "TimeStamp", ResourceType = typeof(Petition))]
        public System.DateTime TIMESTAMP { get; set; }
        [Display(Name = "Description", ResourceType = typeof(Petition))]
        [MaxLength]
        public string DESCRIPTION { get; set; }
        [Display(Name = "ShortDescription", ResourceType = typeof(Petition))]
        [Required(ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Required")]
        [StringLength(200)]
        public string NAME { get; set; }
        [Display(Name = "Status", ResourceType = typeof(Petition))]
        public string STATUS_ID { get; set; }
        [Display(Name = "Category", ResourceType = typeof(Petition))]
        [Required(ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Required")]
        public int CATEGORY_ID { get; set; }
        [Display(Name = "Category", ResourceType = typeof(Petition))]
        public int CATEGORY { get; set; }
        [Display(Name = "ClerkID", ResourceType = typeof(Petition))]
        public string CLERK_ID { get; set; }
        [Display(Name = "ClearkNumber", ResourceType = typeof(Petition))]
        public string CLERK_NUMBER { get; set; }
        [Display(Name = "ClearkLink", ResourceType = typeof(Petition))]
        public string CLERK_LINK { get; set; }
        [Display(Name = "UserID", ResourceType = typeof(Petition))]
        public Nullable<int> UserID { get; set; }        
        [Display(Name = "DistrictID", ResourceType = typeof(Petition))]
        public int DISTRICT_ID { get; set; }
        [Display(Name = "Reason", ResourceType = typeof(Petition))]
        public string REASON { get; set; }
        [Display(Name = "Script", ResourceType = typeof(Petition))]
        [Required]
        public int SCRIPT_ID { get; set; }
        [Display(Name = "Submitter", ResourceType = typeof(Petition))]
        public PETITION_SUBMITTER SUBMITTER { get; set; }
        [Display(Name = "ModifiedBy", ResourceType = typeof(Petition))]
        public string MODIFIED_BY { get; set; }
        [Display(Name = "ModifiedOn", ResourceType = typeof(Petition))]
        public Nullable<System.DateTime> MODIFIED_ON { get; set; }
        [Display(Name = "NotificationPhone", ResourceType = typeof(Petition))]
        public string NOTIFICATION_PHONE { get; set; }
        [Display(Name = "Street", ResourceType = typeof(Petition))]
        public string STREET { get; set; }
        [Display(Name = "StreetNo", ResourceType = typeof(Petition))]
        public string STREET_NO { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resources.Messages), ErrorMessageResourceName = "Required")]
        [Display(Name = "City", ResourceType = typeof(Petition))]
        public string CITY { get; set; }
        [Display(Name = "Neighbourhood", ResourceType = typeof(Petition))]
        public string NEIGHBOURHOOD { get; set; }
        [Display(Name = "CloseReason", ResourceType = typeof(Petition))]
        public string CLOSE_REASON { get; set; }
        [Display(Name = "BuildingNumber", ResourceType = typeof(Petition))]
        public string BUILDING_NO { get; set; }
        [Display(Name = "Entrance", ResourceType = typeof(Petition))]
        public string ENTRANCE { get; set; }
        [Display(Name = "ResidentialDistrict", ResourceType = typeof(Petition))]
        public string RESIDENTIAL_DISTRICT { get; set; }
        [Display(Name = "Floor", ResourceType = typeof(Petition))]
        public string FLOOR { get; set; }
        [Display(Name = "Apartment", ResourceType = typeof(Petition))]
        public string APARTMENT { get; set; }
        [Display(Name = "ClerkDate", ResourceType = typeof(Petition))]
        public Nullable<System.DateTime> CLERK_DATE { get; set; }
    }
}
