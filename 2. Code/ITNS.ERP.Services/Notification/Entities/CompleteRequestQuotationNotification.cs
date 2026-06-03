
namespace ITNS.ERP.Services.Notification.Entities
{
    class CompleteRequestQuotationNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }

        [NotificationEmailField("Folio")]
        public string Folio { get; set; }

        public CompleteRequestQuotationNotification(Model.RequestQuotation rq)
        {
            this.User = rq.User.FullName;
            this.Folio = string.Format("{0}", rq.Folio);
        }

        public CompleteRequestQuotationNotification() { }
    }
}
