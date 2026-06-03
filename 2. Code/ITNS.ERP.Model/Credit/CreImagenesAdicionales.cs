using ITNS.ERP.Model.System.enums.Creditos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreImagenesAdicionales : CommonTableTrackingWithId
    {
        public CreImagenesAdicionales() { }
        public string Referencia { get; set; }
        public bool ReferenciaUsada { get; set; }
        public ImagenesAdicionalesTagEnum ImagenTag { get; set; }
        public string ImagenReferencia { get; set; }
        public DateTime HoraLimite { get; set; }
        //public virtual User User { get; set; }
    }
}
