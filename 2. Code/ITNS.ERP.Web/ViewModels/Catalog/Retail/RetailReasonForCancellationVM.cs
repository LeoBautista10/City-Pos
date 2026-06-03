using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.Validations.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Retail
{
    public class RetailReasonForCancellationVM:GenericCatalogVM, IValidatableObject
    {
        public int? TypeOperation_CancelReason { get; set; }
        public string TypeOperation_CancelReasonVal { get; set; }

        public RetailReasonForCancellationVM(Model.RetailReasonForCancellation r)
        {
            this.Id = r.Id;
            this.Code = r.Code;
            this.Name = r.Name;
            this.Description = r.Description;
            this.Active = r.Active;
            this.TypeOperation_CancelReason =(int) r.TypeOperation_CancelReason;
            this.TypeOperation_CancelReasonVal = GetTextEnum(r.TypeOperation_CancelReason);


        }

        public RetailReasonForCancellationVM()
        {

        }

        public new IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {

            return new RetailReasonForCancellationVMValidator()
                                                 .Validate(this)
                                                 .Errors.Select(item =>
                                                                new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })
                                                                );

        }

        public string GetTextEnum(TypeOperation_CancelReason TypeOperation_CancelReason)
        {
            switch (TypeOperation_CancelReason)
            {
                case TypeOperation_CancelReason.Devolucion:
                    return Resource.Return;
                case TypeOperation_CancelReason.Cancelacion:
                    return Resource.Cancellation;
                case TypeOperation_CancelReason.Swap:
                    return "Swap";
                default:
                    return string.Empty;
            }
        }
    }
}