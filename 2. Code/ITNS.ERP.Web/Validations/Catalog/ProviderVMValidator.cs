using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class ProviderVMValidator : AbstractValidator<ProviderVM>
    {
        public ProviderVMValidator()
        {
            When(r => r.CodeAutogenerate == false, () => {
                RuleFor(a => a.Code).NotEmpty().WithMessage(Resource.Required);
            });


            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + " 120");

            RuleFor(r => r.RFC).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.RFC).MaximumLength(25).WithMessage(Resource.MaxStringLength + " 25");

            RuleFor(r => r.LegalName).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.LegalName).Length(0, 120).WithMessage(Resource.MaxStringLength + " 120");

            RuleFor(r => r.PaymentTermId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.CurrencyId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.AccountId).NotEmpty().WithMessage(Resource.Required);

            #region Address

            RuleFor(r => r.CountryId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.StateId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.CityId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Street).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Street).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.OutdoorNumber).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.OutdoorNumber).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.InteriorNumber).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.ReferenceStreet).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.Colony).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Colony).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.PostalCode).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(p => p.PostalCode).GreaterThanOrEqualTo(10000).WithMessage(Resource.GreaterThanOrEqualTo + "10000");
            //RuleFor(p => p.PostalCode).LessThanOrEqualTo(99999).WithMessage(Resource.LessThanOrEqualTo + "99999");

            RuleFor(r => r.PhoneNumber).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            #endregion

            RuleFor(p => p.Contact).NotEmpty().WithMessage(Resource.Required);
            RuleFor(p => p.Contact).Length(0, 120).WithMessage(Resource.MaxStringLength + " 120");

            RuleFor(p => p.Email).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(p => p.Email).EmailAddress().WithMessage(Resource.EmailInvalid);
            RuleFor(p => p.Email).MaximumLength(1000).WithMessage(Resource.MaxStringLength + " 1000");

            RuleFor(p => p.UserInChargeId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(p => p.GroupIds).NotEmpty().WithMessage(Resource.Required);

            RuleFor(p => p.CustomsBroker).NotNull().WithMessage(Resource.Required);

            When(a => a.CustomsBroker == true, () =>
            {

                RuleFor(p => p.AccountAAId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(p => p.AccountPedId).NotEmpty().WithMessage(Resource.Required);

                #region Shipto

                RuleFor(r => r.Shipto_Name_Address).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Shipto_Name_Address).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");

                RuleFor(r => r.Shipto_CountryId).NotEmpty().WithMessage(Resource.Required);

                RuleFor(r => r.Shipto_StateId).NotEmpty().WithMessage(Resource.Required);

                RuleFor(r => r.Shipto_Cat_CityId).NotEmpty().WithMessage(Resource.Required);

                RuleFor(r => r.Shipto_Street).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Shipto_Street).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

                RuleFor(r => r.Shipto_OutdoorNumber).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Shipto_OutdoorNumber).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");

                RuleFor(r => r.Shipto_InteriorNumber).Length(0, 10).WithMessage(Resource.MaxStringLength + "10");

                RuleFor(r => r.Shipto_ReferenceStreet).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

                RuleFor(r => r.Shipto_Colony).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Shipto_Colony).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

                RuleFor(r => r.Shipto_PostalCode).NotEmpty().WithMessage(Resource.Required);
                //RuleFor(p => p.PostalCode).GreaterThanOrEqualTo(10000).WithMessage(Resource.GreaterThanOrEqualTo + "10000");
                //RuleFor(p => p.PostalCode).LessThanOrEqualTo(99999).WithMessage(Resource.LessThanOrEqualTo + "99999");

                RuleFor(r => r.Shipto_PhoneNumber).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

                #endregion

            });

            When(a => a.RelationToSpecificItems, () => {

                RuleFor(a => a.Lst_items).NotNull().WithMessage(Resource.Required);
                
            });
         
        }
    }
}