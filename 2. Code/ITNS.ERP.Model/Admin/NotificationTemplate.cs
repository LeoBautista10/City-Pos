namespace ITNS.ERP.Model
{
    public class NotificationTemplate : CommonTableTrackingWithId
    {
        public string TemplateName { get; set; }
        public string Description { get; set; }
        public string Body { get; set; }
        public string Subject { get; set; }
        public string SpanishLegend { get; set; }
        public string EnglishLegend { get; set; }
    }
}
