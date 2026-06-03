using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Inventory
{
    public class InventoryIndexVM : InventoryVM
    {
        public InventoryIndexVM()
        {

        }
        public InventoryIndexVM(Model.Inventory i, int? CurrentUserId)
        {

            this.IsChecked = i.IsCkecked;

            this.Id = i.Id;

            this.StatusId = i.Sys_InventoryStatusId_FK;
            if (i.Sys_TypeInventoryId_FK == 5)
            {
                this.FolioS = "2" + i.Warehouse.Code + i.Folio.ToString("D6");
                this.FolioProgramming = i.PreInventoryPorgram_Inventory?
                .Select(x => "2" + x.PreInventoryProgram.Warehouse.Code + x.PreInventoryProgram.Folio.ToString("D6") + "-" + x.PreInventorySchedule.Id)
                .FirstOrDefault();

            }
            else
            {
                this.FolioS = "1" + i.Warehouse.Code + i.Folio.ToString("D6");
            }
            this.IsMine = i.InventorySellers.Any(x => x.UserId_Fk == CurrentUserId);
            this.TypeInventoryId = i.Sys_TypeInventoryId_FK;
            switch (TypeInventoryId)
            {
                case 1:
                    this.TypeInventory = Resource.Full;
                    break;
                case 2:
                    this.TypeInventory = Resource.Weekly;
                    break;
                case 3:
                    this.TypeInventory = Resource.Diary;
                    break;
                case 4:
                    this.TypeInventory = Resource.Audit;
                    break;
                case 5:
                    this.TypeInventory = "Pre " + Resource.Inventory;
                    break;
            }
            this.Warehouse = i.Warehouse.Name;
            this.Zona = i.Warehouse.Zone == null ? "" : i.Warehouse.Name;
            this.Division = i.Warehouse.Division == null ? "" : i.Warehouse.Division.Name;
            this.Plaza = i.Warehouse.Plaza == null ? "" : i.Warehouse.Plaza.Name;
            this.City = i.Warehouse.Plaza == null ? "" : i.Warehouse.City == null ? "" : i.Warehouse.City.Name;
            this.State = i.Warehouse.Plaza == null ? "" : i.Warehouse.City == null ? "" : i.Warehouse.City.State == null ? "" : i.Warehouse.City.State.Name;
            this.Date = i.Created_Date;
            this.User_Created = i.User.FullName;

            decimal? Multas = 0;
            decimal? sobrante = 0;
            if (i.InventoryDifference.Any(x => x.Cat_MissingId_FK == 1 || x.Cat_MissingId_FK == 2))
            {
                Multas = i.InventoryDifference
                .Single(x => x.Cat_MissingId_FK == 1)?.ToPay;

                sobrante = i.InventoryDifference
                     .Single(x => x.Cat_MissingId_FK == 2)?.ToPay;
            }


            var conteo = i.InventoryDifference
                .Where(x => x.ToPay < 0 && x.Cat_MissingId_FK == null)
                .Sum(x => x.ToPay);


            decimal arquofin = DifferenceArqueoFin;

            this.ToPayInventory = conteo + (-1 * Multas) - (arquofin < 0 ? -1 * arquofin : 0) + sobrante;

        }
    }
}