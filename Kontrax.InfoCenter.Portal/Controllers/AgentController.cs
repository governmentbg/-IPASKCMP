using Kontrax.InfoCenter.Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    [Authorize(Roles=Utils.InfoCenterRoles.AllInternalRoles)]
    public class AgentController : BaseController
    {
        [ValidateInput(false)]
        public ActionResult Index(string from, string to, string ucid)
        {
            ViewBag.Phone = from;
            ViewBag.UCID = ucid;
            ViewBag.To = to;

            // from е запазена дума в LINQ
            var inPhone = from;

            var signals = from i in context.SIGNALs.AsNoTracking()
                          where (i.SUBMITTER.PHONE == inPhone)
                          select i.SUBMITTER.NAME;

            var info_requests = from i in context.INFO_REQUEST.AsNoTracking()
                          where (i.SUBMITTER.PHONE == inPhone)
                          select i.SUBMITTER.NAME;

            var distinctNames = signals.Distinct().ToList();
            var distinctInfoRequestNames = info_requests.Distinct().ToList();

            var People = new List<SimplePerson>();

            foreach (var name in distinctNames)
            {
                var last_signal = (from i in context.SIGNALs
                                  where (i.SUBMITTER.PHONE == inPhone && i.SUBMITTER.NAME == name)
                                  orderby i.TIMESTAMP descending
                                       select i).FirstOrDefault();

                var person = new SimplePerson
                {
                    Name = name,
                    Phone = inPhone,
                    NotificationPhone = last_signal.NOTIFICATION_PHONE,
                    Email = last_signal.SUBMITTER.EMAIL
                };

                People.Add(person);
            }

            foreach (var name in distinctInfoRequestNames)
            {
                var last_info_request = (from i in context.INFO_REQUEST
                                   where (i.SUBMITTER.PHONE == inPhone && i.SUBMITTER.NAME == name)
                                   orderby i.TIMESTAMP descending
                                   select i).FirstOrDefault();

                var person = new SimplePerson
                {
                    Name = name,
                    Phone = inPhone,
                    NotificationPhone = last_info_request.SUBMITTER.PHONE,
                    Email = last_info_request.SUBMITTER.EMAIL
                };

                People.Add(person);
            }

            return View(People.GroupBy(p => new {p.Name, p.Phone} )
                .Select(g => g.First())
                .ToList());
        }

    }

}
