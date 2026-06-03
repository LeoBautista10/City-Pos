using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses;

namespace ITNS.ERP.Web.Validations.Warehouses.DocumentWarehouses
{
    public class SupplyDocumentWarehouseItemVMValidator : AbstractValidator<SupplyDocumentWarehouseItemVM>
    {
        public SupplyDocumentWarehouseItemVMValidator()
        {
            RuleFor(r => r.SupplyObservations).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");
        }
    }
}