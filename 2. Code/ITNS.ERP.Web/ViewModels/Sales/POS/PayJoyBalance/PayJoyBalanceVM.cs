using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums.Sales.POS;
using ITNS.ERP.Web.Validations.Sales.POS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS.PayJoyBalance
{
    public class PayJoyBalanceVM : IValidatableObject
    {
        public int? Id { get; set; }
        public int? Folio { get; set; }
        public DateTime? TrasanccionDate { get; set; }
        public PayJoyBalanceStatus? Status { get; set; }
        public string StatusName { get; set; }
        public string FileUploadName { get; set; }
        public HttpPostedFileBase FileUpload { get; set; }

        public List<PayJoyBalanceItemsVM> Items { get; set; } = new List<PayJoyBalanceItemsVM>();

        public string Action { get; set; }

        public DateTime? CreatedDate { get; set; }
        public decimal? PurchaseCommission { get; set; }
        public decimal? PurchaseOutOfPocket { get; set; }
        public decimal? PaymentAmount { get; set; }
        public decimal? PurchaseAmount { get; set; }
        public decimal? PaymentCommission { get; set; }


        public decimal? PurchaseAmountRefund { get; set; }
        public decimal? PurchaseOutOfPocketRefund { get; set; }
        public decimal? PurchaseCommissionRefund { get; set; }
        public decimal? PaymentAmountRefund { get; set; }
        public decimal? PaymentCommissionRefund { get; set; }

        public int? QuantityDevices { get; set; }
        public int? BranchOfficeId { get; set; }

        public int? CFDI_InvoiceId { get; set; }
        public string FolioInvoice { get; set; }

        public int? CFDI_ComisionesVentaInvoiceId { get; set; }
        public string FolioCFDI_ComisionesVenta { get; set; }

        public int? CFDI_PagosInvoiceId { get; set; }
        public string FolioPagosInvoice { get; set; }

        public List<PayJoyBalanceItemsVM> ItemsPurchaseAmount { get; set; } = new List<PayJoyBalanceItemsVM>();
        public List<PayJoyBalanceItemsVM> ItemsPurchaseCommsion { get; set; } = new List<PayJoyBalanceItemsVM>();
        public List<PayJoyBalanceItemsVM> ItemsPaymentComission { get; set; } = new List<PayJoyBalanceItemsVM>();

        public PayJoyBalanceFiltersVM Filters { get; set; }

        public PayJoyBalanceVM() {
            this.Filters = new PayJoyBalanceFiltersVM();
        }

        public PayJoyBalanceVM(Model.SA_POSPayJoyBalance balance) {
            this.Id = balance.Id;
            this.Folio = balance.Folio;
            this.TrasanccionDate = balance.TrasanccionDate;
            this.Status = balance.Status;
            this.StatusName = GetStatusName(balance.Status);


            
            this.CreatedDate = balance.Created_Date;

            this.PurchaseCommission = balance.PurchaseCommission;
            this.PurchaseOutOfPocket = balance.PurchaseOutOfPocket;
            this.PaymentAmount = balance.PaymentAmount;
            this.PurchaseAmount = balance.PurchaseAmount;
            this.PaymentCommission = balance.PaymentCommission;

            this.PurchaseAmountRefund = balance.PurchaseAmountRefund;
            this.PurchaseOutOfPocketRefund = balance.PurchaseOutOfPocketRefund;
            this.PurchaseCommissionRefund = balance.PurchaseCommissionRefund;
            this.PaymentAmountRefund = balance.PaymentAmountRefund;
            this.PaymentCommissionRefund = balance.PaymentCommissionRefund;

            if (balance.CFDI_InvoiceId_FK != null)
            {
                this.CFDI_InvoiceId = balance.CFDI_InvoiceId_FK;
                this.FolioInvoice = string.Format("{0}{1}", balance.Company.CompanyStartFolio.PrefixInvoice, balance.CFDI_Invoice.Folio);
            }
            this.QuantityDevices = balance.QuantityDevices;
            
            if(balance.CFDI_InvoicePOCommisionId_FK!=null)
            {
                this.CFDI_ComisionesVentaInvoiceId = balance.CFDI_InvoicePOCommisionId_FK;
                this.FolioCFDI_ComisionesVenta= string.Format("{0}{1}", balance.Company.CompanyStartFolio.PrefixInvoice, balance.CFDI_InvoicePOCommision.Folio);

            }

            if (balance.CFDI_InvoicePACComissionId_FK != null)
            {
                this.CFDI_PagosInvoiceId = balance.CFDI_InvoicePACComissionId_FK;
                this.FolioPagosInvoice = string.Format("{0}{1}", balance.Company.CompanyStartFolio.PrefixInvoice, balance.CFDI_InvoicePACommission.Folio);

            }
        }

        public string GetStatusName(PayJoyBalanceStatus Status)
        {
            switch(Status)
            {
                case PayJoyBalanceStatus.Creado:
                    return Resource.Created;
                case PayJoyBalanceStatus.Conciliando:
                    return Resource.Reconciling;
                case PayJoyBalanceStatus.Conciliado:
                    return Resource.Reconciled;
                case PayJoyBalanceStatus.FacturadoParcial:
                    return string.Format("{0} {1}", Resource.Invoiced, Resource.Partial);
                case PayJoyBalanceStatus.Facturado:
                    return Resource.Invoiced;
                default: return "N/A";


            }
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            return new PayJoyBalanceVMValidator()
                                        .Validate(this)?
                                        .Errors
                                        .Select(error => new ValidationResult(error.ErrorMessage, new[] { error.PropertyName }));

        }
    }

    public class PayJoyBalanceBuilder
    {
        private readonly PayJoyBalanceVM _balance;
        public PayJoyBalanceBuilder(Model.SA_POSPayJoyBalance balance)
        {
            _balance = new PayJoyBalanceVM(balance);
        }

       

        public PayJoyBalanceBuilder WithItems(List<Model.SA_POSPayJoyBalanceItems> Items)
        {
            if (Items != null)
            {
                this._balance.Items = new List<PayJoyBalanceItemsVM>();
                Items
                    .OrderBy(a => a.Imei)
                    .ToList()
                    .ForEach(item => this._balance.Items.Add(new PayJoyBalanceItemsVM(item)));


            }
            
            return this;
        }
        public PayJoyBalanceBuilder WithItemsPurchaseAmount(List<Model.SA_POSPayJoyBalanceItems> Items)
        {
            if (Items != null)
            {
                this._balance.ItemsPurchaseAmount = new List<PayJoyBalanceItemsVM>();
                Items
                    .OrderBy(a => a.Imei)
                    .ToList()
                    .ForEach(item => this._balance.ItemsPurchaseAmount.Add(new PayJoyBalanceItemsVM(item)));


            }

            return this;
        }
        public PayJoyBalanceBuilder WithItemsPurchaseCommision(List<Model.SA_POSPayJoyBalanceItems> Items)
        {
            if (Items != null)
            {
                this._balance.ItemsPurchaseCommsion = new List<PayJoyBalanceItemsVM>();
                Items
                    .OrderBy(a => a.Imei)
                    .ToList()
                    .ForEach(item => this._balance.ItemsPurchaseCommsion.Add(new PayJoyBalanceItemsVM(item)));


            }

            return this;
        }

        public PayJoyBalanceBuilder WithItemsPaymentComission(List<Model.SA_POSPayJoyBalanceItems> Items)
        {
            if (Items != null)
            {
                this._balance.ItemsPaymentComission = new List<PayJoyBalanceItemsVM>();
                Items
                    .OrderBy(a => a.Imei)
                    .ToList()
                    .ForEach(item => this._balance.ItemsPaymentComission.Add(new PayJoyBalanceItemsVM(item)));


            }

            return this;
        }

        public PayJoyBalanceVM Build()
        {
            return _balance;
        }


    }
}