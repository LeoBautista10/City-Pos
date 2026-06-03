using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Sales
{
    public class SaleVM
    {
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
        public int TypeSaleId { get; set; }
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
        public int? PickingStatusId { get; set; }
        public bool? AllCanceledPickingList { get; set; }
        public bool? AnyInvoicedPickingLisk { get; set; }
        public bool OrderReference { get; set; }
        public int? ProviderId { get; set; }
        public int? PursherOrderId { get; set; }
        public string PursherOrderFolio { get; set; }
        public bool ValInvoiced { get; set; }
        public List<SaleItemVM> SaleItemVM { get; set; }
        public List<string> InvoicedFolio { get; set; }



        public string DeviceCode { get; set; }
        public int? DeviceId { get; set; }
        public int? Sys_TypeTaxeId { get; set; }//esto determina el tipo de producto a mostrar
        public string StatusSale { get; set; }
        public string InvoicesFolio { get; set; }

        public CustomerShipToVM CustomerShipToVM { get; set; }
        public Sale_InvoiceToVM Sale_InvoiceToVM { get; set; }

        public SaleVM(Sale cr, List<Currency> LstExchangRate)
        {
            this.Sys_TypeTaxeId = cr.SaleItem.Count() == 0 ? null : cr.SaleItem.FirstOrDefault().Article.Sys_TypeTaxeId_FK;



            this.WHS_WarehouseId = cr.WHS_WarehouseId_FK;
            this.WarehouseName = string.Format("{0} | {1}", cr.Warehouse.Code, cr.Warehouse.Name);
            this.Id = cr.Id;
            this.Folio = cr.Folio;
            this.DateOrder = cr.Created_Date;
            this.UserId = cr.Created_User;
            this.User = cr.User_Created_User.FullName;
            this.SellerId = cr.SellerId_FK;
            this.Seller = cr.User_Seller != null ? cr.User_Seller.FullName : "";
            this.AutCreditLimit = cr.AutCreditLimit;
            this.PurchaseOrder = cr.PurchaseOrder??"";
            this.PurchaseOrderFileName = cr.PurchaseOrderFileName;
            this.CurrencyId = cr.Cat_CurrencyId_FK;
            this.Currency = string.Format("{0} | {1}", cr.Currency.Code, cr.Currency.Name);
            this.Currency_1 = cr.Currency.Code;
            this.CustomerId = cr.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} | {1}", cr.Customer.Code, cr.Customer.Name);
            this.Foreign = cr.Customer.Foreign;
            this.IncotermId = cr.Cat_IncotermId_FK;
            this.CustomerShipToId = cr.Cat_CustomerShipToId_FK;
            this.PaymentTermId = cr.Cat_PaymentTermsId_FK;
            this.CommitmentDate = cr.CommitmentDate;
            this.Observations = cr.Observations;
            this.ObservationsForCustomer = cr.ObservationsForCustomer;


            this.StatusId = cr.SA_StatusId_FK;


            this.TypeSaleId = cr.Sys_TypeSaleId_FK;

            this.SaleReference = cr.SaleReference;
            this.SaleReferenceId = cr.SaleReferenceId_FK;
            this.SaleReferenceFolio = cr.SaleParent == null ? "" : string.Format("{0}{1}", cr.SaleParent.Company.CompanyStartFolio.PrefixSale, cr.SaleParent.Folio);
            this.IVA = cr.IVA;
            this.CreditLimit = cr.Customer.CreditLimitValue;
            //this.CreditUsed = cr.Customer.CreditUsed;
            decimal TotalSales = 0, TotalInvoiced = 0;
            if (cr.Customer?.Sale != null)
            {
                TotalSales = cr.Customer.Sale.Where(a => a.SA_StatusId_FK == 2).Sum(b => b.SaleItem.Sum(x => x.UnitPrice * x.Quantity));
            }

            if (cr.Customer.CFDI_Invoice != null)
            {
                TotalInvoiced = cr.Customer.CFDI_Invoice.Where(a => a.Cat_SAT_TypeDocumentId_FK == 1 && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 2 || a.InvoiceStatusId_FK == 6)).Sum(a => a.ToPay * a.ExchangeRate);
            }

            this.CreditUsed = (TotalSales + TotalInvoiced);
            this.BalanceCustomer = cr.Customer.CFDI_Invoice.Where(w => w.InvoiceStatusId_FK != 9 && w.Cat_SAT_TypeDocumentId_FK == 1).Sum(s => s.ToPay * s.ExchangeRate);
            this.ValInvoiced = false;
            this.InvoicedFolio = new List<string>();
            if (cr.SaleItem.Count() != 0)
                if (cr.SaleItem.Any(a => a.CFDI_InvoiceItem.Count != 0))
                {
                    foreach (var Invoces in cr.SaleItem.SelectMany(s => s.CFDI_InvoiceItem.Select(s2 => s2.Invoice)))
                    {
                        string InvFolio = string.Format("{0}{1} | {2}", cr.Company.CompanyStartFolio.PrefixInvoice, Invoces.Folio, Invoces.InvoiceStatus.Name);
                        if (!this.InvoicedFolio.Any(a => a == InvFolio))
                            this.InvoicedFolio.Add(InvFolio);
                        if (Invoces.InvoiceStatusId_FK == 5)
                            this.ValInvoiced = true;
                    }
                }

            this.InvoicesFolio = InvoicedFolio != null ? string.Join(",", InvoicedFolio) : string.Empty;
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



                    break;
                case 4:
                    TypeSale = Resource.ExitNote;
                    break;
            }

            this.CompanyId = cr.Cat_CompanyId_FK;
            this.Company = cr.Company.Name;
            this.ExchangeRate = cr.ExchangeRate;

            this.FolioNomenclatura = string.Format("{0}{1}", cr.Company.CompanyStartFolio.PrefixSale, cr.Folio);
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

            switch (cr.Sys_TypeSaleId_FK)
            {
                /*
                 * Type Sale
                 1= Pedido por articulo, precios definidos
                 2= Proyecto
                 3= Orden de  Stock
                 4= Orden de salida
                 */
                case 1:
                case 4:
                    if (cr.SaleItem != null)
                    {
                        this.Total = cr.SaleItem.Sum(a => a.Quantity * a.UnitPrice);

                        if (Total != null)
                        {
                            TotalPesos = (Total * cr.Currency.ExchangeRate) / LstExchangRate.FirstOrDefault(a => a.Id == 1).ExchangeRate;
                            TotalDolar = (Total * cr.Currency.ExchangeRate) / LstExchangRate.FirstOrDefault(a => a.Id == 2).ExchangeRate;
                        }

                        foreach (var item in cr.SaleItem)
                            Items.Add(new SaleItemVM(item));
                        this.SaleItemVM = Items;
                    }

                    this.AllCanceledPickingList = cr.PickingList.All(a => a.SA_StatusId_FK == 130);
                    this.AnyInvoicedPickingLisk = cr.PickingList.Any(a => a.Invoiced == true);
                    break;

                default:
                    this.Close = cr.Close;
                    this.Pending = cr.PickingList.Any(a => a.SA_StatusId_FK == 100);
                    this.Total = _Tofixed(cr.Sale_ProjectConcept.Sum(a => a.Sale_ProjectConceptItem.Sum(b => b.SubTotal)), 2);

                    if (Total != null)
                    {
                        TotalPesos = (Total * cr.Currency.ExchangeRate) / LstExchangRate.FirstOrDefault(a => a.Id == 1).ExchangeRate;
                        TotalDolar = (Total * cr.Currency.ExchangeRate) / LstExchangRate.FirstOrDefault(a => a.Id == 2).ExchangeRate;
                    }
                    break;
            }


            this.ZeroRate = cr.ZeroRate;


            //venta con Iva
            if (!this.ZeroRate && !this.Foreign.Value && cr.CustomerShipTo.TypeOperationId != 1 && IVA != null)
                this.TotalWithIVA_MXN = this.TotalPesos.Value + ((this.TotalPesos.Value * this.IVA.Value) / 100);
            else
                this.TotalWithIVA_MXN = this.TotalPesos.Value;


            this.CounterSale = cr.User_Seller != null;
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

            if (cr.PickingList.Count > 0)
            {
                foreach (var status in cr.PickingList)
                    this.PickingStatusId = status.SA_StatusId_FK;
            }


            if (cr.CustomerShipTo != null)
                this.CustomerShipToVM = new CustomerShipToVM(cr.CustomerShipTo);

            this.Sale_InvoiceToVM = new Sale_InvoiceToVM(cr.Customer.CustomerBillTo);


            this.StatusSale = GetStatus(cr);
        }



        public static decimal _Tofixed(decimal value, int length)
        {
            if (value.ToString().Contains("."))
            {
                string[] param = value.ToString().Split('.');

                if (param[1].Length >= length)
                    return Convert.ToDecimal(param[0] + "." + param[1].Substring(0, length));
                else
                    return Convert.ToDecimal(param[0] + "." + param[1].Substring(0, param[1].Length));
            }
            else
            {
                return Convert.ToDecimal(string.Format("{0:0.00}", value));
            }
        }

        public static string GetStatus(Sale saleVM)
        {
            var StatusSale = "";
            switch (saleVM.SA_StatusId_FK)
            {
                case 0:
                    StatusSale = saleVM.Sys_TypeSaleId_FK == 4 ? Resource.Working : Resource.Created;
                    break;
                case 1:
                    if (!saleVM.AutCreditLimit)
                    {
                        if (saleVM.Sys_TypeSaleId_FK == 1 || saleVM.Sys_TypeSaleId_FK == 3 || saleVM.Sys_TypeSaleId_FK == 4)
                        {
                            StatusSale = Resource.Created;
                        }
                        else
                        {
                            StatusSale = Resource.InternalAuthorization;
                        }
                    }
                    else
                    {
                        StatusSale = Resource.PendindAuthorizedLimit;
                    }
                    break;
                case 2:
                    StatusSale = !saleVM.AutCreditLimit ? Resource.Authorized : string.Format("{0} {1}", Resource.Authorized, Resource.CreditLimit);
                    break;
                case 3:
                    StatusSale = Resource.Rejected;
                    break;
                case 4:
                    StatusSale = string.Format("{0} {1}", Resource.PickingList, Resource.Partial);
                    break;
                case 5:
                    StatusSale = string.Format("{0} {1}", Resource.PickingList, Resource.End);
                    break;
                case 6:
                    StatusSale = Resource.Closed;
                    break;
                case 7:
                    StatusSale = Resource.Cancelled;
                    break;
                case 2000:
                    StatusSale = Resource.Produced;
                    break;
                case 2001:
                    StatusSale = Resource.Planned;
                    break;
            }
            return StatusSale;
        }
    }
}
