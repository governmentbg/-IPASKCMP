using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebMatrix.WebData;
using Kontrax.InfoCenter.Portal.Utils;
using System.Data.Entity;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class SubscriptionController : BaseController
    {
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetSignalSubscriptionsJson(int page, int rows, string sidx, string sord)
        {
            var userid = WebSecurity.GetUserId(User.Identity.Name);

            int rowstart = (page * rows) - rows;
            int rowend = page * rows;

            string sortExpression = string.Empty;
            if (!String.IsNullOrEmpty(sidx))
            {
                sortExpression = sidx + " " + sord;
            }
            else
            {
                sortExpression = "ID " + sord;
            }

            var signals = context.SUBSCRIPTIONs.Where(i => i.UserID == userid).ToList();
            var records = (from i in signals
                           select new {
                            ID = i.SIGNAL.ID,
                            TIMESTAMP = i.SIGNAL.TIMESTAMP,
                            NAME = i.SIGNAL.NAME,
                            ADDRESS = i.SIGNAL.ADDRESS,
                            STATUS = i.SIGNAL.STATUS.NAME,
                            //SUBMITTER = i.SIGNAL.SUBMITTER.NAME,
                            CATEGORY = i.SIGNAL.CATEGORY.NAME,
                            SCRIPT = i.SIGNAL.SCRIPT.NAME
                          }).OrderBy(sortExpression).Skip(rowstart).Take(rows);
            var jsonData = new
            {
                total = (signals.Count() > 0 ? (signals.Count() + rows - 1) / rows : 1),
                page = page,
                records = signals.Count(),
                rows = records
            };
            
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetInfoRequestSubscriptionsJson(int page, int rows, string sidx, string sord)
        {
            var userid = WebSecurity.GetUserId(User.Identity.Name);

            int rowstart = (page * rows) - rows;
            int rowend = page * rows;

            string sortExpression = string.Empty;
            if (!String.IsNullOrEmpty(sidx))
            {
                sortExpression = sidx + " " + sord;
            }
            else
            {
                sortExpression = "ID " + sord;
            }

            var inforequests = context.INFOREQUEST_SUBSCRIPTION.Where(i => i.UserID == userid).ToList();
            var records = (from i in inforequests

                           select new {
                                    ID = i.INFO_REQUEST.ID,
                                    TIMESTAMP = i.INFO_REQUEST.TIMESTAMP,
                                    NAME = i.INFO_REQUEST.NAME,
                                    STATUS = i.INFO_REQUEST.STATUS.NAME,
                                    //SUBMITTER = i.INFO_REQUEST.SUBMITTER.NAME,
                                    CATEGORY = i.INFO_REQUEST.CATEGORY.NAME,
                                    SCRIPT = i.INFO_REQUEST.SCRIPT.NAME
                                });
            
            var jsonData = new
            {
                total = (inforequests.Count() > 0 ? (inforequests.Count() + rows - 1) / rows : 1),
                page = page,
                records = inforequests.Count(),
                rows = records
            };

            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }
    }
}
