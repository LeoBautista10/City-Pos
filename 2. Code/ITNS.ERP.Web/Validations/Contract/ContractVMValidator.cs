using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Finance.CancellationInvoice; 

namespace ITNS.ERP.Web.Validations
{
    public class ContractVMValidator : AbstractValidator<ContractVM>
    {
        public ContractVMValidator()
        {
            RuleFor(r => r.NoContract).Length(0, 20).WithMessage(Resource.MaxStringLength + "20").NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CustomerId_FK).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(r => r.WarehouseLotItemId_FK).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.StartDate).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PreventiveVisits).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CorrectVisits).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.TypeContractId_FK).NotEmpty().WithMessage(Resource.Required);
        }
    }
}