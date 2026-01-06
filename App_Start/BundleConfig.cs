using System.Web;
using System.Web.Optimization;

namespace NammaVeeduRGCET
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            // jQuery bundle
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-3.6.0.js"));

            // jQuery validation (optional - only if files exist)
            // bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
            //            "~/Scripts/jquery.validate*"));

            // Modernizr
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-2.8.3.js"));

            // Bootstrap JavaScript
            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js"));

            // Main CSS bundle
            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/site.css"));

            // FoodHub specific styles (only if files exist)
            // bundles.Add(new StyleBundle("~/Content/foodhub").Include(
            //          "~/Content/main.css",
            //          "~/Content/tailwind.css"));

            // Custom JavaScript
            bundles.Add(new ScriptBundle("~/bundles/foodhub").Include(
                      "~/Scripts/main.js"));

            // Disable minification to avoid WebGrease errors during development
            BundleTable.EnableOptimizations = false;
        }
    }
}
