using Kontrax.InfoCenter.Portal.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Globalization;
using System.Web.Security;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class UsersContext : DbContext
    {
        public UsersContext()
            : base("DefaultConnection")
        {
        }

        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<ExternalUserInformation> ExternalUsers { get; set; }
    }

    [Table("ExtraUserInformation")]
    public class ExternalUserInformation
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Link { get; set; }
        public bool? Verified { get; set; }
    }

    [Table("UserProfile")]
    public class UserProfile
    {
        [Key]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }
        [Display(Name = "UserName", ResourceType = typeof(ModelRes.Account.UserProfile))]
        public string UserName { get; set; }
        [Display(Name = "FullName", ResourceType = typeof(ModelRes.Account.UserProfile))]
        public string FullName { get; set; }
        [Display(Name = "Email", ResourceType = typeof(ModelRes.Account.UserProfile))]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Display(Name = "Notification", ResourceType = typeof(ModelRes.Account.UserProfile))]
        public bool Notification { get; set; }
        [Display(Name = "PIN", ResourceType = typeof(ModelRes.Account.UserProfile))]
        public string PIN { get; set; }
        [Display(Name = "IsDomainUser", ResourceType = typeof(ModelRes.Account.UserProfile))]
        public bool IsDomainUser { get; set; }
        [Display(Name = "IsDisabled", ResourceType = typeof(ModelRes.Account.UserProfile))]
        public bool IsDisabled { get; set; }
        [Display(Name = "Phone", ResourceType = typeof(ModelRes.Account.UserProfile))]
        public string Phone { get; set; }
        public bool PrivacyPolicyConsent { get; set; }
        public Nullable<System.DateTime> PrivacyPolicyModificationDate { get; set; }
        public int? DistrictId { get; set; }
        public bool IsAllowedAddAnswers { get; set; }
    }

    public class RegisterExternalLoginModel
    {
        [Required(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "Required")]
        [Display(Name = "Потребителско име")]
        public string UserName { get; set; }

        [Display(Name = "Пълно име")]
        public string FullName { get; set; }

        [Display(Name = "Телефон")]
        public string Phone { get; set; }
        [Display(Name = "Email")]
        public string Email { get; set; }

        public string ExternalLoginData { get; set; }
    }

    public class LocalPasswordModel
    {
        [Required(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "Required")]
        [DataType(DataType.Password)]
        [Display(Name = "CurrentPassword", ResourceType = typeof(ModelRes.Account.LoginModel))]
        public string OldPassword { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "Required")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "NewPassword", ResourceType = typeof(ModelRes.Account.LoginModel))]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "ConfirmNewPassword", ResourceType = typeof(ModelRes.Account.LoginModel))]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }

    public class LoginModel
    {
        [Required(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "Required")]
        [Display(Name = "UserName", ResourceType = typeof(ModelRes.Account.LoginModel))]
        public string UserName { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "Required")]
        [DataType(DataType.Password)]
        [Display(Name = "Password", ResourceType = typeof(ModelRes.Account.LoginModel))]
        public string Password { get; set; }

        [Display(Name = "RememberMe", ResourceType = typeof(ModelRes.Account.LoginModel))]
        public bool RememberMe { get; set; }
    }

    public class RegisterModel
    {
        [Required(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "Required")]
        [Display(Name = "IsDomainUser", ResourceType = typeof(ModelRes.Account.RegisterModel))]
        [DefaultValue(false)]
        public bool IsDomainUser { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "Required")]
        [Display(Name = "UserName", ResourceType = typeof(ModelRes.Account.LoginModel))]
        [RegularExpression(@"(\S)+", ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "WhiteSpaceNotAllowed")]
        [System.Web.Mvc.Remote("IsUID_Available", "Account")]
        public string UserName { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "Required")]
        [Display(Name = "FullName", ResourceType = typeof(ModelRes.Account.LoginModel))]
        public string FullName { get; set; }

        [Display(Name = "Email", ResourceType = typeof(ModelRes.Account.LoginModel))]
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "Required")]
        public string Email { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "Required")]
        [StringLength(100, MinimumLength = 6, ErrorMessageResourceName = "StringLength", ErrorMessageResourceType = typeof(ModelRes.General))]
        [DataType(DataType.Password)]
        [Display(Name = "Password", ResourceType = typeof(ModelRes.Account.RegisterModel))]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "ConfirmPassword", ResourceType = typeof(ModelRes.Account.RegisterModel))]
        [Compare("Password", ErrorMessageResourceName = "PasswordsDoNotMatch", ErrorMessageResourceType = typeof(ModelRes.Account.RegisterModel))]
        public string ConfirmPassword { get; set; }

        [Display(Name = "UserRole", ResourceType = typeof(ModelRes.Account.RegisterModel))]
        [DefaultValue("User")]
        public string UserRole { get; set; }

        [Display(Name = "Phone", ResourceType = typeof(ModelRes.Account.LoginModel))]
        [RegularExpression("^(\\+\\d *)?(\\d+)$", ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "PhoneMsg")]
        public string Phone { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "Required")]
        [Mandatory(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "Mandatory")]
        [Display(Name = "AgreeWithTOS", ResourceType = typeof(ModelRes.Account.RegisterModel))]
        public bool AgreeWithTos { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "Required")]
        [Mandatory(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "MandatoryConsent")]
        [Display(Name = "UserConsent", ResourceType = typeof(ModelRes.Account.RegisterModel))]
        public bool UserConsent { get; set; }

        [Display(Name = "Район")]
        public int? DistrictID { get; set; }
        [Display(Name = "Възможност да добавя отговори")]
        public bool IsAllowedAddAnswers { get; set; }
    }

    public class ExternalLogin
    {
        public string Provider { get; set; }
        public string ProviderDisplayName { get; set; }
        public string ProviderUserId { get; set; }
    }

    public class ExternalLoginModel
    {
        public string Provider { get; set; }
        public string ProviderUserId { get; set; }
        public string Token { get; set; }
        public string FullName { get; set; }
    }

    public class AccountSearchModel
    {
        public string UserName { get; set; }
        public string UserEMail { get; set; }
        public string UserRole { get; set; }
    }

    public class ResetAccountModel
    {
        [Required(ErrorMessageResourceType = typeof(ModelRes.General), ErrorMessageResourceName = "Required")]
        [Display(Name = "UserName", ResourceType = typeof(ModelRes.Account.ResetAccountModel))]
        public string UserName { get; set; }
    }

    public class InvalidUserModel : ResetAccountModel
    {

    }


    public class ResetPasswordConfirmModel
    {

        public string Token { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "NewPassword", ResourceType = typeof(ModelRes.Account.ResetPasswordConfirmModel))]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "ConfirmPassword", ResourceType = typeof(ModelRes.Account.ResetPasswordConfirmModel))]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }

    public class ChangePasswordModel
    {
        [Required]
        [MinLength(6)]
        public string OldPassword { get; set; }
        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; }
        [Required]
        [MinLength(6)]
        public string ConfirmPassword { get; set; }
    }

    public class UserOutputData
    {
        public string id { get; set; }
        public string name { get; set; }
        public string given_name { get; set; }
        public string email { get; set; }
        public string picture { get; set; }
        public string local_user_name { get; set; }
    }

    public class GoogleAccessToken
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
        public string id_token { get; set; }
        public string refresh_token { get; set; }
    }


    public class FacebookAccessToken
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
    }

    public class UserViewModel
    {
        public UserProfile User { get; set; }
        public List<ExternalLogin> ExternalLogins { get; set; }
    }

}
