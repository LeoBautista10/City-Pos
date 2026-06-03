using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.Dtos.Arcadial
{
   public class RequestSaleOrdeDTO
    {
       
            public string referencia { get; set; }
            public string skuCode { get; set; }
            public string folio { get; set; }
            public decimal monto { get; set; }
            public string idCadena { get; set; }
            public string idTienda { get; set; }
            public string idTerminal { get; set; }
            public string fechaLocal { get; set; }
        

    }
}
