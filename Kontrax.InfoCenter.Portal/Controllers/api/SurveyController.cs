using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Kontrax.InfoCenter.Portal.Controllers.api
{
    [Authorize]
    [JwtAuthentication]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class SurveyController : BaseApiController
    {
        private readonly InfoCenterEntities db;

        public SurveyController()
        {
            db = new InfoCenterEntities();
        }

        [HttpGet]
        public string GetQuestionsForScript(int id)
        {
            var questions = db.SCRIPTs
                .Where(s => s.ID == id)
                .Select(s => s.DATA)
                .FirstOrDefault();

            return questions;
        }
    }
}
