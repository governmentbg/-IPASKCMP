using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebMatrix.WebData;

namespace Kontrax.InfoCenter.Portal.Security
{
    public class InfoCenterSecurity: IWebSecurity
    {
        public int GetUserId(string userName)
        {
            return WebSecurity.GetUserId(userName);
        }
    }
}