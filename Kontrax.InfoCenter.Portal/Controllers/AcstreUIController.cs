using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.States;
using Kontrax.InfoCenter.Portal.Models;
using WebMatrix.WebData;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class AcstreUIController : BaseController
    {
        //
        // GET: /AcstreUI/

        public ActionResult Index(int id)
        {
            ViewBag.signalID = id;
            return View();
        }

        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRolesAndDistrict)]
        public JsonResult ChangeStatus(NoteModel note)
        {
            
            string result = null;
            using (var context = new InfoCenterEntities())
            {
                var userid = WebSecurity.GetUserId(User.Identity.Name);
                var user = context.UserProfiles.Find(userid);
                if (user.IsAllowedAddAnswers)
                {
                    var signal = context.SIGNALs.Find(note.SignalID);

                    if (signal != null)
                    {
                        Logger.Info("AcstreUI: Found signal for id " + note.SignalID);
                        Random rnd = new Random();
                        int number = rnd.Next(1, 500);
                        int secNumber = rnd.Next(100, 1000);
                        try
                        {
                            CLERK_ANSWER cl = new CLERK_ANSWER();
                            cl.SignalGUID = Guid.NewGuid().ToString();
                            cl.AnswerGUID = Guid.NewGuid().ToString();
                            cl.RegistrationNumber = "CC-" + number + "-" + secNumber;
                            cl.RegistrationDate = DateTime.Now;
                            cl.Annotation = note.Description;
                            cl.StartURL = string.Empty;
                            cl.Organization = "CallCenter";
                            cl.Employee = User.Identity.Name;
                            cl.SIGNAL_ID = signal.ID;
                            cl.STATUS_ID = AnswerStatus.Аpproved;
                            cl.StatusChangeBy = User.Identity.Name;
                            cl.StatusChangeOn = DateTime.Now;

                            context.CLERK_ANSWER.Add(cl);
                            context.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("Error saving answer for signal " + signal.ID, ex);
                            return Json(ViewRes.AcstreUI.Index.NoSignal);
                        }

                        try
                        {
                            var linked = context.SIGNALs.Where(i => i.ASSOC_SIGNAL_ID == signal.ID);

                            if (linked.Any())
                            {
                                foreach (var link in linked)
                                {
                                    Logger.Info("AcstreUI: Linked signal for clerk id " + link.CLERK_ID + " is " + link.ID);
                                    if (link.STATUS_ID == Status.InProgress || link.STATUS_ID >= Status.Resolved)
                                    {
                                        CLERK_ANSWER lnk = new CLERK_ANSWER();
                                        lnk.SignalGUID = Guid.NewGuid().ToString();
                                        lnk.AnswerGUID = Guid.NewGuid().ToString();
                                        lnk.RegistrationNumber = "CC-" + number + "-" + secNumber;
                                        lnk.RegistrationDate = DateTime.Now;
                                        lnk.Annotation = note.Description;
                                        lnk.StartURL = string.Empty;
                                        lnk.Organization = "CallCenter";
                                        lnk.Employee = User.Identity.Name;
                                        lnk.SIGNAL_ID = link.ID;
                                        lnk.STATUS_ID = AnswerStatus.Аpproved;
                                        lnk.StatusChangeBy = User.Identity.Name;
                                        lnk.StatusChangeOn = DateTime.Now;

                                        context.CLERK_ANSWER.Add(lnk);
                                    }
                                }

                                context.SaveChanges();
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("Error saving answer for linked signal with signal" + signal.ID, ex);
                            return Json(ViewRes.AcstreUI.Index.NoSignal);
                        }

                        StatusState state = new StatusState(signal.ID, "App");
                        state.ChangeStatus(Status.Resolved, "Получено уведомление");
                        result = ViewRes.AcstreUI.Index.Success;
                    }
                    else
                    {
                        Logger.Fatal("AddAnswer: Can't find signal with " + note.SignalID);
                        result = ViewRes.AcstreUI.Index.NoSignal;
                    }
                }
                else
                {
                    return Json("Нямате право да добавяте отговори!");
                }
            }
            return Json(result);
        }
    }
}
