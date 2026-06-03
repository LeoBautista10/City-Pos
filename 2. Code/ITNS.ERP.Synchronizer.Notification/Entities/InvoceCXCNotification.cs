using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Notification.Entities
{
    class InvoceCXCNotification
    {
        [NotificationEmailField("TbBody")]
        public string TbBody { get; set; } 

        [NotificationEmailField("CustumerName")]
        public string CustumerName { get; set; }

        [NotificationEmailField("CustumerEmail")]
        public string CustumerEmail { get; set; }

        [NotificationEmailField("Total")]
        public string Total { get; set; }

        [NotificationEmailField("Fecha")]
        public string Fecha { get; set; }
    }
}
