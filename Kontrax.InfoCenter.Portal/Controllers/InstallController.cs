using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Models;
using Kontrax.InfoCenter.Portal.Utils;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using WebMatrix.WebData;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class InstallController : Controller
    {
        //
        // GET: /Install/

        public ActionResult Index()
        {
            try
            {
                using (var context = new InfoCenterEntities())
                {
                    SystemSettings.Settings = context.SETTINGS.Single();
                    return RedirectToAction("Index", "Home");
                }
            }
            catch
            {
            }
            return View();
        }

        [HttpPost]
        public ActionResult Index(InstallModel model)
        {
            if (ModelState.IsValid)
            {
                // Изпълняване на sql скриптове
                var defaultConnection = System.Configuration.ConfigurationManager.ConnectionStrings["defaultConnection"].ConnectionString;
                var InfoCenterEntities = System.Configuration.ConfigurationManager.ConnectionStrings["InfoCenterEntities"].ConnectionString;
                var elmah_sqlserver = System.Configuration.ConfigurationManager.ConnectionStrings["elmah-sqlserver"].ConnectionString;
                var script = System.IO.File.ReadAllText(Server.MapPath("~/DB/script.sql"));
                var scripts = script.Split(new string[] { "\nGO" }, StringSplitOptions.RemoveEmptyEntries);

                using (SqlConnection conn = new SqlConnection(defaultConnection))
                {
                    conn.Open();
                    foreach (var single_script in scripts)
                    {
                        SqlCommand cmd = new SqlCommand(single_script, conn);
                        cmd.ExecuteNonQuery();
                    }
                }

                WebSecurity.CreateUserAndAccount(model.AdministratorName, model.Password);
                Roles.AddUserToRole(model.AdministratorName, InfoCenterRoles.Administrator);

                using (var context = new InfoCenterEntities())
                {
                    SystemSettings.Settings = context.SETTINGS.Single();
                }
                HttpRuntime.UnloadAppDomain();
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return View();
            }
        }

    }
}
