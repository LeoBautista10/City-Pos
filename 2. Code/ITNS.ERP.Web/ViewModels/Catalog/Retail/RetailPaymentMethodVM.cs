using ITNS.ERP.Web.Validations.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Retail
{
    public class RetailPaymentMethodVM:GenericCatalogVM, IValidatableObject
    {
        public bool RequireReference { get; set; }
        public bool RequireVoucher { get; set; }
        public bool TpbRequired { get; set; }
        public bool FolioIneRequired { get; set; }
        public string Currency { get; set; }
        public int? Cat_CurrencyId { get; set; }
        public bool ReturnFolioRequired { get; set; }
        public bool PaymentIsElectronic { get; set; }
        public bool IsStringReference { get; set; }
        public bool ItsCoupon { get; set; }
        public decimal? LimitPerPayment { get; set; }
        public bool ItsClubPago { get; set; }
        public bool ConcilationBC { get; set; }
        public RetailPaymentMethodVM(Model.RetailPaymentMethod method)
        {
            this.Id = method.Id;
            this.Code = method.Code;
            this.Name = method.Name;
            this.Description = method.Description;
            this.Active = method.Active;

            this.RequireReference = method.RequireReference;
            this.RequireVoucher = method.RequireVoucher;
            this.TpbRequired = method.TpbRequired;
            this.FolioIneRequired = method.FolioIneRequired;
            this.Cat_CurrencyId = method.Cat_CurrencyId_FK;
            this.Currency = method.Currency?.Code;
            this.ReturnFolioRequired = method.ReturnFolioRequired;
            this.PaymentIsElectronic = method.PaymentIsElectronic;
            this.IsStringReference = method.IsStringReference;
            this.ItsCoupon = method.ItsCoupon;
            this.LimitPerPayment = method.LimitPerPayment;
            this.ItsClubPago = method.ItsClubPago;
            this.ConcilationBC = method.ConcilationBC;
        }

        public RetailPaymentMethodVM()
        {

        }

        public new IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {

            return new RetailPaymentMethodVMValidator()
                                                 .Validate(this)
                                                 .Errors
                                                 .Select(item =>
                                                                new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
           
        }
    }
}