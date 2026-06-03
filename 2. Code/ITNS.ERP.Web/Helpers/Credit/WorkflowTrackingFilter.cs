using System.Web.Mvc;

namespace ITNS.ERP.Web.Helpers.Credit
{

    public class WorkflowTrackingFilter : ActionFilterAttribute
    {
        private const string Key = "TrackingId";
        private const string StepKey = "StepName";

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var WorkFlowId = filterContext.HttpContext.Request.Headers["X-Wrk-Id"];
            var EventId = filterContext.HttpContext.Request.Headers["X-Evt-Id"];
            var EventType = filterContext.HttpContext.Request.Headers["X-EvtType-Id"];

            if (string.IsNullOrEmpty(WorkFlowId))
                WorkFlowId = filterContext.HttpContext.Request.Cookies["Wrk"]?.Value;

            if (string.IsNullOrEmpty(EventId))
                EventId = filterContext.HttpContext.Request.Cookies["Evt"]?.Value;

            if (string.IsNullOrEmpty(EventType))
                EventType = filterContext.HttpContext.Request.Cookies["EvtType"]?.Value;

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

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var trackingId = filterContext.HttpContext.Items[Key]?.ToString();
            var step = filterContext.HttpContext.Items[StepKey]?.ToString();

            if (!string.IsNullOrEmpty(trackingId))
            {
                //TimelineService.EndStep(trackingId, step);
            }
        }
    }
}