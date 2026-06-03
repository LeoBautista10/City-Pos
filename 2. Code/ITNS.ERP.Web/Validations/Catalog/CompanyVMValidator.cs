using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class CompanyVMValidator : AbstractValidator<CompanyVM>
    {
        public CompanyVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).Length(0, 20).WithMessage(Resource.MaxStringLength + "20");

            RuleFor(r => r.Prefix).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Prefix).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Description).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.RFC).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.RFC).Length(0, 15).WithMessage(Resource.MaxStringLength + "15");

            RuleFor(r => r.LegalName).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.LegalName).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.Phone).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.FolioImmex).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.FolioImmex).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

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

            When(m => m.Id != 0, () =>
            {
                RuleFor(r => r.Item).Must(r => r != null).WithMessage(Resource.CompanyError2).OverridePropertyName("");

                RuleFor(c => c.AuthorizationRange).SetValidator(new CompanyAuthorizationRangeVMValidator());
            });

            When(m => m.Id == 0, () =>
            {
                RuleFor(c => c.Default).SetValidator(new CompanyDefaultVMVMValidator());
            });

            RuleFor(c => c.StartFolio).SetValidator(new CompanyStartFolioVMValidator());
            RuleFor(c => c.SystemAlteration).SetValidator(new CompanySystemAlterationVMValidator());
            
        }
    }
}