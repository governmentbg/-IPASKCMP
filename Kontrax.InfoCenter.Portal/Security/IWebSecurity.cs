using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.Portal.Security
{
    public interface IWebSecurity
    {
        int GetUserId(string userName);
    }
}
