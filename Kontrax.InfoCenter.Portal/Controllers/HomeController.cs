using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Models;
using Kontrax.InfoCenter.Portal.Utils;
using System;
using System.Collections.Generic;
using System.Data.Entity.Spatial;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class HomeController : BaseController
    {
        public ActionResult Index()
        {
            //FCMUtils.SendFCMNotification(Server.MapPath("~/contactcenterfcm.json"));
            ViewBag.Message = ViewRes.Home.Index.InfoCenter;
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your app description page.";

            return View();
        }

        public ActionResult Contact()
        {
            string currentLang = Thread.CurrentThread
                                          .CurrentCulture.TwoLetterISOLanguageName;
            if (currentLang.Equals("en"))
                return View("Contact_en");
            else
                return View("Contact");
        }

        public ActionResult HowToSubmitSignal()
        {
            string currentLang = Thread.CurrentThread
                                          .CurrentCulture.TwoLetterISOLanguageName;
            if (currentLang.Equals("en"))
                return View("HowToSubmitSignal_en");
            else
                return View("HowToSubmitSignal");
        }

        public ActionResult InformationRights()
        {
            string currentLang = Thread.CurrentThread
                                          .CurrentCulture.TwoLetterISOLanguageName;
            return View();
        }

        public ActionResult HowToSubmitInfoRequest()
        {
            string currentLang = Thread.CurrentThread
                                          .CurrentCulture.TwoLetterISOLanguageName;
            if (currentLang.Equals("en"))
                return View("HowToSubmitInfoRequest_en");
            else
                return View("HowToSubmitInfoRequest");
        }

        public ActionResult HowToSubmitPetition()
        {
            string currentLang = Thread.CurrentThread
                                          .CurrentCulture.TwoLetterISOLanguageName;
            if (currentLang.Equals("en"))
                return View("HowToSubmitPetition_en");
            else
                return View("HowToSubmitPetition");
        }

        public ActionResult HowToUseCC()
        {
            string currentLang = Thread.CurrentThread
                                          .CurrentCulture.TwoLetterISOLanguageName;
            if (currentLang.Equals("en"))
                return View("HowToUseCC_en");
            else
                return View("HowToUseCC");
        }

        [ChildActionOnly]
        public ActionResult HowTo()
        {
            return View();
        }

        public ActionResult TermsOfUse()
        {
            string currentLang = Thread.CurrentThread
                                          .CurrentCulture.TwoLetterISOLanguageName;
            if (currentLang.Equals("en"))
                return View("TermsOfUse_en");
            else
                return View("TermsOfUse");
        }

        public ActionResult PrivacyPolicy()
        {
            string currentLang = Thread.CurrentThread
                                          .CurrentCulture.TwoLetterISOLanguageName;
            if(currentLang.Equals("en"))
                return View("PrivacyPolicy_en");
            else
                return View("PrivacyPolicy");
        }

        [ChildActionOnly]
        public PartialViewResult AlertsPartial()
        {
            List<AlertModel> model = AlertUtil.GetAlerts(TempData);
            return PartialView(model);
        }


        [Authorize(Roles="Administrator")]
        public ActionResult CreateTestData()
        {
            string[] ShortDescriptions = new string[]{
                "Дупка на пътя",
                "Бездомни кучета",
                "Неправилно паркирали коли",
                "Теч на вода",
                "Паднали клони",
                "Неработещ светофар"
            };

            string[] Addresses = new string[]{
                "ул.Тинтява 13, ж.к. Изток",
                "бул. Г.М.Димитров 105",
                "ж.к. Люлин-9, бл. 901",
                "ж.к. Младост 3, бл.401",
                "ж.к. Гоце Делчев,  бл. 205"
            };

            string[] Users = new string[]{
                "Иван Стефанов",
                "Георги Велинов",
                "Стефан Данаилов",
                "Инспектор Стрезов",
                "Проф. Вучков",
                "Христо Стоичков"
            };
            using (var context = new InfoCenterEntities())
            {
                DateTime startDate = DateTime.Now.AddYears(-2);
                var categories = context.CATEGORies.Select(i => i.ID).ToArray();
                var districts = context.DISTRICTs.Select(i => i.ID).ToArray();
                var severities = context.SEVERITies.Select(i => i.ID).ToArray();
                var statuses = context.STATUS.Select(i => i.ID).ToArray();

                var RandomCounter = new Random((int)DateTime.Now.Ticks);

                for (int i = 0; i <500; i++)
                {
                    SIGNAL signal = new SIGNAL();
                    signal.NAME = ShortDescriptions[RandomCounter.Next(ShortDescriptions.Count())];
                    signal.DESCRIPTION = ShortDescriptions[RandomCounter.Next(ShortDescriptions.Count())];
                    signal.CATEGORY_ID = categories[RandomCounter.Next(categories.Count())];
                    var scripts = context.SCRIPTs.Where(o => o.CATEGORY_ID == signal.CATEGORY_ID).Select(о => о.ID).ToArray();
                    signal.SCRIPT_ID = scripts[RandomCounter.Next(scripts.Count())];
                    signal.TIMESTAMP = startDate.AddDays(RandomCounter.Next(365));
                    signal.ADDRESS = Addresses[RandomCounter.Next(Addresses.Count())];
                    signal.SUBMITTER.NAME = Users[RandomCounter.Next(Users.Count())];
                    double longtitude = 23.2 + RandomCounter.NextDouble()/3;
                    double lattitude = 42.6 + RandomCounter.NextDouble() / 3;
                    signal.LOCATION = DbGeography.FromText(String.Format("POINT({0} {1})", longtitude, lattitude), 4326);
                    signal.DISTRICT_ID = districts[RandomCounter.Next(districts.Count())];
                    signal.FREQUENCY_ID = severities[RandomCounter.Next(severities.Count())];
                    signal.RELIABILITY_ID = severities[RandomCounter.Next(severities.Count())];
                    signal.CRITICAL_ID = severities[RandomCounter.Next(severities.Count())];
                    signal.STATUS_ID = statuses[RandomCounter.Next(statuses.Count())];

                    context.SIGNALs.Add(signal);
                    context.SaveChanges();

                }
            };
            return View();
        }

    }
}
