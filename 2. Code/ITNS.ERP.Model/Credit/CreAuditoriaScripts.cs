using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class CreAuditoriaScripts :CommonTableTrackingWithId
    {
        public string NombreScript { get; set; }
        public string NombreTabla { get; set; }
        public TipoScriptAuditoria TipoScriptAuditoria { get; set; }
        public string ScriptSQL { get; set; }
        public string Campos { get; set; }
    }
}
