using Recaptcha.Web;
using Recaptcha.Web.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using DotNetOpenAuth.AspNet;
using Microsoft.Web.WebPages.OAuth;
using WebMatrix.WebData;
using Kontrax.InfoCenter.Portal.Filters;
using Kontrax.InfoCenter.Portal.Models;
using InfoCenter;
using Kontrax.InfoCenter.Portal.Utils;
using Postal;
using System.DirectoryServices.AccountManagement;
using System.Threading.Tasks;
using Newtonsoft.Json;
using CaptchaMvc.HtmlHelpers;
using System.Text;
using System.Net.Http;
using System.Net;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    [Authorize]
    [InitializeSimpleMembership]
    public class AccountController : BaseController
    {
        /// <summary>
        /// The open auth cookie token.
        /// </summary>
        private const string OpenAuthCookieToken = "OAuth";

        private static string _DefaultPassword = ".....";

        [Authorize(Roles = Utils.InfoCenterRoles._Administrator)]
        public ActionResult Index()
        {
            ViewData.Add("UserRoles", new SelectList(Roles.GetAllRoles().ToList(), Utils.InfoCenterRoles.Operator));

            return View();
        }

        [AllowAnonymous]
        public ActionResult PrivacyPolicy()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult RemoveUser()
        {
            return View();
        }

        [Authorize(Roles = Utils.InfoCenterRoles._Administrator)]
        public JsonResult ChangePassword(string UserName, string newPassword)
        {
            try
            {
                string token = WebSecurity.GeneratePasswordResetToken(UserName);

                bool result = false;

                try
                {
                    result = WebSecurity.ResetPassword(token, newPassword);
                }
                catch
                {
                    result = false;
                }


                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }

        [Authorize]
        [HttpPost]
        public ActionResult Remove(string id, string password)
        {
            if (User.Identity.Name == id && User.IsInRole(Kontrax.InfoCenter.Portal.Utils.InfoCenterRoles.User))
            {
                if (!String.IsNullOrWhiteSpace(password) && WebSecurity.Login(id, password))
                {
                    // Може да анонимизираме само себе си
                    var userid = WebSecurity.GetUserId(User.Identity.Name);
                    WebSecurity.Logout();
                    using (UsersContext db = new UsersContext())
                    {
                        Logger.Auth($"Изтриване на потребител {User.Identity.Name}");
                        var user = db.UserProfiles.Find(userid);

                        user.FullName = "Изтрит потребител";
                        user.Phone = "";
                        user.Email = "";
                        user.UserName = "user-" + Guid.NewGuid().ToString();

                        using (DAL.InfoCenterEntities context = new DAL.InfoCenterEntities())
                        {
                            var signals = context.SIGNALs.Where(i => i.UserID == userid).ToList();
                            foreach (var signal in signals)
                            {
                                signal.SUBMITTER.NAME = "Изтрит потребител";
                                signal.SUBMITTER.PHONE = "";
                                signal.SUBMITTER.EMAIL = "";
                                signal.NOTIFICATION_PHONE = "";
                                foreach (var historyItem in signal.STATUS_HISTORY)
                                {
                                    if (historyItem.MODIFIED_BY != null)
                                    {
                                        historyItem.MODIFIED_BY.Replace(id, "Изтрит потребител");
                                    }
                                }
                            }

                            var petitions = context.PETITIONs.Where(i => i.UserID == userid).ToList();
                            foreach (var petition in petitions)
                            {
                                petition.SUBMITTER.NAME = "Изтрит потребител";
                                petition.SUBMITTER.PHONE = "";
                                petition.SUBMITTER.EMAIL = "";
                                petition.NOTIFICATION_PHONE = "";
                                foreach (var historyItem in petition.PETITION_STATUS_HISTORY)
                                {
                                    if (historyItem.MODIFIED_BY != null)
                                    {
                                        historyItem.MODIFIED_BY.Replace(id, "Изтрит потребител");
                                    }
                                }
                            }

                            var infoRequests = context.INFO_REQUEST.Where(i => i.UserID == userid).ToList();
                            foreach (var infoRequest in infoRequests)
                            {
                                infoRequest.SUBMITTER.NAME = "Изтрит потребител";
                                infoRequest.SUBMITTER.PHONE = "";
                                infoRequest.SUBMITTER.EMAIL = "";
                                foreach (var historyItem in infoRequest.IR_STATUS_HISTORY)
                                {
                                    if (historyItem.MODIFIED_BY != null)
                                    {
                                        historyItem.MODIFIED_BY.Replace(id, "Изтрит потребител");
                                    }
                                }
                            }

                            context.SaveChanges();
                        }
                        db.SaveChanges();
                    }
                }
                else
                {
                    Danger("Въведената парола не отговаря на потребителското име!");
                    return RedirectToAction("EditProfile");
                }
            }

            return RedirectToAction("UserRemoved");


        }

        [AllowAnonymous]
        public ActionResult UserRemoved()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public JsonResult IndexJson(string model, int page, int rows, string sidx, string sord)
        {
            AccountSearchModel accountModel = (AccountSearchModel)JsonConvert.DeserializeObject(model, typeof(AccountSearchModel),
             new JsonConverter[] { new JSONCustomDateConverter("dd.MM.yyyy") }
            );
            var users = Roles.GetUsersInRole(accountModel.UserRole);
            using (UsersContext db = new UsersContext())
            {
                var searchResult = from i in db.UserProfiles.ToList()
                                   where users.Contains(i.UserName)
                                   && (String.IsNullOrWhiteSpace(accountModel.UserName) || i.UserName.IndexOf(accountModel.UserName, StringComparison.OrdinalIgnoreCase) >= 0)
                                   && (String.IsNullOrWhiteSpace(accountModel.UserEMail) || (i.Email != null && i.Email.IndexOf(accountModel.UserEMail, StringComparison.OrdinalIgnoreCase) >= 0))
                                   select i;

                int rowstart = (page * rows) - rows;
                int rowend = page * rows;

                string sortExpression = string.Empty;
                if (!String.IsNullOrEmpty(sidx))
                {
                    sortExpression = sidx + " " + sord;
                }
                else
                {
                    sord = "id " + sord;
                }
                var records = (from i in db.UserProfiles.ToList()
                               where users.Contains(i.UserName)
                                && (String.IsNullOrWhiteSpace(accountModel.UserName) || i.UserName.IndexOf(accountModel.UserName, StringComparison.OrdinalIgnoreCase) >= 0)
                                    && (String.IsNullOrWhiteSpace(accountModel.UserEMail) || (i.Email != null && i.Email.IndexOf(accountModel.UserEMail, StringComparison.OrdinalIgnoreCase) >= 0))
                               select i).OrderBy(sortExpression).Skip(rowstart).Take(rows);


                var jsonData = new
                {
                    total = (searchResult.Count() > 0 ? (searchResult.Count() + rows - 1) / rows : 1),
                    page = page,
                    records = searchResult.Count(),
                    rows = records
                };
                return Json(jsonData, JsonRequestBehavior.AllowGet);
            }

        }

        [AllowAnonymous]
        public JsonResult IsUID_Available(string Username)
        {

            if (!WebSecurity.UserExists(Username))
                return Json(true, JsonRequestBehavior.AllowGet);

            string suggestedUID = String.Format(ControllerRes.Account.LoginController.UserNotAvailable, Username);

            for (int i = 1; i < 100; i++)
            {
                string altCandidate = Username + i.ToString();
                if (!WebSecurity.UserExists(altCandidate))
                {
                    suggestedUID = String.Format(ControllerRes.Account.LoginController.UserNotAvailableTryAnother, Username, altCandidate);
                    break;
                }
            }
            return Json(suggestedUID, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public ActionResult ChangeCulture(Culture lang, string returnUrl)
        {
            string retUrl = CultureUtils.ChangePath(lang, returnUrl, Request.ApplicationPath);
            return Redirect(retUrl);
        }

        //
        // GET: /Account/EditProfile

        public ActionResult EditProfile()
        {
            var userid = WebSecurity.GetUserId(User.Identity.Name);
            UsersContext db = new UsersContext();

            var mod = (from u in db.UserProfiles
                       where u.UserId == userid
                       select new ProfileViewModel
                       {
                           FullName = u.FullName,
                           Phone = u.Phone,
                           Email = u.Email,
                           PrivacyPolicyConsent = u.PrivacyPolicyConsent
                       }).FirstOrDefault();

            return View(mod);
        }

        //
        // POST: /Account/EditProfile

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProfile(ProfileViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var userid = WebSecurity.GetUserId(User.Identity.Name);
                    using (UsersContext db = new UsersContext())
                    {
                        var user = db.UserProfiles.Find(userid);

                        user.FullName = model.FullName;
                        user.Phone = model.Phone;
                        user.Email = model.Email;
                        user.PrivacyPolicyConsent = model.PrivacyPolicyConsent;

                        db.SaveChanges();
                    }

                    return View("SuccessProfileEditing");
                }
                catch (Exception ex)
                {
                    Logger.Error("Error changing profile for user " + User.Identity.Name, ex);
                    return View();
                }
            }
            return View();
        }

        //
        // GET: /Account/Login

        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        //
        // POST: /Account/Login

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel model, string returnUrl)
        {
            string ip = Request.Headers["X-Forwarded-For"] ?? Request.UserHostAddress;
            if (ModelState.IsValid)
            {
                int userId = WebSecurity.GetUserId(model.UserName);

                using (UsersContext ucontext = new UsersContext())
                {
                    var user = ucontext.UserProfiles.Where(profile => profile.UserId == userId).FirstOrDefault();
                    if (user != null && !user.IsDisabled)
                    {
                        if (WebSecurity.Login(model.UserName, model.Password, persistCookie: model.RememberMe))
                        {
                            Logger.Auth($"Успешен вход от {ip} за {model.UserName}. Автентикация с име и парола");
                            return RedirectToLocal(returnUrl);
                        }
                        else
                        {
                            if (user.IsDomainUser)
                            {
                                PrincipalContext pcontext = new PrincipalContext(ContextType.Domain, SystemSettings.Settings.AD_DOMAIN_NAME, SystemSettings.Settings.AD_CONTAINER, ((ContextOptions)Enum.Parse(typeof(ContextOptions), SystemSettings.Settings.AD_CONTEXT_OPTIONS.Value.ToString())), SystemSettings.Settings.AD_STORE_USERNAME, SystemSettings.Settings.AD_STORE_PASSWORD);
                                if (ActiveDirectoryUtils.ValidateCredentials(pcontext, model.UserName, model.Password))
                                {
                                    if (WebSecurity.Login(model.UserName, _DefaultPassword, persistCookie: model.RememberMe))
                                    {
                                        Logger.Auth($"Успешен вход от {ip} за {model.UserName}. Автентикация през LDAP");
                                        return RedirectToLocal(returnUrl);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            Logger.Auth($"Невалиден опит за вход от {ip} за {model.UserName}");

            // If we got this far, something failed, redisplay form
            ModelState.AddModelError("", ControllerRes.Account.LoginController.LoginErrorMessage);
            return View(model);
        }

        //
        // POST: /Account/LogOff

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            WebSecurity.Logout();
            string ip = Request.Headers["X-Forwarded-For"] ?? Request.UserHostAddress;
            Logger.Auth($"Потребител {User.Identity.Name} се разлогна от КЦ от {ip}");

            return RedirectToAction("Index", "Home");
        }


        [Authorize(Roles = "Administrator")]
        public ActionResult RegisterOperator()
        {
            ViewData.Add("UserRoles", new SelectList(Roles.GetAllRoles().ToList()));
            ViewBag.DistrictID = new SelectList(context.DISTRICTs.Where(i => i.DISTRICT_TYPE.CODE == "DISTRICT"), "ID", "LocalizedName.VALUE", null);
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        [ValidateAntiForgeryToken]
        public ActionResult RegisterOperator(RegisterModel model)
        {
            ModelState.Clear();
            model.AgreeWithTos = true;
            model.UserConsent = true;
            TryUpdateModel(model);

            if (ModelState.IsValid)
            {
                if (model.UserRole == Utils.InfoCenterRoles._District && !model.DistrictID.HasValue)
                {
                    ModelState.AddModelError("", "За роля District е необходимо да се избере район от падащото меню");
                }
                else
                {
                    // Attempt to register the user
                    try
                    {
                        string confirmationToken = WebSecurity.CreateUserAndAccount(model.UserName, model.Password, propertyValues: new { FullName = model.FullName, PIN = "1111", Notification = true, Email = model.Email, IsDomainUser = model.IsDomainUser, DistrictId = model.DistrictID, IsAllowedAddAnswers = model.IsAllowedAddAnswers });
                        Roles.AddUserToRole(model.UserName, model.UserRole);

                        return RedirectToAction("Index", "Account");
                    }
                    catch (MembershipCreateUserException e)
                    {
                        ModelState.AddModelError("", ErrorCodeToString(e.StatusCode));
                    }
                }
            }

            // If we got this far, something failed, redisplay form
            ViewData.Add("UserRoles", new SelectList(Roles.GetAllRoles().ToList()));
            ViewBag.DistrictID = new SelectList(context.DISTRICTs.Where(i => i.DISTRICT_TYPE.CODE == "DISTRICT"), "ID", "LocalizedName.VALUE", null);
            return View(model);
        }

        //
        // GET: /Account/Register

        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        //
        // POST: /Account/Register

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterModel model)
        {
            if (SystemSettings.Settings.HAS_RECAPTCHA)
            {
                RecaptchaVerificationHelper recaptchaHelper = this.GetRecaptchaVerificationHelper(SystemSettings.Settings.RECAPTCHA_PRIVATE_KEY);
                if (String.IsNullOrEmpty(recaptchaHelper.Response))
                {
                    ModelState.AddModelError("", Resources.General.EmptyCaptcha);
                }
                else
                {
                    RecaptchaVerificationResult recaptchaResult = await recaptchaHelper.VerifyRecaptchaResponseTaskAsync();
                    if (recaptchaResult != RecaptchaVerificationResult.Success)
                    {
                        ModelState.AddModelError("", Resources.General.IncorrectCaptcha);
                    }
                }
            }
            else
            {
                this.IsCaptchaValid(Resources.General.IncorrectCaptcha);
            }

            if (ModelState.IsValid)
            {
                // Attempt to register the user
                try
                {
                    UsersContext db = new UsersContext();
                    if (!String.IsNullOrWhiteSpace(model.Email) && db.UserProfiles.Any(i => i.Email.ToUpper() == model.Email.ToUpper()))
                    {
                        // Съществува потребител с този e-mail
                        throw new MembershipCreateUserException(MembershipCreateStatus.DuplicateEmail);
                    }
                    string confirmationToken = WebSecurity.CreateUserAndAccount(model.UserName, model.Password, propertyValues: new { FullName = model.FullName, PIN = "1111", Notification = true, Email = model.Email, Phone = model.Phone, PrivacyPolicyConsent = true, PrivacyPolicyModificationDate = DateTime.Now }, requireConfirmationToken: true);
                    WebSecurity.Login(model.UserName, model.Password);
                    Roles.AddUserToRole(model.UserName, "User");

                    try
                    {
                        dynamic email = new Email("RegEmail");
                        email.To = model.Email;
                        email.UserName = model.UserName;
                        email.ConfirmationToken = confirmationToken;
                        email.Send();
                    }
                    catch { }

                    return RedirectToAction("RegisterStepTwo", "Account");
                }
                catch (MembershipCreateUserException e)
                {
                    ModelState.AddModelError("", ErrorCodeToString(e.StatusCode));
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        public ActionResult DownloadPersonalData()
        {
            if (OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name)))
            {
                using (UsersContext ucontext = new UsersContext())
                {
                    var user = ucontext.UserProfiles.Find(WebSecurity.GetUserId(User.Identity.Name));

                    if (user == null)
                    {
                        return new FileContentResult(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject($"Unable to load user with ID '{user.UserId}'.")), "text/json");
                    }

                    Logger.Info($"User with ID '{user.UserId}' asked for their personal data.");

                    // Only include personal data for download
                    var personalData = new
                    {
                        user.UserId,
                        user.UserName,
                        user.Email,
                        user.Phone
                    };

                    Response.Headers.Add("Content-Disposition", "attachment; filename=PersonalData.json");
                    return new FileContentResult(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(personalData)), "text/json");
                }
            }
            else
            {
                return new FileContentResult(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject($"Unable to load user data")), "text/json");
            }

        }

        //
        // POST: /Account/Disassociate

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Disassociate(string provider, string providerUserId)
        {
            string ownerAccount = OAuthWebSecurity.GetUserName(provider, providerUserId);
            ManageMessageId? message = null;

            // Only disassociate the account if the currently logged in user is the owner
            if (ownerAccount == User.Identity.Name)
            {
                // Use a transaction to prevent the user from deleting their last login credential
                using (var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.Serializable }))
                {
                    bool hasLocalAccount = OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
                    if (hasLocalAccount || OAuthWebSecurity.GetAccountsFromUserName(User.Identity.Name).Count > 1)
                    {
                        OAuthWebSecurity.DeleteAccount(provider, providerUserId);
                        scope.Complete();
                        message = ManageMessageId.RemoveLoginSuccess;
                    }
                }
            }

            return RedirectToAction("Manage", new { Message = message });
        }

        //
        // GET: /Account/Manage

        public ActionResult Manage(ManageMessageId? message)
        {
            if (OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name)))
            {
                using (UsersContext ucontext = new UsersContext())
                {
                    var user = ucontext.UserProfiles.Find(WebSecurity.GetUserId(User.Identity.Name));
                    ViewBag.HasDomainAccount = user.IsDomainUser;
                }
            }
            ViewBag.StatusMessage =
                message == ManageMessageId.ChangePasswordSuccess ? ControllerRes.Account.LoginController.ManageMessageChangePasswordSuccess
                : message == ManageMessageId.SetPasswordSuccess ? ControllerRes.Account.LoginController.ManageMessageSetPasswordSuccess
                : message == ManageMessageId.RemoveLoginSuccess ? ControllerRes.Account.LoginController.ManageMessageRemoveLoginSuccess
                : "";
            ViewBag.HasLocalPassword = OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
            ViewBag.ReturnUrl = Url.Action("Manage");
            return View();
        }

        [HttpPost]
        [Authorize]
        public ActionResult Consent()
        {
            using (Kontrax.InfoCenter.Portal.Models.UsersContext ucontext = new Kontrax.InfoCenter.Portal.Models.UsersContext())
            {
                var user = ucontext.UserProfiles.Find(WebSecurity.GetUserId(User.Identity.Name));
                if (!user.PrivacyPolicyConsent)
                {
                    user.PrivacyPolicyConsent = true;
                    user.PrivacyPolicyModificationDate = DateTime.Now;
                    ucontext.SaveChanges();
                }
            }
            return RedirectToAction("Index", "Home");
        }

        //
        // POST: /Account/Manage

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Manage(LocalPasswordModel model)
        {
            bool hasLocalAccount = OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
            ViewBag.HasLocalPassword = hasLocalAccount;
            ViewBag.ReturnUrl = Url.Action("Manage");
            if (hasLocalAccount)
            {
                if (ModelState.IsValid)
                {
                    // ChangePassword will throw an exception rather than return false in certain failure scenarios.
                    bool changePasswordSucceeded;
                    try
                    {
                        changePasswordSucceeded = WebSecurity.ChangePassword(User.Identity.Name, model.OldPassword, model.NewPassword);
                    }
                    catch (Exception)
                    {
                        changePasswordSucceeded = false;
                    }

                    if (changePasswordSucceeded)
                    {
                        return RedirectToAction("Manage", new { Message = ManageMessageId.ChangePasswordSuccess });
                    }
                    else
                    {
                        ModelState.AddModelError("", ControllerRes.Account.LoginController.ManageErrorMessage);
                    }
                }
            }
            else
            {
                // User does not have a local password so remove any validation errors caused by a missing
                // OldPassword field
                ModelState state = ModelState["OldPassword"];
                if (state != null)
                {
                    state.Errors.Clear();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        WebSecurity.CreateAccount(User.Identity.Name, model.NewPassword);
                        return RedirectToAction("Manage", new { Message = ManageMessageId.SetPasswordSuccess });
                    }
                    catch (Exception)
                    {
                        ModelState.AddModelError("", String.Format(ControllerRes.Account.LoginController.ManageErrorMessage2, User.Identity.Name));
                    }
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // POST: /Account/ExternalLogin

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ExternalLogin(string provider, string returnUrl)
        {
            return new ExternalLoginResult(provider, SystemSettings.Settings.SERVER_URL + Url.Action("ExternalLoginCallback"));
        }

        //
        // GET: /Account/ExternalLoginCallback

        [AllowAnonymous]
        public ActionResult ExternalLoginCallback(string returnUrl, string code, string scope, string state)
        {
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            AuthenticationResult result = new AuthenticationResult(false);
            {
                string provider = "google";
                if (String.IsNullOrEmpty(state))
                {
                    provider = "google";
                }
                else
                {
                    provider = "facebook";
                }
                // Google
                switch (provider)
                {
                    case "google":
                        using (var client = new HttpClient())
                        {
                            string tokenUrl = "https://www.googleapis.com/oauth2/v4/token";
                            var nvc = new List<KeyValuePair<string, string>>();
                            nvc.Add(new KeyValuePair<string, string>("code", code));
                            nvc.Add(new KeyValuePair<string, string>("client_id", SystemSettings.Settings.GOOGLE_ID));
                            nvc.Add(new KeyValuePair<string, string>("client_secret", SystemSettings.Settings.GOOGLE_SECRET));
                            nvc.Add(new KeyValuePair<string, string>("grant_type", "authorization_code"));
                            nvc.Add(new KeyValuePair<string, string>("redirect_uri", SystemSettings.Settings.SERVER_URL + Url.Action("ExternalLoginCallback")));
                            var req = new HttpRequestMessage(HttpMethod.Post, tokenUrl) { Content = new FormUrlEncodedContent(nvc) };
                            var res = client.SendAsync(req).Result;
                            if (res.IsSuccessStatusCode)
                            {
                                GoogleAccessToken serStatus = JsonConvert.DeserializeObject<GoogleAccessToken>(res.Content.ReadAsStringAsync().Result);
                                try
                                {
                                    var urlProfile = "https://www.googleapis.com/oauth2/v1/userinfo?access_token=" + serStatus.access_token;
                                    client.CancelPendingRequests();
                                    HttpResponseMessage output = client.GetAsync(urlProfile).Result;
                                    if (output.IsSuccessStatusCode)
                                    {
                                        string outputData = output.Content.ReadAsStringAsync().Result;
                                        var googleData = JsonConvert.DeserializeObject<UserOutputData>(outputData);
                                        result = new AuthenticationResult(true, "google", googleData.id, googleData.email, new Dictionary<string, string>() { { "name", googleData.name } });
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error(ex);
                                }
                            }
                        }
                        break;
                    case "facebook":

                        //Facebook
                        using (var client = new HttpClient())
                        {
                            string tokenUrl = String.Format("https://graph.facebook.com/oauth/access_token?client_id={0}&redirect_uri={1}&client_secret={2}&code={3}",
                                SystemSettings.Settings.FACEBOOK_ID,
                                SystemSettings.Settings.SERVER_URL + Url.Action("ExternalLoginCallback"),
                                SystemSettings.Settings.FACEBOOK_SECRET,
                                code);

                            var res = client.GetAsync(tokenUrl).Result;
                            if (res.IsSuccessStatusCode)
                            {
                                FacebookAccessToken serStatus = JsonConvert.DeserializeObject<FacebookAccessToken>(res.Content.ReadAsStringAsync().Result);
                                try
                                {
                                    var urlProfile = "https://graph.facebook.com/me?fields=id,name,email&access_token=" + serStatus.access_token;
                                    client.CancelPendingRequests();
                                    HttpResponseMessage output = client.GetAsync(urlProfile).Result;
                                    if (output.IsSuccessStatusCode)
                                    {
                                        string outputData = output.Content.ReadAsStringAsync().Result;
                                        var googleData = JsonConvert.DeserializeObject<UserOutputData>(outputData);
                                        result = new AuthenticationResult(true, "facebook", googleData.id, googleData.email, new Dictionary<string, string>() { { "name", googleData.name } });
                                    }
                                    else
                                    {
                                        Logger.Info(output.Content.ReadAsStringAsync().Result);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error(ex);
                                }
                            }
                        }
                        break;
                }
            }

            // AuthenticationResult result = OAuthWebSecurity.VerifyAuthentication(Url.Action("ExternalLoginCallback", new { ReturnUrl = returnUrl }));
            if (!result.IsSuccessful)
            {
                return RedirectToAction("ExternalLoginFailure");
            }

            if (OAuthWebSecurity.Login(result.Provider, result.ProviderUserId, createPersistentCookie: true))
            {
                string username = OAuthWebSecurity.GetUserName(result.Provider, result.ProviderUserId);
                SetAuthenticationTicket(this.HttpContext, username, true);
                return RedirectToLocal(returnUrl);
            }

            if (User.Identity.IsAuthenticated)
            {
                // If the current user is logged in add the new account
                OAuthWebSecurity.CreateOrUpdateAccount(result.Provider, result.ProviderUserId, User.Identity.Name);
                return RedirectToLocal(returnUrl);
            }
            else
            {
                // User is new, ask for their desired membership name
                string loginData = OAuthWebSecurity.SerializeProviderUserId(result.Provider, result.ProviderUserId);
                ViewBag.ProviderDisplayName = OAuthWebSecurity.GetOAuthClientData(result.Provider).DisplayName;
                ViewBag.ReturnUrl = returnUrl;
                return View("ExternalLoginConfirmation", new RegisterExternalLoginModel
                {
                    UserName = result.UserName,
                    ExternalLoginData = loginData,
                    FullName = result.ExtraData["name"],
                    Email = result.UserName
                });
            }
        }


        /// <summary>
        /// Adds an authentication cookie to the user agent in the next HTTP response.
        /// </summary>
        /// <param name="context">
        /// The context.
        /// </param>
        /// <param name="userName">
        /// The user name.
        /// </param>
        /// <param name="createPersistentCookie">
        /// A value indicating whether the cookie should persist across sessions.
        /// </param>
        public static void SetAuthenticationTicket(HttpContextBase context, string userName, bool createPersistentCookie)
        {
            if (!context.Request.IsSecureConnection && FormsAuthentication.RequireSSL)
            {
                throw new HttpException("ConnectionNotSecure");
            }

            HttpCookie cookie = GetAuthCookie(userName, createPersistentCookie);
            context.Response.Cookies.Add(cookie);
        }

        /// <summary>
		/// Creates an HTTP authentication cookie.
		/// </summary>
		/// <param name="userName">
		/// The user name.
		/// </param>
		/// <param name="createPersistentCookie">
		/// A value indicating whether the cookie should last across sessions.
		/// </param>
		/// <returns>An authentication cookie.</returns>
		private static HttpCookie GetAuthCookie(string userName, bool createPersistentCookie)
        {

            var ticket = new FormsAuthenticationTicket(
                /* version */
                2,
                userName,
                DateTime.Now,
                DateTime.Now.Add(FormsAuthentication.Timeout),
                createPersistentCookie,
                OpenAuthCookieToken,
                FormsAuthentication.FormsCookiePath);

            string encryptedTicket = FormsAuthentication.Encrypt(ticket);
            if (encryptedTicket == null || encryptedTicket.Length < 1)
            {
                throw new HttpException("FailedToEncryptTicket");
            }

            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket)
            {
                HttpOnly = true,
                Path = FormsAuthentication.FormsCookiePath
            };

            // only set Secure if FormsAuthentication requires SSL. 
            // otherwise, leave it to default value
            if (FormsAuthentication.RequireSSL)
            {
                cookie.Secure = true;
            }

            if (FormsAuthentication.CookieDomain != null)
            {
                cookie.Domain = FormsAuthentication.CookieDomain;
            }

            if (ticket.IsPersistent)
            {
                cookie.Expires = ticket.Expiration;
            }

            return cookie;
        }


        //
        // POST: /Account/ExternalLoginConfirmation

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ExternalLoginConfirmation(RegisterExternalLoginModel model, string returnUrl)
        {
            string provider = null;
            string providerUserId = null;

            if (User.Identity.IsAuthenticated || !OAuthWebSecurity.TryDeserializeProviderUserId(model.ExternalLoginData, out provider, out providerUserId))
            {
                return RedirectToAction("Manage");
            }

            if (ModelState.IsValid)
            {
                // Insert a new user into the database
                using (UsersContext db = new UsersContext())
                {
                    UserProfile user = db.UserProfiles.FirstOrDefault(u => u.UserName.ToLower() == model.UserName.ToLower());
                    // Check if user already exists
                    if (user == null)
                    {
                        // Insert name into the profile table
                        UserProfile newUser = db.UserProfiles.Add(new UserProfile { UserName = model.UserName, PIN = "1111", Notification = true, FullName = model.FullName, Phone = model.Phone, Email = model.Email });
                        db.SaveChanges();

                        db.ExternalUsers.Add(new ExternalUserInformation
                        {
                            UserId = newUser.UserId,
                            FullName = model.FullName
                        });
                        db.SaveChanges();

                        OAuthWebSecurity.CreateOrUpdateAccount(provider, providerUserId, model.UserName);
                        Roles.AddUserToRole(model.UserName, "User");
                        OAuthWebSecurity.Login(provider, providerUserId, createPersistentCookie: false);

                        return RedirectToLocal(returnUrl);
                    }
                    else
                    {
                        ModelState.AddModelError("UserName", ControllerRes.Account.LoginController.ExternalLoginConfirmationErrorMessage);
                    }
                }
            }

            ViewBag.ProviderDisplayName = OAuthWebSecurity.GetOAuthClientData(provider).DisplayName;
            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        //
        // GET: /Account/ExternalLoginFailure

        [AllowAnonymous]
        public ActionResult ExternalLoginFailure()
        {
            return View();
        }

        [AllowAnonymous]
        [ChildActionOnly]
        public ActionResult ExternalLoginsList(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return PartialView("_ExternalLoginsListPartial", OAuthWebSecurity.RegisteredClientData);
        }

        [ChildActionOnly]
        public ActionResult RemoveExternalLogins()
        {
            ICollection<OAuthAccount> accounts = OAuthWebSecurity.GetAccountsFromUserName(User.Identity.Name);
            List<ExternalLogin> externalLogins = new List<ExternalLogin>();
            foreach (OAuthAccount account in accounts)
            {
                try
                {
                    AuthenticationClientData clientData = OAuthWebSecurity.GetOAuthClientData(account.Provider);

                    externalLogins.Add(new ExternalLogin
                    {
                        Provider = account.Provider,
                        ProviderDisplayName = clientData.DisplayName,
                        ProviderUserId = account.ProviderUserId,
                    });
                }
                catch
                {
                    // Client has registered authentication, but no Oauth
                }
            }

            ViewBag.ShowRemoveButton = externalLogins.Count > 1 || OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
            return PartialView("_RemoveExternalLoginsPartial", externalLogins);
        }

        [AllowAnonymous]
        public ActionResult RegisterStepTwo()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult RegisterConfirmation(string Id)
        {
            if (WebSecurity.ConfirmAccount(Id))
            {
                return RedirectToAction("ConfirmationSuccess");
            }
            return RedirectToAction("ConfirmationFailure");
        }

        [AllowAnonymous]
        public ActionResult ConfirmationSuccess()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult ConfirmationFailure()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public JsonResult GetAccountInformation(string username)
        {
            PrincipalContext pcontext = new PrincipalContext(ContextType.Domain, SystemSettings.Settings.AD_DOMAIN_NAME, SystemSettings.Settings.AD_CONTAINER, ((ContextOptions)Enum.Parse(typeof(ContextOptions), SystemSettings.Settings.AD_CONTEXT_OPTIONS.ToString())), SystemSettings.Settings.AD_STORE_USERNAME, SystemSettings.Settings.AD_STORE_PASSWORD);
            UserPrincipal principal = ActiveDirectoryUtils.GetCredentials(pcontext, username);

            var data = new { ID = principal.Sid.ToString(), Username = principal.SamAccountName, FullName = principal.DisplayName, Email = principal.EmailAddress, DefaultPassword = _DefaultPassword };

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [Authorize(Roles = "Administrator")]
        public ActionResult Edit(int id)
        {
            using (UsersContext ucontext = new UsersContext())
            {
                var user = ucontext.UserProfiles.Find(id);
                var roles = Roles.GetRolesForUser(user.UserName);
                ViewData.Add("AccountRoles", new MultiSelectList(Roles.GetAllRoles().ToList(), roles));
                ViewBag.Districts = new SelectList(context.DISTRICTs.Where(i => i.DISTRICT_TYPE.CODE == "DISTRICT"), "ID", "LocalizedName.VALUE", user.DistrictId);
                return View(user);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public ActionResult Edit(UserProfile model, string[] AccountRoles)
        {
            if (ModelState.IsValid)
            {
                using (UsersContext ucontext = new UsersContext())
                {
                    var user = ucontext.UserProfiles.Find(model.UserId);
                    user.Email = model.Email;
                    user.PIN = model.PIN;
                    user.Phone = model.Phone;
                    user.Notification = model.Notification;
                    user.IsDomainUser = model.IsDomainUser;
                    user.IsDisabled = model.IsDisabled;
                    user.FullName = model.FullName;
                    user.DistrictId = model.DistrictId;
                    user.IsAllowedAddAnswers = model.IsAllowedAddAnswers;

                    ucontext.SaveChanges();
                    foreach (var role in Roles.GetRolesForUser(user.UserName))
                    {
                        Roles.RemoveUserFromRole(user.UserName, role);
                    }
                    foreach (var role in AccountRoles)
                    {
                        Roles.AddUserToRole(user.UserName, role);
                    }
                    return RedirectToAction("Index", "Account");
                }
            }

            // If we got this far, something failed, redisplay form
            ViewBag.DistrictID = new SelectList(context.DISTRICTs.Where(i => i.DISTRICT_TYPE.CODE == "DISTRICT"), "ID", "LocalizedName.VALUE", null);
            return View(model);
        }

        [Authorize(Roles = "Administrator")]
        public ActionResult Details(int id)
        {
            using (UsersContext ucontext = new UsersContext())
            {
                var user = ucontext.UserProfiles.Find(id);
                ICollection<OAuthAccount> accounts = OAuthWebSecurity.GetAccountsFromUserName(user.UserName);
                List<ExternalLogin> externalLogins = new List<ExternalLogin>();
                foreach (OAuthAccount account in accounts)
                {
                    try
                    {
                        AuthenticationClientData clientData = OAuthWebSecurity.GetOAuthClientData(account.Provider);

                        externalLogins.Add(new ExternalLogin
                        {
                            Provider = account.Provider,
                            ProviderDisplayName = clientData.DisplayName,
                            ProviderUserId = account.ProviderUserId,
                        });
                    }
                    catch
                    {
                        // Client has registered authentication, but no Oauth
                    }
                }
                return View(new UserViewModel() { User = user, ExternalLogins = externalLogins });
            }
        }

        [AllowAnonymous]
        public ActionResult ResetPassword()
        {
            ResetAccountModel model = new ResetAccountModel();
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ResetPassword(ResetAccountModel model)
        {
            //check user existance
            var user = Membership.GetUser(model.UserName);
            if (user == null)
            {
                TempData["Message"] = "User Not exist.";
            }
            else
            {
                try
                {
                    //generate password token
                    var confirmationToken = WebSecurity.GeneratePasswordResetToken(model.UserName);
                    //get user emailid
                    UsersContext db = new UsersContext();
                    var emailAddress = (from i in db.UserProfiles
                                        where i.UserName == model.UserName
                                        select i.Email).FirstOrDefault();

                    dynamic email = new Email("ResetPasswordEmail");
                    email.To = emailAddress;
                    email.UserName = model.UserName;
                    email.ConfirmationToken = confirmationToken;
                    email.Send();

                    TempData["Message"] = "Mail Sent.";
                    return RedirectToAction("ResetPasswordStepTwo");
                }
                catch (InvalidOperationException)
                {
                    ModelState.AddModelError("", ControllerRes.Account.LoginController.UserNotFoundOrNotActive);
                    return View(model);
                }
                catch (System.Net.Mail.SmtpException ex)
                {
                    ModelState.AddModelError("", ControllerRes.Account.LoginController.EmailFailure);
                    return View(model);
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", ControllerRes.Account.LoginController.GeneralError);
                    return View(model);
                }
            }

            return RedirectToAction("InvalidUserName", new { username = model.UserName });
        }

        [AllowAnonymous]
        public ActionResult InvalidUserName(string username)
        {
            var model = new InvalidUserModel()
            {
                UserName = username
            };
            return View(model);
        }

        [AllowAnonymous]
        [HttpPost]
        public ActionResult ResetPasswordConfirmation(ResetPasswordConfirmModel model)
        {
            if (WebSecurity.ResetPassword(model.Token, model.NewPassword))
            {
                return RedirectToAction("PasswordResetSuccess");
            }
            return RedirectToAction("PasswordResetFailure");
        }

        [AllowAnonymous]
        public ActionResult ResetPasswordStepTwo()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult PasswordResetSuccess()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult PasswordResetFailure()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult ResetPasswordConfirmation(string Id)
        {
            ResetPasswordConfirmModel model = new ResetPasswordConfirmModel() { Token = Id };
            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            context.Dispose();
            base.Dispose(disposing);
        }

        #region Helpers
        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        public enum ManageMessageId
        {
            ChangePasswordSuccess,
            SetPasswordSuccess,
            RemoveLoginSuccess,
        }

        internal class ExternalLoginResult : ActionResult
        {
            public ExternalLoginResult(string provider, string returnUrl)
            {
                Provider = provider;
                ReturnUrl = returnUrl;
            }

            public string Provider { get; private set; }
            public string ReturnUrl { get; private set; }

            public override void ExecuteResult(ControllerContext context)
            {
                switch (Provider)
                {
                    case "google":
                        string googleAuthUrl = String.Format("https://accounts.google.com/o/oauth2/auth?response_type=code&redirect_uri={0}&scope=https://www.googleapis.com/auth/userinfo.email%20https://www.googleapis.com/auth/userinfo.profile&client_id={1}", ReturnUrl, "452634318138-8gveid28reav8ecpk2f5pdtmvsvefp42.apps.googleusercontent.com");
                        context.HttpContext.Response.Redirect(googleAuthUrl, true);
                        break;
                    case "facebook":
                        string facebookAuthUrl = "https://www.facebook.com/v3.2/dialog/oauth?client_id=" + SystemSettings.Settings.FACEBOOK_ID + "&redirect_uri=" + ReturnUrl + "&scope=email&state={provider=\"facebook\"}";
                        context.HttpContext.Response.Redirect(facebookAuthUrl, true);
                        break;
                    default:
                        OAuthWebSecurity.RequestAuthentication(Provider, ReturnUrl);
                        break;
                }

            }
        }

        private static string ErrorCodeToString(MembershipCreateStatus createStatus)
        {
            // See http://go.microsoft.com/fwlink/?LinkID=177550 for
            // a full list of status codes.
            switch (createStatus)
            {
                case MembershipCreateStatus.DuplicateUserName:
                    return ControllerRes.Account.LoginController.ErrorDuplicateUserName;
                    //return "User name already exists. Please enter a different user name.";

                case MembershipCreateStatus.DuplicateEmail:
                    return ControllerRes.Account.LoginController.ErrorDuplicateEmail;
                    //return "A user name for that e-mail address already exists. Please enter a different e-mail address.";

                case MembershipCreateStatus.InvalidPassword:
                    return ControllerRes.Account.LoginController.ErrorInvalidPassword;
                    //  2wreturn "The password provided is invalid. Please enter a valid password value.";

                case MembershipCreateStatus.InvalidEmail:
                    return ControllerRes.Account.LoginController.ErrorInvalidEmail;
                    //return "The e-mail address provided is invalid. Please check the value and try again.";

                case MembershipCreateStatus.InvalidAnswer:
                    return ControllerRes.Account.LoginController.ErrorInvalidAnswer;
                    //return "The password retrieval answer provided is invalid. Please check the value and try again.";

                case MembershipCreateStatus.InvalidQuestion:
                    return ControllerRes.Account.LoginController.ErrorInvalidQuestion;
                    //return "The password retrieval question provided is invalid. Please check the value and try again.";

                case MembershipCreateStatus.InvalidUserName:
                    return ControllerRes.Account.LoginController.ErrorInvalidUserName;
                    //return "The user name provided is invalid. Please check the value and try again.";

                case MembershipCreateStatus.ProviderError:
                    return ControllerRes.Account.LoginController.ErrorProviderError;
                    //return "The authentication provider returned an error. Please verify your entry and try again. If the problem persists, please contact your system administrator.";

                case MembershipCreateStatus.UserRejected:
                    return ControllerRes.Account.LoginController.ErrorUserRejected;
                    //return "The user creation request has been canceled. Please verify your entry and try again. If the problem persists, please contact your system administrator.";

                default:
                    return ControllerRes.Account.LoginController.ErrorUnknown;
                    //return "An unknown error occurred. Please verify your entry and try again. If the problem persists, please contact your system administrator.";
            }
        }

        #endregion
    }
}
