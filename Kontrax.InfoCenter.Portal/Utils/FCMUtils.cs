using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public class FCMUtils
    {
        public static FirebaseApp _FirebaseApp { get; set; }

        public static void SendFCMNotification(string optionsFile, string title, string body, Dictionary<string, string> data)
        {
            if (_FirebaseApp == null)
            {
                _FirebaseApp = FirebaseApp.Create(new AppOptions()
                {
                    Credential = GoogleCredential.FromFile(optionsFile),
                });
            }

            var registrationToken = "fqCo_-tXKvY:APA91bGQ47Q2egnqn4Ml...";

            var message = new FirebaseAdmin.Messaging.Message()
            {
                Topic = "all",
                Notification = new Notification()
                {
                    Body = body,
                    Title = title
                },
                Data = data                ,
                Android = new AndroidConfig()
                {
                    Notification = new AndroidNotification()
                    {
                        ClickAction = "FCM_PLUGIN_ACTIVITY"
                    }
                }
            };

            string response = FirebaseMessaging.DefaultInstance.SendAsync(message).Result;
        }
    }
}