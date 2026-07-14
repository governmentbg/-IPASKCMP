using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace Kontrax.InfoCenter.Portal.Controllers.api
{
    public class BaseApiController: ApiController
    {
        protected ILog Logger
        {
            get { return LogManager.GetLogger(GetType()); }
        }
    }
}