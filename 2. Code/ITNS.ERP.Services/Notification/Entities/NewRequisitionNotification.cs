

namespace ITNS.ERP.Services.Notification.Entities
{
    class NewRequisitionNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }
        [NotificationEmailField("Folio")]
        public string Folio { get; set; }
        [NotificationEmailField("Date")]
        public string CreatedDate { get; set; }
        [NotificationEmailField("Company")]
        public string Company { get; set; }

        public NewRequisitionNotification(Model.Requisition r, string BossName)
        {
            this.User = string.Format("{0}", BossName);
            this.Folio = string.Format("{0}", r.Folio);
            this.CreatedDate = string.Format("{0:yyyy-MM-dd}", r.Created_Date);
            this.Company = r.Company.LegalName;
        }

        public NewRequisitionNotification() { }
    }
}
