using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class TransformationMaterial : CommonTableTrackingWithId
    { 
        public TransformationMaterial()
        {
            this.TransformationMaterialItem = new HashSet<TransformationMaterialItem>();
        }

        public int Folio { get; set; }
        public int WarehouseId_FK { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public string Comments { get; set; }


        public virtual Company Company { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual User User { get; set; }


        public virtual ICollection<TransformationMaterialItem> TransformationMaterialItem {get;set;}

    }
}
