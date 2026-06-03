using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.HeyBank
{
    public class HeyBankAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "HeyBank";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "HeyBank_default",
                "HeyBank/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}