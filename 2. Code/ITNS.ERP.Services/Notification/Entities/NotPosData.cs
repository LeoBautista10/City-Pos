using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Notification.Entities
{
    class NotPosData
    {
        [NotificationEmailField("TbBody")]
        public string TbBody { get; set; }

        [NotificationEmailField("Fecha")]
        public string Fecha { get; set; }
        public NotPosData() { }
    }
}
