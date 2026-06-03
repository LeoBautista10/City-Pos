using System.Web.Mvc;
 
namespace ITNS.ERP.Web.Areas.CustomerP
{
    public class CustomerPAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "CustomerP";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "CustomerP_default",
                "CustomerP/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}