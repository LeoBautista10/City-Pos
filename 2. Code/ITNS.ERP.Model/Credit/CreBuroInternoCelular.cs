using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreBuroInternoCelular : CommonTableTrackingWithId
    {
        public string NumCelular { get; set; }
        public string Tipo { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string IMEI1 { get; set; }
        public string IMEI2 { get; set; }
        public DateTime Ingreso { get; set; }
        public DateTime? Liberacion { get; set; }
        public TipoBloqueoCelular TipoBloqueo { get; set; }
        public TipoEstatusBuroCelular EstatusBuro { get; set; }
        public int UserIngreso { get; set; }
        public string ComentarioIngreso { get; set; }
        public int? UserLiberacion { get; set; }
        public string ComentarioLiberacion { get; set; }

        public int? ClienteId_FK { get; set; }
        public virtual CreCliente Cliente { get; set; }
    }

}
