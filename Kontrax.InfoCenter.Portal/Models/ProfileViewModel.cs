using System;
using Kontrax.InfoCenter.Portal.Utils;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Globalization;
using System.Web.Security;

namespace Kontrax.InfoCenter.Portal.Models
{
    public class ProfileViewModel
    {
            [Display(Name = "FullName", ResourceType = typeof(ModelRes.Account.UserProfile))]
            public string FullName { get; set; }
            [Display(Name = "Email", ResourceType = typeof(ModelRes.Account.UserProfile))]
            [DataType(DataType.EmailAddress)]
            public string Email { get; set; }
            [Display(Name = "Phone", ResourceType = typeof(ModelRes.Account.UserProfile))]
            public string Phone { get; set; }
            [Display(Name = "PrivacyPolicyConsent", ResourceType = typeof(ModelRes.Account.UserProfile))]
            public bool PrivacyPolicyConsent { get; set; }
            public int UserId { get; set; }
    }
}