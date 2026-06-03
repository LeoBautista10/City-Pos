using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class ArticleVMValidator : AbstractValidator<ArticleVM>
    {
        public ArticleVMValidator()
        {
            //RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Code).Length(0, 50).WithMessage(Resource.MaxStringLength + "50");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Name).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            //RuleFor(r => r.NameUS).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NameUS).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");

            //RuleFor(r => r.Description).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");

            //RuleFor(r => r.DescriptionUS).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.DescriptionUS).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.SAT_ProdServ_Key).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.SAT_ProdServ_Key).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.SAT_ProdServ_KeyDescription).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.SAT_ProdServ_KeyDescription).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.AverageCost).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Inventory).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.Lot).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.Serialized).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.Expire).NotNull().WithMessage(Resource.Required);
           
            RuleFor(r => r.UnitOfMeasureId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.TypeId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.ClassId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.GroupId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.SubgroupId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.TypeProduct).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(r => r.TypeProductIds).NotEmpty().WithMessage(Resource.Required);

            When(r => r.TypeProduct == 5 || r.TypeProduct == -6, () => {
                RuleFor(r => r.AccountId).NotEmpty().WithMessage(Resource.Required);
            });

            RuleForEach(c => c.AgreementItem).SetValidator(new ArticleAgreementVMValidator());
            RuleForEach(c => c.PriceItem).SetValidator(new ArticlePriceVMValidator());

            When(c => c.Sys_ManageSellercenter, () => {
                RuleForEach(c => c.ItemSellerCenter).SetValidator(new ArticleSellerCenterVMValidator());
            });
            


            RuleFor(r => r.TariffFraction).Length(0, 60).WithMessage(Resource.MaxStringLength + " 60");
            

            When(c => c.TariffFraction != "" && c.TariffFraction!=null, () =>
            {
                RuleFor(r => r.BrandId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.SAT_CustomsUnitOfMeasureId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.StandardMeasurement).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.StandardMeasurement).GreaterThan(0).WithMessage(Resource.GreaterThan +" 0");
            });
            //RuleFor(r => r.Brand).Length(0, 35).WithMessage(Resource.MaxStringLength + " 35");

            When(a => a.SafetyStock, () => {
                RuleFor(r => r.SafetyStock_Value).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.SafetyStock_Value).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
            });

            RuleFor(a => a.UPC).MaximumLength(250).WithMessage(Resource.MaxStringLength + " 250");

            RuleFor(r => r.HazardousMaterial).NotNull().WithMessage(Resource.Required);
            When(r => r.HazardousMaterial == 1, () => {
                RuleFor(r => r.Sys_SAT_CPorte_HazardousMaterialId).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.Sys_SAT_CPorte_PackagingTypeId).NotNull().WithMessage(Resource.Required);

            });
        }
    }
}