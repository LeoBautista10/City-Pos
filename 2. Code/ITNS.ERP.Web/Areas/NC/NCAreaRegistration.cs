using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.NC
{
    public class NCAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "NC";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "NC_default",
                "NC/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}