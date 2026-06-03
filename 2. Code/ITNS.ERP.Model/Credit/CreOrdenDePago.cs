using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreOrdenDePago : CommonTableTrackingWithId
    {
        public Cre_TransaccionesConekta CanalPago { get; set; }
        public string NumeroOrden { get; set; }
        public string Referencia { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaVencim { get; set; }
        public EstatusOrdenPago Estatus { get; set; }

        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }
        public string OxxoPayCustomerId { get; set; }
        public CreOrdenDePago() { }


    }
}
