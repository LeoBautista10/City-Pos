using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Helpers.Credit
{



    public class WorkflowTrackingViewFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var WorkFlowId = filterContext.HttpContext.Request["Wrk"];
            var EventId = filterContext.HttpContext.Request["Evt"];
            var EventType = filterContext.HttpContext.Request["EvtType"];

            if (!string.IsNullOrEmpty(WorkFlowId))
            {
                filterContext.Controller.ViewBag.Wrk = WorkFlowId;
                filterContext.HttpContext.Items["Wrk"] = WorkFlowId;
            }
            if (!string.IsNullOrEmpty(EventId))
            {
                filterContext.Controller.ViewBag.Evt = EventId;
                filterContext.HttpContext.Items["Evt"] = EventId;
            }
            if (!string.IsNullOrEmpty(EventType))
            {
                filterContext.Controller.ViewBag.EvtType = EventType;
                filterContext.HttpContext.Items["EvtType"] = EventType;
            }
        }
    }
}