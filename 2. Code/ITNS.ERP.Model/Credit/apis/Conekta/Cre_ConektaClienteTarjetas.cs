using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.Conekta
{
    public class Cre_ConektaClienteTarjetas : CommonTableTrackingWithId
    {
        public int ConektaClienteId_FK { get; set; }
        public virtual Cre_ConektaCliente ConektaCliente { get; set; }

        public string PaymentSourceId { get; set; } 
        public string Ultimos4 { get; set; }
        public string Bin { get; set; }
        public TipoTarjeta TipoTarjeta { get; set; }
        public int MesExpiracion { get; set; }
        public int AnioExpiracion { get; set; }

        public string MarcaTarjeta { get; set; }
        public bool Domiciliada { get; set; }
        public DateTime? FechaCancelacion { get; set; }
    }
}
