using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class DataToSync : CommonTableTrackingWithId
    {
        public Model.System.enums.ModelsToSync ModelToSync { get; set; }
        public int OperatioId { get; set; }//Id de la tb a sincronizar, ejem tb_ventas=>Id
        public bool Syncronized { get; set; }
        public int Cat_CompanyId_FK { get; set; }

        public virtual Company Company { get; set; }

    }
}
