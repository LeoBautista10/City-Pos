using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Validations.Sales.InvoiceTaxDirect;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice.InvoiceTaxDirect
{
    public class InvoiceTaxDirectVM:IValidatableObject
    {
        public int? Id { get; set; }
        public int? TypeSaleId { get; set; }
        public int? Whs_WarehouseId { get; set; }
        public int? TypeSale { get; set; }
        public int? CustomerId { get; set; }
        public int? ValueTaxesId { get; set; }
        public decimal ValueTaxes { get; set; }
        public int? ShiptoId { get; set;  }
        public string Shipto { get; set; }
        public int? CurrencyId { get; set; }
        public int? Cat_PaymentTermsId { get; set; }
        public int? Cat_SAT_PaymentMethodId { get; set; }
        public int? Cat_SAT_WayToPayId { get; set; }
        public string PurchaseOrder { get; set; }
        public string Comments { get; set; }
        public bool CustomerForeign { get; set; }
        public int? POS_TypeSaleId { get; set; }
        public DateTime? POS_DateStart { get; set; }
        public DateTime? POS_DateEnd { get; set; }
        public decimal? IVA { get; set; }
        public List<InvoicePOSVM> Lst_Items { get; set; }

        public CfdiVersion CfdiVersion { get; set; }
        public decimal? ExchangeRate { get; set; }
        public int? Cat_SAT_UseCFDIId { get; set; }
        
        public InvoiceTaxDirectVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            return new InvoiceTaxDirectVMValidator()
                                        .Validate(this)?
                                        .Errors
                                        .Select(error => new ValidationResult(error.ErrorMessage, new[] { error.PropertyName }));

        }
    }
}