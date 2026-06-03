using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.Dtos.Arcadial
{
  public  class ArcadialRootAPI<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }

    public class Respuesta
    {
        public int codigoRespuesta { get; set; }
        public string descripcionRespuesta { get; set; }
    }


}
