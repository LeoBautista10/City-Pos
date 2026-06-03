using ITNS.ERP.Model;
using System;
using System.Linq;
using System.Collections.Generic;

namespace ITNS.ERP.Services.Notification.Entities
{
    class Trav_ExpensesNotification
    {
        [NotificationEmailField("Folio")]
        public string Folio { get; set; }

        [NotificationEmailField("Total")]
        public string Total { get; set; }

        [NotificationEmailField("DateBank")]
        public string DateBank { get; set; }

        [NotificationEmailField("Concept")]
        public string Concept { get; set; }

        [NotificationEmailField("Status")]
        public string Status { get; set; }

        public Trav_ExpensesNotification() { }
        public Trav_ExpensesNotification(Trav_Item c)
        {
            this.Folio = c.Folio.ToString("0000");
            this.Total = string.Format("{0:c2}", c.Total);
            this.DateBank = string.Format("{0:dd/MM/yyyy}", c.DateBank);
            this.Concept = c.Concept;
            this.Status = "";
        }
    }
}
