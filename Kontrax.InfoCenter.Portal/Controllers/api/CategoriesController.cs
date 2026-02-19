using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Filters;
using Kontrax.InfoCenter.Portal.Models;
using log4net;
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
    public class CategoriesController : BaseApiController
    {
        private readonly InfoCenterEntities db;

        public CategoriesController()
        {
            try
            {
                db = new InfoCenterEntities();
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
            }
        }

        public IEnumerable<CategoryModel> Get()
        {
            try
            {
                var categories = db.CATEGORies.
                            Where(i => i.SCRIPTs.Any(j => j.FOR_SIGNAL) && i.EFECTIVE)
                            .OrderBy(i => i.POSITION)
                    .Select(x => new CategoryModel
                    {
                        ID = x.ID,
                        Name = x.NAME,
                        Code = x.CODE,
                        Color = x.COLOR
                    });

                return categories;
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                return null;
            }
        }

        public class CategoryModel
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Code { get; set; }
            public string Color { get; set; }
        }


    }
}
