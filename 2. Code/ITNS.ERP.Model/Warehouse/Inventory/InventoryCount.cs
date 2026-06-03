using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class InventoryCount : CommonTableTrackingWithId
    {
        public InventoryCount()
        {
            this.Adjust = new HashSet<Adjust>();
        }
        
        public int Inv_InventoryId_FK { get; set; }
        public int? WHS_WarehouseLotItemId_FK { get; set; }
        public int? WHS_WarehouseItemId_FK { get; set; }
        

        public string Shelf { get; set; }
        public decimal? Count1 { get; set; }
        public int? UserId_FK_Count1 { get; set; }
        public DateTime? Date_Count1 { get; set; }
        public decimal? Count2 { get; set; }
        public int? UserId_FK_Count2 { get; set; }
        public DateTime? Date_Count2 { get; set; }
        public decimal? Count3 { get; set; }
        public int? UserId_FK_Count3 { get; set; }
        public DateTime? Date_Count3 { get; set; }
        public decimal? CountFinal { get; set; }
        public int? UserId_FK_CountFinal { get; set; }
        public DateTime? Date_CountFinal { get; set; }
        public decimal? AverageCost { get; set; }
        public decimal? CurrentQuantity { get; set; }

        public decimal? Price { get; set; }

        public int? Amount_DefectiveItem { get; set; }
        public virtual Inventory Inventory { get; set; }
        public virtual User User_Count1 { get; set; }
        public virtual User User_Count2 { get; set; }
        public virtual User User_Count3 { get; set; }
        public virtual User User_CountFinal { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
        public virtual WarehouseItem WarehouseItem { get; set; }
        public virtual ICollection<Adjust> Adjust { get; set; }
    }
}
