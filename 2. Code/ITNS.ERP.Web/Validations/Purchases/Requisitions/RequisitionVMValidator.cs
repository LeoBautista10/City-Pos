using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.Requisitions;

namespace ITNS.ERP.Web.Validations.Purchases.Requisitions
{
    public class RequisitionVMValidator : AbstractValidator<RequisitionVM>
    {
        public RequisitionVMValidator()
        {
            RuleFor(r => r.RequiredDate).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.LocationId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.DepartmentId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.GroupId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.OrderReference).NotEmpty().WithMessage(Resource.Required);

            When(m => m.OrderReference != null && m.OrderReference.Value, () => {
                RuleFor(r => r.Reference).NotEmpty().WithMessage(Resource.Required);
            });

            RuleFor(r => r.Observations).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.Item).Must(r => r != null).WithMessage(Resource.RequisitionError2).OverridePropertyName("");


            RuleForEach(c => c.Item).SetValidator(new RequisitionItemVMValidator());

           


        }
    }
}