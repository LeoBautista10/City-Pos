using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Inventory
{
    public class InventoryDifferenceLogVM
    {
        public int? Id { get; set; }
        public string Linea { get; set; }
        public decimal OldMissing { get; set; }
        public decimal NewMissing { get; set; }
        public decimal OldSpare { get; set; }
        public decimal NewSpare { get; set; }
        public string Comments { get; set; }
        public string User { get; set; }
        public string FolioS { get; set; }
        public DateTime DateCreated { get; set; }
        public InventoryDifferenceLogVM() { }
        public InventoryDifferenceLogVM(InventoryDifferenceLog log)
        {
            this.Id = log.Id;
            this.FolioS = "1" + log.InventoryDifference.Inventory.Warehouse.Code + log.InventoryDifference.Inventory.Folio.ToString("D6");

            this.Linea = log.InventoryDifference.SubGroupId_FK == null ? log.InventoryDifference.Group.Name : log.InventoryDifference.SubGroup.Name;
            this.OldMissing = log.OldMissing;
            this.NewMissing = log.NewMissing;
            this.OldSpare = log.OldSpare;
            this.NewSpare = log.NewSpare;
            this.Comments = log.Comments;
            this.User = log.User.FullName;
            this.DateCreated = log.Created_Date;

        }
    }
}