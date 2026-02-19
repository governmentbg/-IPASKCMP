using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Kontrax.InfoCenter.DAL;
using Stateless;
using Kontrax.InfoCenter.Portal.AcstreWebReference;
using Kontrax.InfoCenter.Portal.Utils;
using System.Text;
using log4net;
using Postal;
using WebMatrix.WebData;
using System.IO;

namespace Kontrax.InfoCenter.Portal.States
{

    public class StatusState
    {
        protected ILog Logger
        {
            get { return LogManager.GetLogger(GetType()); }
        }

        InfoCenterEntities context = new InfoCenterEntities();
        private int _ID;
        private string _currentUser;
        StateMachine<int, int> statusTransition = new StateMachine<int, int>(Status.New);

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

        public StatusState(int ID, string currentUser){
            this._ID = ID;
            this._currentUser = currentUser;
            var current_status_id = context.SIGNALs.Find(_ID).STATUS.ID;
            statusTransition = new StateMachine<int, int>(current_status_id);

            InitializeStateMachine();
        }

        public StatusState()
        {
            InitializeStateMachine();
        }

        public StateMachine<int, int> GetStateMachine()
        {
            return statusTransition;
        }

        private void InitializeStateMachine()
        {
            statusTransition.Configure(Status.New)
                .OnEntry(New)
                .Permit(Status.InProgress, Status.InProgress)
                .Permit(Status.Rejected, Status.Rejected)    
                .Permit(Status.Resolved, Status.Resolved)
                .Permit(Status.Closed, Status.Closed)
                .Permit(Status.Closed, Status.Closed)
                .Ignore(Status.New);
            

            //statusTransition.Configure(Status.SendForExamination)
            //    .OnEntry(SendForExamination)
            //    .Permit(Status.InProgress, Status.InProgress)
            //    .Permit(Status.Rejected, Status.Rejected)
            //    .Permit(Status.Duplicate, Status.Duplicate)
            //    .Permit(Status.Closed, Status.Closed);

            statusTransition.Configure(Status.Rejected)
                .OnEntry(Rejected)
                .Permit(Status.InProgress, Status.InProgress)                
                .Permit(Status.Closed, Status.Closed);

            statusTransition.Configure(Status.InProgress)
                .OnEntry(InProgress)
                .Permit(Status.Resolved, Status.Resolved)
                .Permit(Status.AwaitingResponse, Status.AwaitingResponse)
                //Не знам дали трябва да може да се затвори без да има отговор.
                .Permit(Status.Closed, Status.Closed);

            statusTransition.Configure(Status.AwaitingResponse)
                .OnEntry(AwaitingResponse)                 
                .PermitReentry(Status.AwaitingResponse)                
                .Permit(Status.Resolved, Status.Resolved)
                .Permit(Status.Closed, Status.Closed);

            statusTransition.Configure(Status.Resolved)
                .OnEntry(Resolved)
                .PermitReentry(Status.Resolved)                
                .Permit(Status.AwaitingResponse, Status.AwaitingResponse)
                .Permit(Status.Closed, Status.Closed);

            statusTransition.Configure(Status.Closed)
                .OnEntry(Closed)                
                .Permit(Status.AwaitingResponse, Status.AwaitingResponse)
                .Permit(Status.Resolved, Status.Resolved);
        }
        
        public void ChangeStatus(int newStatus, string reason = null)
        {
            statusTransition.Fire(newStatus);
            try
            {
                if (reason != null)
                {
                    var signal = context.SIGNALs.Find(_ID);
                    signal.REASON = reason;
                    signal.MODIFIED_BY = _currentUser;
                    signal.MODIFIED_ON = DateTime.Now;
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Logger.Error("ChangeStatus - error saving reason.", ex);
            }
        }

        public void New()
        {
            var signal = context.SIGNALs.Find(_ID);
            signal.STATUS_ID = Status.New;
            context.SaveChanges();
        }

        public void SendInProgressMail( SIGNAL signal)
        {
            if (signal.UserProfile != null && (!signal.NOTIFICATION.HasValue || (signal.NOTIFICATION.HasValue && signal.NOTIFICATION.Value)))
            {
                if (!string.IsNullOrEmpty(signal.UserProfile.Email))
                {
                    try
                    {
                        var adr = signal.UserProfile.Email;

                        if (adr != null)
                        {
                            dynamic email = new Email("Approved");
                            email.Number = signal.ID;
                            email.To = adr;
                            email.UserName = signal.UserProfile.FullName;
                            email.Send();
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Error sending change status email to profile email for signal " + signal.ID, ex);
                    }
                }
            }

            if (!string.IsNullOrEmpty(signal.SUBMITTER.EMAIL) && ((signal.UserProfile == null) || (signal.UserProfile.Email != signal.SUBMITTER.EMAIL)))
            {
                try
                {
                    var adr = signal.SUBMITTER.EMAIL;

                    if (adr != null && (!signal.NOTIFICATION.HasValue || (signal.NOTIFICATION.HasValue && signal.NOTIFICATION.Value)))
                    {
                        dynamic email = new Email("Approved");
                        email.Number = signal.ID;
                        email.To = adr;
                        email.UserName = signal.SUBMITTER.NAME;
                        email.Send();
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error("Error sending change status email to submiter email for signal " + signal.ID, ex);
                }
            }
            
        }

        public void InProgress()
        {
            var signal = context.SIGNALs.Include("UserProfile").Where(i => i.ID == _ID).FirstOrDefault();

            if (signal.STATUS_ID != Status.InProgress)
            {
                if (SystemSettings.Settings.ACSTRE_INTEGRATION)
                {
                    if (signal.DISTRICT == null)
                    {
                        Logger.Info("Signal " + _ID + " is missing DISTRICT");
                        return;
                    }

                    if (signal.ASSOC_SIGNAL_ID != null)
                    {
                        var parent_signal = context.SIGNALs.Find(signal.ASSOC_SIGNAL_ID);
                        // Имаме асоцииран сигнал, асоциираме и номера от Акстър
                        signal.CLERK_PARENT_ID = parent_signal.CLERK_ID;
                        context.SaveChanges();
                    }

                    try
                    {
                        bool good = false;
                        Logger.Info("Creating document in Acstre for signal " + _ID);

                        string SignalType = "Unknown";

                        var scriptMark = context.SCRIPTs.Find(signal.SCRIPT_ID).MARK;

                        Survey survey = null;
                        if (signal.HasSurvey)
                        {
                            survey = signal.Surveys.OrderByDescending(i => i.StartDateTime).FirstOrDefault();

                            if (survey == null)
                            {
                                SignalType = scriptMark;
                            }
                            else
                            {
                                SignalType = survey.Identifier;
                            }
                        }
                        else
                        {
                            SignalType = signal.SCRIPT.MARK;
                        }

                        Logger.Info("SignalType for signal " + _ID + " is " + SignalType);

                        using (CallRegistrationService crs = new CallRegistrationService())
                        {
                            Logger.Info("Creating SOSignal signal " + _ID);
                            SOSignal aSignal = new SOSignal();

                            //-----------------------
                            Logger.Info("Calculating UseDistrict for signal " + _ID);
                            Logger.Info("SCRIPT.MODIFIER for signal " + _ID + " is " + signal.SCRIPT.MODIFIER);


                            if (signal.SCRIPT.MODIFIER != null && signal.SCRIPT.MODIFIER.Equals("district"))
                            {
                                aSignal.UseDistrict = true;
                                Logger.Info("UseDistrict for signal " + _ID + " is set to true");
                            }
                            else
                            {
                                if (survey != null)
                                {
                                    aSignal.UseDistrict = survey.Modifiers.Where(i => i == "district").Any();
                                    Logger.Info("Survey.Modifiers for signal " + _ID + " is " + survey.Modifiers.Where(i => i == "district").Any());
                                    Logger.Info("UseDistrict for signal " + _ID + " is set to " + survey.Modifiers.Where(i => i == "district").Any());
                                }
                                else
                                {
                                    aSignal.UseDistrict = false;
                                    Logger.Info("UseDistrict for signal " + _ID + " is set to false");
                                }
                            }
                            aSignal.CallerName = signal.SUBMITTER.NAME;
                            aSignal.CallerLocation = string.Empty;
                            aSignal.CallerAddress = string.Empty;
                            aSignal.CallerEmail = signal.SUBMITTER.EMAIL;
                            aSignal.CallerPhone = signal.SUBMITTER.PHONE;
                            aSignal.CallerID = string.Empty;
                            aSignal.SignalType = SignalType;
                            aSignal.SignalSubject = signal.NAME;
                            aSignal.CallCenterID = signal.ID.ToString();
                            aSignal.ParentDocumentGUID = signal.CLERK_PARENT_ID;
                            aSignal.OfficerName = _currentUser;

                            Logger.Info("Creating SignalAddress signal " + _ID);

                            AcstreWebReference.SignalAddress sa = new AcstreWebReference.SignalAddress();
                            sa.Location = signal.CITY;
                            sa.District = signal.DISTRICT.NAME;
                            sa.Residental = signal.NEIGHBOURHOOD;
                            sa.Neighborhood = signal.RESIDENTIAL_DISTRICT;
                            sa.Street = signal.STREET;
                            sa.StreetNumber = signal.STREET_NO;
                            sa.Block = signal.BUILDING_NO;
                            sa.Entrance = signal.ENTRANCE;
                            sa.Floor = signal.FLOOR;
                            sa.Apartment = signal.APARTMENT;

                            aSignal.Address = sa;
                            RegisteredDocument regDoc = crs.RegisterCall(aSignal);

                            if (regDoc != null)
                            {
                                try
                                {
                                    good = true;
                                    Logger.Info("Document with number " + regDoc.RegistrationNumber + " was created for signal " + _ID);
                                    //Променям статуса чак тук за да съм сигурен, че е регистриран сигнала в Акстър. Иначе new.
                                    signal.STATUS_ID = Status.InProgress;
                                    signal.CLERK_ID = regDoc.GUID;
                                    signal.CLERK_LINK = regDoc.StartURL;
                                    signal.CLERK_NUMBER = regDoc.RegistrationNumber;
                                    signal.CLERK_DATE = regDoc.RegistrationDate;
                                    context.SaveChanges();

                                    SendInProgressMail(signal);
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error("Problem saving record for document for signal " + _ID, ex);
                                }
                            }
                            else
                            {
                                good = false;
                                signal.STATUS_ID = Status.New;
                                context.SaveChanges();
                                Logger.Error("Problem for creating document for signal " + _ID);
                            }

                            if (good)
                            {
                                try
                                {
                                    int res = 0;
                                    bool ss = false;

                                    FileDescription fdSignalHTML = new FileDescription();
                                    fdSignalHTML.DocumentGUID = regDoc.GUID;
                                    fdSignalHTML.Name = "Signal.html";

                                    fdSignalHTML.Content = Encoding.UTF8.GetBytes(XsltTransformation.Transform(signal.ToXML(SystemSettings.Settings.SERVER_URL), File.ReadAllText(HttpContext.Current.Request.MapPath("~/Schema/signal.xslt"))));

                                    crs.AttachFile(fdSignalHTML, out res, out ss);
                                    if (ss)
                                    {
                                        Logger.Info("SignalHTML was attached to the document " + regDoc.RegistrationNumber + " for the signal " + _ID);
                                    }
                                    else
                                    {
                                        Logger.Error("Problem " + res + " with attaching SignalHTML to the document " + regDoc.RegistrationNumber + " for the signal " + _ID);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error("Error attaching SignalHTML to document " + regDoc.RegistrationNumber + " for signal " + _ID, ex);
                                }

                                try
                                {
                                    if (signal.IMAGEs.Any())
                                    {
                                        foreach (IMAGE img in signal.IMAGEs)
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
                                                Logger.Info("Image " + img.FILENAME + " was attached to the document " + regDoc.RegistrationNumber + " for the signal " + _ID);
                                            }
                                            else
                                            {
                                                Logger.Error("Problem " + result + " with attaching image " + img.FILENAME + " to the document " + regDoc.RegistrationNumber + " for the signal " + _ID);
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error("Error attaching images to document " + regDoc.RegistrationNumber + " for signal " + _ID, ex);
                                }


                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        signal.STATUS_ID = Status.New;
                        context.SaveChanges();
                        Logger.Error("Error creating document in Acstre for signal " + _ID, ex);
                        throw;
                    }
                }
                else
                {
                    var tmp = context.SIGNALs.Find(_ID);
                    tmp.STATUS_ID = Status.InProgress;
                    context.SaveChanges();
                    Logger.Info("No Acstre integration. State for signal " + _ID + " was changed to InProgress.");
                    SendInProgressMail(signal);
                }
            }
            else
            {
                Logger.Error("Сигналът е вече в InProgress, не може отново да премине в InProgress");
            }

        }

        public void Resolved()
        {
            var signal = context.SIGNALs.Find(_ID);
            signal.STATUS_ID = Status.Resolved;
            context.SaveChanges();

            var resolved = context.SIGNALs.Where(i => i.ASSOC_SIGNAL_ID == signal.ID);
            try
            {
                foreach (var resolve in resolved)
                {

                    resolve.STATUS_ID = Status.Resolved;

                }
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Logger.Error("Error while changing status to resolve of linked signals to signal " + signal.ID, ex);
            }

            if(signal != null)
            {
                try
                {
                    if (signal.UserProfile != null && (!signal.NOTIFICATION.HasValue || (signal.NOTIFICATION.HasValue && signal.NOTIFICATION.Value)))
                    {
                        if (!string.IsNullOrEmpty(signal.UserProfile.Email))
                        {
                            Logger.Info("Sending Resolve email notification for signal " + signal.ID + " to UserProfile" + signal.UserProfile.Email + " with name " + signal.UserProfile.FullName);
                            dynamic email = new Email("Resolve");
                            email.Number = signal.ID;
                            email.To = signal.UserProfile.Email;
                            email.UserName = signal.UserProfile.FullName;
                            email.Send();
                            Logger.Info("Sent Resolve email notification for signal " + signal.ID + " to UserProfile " + signal.UserProfile.Email + " with name " + signal.UserProfile.FullName);
                        }
                    }

                    if (!string.IsNullOrEmpty(signal.SUBMITTER.EMAIL) && ((signal.UserProfile == null) || (signal.UserProfile.Email != signal.SUBMITTER.EMAIL))
                        && (!signal.NOTIFICATION.HasValue || (signal.NOTIFICATION.HasValue && signal.NOTIFICATION.Value)
                        ))
                    {
                        Logger.Info("Sending Resolve email notification for signal " + signal.ID + " to submiter " + signal.SUBMITTER.EMAIL + " with name " + signal.SUBMITTER.NAME);
                        dynamic email = new Email("Resolve");
                        email.Number = signal.ID;
                        email.To = signal.SUBMITTER.EMAIL;
                        email.UserName = signal.SUBMITTER.NAME;
                        email.Send();
                        Logger.Info("Sent Resolve email notification for signal " + signal.ID + " to submiter " + signal.SUBMITTER.EMAIL + " with name " + signal.SUBMITTER.NAME);
                    }
                    
                }
                catch (Exception ex)
                {
                    Logger.Error("Sending signal answer mail notification error.", ex);
                }

                var subscriptions = context.SUBSCRIPTIONs.Where(i => i.SIGNAL_ID == signal.ID);

                foreach (var subscription in subscriptions)
                {
                    try
                    {
                        Logger.Info("Sending Resolve subscription email notification for signal " + signal.ID + " to UserProfile " + signal.SUBMITTER.EMAIL + " with name " + signal.SUBMITTER.NAME);
                        dynamic emailSubscription = new Email("Subscription");
                        emailSubscription.Number = signal.ID;
                        emailSubscription.To = subscription.UserProfile.Email;
                        emailSubscription.UserName = subscription.UserProfile.FullName;
                        emailSubscription.Send();
                        Logger.Info("Sent Resolve subscription email notification for signal " + signal.ID + " to UserProfile " + signal.SUBMITTER.EMAIL + " with name " + signal.SUBMITTER.NAME);
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Error while sending answer mail for subscriber to signal " + subscription.ID, ex);
                    }
                }

                var linked = context.SIGNALs.Where(i => i.ASSOC_SIGNAL_ID == signal.ID);

                foreach (var link in linked)
                {
                    try
                    {
                        Logger.Info("Changing status to Resolved for linked signal " + link.ID);
                        link.STATUS_ID = Status.Resolved;
                        context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Error changing status to Resolved for linked signal " + link.ID, ex);
                    }

                    try
                    {
                        Logger.Info("Sending Resolve linked email notification for signal " + signal.ID + " to UserProfile " + signal.SUBMITTER.EMAIL + " with name " + signal.SUBMITTER.NAME);
                        dynamic emailSubscription = new Email("Linked");
                        emailSubscription.Number = link.ID;
                        emailSubscription.To = link.UserProfile.Email;
                        emailSubscription.UserName = link.UserProfile.FullName;
                        emailSubscription.Parent = signal.ID;
                        emailSubscription.Send();
                        Logger.Info("Sent Resolve linked email notification for signal " + signal.ID + " to UserProfile " + signal.SUBMITTER.EMAIL + " with name " + signal.SUBMITTER.NAME);
                        
                        if (!string.IsNullOrEmpty(link.SUBMITTER.EMAIL) && ((link.UserProfile == null) || (link.UserProfile.Email != link.SUBMITTER.EMAIL)))
                        {
                            Logger.Info("Sending Resolve linked email notification for signal " + signal.ID + " to SUBMITTER " + signal.SUBMITTER.EMAIL + " with name " + signal.SUBMITTER.NAME);
                            dynamic email = new Email("Linked");
                            emailSubscription.Number = link.ID;
                            emailSubscription.To = link.SUBMITTER.EMAIL;
                            emailSubscription.UserName = link.SUBMITTER.NAME;
                            emailSubscription.Parent = signal.ID;
                            emailSubscription.Send();
                            Logger.Info("Sent Resolve linked email notification for signal " + signal.ID + " to SUBMITTER " + signal.SUBMITTER.EMAIL + " with name " + signal.SUBMITTER.NAME);
                        }

                        
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Error while sending answer mail for linked signal " + link.ID, ex);
                    }
                }
            }
        }
        
        public void Closed()
        {
            var signal = context.SIGNALs.Include("UserProfile").Where(i => i.ID == _ID).FirstOrDefault();
            signal.STATUS_ID = Status.Closed;
            context.SaveChanges();

            var closed = context.SIGNALs.Where(i => i.ASSOC_SIGNAL_ID == signal.ID);
            try
            {
                foreach (var close in closed)
                {
                    signal.STATUS_ID = Status.Closed;
                }
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Logger.Error("Error while changing status to close of linked signals to signal " + signal.ID, ex);
            }

            if (signal != null)
            {
                try
                {
                    if (signal.UserProfile != null && (!signal.NOTIFICATION.HasValue || (signal.NOTIFICATION.HasValue && signal.NOTIFICATION.Value)))
                    {
                        if (!string.IsNullOrEmpty(signal.UserProfile.Email))
                        {
                            Logger.Info("Sending Close email notification for signal " + signal.ID + " to UserProfile" + signal.UserProfile.Email + " with name " + signal.UserProfile.FullName);
                            dynamic email = new Email("Closed");
                            email.Number = signal.ID;
                            email.To = signal.UserProfile.Email;
                            email.UserName = signal.UserProfile.FullName;
                            email.Send();
                            Logger.Info("Sent Close email notification for signal " + signal.ID + " to UserProfile " + signal.UserProfile.Email + " with name " + signal.UserProfile.FullName);
                        }
                    }

                    if (!string.IsNullOrEmpty(signal.SUBMITTER.EMAIL) && ((signal.UserProfile == null) || (signal.UserProfile.Email != signal.SUBMITTER.EMAIL))
                        && (!signal.NOTIFICATION.HasValue || (signal.NOTIFICATION.HasValue && signal.NOTIFICATION.Value)))
                    {
                        Logger.Info("Sending Close email notification for signal " + signal.ID + " to submiter " + signal.SUBMITTER.EMAIL + " with name " + signal.SUBMITTER.NAME);
                        dynamic email = new Email("Closed");
                        email.Number = signal.ID;
                        email.To = signal.SUBMITTER.EMAIL;
                        email.UserName = signal.SUBMITTER.NAME;
                        email.Send();
                        Logger.Info("Sent Close email notification for signal " + signal.ID + " to submiter " + signal.SUBMITTER.EMAIL + " with name " + signal.SUBMITTER.NAME);
                    }
                    
                }
                catch (Exception ex)
                {
                    Logger.Error("Sending signal close mail notification error.", ex);
                }

                var subscriptions = context.SUBSCRIPTIONs.Where(i => i.SIGNAL_ID == signal.ID);

                foreach (var subscription in subscriptions)
                {
                    try
                    {
                        Logger.Info("Sending Close subscription email notification for signal " + signal.ID + " to UserProfile " + subscription.UserProfile.Email + " with name " + subscription.UserProfile.FullName);
                        dynamic emailSubscription = new Email("Subscription_Closed");
                        emailSubscription.Number = signal.ID;
                        emailSubscription.To = subscription.UserProfile.Email;
                        emailSubscription.UserName = subscription.UserProfile.FullName;
                        emailSubscription.Send();
                        Logger.Info("Sent Close subscription email notification for signal " + signal.ID + " to UserProfile " + subscription.UserProfile.Email + " with name " + subscription.UserProfile.FullName);
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Error while sending Close mail for subscriber to signal " + subscription.ID, ex);
                    }
                }

                var linked = context.SIGNALs.Where(i => i.ASSOC_SIGNAL_ID == signal.ID);

                foreach (var link in linked)
                {
                    try
                    {
                        Logger.Info("Changing status to Closed for linked signal " + link.ID);
                        link.STATUS_ID = Status.Closed;
                        context.SaveChanges();                        
                    }
                    catch(Exception ex)
                    {
                        Logger.Error("Error changing status to Closed for linked signal " + link.ID, ex);
                    }

                    try
                    {
                        Logger.Info("Sending Close linked email notification for signal " + link.ID + " with parent signal " + signal.ID + " to UserProfile " + link.UserProfile.Email + " with name " + link.UserProfile.FullName);
                        dynamic emailSubscription = new Email("Linked_Closed");
                        emailSubscription.Number = link.ID;
                        emailSubscription.To = link.UserProfile.Email;
                        emailSubscription.UserName = link.UserProfile.FullName;
                        emailSubscription.Parent = signal.ID;
                        emailSubscription.Send();
                        Logger.Info("Sent Close linked email notification for signal " + link.ID + " with parent signal " + signal.ID + " to UserProfile " + link.UserProfile.Email + " with name " + link.UserProfile.FullName);

                        if (!string.IsNullOrEmpty(link.SUBMITTER.EMAIL) && ((link.UserProfile == null) || (link.UserProfile.Email != link.SUBMITTER.EMAIL)))
                        {
                            Logger.Info("Sending Close linked email notification for signal " + link.ID + " with parent signal " + signal.ID + " to SUBMITTER " + link.SUBMITTER.EMAIL + " with name " + link.SUBMITTER.NAME);
                            dynamic email = new Email("Linked_Closed");
                            emailSubscription.Number = link.ID;
                            emailSubscription.To = link.SUBMITTER.EMAIL;
                            emailSubscription.UserName = link.SUBMITTER.NAME;
                            emailSubscription.Parent = signal.ID;
                            emailSubscription.Send();
                            Logger.Info("Sent Close linked email notification for signal " + link.ID + " with parent signal " + signal.ID + " to SUBMITTER " + link.SUBMITTER.EMAIL + " with name " + link.SUBMITTER.NAME);
                        }


                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Error while sending Close mail for linked signal " + link.ID, ex);
                    }
                }
            }
        }

        public void Rejected()
        {
            var signal = context.SIGNALs.Include("UserProfile").Where(i => i.ID == _ID).FirstOrDefault();
            signal.STATUS_ID = Status.Rejected;
            context.SaveChanges();
        }

        public void AwaitingResponse()
        {
            var signal = context.SIGNALs.Include("UserProfile").Where(i => i.ID == _ID).FirstOrDefault();
            signal.STATUS_ID = Status.AwaitingResponse;
            context.SaveChanges();

            var linked = context.SIGNALs.Where(i => i.ASSOC_SIGNAL_ID == signal.ID);

            foreach (var link in linked.ToList())
            {
                try
                {
                    if (link.STATUS_ID >= Status.InProgress)
                    {
                        Logger.Info("Changing status to AwaitingResponse for linked signal " + link.ID);
                        link.STATUS_ID = Status.AwaitingResponse;
                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error("Error changing status to AwaitingResponse for linked signal " + link.ID, ex);
                }
            }
        }


        //public void SendForExamination()
        //{
        //    var signal = context.SIGNALs.Find(_ID);
        //    signal.STATUS_ID = Status.Resolved;
        //    context.SaveChanges();
        //}
    }
}