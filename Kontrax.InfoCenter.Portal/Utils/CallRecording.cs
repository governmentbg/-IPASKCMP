using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public class CallRecording
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger
            (System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private const int secretValue = 16777216;

        public static string GetRealCallId(String id)
        {
            if (id != null)
            {
                int nodID = 0;
                int callID = 0;
                bool error = false;

                if (id.Contains('/'))
                {
                    string[] str = id.Split('/');
                    if (!int.TryParse(str[0], out callID))
                    {
                        log.Info("Parse error for callID " + str[0]);
                        error = true;
                    }

                    if (!int.TryParse(str[1], out nodID))
                    {
                        log.Info("Parse error for nodID " + str[1]);
                        error = true;
                    }

                    int val = 0;
                    if (!error)
                        val = (nodID * secretValue) + callID;

                    //log.Info("Converting id " + id + " to " + val);

                    return val.ToString();
                }
                else
                    return string.Empty;
            }
            else
            {
                return string.Empty;
            }
        }
    }
}