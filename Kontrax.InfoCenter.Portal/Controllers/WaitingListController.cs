using Kontrax.InfoCenter.Portal.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Caching;
using System.Web.Mvc;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
    public class WaitingListController : BaseController
    {
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetAvailableSignals()
        {
            var signals = context.SIGNALs.Where(i => i.STATUS_ID == States.Status.New).OrderBy(i => i.TIMESTAMP).Select(i => i.ID).Take(100).ToList();
            var already_assigned_signals = InfoCenterApplication.OperatorSignals.GetAllObjects();
            var available_signals = signals.Except(already_assigned_signals);

            return Json(available_signals.Count(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAvailableVaccinations()
        {
            var vaccinations = context.VACCINATIONs.Where(i => i.Status == 1).OrderBy(i => i.CreatedDate).Select(i => i.ID).Take(100).ToList();
            var already_assigned_vaccinations = InfoCenterApplication.OperatorVaccinations.GetAllObjects();
            var available_vaccinations = vaccinations.Except(already_assigned_vaccinations);

            return Json(available_vaccinations.Count(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAvailableInfoRequests()
        {
            var signals = context.INFO_REQUEST.Where(i => i.STATUS_ID == States.Status.New).OrderBy(i => i.TIMESTAMP).Select(i => i.ID).Take(100).ToList();
            var already_assigned_info_requests = InfoCenterApplication.OperatorInfoRequests.GetAllObjects();
            var available_info_requests = signals.Except(already_assigned_info_requests);

            return Json(available_info_requests.Count(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAvailableWaitingResponse()
        {
            context.Database.Log = message => Trace.Write(message);
            var response = context.SIGNALs.Include("CLERK_ANSWER")
                .Where(i => (i.STATUS_ID == States.Status.AwaitingResponse)
                        && (!i.CLERK_ANSWER.Any() 
                                || 
                                i.CLERK_ANSWER.Any(j => j.STATUS_ID != 3)
                            )
                        )
                .OrderBy(i => i.TIMESTAMP).Select(i => i.ID).
                Take(100).
                ToList();
            var already_assigned_response = InfoCenterApplication.OperatorSignals.GetAllObjects();
            var available_signals = response.Except(already_assigned_response);

            return Json(available_signals.Count(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAvailableWaitingPetitionResponses()
        {
            using (var dbContextTransaction = context.Database.BeginTransaction(System.Data.IsolationLevel.Snapshot))
            {
                var response = context.PETITIONs.AsNoTracking().Where(i => i.STATUS_ID == States.PetitionStatus.AwaitingResponse).OrderBy(i => i.TIMESTAMP).Select(i => i.ID).Take(100).ToList();
                var already_assigned_response = InfoCenterApplication.OperatorPetitions.GetAllObjects();
                var available_petitions = response.Except(already_assigned_response);

                return Json(available_petitions.Count(), JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult GetAvailableWaitingPetitions()
        {
            using (var dbContextTransaction = context.Database.BeginTransaction(System.Data.IsolationLevel.Snapshot))
            {
                var petition = context.PETITIONs.AsNoTracking().Where(i => i.STATUS_ID == States.PetitionStatus.New).OrderBy(i => i.TIMESTAMP).Select(i => i.ID).Take(100).ToList();
                var already_assigned_petitions = InfoCenterApplication.OperatorPetitions.GetAllObjects();
                var available_petitions = petition.Except(already_assigned_petitions);

                return Json(available_petitions.Count(), JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetWaitingSignal()
        {
            var signals = context.SIGNALs.Where(i => i.STATUS_ID == States.Status.New).OrderBy(i => i.TIMESTAMP).Select(i => i.ID).Take(100).ToList();
            var already_assigned_signals = InfoCenterApplication.OperatorSignals.GetAllObjects();

            var next_signal = signals.Except(already_assigned_signals).FirstOrDefault();
            if (next_signal != 0)
            {
                InfoCenterApplication.OperatorSignals.Add(next_signal, 0);
                return RedirectToAction("Details", "Signal", new { id = next_signal });
            }
            return RedirectToAction("Index");
        }

        public ActionResult GetWaitingVaccination()
        {
            var vaccinations = context.VACCINATIONs.Where(i => i.Status == 1).OrderBy(i => i.CreatedDate).Select(i => i.ID).Take(100).ToList();
            var already_assigned_vaccinations = InfoCenterApplication.OperatorVaccinations.GetAllObjects();

            var next_vaccination = vaccinations.Except(already_assigned_vaccinations).FirstOrDefault();
            if (next_vaccination != 0)
            {
                InfoCenterApplication.OperatorVaccinations.Add(next_vaccination, 0);
                return RedirectToAction("Details", "Vaccination", new { id = next_vaccination });
            }
            return RedirectToAction("Index");
        }

        public ActionResult GetWaitingResponse()
        {
            var signals = context.SIGNALs.Where(i => i.STATUS_ID == States.Status.AwaitingResponse
            && (!i.CLERK_ANSWER.Any()
                                ||
                                i.CLERK_ANSWER.Any(j => j.STATUS_ID != 3)
                            )
                        ).OrderBy(i => i.TIMESTAMP).Select(i => i.ID).Take(100).ToList();
            var already_assigned_signals = InfoCenterApplication.OperatorSignals.GetAllObjects();

            var next_signal = signals.Except(already_assigned_signals).FirstOrDefault();
            if (next_signal != 0)
            {
                InfoCenterApplication.OperatorSignals.Add(next_signal, 0);
                return RedirectToAction("Details", "Signal", new { id = next_signal });
            }
            return RedirectToAction("Index");
        }


        public ActionResult GetWaitingPetitionResponse()
        {
            var signals = context.PETITIONs.Where(i => i.STATUS_ID == States.PetitionStatus.AwaitingResponse).OrderBy(i => i.TIMESTAMP).Select(i => i.ID).Take(100).ToList();
            var already_assigned_petitions = InfoCenterApplication.OperatorPetitions.GetAllObjects();

            var next_petition = signals.Except(already_assigned_petitions).FirstOrDefault();
            if (next_petition != 0)
            {
                InfoCenterApplication.OperatorPetitions.Add(next_petition, 0);
                return RedirectToAction("Details", "Petition", new { id = next_petition });
            }
            return RedirectToAction("Index");
        }


        public ActionResult GetWaitingInfoRequest()
        {
            var info_requests = context.INFO_REQUEST.Where(i => i.STATUS_ID == States.Status.New).OrderBy(i => i.TIMESTAMP).Select(i => i.ID).Take(100).ToList();
            var already_assigned_info_requests = InfoCenterApplication.OperatorInfoRequests.GetAllObjects();

            var next_info_request = info_requests.Except(already_assigned_info_requests).FirstOrDefault();
            if (next_info_request != 0)
            {
                InfoCenterApplication.OperatorSignals.Add(next_info_request, 0);
                return RedirectToAction("Details", "InfoRequest", new { id = next_info_request });
            }
            return RedirectToAction("Index");
        }

        public ActionResult GetWaitingPetition()
        {
            var petition = context.PETITIONs.Where(i => i.STATUS_ID == States.PetitionStatus.New).OrderBy(i => i.TIMESTAMP).Select(i => i.ID).Take(100).ToList();
            var already_assigned_petitions = InfoCenterApplication.OperatorPetitions.GetAllObjects();

            var next_petition = petition.Except(already_assigned_petitions).FirstOrDefault();
            if (next_petition != 0)
            {
                InfoCenterApplication.OperatorSignals.Add(next_petition, 0);
                return RedirectToAction("Details", "Petition", new { id = next_petition });
            }
            return RedirectToAction("Index");
        }
    }
}
