using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Finance;

namespace ITNS.ERP.Web.Validations.Finance.PettyCash
{
    public class PettyCashRequest_ExpenseReportVMValidator: AbstractValidator<PettyCashRequest_ExpenseReportVM>
    {
        public PettyCashRequest_ExpenseReportVMValidator()
        {

            RuleFor(r => r.Description).MaximumLength(256).WithMessage(Resource.MaxStringLength + " 256");
            RuleFor(r => r.PettyCashRequestId).NotEmpty().WithMessage(Resource.Required);
        
            

            RuleFor(r => r.ReturnCash).NotNull().WithMessage(Resource.Required);
            When(a => a.ReturnCash == true, () => {
                RuleFor(r => r.AmountToBeReturned).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.AmountToBeReturned).GreaterThan(0).WithMessage(Resource.GreaterThan+" 0");
            });

            When(a => a.ReturnCash == false, () => {
                RuleFor(r => r.Lst_ExpenseReportItems).NotNull().WithMessage(Resource.Required);
                RuleForEach(r => r.Lst_ExpenseReportItems).SetValidator(new PettyCashRequest_ExpenseReportItemsVMValidator());
                When(a => a.FoliosRequired, () => {
                    RuleFor(r => r.Lst_ExpenseReportFolios).NotNull().WithMessage(Resource.Required);
                    RuleForEach(r => r.Lst_ExpenseReportFolios).SetValidator(new PettyCashRequest_ExpenseReportFoliosVMValidator());
                });
                

            });

           
        }
    }
}