using ITNS.ERP.Model;
using System;
using System.Linq;
using System.Collections.Generic;


namespace ITNS.ERP.Services.Notification.Entities
{
    class AppointmentNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }
        [NotificationEmailField("Customer")]
        public string Customer { get; set; }
        [NotificationEmailField("Date")]
        public string Date { get; set; }
        [NotificationEmailField("Hour")]
        public string Hour { get; set; }
        [NotificationEmailField("Direction")]
        public string Direction { get; set; }
        [NotificationEmailField("Email")]
        public string Email { get; set; }
        [NotificationEmailField("Phone")]
        public string Phone { get; set; }
        public AppointmentNotification(Appoiment_Folios af, bool isCustomer)
        {
            if(isCustomer)
            {
                this.User = af.Appoiment.NameCustomer;
                
            }
            else
            {
                this.User = af.Folios.AssignedTechnicians.Where(z => z.StatusId_Fk == 2).Select(a => a.Technical.User.Name + " " + a.Technical.User.LastName).FirstOrDefault();
            }
            
            this.Customer = af.Appoiment.NameCustomer;
            this.Date = af.Appoiment.Date.ToString("yyyy-MM-dd");
            this.Hour= af.Appoiment.Date.ToString("HH:mm");
            this.Direction = af.Appoiment.Direction;
            this.Email = af.Appoiment.Email;
            this.Phone = af.Appoiment.Phone;

        }
        public AppointmentNotification() { }
    }
}
