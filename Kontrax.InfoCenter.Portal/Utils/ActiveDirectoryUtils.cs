using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.DirectoryServices.AccountManagement;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public class ActiveDirectoryUtils
    {
        public static bool CredentialsExist(PrincipalContext context, string username)
        {
            UserPrincipal user = UserPrincipal.FindByIdentity(context, username);
            if (user != null)
            {
                return true;
            }
            return false;
        }

        public static bool ValidateCredentials(PrincipalContext context, string username, string password)
        {
            return context.ValidateCredentials(username, password);
        }

        public static UserPrincipal GetCredentials(PrincipalContext context, string username)
        {
            return UserPrincipal.FindByIdentity(context, username);
        }
    }
}