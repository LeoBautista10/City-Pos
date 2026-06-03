using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses;

namespace ITNS.ERP.Web.Validations.Warehouses.DocumentWarehouses
{
    public class DocumentWarehouseItemVMValidator : AbstractValidator<DocumentWarehouseItemVM>
    {
        public DocumentWarehouseItemVMValidator()
        {
            RuleFor(r => r.ArticleId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Quantity).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Quantity).GreaterThan(0).WithMessage(Resource.GreaterThan + "0");

            RuleFor(r => r.Observations).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");
        }
    }
}