using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.Receptions;

namespace ITNS.ERP.Web.Validations.Purchases.Receptions
{
    public class ReceptionItemVMValidator : AbstractValidator<ReceptionItemVM>
    {
        public ReceptionItemVMValidator()
        {
            When(a => a.ArticleService && !a.Ubication, () => {
                RuleFor(r => r.Shelf).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Shelf).Length(0, 6).WithMessage(Resource.MaxStringLength + "6");
            });
            

            RuleFor(r => r.Observations).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            When(m => m.ToReceive != null, () => {

                //When(r => (r.ItemBarcodeData == null || r.ItemBarcodeData.Count == 0) || (r.QuantityCases==null || r.QuantityCases==0), () =>
                //{
                //    RuleFor(r => r.ToReceive).LessThanOrEqualTo(r => r.ToDeliver).WithMessage(Resource.LessThanOrEqualTo + " " + Resource.ToReceive);
                //});
                

                When(a => a.Serialized, () => {

                    RuleFor(a => a.NoSerie).NotNull().WithMessage(Resource.Required);
                    RuleFor(a => a.NoSerie).MinimumLength(4).WithMessage(Resource.MinStringLength + " 4");
                    //RuleFor(a => a.NoSerie).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");
                });
                When(a => a.LotProvider, () => {

                    RuleFor(a => a.NoSerie).NotNull().WithMessage(Resource.Required);
                    RuleFor(a => a.NoSerie).MinimumLength(4).WithMessage(Resource.MinStringLength + " 4");
                    //RuleFor(a => a.NoSerie).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");
                });
            });

            When(m => m.Expire && m.ToReceive != null && m.ToReceive > 0, () => {
                RuleFor(r => r.ExpireDate).NotEmpty().WithMessage(Resource.Required); 
            });

            When(m => m.Packaging && m.ToReceive != null && m.ToReceive > 0, () => { 
                RuleFor(r => r.PackingDate).NotEmpty().WithMessage(Resource.Required);
            });



        }
    }
}