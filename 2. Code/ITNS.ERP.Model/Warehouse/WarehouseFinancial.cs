using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class WarehouseFinancial
    {
        public WarehouseFinancial()
        {
        }
        public int Id { get; set; }
        public int WHS_WarehouseId_FK { get; set; }
        public int? Cat_FinancialId_FK { get; set; }
        public string Credential { get; set; }

        public int? Cat_RetailFinancialKeysId_FK { get; set; }

        public virtual Warehouse Warehouse { get; set; }
        public virtual Financial Financial { get; set; }

        public virtual Retail_FinancialKeys Retail_FinancialKeys { get; set; }
    }
}
