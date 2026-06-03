using iTextSharp.text;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class DetailCostSaleVM
    {
        public int InvoiceId { get; set; }
        public string Invoice { get; set; }
        public decimal ExchangeRate { get; set; }
        public int InvoiceCount { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int SaleId { get; set; }
        public string SaleIndex { get; set; }
        public DateTime Sale_Date { get; set; }
        public DateTime Sale_DateRequired { get; set; }
        public string Customer { get; set; }
        public string Seller { get; set; }
        public string Warehouse { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public decimal AverageCostSale { get; set; }
        public decimal CostSaleAverage { get; set; }
        public decimal CurrentAverageCost { get; set; }
        public decimal TotalQuantity { get; set; }
        public int PickingListId { get; set; }
        public string PickingList { get; set; }
        public int Lot { get; set; }
        public int LotItemFolio { get; set; }
        public decimal Quantity { get; set; }
        public int PlanningHeadId { get; set; }
        public string Planning { get; set; }
        public DateTime Planning_Date { get; set; }
        public decimal Standar_UnitCost_Material { get; set; }
        public decimal Standar_UnitCost_MO { get; set; }
        public decimal Standar_UnitCost_GIF { get; set; }
        public decimal Standar_UnitCost { get; set; }
        public decimal Real_UnitCost_Material { get; set; }
        public decimal Real_UnitCost_MO { get; set; }
        public decimal Real_UnitCost_GIF { get; set; }
        public decimal Real_UnitCost { get; set; }
        public decimal Standar_Total_Material { get; set; }
        public decimal Standar_Total_MO { get; set; }
        public decimal Standar_Total_GIF { get; set; }
        public decimal Standar_Total { get; set; }
        public decimal Real_Total_Material { get; set; }
        public decimal Real_Total_MO { get; set; }
        public decimal Real_Total_GIF { get; set; }
        public decimal Real_Total { get; set; }
        public decimal Difference { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
        public decimal Standar_Profit { get; set; }
        public decimal Standar_ProfitPercentage { get; set; }
        public decimal Real_Profit { get; set; }
        public decimal Real_ProfitPercentage { get; set; }
        public decimal? Qty_Picking { get; set; }
        public DateTime? Date_Picking { get; set; }
        public decimal Qty_Planned { get; set; }

        public string Currency { get; set; }

        public DetailCostSaleVM(CFDI_InvoiceItem item, PickingListItemLot ItemLot)
        {
            this.Currency = item.Invoice.Currency.Code;
            this.InvoiceId = item.InvoiceId_FK;
            this.Invoice = string.Format("{0}{1}"
                , item.Invoice.Company.CompanyStartFolio.PrefixInvoice
                , item.Invoice.Folio
            );
            this.InvoiceDate = item.Invoice.Created_Date;
            this.Customer = string.Format("{0} | {1}"
                , item.Invoice.Customer.Code
                , item.Invoice.Customer.Name
            );
            this.ArticleCode = item.Article.Code;
            this.ArticleName = item.Article.Name;
            this.AverageCostSale = item.AverageCost;
            this.ExchangeRate = item.Invoice.ExchangeRate;
            this.CurrentAverageCost = item.Article.AverageCost;
            this.TotalQuantity = item.Quantity;
            this.PickingListId = item.PickingListItem.Pil_PickingListId_FK;
            this.PickingList = string.Format("{0}{1}"
                , item.PickingListItem.PickingList.Sale.Company.CompanyStartFolio.PrefixPickingList
                , item.PickingListItem.PickingList.Folio
            );
            this.Date_Picking = item.PickingListItem.PickingList.Created_Date;
            this.Qty_Picking = ItemLot.Quantity;
            this.SaleId = item.SaleItem.SA_SaleId_FK;
            this.SaleIndex = string.Format("{0}{1}-{2}"
                , item.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                , item.SaleItem.Sale.Folio
                , item.SaleItem.Index
                );
            this.Sale_Date = item.SaleItem.Sale.Created_Date;
            this.Sale_DateRequired = item.SaleItem.RequiredDate;
            this.Lot = ItemLot.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemFolio = ItemLot.Warehouse_LotItem.Folio;
            this.Quantity = ItemLot.Quantity;
            if (item.SaleItem.Article.Cat_UnitOfMeasureId_FK != item.SaleItem.Cat_UnitOfMeasureId_FK)
            {
                var quantity = ItemLot.Quantity / ItemLot.PickingListItem.AssortedQuantity;

                this.UnitPrice = (decimal)(item.UnitPrice / quantity);
            }
            else
            {
                this.UnitPrice = item.UnitPrice * item.Invoice.ExchangeRate;
            }

            this.Total = this.UnitPrice * this.Quantity;

            this.CostSaleAverage = this.AverageCostSale * this.Quantity;
            this.Warehouse = item.Invoice.Warehouse == null ? item.Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem?.Sale?.Warehouse.Name : item.Invoice.Warehouse?.Name;
            this.Seller = item.Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem == null ? item.Invoice.Customer.User?.FullName : item.Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem?.Sale?.User_Seller?.FullName;

            Fill_standard_Real(ItemLot.Warehouse_LotItem, item.AverageCost);

            #region Commented code
            //if (ItemLot.Warehouse_LotItem.WHS_WarehouseLotItem_ParentId_FK == null)
            //{
            //    if (ItemLot.Warehouse_LotItem.PlanningFinishedProduct.Any())
            //    {
            //        var PC = ItemLot.Warehouse_LotItem.PlanningFinishedProduct.FirstOrDefault().PlanningHead.PlanningClose.FirstOrDefault();

            //        this.Planning = string.Format("{0}{1}"
            //            ,PC.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
            //            ,PC.PlanningHead.Folio
            //        );
            //        this.Standar_UnitCost_Material = PC.TotalMaterial / PC.Quantity;
            //        this.Standar_UnitCost_MO = PC.TotalMan / PC.Quantity;
            //        this.Standar_UnitCost_GIF = PC.TotalMachine / PC.Quantity;
            //    }
            //    else
            //    {
            //        this.Standar_UnitCost_Material = ItemLot.Warehouse_LotItem.Warehouse_Lot.UnitCost;
            //        this.Standar_UnitCost_MO = 0;
            //        this.Standar_UnitCost_GIF = 0;
            //    }
            //}
            //else
            //{
            //    var Parent = ItemLot.Warehouse_LotItem.Warehouse_LotItem_Parent;
            //    if (Parent.WHS_WarehouseLotItem_ParentId_FK == null)
            //    {
            //        if (Parent.PlanningFinishedProduct.Any())
            //        {
            //            var PC = Parent.PlanningFinishedProduct.FirstOrDefault().PlanningHead.PlanningClose.FirstOrDefault();

            //            this.Planning = string.Format("{0}{1}"
            //                ,PC.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
            //                ,PC.PlanningHead.Folio
            //            );
            //            this.Standar_UnitCost_Material = PC.TotalMaterial / PC.Quantity;
            //            this.Standar_UnitCost_MO = PC.TotalMan / PC.Quantity;
            //            this.Standar_UnitCost_GIF = PC.TotalMachine / PC.Quantity;
            //        }
            //        else
            //        {
            //            this.Standar_UnitCost_Material = ItemLot.Warehouse_LotItem.Warehouse_Lot.UnitCost;
            //            this.Standar_UnitCost_MO = 0;
            //            this.Standar_UnitCost_GIF = 0;
            //        }
            //    }
            //    else
            //    {
            //        var ParentParent = Parent.Warehouse_LotItem_Parent;
            //        if (ParentParent.PlanningFinishedProduct.Any())
            //        {
            //            var PC = ParentParent.PlanningFinishedProduct.FirstOrDefault().PlanningHead.PlanningClose.FirstOrDefault();

            //            this.Planning = string.Format("{0}{1}"
            //                ,PC.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
            //                ,PC.PlanningHead.Folio
            //            );
            //            this.Standar_UnitCost_Material = PC.TotalMaterial / PC.Quantity;
            //            this.Standar_UnitCost_MO = PC.TotalMan / PC.Quantity;
            //            this.Standar_UnitCost_GIF = PC.TotalMachine / PC.Quantity;
            //        }
            //        else
            //        {
            //            this.Standar_UnitCost_Material = ItemLot.Warehouse_LotItem.Warehouse_Lot.UnitCost;
            //            this.Standar_UnitCost_MO = 0;
            //            this.Standar_UnitCost_GIF = 0;
            //        }
            //    }
            //}

            //DetailCostSaleVM_Helper Helper = new DetailCostSaleVM_Helper(ItemLot.Warehouse_LotItem);
            //this.Standar_UnitCost_Material = Helper.Standar_UnitCost_Material;
            //this.Standar_UnitCost_MO = Helper.Standar_UnitCost_MO;
            //this.Standar_UnitCost_GIF = Helper.Standar_UnitCost_GIF;

            //this.Standar_UnitCost = this.Standar_UnitCost_Material + this.Standar_UnitCost_MO + this.Standar_UnitCost_GIF;
            //this.Standar_Total_Material = this.Quantity * this.Standar_UnitCost_Material;
            //this.Standar_Total_MO = this.Quantity * this.Standar_UnitCost_MO;
            //this.Standar_Total_GIF = this.Quantity * this.Standar_UnitCost_GIF;
            //this.Standar_Total = this.Standar_Total_Material + this.Standar_Total_MO + this.Standar_Total_GIF;
            //this.Standar_Profit = this.Total - this.Standar_Total;
            //this.Standar_ProfitPercentage = this.Standar_Profit / this.Total;
            #endregion
        }

        public DetailCostSaleVM(CFDI_InvoiceItem item, Warehouse_Historical wh)
        {
            this.Currency = item.Invoice.Currency.Code;
            this.Warehouse = item.Invoice.Warehouse == null ? item.Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem?.Sale?.Warehouse.Name : item.Invoice.Warehouse?.Name;
            this.Seller = item.Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem == null ? item.Invoice.Customer.User?.FullName : item.Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem?.Sale?.User_Seller?.FullName;
            this.InvoiceId = item.InvoiceId_FK;
            this.Invoice = string.Format("{0}{1}"
                , item.Invoice.Company.CompanyStartFolio.PrefixCreditNote
                , item.Invoice.Folio
            );
            this.InvoiceDate = item.Invoice.Created_Date;
            this.Customer = string.Format("{0}{1}"
                , item.Invoice.Customer.Code
                , item.Invoice.Customer.Name
            );
            this.ArticleCode = item.Article.Code;
            this.ArticleName = item.Article.Name;
            this.AverageCostSale = item.AverageCost;
            this.CurrentAverageCost = item.Article.AverageCost;
            this.TotalQuantity = -1 * item.Quantity;
            //this.PickingList = string.Format("{0}{1}"
            //    ,item.PickingListItem.PickingList.Sale.Company.CompanyStartFolio.PrefixPickingList
            //    ,item.PickingListItem.PickingList.Folio
            //);

            if (item.Invoice.InvoiceRelationNC.Any())
            {
                var InvoiceItem = item.Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault(a => a.Cat_ArticleId_FK == item.Cat_ArticleId_FK);
                if (InvoiceItem != null)
                {
                    if (InvoiceItem.SaleItem != null)
                    {
                        this.SaleId = InvoiceItem.SaleItem.SA_SaleId_FK;
                        this.SaleIndex = string.Format("{0}{1}-{2}"
                            , InvoiceItem.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                            , InvoiceItem.SaleItem.Sale.Folio
                            , InvoiceItem.SaleItem.Index
                            );
                        this.Sale_Date = InvoiceItem.SaleItem.Sale.Created_Date;
                        this.Sale_DateRequired = InvoiceItem.SaleItem.RequiredDate;
                    }
                }
            }

            this.Lot = wh.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemFolio = wh.Warehouse_LotItem.Folio;
            this.Quantity = (-1) * wh.Movement;
            this.UnitPrice = item.UnitPrice * item.Invoice.ExchangeRate;
            this.Total = this.UnitPrice * this.Quantity;

            this.CostSaleAverage = this.AverageCostSale * this.Quantity;

            Fill_standard_Real(wh.Warehouse_LotItem, item.AverageCost);

            #region Commented code
            //if (wh.Warehouse_LotItem.WHS_WarehouseLotItem_ParentId_FK == null)
            //{
            //    if (wh.Warehouse_LotItem.PlanningFinishedProduct.Any())
            //    {
            //        var PC = wh.Warehouse_LotItem.PlanningFinishedProduct.FirstOrDefault().PlanningHead.PlanningClose.FirstOrDefault();

            //        this.Planning = string.Format("{0}{1}"
            //            ,PC.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
            //            ,PC.PlanningHead.Folio
            //        );
            //        this.Standar_UnitCost_Material = PC.TotalMaterial / PC.Quantity;
            //        this.Standar_UnitCost_MO = PC.TotalMan / PC.Quantity;
            //        this.Standar_UnitCost_GIF = PC.TotalMachine / PC.Quantity;
            //    }
            //    else
            //    {
            //        this.Standar_UnitCost_Material = wh.Warehouse_LotItem.Warehouse_Lot.UnitCost;
            //        this.Standar_UnitCost_MO = 0;
            //        this.Standar_UnitCost_GIF = 0;
            //    }
            //}
            //else
            //{
            //    var Parent = wh.Warehouse_LotItem.Warehouse_LotItem_Parent;
            //    if (Parent.WHS_WarehouseLotItem_ParentId_FK == null)
            //    {
            //        if (Parent.PlanningFinishedProduct.Any())
            //        {
            //            var PC = Parent.PlanningFinishedProduct.FirstOrDefault().PlanningHead.PlanningClose.FirstOrDefault();

            //            this.Planning = string.Format("{0}{1}"
            //                ,PC.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
            //                ,PC.PlanningHead.Folio
            //            );
            //            this.Standar_UnitCost_Material = PC.TotalMaterial / PC.Quantity;
            //            this.Standar_UnitCost_MO = PC.TotalMan / PC.Quantity;
            //            this.Standar_UnitCost_GIF = PC.TotalMachine / PC.Quantity;
            //        }
            //        else
            //        {
            //            this.Standar_UnitCost_Material = wh.Warehouse_LotItem.Warehouse_Lot.UnitCost;
            //            this.Standar_UnitCost_MO = 0;
            //            this.Standar_UnitCost_GIF = 0;
            //        }
            //    }
            //    else
            //    {
            //        var ParentParent = Parent.Warehouse_LotItem_Parent;
            //        if (ParentParent.PlanningFinishedProduct.Any())
            //        {
            //            var PC = ParentParent.PlanningFinishedProduct.FirstOrDefault().PlanningHead.PlanningClose.FirstOrDefault();

            //            this.Planning = string.Format("{0}{1}"
            //                ,PC.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
            //                ,PC.PlanningHead.Folio
            //            );
            //            this.Standar_UnitCost_Material = PC.TotalMaterial / PC.Quantity;
            //            this.Standar_UnitCost_MO = PC.TotalMan / PC.Quantity;
            //            this.Standar_UnitCost_GIF = PC.TotalMachine / PC.Quantity;
            //        }
            //        else
            //        {
            //            this.Standar_UnitCost_Material = wh.Warehouse_LotItem.Warehouse_Lot.UnitCost;
            //            this.Standar_UnitCost_MO = 0;
            //            this.Standar_UnitCost_GIF = 0;
            //        }
            //    }
            //}

            //DetailCostSaleVM_Helper Helper = new DetailCostSaleVM_Helper(wh.Warehouse_LotItem);
            //this.Standar_UnitCost_Material = Helper.Standar_UnitCost_Material;
            //this.Standar_UnitCost_MO = Helper.Standar_UnitCost_MO;
            //this.Standar_UnitCost_GIF = Helper.Standar_UnitCost_GIF;

            //this.Real_UnitCost_Material = Helper.Real_UnitCost_Material;
            //this.Real_UnitCost_MO = Helper.Real_UnitCost_MO;
            //this.Real_UnitCost_GIF = Helper.Real_UnitCost_GIF;

            //this.Standar_UnitCost = this.Standar_UnitCost_Material + this.Standar_UnitCost_MO + this.Standar_UnitCost_GIF;
            //this.Standar_Total_Material = this.Quantity * this.Standar_UnitCost_Material;
            //this.Standar_Total_MO = this.Quantity * this.Standar_UnitCost_MO;
            //this.Standar_Total_GIF = this.Quantity * this.Standar_UnitCost_GIF;
            //this.Standar_Total = this.Standar_Total_Material + this.Standar_Total_MO + this.Standar_Total_GIF;

            //this.Real_UnitCost = this.Real_UnitCost_Material + this.Real_UnitCost_MO + this.Real_UnitCost_GIF;
            //this.Real_Total_Material = this.Quantity * this.Real_UnitCost_Material;
            //this.Real_Total_MO = this.Quantity * this.Real_UnitCost_MO;
            //this.Real_Total_GIF = this.Quantity * this.Real_UnitCost_GIF;
            //this.Real_Total = this.Real_Total_Material + this.Real_Total_MO + this.Real_Total_GIF;

            //this.Standar_Profit = this.Total - this.Standar_Total;
            //this.Standar_ProfitPercentage = this.Standar_Profit / this.Total;

            //this.Real_Profit = this.Total - this.Real_Total;
            //this.Real_ProfitPercentage = this.Real_Profit / this.Total;
            #endregion
        }

        //Servicios
        public DetailCostSaleVM(CFDI_InvoiceItem item)
        {
            this.Currency = item.Invoice.Currency.Code;
            this.InvoiceId = item.InvoiceId_FK;
            this.Invoice = string.Format("{0}{1}"
                , item.Invoice.Company.CompanyStartFolio.PrefixInvoice
                , item.Invoice.Folio
            );
            this.InvoiceDate = item.Invoice.Created_Date;
            this.Customer = string.Format("{0} | {1}"
                , item.Invoice.Customer.Code
                , item.Invoice.Customer.Name
            );
            this.ArticleCode = item.Article.Code;
            this.ArticleName = item.Article.Name;
            this.AverageCostSale = item.AverageCost;
            this.ExchangeRate = item.Invoice.ExchangeRate;
            this.CurrentAverageCost = item.Article.AverageCost;
            this.TotalQuantity = item.Quantity;

            this.Qty_Picking = item.Quantity;

            this.Sale_Date = item.Created_Date;
            this.Sale_DateRequired = item.Created_Date;
            this.Lot = 0;
            this.LotItemFolio = 0;
            this.Quantity = item.Quantity;
            this.UnitPrice = item.UnitPrice * item.Invoice.ExchangeRate;
            this.Total = this.UnitPrice * this.Quantity;

            this.CostSaleAverage = this.AverageCostSale * this.Quantity;
            this.Warehouse = item.Invoice.Warehouse == null ? item.Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem?.Sale?.Warehouse.Name : item.Invoice.Warehouse?.Name;
            this.Seller = item.Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem == null ? item.Invoice.Customer.User?.FullName : item.Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem?.Sale?.User_Seller?.FullName;


            this.Standar_Profit = this.Total;
            this.Standar_ProfitPercentage = 1;

        }

        private void Fill_standard_Real(Warehouse_LotItem LotItem, decimal AverageCost)
        {
            DetailCostSaleVM_Helper Helper = new DetailCostSaleVM_Helper(LotItem, AverageCost);
            this.PlanningHeadId = Helper.PlanningHeadId;
            this.Planning = Helper.Planning;
            this.Planning_Date = Helper.Planning_Date;
            this.Qty_Planned = Helper.Planning_Quantity;

            this.Standar_UnitCost_Material = Helper.Standar_UnitCost_Material;
            this.Standar_UnitCost_MO = Helper.Standar_UnitCost_MO;
            this.Standar_UnitCost_GIF = Helper.Standar_UnitCost_GIF;

            this.Real_UnitCost_Material = Helper.Real_UnitCost_Material;
            this.Real_UnitCost_MO = Helper.Real_UnitCost_MO;
            this.Real_UnitCost_GIF = Helper.Real_UnitCost_GIF;

            this.Standar_UnitCost = this.Standar_UnitCost_Material + this.Standar_UnitCost_MO + this.Standar_UnitCost_GIF;
            this.Standar_Total_Material = this.Quantity * this.Standar_UnitCost_Material;
            this.Standar_Total_MO = this.Quantity * this.Standar_UnitCost_MO;
            this.Standar_Total_GIF = this.Quantity * this.Standar_UnitCost_GIF;
            this.Standar_Total = this.Standar_Total_Material + this.Standar_Total_MO + this.Standar_Total_GIF;

            this.Real_UnitCost = this.Real_UnitCost_Material + this.Real_UnitCost_MO + this.Real_UnitCost_GIF;
            this.Real_Total_Material = this.Quantity * this.Real_UnitCost_Material;
            this.Real_Total_MO = this.Quantity * this.Real_UnitCost_MO;
            this.Real_Total_GIF = this.Quantity * this.Real_UnitCost_GIF;
            this.Real_Total = this.Real_Total_Material + this.Real_Total_MO + this.Real_Total_GIF;

            this.Difference = this.Real_Total - this.Standar_Total;

            this.Standar_Profit = this.Total - this.Standar_Total;
            this.Standar_ProfitPercentage = this.Standar_Profit / this.Total;

            this.Real_Profit = this.Total - this.Real_Total;
            this.Real_ProfitPercentage = this.Real_Profit / this.Total;
        }

        public DetailCostSaleVM() { }
    }

    #region Helper
    public class DetailCostSaleVM_Helper
    {
        public int PlanningHeadId { get; set; }
        public string Planning { get; set; }
        public DateTime Planning_Date { get; set; }
        public decimal Planning_Quantity { get; set; }
        public decimal Standar_UnitCost_Material { get; set; }
        public decimal Standar_UnitCost_MO { get; set; }
        public decimal Standar_UnitCost_GIF { get; set; }
        public decimal Real_UnitCost_Material { get; set; }
        public decimal Real_UnitCost_MO { get; set; }
        public decimal Real_UnitCost_GIF { get; set; }


        public DetailCostSaleVM_Helper(Warehouse_LotItem LotItem, decimal AverageCost)
        {
            if (LotItem.WHS_WarehouseLotItem_ParentId_FK == null)
            {
                if (LotItem.PlanningFinishedProduct.Any())
                {
                    var PC = LotItem.PlanningFinishedProduct.FirstOrDefault().PlanningHead.PlanningClose.FirstOrDefault();

                    this.PlanningHeadId = PC.Pln_PlanningHeadId_FK;
                    this.Planning = string.Format("{0}{1}"
                        , PC.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                        , PC.PlanningHead.Folio
                    );
                    this.Planning_Date = PC.Created_Date;
                    this.Planning_Quantity = PC.PlanningHead.SaleItem.Quantity;
                    this.Standar_UnitCost_Material = PC.TotalMaterial / PC.Quantity;
                    this.Standar_UnitCost_MO = PC.TotalMan / PC.Quantity;
                    this.Standar_UnitCost_GIF = PC.TotalMachine / PC.Quantity;

                    if (PC.RealTotal != null)
                    {
                        this.Real_UnitCost_Material = PC.RealTotalMaterial.Value / PC.Quantity;
                        this.Real_UnitCost_MO = PC.RealTotalMan.Value / PC.Quantity;
                        this.Real_UnitCost_GIF = PC.RealTotalMachine.Value / PC.Quantity;
                    }
                }
                else
                {
                    this.Standar_UnitCost_Material = AverageCost;
                    this.Standar_UnitCost_MO = 0;
                    this.Standar_UnitCost_GIF = 0;

                    this.Real_UnitCost_Material = AverageCost;
                    this.Real_UnitCost_MO = 0;
                    this.Real_UnitCost_GIF = 0;
                }
            }
            else
            {
                var _LotItem = new DetailCostSaleVM_Helper(LotItem.Warehouse_LotItem_Parent, AverageCost);

                this.PlanningHeadId = _LotItem.PlanningHeadId;
                this.Planning = _LotItem.Planning;
                this.Planning_Date = _LotItem.Planning_Date;
                this.Planning_Quantity = _LotItem.Planning_Quantity;

                this.Standar_UnitCost_Material = _LotItem.Standar_UnitCost_Material;
                this.Standar_UnitCost_MO = _LotItem.Standar_UnitCost_MO;
                this.Standar_UnitCost_GIF = _LotItem.Standar_UnitCost_GIF;

                this.Real_UnitCost_Material = _LotItem.Real_UnitCost_Material;
                this.Real_UnitCost_MO = _LotItem.Real_UnitCost_MO;
                this.Real_UnitCost_GIF = _LotItem.Real_UnitCost_GIF;
            }
        }
    }
    #endregion
}