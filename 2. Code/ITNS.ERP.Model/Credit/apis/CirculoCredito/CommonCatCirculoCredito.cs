using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.CirculoCredito
{
    public class CommonCatCirculoCredito :CommonTableTrackingWithId
    {
        public string Clave { get; set; }
        public string Descripcion { get; set; }
    }
}
