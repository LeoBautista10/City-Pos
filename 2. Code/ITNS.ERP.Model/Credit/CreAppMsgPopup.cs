using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class CreAppMsgPopup : CommonTableTrackingWithId
    {
        public string MensajeHeader { get; set; }
        public string MensajeDetalle { get; set; }
        public string ImgPath { get; set; }
        public string Telefono { get; set; }
        public int? CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }
        public AppMsgPopupFiltro? Filtro { get; set; }
        public bool Activo { get; set; }
    } 
}
