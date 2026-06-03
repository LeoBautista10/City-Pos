using ITNS.ERP.Model;

namespace ITNS.ERP.Services.Notification.Entities
{
    class AuthorizedRequisitionNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }
        [NotificationEmailField("Folio")]
        public string Folio { get; set; }
        [NotificationEmailField("Date")]
        public string AuthorizedDate { get; set; }
        [NotificationEmailField("Comments")]
        public string Comments { get; set; }
        [NotificationEmailField("Status")]
        public string Status { get; set; }
        [NotificationEmailField("Company")]
        public string Company { get; set; }

        public AuthorizedRequisitionNotification(Requisition r)
        {
            this.User = string.Format("{0}", r.User_Created_User.FullName);
            this.Folio = string.Format("{0}", r.Folio);
            this.AuthorizedDate = string.Format("{0:yyyy-MM-dd}", r.Authorized_Date);
            this.Comments = r.Authorized_Comments;
            this.Status = r.PurchaseStatus.Name;
            this.Comments = r.Company.LegalName;
        }

        public AuthorizedRequisitionNotification() { }
    }
}
