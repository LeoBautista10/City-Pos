using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.RequestQuotations;

namespace ITNS.ERP.Web.Validations.RequestQuotations
{
    public class MaterialDataVMValidator : AbstractValidator<MaterialDataVM>
    {
        public MaterialDataVMValidator()
        {
            RuleFor(r => r.NumberPresentationPieces).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NumberPresentationPieces).GreaterThan(0);

            RuleFor(r => r.ApplicationID).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ApplicationID).GreaterThan(0);

            RuleFor(r => r.WorkingConditions).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.Description).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Description).MaximumLength(250).WithMessage(Resource.MaxStringLength + "250");

            RuleFor(r => r.UnitOfMeasureID).NotEmpty().WithMessage(Resource.Required); 

            RuleFor(r => r.QtyMonthly).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.QtyMonthly).GreaterThan(0);

            RuleFor(r => r.QtyAnnual).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.QtyAnnual).GreaterThan(0);

            RuleFor(r => r.Manufacture).NotNull().WithMessage(Resource.Required);

            //RuleFor(r => r.SingleManufacture).NotEmpty().WithMessage(Resource.Required);

            //RuleFor(r => r.ManufacturingProgram).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.TimeReqInProduction).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.TimeReqInProduction).GreaterThan(0);

            RuleFor(r => r.NumberOfSamplesForApproval).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.NumberOfSamplesForApproval).GreaterThan(0);

            RuleFor(r => r.BusinessTypeID).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.DesignBasis).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.IsDeliveredDraw).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.IsDeliveredSample).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.IsDeliveredTemplate).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.CurrentReview).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CurrentReview).MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.MaterialSpecifications).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.MaterialSpecifications).MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");


            RuleFor(r => r.ApplicableStandardInt).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.ApplicableStandardInt).MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.ToleranceID).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.TypeMarketID).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.PresentationID).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.ApplicableStandardInt).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.IsDesvirado).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.ArrangementID).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.PackagingID).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.RoHS).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.REACH).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.IMDS).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.UL).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.PPAPID).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.APQP).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.CertificateMaterials).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.DimensionalReport).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.LabelID).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.MasterLabel).NotNull().WithMessage(Resource.Required);

            RuleFor(r => r.TypeFlooringID).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.TypeBoxID).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.PackingList).NotNull().WithMessage(Resource.Required);

            //RuleFor(r => r.PartSAI).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.SpecialRequirements).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.SpecialRequirements).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.NumberPiecesToDimension).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.Materials).NotNull().WithMessage(Resource.AtLeastOneMaterial).OverridePropertyName("Materials");

            RuleFor(r => r.Adhesive).NotNull().WithMessage(Resource.Required);
            When(m => m.Adhesive != null && m.Adhesive == true, () => {
                RuleFor(r => r.BaseAdhesiveID).NotEmpty().WithMessage(Resource.Required);

                RuleFor(r => r.TypeAdhesiveID).NotEmpty().WithMessage(Resource.Required);

                RuleFor(r => r.TypeSupportID).NotEmpty().WithMessage(Resource.Required);

                RuleFor(r => r.AdhesiveAreaID).NotEmpty().WithMessage(Resource.Required);
            });

            RuleForEach(c => c.Materials).SetValidator(new MaterialDataMaterialVMValidator());
        }
    }
}