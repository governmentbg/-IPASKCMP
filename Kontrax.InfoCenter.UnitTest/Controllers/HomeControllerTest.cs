using System;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Kontrax.InfoCenter.Portal.Controllers;

namespace Kontrax.InfoCenter.UnitTest.Controllers
{
    [TestClass]
    public class HomeControllerTest
    {
        [TestMethod]
        [TestCategory("Home Controller")]
        public void Index()
        {
            HomeController controller = new HomeController();
            var result = controller.Index() as ViewResult;
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("Home Controller")]
        public void About()
        {
            HomeController controller = new HomeController();
            var result = controller.About() as ViewResult;
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("Home Controller")]
        public void Contact()
        {
            HomeController controller = new HomeController();
            var result = controller.Contact() as ViewResult;
            Assert.IsNotNull(result);
        }


    }
}
