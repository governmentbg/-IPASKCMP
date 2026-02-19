using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Threading;
using WebMatrix.WebData;
using Kontrax.InfoCenter.Portal.Models;
using System.Web.Security;
using Kontrax.InfoCenter.Portal.Utils;
using System.Web.Http.Filters;
using System.Web.Http.Controllers;

namespace Kontrax.InfoCenter.Portal.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class InitializeWebApiSimpleMembershipAttribute : ActionFilterAttribute
    {
        private static SimpleMembershipInitializer _initializer;
        private static object _initializerLock = new object();
        private static bool _isInitialized;

        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            // Ensure ASP.NET Simple Membership is initialized only once per app start
            LazyInitializer.EnsureInitialized(ref _initializer, ref _isInitialized, ref _initializerLock);
        }

        private class SimpleMembershipInitializer
        {
            public SimpleMembershipInitializer()
            {
                Database.SetInitializer<UsersContext>(null);

                try
                {
                    using (var context = new UsersContext())
                    {
                        if (!context.Database.Exists())
                        {
                            // Create the SimpleMembership database without Entity Framework migration schema
                            ((IObjectContextAdapter)context).ObjectContext.CreateDatabase();
                        }
                    }
                    if (!WebSecurity.Initialized)
                    {
                        WebSecurity.InitializeDatabaseConnection("DefaultConnection", "UserProfile", "UserId", "UserName", autoCreateTables: true);
                    }
                    CreateRoles();
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("The ASP.NET Simple Membership database could not be initialized. For more information, please see http://go.microsoft.com/fwlink/?LinkId=256588", ex);
                }
            }

            private void CreateRoles()
            {
                if (!Roles.RoleExists(InfoCenterRoles.Administrator))
                {
                    Roles.CreateRole(InfoCenterRoles.Administrator);
                }

                if (!Roles.RoleExists(InfoCenterRoles.SuperUser))
                {
                    Roles.CreateRole(InfoCenterRoles.SuperUser);
                }

                if (!Roles.RoleExists(InfoCenterRoles.Operator))
                {
                    Roles.CreateRole(InfoCenterRoles.Operator);
                }

                if (!Roles.RoleExists(InfoCenterRoles.User))
                {
                    Roles.CreateRole(InfoCenterRoles.User);
                }

                if (Membership.GetUser(InfoCenterRoles.Administrator) == null)
                {
                    WebSecurity.CreateUserAndAccount("Administrator", "inf0center");
                    Roles.AddUserToRole("Administrator", InfoCenterRoles.Administrator);
                }
            }
        }
    }
}
