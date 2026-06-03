using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Sales;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.Validations.Sales;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class SaleVM: IValidatableObject
    {
        public string FolioUploadCI { get; set; }
        public int? Id { get; set; }
        public int? Folio { get; set; }
        public string FolioNomenclatura { get; set; }
        public DateTime? DateOrder { get; set; }
        public int? UserId { get; set; }
        public string User { get; set; }
        public string Seller { get; set; }
        public int? SellerId { get; set; }
        public string PurchaseOrder { get; set; }
        public string PurchaseOrderFileName { get; set; }
        public int? CurrencyId { get; set; }
        public string Currency { get; set; }
        public string CompanyRFC { get; set; }
        public int? CustomerId { get; set; }
        public string Customer { get; set; }
        public int? IncotermId { get; set; }
        public int? CustomerShipToId { get; set; }
        public string CustomerShipTo { get; set; }
        public int? PaymentTermId { get; set; }
        public DateTime? CommitmentDate { get; set; }
        public string Observations { get; set; }
        public string ObservationsForCustomer { get; set; }
        public decimal? Total { get; set; }
        public int? StatusId { get; set; }
        public EnumTypeSales TypeSaleId { get; set; }
        public string TypeSale { get; set; }
        public bool? Status { get; set; }

        public string UserAuthorized { get; set; }
        public DateTime? DateAuthorization { get; set; }
        public string CommentsAuthorization { get; set; }

        public int? CompanyId { get; set; }
        public string Company { get; set; }
        public DateTime? LastExchangeRate { get; set; }
        public decimal? ExchangeRate { get; set; }
        public bool? SoldOut { get; set; }
        public decimal? TotalPesos { get; set; }
        public decimal? TotalDolar { get; set; }

        public bool? SendMail { get; set; }
        public bool? Cancelled { get; set; }
        public string CommentsCancellation { get; set; }
        public DateTime? DateModifiet { get; set; }
        public string UserModifiet { get; set; }
        public bool? Invoiced { get; set; }
        public bool? SaveSent { get; set; }

        public string Operation { get; set; }
        public string TotalMoney { get; set; }
        public string DateOperation { get; set; }
        public int? TypeOperation { get; set; }
        public int? WHS_WarehouseId { get; set; }
        public string Currency_1 { get; set; }
        public decimal? IVA { get; set; }
        public bool? Planned { get; set; }
        public bool? Foreign { get; set; }
        public bool Pending { get; set; }
        public bool? Close { get; set; }

        public bool SaleReference { get; set; }
        public int? SaleReferenceId { get; set; }
        public string SaleReferenceFolio { get; set; }
        public bool ZeroRate { get; set; }
        public decimal? TotalWithIVA_MXN { get; set; }
        public bool CustomerWithCreditLimit { get; set; }
        public decimal? CreditLimit { get; set; }
        public decimal? CreditUsed { get; set; }
        public string WarehouseName { get; set; }
        public bool CounterSale { get; set; } 
        public bool ValCreditLimit { get; set; }
        public bool AutCreditLimit { get; set; }
        public int DaysPayment_Client { get; set; }
        public int DaysPayment { get; set; }
        public decimal? TotaltoEdit { get; set; }
        public decimal BalanceCustomer { get; set; }
     
        public bool? AllCanceledPickingList { get; set; }
        public bool? AnyInvoicedPickingLisk { get; set; }
        public bool OrderReference { get; set; }
        public int? ProviderId { get; set; }
        public int? PursherOrderId { get; set; }
        public string PursherOrderFolio { get; set; }
        public bool ValInvoiced { get; set; }
        public List<SaleItemVM> SaleItemVM { get; set; }
        public List<string> InvoicedFolio { get; set; }
        public List<ArticleVM> ArticleeVM { get; set; } 
        

        public string DeviceCode { get; set; }
        public int? DeviceId { get; set; }
        public int? Sys_TypeTaxeId { get; set; }//esto determina el tipo de producto a mostrar
        
        public string CustomerRFC { get; set; }
        public bool FromSellerCenter { get; set; } //Este campo determina si se se mostrara la vista de   enviar a y facturar a 
        public int? SellerCenterId { get; set; }
        public string SellerCenterOperator { get; set; }
        public CustomerShipToVM CustomerShipToVM { get; set; }
        public Sale_InvoiceToVM Sale_InvoiceToVM { get; set; }
        public CompanyVM CompanyVM { get; set; }
        public string ExtraData { get; set; }
        public bool Mayoreo { get; set; } //Este campo determina si es una venta de mayoreo a nivel compañia
        public int DaysCredit { get; set; }
        public bool Manifiesto { get; set; }
        public bool SuspendedCustomer { get; set; }
        public string ShipTo { get; set; }
        public string Reference { get; set; }
        public List<SaleManifiestoDiscountVM> Lst_ManifiestoDiscountsVM { get; set; }
        public SaleVM(Model.Sale cr, List<Currency> LstExchangRate, string UserModified)
        {
            this.SuspendedCustomer = cr.Customer.Suspended;

            this.Sys_TypeTaxeId = cr.SaleItem.Count()==0? null: cr.SaleItem.FirstOrDefault().Article.Sys_TypeTaxeId_FK;
            
            

            this.WHS_WarehouseId = cr.WHS_WarehouseId_FK;
            this.WarehouseName = string.Format("{0} | {1}", cr.Warehouse.Code, cr.Warehouse.Name);
            this.Id = cr.Id;
            this.Folio = cr.Folio;
            this.DateOrder = cr.Created_Date;
            this.UserId = cr.Created_User;
            this.User = cr.User_Created_User.FullName;
            this.SellerId = cr.SellerId_FK;
            this.Seller = cr.User_Seller!=null?cr.User_Seller.FullName:"";
            this.AutCreditLimit = cr.AutCreditLimit;
            this.PurchaseOrder = cr.PurchaseOrder;
            this.PurchaseOrderFileName = cr.PurchaseOrderFileName;
            this.CurrencyId = cr.Cat_CurrencyId_FK;
            this.Currency = string.Format("{0} | {1}", cr.Currency.Code, cr.Currency.Name);
            this.Currency_1 = cr.Currency.Code;
            this.CustomerId = cr.Cat_CustomerId_FK;
            this.Customer =string.Format("{0} | {1}", cr.Customer.Code, cr.Customer.Name);
            this.Foreign = cr.Customer.Foreign;
            this.IncotermId = cr.Cat_IncotermId_FK;
            this.CustomerShipToId = cr.Cat_CustomerShipToId_FK;
            this.ShipTo = cr.CustomerShipTo ==null? "": cr.CustomerShipTo?.Name;
            this.PaymentTermId = cr.Cat_PaymentTermsId_FK;
            this.CommitmentDate = cr.CommitmentDate;
            this.Observations = cr.Observations;
            this.ObservationsForCustomer = cr.ObservationsForCustomer;
            
                      
            this.StatusId = cr.SA_StatusId_FK;


            this.TypeSaleId =(EnumTypeSales)cr.Sys_TypeSaleId_FK;

            this.SaleReference = cr.SaleReference;
            this.SaleReferenceId = cr.SaleReferenceId_FK;
            this.SaleReferenceFolio = cr.SaleParent == null ? "" : string.Format("{0}{1}", cr.SaleParent.Company.CompanyStartFolio.PrefixSale, cr.SaleParent.Folio);
            this.IVA = cr.IVA;
            this.CustomerWithCreditLimit = cr.Customer.CreditLimit;
            this.CreditLimit = cr.Customer.CreditLimitValue;
            //this.CreditUsed = cr.Customer.CreditUsed;
            decimal TotalSales=0, TotalInvoiced=0;
            if (cr.Customer.Sale != null)
            {
                TotalSales = cr.Customer.Sale.Where(a => a.SA_StatusId_FK == 2).Sum(b => b.SaleItem.Sum(x => (x.UnitPrice * x.Quantity)*x.Sale.ExchangeRate)); 
            }

            if (cr.Customer.CFDI_Invoice != null)
            { 
                TotalInvoiced = cr.Customer.CFDI_Invoice.Where(a => a.Cat_SAT_TypeDocumentId_FK == 1 && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 2 || a.InvoiceStatusId_FK == 6)).Sum(a => a.ToPay * a.ExchangeRate);
            }




            this.CreditUsed = (TotalSales + TotalInvoiced);
            this.BalanceCustomer = cr.Customer.CFDI_Invoice.Where(w=> w.InvoiceStatusId_FK!=9 && w.Cat_SAT_TypeDocumentId_FK==1).Sum(s => s.ToPay * s.ExchangeRate);
            this.ValInvoiced = false;
            this.InvoicedFolio = new List<string>();
            if(cr.SaleItem.Count()!=0)
            if (cr.SaleItem.Any(a => a.CFDI_InvoiceItem.Count != 0))
            { 
                foreach (var Invoces in cr.SaleItem.SelectMany(s => s.CFDI_InvoiceItem.Select(s2 => s2.Invoice)))
                {
                    string InvFolio = string.Format("{0}{1} | {2}", cr.Company.CompanyStartFolio.PrefixInvoice, Invoces.Folio, Invoces.InvoiceStatus.Name);
                    if(!this.InvoicedFolio.Any(a=> a==InvFolio)) 
                        this.InvoicedFolio.Add(InvFolio);
                    if (Invoces.InvoiceStatusId_FK == 5)
                        this.ValInvoiced = true;
                }
            }
             

            this.OrderReference = cr.OrderReference;
            if (cr.OrderReference)
            {
                if (cr.PursherOrderId_FK != null)
                {
                    this.PursherOrderId = cr.PursherOrderId_FK;
                    this.ProviderId = cr.PurchaseOrder_Ref.Cat_ProviderId_FK;
                    this.PursherOrderFolio = string.Format("{0}{1}", cr.Company.CompanyStartFolio.PrefixPurchaseOrder, cr.PurchaseOrder_Ref.Folio);
                }
            }
            switch (cr.Sys_TypeSaleId_FK)
            {
                case 1:
                    TypeSale = Resource.SaleOrder;
                    break;
                case 2:
                    TypeSale = Resource.Project;
                    break;
                case 3:
                    TypeSale = Resource.StockOrder;
                    ///startus para orden internal
                    ///
                    //this.StatusId=
                 
                        /*var PlanningClose = cr.SaleItem.Any(a => a.Produce && a.PlanningHead.Any(b => b.PlanningClose != null));

                        if (PlanningClose)
                        {
                            this.StatusId = 2000; //esto solo es para orden interna
                        }
                        else
                        {
                            this.StatusId = 2001; //esto solo es para orden interna
                        }*/
                    

                    break;
                case 4:
                    TypeSale = Resource.ExitNote;
                    break;
                case 5:
                    TypeSale = "Manifiesto salida";
                    Manifiesto = true;
                    break;
            }

            this.CompanyId = cr.Cat_CompanyId_FK;
            this.Company = cr.Company.Name;
            this.ExchangeRate = cr.ExchangeRate;

            this.FolioNomenclatura = string.Format("{0}{1}",  cr.Company.CompanyStartFolio.PrefixSale, cr.Folio);
            this.SoldOut = cr.SoldOut;
            this.SendMail = cr.SendMail;
            this.Invoiced = cr.Invoiced;

            if (cr.Currency.Modified_Date != null)
                this.LastExchangeRate = cr.Currency.Modified_Date;
            else
                this.LastExchangeRate = cr.Currency.Created_Date;

            if (cr.User_Authorized_User != null)
            {
                this.UserAuthorized = cr.User_Authorized_User.FullName;
                this.DateAuthorization = cr.Authorized_Date;
                this.CommentsAuthorization = cr.Authorized_Comments;
            }
            if (cr.SA_StatusId_FK == 7)
            {
                this.UserAuthorized = cr.User_Cancelled_User != null ? cr.User_Cancelled_User.FullName : "";
                this.DateAuthorization = cr.Cancelled_Date;
                this.CommentsAuthorization = cr.Cancelled_Comments;
            }


            List<SaleItemVM> Items = new List<SaleItemVM>();

            switch(cr.Sys_TypeSaleId_FK){
                /*
                 * Type Sale
                 1= Pedido por articulo, precios definidos
                 2= Proyecto
                 3= Orden de  Stock
                 4= Orden de salida
                5= manifiesto de salida
                 */
                case 1:
                case 4:
                case 5:
                    if (cr.SaleItem != null)
                    {
                        this.Total = cr.SaleItem.Sum(a => a.Quantity * a.UnitPrice);

                        if (Total != null)
                        {
                            TotalPesos = (Total * cr.Currency.ExchangeRate) / LstExchangRate.FirstOrDefault(a => a.Id == 1).ExchangeRate;
                            TotalDolar = (Total * cr.Currency.ExchangeRate) / LstExchangRate.FirstOrDefault(a => a.Id == 2).ExchangeRate;
                        }

                        foreach (var item in cr.SaleItem.Where(a=>a.Deleted!=true))
                            Items.Add(new SaleItemVM(item,cr.Company.CompanySystemAlteration.DecimalPrecision));
                        this.SaleItemVM = Items;
                    }

                    this.AllCanceledPickingList = cr.PickingList.All(a => a.SA_StatusId_FK == 130);
                    this.AnyInvoicedPickingLisk = cr.PickingList.Any(a => a.Invoiced == true);
                    break;
                
                default:
                    this.Close = cr.Close;
                    this.Pending = cr.PickingList.Any(a => a.SA_StatusId_FK == 100);
                    this.Total = Tofixed._Tofixed(cr.Sale_ProjectConcept.Sum(a => a.Sale_ProjectConceptItem.Sum(b => b.SubTotal)), 2);

                    if (Total != null)
                    {
                        TotalPesos = (Total * cr.Currency.ExchangeRate) / LstExchangRate.FirstOrDefault(a => a.Id == 1).ExchangeRate;
                        TotalDolar = (Total * cr.Currency.ExchangeRate) / LstExchangRate.FirstOrDefault(a => a.Id == 2).ExchangeRate;
                    }
                    break;
            }


            this.ZeroRate = cr.ZeroRate;


            //venta con Iva
            if (!this.ZeroRate && !this.Foreign.Value && cr.CustomerShipTo.TypeOperationId != 1 && IVA!=null)
                    this.TotalWithIVA_MXN = this.TotalPesos.Value + ((this.TotalPesos.Value * this.IVA.Value) / 100);
                else
                    this.TotalWithIVA_MXN = this.TotalPesos.Value;


            this.CounterSale = cr. User_Seller != null;
            //this.CounterSale = cr.Company.CompanySystemAlteration.CounterSale;
            this.SellerId = cr.SellerId_FK;
            this.TotaltoEdit = this.Total;

            if (cr.SA_StatusId_FK == 3 || cr.SA_StatusId_FK == 7)
            {
                this.Total = 0;
                this.TotalDolar = 0;
                this.TotalPesos = 0; 
            }

            this.DaysPayment_Client = cr.Customer.PaymentTerms.Days;
            this.DaysPayment = cr.PaymentTerms.Days;

         


            this.FromSellerCenter = (cr.CustomerShipTo.SellerCenterId_FK != null);

            if (this.FromSellerCenter)
            {
                if(cr.CustomerShipTo != null)
                    this.CustomerShipToVM = new CustomerShipToVM(cr.CustomerShipTo);

                if (cr.Sale_InvoiceTo != null)
                    this.Sale_InvoiceToVM = new Sale_InvoiceToVM(cr.Sale_InvoiceTo);

                this.SellerCenterOperator = cr.CustomerShipTo.ExternalConnection.Operator;
            }
            else
            {
                if (cr.CustomerShipTo != null)
                    this.CustomerShipToVM = new CustomerShipToVM(cr.CustomerShipTo);

                if (cr.Customer.CustomerBillTo != null)
                    this.Sale_InvoiceToVM = new Sale_InvoiceToVM(cr.Customer.CustomerBillTo);
            }

            this.ExtraData = cr.ExtraData;

            this.DaysCredit = cr.Customer.PaymentTerms.Days;

            if (this.TypeSaleId == EnumTypeSales.ManifiestoSalida)
            {
                this.Lst_ManifiestoDiscountsVM = new List<SaleManifiestoDiscountVM>();

                if (cr.Sale_ManifiestoDiscount != null)
                {
                    cr.Sale_ManifiestoDiscount.Sale_ManifiestoDiscountItems.ToList()
                                                                           .ForEach(manifiesto => this.Lst_ManifiestoDiscountsVM.Add(new SaleManifiestoDiscountVM(manifiesto)));
                }
            }
            this.Reference = cr.Reference;
        }

        public SaleVM(Model.Sale S, string Prefix)
        {
            this.Sys_TypeTaxeId = S.SaleItem.FirstOrDefault().Article.Sys_TypeTaxeId_FK;
            this.SuspendedCustomer = S.Customer.Suspended;
            this.TypeSaleId = (EnumTypeSales)S.Sys_TypeSaleId_FK;

            this.WHS_WarehouseId = S.WHS_WarehouseId_FK;
            this.Id = S.Id;
            this.Folio = S.Folio;
            this.DateOrder = S.Created_Date;
            this.UserId = S.Created_User;
            this.User = S.User_Created_User.FullName;
            this.PurchaseOrder = S.PurchaseOrder;
            this.PurchaseOrderFileName = S.PurchaseOrderFileName;
            this.CurrencyId = S.Cat_CurrencyId_FK;
            this.Currency = string.Format("{0} | {1}", S.Currency.Code, S.Currency.Name);
            this.Currency_1 = S.Currency.Code;
            this.CustomerId = S.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} | {1}", S.Customer.Code, S.Customer.Name);
            this.Foreign = S.Customer.Foreign;
            this.IncotermId = S.Cat_IncotermId_FK;
            this.CustomerShipToId = S.Cat_CustomerShipToId_FK;
            this.PaymentTermId = S.Cat_PaymentTermsId_FK;
            this.CommitmentDate = S.CommitmentDate;
            this.Observations = S.Observations;
            this.ObservationsForCustomer = S.ObservationsForCustomer;
            this.StatusId = S.SA_StatusId_FK;
            this.AutCreditLimit = S.AutCreditLimit;
            this.CompanyId = S.Cat_CompanyId_FK;
            this.Company = S.Company.Name;
            this.ExchangeRate = S.Currency.ExchangeRate;
            this.FolioNomenclatura = string.Format("{0}{1}",S.Company.CompanyStartFolio.PrefixSale, S.Folio);
            this.SoldOut = S.SoldOut;
            this.SendMail = S.SendMail;
            this.Invoiced = S.Invoiced;
            this.ValInvoiced = false;
            this.InvoicedFolio = new List<string>();

            if (S.SaleItem.Any(a => a.CFDI_InvoiceItem.Count != 0))
            {
                foreach (var Invoces in S.SaleItem.SelectMany(s => s.CFDI_InvoiceItem.Select(s2 => s2.Invoice)))
                {
                    string InvFolio = string.Format("{0}{1} | {2}", S.Company.CompanyStartFolio.PrefixInvoice, Invoces.Folio, Invoces.InvoiceStatus.Name);
                    if (!this.InvoicedFolio.Any(a => a == InvFolio))
                        this.InvoicedFolio.Add(InvFolio);
                    if (Invoces.InvoiceStatusId_FK == 5)
                        this.ValInvoiced = true;
                }
            }
             

            this.OrderReference = S.OrderReference;
            if (S.OrderReference)
            {
                this.PursherOrderId = S.PursherOrderId_FK;
                this.ProviderId = S.PurchaseOrder_Ref.Cat_ProviderId_FK;
                this.PursherOrderFolio = string.Format("{0}{1}", S.Company.CompanyStartFolio.PrefixPurchaseOrder, S.PurchaseOrder_Ref.Folio);
            }

            this.DaysPayment_Client = S.Customer.PaymentTerms.Days;
            this.DaysPayment = S.PaymentTerms.Days;
            if (S.Currency.Modified_Date != null)
                this.LastExchangeRate = S.Currency.Modified_Date;
            else
                this.LastExchangeRate = S.Currency.Created_Date;

            if (S.User_Authorized_User != null)
            {
                this.UserAuthorized = S.User_Authorized_User.FullName;
                this.DateAuthorization = S.Authorized_Date;
                this.CommentsAuthorization = S.Authorized_Comments;
            }

            List<SaleItemVM> Items = new List<SaleItemVM>();
            if (S.SaleItem != null)
            {
                this.Total = S.SaleItem.Sum(a => a.Quantity * a.UnitPrice);
                this.TotaltoEdit = Total;
                foreach (var item in S.SaleItem.Where(a=>a.Deleted!=true))
                    Items.Add(new SaleItemVM(item,S.Company.CompanySystemAlteration.DecimalPrecision));
                this.SaleItemVM = Items;
            }
            this.Close = S.Close;

            this.SaleReference = S.SaleReference;
            this.SaleReferenceId = S.SaleReferenceId_FK;
            this.SaleReferenceFolio = S.SaleParent == null ? "" : string.Format("{0}{1}", S.SaleParent.Company.CompanyStartFolio.PrefixSale, S.SaleParent.Folio);
            this.ZeroRate = S.ZeroRate;

            this.CounterSale = S.User_Seller != null;
            this.SellerId = S.SellerId_FK;

            this.FromSellerCenter = (S.CustomerShipTo.SellerCenterId_FK != null);

            if (S.CustomerShipTo != null && this.FromSellerCenter)
                this.CustomerShipToVM = new CustomerShipToVM(S.CustomerShipTo);

            if (S.Sale_InvoiceTo != null)
                this.Sale_InvoiceToVM = new Sale_InvoiceToVM(S.Sale_InvoiceTo);
            this.ExtraData = S.ExtraData;
            this.DaysCredit = S.Customer.PaymentTerms.Days;
            if (this.TypeSaleId == EnumTypeSales.ManifiestoSalida)
            {
                this.Manifiesto = true;
                this.Lst_ManifiestoDiscountsVM = new List<SaleManifiestoDiscountVM>();

                    S.Sale_ManifiestoDiscount?.Sale_ManifiestoDiscountItems.ToList()
                                                                           .ForEach(manifiesto => this.Lst_ManifiestoDiscountsVM.Add(new SaleManifiestoDiscountVM(manifiesto)));
                
            }

            this.Manifiesto = S.Sale_ManifiestoDiscount!=null;
            this.Reference = S.Reference;
        }

        public SaleVM(Model.Sale S)
        {
            this.SuspendedCustomer = S.Customer.Suspended;
            this.WHS_WarehouseId = S.WHS_WarehouseId_FK;
            this.CurrencyId = S.Cat_CurrencyId_FK;
            this.CustomerId = S.Cat_CustomerId_FK;
            this.IncotermId = S.Cat_IncotermId_FK;
            this.CustomerShipToId = S.Cat_CustomerShipToId_FK;
            this.PaymentTermId = S.Cat_PaymentTermsId_FK;
            this.Observations = S.Observations;
            this.ObservationsForCustomer = S.ObservationsForCustomer;

            this.CompanyId = S.Cat_CompanyId_FK;
            this.Company = S.Company.Name;
            this.ExchangeRate = S.Currency.ExchangeRate;
            this.SoldOut = S.SoldOut;
            this.SendMail = S.SendMail;
            this.Invoiced = S.Invoiced;
            this.ValInvoiced = false;
            this.InvoicedFolio = new List<string>();
            if (S.SaleItem.Any(a => a.CFDI_InvoiceItem.Count != 0))
            {
                foreach (var Invoces in S.SaleItem.SelectMany(s => s.CFDI_InvoiceItem.Select(s2 => s2.Invoice)))
                {
                    string InvFolio = string.Format("{0}{1} | {2}", S.Company.CompanyStartFolio.PrefixInvoice, Invoces.Folio, Invoces.InvoiceStatus.Name);
                    if (!this.InvoicedFolio.Any(a => a == InvFolio))
                        this.InvoicedFolio.Add(InvFolio);
                    if (Invoces.InvoiceStatusId_FK == 5)
                        this.ValInvoiced = true;
                }
            } 

            //this.CommitmentDate = null;
            this.AutCreditLimit = S.AutCreditLimit;

            this.DaysPayment_Client = S.Customer.PaymentTerms.Days;
            this.DaysPayment = S.PaymentTerms.Days;
            this.OrderReference = S.OrderReference;
            if (S.OrderReference)
            {
                this.PursherOrderId = S.PursherOrderId_FK;
                this.ProviderId = S.PurchaseOrder_Ref.Cat_ProviderId_FK;
                this.PursherOrderFolio = string.Format("{0}{1}", S.Company.CompanyStartFolio.PrefixPurchaseOrder, S.PurchaseOrder_Ref.Folio);
            }

            if (S.Currency.Modified_Date != null)
                this.LastExchangeRate = S.Currency.Modified_Date;
            else
                this.LastExchangeRate = S.Currency.Created_Date;

           
            List<SaleItemVM> Items = new List<SaleItemVM>();
            
            if (S.SaleItem != null)
            {
                this.Total = S.SaleItem.Sum(a => a.Quantity * a.UnitPrice);
                this.TotaltoEdit = this.Total;
                foreach (var item in S.SaleItem.Where(a=>a.Deleted!=true))
                    Items.Add(new SaleItemVM(item,true));
            }

            this.SaleReference = S.SaleReference;
            this.SaleReferenceId = S.SaleReferenceId_FK;
            this.SaleReferenceFolio = S.SaleParent == null ? "" : string.Format("{0}{1}", S.SaleParent.Company.CompanyStartFolio.PrefixSale, S.SaleParent.Folio);
            this.ZeroRate = S.ZeroRate;
            this.CounterSale = S.User_Seller != null;
            this.SellerId = S.SellerId_FK;
            this.ExtraData = S.ExtraData;
        }
        public SaleVM() {
            this.FromSellerCenter = false;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new SaleVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

        public IDictionary<string, string> GetNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.FolioNomenclatura)] = Resource.Code,
                [MemberInfoGetting.GetMemberName(() => this.WHS_WarehouseId)] = Resource.Warehouse,
                [MemberInfoGetting.GetMemberName(() => this.CustomerId)] = Resource.Customer,
                [MemberInfoGetting.GetMemberName(() => this.CurrencyId)] = Resource.Currency,
                [MemberInfoGetting.GetMemberName(() => this.Observations)] = Resource.Observations,
                [MemberInfoGetting.GetMemberName(() => this.ObservationsForCustomer)] = Resource.ObservationCustomer,
                [MemberInfoGetting.GetMemberName(() => this.ZeroRate)] = Resource.ZeroRate,
                [MemberInfoGetting.GetMemberName(() => this.PaymentTermId)] = Resource.PaymentTerm,
                [MemberInfoGetting.GetMemberName(() => this.IncotermId)] = Resource.Incoterm,
                [MemberInfoGetting.GetMemberName(() => this.DateOrder)] = Resource.RequiredDate,
                [MemberInfoGetting.GetMemberName(() => this.PurchaseOrder)] = Resource.PurchaseOrder,
                [MemberInfoGetting.GetMemberName(() => this.CustomerShipToVM.Name)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.CustomerShipToVM.LegendInvoiceId)] = Resource.Legend,
                [MemberInfoGetting.GetMemberName(() => this.CustomerShipToVM.Cat_CountryId)] = Resource.Country,
                [MemberInfoGetting.GetMemberName(() => this.CustomerShipToVM.Cat_StateId)] = Resource.State,
                [MemberInfoGetting.GetMemberName(() => this.CustomerShipToVM.Cat_CityId)] = Resource.City,
                [MemberInfoGetting.GetMemberName(() => this.CustomerShipToVM.Street)] = Resource.Street,
                [MemberInfoGetting.GetMemberName(() => this.CustomerShipToVM.OutdoorNumber)] = Resource.OutdoorNumber,
                [MemberInfoGetting.GetMemberName(() => this.CustomerShipToVM.InteriorNumber)] = Resource.InteriorNumber,
                [MemberInfoGetting.GetMemberName(() => this.CustomerShipToVM.ReferenceStreet)] = Resource.ReferenceStreet,
                [MemberInfoGetting.GetMemberName(() => this.CustomerShipToVM.Colony)] = Resource.Colony,
                [MemberInfoGetting.GetMemberName(() => this.CustomerShipToVM.PostalCode)] = Resource.ZipCode,
                [MemberInfoGetting.GetMemberName(() => this.Sale_InvoiceToVM.LegalName)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.Sale_InvoiceToVM.SA_SaleId)] = Resource.Legend,
                [MemberInfoGetting.GetMemberName(() => this.Sale_InvoiceToVM.Cat_CountryId)] = Resource.Country,
                [MemberInfoGetting.GetMemberName(() => this.Sale_InvoiceToVM.Cat_StateId)] = Resource.State,
                [MemberInfoGetting.GetMemberName(() => this.Sale_InvoiceToVM.Cat_CityId)] = Resource.City,
                [MemberInfoGetting.GetMemberName(() => this.Sale_InvoiceToVM.Street)] = Resource.Street,
                [MemberInfoGetting.GetMemberName(() => this.Sale_InvoiceToVM.OutdoorNumber)] = Resource.OutdoorNumber,
                [MemberInfoGetting.GetMemberName(() => this.Sale_InvoiceToVM.InteriorNumber)] = Resource.InteriorNumber,
                [MemberInfoGetting.GetMemberName(() => this.Sale_InvoiceToVM.ReferenceStreet)] = Resource.ReferenceStreet,
                [MemberInfoGetting.GetMemberName(() => this.Sale_InvoiceToVM.Colony)] = Resource.Colony,
                [MemberInfoGetting.GetMemberName(() => this.Sale_InvoiceToVM.PostalCode)] = Resource.ZipCode


            };

            return Dic;
        }
    }
}

