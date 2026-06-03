using System.Web;
using System.Web.Optimization;

namespace ITNS.ERP.Web
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            //bundles.IgnoreList.Clear();
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/js/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/site").Include(
                        "~/js/site.js"));

            bundles.Add(new ScriptBundle("~/bundles/utilities").Include(
                        "~/js/utilities.js"));

            bundles.Add(new StyleBundle("~/Styles/bootstrap").Include(
                        "~/Content/utils/css/bootstrap.css"
                        , new CssRewriteUrlTransform()));

            bundles.Add(new StyleBundle("~/Styles/css").Include(
                        "~/Content/css/*.css"
                        , new CssRewriteUrlTransform()));

            //bundles.Add(new ScriptBundle("~/bundles/pos").Include(
            //"~/js/Areas/Sale/POS/POS.js",
            //"~/js/Areas/Sale/POS/POS_Index.js",
            //"~/js/Areas/Sale/POS/POS_DiscountOnDownPaymentByFinancial.js",
            //"~/js/Areas/Sale/POS/POS_ItemsDefault.js",
            //"~/js/Areas/Sale/POS/POS_PayJoyData.js"
            //));

            bundles.Add(new ScriptBundle("~/bundles/sales")
              .Include(
              "~/js/Areas/Sale/*.js"
              ));

            bundles.Add(new ScriptBundle("~/bundles/pos")
                    .Include(
                            "~/js/Areas/Sale/POS/*.js"
                            ));

            bundles.Add(new ScriptBundle("~/bundles/invoice")
                 .Include(
                 "~/js/Areas/Sale/invoice/*.js"
                 ));
            //bundles.Add(new ScriptBundle("~/bundles/invoice")
            //        .Include(
            //        "~/js/Areas/Sale/invoice/Invoice.js",
            //        "~/js/Areas/Sale/invoice/InvoicePOS.js",
            //        "~/js/Areas/Sale/invoice/InvoiceTraslate.js",
            //        "~/js/Areas/Sale/invoice/InvoiceTraslate_index.js"
            //        ));

            BundleTable.EnableOptimizations = true;
        }
    }
}
