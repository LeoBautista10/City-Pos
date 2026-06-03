using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.ANP
{
    public class ANPAreaRFegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ANP";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ANP_default",
                "ANP/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}