using Kontrax.InfoCenter.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using log4net;
using Kontrax.InfoCenter.Portal.Security;
using Kontrax.InfoCenter.Portal.Utils;
using System.IO;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class BaseController : Controller
    {
        protected InfoCenterEntities context = new InfoCenterEntities();

        protected ILog Logger
        {
            get { return LogManager.GetLogger(GetType()); }
        }

        protected override void Dispose(bool disposing)
        {
            context.Dispose();
            base.Dispose(disposing);
        }

        protected string RenderViewToString(ControllerContext context, string viewPath, object model = null, bool partial = false)
        {
            // first find the ViewEngine for this view
            ViewEngineResult viewEngineResult = null;
            if (partial)
                viewEngineResult = ViewEngines.Engines.FindPartialView(context, viewPath);
            else
                viewEngineResult = ViewEngines.Engines.FindView(context, viewPath, null);

            if (viewEngineResult == null)
                throw new FileNotFoundException("View cannot be found.");

            // get the view and attach the model to view data
            var view = viewEngineResult.View;
            context.Controller.ViewData.Model = model;

            string result = null;

            using (var sw = new StringWriter())
            {
                var ctx = new ViewContext(context, view, context.Controller.ViewData, context.Controller.TempData, sw);
                view.Render(ctx, sw);
                result = sw.ToString();
            }

            return result;
        }

        #region Alerts

        /// <summary>
        /// Предефиниран метод за добавяне на съобщение за успех
        /// </summary>
        /// <param name="message">Съобщение</param>
        /// <param name="isDismissable">Премахваемо</param>
        protected void Success(string message, bool isDismissable = false)
        {
            AlertUtil.AddAlert(TempData, AlertUtil.Success, message, isDismissable);
        }

        /// <summary>
        /// Предефиниран метод за добавяне на съобщение за информация
        /// </summary>
        /// <param name="message">Съобщение</param>
        /// <param name="isDismissable">Премахваемо</param>
        protected void Information(string message, bool isDismissable = false)
        {
            AlertUtil.AddAlert(TempData, AlertUtil.Information, message, isDismissable);
        }

        /// <summary>
        /// Предефиниран метод за добавяне на съобщение за предупреждение
        /// </summary>
        /// <param name="message">Съобщение</param>
        /// <param name="isDismissable">Премахваемо</param>
        protected void Warning(string message, bool isDismissable = false)
        {
            AlertUtil.AddAlert(TempData, AlertUtil.Warning, message, isDismissable);
        }

        /// <summary>
        /// Предефиниран метод за добавяне на съобщение за опасност
        /// </summary>
        /// <param name="message">Съобщение</param>
        /// <param name="isDismissable">Премахваемо</param>
        protected void Danger(string message, bool isDismissable = false)
        {
            AlertUtil.AddAlert(TempData, AlertUtil.Danger, message, isDismissable);
        }

        #endregion


    }
}
