using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class POSItems_Denied : CommonTableTrackingWithId
    {
        public POSItems_Denied() { }
        public int Cat_CompanyId_FK { get; set; }
        public int? Cat_ItemId_FK { get; set; }
        public int? Cat_CustomerId_FK { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Observation { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Price { get; set; }
        public string ProductLine { get; set; }
        public string Category { get; set; }
        public int? Cat_BrandId_Fk { get; set; }
        public string Model { get; set; }
        public string Description { get; set; }
        public int? Cat_WarehouseId_FK { get; set; }
        //atributo
        public int? Atributo_Cat_Classification1Id_FK { get; set; }
        //modelo
        public int? Model_Cat_Classification4Id_FK { get; set; }
        public int? Cat_SubGroupId_FK { get; set; }
        public int? Cat_ThirdGroupId_FK { get; set; }

        public virtual Article Article { get; set; }
        public virtual User User { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual Brand Brand { get; set; }
        public virtual Company Company { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual Classification_1 Classification_1 { get; set; }
        public virtual Classification_4 Classification_4 { get; set; }
        public virtual SubGroup SubGroup { get; set; }
        public virtual ThirdGroup ThirdGroup { get; set; }
    }
}
