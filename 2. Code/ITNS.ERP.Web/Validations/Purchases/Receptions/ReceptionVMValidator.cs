using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.Receptions;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Validations.Purchases.Receptions
{
    public class ReceptionVMValidator : AbstractValidator<ReceptionVM>
    {
        public ReceptionVMValidator()
        {
            When(a => a.IsManifiesto == false, () =>
            {
                RuleFor(x => x.Item).Must(ReceiveOne).WithMessage(Resource.ReceptionError1);//.OverridePropertyName("");

                When(m => m.Foreign, () =>
                {
                    RuleFor(r => r.PedimentoId).NotEmpty().WithMessage(Resource.Required);
                    // RuleFor(r => r.Pedimento).NotEmpty().WithMessage(Resource.Required);
                    // RuleFor(r => r.Pedimento).Length(0, 16).WithMessage(Resource.MaxStringLength + "16");
                });

                When(m => m.LotQuantity, () =>
                {
                    RuleFor(m => m.Cat_UnitMeasurementId).NotEmpty().WithMessage(Resource.Required);
                    RuleFor(m => m.Quantity).NotEmpty().WithMessage(Resource.Required);
                    RuleFor(m => m.Quantity).GreaterThanOrEqualTo(1).WithMessage(Resource.GreaterThanOrEqualTo + " 1");
                    RuleFor(m => m.PalletDescription).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");
                });

                RuleForEach(c => c.Item).SetValidator(new ReceptionItemVMValidator());
            });
           
            
        }

        private bool ReceiveOne(IEnumerable<ReceptionItemVM> Items)
        {
            if (Items.Any(a => a.ToReceive > 0))
                return true;
            else
                return false;
        }
    }
}