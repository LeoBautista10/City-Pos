using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses;

namespace ITNS.ERP.Web.Validations.Warehouses.DocumentWarehouses
{
    public class ReturnDocumentWarehouseItemVMValidator : AbstractValidator<ReturnDocumentWarehouseItemVM>
    {
        public ReturnDocumentWarehouseItemVMValidator()
        {
            When(a => a.ToReturn != null, () => {
                RuleFor(r => r.ToReturn).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");
                RuleFor(r => r.ToReturn).LessThanOrEqualTo(a => a.ForReturning).WithMessage(Resource.ReturnDocumentWarehouseError1);
            });
        }
    }
}