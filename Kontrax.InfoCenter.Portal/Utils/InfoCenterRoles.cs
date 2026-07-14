using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public static class InfoCenterRoles
    {
        public const string _Administrator = "Administrator";
        public const string _SuperUser = "SuperUser";
        public const string _Operator = "Operator";
        public const string _User = "User";
        public const string _District = "District";
        public const string _External = "External";

        public static string Administrator { get { return _Administrator; } }
        public static string SuperUser { get { return _SuperUser; } }
        public static string Operator { get { return _Operator; } }
        public static string User { get { return _User; } }
        public static string District { get { return _District; } }
        public static string External { get { return _External; } }

        public const string AllInternalRoles = _Administrator + "," + _SuperUser + "," + _Operator;
        public const string AllInternalRolesAndDistrict = _Administrator + "," + _SuperUser + "," + _Operator + "," + _District;
        public const string AdminRoles = _Administrator + "," + _SuperUser; 

    }
}