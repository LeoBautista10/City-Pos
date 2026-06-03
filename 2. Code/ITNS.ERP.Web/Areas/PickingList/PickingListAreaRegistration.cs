using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.PickingList
{
    public class PickingListAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "PickingList";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "PickingList_default",
                "PickingList/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}