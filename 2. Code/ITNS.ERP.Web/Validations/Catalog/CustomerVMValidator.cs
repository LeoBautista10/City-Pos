using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class CustomerVMValidator : AbstractValidator<CustomerVM>
    {
        public CustomerVMValidator()
        {

            When(r => r.AutogenerateFoliolCode == false, () => {
                RuleFor(a => a.Code).NotEmpty().WithMessage(Resource.Required);
            });

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.Cat_PaymentTermsId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_CurrencyId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_CountryId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_StateId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_CityId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Street).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Street).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.OutdoorNumber).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.OutdoorNumber).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");
            RuleFor(r => r.InteriorNumber).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");
            RuleFor(r => r.ReferenceStreet).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.Colony).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Colony).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.PostalCode).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PostalCode).MinimumLength(2).WithMessage(Resource.MinStringLength+" 2");
            RuleFor(r => r.PostalCode).MaximumLength(10).WithMessage(Resource.MaxStringLength+" 10");
            //RuleFor(p => p.PostalCode).GreaterThanOrEqualTo(10000).WithMessage(Resource.GreaterThanOrEqualTo + "10000");
            //RuleFor(p => p.PostalCode).LessThanOrEqualTo(99999).WithMessage(Resource.LessThanOrEqualTo + "99999");
            RuleFor(p => p.Email).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(p => p.Email).EmailAddress().WithMessage(Resource.EmailInvalid);
            RuleFor(r => r.Email).MaximumLength(1000).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(p => p.Contact_Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Contact_Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(p => p.Cat_SAT_WayToPayId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(p => p.Cat_SAT_PaymentMethodId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(p => p.Cat_SAT_UseCFDIId).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(p => p.Admin_UserManagerId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(p => p.Cat_IncotermId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.RFC).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.RFC).MaximumLength(20).WithMessage(Resource.Required);
            //RuleFor(a => a.ReportES_IN).NotEmpty().WithMessage(Resource.Required);
            /// RuleFor(a => a.CustomerShipTo).NotNull().WithMessage(Resource.Required);
            RuleFor(a => a.CustomerBillTo).NotNull().WithMessage(Resource.Required);

            //RuleForEach(c => c.CustomerShipTo).SetValidator(new CustomerShipToVMValidator());
            RuleFor(c => c.CustomerBillTo).SetValidator(new CustomerBillToVMValidator());
            //RuleFor(a => a.CreditLimit).NotEmpty().WithMessage(Resource.Required);

            When(a => a.CreditLimit, () =>
            {
                RuleFor(a => a.CreditLimitValue).NotEmpty().WithMessage(Resource.Required);
                RuleFor(a => a.CreditLimitValue).GreaterThanOrEqualTo(1).WithMessage(Resource.GreaterThanOrEqualTo + " 1");
                RuleFor(a => a.InsuranceCompanyCredit).NotEmpty().WithMessage(Resource.Required);
                RuleFor(a => a.InsuranceCompanyCredit).GreaterThanOrEqualTo(1).WithMessage(Resource.GreaterThanOrEqualTo + " 1");
            });

            RuleFor(c => c.SAT_TaxRegimeId).NotEmpty().WithMessage(Resource.Required);
        }
    }
}