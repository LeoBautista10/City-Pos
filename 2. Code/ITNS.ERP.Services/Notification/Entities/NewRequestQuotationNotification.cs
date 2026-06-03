
namespace ITNS.ERP.Services.Notification.Entities
{
    class NewRequestQuotationNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }
        [NotificationEmailField("Folio")]
        public string Folio { get; set; }
        [NotificationEmailField("OpeningDate")]
        public string OpeningDate { get; set; }

        public NewRequestQuotationNotification(Model.RequestQuotation rq)
        {
            this.User = rq.User.FullName;
            this.Folio = string.Format("{0}", rq.Folio);
            this.OpeningDate = string.Format("{0:yyyy-MM-dd}", rq.DateApplication);
        }

        public NewRequestQuotationNotification() { }
    }
}
