using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Catalogs;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;

namespace ITNS.ERP.Web.ViewModels.PickingList
{
    public class PickingListItemVM
    {
        public int? Id { get; set; }
        public int? Pil_PickingListId { get; set; }
        public int? SA_SaleItemId { get; set; }
        public decimal? Quantity { get; set; }
        public string Observations { get; set; }
        public bool? Invoiced { get; set; }
        public decimal? AmountInvoiced { get; set; }
        public List<PickingListItemLotVM> Lst_PickingListItemLotVM { get; set; } = new List<PickingListItemLotVM>();

        public int? ArticleId { get; set; }
        public string Article { get; set; }
        public string SKU { get; set; }
        public string BarCode { get; set; }
        public StandarLabels? TypeLabel { get; set; }
        public int? GroupId { get; set; }
        public int? SubgroupId { get; set; }
        public int? UnitOfMeasureId { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal? Amount { get; set; }
        public DateTime RequiredDate { get; set; }
        public decimal? Delivered { get; set; }
        public decimal? ToDeliver { get; set; }
        public decimal? QuantityPickingList { get; set; }
        public decimal? ArticleAvailableInStore { get; set; }
        public decimal? QuantityToBeSupplied { get; set; }
        public string ObservationAarehouse { get; set; }
        public string JsonLots { get; set; }
        public string Code_SAT { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? Remaining { get; set; }
        public decimal? Invoice { get; set; }
        public string Code { get; set; }

        public bool? Accepted { get; set; }
        public DateTime? PickingDate { get; set; }
        public bool Kit { get; set; }
        public string ArticleKit { get; set; }
        public ArticleVM ArticleVM { get; set; }
        public SAT_TaxRegime SAT_TaxRegime { get; set; }
        public Customer Customer { get; set; }
        public bool ItsSerie { get; set; }
        public bool ItsInventory { get; set; }
        public string NoSeries { get; set; }
        public List<PickingListItemManifiestoVM> LstItemManifiesto { get; set; }

        public decimal? BoxWt { get; set; }
        public decimal? PalletWt { get; set; }
        public string CodeArticle { get; set; }
        public string NameArticle { get; set; }
        public string UM_Base_Code { get; set; }
        public decimal? Cases { get; set; }
        public string Observation { get; set; }
        public bool AnyConversion_UM { get; set; }
        public decimal? Wheigth { get; set; }
        public bool IsManual { get; set; } = true;
        public bool UMSEquals { get; set; }

        public List<PickingItem_DataLabelVM> Lst_DataLabelVM { get; set; } = new List<PickingItem_DataLabelVM>();
        public List<decimal> ConcatWeigth { get; set; }
        public PickingListItemVM(PickingListItem p)
        {

            this.Id = p.Id;
            this.Pil_PickingListId = p.Pil_PickingListId_FK;
            this.SA_SaleItemId = p.SA_SaleItemId_FK;
            this.Quantity = p.Quantity;
            this.Observations = p.Observations;
            this.Invoiced = p.Invoiced;
            this.AmountInvoiced = p.AmountInvoiced;
            this.ItsInventory = p.SaleItem.Article.Inventory;
            if (p.Invoiced != null)
            {
                if (p.Invoiced == true)
                {
                    this.Observation = string.Join(", ",
                     p.CFDI_InvoiceItem
                      .Select(z => z.Observations)
                      .Where(o => !string.IsNullOrEmpty(o)));
                }
            }


            //data-sale
            this.SA_SaleItemId = p.SA_SaleItemId_FK;
            this.ArticleId = p.SaleItem.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}", p.SaleItem.Article.Code, p.SaleItem.Article.Name);
            this.CodeArticle = p.SaleItem.Article.Code;
            this.NameArticle = p.SaleItem.Article.Name;
            this.UnitOfMeasureId = p.SaleItem.Cat_UnitOfMeasureId_FK;
            this.UnitOfMeasure = string.Format("{0}", p.SaleItem.UnitOfMeasure.Code);
            if (p.SaleItem.Article.ArticleSellerCenter != null && p.SaleItem.Article.ArticleSellerCenter.Any())
                this.SKU = p.SaleItem.Article.ArticleSellerCenter.Where(a => a.SellerCenterId_FK == p.PickingList.Sale.Cat_CustomerId_FK).FirstOrDefault()?.SKU;


            if (p.Cat_ArticleKitItemId_FK != null)
            {
                this.Article = string.Format("{0} | {1} {2}", p.SaleItem.Article.Code, p.ArticleItem.Code, p.ArticleItem.Name);
            }
            this.Amount = p.SaleItem.Quantity;
            this.RequiredDate = p.SaleItem.RequiredDate;
            this.QuantityPickingList = p.Quantity;
            this.QuantityToBeSupplied = p.AssortedQuantity;
            this.ObservationAarehouse = p.ObservationAarehouse;
            this.ArticleVM = new ArticleVM(p.SaleItem.Article);
            this.SAT_TaxRegime = p.SaleItem.Sale.Customer.SAT_TaxRegime;
            this.Customer = p.SaleItem.Sale.Customer;



            this.AnyConversion_UM = p.SaleItem.Article.Cat_UnitOfMeasureId_FK != p.SaleItem.Cat_UnitOfMeasureId_FK;


            var UM_ToConvertId = p.SaleItem.Cat_UnitOfMeasureId_FK;//i.Article.Cat_UnitOfMeasureId_FK;

            UnitOfMeasureConversion Um_Conversion = null;
            decimal UM_ConversionEquivalent = 1;
            if (p.SaleItem.Article.UnitOfMeasureConversionByItem.Any())
            {
                var _Um_Conversion = p.SaleItem.Article.UnitOfMeasureConversionByItem.Where(a => a.UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK == UM_ToConvertId).FirstOrDefault();
                if (_Um_Conversion != null)
                {
                    Um_Conversion = _Um_Conversion.UnitOfMeasureConversion;
                }
            }
            if (Um_Conversion == null)
                Um_Conversion = p.SaleItem.UnitOfMeasure.UMC_Convert_UnitOfMeasureConversion.Where(a => a.UM_Base_UnitOfMeasureId_FK == UM_ToConvertId)
                                                                             .FirstOrDefault();





            if (Um_Conversion != null)
                UM_ConversionEquivalent = Um_Conversion.Equivalent;



            UM_Base_Code = p.SaleItem.Article.UnitOfMeasure.Code;




            if (p.PickingListItemLot != null)
            {
                List<PickingListItemLotVM> lst = new List<PickingListItemLotVM>();


                decimal totalUMBase = 0;
                foreach (var item in p.PickingListItemLot)
                {
                    var lotes = new PickingListItemLotVM(item)
                    {
                        Article = this.Article,
                        UnitOfMeasure = this.UnitOfMeasure,
                        RequiredDate = this.RequiredDate
                    };
                    lst.Add(lotes);


                    decimal peso = item.Warehouse_LotItem.BoxAverangeWeight ?? 1;
                    this.UMSEquals = true;
                    if (p.SaleItem.Cat_UnitOfMeasureId_FK != p.SaleItem.Article.Cat_UnitOfMeasureId_FK)
                    {
                        this.UMSEquals = false;
                        this.Cases = this.QuantityPickingList;
                        totalUMBase += item.Quantity; // este es el quantoty libras
                        this.Wheigth = totalUMBase;
                    }
                    else
                    {



                        decimal CajasByLot = decimal.Round(
                           item.Quantity / peso,
                           0,
                           MidpointRounding.AwayFromZero
                       );

                        totalUMBase += CajasByLot;
                        this.Cases = totalUMBase;

                        this.Wheigth = this.QuantityPickingList;

                    }


                }

                this.Lst_PickingListItemLotVM = lst;
                this.JsonLots = Json.Encode(this.Lst_PickingListItemLotVM);

                //data  Store
                this.ArticleAvailableInStore = p.SaleItem.Article.WarehouseItem
                                                                        .Where(a => a.Cat_ArticleId_FK == p.SaleItem.Cat_ArticleId_FK &&
                                                                               a.WHS_WarehouseId_FK == p.SaleItem.Sale.WHS_WarehouseId_FK)
                                                                        .Select(a => a.Quantity).Sum();


                this.Amount = p.SaleItem.Quantity;
                this.RequiredDate = p.SaleItem.RequiredDate;

                this.Delivered = p.SaleItem.QuantityPickingList;
                this.ToDeliver = (p.SaleItem.Quantity - p.SaleItem.QuantityPickingList);
                this.PickingDate = p.DateOfDelivery;

                this.Accepted = p.Accepted;


            }

            if (p.PickingListItemManifiesto.Count() > 0)
            {
                LstItemManifiesto = new List<PickingListItemManifiestoVM>();
                p.PickingListItemManifiesto.ToList()
                                            .ForEach(item => this.LstItemManifiesto.Add(new PickingListItemManifiestoVM(item)));
            }

            if (p.PickingItem_DataLabel.Any())
            {
                this.IsManual = false;
            }
        
               
            
            int cajas = (int)(p.QuantityCases ?? 0);


            if (cajas > 0)
            {
                decimal total = p.PickingListItemLot.Sum(x => x.Quantity);

                decimal porCaja = Math.Round(total / cajas, 2);

                List<decimal> valores = new List<decimal>();
                decimal acumulado = 0;

                for (int i = 0; i < cajas; i++)
                {
                    if (i == cajas - 1)
                    {
                        valores.Add(Math.Round(total - acumulado, 2));
                    }
                    else
                    {
                        valores.Add(porCaja);
                        acumulado += porCaja;
                    }
                }

                this.ConcatWeigth = valores;
            }
            else
            {
                this.ConcatWeigth = new List<decimal>();
            }

            if (p.PickingItem_DataLabel != null)
            {
                this.Lst_DataLabelVM = p.PickingItem_DataLabel.Select(a => new PickingItem_DataLabelVM(a))
                                                            .ToList();
            }

            this.TypeLabel = p.SaleItem.Article.StandarLabels;
            this.BarCode = p.SaleItem.Article.UPC;
            if (this.TypeLabel == StandarLabels.GS1128 && p.SaleItem.Article.ItemBarcodes.Any())
                this.BarCode += " " + string.Join(" ", p.SaleItem.Article.ItemBarcodes.Select(a => a.BarCodesFromProviders.Code));

            this.Cases = p.QuantityCases;
        }
        public PickingListItemVM(PickingListItem p, string Supply)
        {
            this.Id = p.Id;
            this.Pil_PickingListId = p.Pil_PickingListId_FK;
            this.SA_SaleItemId = p.SA_SaleItemId_FK;
            this.Observations = p.Observations;
            this.QuantityPickingList = p.Quantity;
            //data-sale
            this.Amount = p.SaleItem.Quantity;
            this.Article = string.Format("{0} | {1}", p.SaleItem.Article.Code, p.SaleItem.Article.Name);
            this.ArticleId = p.SaleItem.Cat_ArticleId_FK;
            this.UnitOfMeasure = string.Format("{0}-{1}", p.SaleItem.UnitOfMeasure.Code, p.SaleItem.UnitOfMeasure.Name);
            this.RequiredDate = p.SaleItem.RequiredDate;

            //data  Store
            this.ArticleAvailableInStore = p.SaleItem.Article.WarehouseItem
                                                                    .Where(a => a.Cat_ArticleId_FK == p.SaleItem.Cat_ArticleId_FK &&
                                                                           a.WHS_WarehouseId_FK == p.SaleItem.Sale.WHS_WarehouseId_FK)
                                                                    .Select(a => a.Quantity).Sum();
            //this.QuantityToBeSupplied = p.Quantity < this.ArticleAvailableInStore ? p.Quantity : this.ArticleAvailableInStore;

        }
        /// <summary>
        /// /Nuevo
        /// </summary>
        /// <param name="cr"></param>
        public PickingListItemVM(SaleItem cr)
        {
            this.SA_SaleItemId = cr.Id;
            this.Id = cr.Id;
            this.ArticleId = cr.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}", cr.Article.Code, cr.Article.Name);
            this.UnitOfMeasureId = cr.Cat_UnitOfMeasureId_FK;
            this.UnitOfMeasure = cr.UnitOfMeasure.Code;
            this.SubgroupId = cr.Article.Cat_SubgroupId_FK;
            this.GroupId = cr.Article.SubGroup.Cat_GroupId_FK;


            this.Amount = cr.Quantity;
            this.RequiredDate = cr.RequiredDate;
            this.PickingDate = cr.RequiredDate;

            this.Delivered = cr.QuantityPickingList;
            this.ToDeliver = (cr.Quantity - cr.QuantityPickingList);
            this.Observations = cr.Comments;


            ////this.QuantityPickingList = this.ToDeliver;

            //data  Store
            this.ArticleAvailableInStore = cr.Article.WarehouseItem
                                                                    .Where(a => a.Cat_ArticleId_FK == cr.Cat_ArticleId_FK &&
                                                                           a.WHS_WarehouseId_FK == cr.Sale.WHS_WarehouseId_FK)
                                                                    .Select(a => a.Quantity).Sum();

            var lotItems = cr.Article.WarehouseItem
                            .SelectMany(wi => wi.Warehouse_Lot)
                            .SelectMany(wl => wl.Warehouse_LotItem)
                            .Where(wli => wli.Finished == false)
                            .ToList();


            bool allAverange = lotItems.Any(wli => wli.BoxAverangeWeight != null);


            if (cr.Cat_UnitOfMeasureId_FK != cr.Article.Cat_UnitOfMeasureId_FK)
            {
                var UM_ToConvertId = cr.Article.Cat_UnitOfMeasureId_FK;

                UnitOfMeasureConversion Um_Conversion = null;
                decimal UM_ConversionEquivalent = 1;
                if (cr.Article.UnitOfMeasureConversionByItem.Any())
                {
                    var _Um_Conversion = cr.Article.UnitOfMeasureConversionByItem.Where(a => a.UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK == UM_ToConvertId).FirstOrDefault();
                    if (_Um_Conversion != null)
                    {
                        Um_Conversion = _Um_Conversion.UnitOfMeasureConversion;
                    }
                }
                else
                {
                    Um_Conversion = cr.UnitOfMeasure.UMC_Convert_UnitOfMeasureConversion.Where(a => a.UM_Base_UnitOfMeasureId_FK == UM_ToConvertId)
                                                                                 .FirstOrDefault();

                }



                if (Um_Conversion != null)
                {
                    UM_ConversionEquivalent = Um_Conversion.Equivalent;
                }

                if (allAverange && cr.Cat_UnitOfMeasureId_FK != cr.Article.Cat_UnitOfMeasureId_FK)
                {
                    this.ArticleAvailableInStore = lotItems
                                                .Select(lot => (int)decimal.Round(lot.CurrentQuantity / lot.BoxAverangeWeight.Value, 0, MidpointRounding.AwayFromZero)).Sum();
                }
                else
                {
                    this.ArticleAvailableInStore = (int)decimal.Round(this.ArticleAvailableInStore.Value * UM_ConversionEquivalent, 0, MidpointRounding.AwayFromZero);
                }


            }



            this.ItsSerie = cr.Article.Serialized;
            this.ItsInventory = cr.Article.Inventory;

            this.TypeLabel = cr.Article.StandarLabels;
            this.BarCode = cr.Article.UPC;
            if (this.TypeLabel == StandarLabels.GS1128 && cr.Article.ItemBarcodes.Any())
                this.BarCode += " " + string.Join(" ", cr.Article.ItemBarcodes.Select(a => a.BarCodesFromProviders.Code));






        }
        /// <summary>
        /// /Nuevo
        /// </summary>
        /// <param name="cr"></param>
        public PickingListItemVM(SaleItem cr, ArticleComponent ac)
        {
            this.Kit = true;
            this.ArticleKit = string.Format("{0} | {1}", cr.Article.Code, cr.Article.Name);
            this.SA_SaleItemId = cr.Id;
            this.Id = ac.Soon_ArticleId_FK;
            this.ArticleId = ac.Soon_ArticleId_FK;
            this.Article = string.Format("{0} | {1}", ac.SoonArticle.Code, ac.SoonArticle.Name);
            this.UnitOfMeasureId = cr.Cat_UnitOfMeasureId_FK;
            this.UnitOfMeasure = string.Format("{0}-{1}", ac.SoonArticle.UnitOfMeasure.Code, ac.SoonArticle.UnitOfMeasure.Name);

            this.Amount = ac.Quantity * cr.Quantity;
            this.RequiredDate = cr.RequiredDate;
            this.PickingDate = cr.RequiredDate;

            this.Delivered = cr.QuantityPickingList;
            this.ToDeliver = ((ac.Quantity * cr.Quantity) - cr.QuantityPickingList);
            this.Observations = cr.Comments;

            //data  Store
            this.ArticleAvailableInStore = ac.SoonArticle.WarehouseItem.Where(a => a.Cat_ArticleId_FK == ac.Soon_ArticleId_FK &&
                                                                           a.WHS_WarehouseId_FK == cr.Sale.WHS_WarehouseId_FK)
                                                                    .Select(a => a.Quantity).Sum();

            if (cr.Cat_UnitOfMeasureId_FK != cr.Article.Cat_UnitOfMeasureId_FK)
            {
                var UM_ToConvertId = cr.Article.Cat_UnitOfMeasureId_FK;
                var Conversion = cr.UnitOfMeasure.UMC_Convert_UnitOfMeasureConversion.Where(a => a.UM_Base_UnitOfMeasureId_FK == UM_ToConvertId)
                                                                                     .FirstOrDefault();

                if (Conversion != null)
                {
                    this.ArticleAvailableInStore = (int)decimal.Round(this.ArticleAvailableInStore.Value * Conversion.Equivalent, 0, MidpointRounding.AwayFromZero);

                }
            }
        }


        public PickingListItemVM(PickingListItem p, string x, string y)
        {
            this.Id = p.Id;
            this.Pil_PickingListId = p.Pil_PickingListId_FK;
            this.SA_SaleItemId = p.SA_SaleItemId_FK;
            this.Quantity = p.Quantity;
            this.Observations = p.Observations;
            this.Invoiced = p.Invoiced;
            this.AmountInvoiced = p.AmountInvoiced;

            //data-sale
            this.SA_SaleItemId = p.SA_SaleItemId_FK;
            this.ArticleId = p.SaleItem.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}", p.SaleItem.Article.Code, p.SaleItem.Article.Name);
            this.SubgroupId = p.SaleItem.Article.Cat_SubgroupId_FK;
            this.GroupId = p.SaleItem.Article.SubGroup.Cat_GroupId_FK;
            this.UnitOfMeasure = string.Format("{0}-{1}", p.SaleItem.UnitOfMeasure.Code, p.SaleItem.UnitOfMeasure.Name);

            this.Amount = p.SaleItem.Quantity;
            this.RequiredDate = p.SaleItem.RequiredDate;
            this.QuantityPickingList = 0;//p.Quantity;
            this.QuantityToBeSupplied = p.AssortedQuantity;
            this.ObservationAarehouse = p.ObservationAarehouse;

            if (p.PickingListItemLot != null)
            {
                List<PickingListItemLotVM> lst = new List<PickingListItemLotVM>();

                //foreach (var item in p.PickingListItemLot)
                //    lst.Add(new PickingListItemLotVM(item));



                //data  Store
                this.ArticleAvailableInStore = p.SaleItem.Article.WarehouseItem
                                                                        .Where(a => a.Cat_ArticleId_FK == p.SaleItem.Cat_ArticleId_FK &&
                                                                         a.WHS_WarehouseId_FK == p.SaleItem.Sale.WHS_WarehouseId_FK)
                                                                        .Select(a => a.Quantity).Sum();

                if (p.SaleItem.Article.WarehouseItem != null)
                {
                    var LotsGral = p.SaleItem.Article.WarehouseItem
                                    .Where(a => a.Cat_ArticleId_FK == p.SaleItem.Cat_ArticleId_FK &&
                                    a.WHS_WarehouseId_FK == p.SaleItem.Sale.WHS_WarehouseId_FK);

                    foreach (var item in LotsGral)
                    {
                        foreach (var Lots in item.Warehouse_Lot)
                        {
                            foreach (var lot in Lots.Warehouse_LotItem)
                            {
                                if (!lot.Finished)
                                    lst.Add(new PickingListItemLotVM(lot, Lots.Lot));
                            }

                        }

                    }

                }
                this.Lst_PickingListItemLotVM = lst;
                this.JsonLots = Json.Encode(this.Lst_PickingListItemLotVM);

                this.Amount = p.SaleItem.Quantity;
                this.RequiredDate = p.SaleItem.RequiredDate;

                this.Delivered = p.SaleItem.QuantityPickingList;
                this.ToDeliver = (p.SaleItem.Quantity - p.SaleItem.QuantityPickingList);
                this.PickingDate = p.DateOfDelivery;

                this.Accepted = p.Accepted;
            }

            if (p.PickingListItemManifiesto.Count() > 0)
            {
                LstItemManifiesto = new List<PickingListItemManifiestoVM>();
                p.PickingListItemManifiesto.ToList()
                                            .ForEach(item => this.LstItemManifiesto.Add(new PickingListItemManifiestoVM(item)));
            }
        }


        public PickingListItemVM()
        {
            this.ItsSerie = false;
            this.ItsInventory = false;
        }
    }
}