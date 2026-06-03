using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses;

namespace ITNS.ERP.Web.Validations.Warehouses.DocumentWarehouses
{
    public class DocumentWarehouseVMValidator : AbstractValidator<DocumentWarehouseVM>
    {
        public DocumentWarehouseVMValidator()
        {
            RuleFor(r => r.LocationId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.DepartmentId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.WarehouseId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Observations).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.Item).Must(r => r != null).WithMessage(Resource.DocumentWarehouseError1).OverridePropertyName("");

            RuleForEach(c => c.Item).SetValidator(new DocumentWarehouseItemVMValidator());
        }
    }
}