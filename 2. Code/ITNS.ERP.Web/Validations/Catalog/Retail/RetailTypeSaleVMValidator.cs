using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.Retail
{
    public class RetailTypeSaleVMValidator : AbstractValidator<RetailTypeSaleVM>
    {
        public RetailTypeSaleVMValidator()
        {
            RuleFor(r => r.Order).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.SpecificCustomer).NotNull().WithMessage(Resource.Required);

            When(r => r.SpecificCustomer == true, () => {
                RuleFor(r => r.Cat_CustomerId).NotNull().WithMessage(Resource.Required);

            });

            When(r => r.Insurance == true, () => {
                RuleFor(r => r.RetailTypeSaleInsurance).NotNull().WithMessage(Resource.Required);

            });

            RuleFor(r => r.PayMethods).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.TypeItems).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.IsChip).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.IsTag).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Invoice).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Insurance).NotEmpty().WithMessage(Resource.Required);

            When(r => r.IsItSellingTelephoneRecharges == true, () => {
                RuleFor(r => r.Cat_ExternalConeccionId).NotNull().WithMessage(Resource.Required);
            });

            When(r => r.TransaccionFee == true, () => {
                RuleFor(r => r.AmountTransaccionFee).NotNull().WithMessage(Resource.Required)
                                                    .GreaterThan(0).WithMessage(Resource.GreaterThanZero);

                RuleFor(r => r.Cat_ArticleFeeId).NotNull().WithMessage(Resource.Required);
            });



            When(r => r.IsMaxPaymentPerDay == true, () => {
                RuleFor(r => r.MaxPaymentPerDay).NotNull().WithMessage(Resource.Required)
                                                    .GreaterThan(0).WithMessage(Resource.GreaterThanZero);

                
            });
        }
    }
}