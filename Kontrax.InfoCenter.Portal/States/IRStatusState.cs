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
using System.Data.Entity.Validation;

namespace Kontrax.InfoCenter.Portal.States
{

    public class IRStatusState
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

        public IRStatusState(int ID, string currentUser){
            this._ID = ID;
            this._currentUser = currentUser;
            var current_status_id = context.INFO_REQUEST.Find(_ID).STATUS.ID;
            statusTransition = new StateMachine<int, int>(current_status_id);

            InitializeStateMachine();
        }

        public IRStatusState()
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
                .Ignore(Status.New)
                .Permit(Status.InProgress, Status.InProgress)
                .Permit(Status.Closed, Status.Closed);

            //statusTransition.Configure(Status.SendForExamination)
            //    .OnEntry(SendForExamination)
            //    .Permit(Status.InProgress, Status.InProgress)
            //    .Permit(Status.Rejected, Status.Rejected)
            //    .Permit(Status.Closed, Status.Closed);

            statusTransition.Configure(Status.Rejected)
                .Permit(Status.InProgress, Status.InProgress)
                .Permit(Status.Closed, Status.Closed);

            statusTransition.Configure(Status.AwaitingResponse)
                .Permit(Status.InProgress, Status.InProgress)
                .Permit(Status.Closed, Status.Closed);

            statusTransition.Configure(Status.InProgress)
                .OnEntry(InProgress)
                .Permit(Status.Closed, Status.Closed);

            statusTransition.Configure(Status.Resolved)
                .OnEntry(Resolved)
                .Permit(Status.Closed, Status.Closed);

            statusTransition.Configure(Status.Closed)
                .OnEntry(Closed)
                .Permit(Status.InProgress, Status.InProgress);
        }

        public void ChangeStatus(int newStatus, string reason = null)
        {
            statusTransition.Fire(newStatus);
            try
            {
                if (!string.IsNullOrEmpty(reason))
                {
                    var infoRequest = context.INFO_REQUEST.Find(_ID);
                    infoRequest.REASON = reason;
                    infoRequest.MODIFIED_BY = _currentUser;
                    infoRequest.MODIFIED_ON = DateTime.Now;
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Logger.Error("ChangeIR_Status - error saving reasone.", ex);
            }
        }

        public void New()
        {
            var infoRequest = context.INFO_REQUEST.Find(_ID);
            infoRequest.STATUS_ID = Status.New;
            context.SaveChanges();
        }

        public void InProgress()
        {
            var infoRequest = context.INFO_REQUEST.Include("UserProfile").Where(i => i.ID == _ID).FirstOrDefault();
            infoRequest.STATUS_ID = Status.InProgress;
            context.SaveChanges();

            //dynamic email = new Email("Approved");
            //email.Number = infoRequest.ID;
            //email.To = infoRequest.UserProfile.Email?? infoRequest.SUBMITTER.EMAIL;
            //email.UserName = infoRequest.SUBMITTER.NAME;
            //email.Send();
        }

        public void Resolved()
        {
            var infoRequest = context.INFO_REQUEST.Find(_ID);
            infoRequest.STATUS_ID = Status.Resolved;
            context.SaveChanges();
        }
        
        public void Closed()
        {

                var infoRequest = context.INFO_REQUEST.Include("UserProfile").Where(i => i.ID == _ID).FirstOrDefault();
                infoRequest.STATUS_ID = Status.Closed;
                try
                {
                context.SaveChanges();
            }
            catch (DbEntityValidationException dbEx)
            {
                string error = "";
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        error = String.Format("\n{0} {1} {2}", DateTime.Now.ToString(), validationError.PropertyName, validationError.ErrorMessage);
                    }
                }
                throw;
            }

            try
            {
                if (infoRequest.UserProfile != null)
                {
                    var adr = infoRequest.UserProfile.Email ?? infoRequest.SUBMITTER.EMAIL;
                    
                    if (adr != null)
                    {
                        dynamic email = new Email("ClosedIR");
                        email.Number = infoRequest.ID;
                        email.To = adr;
                        email.UserName = infoRequest.SUBMITTER.NAME;
                        email.Send();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Sending infoRequest close mail notification error.", ex);
            }

            var subscriptions = context.SUBSCRIPTIONs.Where(i => i.ID == infoRequest.ID);

            foreach (var subscription in subscriptions)
            {
                try
                {
                    dynamic emailSubscription = new Email("SubscriptionIR");
                    emailSubscription.Number = infoRequest.ID;
                    emailSubscription.To = subscription.UserProfile.Email;
                    emailSubscription.UserName = subscription.UserProfile.FullName;
                    emailSubscription.Send();
                }
                catch (Exception ex)
                {
                    Logger.Error("Sending infoRequest subscription close mail notification error.", ex);
                }
            }

        }

        //public void SendForExamination()
        //{
        //    var infoRequest = context.INFO_REQUEST.Include("UserProfile").Where(i => i.ID == _ID).FirstOrDefault();
        //    infoRequest.STATUS_ID = Status.SendForExamination;
        //    context.SaveChanges();
        //}
    }
}