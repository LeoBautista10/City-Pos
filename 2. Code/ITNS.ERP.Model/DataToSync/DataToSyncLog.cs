using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class DataToSyncLog : CommonTableTrackingWithId
    {
        public Model.System.enums.ModelsToSync ModelToSync { get; set; }
        public int OperatioId { get; set; }//Id de la tb a sincronizar, ejem tb_ventas=>Id
        public bool Success { get; set; }
        public string Comments { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public string Folio { get; set; }//FOlio de la operacion,, ejem tb_ventas=>FOlio}
        public bool Reprocessed { get; set; }
        public virtual Company Company { get; set; }

    }
}
