using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Kontrax.InfoCenter.DAL;
using System.Web.Caching;
using System.IO;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using Kontrax.InfoCenter.Portal.Adapters;
using Newtonsoft.Json.Serialization;
using System.Data.Entity.SqlServer;
using Microsoft.SqlServer.Types;
using Kontrax.InfoCenter.Portal.Engines;

namespace Kontrax.InfoCenter.Portal
{
    // Note: For instructions on enabling IIS6 or IIS7 classic mode, 
    // visit http://go.microsoft.com/?LinkId=9394801

    public class InfoCenterApplication : System.Web.HttpApplication
    {
        public static AssignedObjects OperatorSignals = new AssignedObjects("AssignedSignals");
        public static AssignedObjects OperatorInfoRequests = new AssignedObjects("AssignedInfoRequests");
        public static AssignedObjects OperatorPetitions = new AssignedObjects("AssignedPetitions");
        public static AssignedObjects OperatorVaccinations = new AssignedObjects("OperatorVaccinations");
        public static string AssemblyDate = File.GetLastWriteTime(Assembly.GetExecutingAssembly().Location).ToShortDateString();
        public static string AssemblyVersion = Assembly.GetAssembly(typeof(Kontrax.InfoCenter.Portal.InfoCenterApplication)).GetName().Version.ToString();

        protected void Application_Start()
        {
            SqlServerTypes.Utilities.LoadNativeAssemblies(Server.MapPath("~/bin"));
            // Регистриране само на Razor View Engine
            ViewEngines.Engines.Clear();
            ViewEngines.Engines.Add(new TemplateRazorViewEngine(System.Configuration.ConfigurationManager.AppSettings["Tenant"]));

            // Не показва MVC версията в header-ите
            MvcHandler.DisableMvcResponseHeader = true;

            InitLocalizedErrorMessages();

            AreaRegistration.RegisterAllAreas();
            
            WebApiConfig.Register(GlobalConfiguration.Configuration);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            FilterConfig.RegisterWebApiFilters(GlobalConfiguration.Configuration.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            AuthConfig.RegisterAuth();

            // camelCase in WebApi
            HttpConfiguration config = GlobalConfiguration.Configuration;
            config.Formatters.JsonFormatter.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            config.Formatters.JsonFormatter.UseDataContractJsonSerializer = false;

            // подробна информация в грешките от Web Api
            GlobalConfiguration.Configuration.IncludeErrorDetailPolicy = IncludeErrorDetailPolicy.Always;

            // Добавяне на custom event Auth
            log4net.Core.Level authLevel = new log4net.Core.Level(50000, "Auth");
            log4net.LogManager.GetRepository().LevelMap.Add(authLevel);
            log4net.Config.XmlConfigurator.Configure();

            using (var context = new InfoCenterEntities())
            {
                SystemSettings.Settings = context.SETTINGS.Single();

                States.Status.New = context.STATUS.Where(i => i.CODE == "New").Single().ID;
                States.Status.InProgress = context.STATUS.Where(i => i.CODE == "InProgress").Single().ID;
                States.Status.Rejected = context.STATUS.Where(i => i.CODE == "Rejected").Single().ID;
                States.Status.AwaitingResponse = context.STATUS.Where(i => i.CODE == "AwaitingResponse").Single().ID;
                States.Status.Resolved = context.STATUS.Where(i => i.CODE == "Resolved").Single().ID;
                States.Status.Closed = context.STATUS.Where(i => i.CODE == "Closed").Single().ID;

                States.AnswerStatus.New = context.ANSWER_STATUS.Where(i => i.CODE == "New").Single().ID;
                States.AnswerStatus.Аpproved = context.ANSWER_STATUS.Where(i => i.CODE == "Аpproved").Single().ID;
                States.AnswerStatus.Rejected = context.ANSWER_STATUS.Where(i => i.CODE == "Rejected").Single().ID;

                States.PetitionStatus.New = context.PETITION_STATUS.Where(i => i.CODE == "New").Single().ID;
                States.PetitionStatus.InProgress = context.PETITION_STATUS.Where(i => i.CODE == "InProgress").Single().ID;
                States.PetitionStatus.Rejected = context.PETITION_STATUS.Where(i => i.CODE == "Rejected").Single().ID;
                States.PetitionStatus.AwaitingResponse = context.PETITION_STATUS.Where(i => i.CODE == "AwaitingResponse").Single().ID;
                States.PetitionStatus.Resolved = context.PETITION_STATUS.Where(i => i.CODE == "Resolved").Single().ID;
                States.PetitionStatus.Closed = context.PETITION_STATUS.Where(i => i.CODE == "Closed").Single().ID;
            }

            SqlProviderServices.SqlServerTypesAssemblyName = typeof(SqlGeography).Assembly.FullName;
        }



        /// <summary>
        /// Локализирани съобщения за грешки при unobtrusive валидацията
        /// </summary>
        private void InitLocalizedErrorMessages()
        {
            ClientDataTypeModelValidatorProvider.ResourceClassKey = "General";
            DefaultModelBinder.ResourceClassKey = "General";
            DataAnnotationsModelValidatorProvider.RegisterAdapter(typeof(RequiredAttribute), typeof(LocalizedRequiredAttributeAdapter));
            DataAnnotationsModelValidatorProvider.RegisterAdapter(typeof(StringLengthAttribute), typeof(LocalizedStringLengthAttributeAdapter));
            DataAnnotationsModelValidatorProvider.RegisterAdapter(typeof(RangeAttribute), typeof(LocalizedRangeAttributeAdapter));
        }

    }
}