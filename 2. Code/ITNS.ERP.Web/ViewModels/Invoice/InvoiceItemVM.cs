using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Sales;
using ITNS.ERP.Services.Stamped.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice
{
    public class InvoiceItemVM
    {
        public int? Id { get; set; }
        public int? SA_SaleItemId_FK { get; set; }
        public string ItemCode { get; set; }
        public string NoIdenticacion { get; set; }

        public string Article { get; set; }
        public string ArticleName { get; set; }
        public int? ArticleId { get; set; }
        public string Code_SAT { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? AverageCost { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal? QuantityToBeSupplied { get; set; }
        public decimal? AmountInvoiced { get; set; }
        public decimal? Remaining { get; set; }
        public decimal? Invoice { get; set; }
        public bool? Invoiced { get; set; }
        public string FolioNomenclature { get; set; }
        public int? PickingListId { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? Impuesto { get; set; }
        public decimal? Importe { get; set; }
        public decimal? IVA { get; set; }
        public string Observation { get; set; }
        public string UMSAT { get; set; }
        public string UM_Code_SAT { get; set; }
        public string ImportRequest { get; set; }
        public decimal? RetentionAmount { get; set; }
        public string ObservationInSale { get; set; }
        public string Seller { get; set; }
        public List<InvoiceItem_ItemVM> Lst_item_items { get; set; }
        public List<InvoiceItemTaxVM> Lst_InvoiceItemTaxVM { get; set; }

        public bool Discount { get; set; }
        public decimal? DiscountValue { get; set; }

        public string FraccionArancelia { get; set; }
        public string UnidadAduana { get; set; }
        public decimal CantidadAduana { get; set; }
        public decimal ValorUnitarioAduana { get; set; }
        public decimal ValorTotalAduana { get; set; }

        public string Ticket { get; set; }
        public int? PosItemId { get; set; }
        public int? Sys_TypeTaxeId { get; set; }
        public decimal? ImpuestoUnitario { get; set; }

        public decimal QuantityManifiesto { get; set; }
        public decimal? Quantity_UM_Base { get; set; }
        public string UM_Base { get; set; }

        public bool Inventory { get; set; }
        public int? ItemSaleIndex { get; set; }
        public decimal? ImporteViwer { get; set; }
        public int Cases { get; set; }
        public InvoiceItemVM(CFDI_InvoiceItem i, string PrefixPIL)
        {
            this.Id = i.Id;
            this.ArticleId = i.Cat_ArticleId_FK;
            this.Observation = i.Observations;
            if (i.PickingListItem != null)
                this.Article = i.PickingListItem.AlternateInvoiceText ? i.PickingListItem.InvoiceText : string.Format("{0} | {1}", i.Article.Code, i.Article.Name);
            else
                this.Article = string.Format("{0} | {1}", i.Article.Code, i.Article.Name);
            this.UnitOfMeasure = i.Article.UnitOfMeasure.Code;
            this.UMSAT = string.Format("{0} | {1}", i.Article.UnitOfMeasure.CodeSat, i.Article.UnitOfMeasure.DescriptionSAT);
            this.UnitPrice = i.UnitPrice;
            this.Importe =  i.Amount;
            if (i.Invoice.Company.CompanySystemAlteration.DecimalPrecision != null)
                this.ImporteViwer = Math.Round(this.Importe ?? 0m, (int)i.Invoice.Company.CompanySystemAlteration.DecimalPrecision, MidpointRounding.AwayFromZero);

            this.Impuesto = i.Invoice.Customer.Foreign == true ? 0 : (this.Importe * i.Invoice.IVA) / 100;
            this.QuantityToBeSupplied = i.Quantity;
            this.ImportRequest = i.ImportRequest;
            this.Inventory = i.Article.Inventory;

            if (i.PickingListItem != null)
            {

                if (i.PickingListItem.SaleItem.Sale.CustomerShipTo.TypeOperationId == 1)
                {
                    this.Impuesto = 0;
                }
                this.PickingListId = i.PickingListItem.Pil_PickingListId_FK;
                this.FolioNomenclature = string.Format("{0}{1}", PrefixPIL, i.PickingListItem.PickingList.Folio);

                this.UnitOfMeasure = i.PickingListItem.SaleItem.UnitOfMeasure.Code;
                this.UMSAT = string.Format("{0} | {1}", i.PickingListItem.SaleItem.UnitOfMeasure.CodeSat, i.PickingListItem.SaleItem.UnitOfMeasure.DescriptionSAT);

            }
            if (i.Invoice.CustomerShipTo != null && i.Invoice.Cat_TypeInvoiceId_FK != 5)//Cat_TypeInvoiceId_FK==5=>servicio
            {
                if (i.Invoice.CustomerShipTo.TypeOperationId == 1)
                {
                    this.Impuesto = 0;
                }
            }
            this.RetentionAmount = i.RetentionAmount;
            this.Seller = i.PickingListItem != null ? i.PickingListItem.SaleItem.Sale.User_Seller != null ? i.PickingListItem.SaleItem.Sale.User_Seller.FullName : "" : "";

            this.Discount = (i.Discount != null && i.Discount > 0);
            if (this.Discount)
                this.DiscountValue = i.Discount;
        }

        public InvoiceItemVM(CFDI_InvoiceItem i, decimal IVA)
        {
            this.Id = i.Id;
            this.FolioNomenclature = string.Format("{0}{1}", i.Invoice.Company.CompanyStartFolio.PrefixPickingList, i.PickingListItem.PickingList.Folio);
            this.Observation = i.Observations;
            this.Article = string.Format("{0} | {1}", i.Article.Code, i.Article.Name);
            this.UnitOfMeasure = i.Article.UnitOfMeasure.Code;
            this.UnitPrice = i.UnitPrice;
            this.Importe = i.Amount;
            this.QuantityToBeSupplied = (i.Amount / this.UnitPrice);
            this.ImportRequest = i.ImportRequest;
            this.RetentionAmount = i.RetentionAmount;
        }

        public InvoiceItemVM(PickingListItem P, string PrefixPIL, decimal IVA)
        {
            this.Id = P.Id;
            this.SA_SaleItemId_FK = P.SA_SaleItemId_FK;
            this.Article = string.Format("{0} | {1}", P.SaleItem.Article.Code, P.SaleItem.Article.Name);
            this.ArticleId = P.SaleItem.Cat_ArticleId_FK;
            this.Code_SAT = string.Format("{0} | {1}", P.SaleItem.Article.SAT_ProdServ_Key, P.SaleItem.Article.SAT_ProdServ_KeyDescription);
            this.UnitPrice = P.SaleItem.UnitPrice;
            this.UnitOfMeasure = string.Format("{0} | {1}", P.SaleItem.UnitOfMeasure.Code, P.SaleItem.UnitOfMeasure.Name);

            this.QuantityToBeSupplied = P.AssortedQuantity;
            this.Inventory = P.SaleItem.Article.Inventory;

            if (P.SaleItem.Sale.Sys_TypeSaleId_FK==(int)EnumTypeSales.ManifiestoSalida)
            {
                
                if(P.SaleItem.Article.UnitOfMeasure.CodeSat == "KGM")
                {
                   this.QuantityToBeSupplied= P.PickingListItemManifiesto.Sum(a => a.NetWeight);
                }
            }

            
            this.AverageCost = P.SaleItem.Article.AverageCost;
            this.ItemSaleIndex = P.SaleItem.Index;
            this.ItemSaleIndex = P.SaleItem.Index;
            this.Observation = P.Observations ?? "";

            if (P.SaleItem.Article.Sys_TypeTaxeId_FK == 2)
            {
                foreach (var tax in P.SaleItem.Article.ArticleTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && !a.ValueTaxes.Percentage))
                {
                    this.UnitPrice -= tax.ValueTaxes.Value;
                }

                foreach (var tax in P.SaleItem.Article.ArticleTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && a.ValueTaxes.Percentage))
                {
                    this.UnitPrice = (Tofixed._Tofixed((P.SaleItem.UnitPrice / (1 + (tax.ValueTaxes.Value / 100))), 6));
                }
            }

            if (P.SaleItem.Article.Inventory == false)
            {
                this.QuantityToBeSupplied = P.Quantity;
                foreach (var tax in P.SaleItem.Article.ArticleTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && !a.ValueTaxes.Percentage))
                {
                    this.UnitPrice -= tax.ValueTaxes.Value;
                }

                foreach (var tax in P.SaleItem.Article.ArticleTaxes.Where(a => a.ValueTaxes.TaxClassId_FK == 1 && a.ValueTaxes.Percentage))
                {
                    this.UnitPrice = (Tofixed._Tofixed((P.SaleItem.UnitPrice / (1 + (tax.ValueTaxes.Value / 100))), 6));
                }
            }
            //this.Importe = DecimalPrecision!=null? decimal.Round(
            //                (decimal)(this.QuantityToBeSupplied * this.UnitPrice),
            //                (int)DecimalPrecision,
            //                MidpointRounding.AwayFromZero
            //                ) : this.QuantityToBeSupplied * this.UnitPrice;

            this.Importe = this.QuantityToBeSupplied * this.UnitPrice;

            if (!P.SaleItem.Sale.Customer.Foreign && P.SaleItem.Sale.CustomerShipTo.TypeOperationId != 1 && !P.SaleItem.ZeroRate)
                this.Impuesto = (this.Importe * IVA) / 100;
            else
                this.Impuesto = 0;

        }

        public InvoiceItemVM(CFDI_InvoiceItem i)
        {
            this.Id = i.Id;
            this.Observation = i.Observations;
          

            this.Inventory = i.Article.Inventory;
            if (i.PickingListItem != null)
            {
                this.Article = i.PickingListItem.AlternateInvoiceText ? i.PickingListItem.InvoiceText : string.Format("{0} | {1}", i.Article.Code, i.Article.Name);//i.Article.Code; //string.Format("{0} | {1}", i.Article.Code, i.Article.Name);
                this.ItemSaleIndex = i.SaleItem.Index;
            }
            else
            {
                this.Article = string.Format("{0} | {1}", i.Article.Code, i.Article.Name);
            }
            this.Code_SAT = i.Article.SAT_ProdServ_Key;

            this.ItemCode = i.Article.Code;
            this.NoIdenticacion = string.Format("{0}{1}", i.Article.Code, i.Article.Name);
            this.ArticleName = i.Article.Name;
            this.UnitOfMeasure = i.Article.UnitOfMeasure.Code;
            this.UM_Code_SAT = i.Article.UnitOfMeasure.CodeSat;
            this.UMSAT = string.Format("{0} | {1}", i.Article.UnitOfMeasure.CodeSat, i.Article.UnitOfMeasure.DescriptionSAT);
            this.UnitPrice = i.UnitPrice;
            this.Importe = i.Amount;
            this.Observation = i.Observations;
            this.QuantityToBeSupplied = i.Invoice.Cat_SAT_TypeDocumentId_FK != 3 ? (i.Amount / (this.UnitPrice == 0 ? 1 : this.UnitPrice)) : 0;
          

            if (i.PickingListItem != null)
            {
                this.FolioNomenclature = string.Format("{0}{1}", i.Invoice.Company.CompanyStartFolio.PrefixPickingList, i.PickingListItem.PickingList.Folio);

                this.UnitOfMeasure = i.PickingListItem.SaleItem.UnitOfMeasure.Code;
                this.UMSAT = string.Format("{0} | {1}", i.PickingListItem.SaleItem.UnitOfMeasure.CodeSat, i.PickingListItem.SaleItem.UnitOfMeasure.DescriptionSAT);

            }
            this.Lst_item_items = new List<InvoiceItem_ItemVM>
            {
                new InvoiceItem_ItemVM(i, i.Invoice.IVA)
            };
            this.ImportRequest = i.ImportRequest;
            this.RetentionAmount = i.RetentionAmount;
            this.Lst_InvoiceItemTaxVM = new List<InvoiceItemTaxVM>();
            foreach (var tax in i.CFDI_InvoiceItemTaxes)
            {
                Lst_InvoiceItemTaxVM.Add(new InvoiceItemTaxVM(tax));
            }

            if (i.PickingListItem != null)
            {
                if (i.PickingListItem.PickingListItemManifiesto != null)
                {
                    if (this.UM_Code_SAT == "KGM")
                    {
                        this.QuantityManifiesto = i.PickingListItem.PickingListItemManifiesto.Sum(a => a.NumberBox);
                    }
                    else
                    {
                        this.QuantityManifiesto = i.PickingListItem.PickingListItemManifiesto.Sum(a => a.NetWeight);
                    }

                }

               
            }
            var articuloId = i.Cat_ArticleId_FK;


            var invoiceOR = i.Invoice.InvoiceRelationNC
                .Select(x => x.Invoice_OR)
                .FirstOrDefault();

            if (invoiceOR != null && i.CFDI_CreditNoteExtraInfo==null)
            {
                var invoiceItem = invoiceOR.CFDI_InvoiceItem?
                    .FirstOrDefault(x => x.Cat_ArticleId_FK == articuloId);

                if (invoiceItem == null)
                    return;

                var unidadMedida = invoiceItem.SaleItem?.UnitOfMeasure;
                this.UnitOfMeasure = unidadMedida?.Code;

                decimal? BoxAverangeWeight = null;

           

                var lots = invoiceItem.PickingListItem?.PickingListItemLot;

                if (lots != null && lots.Any())
                {
                    decimal totalBoxes = 0;
                    decimal TotalCurrentQuantity = 0;

                    foreach (var item in lots)
                    {
                        var lotItem = item?.Warehouse_LotItem;

                        if (lotItem?.BoxAverangeWeight != null && lotItem.BoxAverangeWeight > 0)
                        {
                            TotalCurrentQuantity += item.Quantity;
                            totalBoxes += invoiceItem.Quantity / (decimal)lotItem.BoxAverangeWeight;
                        }
                    }

                    totalBoxes = Math.Ceiling(totalBoxes);

                    if (totalBoxes > 0 && TotalCurrentQuantity > 0)
                    {
                        BoxAverangeWeight = TotalCurrentQuantity / totalBoxes;
                    }
                }

                var saleItem = invoiceItem.SaleItem;
                var article = saleItem?.Article;

                if (saleItem != null && article != null)
                {
                    if (saleItem.Cat_UnitOfMeasureId_FK == article.Cat_UnitOfMeasureId_FK)
                    {
                        if (BoxAverangeWeight != null && BoxAverangeWeight > 0)
                        {
                            this.Cases = (int)decimal.Round(
                                (this.QuantityToBeSupplied ?? 0) / (decimal)BoxAverangeWeight,
                                0,
                                MidpointRounding.AwayFromZero);
                        }
                    }
                    else
                    {
                        if (BoxAverangeWeight != null && BoxAverangeWeight > 0)
                        {
                            this.Cases = (int)(this.QuantityToBeSupplied ?? 0);
                        }
                    }
                }

               
            }
            //Id=2 nota de credito
            if (i.Invoice.Cat_SAT_TypeDocumentId_FK==2)
            {
                if (i.CFDI_CreditNoteExtraInfo != null)
                {


                    var PosiibleCases = i.Quantity / (i.CFDI_CreditNoteExtraInfo.Warehouse_LotItem.BoxAverangeWeight ?? 1);
                    this.Cases = (int)PosiibleCases;
                }
                if (i.CFDI_CreditNoteExtraInfo != null)
                {
                    this.Observation = string.Format("{0} {1}", i.Quantity / (i.CFDI_CreditNoteExtraInfo.Warehouse_LotItem.BoxAverangeWeight ?? 0), Resource.Cases);
                }
            }
            else
            {
                if (i.PickingListItem!=null)
                    this.Cases = Convert.ToInt32 (i.PickingListItem.QuantityCases??0);
            }
        }

        public InvoiceItemVM(CFDI_InvoiceItem i, string PrefixPIL, decimal IVA, bool index,  int? DecimalPrecision)
        {

            this.Id = i.Id;
            this.Inventory = i.Article.Inventory;
            this.Observation = i.Observations;
            if (i.PickingListItem != null)
            {
                this.Article = i.PickingListItem.AlternateInvoiceText ? i.PickingListItem.InvoiceText : string.Format("{0} | {1}", i.Article.Code, i.Article.Name);
                this.ItemSaleIndex = i.SaleItem.Index;
            }
               
            else
                this.Article = string.Format("{0} | {1}", i.Article.Code, i.Article.Name);

            this.ArticleName = i.Article.Name;
            this.Code_SAT = string.Format("{0} | {1}", i.Article.SAT_ProdServ_Key, i.Article.SAT_ProdServ_KeyDescription);
            this.UnitOfMeasure = i.Article.UnitOfMeasure.Code;


            this.UMSAT = string.Format("{0} | {1}", i.Article.UnitOfMeasure.CodeSat, i.Article.UnitOfMeasure.DescriptionSAT);
            this.UnitPrice = i.UnitPrice;
            this.Importe = i.Amount;
            this.Observation = i.Observations;
            this.QuantityToBeSupplied = i.Invoice.Cat_SAT_TypeDocumentId_FK != 3 ? (i.Amount / this.UnitPrice) : 0;

            if (i.PickingListItem != null)
            {
                this.PickingListId = i.PickingListItem.Pil_PickingListId_FK;
                this.FolioNomenclature = string.Format("{0}{1}", PrefixPIL, i.PickingListItem.PickingList.Folio);
                this.UnitOfMeasure = i.PickingListItem.SaleItem.UnitOfMeasure.Code;
                this.UMSAT = string.Format("{0} | {1}", i.PickingListItem.SaleItem.UnitOfMeasure.CodeSat, i.PickingListItem.SaleItem.UnitOfMeasure.DescriptionSAT);
            }
            this.Lst_item_items = new List<InvoiceItem_ItemVM>
            {
                new InvoiceItem_ItemVM(i, IVA)
            };
            this.ImportRequest = i.ImportRequest;
            this.RetentionAmount = i.RetentionAmount;

            this.UnitPrice = i.UnitPrice;
            this.QuantityToBeSupplied = i.Quantity;
            this.Importe = DecimalPrecision!=null? decimal.Round((i.UnitPrice*i.Quantity), (int)DecimalPrecision, MidpointRounding.AwayFromZero): i.Amount;
            
            this.Observation = i.Observations;

            if (!i.Invoice.Customer.Foreign && !i.ZeroRate)
                this.Impuesto = ((i.Amount - (i.Discount == null ? 0 : i.Discount.Value)) * IVA) / 100;
            else
                Impuesto = 0;


            if (i.Invoice.CustomerShipTo != null)
            {
                if (i.Invoice.CustomerShipTo.TypeOperationId == 1)
                {
                    Impuesto = 0;
                }
            }
            if (i.SaleItem != null)
                this.ObservationInSale = i.SaleItem.Comments;

            if (i.PickingListItem != null)
            {
                if (i.PickingListItem.PickingListItemLot.Any())
                {
                    List<string> lst = new List<string>();
                    foreach (var item in i.PickingListItem.PickingListItemLot)
                        lst.Add(item.Warehouse_LotItem.Warehouse_Lot.Lot.ToString());
                    //this.Lots = lst;
                }
                if (i.PickingListItem.SaleItem.Sale.CustomerShipTo.TypeOperationId == 1)
                {
                    Impuesto = 0;
                }

                this.Lst_InvoiceItemTaxVM = new List<InvoiceItemTaxVM>();
                foreach (var tax in i.CFDI_InvoiceItemTaxes)
                    Lst_InvoiceItemTaxVM.Add(new InvoiceItemTaxVM(tax));

            }
        }


        public InvoiceItemVM(Model.SA_POSItems item, decimal? TaxValue)
        {

            this.PosItemId = item.Id;
            this.ArticleId = item.Cat_ItemId_FK;
            this.ArticleName = item.Article.GetFullName_POS;
            this.Code_SAT = item.Article.SAT_ProdServ_Key;
            this.UMSAT = item.Article.UnitOfMeasure.CodeSat;
            this.UnitOfMeasure = item.Article.UnitOfMeasure.Code;
            this.UnitPrice = item.UnitPrice;
            this.QuantityToBeSupplied = item.Quantity;
            this.AverageCost = item.Article.AverageCost;

            

            if(TaxValue==null)
                TaxValue = item.SA_POS.Warehouse.ValueTaxes.Value;
            

          
                this.IVA = TaxValue;


            this.Sys_TypeTaxeId = item.Article.Sys_TypeTaxeId_FK;

            decimal TotalSalePOS = item.Total;

            if (item.SA_POS.RetailTypeSale.FinancialCompanyData == Model.System.enums.Retail.FinancialCompanies.CreditoTotal ||
                item.SA_POS.RetailTypeSale.FinancialCompanyData==Model.System.enums.Retail.FinancialCompanies.Otros ||
                item.SA_POS.RetailTypeSale.FinancialCompanyData == Model.System.enums.Retail.FinancialCompanies.LessPago
                
                )
            {
                this.UnitPrice = (item.SA_POS.SA_POSCreditPayJoy.TotalAmount-item.SA_POS.SA_POSCreditPayJoy.DownPaymentAmount);
                TotalSalePOS = this.UnitPrice.Value;
            }
            


            if (item.Article.Sys_TypeTaxeId_FK==2)//Incluido
            {
                
                this.SubTotal= (TotalSalePOS / (((IVA ?? 0) / 100) + 1));
                this.Impuesto = TotalSalePOS - this.SubTotal;
                this.Importe = TotalSalePOS;
                this.ImpuestoUnitario= this.UnitPrice-(this.UnitPrice / (((IVA ?? 0) / 100) + 1));
            }
            else
            {
                
                this.Impuesto= TotalSalePOS * ((IVA ?? 0) / 100);
                this.SubTotal = TotalSalePOS - this.Impuesto;
                this.Importe = TotalSalePOS + this.Impuesto;
                this.ImpuestoUnitario= TotalSalePOS * ((IVA ?? 0) / 100);
            }

        }
        //, int? DecimalPrecision
        public InvoiceItemVM(Model.CFDI_InvoiceItem item, bool FromPosData)
        {
            this.PosItemId = item.Id;
            this.ArticleId = item.Cat_ArticleId_FK;
            this.ArticleName = item.Article.GetFullName_POS;
            this.Code_SAT = item.Article.SAT_ProdServ_Key;
            this.UMSAT = item.Article.UnitOfMeasure.CodeSat;
            this.UnitPrice = item.UnitPrice;
            this.QuantityToBeSupplied = item.Quantity;
            this.AverageCost = item.UnitPrice;
            //this.Importe = item.Total;

            
            
                this.IVA = item.IVA;
            

          
                this.SubTotal = item.Amount - item.IVA ;
                this.Impuesto = item.IVA;
                this.Importe = item.Amount;
           

        }

        public InvoiceItemVM(Model.PickingListItem item, decimal? TaxValue)
        {
            this.PickingListId = item.Id;
            this.SA_SaleItemId_FK = item.SA_SaleItemId_FK;
            this.ArticleId = item.SaleItem.Cat_ArticleId_FK;
            this.ArticleName = item.SaleItem.Article.GetFullName_POS;
            this.Code_SAT = item.SaleItem.Article.SAT_ProdServ_Key;
            this.UMSAT = item.SaleItem.Article.UnitOfMeasure.CodeSat;
            this.UnitOfMeasure = item.SaleItem.Article.UnitOfMeasure.Code;
            this.UnitPrice = item.SaleItem.UnitPrice;
            this.QuantityToBeSupplied = item.AssortedQuantity;
            this.AverageCost = item.SaleItem.Article.AverageCost;

            this.Inventory = item.SaleItem.Article.Inventory;

            if (TaxValue == null)
                TaxValue = item.SaleItem.Sale.Warehouse.ValueTaxes.Value;



            this.IVA = TaxValue;

            decimal Total = (this.UnitPrice * this.QuantityToBeSupplied)??0;
            this.Sys_TypeTaxeId = item.SaleItem.Article.Sys_TypeTaxeId_FK;
            if (item.SaleItem.Article.Sys_TypeTaxeId_FK == 2)//Incluido
            {
                this.SubTotal = (Total / (((IVA ?? 0) / 100) + 1));
                this.Impuesto = Total - this.SubTotal;
                this.Importe = Total;
                this.ImpuestoUnitario = this.UnitPrice - (this.UnitPrice / (((IVA ?? 0) / 100) + 1));
            }
            else
            {

                this.Impuesto = Total * ((IVA ?? 0) / 100);
                this.SubTotal = Total - this.Impuesto;
                this.Importe = Total + this.Impuesto;
                this.ImpuestoUnitario = Total * ((IVA ?? 0) / 100);
            }

        }

        public InvoiceItemVM() { }
    }
}