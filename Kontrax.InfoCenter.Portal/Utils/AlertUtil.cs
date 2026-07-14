using Kontrax.InfoCenter.Portal.Models;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public static class AlertUtil
    {
        private const string _tempDataKey = "TempDataAlerts";

        public const string Success = "success";
        public const string Information = "info";
        public const string Warning = "warning";
        public const string Danger = "danger";

        /// <summary>
        /// Добавяне на съобщение
        /// </summary>
        /// <param name="alertStyle"></param>
        /// <param name="message">Съобщение</param>
        /// <param name="dismissable">Премахваемо</param>
        public static void AddAlert(TempDataDictionary tempData, string alertStyle, string message, bool isDismissable)
        {
            List<AlertModel> alerts = GetAlerts(tempData);
            alerts.Add(new AlertModel(alertStyle, message, isDismissable));
            tempData[_tempDataKey] = alerts;
        }

        public static List<AlertModel> GetAlerts(TempDataDictionary tempData)
        {
            return tempData.ContainsKey(_tempDataKey)
                ? (List<AlertModel>)tempData[_tempDataKey]
                : new List<AlertModel>();
        }
    }
}
