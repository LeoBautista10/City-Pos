using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreMensajesRecordatorios : CommonTableTrackingWithId
    {
        public string Nombre { get; set; }
        public string Dias { get; set; }
        public bool Email { get; set; }
        public bool SMS { get; set; }
        public bool WhatsApp { get; set; }
        public bool Activo { get; set; }
    }

}
