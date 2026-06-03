using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class CreAppMsgToSend : CommonTableTrackingWithId
    {
        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }
        public string NombreCliente { get; set; }
        public string Telefono { get; set; }
        public string MensajeHeader { get; set; }
        public string MensajeDetalle { get; set; }
        public string ImgPath { get; set; }
        public AppMsgToSendEstatus Estatus { get; set; }
        public DateTime? FechaEntrega { get; set; }
    }
}
