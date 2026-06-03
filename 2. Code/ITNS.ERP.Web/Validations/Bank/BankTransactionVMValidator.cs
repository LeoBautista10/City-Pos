using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Bank; 

namespace ITNS.ERP.Web.Validations.Bank
{
    public class BankTransactionVMValidator : AbstractValidator<BankTransactionVM>
    {
        public BankTransactionVMValidator()
        {
            RuleFor(r => r.Concept).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Concept).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");
             

            RuleFor(r => r.Deposit).NotEmpty().NotEqual(0).WithMessage(Resource.Required).When(w => w.ItemsEx?.Count == 0); 
            RuleFor(r => r.TypeTransactionId ).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.DateBank).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.BankReferent).NotEmpty().WithMessage(Resource.Required).When(w => w.ItemsEx?.Count == 0);
            RuleFor(r => r.BankReferent).Length(0, 50).WithMessage(Resource.MaxStringLength + "50").When(w => w.ItemsEx?.Count == 0);

            RuleFor(r => r.CVD_TOTAL).NotEmpty().WithMessage(Resource.Required).When(w=> w.TypeTransactionId==7);

            When(r => r.TypeTransactionId == 9, () => {
                RuleFor(r => r.ValeApplyTo).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.ValeId).NotNull().WithMessage(Resource.Required);

            });

        }
    }
}