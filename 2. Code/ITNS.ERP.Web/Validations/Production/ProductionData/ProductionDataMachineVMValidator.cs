using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Production.ProductionData;

namespace ITNS.ERP.Web.Validations.Production.ProductionData
{
    public class ProductionDataMachineVMValidator : AbstractValidator<ProductionDataMachineVM>
    {
        public ProductionDataMachineVMValidator()
        {
            RuleFor(a => a.Order).NotEmpty().WithMessage(Resource.Required);

            RuleFor(a => a.Process).NotEmpty().WithMessage(Resource.Required);

            RuleFor(a => a.MachineId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(a => a.Machine).NotEmpty().WithMessage(Resource.Required);

            RuleFor(a => a.Machine).NotEmpty().WithMessage(Resource.Required);

            RuleFor(a => a.Hours).NotEmpty().WithMessage(Resource.Required);

            RuleFor(x => x.OptionalMachineId).NotEqual(a => a.MachineId).WithMessage(Resource.ProductionDataError2);
        }
    }
}