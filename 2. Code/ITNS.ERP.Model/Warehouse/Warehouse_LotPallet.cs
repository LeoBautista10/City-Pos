using System;

namespace ITNS.ERP.Model
{
    public class Warehouse_LotPallet : CommonTableTracking
    {
        public int Warehouse_LotId_FK { get; set; }
        public int Cat_UnitOfMeasureId_FK { get; set; }
        public decimal Quantity { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string Description { get; set; }

        public virtual Warehouse_Lot Warehouse_Lot { get; set; }
        public virtual UnitOfMeasure UnitOfMeasure { get; set; }
    }
}
