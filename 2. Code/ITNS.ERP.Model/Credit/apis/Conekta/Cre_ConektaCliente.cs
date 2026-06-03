using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.Conekta
{
    public class Cre_ConektaCliente : CommonTableTrackingWithId
    {
        public Cre_ConektaCliente()
        {
            this.CreConektaClienteTarjetas = new HashSet<Cre_ConektaClienteTarjetas>();

        }
        public virtual CreCliente CreCliente { get; set; }
        public string CustomerId { get; set; }
        public virtual ICollection<Cre_ConektaClienteTarjetas> CreConektaClienteTarjetas { get; set; }

    }
}
