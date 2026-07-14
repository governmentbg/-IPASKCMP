using InfoCenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public class CultureUtils
    {
        public static string ChangePath(Culture lang, string returnUrl, string ApplicationPath)
        {
            string AppPath = ApplicationPath.EndsWith("/") ? ApplicationPath : ApplicationPath + "/";
            string AppPathWithoutSlash = AppPath.Remove(AppPath.Length-1);
            string ret = returnUrl;
            if (returnUrl.StartsWith(AppPath))
            {
                ret = returnUrl.Substring(AppPath.Length);
            }
            else
            {
                if (returnUrl.StartsWith(AppPathWithoutSlash))
                {
                    ret = returnUrl.Substring(AppPathWithoutSlash.Length);
                }
            }

            if (ret.Length >= 2)
            {
                ret = lang.ToString() + ret.Substring(2);
            }
            else
            {
                ret = lang.ToString();
            }

            ret = AppPath + ret;

            return ret;
        }    
    }
}