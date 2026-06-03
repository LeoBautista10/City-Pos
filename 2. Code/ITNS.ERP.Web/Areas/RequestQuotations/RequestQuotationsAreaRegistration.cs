using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.RequestQuotations
{
    public class RequestQuotationsAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "RequestQuotations";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "RequestQuotations_default",
                "RequestQuotations/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}