using System.Web;
using System.Web.Optimization;

namespace SkillMatrix
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.IgnoreList.Clear();
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new Bundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/site.css"));
            bundles.Add(new StyleBundle("~/Content/csss").Include(
                    "~/Content/core1.min.css",
                    "~/Content/all.min.css"));


            bundles.Add(new StyleBundle("~/AdminStyle/css").Include(
                 "~/AdminStyle/vendor/fontawesome-free/css/all.min.css",
                 "~/AdminStyle/css/sb-admin-2.min.css",
                 "~/AdminStyle/vendor/datatables/dataTables.bootstrap4.min.css"));

            bundles.Add(new ScriptBundle("~/AdminStyle/jquery").Include(
                       "~/AdminStyle/vendor/jquery/jquery.min.js",
                       "~/AdminStyle/vendor/bootstrap/js/bootstrap.bundle.min.js",
                       "~/AdminStyle/vendor/jquery-easing/jquery.easing.min.js",
                       "~/AdminStyle/js/sb-admin-2.min.js",
                       "~/AdminStyle/vendor/chart.js/Chart.min.js",
                       "~/AdminStyle/js/demo/chart-area-demo.js",
                       "~/AdminStyle/js/demo/chart-pie-demo.js",
                       "~/AdminStyle/vendor/datatables/jquery.dataTables.min.js",
                       "~/AdminStyle/vendor/datatables/dataTables.bootstrap4.min.js",
                       "~/AdminStyle/js/demo/datatables-demo.js"

                       ));


            BundleTable.EnableOptimizations = false;
        }

    }
}
