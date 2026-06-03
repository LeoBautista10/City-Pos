using ITNS.ERP.Model;

namespace ITNS.ERP.Services.Notification.Entities
{
    class AccountNotification
    {
        [NotificationEmailField("User")]
        public string Name { get; set; }

        [NotificationEmailField("UserName")]
        public string UserName { get; set; }

        [NotificationEmailField("Password")]
        public string Password { get; set; }
      
        [NotificationEmailField("Company")]
        public string Company { get; set; }

        public AccountNotification(User C, string Password, string Company)
        {

            this.Name = C.FullName;
            this.UserName = C.UserName;
            this.Password = Password;
            this.Company = Company;
        }

        public AccountNotification() { }
    }
}
