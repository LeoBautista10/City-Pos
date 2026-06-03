using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Sales;

namespace ITNS.ERP.Web.Validations.Sales
{
    public class InternalOrderVMValidator : AbstractValidator<InternalOrderVM>
    {
        public InternalOrderVMValidator()
        {
            RuleFor(r => r.WarehouseId).NotEmpty().WithMessage(Resource.Required);

            //RuleFor(r => r.CustomerId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.CommitmentDate).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Observations).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.Item).Must(r => r != null).WithMessage(Resource.YouMustAddOneArticle);

            When(a => a.InAuthorization != null, () => {
                RuleFor(r => r.CommentsAuthorization).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

                When(m => m.StatusId == 1, () => {
                    RuleFor(r => r.Status).NotEmpty().WithMessage(Resource.Required);

                    When(m => m.Status != null && m.Status.Value == false, () => {
                        RuleFor(r => r.CommentsAuthorization).NotEmpty().WithMessage(Resource.Required);
                    });
                });
            });

            RuleForEach(c => c.Item).SetValidator(new InternalOrderItemVMValidator());
        }
    }
}