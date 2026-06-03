using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Admin;
using ITNS.ERP.Web.ViewModels.Catalog.POS;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Inventory
{
    public class PreInventoryPorgram_InventoryVM
    {
        public int? Id { get; set; }
        public string Branch { get; set; }
        public string Folio { get; set; }
        public string Day { get; set; }
        public string Group1 { get; set; }
        public string Group2 { get; set; }
        public int Week { get; set; }
        public int? InventoryId { get; set; }
        public int? StatusId { get; set; }
        public string Status { get; set; }
        public bool IsMine { get; set; } = false;
        public string Date { get; set; }
        public string User { get; set; }
        public decimal? CountPices { get; set; }
        public decimal? POSPices { get; set; }
        public decimal? PercentageCompleted { get; set; }
        public bool IsClosed { get; set; }
        public string Comment { get; set; }
        public string DatePreInventoryProgram { get; set; }
        public string Division { get; set; }
        public string Zone { get; set; }

        public List<PreInventoryScheduleGroup2VM> ListGroup2 { get; set; }
        public PreInventoryPorgram_InventoryVM() { }

        public PreInventoryPorgram_InventoryVM(PreInventoryPorgram_Inventory ppi, int? CurrentUserId)
        {
            this.Id = ppi.Id;
            this.Branch = ppi.PreInventoryProgram.Warehouse.Name;
            this.Folio = "2" + ppi.PreInventoryProgram.Warehouse.Code + ppi.PreInventoryProgram.Folio.ToString("D6") + "-" + ppi.PreInventorySchedule.Id;// ppi.PreInventoryProgram.Folio;


            this.Day = GetDayOfWeekName(ppi.PreInventorySchedule.Day);

            //"";//GetDayOfWeekName(ppi.PreInventoryProgram.PreInventorySchedule.Day);
            this.Group1 = ppi.PreInventorySchedule.Group.Name;
            //"";// ppi.PreInventoryProgram.PreInventorySchedule.Group.Name;
            this.InventoryId = ppi.Inventory?.Id;
            this.StatusId = ppi.Inventory?.Sys_InventoryStatusId_FK;

            List<PreInventoryScheduleGroup2VM> LstG2 = new List<PreInventoryScheduleGroup2VM>();
            ppi.PreInventorySchedule?.PreInventoryScheduleGroup2.ToList().ForEach(Group2 => LstG2.Add(new PreInventoryScheduleGroup2VM(Group2)));
            this.ListGroup2 = LstG2;
            this.Week = ppi.PreInventoryProgram.Week;

            if (ppi.IsClosed && ppi.Inventory?.Sys_InventoryStatusId_FK == null)
            {
                this.Status = "Finalizado Sin Stock";
            }
            if (!ppi.IsClosed && ppi.Inventory?.Sys_InventoryStatusId_FK == null)
            {
                this.Status = "Sin Ejecucion";
            }
            switch (StatusId)
            {
                case 1:
                    this.Status = "Iniciado";
                    break;
                case 2:
                case 3:
                case 4:
                    this.Status = "Conteo";
                    break;
                case 5:
                    this.Status = "Conciliado";
                    break;
                case 6:
                    this.Status = "Cancelado";
                    break;
                case 10:
                    this.Status = "Finalizado";
                    break;

            }

            this.IsMine = ppi.Inventory?.InventorySellers?.Any(x => x.UserId_Fk == CurrentUserId) ?? false;
            this.Date = ppi.Inventory == null ? "" : ppi.Inventory.Created_Date.ToString("MM-dd-yyyy");

            this.User = ppi.Inventory?.User?.UserName;
            this.CountPices = ppi.Inventory?.InventoryCount.Sum(x => x.Count1);
            this.POSPices = ppi.Inventory?.InventoryItem.Sum(x => x.CurrentQuantity);

            if (this.POSPices == 0)
                this.POSPices = 1;

            if (ppi.Inventory != null)
            {
                var percentage= (this.CountPices / this.POSPices) * 100;

                this.PercentageCompleted = percentage>100?100: percentage;
            }
            this.IsClosed = ppi.IsClosed;

            this.Comment = ppi.Comment;
            this.DatePreInventoryProgram = ppi.PreInventoryProgram.Created_Date.ToString("MM-dd-yyyy");

            this.Division= ppi.PreInventoryProgram.Warehouse.Division?.Name;
            this.Zone = ppi.PreInventoryProgram.Warehouse.Zone?.Name;

        }


        private string GetDayOfWeekName(DayOfWeek dayOfWeek)
        {
            return CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(dayOfWeek);
        }
    }
}