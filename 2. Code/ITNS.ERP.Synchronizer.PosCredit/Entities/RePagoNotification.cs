using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Notification.Entities
{
    class RePagoNotification
    { 

        [NotificationEmailField("CustumerName")]
        public string CustumerName { get; set; }

        [NotificationEmailField("CustumerFullName")]
        public string CustumerFullName { get; set; }

        [NotificationEmailField("CreditNum")]
        public string CreditNum { get; set; }

        [NotificationEmailField("Total")]
        public string Total { get; set; }

        [NotificationEmailField("TotalVencido")]
        public string TotalVencido { get; set; }

        [NotificationEmailField("CustumerEmail")]
        public string CustumerEmail { get; set; }  
    }

    class ProcesoPagoNotificacion
    {
        [NotificationEmailField("Nombre")]
        public string Nombre { get; set; }

        [NotificationEmailField("Cantidad")]
        public string Cantidad { get; set; }

        [NotificationEmailField("Clabe")]
        public string Clabe { get; set; }

        [NotificationEmailField("Referencia")]
        public string Referencia { get; set; }
        [NotificationEmailField("NumeroCredito")]
        public string NumeroCredito { get; set; }
    }

}
