using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Models;
using Postal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using WebMatrix.WebData;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class NoteController : BaseController
    {
        //
        // GET: /Note/

        public ActionResult Index(int id)
        {
            var notes = context.NOTEs.Where(i => i.SIGNAL_ID == id).OrderBy(i => i.TIMESTAMP);
            return View(notes);
        }

        public ActionResult IndexIR(int id)
        {
            var notes = context.INFOREQUEST_NOTE.Where(i => i.InfoRequestID == id).OrderBy(i => i.TIMESTAMP);
            return View(notes);
        }

        public ActionResult IndexPetition(int id)
        {
            var notes = context.PETITION_NOTE.Where(i => i.PETITION_ID == id).OrderBy(i => i.TIMESTAMP);
            return View(notes);
        }

        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public ActionResult Edit(int id)
        {
            var note = (
                from n in context.NOTEs
                where n.ID == id
                select new NoteModel()
                {
                    Id = n.ID,
                    SignalID = n.SIGNAL_ID,
                    Description = n.DESCRIPTION
                }).FirstOrDefault();
            return View(note);
        }

        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public ActionResult Edit(NoteModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var note = context.NOTEs.FirstOrDefault(i => i.ID == model.Id);
                    note.DESCRIPTION = model.Description;
                    context.SaveChanges();
                    return RedirectToAction("Details", "Signal", new { id = note.SIGNAL_ID });
                }
                catch
                {
                    return View(model);
                }
            }
            else
            {
                return View(model);
            }
        }

        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public ActionResult EditIR(int id)
        {
            var note = (
                from n in context.INFOREQUEST_NOTE
                where n.ID == id
                select new NoteModel()
                {
                    Id = n.ID,
                    SignalID = n.InfoRequestID,
                    Description = n.DESCRIPTION
                }).FirstOrDefault();
            return View(note);
        }

        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public ActionResult EditIR(NoteModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var note = context.INFOREQUEST_NOTE.FirstOrDefault(i => i.ID == model.Id);
                    note.DESCRIPTION = model.Description;
                    context.SaveChanges();
                    return RedirectToAction("Details", "InfoRequest", new { id = note.InfoRequestID });
                }
                catch
                {
                    return View(model);
                }
            }
            else
            {
                return View(model);
            }
        }


        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public ActionResult EditPetition(int id)
        {
            var note = (
                from n in context.PETITION_NOTE
                where n.ID == id
                select new NoteModel()
                {
                    Id = n.ID,
                    SignalID = n.PETITION_ID,
                    Description = n.DESCRIPTION
                }).FirstOrDefault();
            return View(note);
        }

        [HttpPost]
        [Authorize(Roles = Utils.InfoCenterRoles.AllInternalRoles)]
        public ActionResult EditPetition(NoteModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var note = context.PETITION_NOTE.FirstOrDefault(i => i.ID == model.Id);
                    note.DESCRIPTION = model.Description;
                    context.SaveChanges();
                    return RedirectToAction("Details", "Petition", new { id = note.PETITION_ID });
                }
                catch
                {
                    return View(model);
                }
            }
            else
            {
                return View(model);
            }
        }

        public ActionResult Delete(int id)
        {
            var note = (
                from n in context.NOTEs
                where n.ID == id
                select new NoteModel()
                {
                    Id = n.ID,
                    SignalID = n.SIGNAL_ID,
                    Description = n.DESCRIPTION
                }).FirstOrDefault();
            return View(note);
        }

        [HttpPost]
        public ActionResult DeleteIR(NoteModel model)
        {
            var note = context.INFOREQUEST_NOTE.FirstOrDefault(i => i.ID == model.Id);

            context.INFOREQUEST_NOTE.Remove(note);
            context.SaveChanges();
            return RedirectToAction("Details", "InfoRequest", new { id = note.InfoRequestID });
        }

        public ActionResult DeleteIR(int id)
        {
            var note = (
                from n in context.INFOREQUEST_NOTE
                where n.ID == id
                select new NoteModel()
                {
                    Id = n.ID,
                    SignalID = n.InfoRequestID,
                    Description = n.DESCRIPTION
                }).FirstOrDefault();
            return View(note);
        }

        [HttpPost]
        public ActionResult DeletePetition(NoteModel model)
        {
            var note = context.PETITION_NOTE.FirstOrDefault(i => i.ID == model.Id);

            context.PETITION_NOTE.Remove(note);
            context.SaveChanges();
            return RedirectToAction("Details", "Petition", new { id = note.PETITION_ID });
        }

        public ActionResult DeletePetition(int id)
        {
            var note = (
                from n in context.PETITION_NOTE
                where n.ID == id
                select new NoteModel()
                {
                    Id = n.ID,
                    SignalID = n.PETITION_ID,
                    Description = n.DESCRIPTION
                }).FirstOrDefault();
            return View(note);
        }

        [HttpPost]
        public ActionResult Delete(NoteModel model)
        {
            var note = context.NOTEs.FirstOrDefault(i => i.ID == model.Id);

            context.NOTEs.Remove(note);
            context.SaveChanges();
            return RedirectToAction("Details", "Signal", new { id = model.SignalID });
        }

        public ActionResult Create(int id)
        {
            var model = new NoteModel()
            {
                SignalID = id
            };
            return View(model);
        }

        [HttpPost]
        public JsonResult Create(NoteModel model)
        {
            NOTE note = new NOTE();
            var signal = context.SIGNALs.Find(model.SignalID);
            if (ModelState.IsValid &&
                (User.IsElevated()
                || (signal.UserProfile != null && (User.Identity.Name == signal.UserProfile.UserName)))
                )
            {
                note.DESCRIPTION = model.Description;
                note.SIGNAL_ID = model.SignalID;
                note.TIMESTAMP = DateTime.Now;
                var provider = ((SimpleMembershipProvider)Membership.Provider);
                var userID = provider.GetUserId(User.Identity.Name);
                note.UserID = userID;
                context.NOTEs.Add(note);
                context.SaveChanges();

                SendNoteMail(false, model.SignalID, false);

                var notes = context.NOTEs.Where(i => i.SIGNAL_ID == model.SignalID).OrderBy(i => i.TIMESTAMP);
                return Json(true);
            }

            return Json(false);
        }

        [HttpPost]
        public JsonResult CreateIR(NoteModel model)
        {
            INFOREQUEST_NOTE note = new INFOREQUEST_NOTE();
            var ir = context.INFO_REQUEST.Find(model.SignalID);
            if (ModelState.IsValid &&
                (User.IsElevated()
                || (ir.UserProfile != null && (User.Identity.Name == ir.UserProfile.UserName)))
                )
            {
                note.DESCRIPTION = model.Description;
                note.InfoRequestID = model.SignalID;
                note.TIMESTAMP = DateTime.Now;
                var provider = ((SimpleMembershipProvider)Membership.Provider);
                var userID = provider.GetUserId(User.Identity.Name);
                note.UserID = userID;
                context.INFOREQUEST_NOTE.Add(note);
                context.SaveChanges();

                SendNoteMail(true, model.SignalID, false);

                var notes = context.INFOREQUEST_NOTE.Where(i => i.InfoRequestID == model.SignalID).OrderBy(i => i.TIMESTAMP);
                return Json(true);
            }

            return Json(false);
        }

        [HttpPost]
        public JsonResult CreatePetition(NoteModel model)
        {
            PETITION_NOTE note = new PETITION_NOTE();
            var petition = context.PETITIONs.Find(model.SignalID);
            if (ModelState.IsValid &&
                (User.IsElevated()
                || (petition.UserProfile != null && (User.Identity.Name == petition.UserProfile.UserName)))
                )
            {
                note.DESCRIPTION = model.Description;
                note.PETITION_ID = model.SignalID;
                note.TIMESTAMP = DateTime.Now;
                var provider = ((SimpleMembershipProvider)Membership.Provider);
                var userID = provider.GetUserId(User.Identity.Name);
                note.UserID = userID;
                context.PETITION_NOTE.Add(note);
                context.SaveChanges();


                SendNoteMail(false, model.SignalID, true);

                var notes = context.PETITION_NOTE.Where(i => i.PETITION_ID == model.SignalID).OrderBy(i => i.TIMESTAMP);
                return Json(true);
            }

            return Json(false);
        }

        private void SendNoteMail(bool isIR, int id, bool isPetition)
        {
            if (isIR)
            {
                INFO_REQUEST ir = context.INFO_REQUEST.Include("UserProfile").Where(i => i.ID == id).FirstOrDefault();

                if (ir.UserProfile != null)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(ir.UserProfile.Email))
                        {
                            dynamic email = new Email("NoteIR");
                            email.Number = ir.ID;
                            email.To = ir.UserProfile.Email;
                            email.UserName = ir.SUBMITTER.NAME;
                            email.Send();
                            Logger.Info("Mail for IR " + ir.ID + " comment was send to userProfile " + ir.UserProfile.Email);
                        }
                        else
                        {
                            Logger.Info("Mail for IR " + ir.ID + " comment was NOT send, userProfile Email IsNullOrEmpty");
                        }

                        if (!string.IsNullOrEmpty(ir.SUBMITTER.EMAIL) && ir.UserProfile.Email != ir.SUBMITTER.EMAIL)
                        {
                            dynamic email = new Email("NoteIR");
                            email.Number = ir.ID;
                            email.To = ir.SUBMITTER.EMAIL;
                            email.UserName = ir.SUBMITTER.NAME;
                            email.Send();
                            Logger.Info("Mail for IR " + ir.ID + " comment was send to submiter email " + ir.SUBMITTER.EMAIL);

                        }
                        else
                        {
                            Logger.Info("Mail for IR " + ir.ID + " comment was NOT send, submiter email IsNullOrEmpty or it's mach userProfile Email");
                        }

                        var subscriptions = context.INFOREQUEST_SUBSCRIPTION.Where(i => i.INFOREQUEST_ID == ir.ID);

                        foreach (var subscription in subscriptions)
                        {
                            dynamic emailSubscription = new Email("NoteIR");
                            emailSubscription.Number = ir.ID;
                            emailSubscription.To = subscription.UserProfile.Email;
                            emailSubscription.UserName = subscription.UserProfile.FullName;
                            emailSubscription.Send();
                            Logger.Info("Mail for IR " + ir.ID + " comment was send to subscriber " + subscription.UserProfile.Email);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Error sendind note notification for IR " + ir.ID, ex);
                    }
                }
                else
                {
                    try
                    {
                        Logger.Info("Mail for IR " + ir.ID + " comment, userProfile IS NULL");
                        if (!string.IsNullOrEmpty(ir.SUBMITTER.EMAIL))
                        {
                            dynamic email = new Email("NoteIR");
                            email.Number = ir.ID;
                            email.To = ir.SUBMITTER.EMAIL;
                            email.UserName = ir.SUBMITTER.NAME;
                            email.Send();
                            Logger.Info("Mail for IR " + ir.ID + " comment was send to submiter email " + ir.SUBMITTER.EMAIL);
                        }
                        else
                        {
                            Logger.Info("Mail for IR " + ir.ID + " comment was NOT send, submiter email IsNullOrEmpty");
                        }
                    }
                    catch (System.Net.Mail.SmtpException)
                    {
                        Logger.Info("Mail for IR " + ir.ID + " comment was NOT send, SMTP mail exception");
                    }

                }

            }
            else if (isPetition)
            {
                PETITION pt = context.PETITIONs.Include("UserProfile").Where(i => i.ID == id).FirstOrDefault();

                if (pt.UserProfile != null)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(pt.UserProfile.Email))
                        {
                            dynamic email = new Email("NotePetition");
                            email.Number = pt.ID;
                            email.To = pt.UserProfile.Email;
                            email.UserName = pt.SUBMITTER.NAME;
                            email.Send();
                            Logger.Info("Mail for Petition " + pt.ID + " comment was send to userProfile " + pt.UserProfile.Email);
                        }
                        else
                        {
                            Logger.Info("Mail for Petition " + pt.ID + " comment was NOT send, userProfile Email IsNullOrEmpty");
                        }

                        if (!string.IsNullOrEmpty(pt.SUBMITTER.EMAIL) && pt.UserProfile.Email != pt.SUBMITTER.EMAIL)
                        {
                            dynamic email = new Email("NotePetition");
                            email.Number = pt.ID;
                            email.To = pt.SUBMITTER.EMAIL;
                            email.UserName = pt.SUBMITTER.NAME;
                            email.Send();
                            Logger.Info("Mail for Petition " + pt.ID + " comment was send to submiter email " + pt.SUBMITTER.EMAIL);

                        }
                        else
                        {
                            Logger.Info("Mail for Petition " + pt.ID + " comment was NOT send, submiter email IsNullOrEmpty or it's mach userProfile Email");
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Error sendind note notification for petition " + pt.ID, ex);
                    }
                }
                else
                {
                    try
                    {
                        Logger.Info("Mail for petition " + pt.ID + " comment, userProfile IS NULL");
                        if (!string.IsNullOrEmpty(pt.SUBMITTER.EMAIL))
                        {
                            dynamic email = new Email("NotePetition");
                            email.Number = pt.ID;
                            email.To = pt.SUBMITTER.EMAIL;
                            email.UserName = pt.SUBMITTER.NAME;
                            email.Send();
                            Logger.Info("Mail for Petition " + pt.ID + " comment was send to submiter email " + pt.SUBMITTER.EMAIL);
                        }
                        else
                        {
                            Logger.Info("Mail for Petition " + pt.ID + " comment was NOT send, submiter email IsNullOrEmpty");
                        }
                    }
                    catch (System.Net.Mail.SmtpException)
                    {
                        Logger.Info("Mail for Petition " + pt.ID + " comment was NOT send, SMTP mail exception");
                    }

                }
            }
            else
            {
                SIGNAL signal = context.SIGNALs.Include("UserProfile").Where(i => i.ID == id).FirstOrDefault();

                if (signal.UserProfile != null)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(signal.UserProfile.Email))
                        {
                            dynamic email = new Email("Note");
                            email.Number = signal.ID;
                            email.To = signal.UserProfile.Email;
                            email.UserName = signal.SUBMITTER.NAME;
                            email.Send();
                            Logger.Info("Mail for signal " + signal.ID + " comment was send to userProfile " + signal.UserProfile.Email);
                        }
                        else
                        {
                            Logger.Info("Mail for signal " + signal.ID + " comment was NOT send, userProfile Email IsNullOrEmpty");
                        }

                        if (!string.IsNullOrEmpty(signal.SUBMITTER.EMAIL) && signal.UserProfile.Email != signal.SUBMITTER.EMAIL)
                        {
                            dynamic email = new Email("Note");
                            email.Number = signal.ID;
                            email.To = signal.SUBMITTER.EMAIL;
                            email.UserName = signal.SUBMITTER.NAME;
                            email.Send();
                            Logger.Info("Mail for signal " + signal.ID + " comment was send to submiter email " + signal.SUBMITTER.EMAIL);
                        }
                        else
                        {
                            Logger.Info("Mail for signal " + signal.ID + " comment was NOT send, submiter email IsNullOrEmpty or it's mach userProfile Email");
                        }

                        var subscriptions = context.SUBSCRIPTIONs.Where(i => i.SIGNAL_ID == signal.ID);

                        foreach (var subscription in subscriptions)
                        {
                            dynamic emailSubscription = new Email("Note");
                            emailSubscription.Number = signal.ID;
                            emailSubscription.To = subscription.UserProfile.Email;
                            emailSubscription.UserName = subscription.UserProfile.FullName;
                            emailSubscription.Send();
                            Logger.Info("Mail for signal " + signal.ID + " comment was send to subscriber " + subscription.UserProfile.Email);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Error sendind note notification for signal " + signal.ID, ex);
                    }
                }
                else
                {
                    Logger.Info("Mail for signal " + signal.ID + " comment, userProfile IS NULL");

                    if (!string.IsNullOrEmpty(signal.SUBMITTER.EMAIL))
                    {
                        dynamic email = new Email("Note");
                        email.Number = signal.ID;
                        email.To = signal.SUBMITTER.EMAIL;
                        email.UserName = signal.SUBMITTER.NAME;
                        email.Send();
                        Logger.Info("Mail for signal " + signal.ID + " comment was send to submiter email " + signal.SUBMITTER.EMAIL);
                    }
                    else
                    {
                        Logger.Info("Mail for signal " + signal.ID + " comment was NOT send, submiter email IsNullOrEmpty");
                    }
                }
            }
        }
    }
}
