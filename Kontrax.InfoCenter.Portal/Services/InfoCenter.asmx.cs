using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Properties;
using Kontrax.InfoCenter.Portal.States;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using log4net;

namespace Kontrax.InfoCenter.Portal.Services
{
    /// <summary>
    /// Summary description for InfoCenter
    /// </summary>
    [WebService(Namespace = "http://Kontrax.bg/InfoCenter")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class InfoCenter : System.Web.Services.WebService
    {

        [WebMethod]
        public int CloseSignal(string GUID, string Reason, string Organization, string Employee)
        {
            if (Settings.Default.AllowedRemoteIP != null)
            {
                if (HttpContext.Current.Request.UserHostAddress != Settings.Default.AllowedRemoteIP)
                {
                    Logger.Fatal("Security warning: Unauthorize access to CloseSignal from ip " + HttpContext.Current.Request.UserHostAddress);
                    return 3;
                }
            }
            if(Reason == null)
            {
                Reason = String.Empty;
            }

            Logger.Info("Request to close signal with clerk id " + GUID + "; Reason: " + Reason + "; Organization: " + Organization + "; Employee: " + Employee + " is ignored");
            
            return 0;

            //using (var context = new InfoCenterEntities())
            //{
            //    int result = 0;
            //    var signal = context.SIGNALs.Where(i => i.CLERK_ID == GUID).FirstOrDefault();

                

            //    if (signal != null)
            //    {
            //        Logger.Info("CloseSignal: Signal for clerk id " + GUID + " is " + signal.ID);

            //        StatusState state_transition = new StatusState(signal.ID, Organization + "-" + Employee);
            //        state_transition.ChangeStatus(Status.Closed, Reason);
            //        result = 0;
            //    }
            //    else
            //    {
            //        result = 1;
            //    }

            //    return result;
            //}

        }

        [WebMethod]
        public int AddAnswer(SOAnswer answer)
        {
            if (Settings.Default.AllowedRemoteIP != null)
            {
                if (HttpContext.Current.Request.UserHostAddress != Settings.Default.AllowedRemoteIP)
                {
                    Logger.Fatal("Security warning: Unauthorized access to AddAnswer from ip " + HttpContext.Current.Request.UserHostAddress);
                    return 3;
                }
            }

            if (answer == null)
            {
                Logger.Fatal("AddAnswer: answer is null.");
                return 2;
            }

            LogAnswer(answer);

            using (var context = new InfoCenterEntities())
            {
                int result = 0;
                var signal = context.SIGNALs.Where(i => i.CLERK_ID == answer.SignalGUID).FirstOrDefault();

                if (signal != null)
                {
                    Logger.Info("AddAnswer: Signal for clerk id " + answer.SignalGUID + " is " + signal.ID);

                    try
                    {
                        try
                        {
                            CLERK_ANSWER cl = new CLERK_ANSWER();
                            cl.SignalGUID = answer.SignalGUID;
                            cl.AnswerGUID = answer.AnswerGUID;
                            cl.RegistrationNumber = answer.RegistrationNumber;
                            cl.RegistrationDate = answer.RegistrationDate;
                            cl.Annotation = answer.Annotation;
                            cl.StartURL = answer.StartURL;
                            cl.SIGNAL_ID = signal.ID;
                            cl.Organization = answer.Organization;
                            cl.Employee = answer.Employee;
                            cl.STATUS_ID = AnswerStatus.New;
                            cl.StatusChangeBy = "Акстър";
                            cl.StatusChangeOn = DateTime.Now;

                            context.CLERK_ANSWER.Add(cl);

                            foreach (var f in answer.Files)
                            {
                                Logger.Info("AddFile: To signal " + signal.ID + " file name: " + f.Name + " id " + f.ID);
                                CLERK_FILE cf = new CLERK_FILE();
                                cf.NAME = f.Name;
                                cf.FILE_ID = f.ID;

                                cl.CLERK_FILES.Add(cf);
                            }

                            context.SaveChanges();
                        }
                        catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
                        {
                            Exception raise = dbEx;
                            foreach (var validationErrors in dbEx.EntityValidationErrors)
                            {
                                foreach (var validationError in validationErrors.ValidationErrors)
                                {
                                    string message = string.Format("{0}:{1}",
                                        validationErrors.Entry.Entity.ToString(),
                                        validationError.ErrorMessage);
                                    // raise a new exception nesting
                                    // the current instance as InnerException
                                    raise = new InvalidOperationException(message, raise);
                                    Logger.Error("Answer Entity error ", raise);
                                }
                            }
                            throw raise;
                        }

                        var linked = context.SIGNALs.Where(i => i.ASSOC_SIGNAL_ID == signal.ID);

                        if (linked.Any())
                        {
                            foreach (var link in linked)
                            {
                                Logger.Info("AddAnswer: Linked signal for clerk id " + link.CLERK_ID + " is " + link.ID);
                                if (link.STATUS_ID == Status.InProgress || link.STATUS_ID >= Status.AwaitingResponse)
                                {
                                    CLERK_ANSWER lnk = new CLERK_ANSWER();
                                    lnk.SignalGUID = link.CLERK_ID;
                                    lnk.AnswerGUID = answer.AnswerGUID;
                                    lnk.RegistrationNumber = answer.RegistrationNumber;
                                    lnk.RegistrationDate = answer.RegistrationDate;
                                    lnk.Annotation = answer.Annotation;
                                    lnk.StartURL = answer.StartURL;
                                    lnk.SIGNAL_ID = link.ID;
                                    lnk.Organization = answer.Organization;
                                    lnk.Employee = answer.Employee;
                                    lnk.STATUS_ID = AnswerStatus.New;
                                    lnk.StatusChangeBy = "Акстър";
                                    lnk.StatusChangeOn = DateTime.Now;

                                    context.CLERK_ANSWER.Add(lnk);

                                    foreach (var f in answer.Files)
                                    {
                                        Logger.Info("AddFile: To linked signal " + link.ID +" file name: " + f.Name + " id " + f.ID);

                                        CLERK_FILE cf = new CLERK_FILE();
                                        cf.NAME = f.Name;
                                        cf.FILE_ID = f.ID;

                                        lnk.CLERK_FILES.Add(cf);
                                    }
                                }
                            }

                            context.SaveChanges();
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Error saving answers "+ answer.AnswerGUID + " for signal " + signal.ID, ex);
                    }
                    
                    try
                    {
                        if (SystemSettings.Settings.PREVIEW_ANSWERS)
                        {
                            if (signal.STATUS_ID != Status.Resolved && signal.STATUS_ID != Status.Closed)
                            {
                                StatusState state = new StatusState(signal.ID, "Акстър");
                                state.ChangeStatus(Status.AwaitingResponse, "Очакващ отговор");
                            }
                        }
                        else
                        {
                            StatusState state = new StatusState(signal.ID, "Акстър");
                            state.ChangeStatus(Status.Resolved, "Получено уведомление");
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Error change status when saving answers " + answer.AnswerGUID + " for signal " + signal.ID, ex);
                    }

                    result = 0;
                }
                else
                {
                    var petition = context.PETITIONs.Where(i => i.CLERK_ID == answer.SignalGUID).FirstOrDefault();

                    if (petition != null)
                    {
                        try
                        {
                            try
                            {
                                PETITION_ANSWER pa = new PETITION_ANSWER();
                                pa.PetitionGUID = answer.SignalGUID;
                                pa.AnswerGUID = answer.AnswerGUID;
                                pa.RegistrationNumber = answer.RegistrationNumber;
                                pa.RegistrationDate = answer.RegistrationDate;
                                pa.Annotation = answer.Annotation;
                                pa.StartURL = answer.StartURL;
                                pa.PETITION_ID = petition.ID;
                                pa.Organization = answer.Organization;
                                pa.Employee = answer.Employee;
                                pa.STATUS_ID = AnswerStatus.New;

                                context.PETITION_ANSWER.Add(pa);

                                foreach (var f in answer.Files)
                                {
                                    Logger.Info("AddFile: To Petition " + petition.ID + " file name: " + f.Name + " id " + f.ID);
                                    PETITION_ANSWER_FILES paf = new PETITION_ANSWER_FILES();
                                    paf.NAME = f.Name;
                                    paf.FILE_ID = f.ID;

                                    pa.PETITION_ANSWER_FILES.Add(paf);
                                }

                                context.SaveChanges();
                            }
                            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
                            {
                                Exception raise = dbEx;
                                foreach (var validationErrors in dbEx.EntityValidationErrors)
                                {
                                    foreach (var validationError in validationErrors.ValidationErrors)
                                    {
                                        string message = string.Format("{0}:{1}",
                                            validationErrors.Entry.Entity.ToString(),
                                            validationError.ErrorMessage);
                                        // raise a new exception nesting
                                        // the current instance as InnerException
                                        raise = new InvalidOperationException(message, raise);
                                        Logger.Error("Answer Entity error ", raise);
                                    }
                                }
                                throw raise;
                            }

                            context.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("Error saving answers " + answer.AnswerGUID + " for petition " + petition.ID, ex);
                        }

                        try
                        {
                            if (SystemSettings.Settings.PREVIEW_ANSWERS)
                            {
                                if (petition.STATUS_ID != PetitionStatus.Resolved && petition.STATUS_ID != PetitionStatus.Closed)
                                {
                                    PetitionStatusState state = new PetitionStatusState(petition.ID, "Акстър");
                                    state.ChangeStatus(PetitionStatus.AwaitingResponse, "Очакващ отговор");
                                }
                            }
                            else
                            {
                                PetitionStatusState state = new PetitionStatusState(petition.ID, "Акстър");
                                state.ChangeStatus(PetitionStatus.Resolved, "Получено уведомление");
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("Error change status when saving answers " + answer.AnswerGUID + " for petition " + petition.ID, ex);
                        }


                        //try
                        //{
                        //    PetitionStatusState state = new PetitionStatusState(petition.ID, "Акстър");
                        //    state.ChangeStatus(PetitionStatus.Resolved, "Получен отговор");
                        //}
                        //catch (Exception ex)
                        //{
                        //    Logger.Error("Error change status when saving answers " + answer.AnswerGUID + " for petition " + petition.ID, ex);
                        //}



                        result = 0;
                    }
                    else
                    { 
                        Logger.Fatal("AddAnswer: Can't find signal or petition for " + answer.SignalGUID);
                        result = 1;
                    }
                }

                return result;
            }
        }

        private void LogAnswer(SOAnswer answer)
        {
            try
            {
                Logger.Info("AddAnswer params: SignalGUID:" + answer.SignalGUID
                    + " AnswerGUID: " + answer.AnswerGUID
                    + " RegistrationNumber: " + answer.RegistrationNumber
                    + " RegistrationDate: " + answer.RegistrationDate
                    + " Annotation: " + answer.Annotation
                    + " StartURL: " + answer.StartURL                    
                    + " Organization: " + answer.Organization
                    + " Employee: " + answer.Employee);
                
            }
            catch(Exception)
            {

            }
        }

        protected ILog Logger
        {
            get { return LogManager.GetLogger(GetType()); }
        }
    }
}
