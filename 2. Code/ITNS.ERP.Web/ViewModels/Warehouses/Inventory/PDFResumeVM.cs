using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using ITNS.ERP.Web.ViewModels.Warehouses.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels
{
    public class PDFResumeVM : InventoryVM
    {
        
        public string CompanyName { get; set; }
        public bool Img { get; set; }
        public string DateFirstArqueo { get; set; }
        public string DateSecondArqueo { get; set; }
        public string InventoryType { get; set; }
        public string CompanyRFC { get; set; }
        public PDFResumeVM() { }
        public PDFResumeVM(Inventory i)
        {
           
            this.CompanyName =string.Format( "{0}",i.Warehouse.Company.LegalName );
            this.IsMissing = i.InventoryDifference.Any(b => b.Cat_MissingId_FK != null);
            this.CompanyRFC = i.Warehouse.Company.RFC;
            this.Id = i.Id;
            this.Folio = i.Folio;
            this.FolioS = "1" + i.Warehouse.Code + i.Folio.ToString("D6");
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
            LstIventoryArticle=i.InventoryItem.Select(InArt => new InventoryArticleVM(InArt))
                                               .ToList();
            this.LstInventoryArticleVM = LstIventoryArticle;

            // Aplicar las condiciones del controlador
            var inventoryItems = i.InventoryItem
                                    .OrderBy(a => a.Warehouse_LotItem_Original?.Warehouse_Lot.WarehouseItem?.Cat_ArticleId_FK)
                                    .ThenBy(a => a.Warehouse_LotItem_Original?.Folio)
                                    //.Where(a => a.CurrentQuantity > 0)
                                    .ToList();
            if (inventoryItems != null)
            {
                foreach (var item in inventoryItems)
                {
                    // Comprueba si LotItemFolio_Parent es null antes de intentar acceder a su valor
                    int? lotItemFolioParent = LstIventoryArticle.Select(a => a.LotItemFolio_Parent).FirstOrDefault();
                    if (!lotItemFolioParent.HasValue || !lotItemFolioParent.Value.Equals(item.Warehouse_LotItem_Parent?.Folio))
                    {
                        this.LstInventoryArticleVM.Add(new InventoryArticleVM(item));
                    }
                }
            }




            List<InventoryDifferenceVM> LstInventoryDifference = i.InventoryDifference.Select(InDif => new InventoryDifferenceVM(InDif))
                                                                                      .ToList();
            this.LstInventoryDifferenceVM = LstInventoryDifference;





            List<InventorySellerVM> LstInventorySeller = i.InventorySellers.Select(a=>new InventorySellerVM(a))
                                                                            .ToList(); 
            this.LstInventorySellerVM = LstInventorySeller;
            //List<ControlDeskVM> LstControlDesk = new List<ControlDeskVM>();


            var _Result = i.InventoryCount.ToList();

            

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
                    this.Estatus = this.Status;
                    break;
                case 6:
                    this.Estatus = this.Status;
                    break;
                case 7:
                    this.Estatus = Resource.Resume;
                    break;
                case 8:
                    this.Estatus = Resource.Authorized;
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


            this.WithdrawalArqueoInicio = i.ArqueosInicio?.Withdrawal;
            this.WithdrawalArqueoFin = i.ArqueosFin?.Withdrawal;

            this.DateFirstArqueo = i.ArqueosInicio?.Created_Date.ToString("yyyy-MM-dd HH:mm:ss");

            this.DateSecondArqueo = i.ArqueosFin?.Created_Date.ToString("yyyy-MM-dd HH:mm:ss");

            this.InventoryType = i.TypeInventory.Name;
            this.FolioProgramming = "";//i.PreInventoryPorgram_Inventory?.Select(x => x.PreInventoryProgram.Folio).FirstOrDefault();


            List<InventoryArticleVM> LstIventoryArticles = new List<InventoryArticleVM>();
            foreach (var item in inventoryItems)
            {
                if (item.WarehouseItem == null)
                {
                    if (!LstIventoryArticles.Select(a => a.LotItemFolio_Parent).Contains(item.Warehouse_LotItem_Parent.Folio))
                    {
                        LstIventoryArticles.Add(new InventoryArticleVM(item, true));
                    }
                }
                else
                {
                    LstIventoryArticles.Add(new InventoryArticleVM(item, true));
                }

            }
            this.LstInventoryArticleVM = LstIventoryArticles;
        }
    }
}