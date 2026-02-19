using Kontrax.InfoCenter.Portal.Filters;
using Kontrax.InfoCenter.Portal.Models;
using Microsoft.Web.WebPages.OAuth;
using Newtonsoft.Json;
using Postal;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;
using System.Web.Security;
using WebMatrix.WebData;

namespace Kontrax.InfoCenter.Portal.Controllers.api
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class AccountController : BaseApiController
    {
        [HttpGet]
        [Authorize]
        [JwtAuthentication]
        public string Test()
        {
            return "It works";
        }

        [HttpPost]
        public HttpResponseMessage Login(LoginModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (CheckUser(model))
                    {
                        string token = JwtManager.GenerateToken(model.UserName);
                        return Request.CreateResponse(HttpStatusCode.OK, token);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.BadRequest);
                    }
                }
                else
                {
                    Logger.Info("Invalid login attempt!");
                    return Request.CreateResponse(HttpStatusCode.BadRequest);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpPost]
        public HttpResponseMessage ExternalLogin(ExternalLoginModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    UserOutputData userData = CheckExternalUser(model);
                    if (userData!= null) {
                        if (!String.IsNullOrWhiteSpace(userData.local_user_name))
                        {
                            string token = JwtManager.GenerateToken(userData.local_user_name);
                            return Request.CreateResponse(HttpStatusCode.OK, token);
                        }
                        else
                        {
                            // Създаваме нов потребител използвайки данните от социалната мрежа
                            using (UsersContext db = new UsersContext())
                            {
                                string newUserName = String.Format("{0}{1}", model.Provider, userData.id);
                                UserProfile user = db.UserProfiles.FirstOrDefault(u => u.UserName.ToLower() == newUserName);
                                // Check if user already exists
                                if (user == null)
                                {
                                    // Insert name into the profile table
                                    UserProfile newUser = db.UserProfiles.Add(new UserProfile { UserName = newUserName, PIN = "1111", Notification = true, FullName = userData.name, Phone = "", Email = userData.email });
                                    db.SaveChanges();

                                    db.ExternalUsers.Add(new ExternalUserInformation
                                    {
                                        UserId = newUser.UserId,
                                        FullName = userData.name
                                    });
                                    db.SaveChanges();

                                    OAuthWebSecurity.CreateOrUpdateAccount(model.Provider, model.ProviderUserId, newUserName);

                                    Roles.AddUserToRole(newUserName, "User");
                                    string token = JwtManager.GenerateToken(newUser.UserName);
                                    return Request.CreateResponse(HttpStatusCode.OK, token);
                                }
                                else
                                {
                                    return Request.CreateResponse(HttpStatusCode.BadRequest);
                                }
                            }
                        }
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.BadRequest);
                    }
                }
                else
                {
                    Logger.Info($"Невалиден опит за вход за {model?.Provider} {model?.ProviderUserId} !");
                    return Request.CreateResponse(HttpStatusCode.BadRequest);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public HttpResponseMessage Register(RegisterModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (WebSecurity.UserExists(model.UserName))
                    {
                        return Request.CreateResponse(HttpStatusCode.BadRequest, new { isUsernameBusy = true });
                    }

                    string confirmationToken = WebSecurity.CreateUserAndAccount(model.UserName, model.Password, propertyValues: new { FullName = model.FullName, PIN = "1111", Notification = true, Email = model.Email, Phone = model.Phone, PrivacyPolicyConsent = true, PrivacyPolicyModificationDate = DateTime.Now }, requireConfirmationToken: true);
                    WebSecurity.Login(model.UserName, model.Password);
                    Roles.AddUserToRole(model.UserName, "User");

                    dynamic email = new Email("RegEmail");
                    email.To = model.Email;
                    email.UserName = model.UserName;
                    email.ConfirmationToken = confirmationToken;
                    email.Send();

                    return new HttpResponseMessage(HttpStatusCode.OK);
                }
                catch (MembershipCreateUserException e)
                {
                    // TODO: Log the exception
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Грешка, моля проверете данните.");
                }
            }

            return Request.CreateResponse(HttpStatusCode.BadRequest, "Грешка, моля проверете данните.");
        }

        [HttpGet]
        [Authorize]
        [JwtAuthentication]
        public ProfileViewModel GetAccountSettingsData()
        {
            var userid = WebSecurity.GetUserId(User.Identity.Name);
            using (UsersContext db = new UsersContext())
            {
                var user = db.UserProfiles.Find(userid);
                var model = new ProfileViewModel
                {
                    Email = user.Email,
                    FullName = user.FullName,
                    Phone = user.Phone,
                    PrivacyPolicyConsent = user.PrivacyPolicyConsent,
                    UserId = user.UserId
                };

                return model;
            }
        }

        [HttpPut]
        [Authorize]
        [JwtAuthentication]
        public bool UpdateAccountSettingsData(ProfileViewModel model)
        {
            try
            {
                var userid = WebSecurity.GetUserId(User.Identity.Name);
                using (UsersContext db = new UsersContext())
                {
                    var user = db.UserProfiles.Find(userid);

                    user.FullName = model.FullName;
                    user.Phone = model.Phone;

                    db.SaveChanges();
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        [HttpPut]
        [Authorize]
        [JwtAuthentication]
        public bool ChangePassword(ChangePasswordModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.NewPassword != model.ConfirmPassword)
                {
                    return false;
                }

                bool success = WebSecurity.ChangePassword(User.Identity.Name, model.OldPassword, model.NewPassword);
                return success;
            }

            return false;
        }

        private bool CheckUser(LoginModel model)
        {
            int userId = WebSecurity.GetUserId(model.UserName);
            using (var ucontext = new UsersContext())
            {
                var user = ucontext.UserProfiles.Where(profile => profile.UserId == userId).FirstOrDefault();
                if (user != null && !user.IsDisabled)
                {
                    return WebSecurity.Login(model.UserName, model.Password);
                }
            }

            return false;
        }

        private UserOutputData CheckExternalUser(ExternalLoginModel model)
        {
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            switch (model.Provider)
            {
                case "facebook":
                    using (var client = new HttpClient())
                    {
                        var urlProfile = "https://graph.facebook.com/me?fields=id,name,email&access_token=" + model.Token;
                        client.CancelPendingRequests();
                        HttpResponseMessage output = client.GetAsync(urlProfile).Result;
                        if (output.IsSuccessStatusCode)
                        {
                            string outputData = output.Content.ReadAsStringAsync().Result;
                            var facebookData = JsonConvert.DeserializeObject<UserOutputData>(outputData);

                            string userName = OAuthWebSecurity.GetUserName(model.Provider, facebookData.id);
                            facebookData.local_user_name = userName;
                            return facebookData;
                        }
                        else
                        {
                            return null;
                        }
                    }
                case "google":
                    using (var client = new HttpClient())
                    {
                        try
                        {
                            var urlProfile = "https://www.googleapis.com/oauth2/v1/userinfo?access_token=" + model.Token;
                            client.CancelPendingRequests();
                            HttpResponseMessage output = client.GetAsync(urlProfile).Result;
                            if (output.IsSuccessStatusCode)
                            {
                                string outputData = output.Content.ReadAsStringAsync().Result;
                                var googleData = JsonConvert.DeserializeObject<UserOutputData>(outputData);

                                string userName = OAuthWebSecurity.GetUserName(model.Provider, googleData.id);
                                googleData.local_user_name = userName;
                                return googleData;
                            }
                            else
                            {
                                return null;
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger.Error(ex);
                            return null;
                        }
                    }
                case "apple":
                    using (var client = new HttpClient())
                    {
                        try
                        {
                            var stream = model.Token;
                            var handler = new JwtSecurityTokenHandler();
                            var jsonToken = handler.ReadToken(stream);
                            var tokenS = handler.ReadToken(stream) as JwtSecurityToken;
                            var appleData = new UserOutputData()
                            {
                                email = tokenS.Claims.First(claim => claim.Type == "email").Value,
                                id = tokenS.Claims.First(claim => claim.Type == "sub").Value,
                                name = model.FullName
                            };

                            string userName = OAuthWebSecurity.GetUserName(model.Provider, appleData.id);
                            appleData.local_user_name = userName;
                            return appleData;
                        }
                        catch (Exception ex)
                        {
                            Logger.Error(ex);
                            return null;
                        }
                    }
                default: return null;
            }

        }

    }
}
