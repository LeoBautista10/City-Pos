using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Inventory : CommonTableTrackingWithId
    {
        public Inventory()
        {
            this.InventoryItem = new HashSet<InventoryItem>();
            this.InventoryCount = new HashSet<InventoryCount>();
            this.InventoryDifference = new HashSet<InventoryDifference>();
            this.InventorySellers = new HashSet<InventorySellers>();
            this.InventoryFile = new HashSet<InventoryFile>();
            this.InventoryWHS_Item = new HashSet<InventoryWHS_Item>();
            this.PreInventoryPorgram_Inventory = new HashSet<PreInventoryPorgram_Inventory>();
            this.InventoryAuditorUsers = new HashSet<InventoryAuditorUsers>();
            this.AuditInventoryGroups = new HashSet<AuditInventoryGroups>();
        }


        public int Folio { get; set; }
        public int WHS_WarehouseId_FK { get; set; }
        public int Sys_InventoryStatusId_FK { get; set; }
        public int Sys_TypeInventoryId_FK { get; set; }

        public int? ArqueoInicioId_FK { get; set; }
        public int? ArqueoFinId_FK { get; set; }
        public bool IsCkecked { get; set; }
        public decimal? PriceTotalOrginal { get; set; }
        public decimal? PriceTotalNew { get; set; }
        public decimal? MaximumAdjust_Audit { get; set; }
        public virtual User User { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual InventoryStatus InventoryStatus { get; set; }
        public virtual TypeInventory TypeInventory { get; set; }
        public virtual Arqueos ArqueosInicio { get; set; }
        public virtual Arqueos ArqueosFin { get; set; }
        public virtual ICollection<InventoryItem> InventoryItem { get; set; }
        public virtual ICollection<InventoryCount> InventoryCount { get; set; }
        public virtual ICollection<InventoryDifference> InventoryDifference { get; set; }
        public virtual ICollection<InventorySellers> InventorySellers { get; set; }
        public virtual ICollection<InventoryFile> InventoryFile { get; set; }
        public virtual ICollection<InventoryWHS_Item> InventoryWHS_Item { get; set; }

        public virtual ICollection<PreInventoryPorgram_Inventory> PreInventoryPorgram_Inventory { get; set; }
        public virtual ICollection<InventoryAuditorUsers> InventoryAuditorUsers { get; set; }
        public virtual ICollection<AuditInventoryGroups> AuditInventoryGroups { get; set; }
    }
}
