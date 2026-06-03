using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Inventory
{
    public class InventoryDifferenceVM
    {
        public int? Id { get; set; }
        public int InventoryId { get; set; }
        public string Inventory { get; set; }
        public int? GroupId { get; set; }
        public string Group { get; set; }
        public int? SubgroupId { get; set; }
        public string Subgroup { get; set; }
        public decimal? MissingMoney { get; set; }
        public decimal? SpareMoney { get; set; }
        public decimal? ToPay { get; set; }
        public decimal? Missing { get; set; }
        public decimal? spare { get; set; }
        public string missingLabel { get; set; }
        public int? CatMissingId { get; set; }
        public decimal? CountByGroup { get; set; }
        public bool Adjuted { get; set; } = false;
        public string Comments { get; set; }
        public int TypeInventoryId { get; set; }
        public int? CurrentQuantityInventory { get; set; }

        public InventoryDifferenceVM() { }
        public InventoryDifferenceVM(InventoryDifference id) 
        {
            this.Id = id.Id;
            this.InventoryId = id.Inv_InventoryId_FK;
            this.Inventory = id.Inventory.TypeInventory.Name;
            this.GroupId = id.GroupId_FK;
            this.Group = id.Group?.Name;
            this.SubgroupId = id.SubGroupId_FK;
            this.Subgroup = id.SubGroup?.Name;
            this.MissingMoney = id.MissingMoney;
            this.SpareMoney = id.SpareMoney;
            this.Missing = MissingMoney- SpareMoney;
            this.spare= SpareMoney - MissingMoney;
            this.missingLabel = id.Missing?.Name;
            this.ToPay = id.ToPay;
            this.CatMissingId = id.Cat_MissingId_FK;
            this.CountByGroup = id.TotalCountPices;
            this.Comments = id.Comments;
            this.TypeInventoryId = id.Inventory.Sys_TypeInventoryId_FK;

            var ItemsQuantity = id.Inventory.InventoryItem?.Where(a => a.WarehouseItem?.Article?.SubGroup?.Cat_GroupId_FK == this.GroupId)
                                                                     .Sum(a => a.CurrentQuantity);

            this.CurrentQuantityInventory = (int)ItemsQuantity;



    }
    }
}