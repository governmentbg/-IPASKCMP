using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

//namespace Kontrax.InfoCenter.Portal
//{
public static class UserExtensions
{
    public static bool IsElevated(this System.Security.Principal.IPrincipal User)
    {
        return User.IsInRole(Kontrax.InfoCenter.Portal.Utils.InfoCenterRoles.SuperUser) || User.IsInRole(Kontrax.InfoCenter.Portal.Utils.InfoCenterRoles.Operator) || User.IsInRole(Kontrax.InfoCenter.Portal.Utils.InfoCenterRoles.Administrator);
    }

    public static bool IsAdminGroup(this System.Security.Principal.IPrincipal User)
    {
        return User.IsInRole(Kontrax.InfoCenter.Portal.Utils.InfoCenterRoles.SuperUser) || User.IsInRole(Kontrax.InfoCenter.Portal.Utils.InfoCenterRoles.Administrator);
    }

    public static bool IsSuperUser(this System.Security.Principal.IPrincipal User)
    {
        return User.IsInRole(Kontrax.InfoCenter.Portal.Utils.InfoCenterRoles.SuperUser);
    }

    public static bool IsUser(this System.Security.Principal.IPrincipal User)
    {
        return User.IsInRole(Kontrax.InfoCenter.Portal.Utils.InfoCenterRoles.User);
    }

    public static bool IsAdministrator(this System.Security.Principal.IPrincipal User)
    {
        return User.IsInRole(Kontrax.InfoCenter.Portal.Utils.InfoCenterRoles.Administrator);
    }

    public static bool IsDistrict(this System.Security.Principal.IPrincipal User)
    {
        return User.IsInRole(Kontrax.InfoCenter.Portal.Utils.InfoCenterRoles.District);
    }

    public static bool IsExternal(this System.Security.Principal.IPrincipal User)
    {
        return User.IsInRole(Kontrax.InfoCenter.Portal.Utils.InfoCenterRoles.External);
    }
}
//}