using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Kontrax.InfoCenter.Portal.Controllers;
using System.Web.Mvc;
using System.Security.Principal;
using System.Threading;
using Moq;
using System.Linq;
using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Security;

namespace Kontrax.InfoCenter.UnitTest.Controllers
{
    [TestClass]
    public class SignalControllerTest
    {
        SignalController CreateSignalControllerAs(string UserName)
        {
            var mock = new Mock<ControllerContext>();
            mock.SetupGet(p => p.HttpContext.User.Identity.Name).Returns(UserName);
            mock.SetupGet(p => p.HttpContext.User.Identity.IsAuthenticated).Returns(true);
            mock.SetupGet(p => p.HttpContext.Request.IsAuthenticated).Returns(true);

            var controller = new SignalController();
            controller.ControllerContext = mock.Object;

            return controller;
        }
        
        [TestMethod]
        [TestCategory("Signal Controller")]
        public void Create()
        {
            var controller = CreateSignalControllerAs("operator");
            var result = controller.Create() as ViewResult;
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [TestCategory("Signal Controller")]
        public void Details()
        {
            var context = new InfoCenterEntities();
            var signal = context.SIGNALs.FirstOrDefault();

            var controller = CreateSignalControllerAs("operator");
            var result = controller.Details(signal.ID) as ViewResult;
            Assert.IsNotNull(result);
        }
    }
}
