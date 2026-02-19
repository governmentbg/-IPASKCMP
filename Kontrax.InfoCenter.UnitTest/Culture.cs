using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Kontrax.InfoCenter.Portal.Utils;

namespace Kontrax.InfoCenter.UnitTest
{
    [TestClass]
    public class Culture
    {
        [TestMethod]
        public void ChangePath()
        {
            var retUrl = CultureUtils.ChangePath(global::InfoCenter.Culture.en, "/bg", "/");
            Assert.AreEqual("/en", retUrl);

            retUrl = CultureUtils.ChangePath(global::InfoCenter.Culture.bg, "/bg", "/");
            Assert.AreEqual("/bg", retUrl);

            retUrl = CultureUtils.ChangePath(global::InfoCenter.Culture.en, "/bg/Signal/Create", "/");
            Assert.AreEqual("/en/Signal/Create", retUrl);

            retUrl = CultureUtils.ChangePath(global::InfoCenter.Culture.en, "/InfoCenter/bg/Signal/Create", "/InfoCenter");
            Assert.AreEqual("/InfoCenter/en/Signal/Create", retUrl);

            retUrl = CultureUtils.ChangePath(global::InfoCenter.Culture.en, "/InfoCenter", "/InfoCenter/");
            Assert.AreEqual("/InfoCenter/en", retUrl);

            retUrl = CultureUtils.ChangePath(global::InfoCenter.Culture.en, "/", "/");
            Assert.AreEqual("/en", retUrl);

            retUrl = CultureUtils.ChangePath(global::InfoCenter.Culture.en, "/", "/InfoCenter");
            Assert.AreEqual("/InfoCenter/en", retUrl);            

        }
    }
}
