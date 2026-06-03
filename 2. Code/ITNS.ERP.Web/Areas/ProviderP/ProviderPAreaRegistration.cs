using System.Web.Mvc;
 
namespace ITNS.ERP.Web.Areas.ProviderP
{
    public class ProviderPAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ProviderP";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ProviderP_default",
                "ProviderP/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}