using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class InventoryDifference : CommonTableTrackingWithId
    {
        public InventoryDifference() {
            this.InventoryDifferenceLog = new HashSet<InventoryDifferenceLog>();
        }
        public int Inv_InventoryId_FK { get; set; }
        public int? GroupId_FK { get; set; }
        public int? SubGroupId_FK { get; set; }
        public decimal? MissingMoney { get; set; }
        public decimal? SpareMoney { get; set; }
        public decimal? ToPay { get; set; }
        public int? Cat_MissingId_FK { get; set; }
        public decimal? TotalCountPices { get; set; }
        public string Comments { get; set; }
        public virtual Inventory Inventory { get; set; }
        public virtual Group Group { get; set; }
        public virtual SubGroup SubGroup { get; set; }
        public virtual User User { get; set; }
        public virtual Missing Missing { get; set; }
        public virtual ICollection<InventoryDifferenceLog> InventoryDifferenceLog { get; set; }
    }
}
