using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Finance;


namespace ITNS.ERP.Web.Validations.Finance
{
    public class LaborAndIndirectCostsVMValidator : AbstractValidator<LaborAndIndirectCostsVM>
    {
        public LaborAndIndirectCostsVMValidator()
        {
            RuleFor(r => r.Cat_MachineId_FK).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.MachineHourCost).NotEmpty()
                .WithMessage(Resource.Required);

            RuleFor(r => r.ManHourCost).NotEmpty()
                .WithMessage(Resource.Required);
        }
    }
}