using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.ApplicationServices;
using System.Web.Mvc;
using System.Web.Security;
using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.States;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public class Select
    {
        private static List<StateItem> GetStates(IEnumerable<int> Statuses)
        {
            using (InfoCenterEntities context = new InfoCenterEntities())
            {
                var stateList = from i in context.STATUS
                                where Statuses.Contains(i.ID)
                                select new StateItem
                                {
                                    ID = i.ID,
                                    NAME = i.NAME
                                };
                return stateList.ToList();
            }
        }

        private static List<StateItem> GetPetitionStates(IEnumerable<int> Statuses)
        {
            using (InfoCenterEntities context = new InfoCenterEntities())
            {
                var stateList = from i in context.PETITION_STATUS
                                where Statuses.Contains(i.ID)
                                select new StateItem
                                {
                                    ID = i.ID,
                                    NAME = i.NAME
                                };
                return stateList.ToList();
            }
        }

        public static List<StateItem> GetStates(int signalID)
        {
            StatusState stateTransition = new StatusState(signalID, null);
            return GetStates(stateTransition.GetAllowedStates());
        }

        public static List<StateItem> IR_GetStates(int signalID)
        {
            IRStatusState stateTransition = new IRStatusState(signalID, null);
            return GetStates(stateTransition.GetAllowedStates());
        }

        public static List<StateItem> Petition_GetStates(int signalID)
        {
            PetitionStatusState stateTransition = new PetitionStatusState(signalID, null);
            return GetPetitionStates(stateTransition.GetAllowedStates());
        }

        private static List<StateItem> GetStates(string[] items)
        {
            using (InfoCenterEntities context = new InfoCenterEntities())
            {
                var stateList = from i in context.STATUS
                                where items.Contains(i.CODE)
                                select new StateItem
                                {
                                    ID = i.ID,
                                    NAME = i.NAME
                                };
                return stateList.ToList();
            }
        }

        public static List<StateItem> WebStatusList(int currentID)
        {
            StatusState state_transition = new StatusState();


            InfoCenterEntities context = new InfoCenterEntities();

            if (currentID == 0)
            {
                return GetStates(new string[]{"New"});
            }

            var currentStatus = context.STATUS.Find(currentID);

            if (currentStatus.CODE == "New")
            {
                return GetStates(new string[] { "SendForExamination" });
            }

            if (currentStatus.CODE == "SendForExamination")
            {
                return GetStates(new string[] { "InProgress", "Duplicate", "Rejected" });
            }

            if (currentStatus.CODE == "Rejected")
            {
                return GetStates(new string[] { "SendForExamination" });
            }

            if (currentStatus.CODE == "Duplicate")
            {
                return GetStates(new string[] { "InProgress" });
            }

            if (currentStatus.CODE == "InProgress")
            {
                return GetStates(new string[] { "Resolved" });
            }

            if (currentStatus.CODE == "Resolved")
            {
                return GetStates(new string[] { "Closed" });
            }

            return GetStates(new string[] { "Closed" });
        }
    }

    public class StateItem
    {
        public int ID { get; set; }
        public string NAME { get; set; }
    }

    public class StateStringItem
    {
        public string ID { get; set; }
        public string NAME { get; set; }
    }
}