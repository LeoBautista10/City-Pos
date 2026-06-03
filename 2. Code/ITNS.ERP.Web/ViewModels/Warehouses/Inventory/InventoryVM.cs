using ITNS.ERP.Localization;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Admin;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Inventory
{
    public class InventoryVM
    {
        public int Id { get; set; }
        public int Folio { get; set; }
        public string FolioS { get; set; }
        public int WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public int TypeInventoryId { get; set; }
        public string TypeInventory { get; set; }
        public DateTime Date { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
        public string User_Created { get; set; }


        public string Division { get; set; }
        public string Zona { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Plaza { get; set; }
        public string Comment { get; set; }

        public List<InventoryArticleVM> LstInventoryArticleVM { get; set; }
        public List<InventoryDifferenceVM> LstInventoryDifferenceVM { get; set; }

        public List<InventorySellerVM> LstInventorySellerVM { get; set; }

        public List<ControlDeskVM> LstControlDeskVM { get; set; }
        public List<ControlDeskVM> LstControlDeskVMByGroup { get; set; }
        public string Estatus { get; set; }

        public List<ArqueoItemVM> LstArqueoItemVM { get; set; }

        public List<ArqueoItemVM> LstArqueoItemFin { get; set; }

        public decimal? WithdrawalArqueoInicio { get; set; }
        public decimal? WithdrawalArqueoFin { get; set; }
        public bool IsMissing { get; set; } = false;

        public HttpPostedFileBase Files { get; set; }
        public HttpPostedFileBase FilesImages { get; set; }

        public List<InventoryFileVM> InventoryFileVM { get; set; }
        public int TabNumber { get; set; }
        public bool ContentFile { get; set; } = false;
        public bool IsMine { get; set; } = false;

        public List<InventoryArticleVM> GroupCounts { get; set; }

        public string AlertMonday { get; set; }
        public string AlertTuesday { get; set; }
        public string AlertWednesday { get; set; }
        public string AlertThursday { get; set; }
        public string AlertFriday { get; set; }
        public string AlertSaturday { get; set; }
        public string AlertSunday { get; set; }
        public decimal? ToPayInventory { get; set; }
        public bool ContainsUserTopay { get; set; } = false;
        public decimal DifferenceArqueoFin { get; set; }
        public string FolioProgramming { get; set; }
        public bool IsChecked { get; set; }
        public decimal? PriceTotalOriginal { get; set; }
        public decimal? MaximumAdjust_Audit { get; set; }
        public IEnumerable<int> UserInCharge { get; set; }
        public List<InventoryArticleVM> SeriesFoundInAnotherWarehouse { get; set; }
        public IEnumerable<int> GroupsAudit { get; set; }
        public List<InventoryDifferenceVM> Multas { get; set; }
        public decimal? CountPices { get; set; }
        public decimal? POSPices { get; set; }
        public decimal? PercentageCompleted { get; set; }
        public InventoryVM(Model.Inventory i, int? CurrentUserId, bool ItsCount = false)
        {

            this.MaximumAdjust_Audit = i.MaximumAdjust_Audit;
            this.Comment = i.PreInventoryPorgram_Inventory?.FirstOrDefault()?.Comment ?? "";

            this.IsMissing = i.InventoryDifference.Any(b => b.Cat_MissingId_FK != null);

            this.ContentFile = i.InventoryFile.Any(file => file.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase));

            this.ContainsUserTopay = i.InventorySellers.Any(topay => topay.Percentage != null);

            ICollection<int> UserInChargeIds = new List<int>();
            if (i.InventorySellers != null)
            {
                foreach (var item in i.InventorySellers)
                    UserInChargeIds.Add(item.UserId_Fk);

            }
            this.UserInCharge = UserInChargeIds;

            this.Id = i.Id;
            if (i.Sys_TypeInventoryId_FK == 5)
            {
                this.FolioS = "2" + i.Warehouse.Code + i.Folio.ToString("D6");
                //this.FolioProgramming = i.PreInventoryPorgram_Inventory?.Select(x => x.PreInventoryProgram.Folio).FirstOrDefault();


                this.FolioProgramming = i.PreInventoryPorgram_Inventory?
                .Select(x => "2" + x.PreInventoryProgram.Warehouse.Code + x.PreInventoryProgram.Folio.ToString("D6") + "-" + x.PreInventorySchedule.Id)
                .FirstOrDefault();

            }
            else
            {
                this.FolioS = "1" + i.Warehouse.Code + i.Folio.ToString("D6");
            }
            this.Folio = i.Folio;

            this.WarehouseId = i.WHS_WarehouseId_FK;
            this.Warehouse = i.Warehouse.Name;
            this.TypeInventoryId = i.Sys_TypeInventoryId_FK;
            this.Date = i.Created_Date;
            this.StatusId = i.Sys_InventoryStatusId_FK;
            this.User_Created = i.User.FullName;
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

            switch (StatusId)
            {
                case 1:
                    this.Status = "Iniciado";
                    break;
                case 2:
                    this.Status = "Conteo 1";
                    break;
                case 3:
                    this.Status = "Conteo 2";
                    break;
                case 4:
                    this.Status = "Conteo 3";
                    break;
                case 5:
                    this.Status = "Conciliado";
                    break;
                case 6:
                    this.Status = "Cancelado";
                    break;
            }

            this.Zona = i.Warehouse.Zone == null ? "" : i.Warehouse.Name;
            this.Division = i.Warehouse.Division == null ? "" : i.Warehouse.Division.Name;
            this.Plaza = i.Warehouse.Plaza == null ? "" : i.Warehouse.Plaza.Name;
            this.City = i.Warehouse.Plaza == null ? "" : i.Warehouse.City == null ? "" : i.Warehouse.City.Name;
            this.State = i.Warehouse.Plaza == null ? "" : i.Warehouse.City == null ? "" : i.Warehouse.City.State == null ? "" : i.Warehouse.City.State.Name;


            List<InventoryArticleVM> LstIventoryArticle = new List<InventoryArticleVM>();

            var inventoryItems = i.InventoryItem.
                                   Where(a => a.SeriesFoundInAnotherWarehouse != true)
                                  .OrderBy(a => a.Warehouse_LotItem_Original?.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                                  .ThenBy(a => a.Warehouse_LotItem_Original?.Folio)
                                  .ToList();


            foreach (var item in inventoryItems.AsParallel())
            {
                if (item.WarehouseItem == null)
                {
                    if (!LstIventoryArticle.Select(a => a.LotItemFolio_Parent).Contains(item.Warehouse_LotItem_Parent.Folio))
                    {
                        LstIventoryArticle.Add(new InventoryArticleVM(item, ItsCount));
                    }
                }
                else
                {
                    LstIventoryArticle.Add(new InventoryArticleVM(item, ItsCount));
                }

            }

            this.SeriesFoundInAnotherWarehouse = i.InventoryItem.
                                   Where(a => a.SeriesFoundInAnotherWarehouse == true)
                                   .Select(a => new InventoryArticleVM()
                                   {
                                       LineProduct = a.WarehouseItem.Article.SubGroup.Group.Name,
                                       IsSerie = true,
                                       LineProduct2 = a.WarehouseItem.Article.SubGroup.Name,
                                       LineProduct3 = a.WarehouseItem.Article.ThirdGroup?.Name,
                                       Article = a.WarehouseItem.Article.Name,
                                       ArticleDescription = a.WarehouseItem.Article.Description,
                                       Code = a.WarehouseItem.Article.Code,
                                       Serie = a.NoSerie,
                                       Warehouse = string.Format("{0} | {1}", a.WarehouseItem.Warehouse.Code, a.WarehouseItem.Warehouse.Name),
                                       Quantity = 1
                                   }).ToList();


            this.LstInventoryArticleVM = LstIventoryArticle;

            this.LstInventoryDifferenceVM = i.InventoryDifference?.Select(InDif => new InventoryDifferenceVM(InDif)).ToList();
            this.LstInventorySellerVM = i.InventorySellers?.Select(InSeller => new InventorySellerVM(InSeller)).ToList();

            switch (this.StatusId)
            {
                case 1:
                    this.Estatus = this.Status;
                    break;
                case 2:
                case 3:
                case 4:
                    this.Estatus = Resource.Count;
                    break;
                case 5:
                    this.Estatus = Resource.Conciliate;
                    break;
                case 6:
                    this.Estatus = this.Status;
                    break;
                case 7:
                    this.Estatus = Resource.Resume;
                    break;
                case 8:
                    this.Estatus = Resource.Authorize;
                    break;
                case 9:
                    this.Estatus = Resource.UploadFiles;
                    break;
                case 10:
                    this.Estatus = Resource.Finalized;
                    break;
                case 11:
                    this.Estatus = Resource.CapturePercentage;
                    break;
                default:
                    this.Estatus = string.Empty;
                    break;
            }




            List<ArqueoItemVM> LstArqueoItem = new List<ArqueoItemVM>();
            i.ArqueosInicio?.ArqueoItem.ToList().ForEach(a => LstArqueoItem.Add(new ArqueoItemVM(a)));
            this.LstArqueoItemVM = LstArqueoItem;

            List<ArqueoItemVM> LstArqueoItemFin = new List<ArqueoItemVM>();
            i.ArqueosFin?.ArqueoItem.ToList().ForEach(a => LstArqueoItemFin.Add(new ArqueoItemVM(a)));
            this.LstArqueoItemFin = LstArqueoItemFin;

            decimal totalMXNSum = LstArqueoItemFin.Sum(item => item.TotalMXN);
            decimal totalSystemSum = LstArqueoItemFin.Sum(item => item.TotalSystem);
            this.DifferenceArqueoFin = totalMXNSum - totalSystemSum;



            this.WithdrawalArqueoInicio = i.ArqueosInicio?.Withdrawal;
            this.WithdrawalArqueoFin = i.ArqueosFin?.Withdrawal;

            this.InventoryFileVM = new List<InventoryFileVM>();

            foreach (var z in i.InventoryFile)
                this.InventoryFileVM.Add(new InventoryFileVM(z));


            this.IsMine = i.InventorySellers.Any(x => x.UserId_Fk == CurrentUserId);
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

            this.PriceTotalOriginal = i.PriceTotalOrginal ?? 0;


            this.CountPices = i.InventoryCount.Sum(x => x.Count1);
            this.POSPices = i.InventoryItem.Sum(x => x.CurrentQuantity);


            if (this.POSPices == 0)
                this.POSPices = 1;


            var percentageCount = (this.CountPices / this.POSPices) * 100;

            this.PercentageCompleted = percentageCount;

            /////para evitar el error de dcontrol desk
            return;

            List<ControlDeskVM> LstControlDesk = new List<ControlDeskVM>();


            var _Result = i.InventoryCount.ToList();

            foreach (var item in _Result)
                LstControlDesk.Add(new ControlDeskVM(item));

            foreach (var item in i.InventoryItem.ToList())
            {
                if (!_Result.Any(a => a.WHS_WarehouseLotItemId_FK == item.WHS_WarehouseLotItem_ParentId_FK && a.Shelf == item.Warehouse_LotItem_Parent.Shelf))
                {
                    if (!LstControlDesk.Select(a => a.LoteItemId).Contains(item.WHS_WarehouseLotItem_ParentId_FK))
                        LstControlDesk.Add(new ControlDeskVM(item));
                }
            }


            this.LstControlDeskVM = LstControlDesk;
            /////
            List<int?> dayIdsList = LstControlDesk
                .Select(a => a.DayId)
                .Distinct()
                .ToList();

            this.LstControlDeskVM = LstControlDesk;



            var dayIdCounts = LstControlDesk
            .GroupBy(a => a.DayId) // Agrupamos por DayId
            .Select(group => new
            {
                DayId = group.Key,
                TotalItems = group.Sum(item => item.CurrentQuantity), // Sumamos el campo Count en cada grupo
                TotalCount = group.Sum(a => a.Count1),
                DAYCREATE = group.FirstOrDefault().DayCreation
            })
            .ToList();

            var percentage = i.Warehouse.Company.CompanyConfigPOS.InventoryDesviationPercentage;
            if (i.Sys_TypeInventoryId_FK == 5)
            {
                foreach (var dayCount in dayIdCounts)
                {


                    int adjustedDayId = 0;
                    int day = 0;
                    // Calcular la diferencia de días entre el día de creación y el lunes
                    int daysOffset = ((int)dayCount.DAYCREATE.DayOfWeek + 6) % 7 + 1;

                    // Ajustar los días de la semana según la diferencia calculada
                    if (dayCount.DayId == null)
                    {
                        adjustedDayId = 1;
                        day = 0 - daysOffset;

                    }
                    else
                    {
                        adjustedDayId = (int)(((dayCount.DayId - 1 + daysOffset) % 7 + 7) % 7);
                        day = (int)dayCount.DayId - daysOffset;
                    }





                    switch (dayCount.DayId)
                    {
                        case 7: // Domingo
                            this.AlertSunday = ActivateWarn(dayCount.DAYCREATE.AddDays(day), dayCount.TotalItems, dayCount.TotalCount, percentage, i.Sys_InventoryStatusId_FK);
                            break;
                        case 1: // Lunes
                            this.AlertMonday = ActivateWarn(dayCount.DAYCREATE.AddDays(day), dayCount.TotalItems, dayCount.TotalCount, percentage, i.Sys_InventoryStatusId_FK);
                            break;
                        case 2: // Martes
                            this.AlertTuesday = ActivateWarn(dayCount.DAYCREATE.AddDays(day), dayCount.TotalItems, dayCount.TotalCount, percentage, i.Sys_InventoryStatusId_FK);
                            break;
                        case 3: // Miércoles
                            this.AlertWednesday = ActivateWarn(dayCount.DAYCREATE.AddDays(day), dayCount.TotalItems, dayCount.TotalCount, percentage, i.Sys_InventoryStatusId_FK);
                            break;
                        case 4: // Jueves
                            this.AlertThursday = ActivateWarn(dayCount.DAYCREATE.AddDays(day), dayCount.TotalItems, dayCount.TotalCount, percentage, i.Sys_InventoryStatusId_FK);
                            break;
                        case 5: // Viernes
                            this.AlertFriday = ActivateWarn(dayCount.DAYCREATE.AddDays(day), dayCount.TotalItems, dayCount.TotalCount, percentage, i.Sys_InventoryStatusId_FK);
                            break;
                        case 6: // Sábado
                            this.AlertSaturday = ActivateWarn(dayCount.DAYCREATE.AddDays(day), dayCount.TotalItems, dayCount.TotalCount, percentage, i.Sys_InventoryStatusId_FK);
                            break;
                        default:
                            break;
                    }







                }
            }












            ///////////////////////////




        }

        public InventoryVM(Model.Inventory i)
        {
            this.MaximumAdjust_Audit = i.MaximumAdjust_Audit;
            this.Comment = i.PreInventoryPorgram_Inventory?.FirstOrDefault()?.Comment ?? "";
            this.IsMissing = i.InventoryDifference.Any(b => b.Cat_MissingId_FK != null);
            this.ContentFile = i.InventoryFile.Any(file => file.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase));
            this.ContainsUserTopay = i.InventorySellers.Any(topay => topay.Percentage != null);

            if (i.InventorySellers.Any())
                this.UserInCharge = i.InventorySellers.Select(a => a.UserId_Fk).ToList();

            this.Id = i.Id;
            if (i.Sys_TypeInventoryId_FK == 5)
            {
                this.FolioS = "2" + i.Warehouse.Code + i.Folio.ToString("D6");
                this.FolioProgramming = i.PreInventoryPorgram_Inventory?
                .Select(x => "2" + x.PreInventoryProgram.Warehouse.Code + x.PreInventoryProgram.Folio.ToString("D6") + "-" + x.PreInventorySchedule.Id)
                .FirstOrDefault();
            }
            else
                this.FolioS = "1" + i.Warehouse.Code + i.Folio.ToString("D6");

            this.Folio = i.Folio;

            this.WarehouseId = i.WHS_WarehouseId_FK;
            this.Warehouse = i.Warehouse.Name;
            this.TypeInventoryId = i.Sys_TypeInventoryId_FK;
            this.Date = i.Created_Date;
            this.StatusId = i.Sys_InventoryStatusId_FK;
            this.User_Created = i.User.FullName;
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

            switch (StatusId)
            {
                case 1:
                    this.Status = "Iniciado";
                    break;
                case 2:
                    this.Status = "Conteo 1";
                    break;
                case 3:
                    this.Status = "Conteo 2";
                    break;
                case 4:
                    this.Status = "Conteo 3";
                    break;
                case 5:
                    this.Status = "Conciliado";
                    break;
                case 6:
                    this.Status = "Cancelado";
                    break;
            }

            this.Zona = i.Warehouse?.Zone?.Name;
            this.Division = i.Warehouse?.Division?.Name;
            this.Plaza = i.Warehouse.Plaza?.Name;
            this.City = i.Warehouse?.City?.Name;
            this.State = i.Warehouse?.City?.State?.Name;

            this.LstInventoryArticleVM = i.InventoryItem.Where(a => a.SeriesFoundInAnotherWarehouse != true)
                                                        .Select(a => new InventoryArticleVM(a, false))
                                                        .ToList();



            this.SeriesFoundInAnotherWarehouse = i.InventoryItem.
                                   Where(a => a.SeriesFoundInAnotherWarehouse == true)
                                   .Select(a => new InventoryArticleVM()
                                   {
                                       LineProduct = a.WarehouseItem.Article.SubGroup.Group.Name,
                                       IsSerie = true,
                                       LineProduct2 = a.WarehouseItem.Article.SubGroup.Name,
                                       LineProduct3 = a.WarehouseItem.Article.ThirdGroup?.Name,
                                       Article = a.WarehouseItem.Article.Name,
                                       ArticleDescription = a.WarehouseItem.Article.Description,
                                       Code = a.WarehouseItem.Article.Code,
                                       Serie = a.NoSerie,
                                       Warehouse = string.Format("{0} | {1}", a.WarehouseItem.Warehouse.Code, a.WarehouseItem.Warehouse.Name),
                                       Quantity = 1
                                   }).ToList();

            this.LstInventoryDifferenceVM = i.InventoryDifference?.Select(InDif => new InventoryDifferenceVM(InDif)).ToList();
            this.LstInventorySellerVM = i.InventorySellers?.Select(InSeller => new InventorySellerVM(InSeller)).ToList();

            switch (this.StatusId)
            {
                case 1:
                    this.Estatus = this.Status;
                    break;
                case 2:
                case 3:
                case 4:
                    this.Estatus = Resource.Count;
                    break;
                case 5:
                    this.Estatus = Resource.Conciliate;
                    break;
                case 6:
                    this.Estatus = this.Status;
                    break;
                case 7:
                    this.Estatus = Resource.Resume;
                    break;
                case 8:
                    this.Estatus = Resource.Authorize;
                    break;
                case 9:
                    this.Estatus = Resource.UploadFiles;
                    break;
                case 10:
                    this.Estatus = Resource.Finalized;
                    break;
                case 11:
                    this.Estatus = Resource.CapturePercentage;
                    break;
                default:
                    this.Estatus = string.Empty;
                    break;
            }

            List<ArqueoItemVM> LstArqueoItem = new List<ArqueoItemVM>();
            i.ArqueosInicio?.ArqueoItem.ToList().ForEach(a => LstArqueoItem.Add(new ArqueoItemVM(a)));
            this.LstArqueoItemVM = LstArqueoItem;

            List<ArqueoItemVM> LstArqueoItemFin = new List<ArqueoItemVM>();
            i.ArqueosFin?.ArqueoItem.ToList().ForEach(a => LstArqueoItemFin.Add(new ArqueoItemVM(a)));
            this.LstArqueoItemFin = LstArqueoItemFin;

            decimal totalMXNSum = LstArqueoItemFin.Sum(item => item.TotalMXN);
            decimal totalSystemSum = LstArqueoItemFin.Sum(item => item.TotalSystem);
            this.DifferenceArqueoFin = totalMXNSum - totalSystemSum;



            this.WithdrawalArqueoInicio = i.ArqueosInicio?.Withdrawal;
            this.WithdrawalArqueoFin = i.ArqueosFin?.Withdrawal;

            this.InventoryFileVM = new List<InventoryFileVM>();

            foreach (var z in i.InventoryFile)
                this.InventoryFileVM.Add(new InventoryFileVM(z));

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

            this.PriceTotalOriginal = i.PriceTotalOrginal ?? 0;
            this.Multas = i.InventoryDifference.Where(a => a.Cat_MissingId_FK != null)
                .ToList()
                .Select(a => new InventoryDifferenceVM(a)).ToList();
        }

        public InventoryVM(Model.Inventory i, string CKT, int V2)
        {
            this.MaximumAdjust_Audit = i.MaximumAdjust_Audit;
            this.Comment = i.PreInventoryPorgram_Inventory?.FirstOrDefault()?.Comment ?? "";
            this.IsMissing = i.InventoryDifference.Any(b => b.Cat_MissingId_FK != null);
            this.ContentFile = i.InventoryFile.Any(file => file.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase));
            this.ContainsUserTopay = i.InventorySellers.Any(topay => topay.Percentage != null);

            if (i.InventorySellers.Any())
                this.UserInCharge = i.InventorySellers.Select(a => a.UserId_Fk).ToList();

            this.Id = i.Id;
            if (i.Sys_TypeInventoryId_FK == 5)
            {
                this.FolioS = "2" + i.Warehouse.Code + i.Folio.ToString("D6");
                this.FolioProgramming = i.PreInventoryPorgram_Inventory?
                .Select(x => "2" + x.PreInventoryProgram.Warehouse.Code + x.PreInventoryProgram.Folio.ToString("D6") + "-" + x.PreInventorySchedule.Id)
                .FirstOrDefault();
            }
            else
                this.FolioS = "1" + i.Warehouse.Code + i.Folio.ToString("D6");

            this.Folio = i.Folio;

            this.WarehouseId = i.WHS_WarehouseId_FK;
            this.Warehouse = i.Warehouse.Name;
            this.TypeInventoryId = i.Sys_TypeInventoryId_FK;
            this.Date = i.Created_Date;
            this.StatusId = i.Sys_InventoryStatusId_FK;
            this.User_Created = i.User.FullName;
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



            this.Zona = i.Warehouse?.Zone?.Name;
            this.Division = i.Warehouse?.Division?.Name;
            this.Plaza = i.Warehouse.Plaza?.Name;
            this.City = i.Warehouse?.City?.Name;
            this.State = i.Warehouse?.City?.State?.Name;





            this.SeriesFoundInAnotherWarehouse = i.InventoryItem.
                                   Where(a => a.SeriesFoundInAnotherWarehouse == true)
                                   .Select(a => new InventoryArticleVM()
                                   {
                                       LineProduct = a.WarehouseItem.Article.SubGroup.Group.Name,
                                       IsSerie = true,
                                       LineProduct2 = a.WarehouseItem.Article.SubGroup.Name,
                                       LineProduct3 = a.WarehouseItem.Article.ThirdGroup?.Name,
                                       Article = a.WarehouseItem.Article.Name,
                                       ArticleDescription = a.WarehouseItem.Article.Description,
                                       Code = a.WarehouseItem.Article.Code,
                                       Serie = a.NoSerie,
                                       Warehouse = string.Format("{0} | {1}", a.WarehouseItem.Warehouse.Code, a.WarehouseItem.Warehouse.Name),
                                       Quantity = 1
                                   }).ToList();

            this.LstInventoryDifferenceVM = i.InventoryDifference?.Select(difference => new InventoryDifferenceVM(difference)).ToList();
            this.LstInventorySellerVM = i.InventorySellers?.Select(seller => new InventorySellerVM(seller)).ToList();

            switch (this.StatusId)
            {
                case 1:
                    this.Estatus = this.Status;
                    break;
                case 2:
                    this.Estatus = Resource.Count;
                    break;
                case 3:
                case 4:
                    this.Estatus = Resource.Count + " 2";
                    break;
                case 5:
                    this.Estatus = Resource.Conciliate;
                    break;
                case 6:
                    this.Estatus = this.Status;
                    break;
                case 7:
                    this.Estatus = Resource.Resume;
                    break;
                case 8:
                    this.Estatus = Resource.Authorize;
                    break;
                case 9:
                    this.Estatus = Resource.UploadFiles;
                    break;
                case 10:
                    this.Estatus = Resource.Finalized;
                    break;
                case 11:
                    this.Estatus = Resource.CapturePercentage;
                    break;
                case 12:
                    this.Estatus = "Capturando multas";
                    break;
                default:
                    this.Estatus = string.Empty;
                    break;
            }

            List<ArqueoItemVM> LstArqueoItem = new List<ArqueoItemVM>();
            i.ArqueosInicio?.ArqueoItem.ToList().ForEach(a => LstArqueoItem.Add(new ArqueoItemVM(a)));
            this.LstArqueoItemVM = LstArqueoItem;

            List<ArqueoItemVM> LstArqueoItemFin = new List<ArqueoItemVM>();
            i.ArqueosFin?.ArqueoItem.ToList().ForEach(a => LstArqueoItemFin.Add(new ArqueoItemVM(a)));
            this.LstArqueoItemFin = LstArqueoItemFin;

            decimal totalMXNSum = LstArqueoItemFin.Sum(item => item.TotalMXN);
            decimal totalSystemSum = LstArqueoItemFin.Sum(item => item.TotalSystem);
            this.DifferenceArqueoFin = totalMXNSum - totalSystemSum;



            this.WithdrawalArqueoInicio = i.ArqueosInicio?.Withdrawal;
            this.WithdrawalArqueoFin = i.ArqueosFin?.Withdrawal;

            this.InventoryFileVM = new List<InventoryFileVM>();

            foreach (var z in i.InventoryFile)
                this.InventoryFileVM.Add(new InventoryFileVM(z));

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

            this.PriceTotalOriginal = i.PriceTotalOrginal ?? 0;
            this.Multas = i.InventoryDifference.Where(a => a.Cat_MissingId_FK != null)
                .ToList()
                .Select(a => new InventoryDifferenceVM(a)).ToList();
        }

        public InventoryVM(Model.Inventory i, int? CurrentUserId, int Index)
        {

            this.Comment = i.PreInventoryPorgram_Inventory?.FirstOrDefault()?.Comment ?? "";

            this.IsMissing = i.InventoryDifference.Any(b => b.Cat_MissingId_FK != null);

            this.ContentFile = i.InventoryFile.Any(file => file.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase));

            this.ContainsUserTopay = i.InventorySellers.Any(topay => topay.Percentage != null);

            ICollection<int> UserInChargeIds = new List<int>();
            if (i.InventorySellers != null)
            {
                foreach (var item in i.InventorySellers)
                    UserInChargeIds.Add(item.UserId_Fk);

            }
            this.UserInCharge = UserInChargeIds;

            this.Id = i.Id;
            if (i.Sys_TypeInventoryId_FK == 5)
            {
                this.FolioS = "2" + i.Warehouse.Code + i.Folio.ToString("D6");
                //this.FolioProgramming = i.PreInventoryPorgram_Inventory?.Select(x => x.PreInventoryProgram.Folio).FirstOrDefault();


                this.FolioProgramming = i.PreInventoryPorgram_Inventory?
                .Select(x => "2" + x.PreInventoryProgram.Warehouse.Code + x.PreInventoryProgram.Folio.ToString("D6") + "-" + x.PreInventorySchedule.Id)
                .FirstOrDefault();

            }
            else
            {
                this.FolioS = "1" + i.Warehouse.Code + i.Folio.ToString("D6");
            }
            this.Folio = i.Folio;

            this.WarehouseId = i.WHS_WarehouseId_FK;
            this.Warehouse = i.Warehouse.Name;
            this.TypeInventoryId = i.Sys_TypeInventoryId_FK;
            this.Date = i.Created_Date;
            this.StatusId = i.Sys_InventoryStatusId_FK;
            this.User_Created = i.User.FullName;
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

            switch (StatusId)
            {
                case 1:
                    this.Status = "Iniciado";
                    break;
                case 2:
                    this.Status = "Conteo 1";
                    break;
                case 3:
                    this.Status = "Conteo 2";
                    break;
                case 4:
                    this.Status = "Conteo 3";
                    break;
                case 5:
                    this.Status = "Conciliado";
                    break;
                case 6:
                    this.Status = "Cancelado";
                    break;
            }

            this.Zona = i.Warehouse.Zone == null ? "" : i.Warehouse.Name;
            this.Division = i.Warehouse.Division == null ? "" : i.Warehouse.Division.Name;
            this.Plaza = i.Warehouse.Plaza == null ? "" : i.Warehouse.Plaza.Name;
            this.City = i.Warehouse.Plaza == null ? "" : i.Warehouse.City == null ? "" : i.Warehouse.City.Name;
            this.State = i.Warehouse.Plaza == null ? "" : i.Warehouse.City == null ? "" : i.Warehouse.City.State == null ? "" : i.Warehouse.City.State.Name;

            switch (this.StatusId)
            {
                case 1:
                    this.Estatus = this.Status;
                    break;
                case 2:
                case 3:
                case 4:
                    this.Estatus = Resource.Count;
                    break;
                case 5:
                    this.Estatus = Resource.Conciliate;
                    break;
                case 6:
                    this.Estatus = this.Status;
                    break;
                case 7:
                    this.Estatus = Resource.Resume;
                    break;
                case 8:
                    this.Estatus = Resource.Authorize;
                    break;
                case 9:
                    this.Estatus = Resource.UploadFiles;
                    break;
                case 10:
                    this.Estatus = Resource.Finalized;
                    break;
                case 11:
                    this.Estatus = Resource.CapturePercentage;
                    break;
                default:
                    this.Estatus = string.Empty;
                    break;
            }

            this.IsMine = i.InventorySellers.Any(x => x.UserId_Fk == CurrentUserId);

            /////para evitar el error de dcontrol desk
            return;

        }
        private string ActivateWarn(DateTime DAYCREATE, decimal TotalItem, decimal? TotalCount, decimal Percentage, int status)
        {
            DateTime today = DateTime.Now;




            //DateTime today = new   DateTime(2024,3,27);
            if (!(status == 1 || status == 2))
            {
                //if (TotalCount == 0)
                decimal seventyPercentOfTotalItem = 0.7m * TotalItem;

                if (TotalCount == null || TotalCount < seventyPercentOfTotalItem)
                    return "alert-danger";

                decimal differencePercentage;
                if (TotalCount == 0 || TotalCount == null)
                {
                    differencePercentage = 100;
                }
                else
                {
                    differencePercentage = ((TotalCount.Value - TotalItem) / TotalCount.Value) * 100;
                }


                // Verificar si la diferencia es menor al 3%
                if (Math.Abs(differencePercentage) <= Percentage)
                    return "alert-success";
                else
                    return "alert-warning"; // Diferencia mayor al 3%, mostrar alerta de peligro (rojo fuerte)
            }
            else
            {

                if (DAYCREATE < today || TotalCount != 0)
                {

                    //if (TotalCount == 0)
                    decimal seventyPercentOfTotalItem = 0.7m * TotalItem;

                    if (TotalCount == null || TotalCount < seventyPercentOfTotalItem)
                        return "alert-danger";

                    decimal differencePercentage;
                    if (TotalCount == 0 || TotalCount == null)
                    {
                        differencePercentage = 100;
                    }
                    else
                    {
                        differencePercentage = ((TotalCount.Value - TotalItem) / TotalCount.Value) * 100;
                    }


                    // Verificar si la diferencia es menor al 3%
                    if (Math.Abs(differencePercentage) <= Percentage)
                        return "alert-success";
                    else
                        return "alert-warning"; // Diferencia mayor al 3%, mostrar alerta de peligro (rojo fuerte)
                }
            }




            //if (TotalItem == TotalCount)
            //    return "alert-success"; 

            return "";
        }






        public InventoryVM() { }



    }
    public class ReportInventoryVM
    {
        public ReportInventoryVM() { }
        public DateTime DayWeek { get; set; }
        public List<InventoryVM> Inventory { get; set; }
    }
}