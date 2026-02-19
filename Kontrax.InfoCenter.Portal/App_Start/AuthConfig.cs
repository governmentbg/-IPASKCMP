using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Web.WebPages.OAuth;
using Kontrax.InfoCenter.Portal.Models;
using Kontrax.InfoCenter.DAL;

namespace Kontrax.InfoCenter.Portal
{
    public static class AuthConfig
    {
        public static void RegisterAuth()
        {
            using (var context = new InfoCenterEntities())
            {
                try
                {
                    var settings = context.SETTINGS.Single();
                    // To let users of this site log in using their accounts from other sites such as Microsoft, Facebook, and Twitter,
                    // you must update this site. For more information visit http://go.microsoft.com/fwlink/?LinkID=252166

                    try
                    {
                        if (settings.HAS_MICROSOFT_AUTH)
                        {
                            OAuthWebSecurity.RegisterMicrosoftClient(
                                clientId: settings.MICROSOFT_ID,
                                clientSecret: settings.MICROSOFT_SECRET);
                        }
                    }
                    catch { }

                    try
                    {
                        if (settings.HAS_TWITTER_AUTH)
                        {
                            OAuthWebSecurity.RegisterTwitterClient(
                                consumerKey: settings.TWITTER_KEY, 
                                consumerSecret: settings.TWITTER_SECRET); 
                        }
                    }
                    catch { }

                    try
                    {
                        if (settings.HAS_FACEBOOK_AUTH)
                        {
                            OAuthWebSecurity.RegisterFacebookClient(
                                appId: settings.FACEBOOK_ID,
                                appSecret: settings.FACEBOOK_SECRET); 
                        }
                    }
                    catch { }

                    try
                    {
                        if (settings.HAS_GOOGLE_AUTH)
                        {
                            OAuthWebSecurity.RegisterGoogleClient();
                        }
                    }
                    catch { }

                    try
                    {
                        if (settings.HAS_YAHOO_AUTH)
                        {
                            OAuthWebSecurity.RegisterYahooClient();
                        }
                    }
                    catch { }

                    try
                    {
                        if (settings.HAS_LINKEDIN_AUTH)
                        {
                            OAuthWebSecurity.RegisterLinkedInClient(
                                consumerKey: settings.LINKEDIN_KEY,
                                consumerSecret: settings.LINKEDIN_SECRET);
                        }
                    }
                    catch { }
                }
                catch
                {
                    // Няма достъп до базата
                }
            }
        }
    }
}
