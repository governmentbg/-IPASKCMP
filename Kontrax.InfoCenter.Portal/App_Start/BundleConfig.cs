using System.Web;
using System.Web.Optimization;

namespace Kontrax.InfoCenter.Portal
{
    public class BundleConfig
    {
        // For more information on Bundling, visit http://go.microsoft.com/fwlink/?LinkId=254725
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js",
                        "~/Scripts/jquery-migrate-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryui").Include(
                        "~/Scripts/jquery-ui-{version}.js",
                        "~/Scripts/jquery.ui.datepicker-bg.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.unobtrusive*",
                        "~/Scripts/jquery.validate*"));

            bundles.Add(new ScriptBundle("~/bundles/knockout").Include(
                        "~/Scripts/knockout-{version}.js",
                        "~/Scripts/knockout-jqueryui.min.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqgrid").Include(
                        "~/Scripts/jqgrid/jquery.jqGrid.src.js",
                        "~/Scripts/jqgrid/i18n/grid.locale-bg.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqplot").Include(
                        "~/Scripts/jqplot/jquery.jqplot.js",
                        "~/Scripts/jqplot/plugins/jqplot.barRenderer.js",
                        "~/Scripts/jqplot/plugins/jqplot.categoryAxisRenderer.js",
                        "~/Scripts/jqplot/plugins/jqplot.pointLabels.js",
                        "~/Scripts/jqplot/plugins/jqplot.dateAxisRenderer.js",
                        "~/Scripts/jqplot/plugins/jqplot.canvasTextRenderer.js",
                        "~/Scripts/jqplot/plugins/jqplot.canvasAxisTickRenderer.js",
                        "~/Scripts/jqplot/plugins/jqplot.highlighter.js"
        ));

            bundles.Add(new ScriptBundle("~/bundles/utils").Include(
                        "~/Scripts/bootstrap.js",
                        "~/Scripts/json2.js",
                        "~/Scripts/messages_bg.js",
                        "~/Scripts/moment.js",
                        "~/Scripts/wicket/wicket.js",
                        "~/Scripts/wicket/wicket-gmap3.js",
                        "~/Scripts/jquery.dd.js",
                        "~/Scripts/toastr.js"
                        ));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                "~/Content/dd.css",
                "~/Content/zocial/zocial.css",
                "~/Content/toastr.css"
                ));

            bundles.Add(new StyleBundle("~/Content/themes/base/css").Include(
                        "~/Content/themes/base/jquery.ui.core.css",
                        "~/Content/themes/base/jquery.ui.resizable.css",
                        "~/Content/themes/base/jquery.ui.selectable.css",
                        "~/Content/themes/base/jquery.ui.accordion.css",
                        "~/Content/themes/base/jquery.ui.autocomplete.css",
                        "~/Content/themes/base/jquery.ui.button.css",
                        "~/Content/themes/base/jquery.ui.dialog.css",
                        "~/Content/themes/base/jquery.ui.slider.css",
                        "~/Content/themes/base/jquery.ui.tabs.css",
                        "~/Content/themes/base/jquery.ui.datepicker.css",
                        "~/Content/themes/base/jquery.ui.progressbar.css",
                        "~/Content/themes/base/jquery.ui.theme.css"));
            
            bundles.Add(new StyleBundle("~/Content/themes/smoothness/css").Include(
                        "~/Content/themes/smoothness/jquery-ui-1.10.3.custom.css"));

        }
    }
}