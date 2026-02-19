using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.DAL.Resources;
using Kontrax.InfoCenter.Portal.AcstreWebReference;
using Kontrax.InfoCenter.Portal.Utils;
using log4net;
using Postal;
using Stateless;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

namespace Kontrax.InfoCenter.Portal.States
{
    public class PetitionStatusState
    {
        protected ILog Logger
        {
            get { return LogManager.GetLogger(GetType()); }
        }
        
        InfoCenterEntities context = new InfoCenterEntities();
        private int _ID;
        private string _currentUser;
        StateMachine<int, int> statusTransition = new StateMachine<int, int>(PetitionStatus.New);

                public int ID
        {
            get { return _ID; }
            set { _ID = value; }
        }

        public string CurrentUser
        {
            get { return _currentUser; }
            set { _currentUser = value; }
        }

        public IEnumerable<int> GetAllowedStates(){
            return statusTransition.PermittedTriggers;
        }

        public PetitionStatusState(int ID, string currentUser)
        {
            this._ID = ID;
            this._currentUser = currentUser;
            var current_status_id = context.PETITIONs.Find(_ID).PETITION_STATUS.ID;
            statusTransition = new StateMachine<int, int>(current_status_id);

            InitializeStateMachine();
        }

        public PetitionStatusState()
        {
            InitializeStateMachine();
        }

        public StateMachine<int, int> GetStateMachine()
        {
            return statusTransition;
        }

        private void InitializeStateMachine()
        {
            statusTransition.Configure(PetitionStatus.New)
                .OnEntry(New)
                .Permit(PetitionStatus.InProgress, PetitionStatus.InProgress)
                .Permit(PetitionStatus.Rejected, PetitionStatus.Rejected)
                .Permit(PetitionStatus.Resolved, PetitionStatus.Resolved)
                .Permit(PetitionStatus.Closed, PetitionStatus.Closed)
                .Permit(PetitionStatus.Closed, PetitionStatus.Closed)
                .Ignore(PetitionStatus.New);

            statusTransition.Configure(PetitionStatus.Rejected)
                .OnEntry(Rejected)
                .Permit(PetitionStatus.InProgress, PetitionStatus.InProgress)                
                .Permit(PetitionStatus.Closed, PetitionStatus.Closed);

            statusTransition.Configure(PetitionStatus.InProgress)
                .OnEntry(InProgress)
                .Permit(PetitionStatus.Resolved, PetitionStatus.Resolved)
                .Permit(PetitionStatus.AwaitingResponse, PetitionStatus.AwaitingResponse)
                .Permit(PetitionStatus.Closed, PetitionStatus.Closed);

            statusTransition.Configure(Status.AwaitingResponse)
                .OnEntry(AwaitingResponse)
                .PermitReentry(PetitionStatus.AwaitingResponse)
                .Permit(PetitionStatus.Resolved, PetitionStatus.Resolved)
                .Permit(PetitionStatus.Closed, PetitionStatus.Closed);

            statusTransition.Configure(PetitionStatus.Resolved)
                .OnEntry(Resolved)
                .PermitReentry(PetitionStatus.Resolved)
                .Permit(PetitionStatus.AwaitingResponse, PetitionStatus.AwaitingResponse)
                .Permit(PetitionStatus.Closed, PetitionStatus.Closed);

            statusTransition.Configure(PetitionStatus.Closed)
                .OnEntry(Closed)
                // .Permit(PetitionStatus.InProgress, PetitionStatus.InProgress)
                .Permit(PetitionStatus.AwaitingResponse, PetitionStatus.AwaitingResponse)
                .Permit(PetitionStatus.Resolved, PetitionStatus.Resolved);
        }

        public void ChangeStatus(int newStatus, string reason = null)
        {
            statusTransition.Fire(newStatus);
            try
            {
                if (reason != null)
                {
                    var petition = context.PETITIONs.Find(_ID);
                    petition.REASON = reason;
                    petition.MODIFIED_BY = _currentUser;
                    petition.MODIFIED_ON = DateTime.Now;
                    context.SaveChanges();
                }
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
                        Logger.Error("EntityValidationExceptio: " + message);
                        raise = new InvalidOperationException(message, raise);
                    }
                }
                throw raise;
            }
            catch (Exception ex)
            {
                Logger.Error("ChangeStatus - error saving reasone.", ex);
            }
        }

        public void New()
        {
            var petition = context.PETITIONs.Find(_ID);
            petition.STATUS_ID = PetitionStatus.New;
            context.SaveChanges();
        }

        public void InProgress()
        {
            var petition = context.PETITIONs.Include("UserProfile").Where(i => i.ID == _ID).FirstOrDefault();

            if (petition.STATUS_ID != PetitionStatus.InProgress)
            {
                if (SystemSettings.Settings.ACSTRE_INTEGRATION)
                {

                    try
                    {
                        bool good = false;
                        Logger.Info("Creating document in Acstre for petition " + _ID);

                        string PetitionType = "Unknown";

                        var scriptMark = context.SCRIPTs.Find(petition.SCRIPT_ID).MARK;

                        PETITION_SURVEY survey = null;
                        if (petition.HasSurvey)
                        {
                            survey = petition.PETITION_SURVEY.OrderByDescending(i => i.StartDateTime).FirstOrDefault();

                            if (survey == null)
                            {
                                PetitionType = scriptMark;
                            }
                            else
                            {
                                PetitionType = survey.Identifier;
                            }
                        }
                        else
                        {
                            PetitionType = petition.SCRIPT.MARK;
                        }

                        Logger.Info("PetitionType for petition " + _ID + " is " + PetitionType);

                        using (CallRegistrationService crs = new CallRegistrationService())
                        {
                            Logger.Info("Creating SOSignal petition " + _ID);
                            SOSignal aSignal = new SOSignal();

                            if (petition.SCRIPT.MODIFIER != null && petition.SCRIPT.MODIFIER.Equals("district"))
                            {
                                aSignal.UseDistrict = true;
                            }
                            else
                            {
                                if (survey != null)
                                    aSignal.UseDistrict = survey.Modifiers.Where(i => i == "district").Any();
                                else
                                    aSignal.UseDistrict = false;
                            }
                            aSignal.CallerName = petition.SUBMITTER.NAME;
                            aSignal.CallerLocation = petition.CITY;
                            aSignal.CallerAddress = "ж.к. " + petition.NEIGHBOURHOOD + ", кв. " + petition.RESIDENTIAL_DISTRICT +
                                ", ул. " + petition.STREET + " " + petition.STREET_NO + ", бл. " + petition.BUILDING_NO + ", вх. " + petition.ENTRANCE +
                                ", ет. " + petition.FLOOR + ", ап. " + petition.APARTMENT;

                            aSignal.CallerEmail = petition.SUBMITTER.EMAIL;
                            aSignal.CallerPhone = petition.SUBMITTER.PHONE;
                            aSignal.CallerID = string.Empty;
                            aSignal.SignalType = PetitionType;
                            aSignal.SignalSubject = petition.NAME;
                            aSignal.CallCenterID = petition.ID.ToString();
                            aSignal.OfficerName = _currentUser;

                            Logger.Info("Creating SignalAddress petition " + _ID);

                            AcstreWebReference.SignalAddress sa = new AcstreWebReference.SignalAddress();
                            sa.Location = petition.CITY;
                            //Radi: Трябва да е празно за да не се използва при насочването.
                            sa.District = string.Empty;
                            sa.Residental = petition.NEIGHBOURHOOD;
                            sa.Neighborhood = petition.RESIDENTIAL_DISTRICT;
                            sa.Street = petition.STREET;
                            sa.StreetNumber = petition.STREET_NO;
                            sa.Block = petition.BUILDING_NO;
                            sa.Entrance = petition.ENTRANCE;
                            sa.Floor = petition.FLOOR;
                            sa.Apartment = petition.APARTMENT;

                            aSignal.Address = sa;
                            RegisteredDocument regDoc = crs.RegisterCall(aSignal);

                            if (regDoc != null)
                            {
                                try
                                {
                                    good = true;
                                    Logger.Info("Document with number " + regDoc.RegistrationNumber + " was created for petition " + _ID);
                                    //Променям статуса чак тук за да съм сигурен, че е регистриран сигнала в Акстър. Иначе new.
                                    petition.STATUS_ID = PetitionStatus.InProgress;
                                    petition.CLERK_ID = regDoc.GUID;
                                    petition.CLERK_LINK = regDoc.StartURL;
                                    petition.CLERK_NUMBER = regDoc.RegistrationNumber;
                                    petition.CLERK_DATE = regDoc.RegistrationDate;

                                    try
                                    {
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
                                                Logger.Error("EntityValidationExceptio: " + message);
                                                raise = new InvalidOperationException(message, raise);
                                            }
                                        }
                                        throw raise;
                                    }

                                    SendInProgressMail(petition);
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error("Problem saving record for document for petition " + _ID, ex);
                                }
                            }
                            else
                            {
                                good = false;
                                petition.STATUS_ID = PetitionStatus.New;
                                context.SaveChanges();
                                Logger.Error("Problem for creating document for petition " + _ID);
                            }

                            if (good)
                            {
                                try
                                {
                                    int res = 0;
                                    bool ss = true;

                                    FileDescription fdSignalHTML = new FileDescription();
                                    fdSignalHTML.DocumentGUID = regDoc.GUID;
                                    fdSignalHTML.Name = "Petition.html";

                                    fdSignalHTML.Content = Encoding.UTF8.GetBytes(XsltTransformation.Transform(petition.ToXML(SystemSettings.Settings.SERVER_URL), File.ReadAllText(HttpContext.Current.Request.MapPath("~/Schema/petition.xslt"))));

                                    crs.AttachFile(fdSignalHTML, out res, out ss);
                                    if (ss)
                                    {
                                        Logger.Info("PetitionHTML was attached to the document " + regDoc.RegistrationNumber + " for the petition " + _ID);
                                    }
                                    else
                                    {
                                        Logger.Error("Problem " + res + " with attaching PetitionHTML to the document " + regDoc.RegistrationNumber + " for the petition " + _ID);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error("Error attaching PetitionHTML to document " + regDoc.RegistrationNumber + " for petition " + _ID, ex);
                                }

                                try
                                {
                                    if (petition.ATTACHMENTS.Any())
                                    {
                                        foreach (ATTACHMENT img in petition.ATTACHMENTS)
                                        {
                                            FileDescription fd = new FileDescription();
                                            fd.DocumentGUID = regDoc.GUID;

                                            string extension = Path.GetExtension(img.FILENAME);
                                            if (String.IsNullOrEmpty(extension))
                                            {
                                                if (img.CONTENT_TYPE.ToLower() == "image/jpeg")
                                                {
                                                    fd.Name = img.FILENAME + ".jpeg";
                                                }
                                            }
                                            else
                                            {
                                                fd.Name = img.FILENAME;
                                            }
                                            fd.Content = img.DATA;

                                            int result = 0;
                                            bool ss = true;

                                            crs.AttachFile(fd, out result, out ss);
                                            if (ss)
                                            {
                                                Logger.Info("Image " + img.FILENAME + " was attached to the document " + regDoc.RegistrationNumber + " for the petition " + _ID);
                                            }
                                            else
                                            {
                                                Logger.Error("Problem " + result + " with attaching image " + img.FILENAME + " to the document " + regDoc.RegistrationNumber + " for the petition " + _ID);
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error("Error attaching images to document " + regDoc.RegistrationNumber + " for petition " + _ID, ex);
                                }


                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        petition.STATUS_ID = PetitionStatus.New;
                        context.SaveChanges();
                        Logger.Error("Error creating document in Acstre for petition " + _ID, ex);
                        throw;
                    }
                }
                else
                {
                    petition.STATUS_ID = PetitionStatus.InProgress;
                    context.SaveChanges();
                    Logger.Info("No Acstre integration. State for petition " + _ID + " was changed to InProgress.");
                    SendInProgressMail(petition);
                }
            }
            else
            {
                Logger.Error("Жалбата е вече в InProgress. Не може отново да мине в InProgress");
            }
        }

        public void AwaitingResponse()
        {
            var petition = context.PETITIONs.Include("UserProfile").Where(i => i.ID == _ID).FirstOrDefault();
            petition.STATUS_ID = PetitionStatus.AwaitingResponse;
            context.SaveChanges();
        }

        public void Resolved()
        {
            var petition = context.PETITIONs.Find(_ID);
            petition.STATUS_ID = PetitionStatus.Resolved;
            context.SaveChanges();

            if (petition != null)
            {
                try
                {
                    if (petition.UserProfile != null)
                    {
                        if (!string.IsNullOrEmpty(petition.UserProfile.Email))
                        {
                            Logger.Info("Sending Resolve email notification for petition " + petition.ID + " to UserProfile" + petition.UserProfile.Email + " with name " + petition.UserProfile.FullName);
                            dynamic email = new Email("ResolvePetition");
                            email.Number = petition.ID;
                            email.To = petition.UserProfile.Email;
                            email.UserName = petition.UserProfile.FullName;
                            email.Send();
                            Logger.Info("Sent Resolve email notification for petition " + petition.ID + " to UserProfile " + petition.UserProfile.Email + " with name " + petition.UserProfile.FullName);
                        }
                    }

                    if (!string.IsNullOrEmpty(petition.SUBMITTER.EMAIL) && ((petition.UserProfile == null) || (petition.UserProfile.Email != petition.SUBMITTER.EMAIL)))
                    {
                        Logger.Info("Sending Resolve email notification for petition " + petition.ID + " to submiter " + petition.SUBMITTER.EMAIL + " with name " + petition.SUBMITTER.NAME);
                        dynamic email = new Email("ResolvePetition");
                        email.Number = petition.ID;
                        email.To = petition.SUBMITTER.EMAIL;
                        email.UserName = petition.SUBMITTER.NAME;
                        email.Send();
                        Logger.Info("Sent Resolve email notification for petition " + petition.ID + " to submiter " + petition.SUBMITTER.EMAIL + " with name " + petition.SUBMITTER.NAME);
                    }

                }
                catch (Exception ex)
                {
                    Logger.Error("Sending petition answer mail notification error.", ex);
                }
            }
        }

        public void Closed()
        {
            var petition = context.PETITIONs.Include("UserProfile").Where(i => i.ID == _ID).FirstOrDefault();
            petition.STATUS_ID = PetitionStatus.Closed;
            context.SaveChanges();

            if (petition != null)
            {
                try
                {
                    if (petition.UserProfile != null)
                    {
                        if (!string.IsNullOrEmpty(petition.UserProfile.Email))
                        {
                            Logger.Info("Sending Close email notification for petition " + petition.ID + " to UserProfile" + petition.UserProfile.Email + " with name " + petition.UserProfile.FullName);
                            dynamic email = new Email("ClosedPetition");
                            email.Number = petition.ID;
                            email.To = petition.UserProfile.Email;
                            email.UserName = petition.UserProfile.FullName;
                            email.Send();
                            Logger.Info("Sended Close email notification for petition " + petition.ID + " to UserProfile " + petition.UserProfile.Email + " with name " + petition.UserProfile.FullName);
                        }
                    }

                    if (!string.IsNullOrEmpty(petition.SUBMITTER.EMAIL) && ((petition.UserProfile == null) || (petition.UserProfile.Email != petition.SUBMITTER.EMAIL)))
                    {
                        Logger.Info("Sending Close email notification for petition " + petition.ID + " to submiter " + petition.SUBMITTER.EMAIL + " with name " + petition.SUBMITTER.NAME);
                        dynamic email = new Email("ClosedPetition");
                        email.Number = petition.ID;
                        email.To = petition.SUBMITTER.EMAIL;
                        email.UserName = petition.SUBMITTER.NAME;
                        email.Send();
                        Logger.Info("Sended Close email notification for petition " + petition.ID + " to submiter " + petition.SUBMITTER.EMAIL + " with name " + petition.SUBMITTER.NAME);
                    }

                }
                catch (Exception ex)
                {
                    Logger.Error("Sending petition close mail notification error.", ex);
                }
            }
        }

        public void Rejected()
        {
            var petition = context.PETITIONs.Include("UserProfile").Where(i => i.ID == _ID).FirstOrDefault();
            petition.STATUS_ID = PetitionStatus.Rejected;
            context.SaveChanges();
        }

        public void SendInProgressMail(PETITION petition)
        {
            if (petition.UserProfile != null)
            {
                if (!string.IsNullOrEmpty(petition.UserProfile.Email))
                {
                    try
                    {
                        var adr = petition.UserProfile.Email;

                        if (adr != null)
                        {
                            dynamic email = new Email("ApprovedPetition");
                            email.Number = petition.ID;
                            email.To = adr;
                            email.UserName = petition.UserProfile.FullName;
                            email.Send();
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Error sending change status email to profile email for petition " + petition.ID, ex);
                    }
                }
            }

            if (!string.IsNullOrEmpty(petition.SUBMITTER.EMAIL) && ((petition.UserProfile == null) || (petition.UserProfile.Email != petition.SUBMITTER.EMAIL)))
            {
                try
                {
                    var adr = petition.SUBMITTER.EMAIL;

                    if (adr != null)
                    {
                        dynamic email = new Email("ApprovedPetition");
                        email.Number = petition.ID;
                        email.To = adr;
                        email.UserName = petition.SUBMITTER.NAME;
                        email.Send();
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error("Error sending change status email to submitter email for petition " + petition.ID, ex);
                }
            }
        }
    }
}