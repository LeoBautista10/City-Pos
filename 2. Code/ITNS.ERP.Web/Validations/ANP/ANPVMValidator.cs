using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Validations.Service;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Finance.CancellationInvoice;


namespace ITNS.ERP.Web.Validations
{
    public class ANPVMValidator : AbstractValidator<ANPVM>
    {
        public ANPVMValidator()
        {
            RuleFor(r => r.SampleId).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.Cat_TypeDocuemntApprovalId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.ProjectManager).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Observation).NotNull().WithMessage(Resource.Required);


              

            When(r => r.StatusId == 3, () =>
            {
                this.RuleFor(r => r.Planning).SetValidator(new ANP_PlanningVMValidator());
            });

            When(r => r.StatusId == 5, () =>
            {
                this.RuleFor(r => r.Quality).SetValidator(new ANP_QualityVMValidator());
            });

            When(r => r.StatusId == 7, () =>
            {
                this.RuleFor(r => r.Engineering).SetValidator(new ANP_EngineeringVMValidator());
            });
            When(r => r.StatusId == 9, () =>
            {
                this.RuleFor(r => r.Production).SetValidator(new ANP_ProductionVMValidator());
            });
            When(r => r.StatusId == 11, () =>
            {
                this.RuleFor(r => r.Process).SetValidator(new ANP_ProcessVMValidator());
            });






        }
    }
}