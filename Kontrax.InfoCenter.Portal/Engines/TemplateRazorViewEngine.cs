using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Kontrax.InfoCenter.Portal.Engines
{
    public class TemplateRazorViewEngine : RazorViewEngine
    {
        private string _tenant;

        public TemplateRazorViewEngine(string tenant) : base()
        {
            this._tenant = tenant;

            AreaViewLocationFormats = new[] {
            "~/Areas/{2}/Views/{1}/{0}.%1.cshtml",
            "~/Areas/{2}/Views/{1}/{0}.cshtml",
            "~/Areas/{2}/Views/Shared/{0}.%1.cshtml",
            "~/Areas/{2}/Views/Shared/{0}.cshtml",
        };

            AreaMasterLocationFormats = new[] {
            "~/Areas/{2}/Views/{1}/{0}.%1.cshtml",
            "~/Areas/{2}/Views/{1}/{0}.cshtml",
            "~/Areas/{2}/Views/Shared/{0}.%1.cshtml",
            "~/Areas/{2}/Views/Shared/{0}.cshtml",
        };

            AreaPartialViewLocationFormats = new[] {
            "~/Areas/{2}/Views/{1}/{0}.%1.cshtml",
            "~/Areas/{2}/Views/{1}/{0}.cshtml",
            "~/Areas/{2}/Views/Shared/{0}.%1.cshtml",
            "~/Areas/{2}/Views/Shared/{0}.cshtml",
        };

            ViewLocationFormats = new[] {
            "~/Views/{1}/{0}.%1.cshtml",
            "~/Views/{1}/{0}.cshtml",
            "~/Views/Shared/{0}.%1.cshtml",
            "~/Views/Shared/{0}.cshtml",
        };

            MasterLocationFormats = new[] {
            "~/Views/{1}/{0}.%1.cshtml",
            "~/Views/{1}/{0}.cshtml",
            "~/Views/Shared/{0}.%1.cshtml",
            "~/Views/Shared/{0}.cshtml",
        };

            PartialViewLocationFormats = new[] {
            "~/Views/{1}/{0}.%1.cshtml",
            "~/Views/{1}/{0}.cshtml",
            "~/Views/Shared/{0}.%1.cshtml",
            "~/Views/Shared/{0}.cshtml",
        };

    }

    protected override IView CreateView(ControllerContext controllerContext, string viewPath, string masterPath)
        {
            return base.CreateView(controllerContext, viewPath.Replace("%1", _tenant), masterPath);
        }

        protected override IView CreatePartialView(ControllerContext controllerContext, string partialPath)
        {
            return base.CreatePartialView(controllerContext, partialPath.Replace("%1", _tenant));
        }

        protected override bool FileExists(ControllerContext controllerContext, string virtualPath)
        {
            return base.FileExists(controllerContext, virtualPath.Replace("%1", _tenant));
        }
    }
}