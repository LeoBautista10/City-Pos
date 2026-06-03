using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.OXXOPay
{
    public class Cre_OXXOPayTransacciones : CommonTableTrackingWithId
    {
        public Cre_TipoTransaccionesOXXOPay Tipo { get; set; }
        public int? CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }
        public string Referencia1 { get; set; }
        public string Referencia2 { get; set; }
        public string Referencia3 { get; set; }
        public string Referencia4 { get; set; }
        public decimal? Monto { get; set; }
        public Cre_EstatusTransaccionesOXXOPay Estatus { get; set; }
        public Cre_ActivoTransaccionesOXXOPay Activo { get; set; }

    }
}
