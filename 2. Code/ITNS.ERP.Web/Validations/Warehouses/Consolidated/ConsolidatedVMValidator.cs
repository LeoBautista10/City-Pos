using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Warehouses.Consolidated;

namespace ITNS.ERP.Web.Validations.Warehouses.Consolidated
{
    public class ConsolidatedVMValidator : AbstractValidator<ConsolidatedVM>
    {
        public ConsolidatedVMValidator()
        {
            RuleFor(r => r.WarehouseId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.ArticleId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Item).Must(r => r != null).WithMessage(Resource.ConsolidatedError6).OverridePropertyName("");
        }
    }
}