using System;
using System.Web.Mvc;
using ITNS.ERP.Web.Helpers.Credit;

namespace ITNS.ERP.Web.App_Start
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new WorkflowTrackingFilter());
            filters.Add(new WorkflowTrackingViewFilter());
        }

    }
}