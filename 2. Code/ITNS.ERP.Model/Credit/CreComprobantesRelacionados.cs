using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreComprobantesRelacionados : CommonTableTrackingWithId
    {
        public string ImagePath { get; set; }


        public int ComprobantesId_FK { get; set; }
        public virtual CreComprobantes Comprobante { get; set; }
    }

}
