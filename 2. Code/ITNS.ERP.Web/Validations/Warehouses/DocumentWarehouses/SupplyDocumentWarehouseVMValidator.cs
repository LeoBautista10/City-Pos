using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses;

namespace ITNS.ERP.Web.Validations.Warehouses.DocumentWarehouses
{
    public class SupplyDocumentWarehouseVMValidator : AbstractValidator<SupplyDocumentWarehouseVM>
    {
        public SupplyDocumentWarehouseVMValidator()
        {
            RuleFor(r => r.Item).Must(r => r != null).WithMessage(Resource.DocumentWarehouseError1).OverridePropertyName("");

            RuleForEach(c => c.Item).SetValidator(new SupplyDocumentWarehouseItemVMValidator());
        }
    }
}