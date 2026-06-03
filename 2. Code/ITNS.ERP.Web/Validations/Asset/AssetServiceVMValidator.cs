using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Asset;

namespace ITNS.ERP.Web.Validations
{
    public class AssetServiceVMValidator : AbstractValidator<AssetServiceVM>
    {
        public AssetServiceVMValidator()
        {
            RuleFor(r => r.AssetsId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.AssetsStatusId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Description).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Comment).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Admin_UserManagerId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Admin_UserNotificationId).NotEmpty().WithMessage(Resource.Required); 

        }
    }
}