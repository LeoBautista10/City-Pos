using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Warehouses;
using System.Linq;

namespace ITNS.ERP.Web.Validations.Warehouses
{
    public class WarehouseVMValidator : AbstractValidator<WarehouseVM>
    {
        public WarehouseVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).Length(0, 20).WithMessage(Resource.MaxStringLength + "20");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.TypeWarehouseId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.AccountId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.InitialReceipt).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.InitialLot).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.TypeProductIds).NotEmpty().WithMessage(Resource.Required);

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

            When(a => a.Id != 0, () =>
            {
                When(r => r.Item != null, () => {
                    RuleFor(r => r.Item).Must(r => r.Any(b => b.Selected == true)).WithMessage("Debe de agregar por lo menos un articulo").OverridePropertyName("");
                });
            });

            When(a => a.SalesWithin_Soriana == true, () =>
            {
                RuleFor(a => a.SorianaId).NotEmpty().WithMessage(Resource.Required).MaximumLength(4)
                                                    .WithMessage(Resource.MaxStringLength + " 4");
                
            });
        }
    }
}