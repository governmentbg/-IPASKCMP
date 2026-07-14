using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Filters;
using Kontrax.InfoCenter.Portal.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Kontrax.InfoCenter.Portal.Controllers.api
{
    [Authorize]
    [JwtAuthentication]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class ScriptsController : BaseApiController
    {
        private readonly InfoCenterEntities db;

        public ScriptsController()
        {
            db = new InfoCenterEntities();
        }

        public IEnumerable<ScriptModel> Get(int id)
        {
            var scripts = db.SCRIPTs
                .Where(s => s.CATEGORY_ID == id && s.FOR_SIGNAL && s.EFECTIVE)
                .OrderBy(s => s.POSITION)
                .Select(s => new ScriptModel
                {
                    ID = s.ID,
                    Name = s.NAME,
                    Code = s.CODE,
                    Color = s.COLOR
                })
                ;

            return scripts;
        }

        public class ScriptModel
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Code { get; set; }
            public string Color { get; set; }
        }

    }
}
