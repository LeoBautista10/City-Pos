using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Sales;

namespace ITNS.ERP.Web.Validations.Sales
{
    public class Sale_InvoiceToVMValidator : AbstractValidator<Sale_InvoiceToVM>
    {
        public Sale_InvoiceToVMValidator()
        {
            RuleFor(r => r.RFC).NotEmpty().WithMessage(Resource.Required);

            When(a => a.Cat_CountryId == 1, () =>//only Mexico
            {
                RuleFor(r => r.RFC).MinimumLength(12).WithMessage(Resource.MinStringLength + " 12");
                RuleFor(r => r.RFC).MaximumLength(13).WithMessage(Resource.MaxStringLength + " 13");
                
            });

            When(a => a.Cat_CountryId != 1, () =>//only Mexico
            {
                RuleFor(r => r.RFC).MaximumLength(15).WithMessage(Resource.MaxStringLength + " 15");

            });

            RuleFor(r => r.SAT_WayToPayId).NotEmpty().WithMessage(Resource.Required);

            When(r => r.RFC != "XAXX010101000" && r.RFC != "XEXX010101000", () => {
                RuleFor(r => r.LegalName).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.LegalName).MaximumLength(250).WithMessage(Resource.MaxStringLength + " 250");
                RuleFor(r => r.Cat_CountryId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Cat_StateId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Cat_CityId).NotEmpty().WithMessage(Resource.Required);
                //RuleFor(r => r.Street).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Street).MaximumLength(250).WithMessage(Resource.MaxStringLength + " 250");
                RuleFor(r => r.OutdoorNumber).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.OutdoorNumber).MaximumLength(15).WithMessage(Resource.MaxStringLength + "15");
                RuleFor(r => r.InteriorNumber).MaximumLength(15).WithMessage(Resource.MaxStringLength + "15");
                RuleFor(r => r.ReferenceStreet).MaximumLength(500).WithMessage(Resource.MaxStringLength + "500");

                //RuleFor(r => r.Colony).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Colony).MaximumLength(250).WithMessage(Resource.MaxStringLength + "250");
                RuleFor(r => r.PostalCode).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.PostalCode).MaximumLength(10).WithMessage(Resource.MaxStringLength + "10");
                RuleFor(r => r.SAT_PaymentMethodId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.SAT_UseCfdiId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.SAT_TaxRegimeId).NotEmpty().WithMessage(Resource.Required);
            });

                        
        }
    }
}