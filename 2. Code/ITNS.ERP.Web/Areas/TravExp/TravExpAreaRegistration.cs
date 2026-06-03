using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.TravExp
{
    public class TravExpAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "TravExp";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "TravExp_default",
                "TravExp/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}