using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Asset; 

namespace ITNS.ERP.Web.Validations
{
    public class AssetVMValidator : AbstractValidator<AssetVM>
    {
        public AssetVMValidator()
        {
            RuleFor(r => r.ArticleId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.SerieNumber).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.DepartmentId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.LocationId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.AssetClassificationId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.AccountId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Admin_UserManagerId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.LabelNumber).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.EconomicNumber).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.BookValue).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MonthUser).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.OriginalValue).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.OriginalValue).GreaterThanOrEqualTo(1).WithMessage(Resource.GreaterThanOrEqualTo+" 1");
            RuleFor(r => r.LeavingDate).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.StartDepreciationDate).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.ProviderId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CurrencyId).NotEmpty().WithMessage(Resource.Required);


            RuleFor(r => r.PurchaseOrder).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Invoice).NotEmpty().WithMessage(Resource.Required);
        }
    }
}