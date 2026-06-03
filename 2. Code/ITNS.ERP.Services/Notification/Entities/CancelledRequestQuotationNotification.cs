

namespace ITNS.ERP.Services.Notification.Entities
{
    class CancelledRequestQuotationNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }

        [NotificationEmailField("Folio")]
        public string Folio { get; set; }

        public CancelledRequestQuotationNotification(Model.RequestQuotation rq)
        {
            this.User = rq.User.FullName;
            this.Folio = string.Format("{0}", rq.Folio);
        }
        
        public CancelledRequestQuotationNotification() { }
    }
}
