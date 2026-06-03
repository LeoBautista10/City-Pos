using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Catalogs;
using ITNS.ERP.Web.ViewModels.Purchases.ReceptionsManifiesto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.Receptions
{
    public class ReceptionItemVM
    {
        public int ReceptionItemId { get; set; }
        public int PurchaseOrderItemId { get; set; }
        public decimal UnitCost { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public int? GroupId { get; set; }
        public int? SubgroupId { get; set; }
        public decimal Quantity { get; set; }
        public decimal ToDeliver { get; set; }
        public decimal Delivered { get; set; }
        public decimal? ToReceive { get; set; }
        public string Shelf { get; set; }

        public bool Inventory { get; set; }
        public bool Serialized { get; set; }
        public bool LotProvider { get; set; }
        public bool Expire { get; set; }
        public bool Packaging { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? PackingDate { get; set; }
        public int Folio { get; set; }
        public int Lot { get; set; }
        public string Observations { get; set; }
        public string NoSerie { get; set; }
        public string IMEI2 { get; set; }

        public bool ArticleService { get; set; }
        public bool Ubication { get; set; }
        public int? UnitOfMeasureConversionId { get; set; }
        public string UnitOfMeasureConversion { get; set; }
        public decimal? ReceivedInCurrentUnitOfMeasure { get; set; }

        public bool PossibleToCancel { get; set; }
        public decimal? BoxAverageWeight { get; set; }
        public List<HttpPostedFileBase> File { get; set; }//inspeccion

        public List<HttpPostedFileBase> FileQuality { get; set; }
        public List<HttpPostedFileBase> FileOrigin { get; set; }
        public List<string> fileURL { get; set; }
        public List<string> fileURLQA { get; set; }
        public List<string> fileURLOR { get; set; }

        public decimal? BoxWt { get; set; }
        public decimal? PalletWt { get; set; }
        public decimal? Return { get; set; }
        public DateTime? Created { get; set; }
        public string Ticket { get; set; }
        public string TicketDate { get; set; } // Nueva propiedad
        public int? ExpitrationDay { get; set; }
        public List<ReceptionItemManfiestoVM> LstItemManifiesto { get; set; }
        public string ItemBarCode { get; set; }
        public StandarLabels? TypeLabel { get; set; }
        public decimal? SurplusQuantity { get; set; }
        public int? QuantityCases { get; set; }
        public List<ReceptionItemBarcodeDataVM> ItemBarcodeData { get; set; }
        public ReceptionItemVM(PurchaseOrderItem poi)
        {
            
            this.PurchaseOrderItemId = poi.Id;
            this.ArticleId = poi.Cat_ArticleId_FK.Value;
            this.Article = string.Format("{0} | {1} | {2}", poi.Article.Code, (poi.PurchaseOrder.ArticleService == false ? poi.DescriptionService : poi.Article.Name), poi.Article.UnitOfMeasure.Name);

            this.TypeLabel = poi.Article.StandarLabels;

            this.ItemBarCode = poi.Article.UPC;

            if (this.TypeLabel == StandarLabels.GS1128 && poi.Article.ItemBarcodes.Any())
                this.ItemBarCode +=" "+string.Join(" ", poi.Article.ItemBarcodes.Select(a => a.BarCodesFromProviders.Code));
            




            if (poi.PurchaseOrder.Company.CompanySystemAlteration.Branch)
                this.Article = poi.Article.GetFullName_POS;
            

            decimal ExchangeRate = 0;

            if (poi.PurchaseOrder.PPInvoiceOC.Count > 0 && poi.PurchaseOrder.PPInvoiceOC.Any(a=>!a.PPInvoice.Complement && !a.PPInvoice.Advance))
            {
                if (poi.PurchaseOrder.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.CreditNote).FirstOrDefault().PPInvoice.WinLostHistoryItem.Count == 0)
                    ExchangeRate = poi.PurchaseOrder.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance  && !a.PPInvoice.CreditNote).FirstOrDefault().PPInvoice.Rate;
                else
                    ExchangeRate = poi.PurchaseOrder.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && !a.PPInvoice.Advance && !a.PPInvoice.CreditNote).FirstOrDefault().PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
            }
            else
                ExchangeRate = poi.PurchaseOrder.Quotation.Currency.ExchangeRate;


            if (poi.PurchaseOrder.PPInvoiceOC.Count > 0)
                this.UnitCost = poi.UnitCost * ExchangeRate;
            else
                this.UnitCost = poi.UnitCost * poi.PurchaseOrder.Quotation.Currency.ExchangeRate;  

            if (poi.Article.Serialized && !poi.PurchaseOrder.Company.CompanySystemAlteration.Branch)
            {
                this.Quantity = 1;
                this.ToDeliver = 1;
                this.Delivered = 0;
            }
            else
            {
                this.Quantity = poi.Quantity;
                this.ToDeliver = poi.CurrentQuantity;
                this.Delivered = poi.Quantity - poi.CurrentQuantity;
            }

            this.Serialized = poi.Article.Serialized;
            this.LotProvider = poi.Article.LotProvider;
            this.Inventory = poi.Article.Inventory;
            this.Expire = poi.Article.Expire;
            this.Packaging = poi.Article.Packaging;

            if (poi.PurchaseOrder.ArticleService)
                this.Shelf = "A1";
            else
                this.Shelf = "";

            this.ArticleService = poi.PurchaseOrder.ArticleService;
            this.Ubication = poi.PurchaseOrder.Warehouse.Ubication;

            this.UnitOfMeasureConversionId = poi.UnitOfMeasureConversionId_FK;
            this.UnitOfMeasureConversion = poi.UnitOfMeasureConversion == null ? poi.Article.UnitOfMeasure.Code : poi.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
            this.ExpitrationDay = poi.Article.ExpirationDays;
        }

        public ReceptionItemVM(PurchaseOrderItem poi, bool Manifiesto)
        {
            this.PurchaseOrderItemId = poi.Id;
            this.ArticleId = poi.Cat_ArticleId_FK.Value;
            this.Article = string.Format("{0} | {1} | {2}", poi.Article.Code,  poi.Article.Name,  poi.Article.UnitOfMeasure.Code);
            this.SubgroupId = poi.Article.Cat_SubgroupId_FK;
            this.GroupId = poi.Article.SubGroup.Cat_GroupId_FK;
            this.ToDeliver = poi.Quantity;
        }


        public ReceptionItemVM(ReceptionItem ri)
        {
            
            this.ReceptionItemId = ri.Id;
            this.PurchaseOrderItemId = ri.PO_PurchaseOrderItemId_FK;
            this.ArticleId = ri.PurchaseOrderItem.Cat_ArticleId_FK.Value;
            this.Article = string.Format("{0} | {1} | {2}", ri.PurchaseOrderItem.Article.Code, ri.PurchaseOrderItem.Article.Name, ri.PurchaseOrderItem.Article.UnitOfMeasure.Name);
            this.Return = ri.Return;
            this.TypeLabel = ri.PurchaseOrderItem.Article.StandarLabels;

            if (this.TypeLabel == StandarLabels.GS1128)
                this.ItemBarCode = ri.PurchaseOrderItem.Article.UPC;

            this.TypeLabel = ri.PurchaseOrderItem.Article.StandarLabels;

            this.ItemBarCode = ri.PurchaseOrderItem.Article.UPC;

            if (this.TypeLabel == StandarLabels.GS1128 && ri.PurchaseOrderItem.Article.ItemBarcodes.Any())
                this.ItemBarCode += " " + string.Join(" ", ri.PurchaseOrderItem.Article.ItemBarcodes.Select(a => a.BarCodesFromProviders.Code));




            if (ri.PurchaseOrderItem.PurchaseOrder.Company.CompanySystemAlteration.Branch)
                this.Article = ri.PurchaseOrderItem.Article.GetFullName_POS;
            
            this.Serialized = ri.PurchaseOrderItem.Article.Serialized;
            this.LotProvider = ri.PurchaseOrderItem.Article.LotProvider;
            this.Packaging = ri.PurchaseOrderItem.Article.Packaging;

            this.Quantity = ri.PurchaseOrderItem.Quantity;
            this.ToDeliver = ri.ToDeliver;
            this.Delivered = ri.Delivered;
            this.ToReceive = ri.ToReceive;
            this.Created = ri.Created_Date;
            if (ri.WHS_WarehouseLotItemId_FK != null)
            {
                this.Lot = ri.Warehouse_LotItem.Warehouse_Lot.Lot;
                this.Folio = ri.Warehouse_LotItem.Folio;
                this.ExpireDate = ri.Warehouse_LotItem.ExpireDate;
                this.PackingDate = ri.Warehouse_LotItem.PackingDate;
                this.Shelf = ri.Warehouse_LotItem.Shelf;

                if (ri.Warehouse_LotItem.ExpireDate != null)
                    this.Expire = true;

               
                this.fileURL = new List<string>();

                if (ri.ReceptionFile != null && ri.ReceptionFile.Any())
                {
                    var files = ri.ReceptionFile
                        .Where(w => w.Active == true && w.Type == Model.System.enums.Receptions.Reception_FilesType.Inspection)
                        .ToList();

                    foreach (var f in files)
                    {
                        fileURL.Add("/" + ri.Reception.Folio + "/" + f.Name);
                    }
                }



                this.fileURLQA = new List<string>();

                if (ri.ReceptionFile != null && ri.ReceptionFile.Any())
                {
                    var files = ri.ReceptionFile
                        .Where(w => w.Active == true && w.Type == Model.System.enums.Receptions.Reception_FilesType.Quality)
                        .ToList();

                    foreach (var f in files)
                    {
                        fileURLQA.Add("/" + ri.Reception.Folio + "/" + f.Name);
                    }
                }



                this.fileURLOR = new List<string>();

                if (ri.ReceptionFile != null && ri.ReceptionFile.Any())
                {
                    var files = ri.ReceptionFile
                        .Where(w => w.Active == true && w.Type == Model.System.enums.Receptions.Reception_FilesType.Origin)
                        .ToList();

                    foreach (var f in files)
                    {
                        fileURLOR.Add("/" + ri.Reception.Folio + "/" + f.Name);
                    }
                }
              




            }

            this.Observations = ri.Observations;
            if(!string.IsNullOrEmpty(ri.NoSerialized))
                this.NoSerie = ri.NoSerialized.Trim();
            this.UnitOfMeasureConversion = ri.UnitOfMeasureConversion == null ? ri.PurchaseOrderItem.Article.UnitOfMeasure.Code : ri.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;

            List<ReceptionFileVM> LstF = new List<ReceptionFileVM>();
            ri.ReceptionFile.ToList().ForEach(file => LstF.Add(new ReceptionFileVM(file)));


            if (ri.PurchaseOrderItem.PurchaseOrder.IsManifiesto)
            {
                this.LstItemManifiesto = new List<ReceptionItemManfiestoVM>();
                ri.ReceptionItemManifiesto.ToList().ForEach(manifiesto => LstItemManifiesto.Add(new ReceptionItemManfiestoVM(manifiesto)));
            }

            if (ri.Warehouse_LotItem != null)
            {
                var (tickets, fechasTickets) = GetTicketsFromFinishedLots(ri.Warehouse_LotItem);

                this.Ticket = string.Join(", ", tickets);
                this.TicketDate = string.Join(", ", fechasTickets.Select(f => f.ToString("dd/MM/yyyy")));
            }


            this.ExpitrationDay = ri.PurchaseOrderItem.Article.ExpirationDays;
            this.ItemBarcodeData = ri.ReceptionItem_DataLabel?.Select(a => new ReceptionItemBarcodeDataVM(a)).ToList();
            this.BoxAverageWeight = ri.Warehouse_LotItem?.BoxAverangeWeight;

            if (ri.PurchaseOrderItem.PurchaseOrder.Company.CompanySystemAlteration.RequiredBoxesAtRecepcion)
            {
                this.QuantityCases = ri.QtyCases;
            }
            else
            {
                if (this.BoxAverageWeight > 0)
                {
                    if (ri.PurchaseOrderItem.Article.Cat_UnitOfMeasureId_FK != ri.UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK)
                    {
                        this.QuantityCases = (int)ri.ToReceive;
                        this.ToReceive = decimal.Round((ri.ToReceive * this.BoxAverageWeight.Value), 2);
                    }
                    else
                    {
                        this.QuantityCases = (int)(ri.ToReceive / this.BoxAverageWeight.Value);
                    }
                }

            }

            this.ExpireDate = ri.ExpirationDate;
            this.PackingDate = ri.PackingDate;
            this.Expire = ri.PurchaseOrderItem.Article.Expire;
           
        }




        public ReceptionItemVM() { }



        private List<Warehouse_LotItem> GetChildrens(Warehouse_LotItem lotItem)
        {
            List<Warehouse_LotItem> result = new List<Warehouse_LotItem> { lotItem };

            if (lotItem.Warehouse_LotItem_Children != null && lotItem.Warehouse_LotItem_Children.Any())
            {
                foreach (var child in lotItem.Warehouse_LotItem_Children)
                {
                    result.AddRange(GetChildrens(child));
                }
            }

            return result;
        }

        private (List<string> Tickets, List<DateTime> Fechas) GetTicketsFromFinishedLots(Warehouse_LotItem lotItem)
        {
            var allLots = GetChildrens(lotItem);

            var finishedLots = allLots
                .Where(l => l.Finished == true && l.CurrentQuantity == 0)
                .ToList();

            var ticketInfo = finishedLots
                .SelectMany(l => l.Warehouse_Historical)
                .Where(h => h.Sys_HistoricalTypeMovementId_FK == 20 && !string.IsNullOrEmpty(h.ExtraInfo))
                .Select(h => new
                {
                    Ticket = h.ExtraInfo,
                    Fecha = h.Created_Date 
        })
                .Distinct()
                .ToList();

            if (lotItem.Warehouse_Lot.WarehouseItem.Article.Serialized)
            {
                var ultimo = ticketInfo
                    .OrderBy(t => t.Fecha)
                    .LastOrDefault();

                if (ultimo != null)
                    return (new List<string> { ultimo.Ticket }, new List<DateTime> { ultimo.Fecha });
                else
                    return (new List<string>(), new List<DateTime>());
            }
            else
            {
                return (
                    ticketInfo.Select(t => t.Ticket).ToList(),
                    ticketInfo.Select(t => t.Fecha).ToList()
                );
            }
        }



    }
}