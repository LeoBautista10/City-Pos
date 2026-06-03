using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Sales;

namespace ITNS.ERP.Web.Validations.Sales
{
    public class SaleProjectVMValidator : AbstractValidator<SaleProjectVM>
    {
        public SaleProjectVMValidator()
        {
            When(a => a.Picking == null || a.Picking == false, () => {
                RuleFor(r => r.WarehouseId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.CustomerId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.PaymentTermsId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.CurrencyId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.IncotermId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.CustomerShipToId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.CommitmentDate).NotEmpty().WithMessage(Resource.Required);
                //RuleFor(r => r.Retention).NotNull().WithMessage(Resource.Required);

                RuleFor(r => r.ResponsibleClient).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.ResponsibleClient).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

                //When(m => m.Foreign != null && m.Foreign == false, () => {
                //    RuleFor(r => r.Retention).NotEmpty().WithMessage(Resource.Required);

                //    When(m => m.Retention != null && m.Retention == true, () => {
                //        RuleFor(r => r.ValueTaxesId).NotEmpty().WithMessage(Resource.Required);
                //    });
                //});

                When(m => m.StatusId == 1, () => {
                    RuleFor(r => r.Status).NotEmpty().WithMessage(Resource.Required);
                    When(m => m.Status != null && m.Status.Value == true, () => {
                        RuleFor(r => r.PurchaseOrder).NotEmpty().WithMessage(Resource.Required);
                        RuleFor(r => r.ProfitPercentage).NotEmpty().WithMessage(Resource.Required);
                        RuleFor(r => r.ProfitPercentage).GreaterThan(0).WithMessage(Resource.GreaterThanZero);
                        RuleFor(r => r.RequestOffer).NotEmpty().WithMessage(Resource.Required);
                        RuleFor(r => r.ProjectName).NotEmpty().WithMessage(Resource.Required);
                    });

                    When(m => m.Status != null && m.Status.Value == false, () => {
                        RuleFor(r => r.CommentsAuthorization).NotEmpty().WithMessage(Resource.Required);
                    });
                });

                When(m => m.Folio != null, () => {
                    RuleFor(r => r.Item).Must(r => r != null).WithMessage(Resource.SaleProjectError2).OverridePropertyName("");
                });

                RuleFor(r => r.PurchaseOrder).Length(0, 20).WithMessage(Resource.MaxStringLength + "20");
                RuleFor(r => r.RequestOffer).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");
                RuleFor(r => r.ProjectName).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");
                RuleFor(r => r.ProjectName).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.CommentsAuthorization).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

                RuleFor(r => r.Concept).Must(r => r != null).WithMessage(Resource.SaleProjectError1).OverridePropertyName("");

                RuleForEach(c => c.Item).SetValidator(new SaleProjectItemVMValidator());
                RuleForEach(c => c.Concept).SetValidator(new SaleProjectConceptVMValidator());
            });
        }
    }
}