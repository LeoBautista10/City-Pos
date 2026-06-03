using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Inventory
{
    public class ReportMonthVM
    {
        public ReportMonthVM()
        {
            Branch = new List<ReportMonthBranchVM>();
            Items = new List<ReportMonthItemVM>();
        }
        public DateTime Date { get; set; }
        public int MonthWeekNumber { get; set; }
        public string NameMonth { get; set; }
        public List<ReportMonthBranchVM> Branch { get; set; }
        public List<ReportMonthItemVM> Items { get; set; }
    }


    public class ReportMonthItemVM
    {
        public int BranchId { get; set; }
        public decimal Percentage { get; set; } = 0;
        public int Week { get; set; }
        public string Folio { get; set; }
        public int? InventoryId { get; set; } // Identificador de inventario
        public int div {get; set; }

        public ReportMonthItemVM(PreInventoryPorgram_Inventory ppi)
        {
            this.BranchId = ppi.PreInventoryProgram.WHS_WarehouseId_FK;
            this.Folio = "2" + ppi.PreInventoryProgram.Warehouse.Code + ppi.PreInventoryProgram.Folio.ToString("D6") + "-" + ppi.PreInventorySchedule.Id;
            this.Week = ppi.PreInventoryProgram.Week;
            this.InventoryId = ppi.Inventory?.Id;

            var PiecesCount = ppi.Inventory?.InventoryCount.Sum(x => x.Count1) ?? 0;
            var PiecesPOS = ppi.Inventory?.InventoryItem.Sum(x => x.CurrentQuantity) ?? 0;


            var all = (ppi.PreInventoryProgram.PreInventoryPorgram_Inventory).Count();
            var except = (ppi.PreInventoryProgram.PreInventoryPorgram_Inventory).Where(x => x.InventoryId_Fk == null && x.IsClosed==true).Count();
            var tot = all - except;
            this.div = tot;
            if (PiecesCount > 0 && PiecesPOS > 0)
            {

                if (ppi.Inventory != null)
                {
                    // Calculate the percentage based on CountPices and POSPices
                    var percentage = (PiecesCount / PiecesPOS) * 100;

                    // Ensure the percentage doesn't exceed 100%
                    this.Percentage = percentage > 100 ? 100 : percentage;
                }
             
                

            }
            else
            {
                
                this.Percentage = 0;
            }

        }
    }


    public class ReportMonthBranchVM
    {
        public ReportMonthBranchVM() { }
        public int BranchId { get; set; }
        public string Branch { get; set; }
        public string Zona { get; set; }
        public string Division { get; set; }
    }
}