using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Models;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class StatusController : BaseController
    {
        public ActionResult Index(int id)
        {
            bool elevatedUser = User.IsElevated();
            var status_history = from i in context.STATUS_HISTORY
                                 where i.SIGNAL_ID == id
                                 orderby i.TIMESTAMP descending
                                 select new SignalInformationViewModel
                                 {
                                     TimestampFrom = i.MODIFIED_ON ?? DateTime.Now,
                                     TimestampTo = i.TIMESTAMP,
                                     Username = elevatedUser ? i.MODIFIED_BY: null,
                                     Reason = i.REASON,
                                     Change = "=>" + i.STATUS.NAME
                                 };

            var signal = context.SIGNALs.Find(id);

            var current_status = new SignalInformationViewModel
            {
                TimestampFrom = signal.MODIFIED_ON ?? DateTime.Now,
                TimestampTo = null,
                Username = elevatedUser ? signal.MODIFIED_BY : null,
                Reason = signal.REASON,
                Change = "=>" + signal.STATUS.NAME
            };
            var history = status_history.ToList();
            history.Insert(0, current_status);
            return View(history);
        }

        public JsonResult IndexJson(int id, int page, int rows, string sidx, string sord)
        {
            bool elevatedUser = User.IsElevated();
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

            var status_history = from i in context.STATUS_HISTORY
                                 where i.SIGNAL_ID == id
                                 orderby i.TIMESTAMP descending
                                 select new SignalInformationViewModel
                                 {
                                     TimestampFrom = i.MODIFIED_ON ?? DateTime.Now,
                                     TimestampTo = i.TIMESTAMP,
                                     Username =elevatedUser ? i.MODIFIED_BY : null,
                                     Reason = i.REASON,
                                     Change = i.STATUS.NAME
                                 };

            var signal = context.SIGNALs.Find(id);

            var current_status = new SignalInformationViewModel
            {
                TimestampFrom = signal.MODIFIED_ON ?? DateTime.Now,
                TimestampTo = null,
                Username = elevatedUser ? signal.MODIFIED_BY : null,
                Reason = signal.REASON,
                Change = signal.STATUS.NAME
            };
            var history = status_history.ToList();
 
            history.Insert(0, current_status);
            var jsonData = new
            {
                total = (history.Count > 0 ? (history.Count + rows - 1) / rows : 1),
                page = page,
                records = history.Count,
                rows = history
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        public ActionResult IndexIR(int id)
        {
            bool elevatedUser = User.IsElevated();
            var status_history = from i in context.IR_STATUS_HISTORY
                                 where i.INFOREQUEST_ID == id
                                 orderby i.TIMESTAMP descending
                                 select new SignalInformationViewModel
                                 {
                                     TimestampFrom = i.MODIFIED_ON ?? DateTime.Now,
                                     TimestampTo = i.TIMESTAMP,
                                     Username = elevatedUser ? i.MODIFIED_BY : null,
                                     Reason = i.REASON,
                                     Change = i.STATUS.NAME
                                 };

            var signal = context.INFO_REQUEST.Find(id);

            var current_status = new SignalInformationViewModel
            {
                TimestampFrom = signal.MODIFIED_ON ?? DateTime.Now,
                TimestampTo = null,
                Username = elevatedUser ? signal.MODIFIED_BY : null,
                Reason = signal.REASON,
                Change = signal.STATUS.NAME
            };
            var history = status_history.ToList();
            history.Insert(0, current_status);
            return View(history);
        }

        public JsonResult IndexIRJson(int id, int page, int rows, string sidx, string sord)
        {
            bool elevatedUser = User.IsElevated();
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

            var status_history = from i in context.IR_STATUS_HISTORY
                                 where i.INFOREQUEST_ID == id
                                 orderby i.TIMESTAMP descending
                                 select new SignalInformationViewModel
                                 {
                                     TimestampFrom = i.MODIFIED_ON ?? DateTime.Now,
                                     TimestampTo = i.TIMESTAMP,
                                     Username = elevatedUser ? i.MODIFIED_BY : null,
                                     Reason = i.REASON,
                                     Change = i.STATUS.NAME
                                 };

            var signal = context.INFO_REQUEST.Find(id);

            var current_status = new SignalInformationViewModel
            {
                TimestampFrom = signal.MODIFIED_ON ?? DateTime.Now,
                TimestampTo = null,
                Username = elevatedUser ? signal.MODIFIED_BY : null,
                Reason = signal.REASON,
                Change = signal.STATUS.NAME
            };
            var history = status_history.ToList();
            history.Insert(0, current_status);
            var jsonData = new
            {
                total = (history.Count > 0 ? (history.Count + rows - 1) / rows : 1),
                page = page,
                records = history.Count,
                rows = history
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        public ActionResult IndexPetition(int id)
        {
            bool elevatedUser = User.IsElevated();
            var status_history = from i in context.PETITION_STATUS_HISTORY
                                 where i.PETITION_ID == id
                                 orderby i.TIMESTAMP descending
                                 select new SignalInformationViewModel
                                 {
                                     TimestampFrom = i.MODIFIED_ON ?? DateTime.Now,
                                     TimestampTo = i.TIMESTAMP,
                                     Username = elevatedUser ? i.MODIFIED_BY : null,
                                     Reason = i.REASON,
                                     Change = "=>" + i.PETITION_STATUS.NAME
                                 };

            var signal = context.PETITIONs.Find(id);

            var current_status = new SignalInformationViewModel
            {
                TimestampFrom = signal.MODIFIED_ON ?? DateTime.Now,
                TimestampTo = null,
                Username = elevatedUser ? signal.MODIFIED_BY : null,
                Reason = signal.REASON,
                Change = "=>" + signal.PETITION_STATUS.NAME
            };
            var history = status_history.ToList();
            history.Insert(0, current_status);
            return View(history);
        }

        public JsonResult IndexPetitionJson(int id, int page, int rows, string sidx, string sord)
        {
            bool elevatedUser = User.IsElevated();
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

            var status_history = from i in context.PETITION_STATUS_HISTORY
                                 where i.PETITION_ID == id
                                 orderby i.TIMESTAMP descending
                                 select new SignalInformationViewModel
                                 {
                                     TimestampFrom = i.MODIFIED_ON ?? DateTime.Now,
                                     TimestampTo = i.TIMESTAMP,
                                     Username = elevatedUser ? i.MODIFIED_BY : null,
                                     Reason = i.REASON,
                                     Change = i.PETITION_STATUS.NAME
                                 };

            var signal = context.PETITIONs.Find(id);

            var current_status = new SignalInformationViewModel
            {
                TimestampFrom = signal.MODIFIED_ON ?? DateTime.Now,
                TimestampTo = null,
                Username = elevatedUser ? signal.MODIFIED_BY : null,
                Reason = signal.REASON,
                Change = signal.PETITION_STATUS.NAME
            };
            var history = status_history.ToList();

            history.Insert(0, current_status);
            var jsonData = new
            {
                total = (history.Count > 0 ? (history.Count + rows - 1) / rows : 1),
                page = page,
                records = history.Count,
                rows = history
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Details(int id = 0)
        {
            STATUS_HISTORY status_history = context.STATUS_HISTORY.Find(id);
            if (status_history == null)
            {
                return HttpNotFound();
            }
            return View(status_history);
        }

    }
}