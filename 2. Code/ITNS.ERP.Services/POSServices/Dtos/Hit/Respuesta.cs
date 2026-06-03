using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.Dtos
{
    public class Respuesta
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Sugerencia { get; set; }
        public string Referencia { get; set; }
        public List<ITNS.ERP.Services.POSServices.Dtos.Hit.DatosRespuesta> Datos { get; set; }= new List<ITNS.ERP.Services.POSServices.Dtos.Hit.DatosRespuesta>();
    }
}
