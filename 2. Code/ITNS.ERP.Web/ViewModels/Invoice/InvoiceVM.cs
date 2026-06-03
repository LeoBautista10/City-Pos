using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Model.System.enums.Sales;
using ITNS.ERP.Web.Validations.Sales;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.PickingList;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Invoice
{
    public class InvoiceVM : IValidatableObject
    {

        public CfdiVersion? CfdiVersion { get; set; }
        public bool? AddCfDI_Transfer { get; set; } = false;
        public bool WithCartaPorte { get; set; } = false;
        public InvoiceTransferInformationVM InvoiceTransferInformationVM { get; set; }

               
        public int? TraslateId { get; set; }
        public int? Id { get; set; }
        public int? Folio { get; set; }
        public string FolioNomenclature { get; set; }
        public int? SA_SaleId { get; set; }
        public int? Pil_PickingListId { get; set; }
        public bool? FromSalePicking { get; set; }
        public bool? StatusPayment { get; set; }
        public int? Cat_CurrencyId { get; set; }
        public string Currency { get; set; }
        public decimal? ExchangeRate { get; set; }
        public decimal? Total { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? IVA { get; set; }
        public decimal? Paid { get; set; }
        public decimal? ToPay { get; set; }
        public string Observations { get; set; }
        public bool? StatusReturn { get; set; }
        public int? Cat_SAT_WayToPayId { get; set; }
        public int? Cat_SAT_PaymentMethodId { get; set; }
        public int? Cat_SAT_UseCFDIId { get; set; }
        public string User { get; set; }
        public List<string> Seller { get; set; }
        public DateTime Date { get; set; }
        public int? CustomerId { get; set; }
        public string Customer { get; set; }
        public int? ShipTo { get; set; }
        public string ShipTos { get; set; }
        public List<InvoiceItemVM> Lst_items { get; set; } = new List<InvoiceItemVM>();
        
        public List<InvoicePOSVM> Lst_PosItems { get; set; }
        public int? PickingListId { get; set; }
        public int InvoiceStatusId_FK { get; set; }
        public string PurchaseOrder { get; set; }
        public string Created_Date { get; set; }
        public int? Cat_PaymentTermsId { get; set; }
        public decimal AmounMNX { get; set; }
        public decimal AmountUSD { get; set; }

        public DateTime DateInvoice { get; set; }

        public List<DateTime> DateInvoiceList { get; set; }

        public CompanyVM _Company { get; set; }

        public string UUID { get; set; }


        public int StatusID { get; set; }
        public string Status { get; set; }
        public bool InvoiceWithNCorCP { get; set; }
        public string TypeInvoiceName { get; set; }

        public bool Retention { get; set; }
        public bool RetentionLocal { get; set; }
        public int? ValueTaxes_RL_Id { get; set; }
        public decimal? Retention_local_Rate { get; set; }
        public decimal? RetentionRate { get; set; }
        public decimal? RetentionAmount { get; set; }
        public int? TaxeId { get; set; }
        public decimal? TaxValueRetention { get; set; }
        public bool? Foreign { get; set; }
        public int? TypeSale { get; set; }
        public bool MoreOneTypeOfSale { get; set; }
        public bool SaleProject { get; set; }

        public int? ValueTaxesId { get; set; }
        public string ValueTaxes { get; set; }
        public bool WithIVA { get; set; }
        public bool OrderReference { get; set; }
        public int? ReferenceId { get; set; }
        public bool? ZeroRate { get; set; }
        public bool HaveAnyCN { get; set; }

        public List<string> InvoiceFolio { get; set; }
        public bool Discount { get; set; }
        public decimal? DiscountRate { get; set; }
        public decimal? DiscountAmont { get; set; }
        public decimal? VAT_Rate { get; set; }
        public bool PDFInvoiceTaxDetail { get; set; }
        public bool IsItCompleteGetTaxesPerItem { get; set; }
        public bool TaxInclude { get; set; }
        public bool FromPortalC { get; set; }

        public bool Product { get; set; }
        public bool StartDateCanBeModifiedForCreditDays { get; set; }
        public DateTime? StartDateForCreditDays { get; set; }

        public HttpPostedFileBase xml { get; set; }
        public HttpPostedFileBase pdf { get; set; }
        public HttpPostedFileBase Other { get; set; }
        public int? AppliedTo_Id { get; set; }
        public string AppliedTo_UUID { get; set; }
        public string AppliedTo_Folio { get; set; }
        public bool FromSellerCenter { get; set; } = false;

        public bool ErrorInvoiceTraslate { get; set; }
        public List<SelectListItem> BankTransaction { get; set; }
        public string PaymentMethod { get; set; }
        public List<SelectListItem> CP { get; set; }

        public string CustomerRFC { get; set; }
        public string BankName { get; set; }
        public string OperationNumer { get; set; }
        public DateTime Date_Bank { get; set; }
        public List<decimal> InvoiceDetail { get; set; }
        public string WayToPay { get; set; }

        public int? WarehouseId { get; set; }
        public string Warehouse { get; set; }

        public   DateTime? DateStart { get; set; }
        public DateTime? DateEnd { get; set; }



        public int? SellerId { get; set; }
        public string SellerName { get; set; }

        public List<string> InvoiceUUID { get; set; }
        public string CPUUID { get; set; }
        public DateTime CPDate { get; set; }
        public List<string> ClaveProducto { get; set; }

        public int? ImpuestoTrasladadoId { get; set; }
        public int? ImpuestoTrasladadoRate { get; set; }
        //public int? ImpuestoTrasladadoId { get; set; }
        public decimal? ImpuestoIVA { get; set; }
        public string SaleOC { get; set; }

        public bool AddInvoicesToLink { get; set; } = false;
        public string Reference { get; set; }

        public List<InvoicesRelatedVM> Lst_InvoicesRelated { get; set; }
        #region InvoiceReplace
        public int IdInvoiceR { get; set; }
        public string UUIDInvoiceR { get; set; }
        public string FolioInvoiceR { get; set; }
        public string InvoiceRStatus { get; set; }
        public bool InvoiceR { get; set; }
        public bool InvoiceR_OR { get; set; }
        public bool CancelInvoiceR { get; set; }

        public decimal? LstAmount { get; set; }
        #endregion

        public InvoiceVM(Model.CFDI_Invoice i, decimal IVA, bool indexInvoice, int? DecimalPrecision)
        {

            if (i.SA_POSInvoice != null && i.SA_POSInvoice.Count>0)
                this.TypeSale =(int)EnumTypeSales.POS;

            this.Id = i.Id;
            this.FromPortalC = i.FromPortalC!=null && i.FromPortalC.Value;
            this.User = i.User.FullName;
            this.Date = i.Created_Date;
            this.Created_Date = i.Created_Date.ToString();
            this.Total =i.Total;
            this.Subtotal = i.SubTotal;
            this.IVA = (i.SubTotal-(i.DiscountAmount==null?0:i.DiscountAmount.Value)) * i.IVA / 100;
            this.FolioNomenclature = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixInvoice, i.Folio);
            if (i.Cat_TypeInvoiceId_FK == 2 || i.Cat_TypeInvoiceId_FK == 3)
                this.FolioNomenclature = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixInvoice, i.Folio);

            this.CustomerId = i.Customer.Id;
            this.Customer =string.Format("{0}-{1}", i.Customer?.Code,i.Customer?.Name);
            this.Cat_CurrencyId = i.Cat_CurrencyId_FK;
            this.Currency = i.Currency != null ? i.Currency.Code : "";
            this.Cat_SAT_PaymentMethodId = i.Cat_SAT_PaymentMethodId_FK;
            this.Cat_PaymentTermsId = i.Cat_PaymentTermsId_FK;

            this.Cat_SAT_WayToPayId = i.Cat_SAT_WayToPayId_FK;
            this.Observations = i.Observations;
            this.UUID = i.UUID;
            this.PurchaseOrder = i.PurchaseOrder;
            this.ShipTos = i.CustomerShipTo != null ? i.CustomerShipTo.Name : "";
            this.ShipTo = i.Cat_CustomerShipToId_FK;

            if (i.CFDI_InvoiceItem.Select(a => a.SaleItem).FirstOrDefault() != null)
            {
                this.ShipTos = i.CFDI_InvoiceItem.Select(a => a.SaleItem.Sale.CustomerShipTo.Name).FirstOrDefault();
                this.ShipTo = this.ShipTo == null ? i.CFDI_InvoiceItem.Select(a => a.SaleItem.Sale.Cat_CustomerShipToId_FK).FirstOrDefault() : 0;
            }
            this.StatusID = i.InvoiceStatusId_FK;
            this.Status = i.InvoiceStatus.Name;
            this.ExchangeRate = i.ExchangeRate;


            this.Retention = i.Retention;
            this.RetentionAmount = i.RetentionAmount;
            this.RetentionRate = i.RetentionRate;
            this.TaxValueRetention = i.RetentionRate;
            

            this.WithIVA = (i.IVA >= 0);
            
            this.ZeroRate = i.ZeroRate;

            this.HaveAnyCN = i.InvoiceRelationAP.Any();

            this.Discount = (i.DiscountRate != null && i.DiscountRate > 0);
            this.DiscountRate = i.DiscountRate;
            this.DiscountAmont = i.DiscountAmount;
            this.PDFInvoiceTaxDetail = (i.InvoiceTaxSummary != null && i.InvoiceTaxSummary.Value);
            this.StartDateCanBeModifiedForCreditDays = i.Company.CompanySystemAlteration.StartDateCanBeModifiedForCreditDays;

            if (i.CFDI_InvoiceItem != null)
            {
                if (this.TypeSale ==(int)EnumTypeSales.POS)
                {
                    this.WarehouseId = i.CFDI_InvoiceItem.FirstOrDefault()?.SA_POSItems.SA_POS.Cat_BranchOfficeId_FK;
                    this.Warehouse = i.CFDI_InvoiceItem.FirstOrDefault()?.SA_POSItems.SA_POS.Warehouse.Name;
                    this.IVA = i.IVA;
                    var POSData = i.CFDI_InvoiceItem.Select(a => a.SA_POSItems.SA_POSId_FK).Distinct().ToList();
                    List<InvoicePOSVM> InvoicePOS = new List<InvoicePOSVM>();
                    foreach(var posId in POSData)
                    {
                        var ItemsPos = i.CFDI_InvoiceItem.Where(a => a.SA_POSItems.SA_POSId_FK == posId).ToList();
                   
                        InvoicePOSVM posvm = new InvoicePOSVM
                        {
                            Folio = ItemsPos.First().SA_POSItems.SA_POS.Folio,
                            WarehouseId = ItemsPos.First().SA_POSItems.SA_POS.Cat_BranchOfficeId_FK,
                            OperationToInvoiceId = ItemsPos.First().SA_POSItems.SA_POSId_FK
                           
                            
                        };

                        
                        foreach (var item in ItemsPos)
                        {
                            
                            posvm.Items.Add(new InvoiceItemVM(item, true));
                        }

                        posvm.SubTotal = posvm.Items.Sum(a => a.SubTotal);
                        posvm.TotalTaxes =  posvm.Items.Sum(a => a.Impuesto);
                        posvm.Total = posvm.Items.Sum(a => a.Importe);

                        InvoicePOS.Add(posvm);
                    }
                    this.Lst_PosItems = InvoicePOS;
                    //i.CFDI_InvoiceItem.ToList().ForEach(itemPos => this.Lst_PosItems.Add(new InvoicePOSVM(itemPos)));
                }
                else
                {
                    string PrefixPickingList = i.Company.CompanyStartFolio.PrefixPickingList;
                    List<InvoiceItemVM> Lst = i.CFDI_InvoiceItem.Select(a => new InvoiceItemVM(a, PrefixPickingList, IVA, true, i.Company.CompanySystemAlteration.DecimalPrecision)).ToList();
                    this.Lst_items = Lst;
                    
                }
                if (i.Company.CompanySystemAlteration.DecimalPrecision!=null)
                {
                    this.Subtotal = this.Lst_items.Sum(a => a.Importe);
                    this.IVA = (this.Subtotal - (i.DiscountAmount == null ? 0 : i.DiscountAmount.Value)) * i.IVA / 100;
                    
                    this.Total = this.Lst_items.Sum(a => a.Importe)+ this.IVA;
                }
               
            }
           
            

            if (i.Cat_ValueTaxesId_FK != null)
            {
                this.ValueTaxes = string.Format("{0} | {1} | {2}%"
                    , i.ValueTaxes.TaxClass.Name
                    , i.ValueTaxes.Taxes.Name
                    , i.RetentionRate.Value.ToString("n2")
                );
            }

            //if (i.SubTotal == i.Total)
            //    this.WithIVA = false;
            //else
            //    this.WithIVA = true;

            this.StartDateForCreditDays = i.StartDateForCreditDays;

            this.AddCfDI_Transfer = i.ThisInvoiceHasAnyTransferInvoice;

            if (this.AddCfDI_Transfer==true)
            {
                var InvoiceTransfer = i.CFDI_InvoiceChildren.Where(a => a.Cat_TypeInvoiceId_FK == 7).FirstOrDefault();

                if (InvoiceTransfer != null)
                    this.ErrorInvoiceTraslate = string.IsNullOrEmpty(InvoiceTransfer.UUID);

            }


            if (i.CFDI_InvoiceTransferInformation != null)
            {
                this.WithCartaPorte = true;
                this.InvoiceTransferInformationVM = new InvoiceTransferInformationVM(i.CFDI_InvoiceTransferInformation);
            }
            else
            {
                this.WithCartaPorte = false;
            }



            this.Cat_SAT_UseCFDIId = i.Cat_SAT_UseCFDIId_FK;
            if (i.InvoiceInvoicesRelatedAP.Any())
            {
                this.Lst_InvoicesRelated = i.InvoiceInvoicesRelatedAP.Select(a => new InvoicesRelatedVM(a)).ToList();
                this.AddInvoicesToLink = this.Lst_InvoicesRelated.Count > 0;
            }

            this.Reference = i.Reference;
        }

        public InvoiceVM(Model.CFDI_Invoice i, string PrefixPicking, decimal IVA)
        {
            this.Id = i.Id;
            this.FromPortalC = i.FromPortalC == null ? false : i.FromPortalC.Value;
            this.User = i.User.FullName;
            this.Date = i.Created_Date;
            this.Created_Date = i.Created_Date.ToString();
            this.Total = i.Total;
            this.FolioNomenclature = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixInvoice, i.Folio);
            if (i.Cat_TypeInvoiceId_FK == 2 || i.Cat_TypeInvoiceId_FK == 3)
                this.FolioNomenclature = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixInvoice, i.Folio);

            this.CustomerId = i.Customer.Id;
            this.Cat_CurrencyId = i.Cat_CurrencyId_FK;
            this.Currency = i.Currency != null ? i.Currency.Code : "";
            this.Cat_SAT_PaymentMethodId = i.Cat_SAT_PaymentMethodId_FK;
            this.Cat_SAT_WayToPayId = i.Cat_SAT_WayToPayId_FK;
            this.Observations = i.Observations;
            this.UUID = i.UUID;
            this.PurchaseOrder = i.PurchaseOrder;
            this.ShipTos = i.CustomerShipTo != null ? i.CustomerShipTo.Name : "";
            if (i.CFDI_InvoiceItem.Select(a => a.SaleItem).FirstOrDefault() != null)
                this.ShipTos = i.CFDI_InvoiceItem.Select(a => a.SaleItem.Sale.CustomerShipTo.Name).FirstOrDefault();
            this.StatusID = i.InvoiceStatusId_FK;
            this.Status = i.InvoiceStatus.Name;
            this.ExchangeRate = i.ExchangeRate;


            if (i.CFDI_InvoiceItem != null)
            {
                List<InvoiceItemVM> Lst = new List<InvoiceItemVM>();
                foreach (var item in i.CFDI_InvoiceItem)
                    Lst.Add(new InvoiceItemVM(item));

                this.Lst_items = Lst;
            }
            this.Retention = i.Retention;
            this.RetentionAmount = i.RetentionAmount;
            this.RetentionRate = i.RetentionRate;
            this.TaxValueRetention = i.RetentionRate;


            //if (i.SubTotal == i.Total)
            //    this.WithIVA = false;
            //else
            //    this.WithIVA = true;

            this.WithIVA = (i.IVA >= 0);
            this.Discount = (i.DiscountRate != null && i.DiscountRate > 0);
            this.DiscountRate = i.DiscountAmount;

            if (i.CFDI_InvoiceTransferInformation != null)
                this.InvoiceTransferInformationVM = new InvoiceTransferInformationVM(i.CFDI_InvoiceTransferInformation);

        }

        public InvoiceVM(Model.CFDI_Invoice I, decimal USD, decimal MNX, string PrefixPIL)
        {

            this.Id = I.Id;
            this.FromPortalC = I.FromPortalC != null && I.FromPortalC.Value;
            this.FolioNomenclature = string.Format("{0}{1}", I.Company.CompanyStartFolio.PrefixInvoice, I.Folio);
            this.Foreign = I.Customer.Foreign;
            if (I.Cat_TypeInvoiceId_FK == 2 || I.Cat_TypeInvoiceId_FK == 3)
            {
                this.FolioNomenclature = string.Format("{0}{1}", I.Company.CompanyStartFolio.PrefixCreditNote, I.Folio);
            }
            this.Warehouse = I.Warehouse?.Name;
            this.User = I.User.FullName;
            this.Date = I.Created_Date;
            this.Created_Date = I.Created_Date.ToString();
            this.UUID = I.UUID;
            this.CustomerId = I.Cat_CustomerId_FK;
            this.Cat_CurrencyId = I.Cat_CurrencyId_FK;
            this.Currency = I.Currency != null ? I.Currency.Code : "";
            this.ExchangeRate = I.ExchangeRate;
            this.Cat_SAT_WayToPayId = I.Cat_SAT_WayToPayId_FK;
            this.Cat_SAT_PaymentMethodId = I.Cat_SAT_PaymentMethodId_FK;
            this.Observations = I.Observations;
            this.Customer = string.Format("{0} | {1}", I.Customer.Code, I.Customer.Name);

            this.StatusID = I.InvoiceStatusId_FK;
            this.Status = I.InvoiceStatus.Name;
            this.PurchaseOrder = I.PurchaseOrder;

            this.OrderReference = I.SA_SaleReferenceId_FK != null;
            this.ReferenceId = I.SA_SaleReferenceId_FK;
            this.ZeroRate = I.ZeroRate;
            if (I.InvoiceRelationAP.Any(a => a.Invoice_NC?.InvoiceStatusId_FK != 9 && a.Invoice_NC?.InvoiceStatusId_FK != 10) ||
                     I.TransactionInvoice.Any())
                this.InvoiceWithNCorCP = true;


            foreach (var sus in I.InvoiceInvoicesRelatedAP)
            {
                this.IdInvoiceR = sus.InvoiceId_OR_FK;
                this.UUIDInvoiceR = sus.Invoice_OR?.UUID;
                this.InvoiceR = true;
                this.CancelInvoiceR = sus.Invoice_OR?.InvoiceStatusId_FK == 9 || sus.Invoice_OR?.InvoiceStatusId_FK == 8? true : false;
                this.InvoiceRStatus = sus.Invoice_OR?.InvoiceStatus?.Name;
                this.FolioInvoiceR = string.Format("{0}{1}", I.Company.CompanyStartFolio.PrefixInvoice, sus.Invoice_OR.Folio);
            }
            foreach (var sus in I.InvoiceInvoicesRelatedOR)
            {
                this.IdInvoiceR = sus.InvoiceId_AP_FK;
                this.UUIDInvoiceR = sus.Invoice_AP?.UUID;
                this.InvoiceR_OR = true; 
                this.FolioInvoiceR = string.Format("{0}{1}", I.Company.CompanyStartFolio.PrefixInvoice, sus.Invoice_AP?.Folio);
            }


            if (I.CustomerShipTo != null)
            {
                if(I.CustomerShipTo.CustomsRegime==null)
                    this.ShipTos = I.CustomerShipTo.Name;
                else
                    this.ShipTos = string.Format("{0} ({1})", I.CustomerShipTo.Name, I.CustomerShipTo.CustomsRegime.Code);
                
            }  
            else
            {
                if (I.CFDI_InvoiceItem.Any(a => a.SA_SaleItemId_FK != null))
                {
                    var Ship = I.CFDI_InvoiceItem.Select(a => a.SaleItem.Sale.CustomerShipTo).FirstOrDefault();

                    if (Ship != null)
                    {
                        if(Ship.CustomsRegime!=null)
                            this.ShipTos = string.Format("{0} ({1})", Ship.Name, Ship.CustomsRegime.Code);
                        else
                        this.ShipTos = Ship.Name;
                    }

                    var SellerNamesUser = I.CFDI_InvoiceItem.Select(a => a.SaleItem.Sale.User_Seller).FirstOrDefault();

                    if (SellerNamesUser != null)
                    {
                        this.SellerId = SellerNamesUser.Id;
                        this.SellerName = SellerNamesUser.FullName;
                    } 
                }

            }

            if(I.Seller!=null)
            {
                this.SellerId = I.Seller.Id;
                this.SellerName = I.Seller.FullName;
            }

            this.Total = I.Total;
            this.ToPay = I.ToPay;

            if (I.Cat_TypeInvoiceId_FK == 4)
            {
                decimal? use = 0;
                if (I.InvoiceRelationOR != null && I.InvoiceRelationOR.Count() != 0)
                    use = I.InvoiceRelationOR.Where(w => w.Invoice_NC != null).Where(w => w.Invoice_NC.InvoiceStatusId_FK != 9).Sum(s => s.Amount);
                this.Total = (I.Total - use == null ? 0 : I.Total - use);
            }

            if (I.Cat_CurrencyId_FK == 2)
            {
                this.AmountUSD = I.ToPay;
                this.AmounMNX = I.ToPay * I.ExchangeRate;
            }
            else
            {
                this.AmounMNX = I.ToPay;
                this.AmountUSD = I.ToPay / I.ExchangeRate;
            }

            this.InvoiceStatusId_FK = I.InvoiceStatusId_FK;

            if (I.CFDI_InvoiceItem != null)
            {
                List<InvoiceItemVM> lst = new List<InvoiceItemVM>();
                foreach (var item in I.CFDI_InvoiceItem)
                    lst.Add(new InvoiceItemVM(item, PrefixPIL));

                this.Lst_items = lst;
            }
            this.LstAmount = this.Lst_items.Sum(z => z.ImporteViwer);
            this.Cat_SAT_UseCFDIId = I.Cat_SAT_UseCFDIId_FK;
            this.TypeInvoiceName = I.TypeInvoice.Name;

            this.Retention = I.Retention;
            this.RetentionAmount = I.RetentionAmount;
            this.RetentionRate = I.RetentionRate;
            this.TaxValueRetention = I.RetentionRate;


            if (I.SubTotal == I.Total)
                this.WithIVA = false;
            else
                this.WithIVA = true;
            this.Discount = (I.DiscountRate != null && I.DiscountRate > 0);
            this.DiscountRate = I.DiscountAmount;

            if (I.CFDI_InvoiceTransferInformation != null) 
                this.InvoiceTransferInformationVM = new InvoiceTransferInformationVM(I.CFDI_InvoiceTransferInformation);
            this.WithCartaPorte = I.CFDI_InvoiceTransferInformation != null;

            if (I.InvoiceInvoicesRelatedAP.Any())
            {
                this.Lst_InvoicesRelated = I.InvoiceInvoicesRelatedAP.Select(a => new InvoicesRelatedVM(a)).ToList();
                this.AddInvoicesToLink = this.Lst_InvoicesRelated.Count > 0;
            }
        }

        public InvoiceVM(Model.PickingList l, string PrefixPIL, decimal IVA)
        {

            this.PickingListId = l.Id;
            this.FolioNomenclature = string.Format("{0}{1}", PrefixPIL, l.Folio);
            this.SaleOC = l.Sale.PurchaseOrder;
            this.VAT_Rate = IVA;
            this.Reference = l.Sale.Reference;
            if (l.PickingListItem != null)
            {
                List<InvoiceItemVM> lst = new List<InvoiceItemVM>();



                var ItemsNoInventory = l.PickingListItem.Where(a => !a.SaleItem.Article.Inventory && a.AssortedQuantity > 0);
                foreach (var item in ItemsNoInventory)
                    lst.Add(new InvoiceItemVM(item, PrefixPIL, IVA));

                var ItemsInventory = l.PickingListItem.Where(a => a.AssortedQuantity > 0 && a.SaleItem.Article.Inventory);

                foreach (var item in ItemsInventory)
                {
                    if (item.Kit)
                    {
                        if(!lst.Any(a=> a.SA_SaleItemId_FK==item.SA_SaleItemId_FK))
                        lst.Add(new InvoiceItemVM(item, PrefixPIL, IVA));
                    }
                    else
                    {
                        lst.Add(new InvoiceItemVM(item, PrefixPIL, IVA));
                    }
                }
              

                this.Lst_items = lst.OrderBy(z => z.ItemSaleIndex).ToList();
            }

        }

        public InvoiceVM(Model.CFDI_Invoice I, decimal USD, decimal MNX, string PrefixPIL, bool Index)
        {

            this.Id = I.Id;
            this.FromPortalC = I.FromPortalC == null ? false : I.FromPortalC.Value;
            this.FolioNomenclature = string.Format("{0}{1}", I.Company.CompanyStartFolio.PrefixInvoice, I.Folio);
            if (I.Cat_TypeInvoiceId_FK == 2 || I.Cat_TypeInvoiceId_FK == 3)
            {
                this.FolioNomenclature = string.Format("{0}{1}", I.Company.CompanyStartFolio.PrefixCreditNote, I.Folio);
            }
            this.User = I.User.FullName;
            this.CustomerRFC = I.Customer.RFC;

            ///NOTA!!
            ///+la factura no se liga con la venta, la factura se liga con el pcking y el picking ala venta
            ///



            this.Date = I.Created_Date;
            this.Created_Date = I.Created_Date.ToString();
            this.UUID = I.UUID;
            this.CustomerId = I.Cat_CustomerId_FK;
            this.Cat_CurrencyId = I.Cat_CurrencyId_FK;
            this.Currency = I.Currency != null ? I.Currency.Code : "";
            this.ExchangeRate = I.ExchangeRate;
            this.Cat_SAT_WayToPayId = I.Cat_SAT_WayToPayId_FK;
            this.Cat_SAT_PaymentMethodId = I.Cat_SAT_PaymentMethodId_FK;
            this.Observations = I.Observations;
            this.Customer = string.Format("{0} | {1}", I.Customer.Code, I.Customer.Name);

            this.StatusID = I.InvoiceStatusId_FK;
            this.Status = I.InvoiceStatus.Name;
            this.PurchaseOrder = I.PurchaseOrder;


            if (I.CFDI_InvoiceChildren != null && I.CFDI_InvoiceChildren.Count > 0)
            {
                if (I.CFDI_InvoiceChildren.FirstOrDefault().InvoiceStatusId_FK != 9)
                    this.TraslateId = I.CFDI_InvoiceChildren.FirstOrDefault().Id;
                
            }
                

            if (I.InvoiceRelationAP.Any(a => a.Invoice_NC.InvoiceStatusId_FK != 9 && a.Invoice_NC.InvoiceStatusId_FK != 10) ||
                 I.TransactionInvoice.Any())
                this.InvoiceWithNCorCP = true;

            if (I.CustomerShipTo != null)
                this.ShipTos = I.CustomerShipTo.Name;
            else
            {
                if (I.CFDI_InvoiceItem.Any(a => a.SA_SaleItemId_FK != null))
                {
                    var Ship = I.CFDI_InvoiceItem.Select(a => a.SaleItem.Sale.CustomerShipTo.Name).FirstOrDefault();

                    if (Ship != null)
                        this.ShipTos = Ship;
                }

            }

            if (I.InvoiceStatusId_FK == 9 || I.InvoiceStatusId_FK == 10)
            {
                this.Total = 0;
            }
            else
            {
                this.Total = I.Total;
            }

            if (I.Cat_CurrencyId_FK == 2)
            {
                this.AmountUSD = this.Total.Value;
                this.AmounMNX = 0;
            }
            else
            {
                this.AmounMNX = this.Total.Value;
                this.AmountUSD = 0;
            }

            this.InvoiceStatusId_FK = I.InvoiceStatusId_FK;

            if (I.CFDI_InvoiceItem != null)
            {
                List<InvoiceItemVM> lst = new List<InvoiceItemVM>();
                this.Seller = new List<string>();
                foreach (var item in I.CFDI_InvoiceItem)
                {
                    InvoiceItemVM invoiceItem = new InvoiceItemVM(item, PrefixPIL);
                    lst.Add(invoiceItem);

                    if (invoiceItem.Seller != "" && invoiceItem.Seller != null)
                    {
                        if (!this.Seller.Any(a => a == invoiceItem.Seller))
                            this.Seller.Add(invoiceItem.Seller);
                    }
                }

                this.Lst_items = lst;
            }
            this.LstAmount = this.Lst_items.Sum(z => z.ImporteViwer);
            this.Retention = I.Retention;
            this.RetentionAmount = I.RetentionAmount;
            this.RetentionRate = I.RetentionRate;
            this.TaxValueRetention = I.RetentionRate;
            this.HaveAnyCN = I.InvoiceRelationAP.Any(a => a.Invoice_NC.InvoiceStatusId_FK != 9 && a.Invoice_NC.InvoiceStatusId_FK != 10);
            this.Discount = (I.DiscountRate != null && I.DiscountRate > 0);
            this.DiscountRate = I.DiscountAmount;

            if (I.CFDI_InvoiceTransferInformation != null)
                this.InvoiceTransferInformationVM = new InvoiceTransferInformationVM(I.CFDI_InvoiceTransferInformation);


            this.ImpuestoIVA = I.IVA;

            if (I.Warehouse != null)
                this.ShipTos = string.Format("{0} {1}", I.Warehouse.Code, I.Warehouse.Name);

        }

        public InvoiceVM(Model.CFDI_Invoice I, string PrefixPayment)
        {

            this.Id = I.Id;
            this.FromPortalC = I.FromPortalC == null ? false : I.FromPortalC.Value;
            this.FolioNomenclature = string.Format("{0}{1}", PrefixPayment, I.Folio);
            if (I.Cat_TypeInvoiceId_FK == 2 || I.Cat_TypeInvoiceId_FK == 3)
            {
                this.FolioNomenclature = string.Format("{0}{1}", I.Company.CompanyStartFolio.PrefixCreditNote, I.Folio);
            }
            this.User = I.User.FullName;
            this.Date = I.Created_Date;
            this.Created_Date = I.Created_Date.ToString();
            this.UUID = I.UUID;
            this.CustomerId = I.Cat_CustomerId_FK;
            this.Cat_CurrencyId = I.Cat_CurrencyId_FK;
            this.Currency = I.Currency != null ? I.Currency.Code : "";
            this.ExchangeRate = I.ExchangeRate;
            this.Cat_SAT_WayToPayId = I.Cat_SAT_WayToPayId_FK;
            this.Cat_SAT_PaymentMethodId = I.Cat_SAT_PaymentMethodId_FK;
            this.Observations = I.Observations;
            this.Customer = string.Format("{0} | {1}", I.Customer.Code, I.Customer.Name);

            this.StatusID = I.InvoiceStatusId_FK;
            this.Status = I.InvoiceStatus.Name;
            this.PurchaseOrder = I.PurchaseOrder;


            if (I.InvoiceRelationAP.Any(a => a.Invoice_NC.InvoiceStatusId_FK != 9 && a.Invoice_NC.InvoiceStatusId_FK != 10) ||
               I.TransactionInvoice.Any())
                this.InvoiceWithNCorCP = true;

            if (I.InvoiceStatusId_FK == 9 || I.InvoiceStatusId_FK == 10)
            {
                this.Total = I.Total;
                this.ExchangeRate = I.ExchangeRate;
            }
            else
            {
                this.Total = I.BankTransaction.Sum(a => a.Deposit);
                this.ExchangeRate = I.BankTransaction.Max(a => a.ExchangeRate);
            }

            if (I.Cat_CurrencyId_FK == 2)
            {
                this.AmountUSD = this.Total.Value;
                this.AmounMNX = 0;
            }
            else
            {
                this.AmounMNX = this.Total.Value;
                this.AmountUSD = 0;
            }

            this.InvoiceStatusId_FK = I.InvoiceStatusId_FK;

            this.Retention = I.Retention;
            this.RetentionAmount = I.RetentionAmount;
            this.RetentionRate = I.RetentionRate;
            this.TaxValueRetention = I.RetentionRate;

            this.Discount = (I.DiscountRate != null && I.DiscountRate > 0);
            this.DiscountRate = I.DiscountAmount;

            if (I.CFDI_InvoiceTransferInformation != null)
                this.InvoiceTransferInformationVM = new InvoiceTransferInformationVM(I.CFDI_InvoiceTransferInformation);
        }

        public InvoiceVM(Model.CFDI_Invoice I)
        {

            this.Id = I.Id;
            this.FromPortalC = I.FromPortalC == null ? false : I.FromPortalC.Value;
            //this.FolioNomenclature = string.Format("{0}{1}", I.Company.CompanyStartFolio.PrefixInvoice, I.Folio);
            //if (I.Cat_TypeInvoiceId_FK == 2 || I.Cat_TypeInvoiceId_FK == 3)
                
            
            this.User = I.User.FullName;
            this.Date = I.Created_Date;
            this.Created_Date = I.Created_Date.ToString();
            this.UUID = I.UUID;
            this.CustomerId = I.Cat_CustomerId_FK;
            this.Cat_CurrencyId = I.Cat_CurrencyId_FK;
            this.Currency = I.Currency != null ? I.Currency.Code : "";
            this.ExchangeRate = I.ExchangeRate;
            this.Cat_SAT_WayToPayId = I.Cat_SAT_WayToPayId_FK;
            this.Cat_SAT_PaymentMethodId = I.Cat_SAT_PaymentMethodId_FK;
            this.Observations = I.Observations;
            this.Customer = string.Format("{0} | {1}", I.Customer.Code, I.Customer.Name);

            this.StatusID = I.InvoiceStatusId_FK;
            this.Status = I.InvoiceStatus.Name;
            this.PurchaseOrder = I.PurchaseOrder;

            this.Total = I.Total;
            this.ToPay = I.ToPay;
            this.Subtotal = I.SubTotal;
            this.ExchangeRate = I.ExchangeRate;
            this.AmounMNX = I.Cat_SAT_TypeDocumentId_FK == 1 ? I.Total * I.ExchangeRate : I.Total * I.ExchangeRate * -1;

            this.InvoiceStatusId_FK = I.InvoiceStatusId_FK;

            this.Retention = I.Retention;
            this.RetentionAmount = I.RetentionAmount;
            this.RetentionRate = I.RetentionRate;
            this.TaxValueRetention = I.RetentionRate;


            string PrefixInvoicxe = "";
            switch (I.Cat_TypeInvoiceId_FK)
            {
                case 1://Factura
                    PrefixInvoicxe = I.Company.CompanyStartFolio.PrefixInvoice;
                    break;
                case 2://Nota credito financiera
                    PrefixInvoicxe = I.Company.CompanyStartFolio.PrefixCreditNote;
                    break;
                case 3://Nota credito devolución
                    PrefixInvoicxe = I.Company.CompanyStartFolio.PrefixCreditNote;
                    break;
                case 4://Anticipo
                    break;
                case 5://Servicio
                    PrefixInvoicxe = "Serv";
                    break;
                case 6://Pago
                    break;
                case 7://Traslado
                    PrefixInvoicxe = I.Company.CompanyStartFolio.PrefixInvoiceTraslate;
                    if (I.ParentCFDI_Invoice != null)
                    {
                        this.AppliedTo_Id = I.ParentId;
                        this.AppliedTo_UUID = I.ParentCFDI_Invoice.UUID;
                        this.AppliedTo_Folio = string.Format("{0}{1}", I.Company.CompanyStartFolio.PrefixInvoice, I.ParentCFDI_Invoice.Folio);
                    }

                    if (I.CFDI_InvoiceTransferInformation != null)
                        this.InvoiceTransferInformationVM = new InvoiceTransferInformationVM(I.CFDI_InvoiceTransferInformation);
                    break;
                case 8://Activo Fijo
                    break;
            }
            this.FolioNomenclature = string.Format("{0}{1}", PrefixInvoicxe, I.Folio);


        }

        public InvoiceVM(Model.BankTransaction I)
        {

            this.Id = I.Id;
            this.FolioNomenclature = string.Format("{0}{1}", I.Bank.Company.CompanyStartFolio.PrefixBankTran, I.Folio);
            this.Folio = I.Folio;
            this.User = I.TransactionInvoice.FirstOrDefault().Invoice.User.FullName;
            this.Created_Date = I.Created_Date.ToString();
            this.CustomerId = I.TransactionInvoice.FirstOrDefault().Invoice.Customer.Id;
            this.CustomerRFC = I.TransactionInvoice.FirstOrDefault().Invoice.Customer.RFC;
            this.Cat_CurrencyId = I.Bank.Cat_CurrencyId_FK;
            this.Currency = I.Bank.Currency != null ? I.Bank.Currency.Code : "";
            this.ExchangeRate = I.ExchangeRate;
            this.Observations = I.BankReferent;
            this.Customer = string.Format("{0} | {1}", I.TransactionInvoice.FirstOrDefault().Invoice.Customer.Code, I.TransactionInvoice.FirstOrDefault().Invoice.Customer.Name);
            this.BankName = I.Bank.Name;
            this.OperationNumer = I.OperationNumber;
            this.Date_Bank = I.Date_Bank.Value.Date;
            if (this.Cat_CurrencyId == 1)
                this.AmounMNX = I.Deposit;
            else
                this.AmountUSD = I.Deposit;
            this.InvoiceFolio = new List<string>();
            this.DateInvoiceList = new List<DateTime>();
            this.InvoiceDetail = new List<decimal>();
            this.InvoiceUUID = new List<string>();
            this.ClaveProducto = new List<string>();
            foreach (var inv in I.TransactionInvoice)
            {
                this.InvoiceFolio.Add(string.Format("{0}{1}", I.Bank.Company.CompanyStartFolio.PrefixInvoice, inv.Invoice.Folio));
                this.InvoiceDetail.Add(inv.Amount);
                this.DateInvoiceList.Add(inv.Invoice.Created_Date);
                this.InvoiceUUID.Add(inv.Invoice.UUID);

                foreach (var product in inv.Invoice.CFDI_InvoiceItem)
                {
                    this.ClaveProducto.Add(product.Article.SAT_ProdServ_Key);
                }
            }

            
            CP = new List<SelectListItem>();
            if (I.CFDI_Invoice != null)
            {
                var item = new SelectListItem();
                item.Value = I.Id + "";
                item.Text = string.Format("{0}{1}  ", "CP", I.CFDI_Invoice.Folio.ToString("0000"));
                this.CPUUID = I.CFDI_Invoice.UUID;
                this.CPDate = I.CFDI_Invoice.Created_Date;
                CP.Add(item);
                this.PaymentMethod = I.CFDI_Invoice.SAT_PaymentMethod == null ? "" : I.CFDI_Invoice.SAT_PaymentMethod.Code;
                this.WayToPay = I.CFDI_Invoice.SAT_WayToPay == null ? "" : I.CFDI_Invoice.SAT_WayToPay.Name;
            }

             

            this.Total = I.Deposit;
            this.ExchangeRate = I.ExchangeRate;
        }


        public InvoiceVM()
        {
            this.MoreOneTypeOfSale = false;
            this.TaxInclude = false;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new InvoicesValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}