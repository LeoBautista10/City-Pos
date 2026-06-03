using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;

namespace ITNS.ERP.Web.Validations.Purchases.PurchaseOrders
{
    public class PurchaseDirectVMValidator : AbstractValidator<PurchaseDirectVM>
    {
        public PurchaseDirectVMValidator()
        {
            RuleFor(r => r.LocationId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.DepartmentId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.GroupId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.WarehouseId).NotEmpty().WithMessage(Resource.Required);

            RuleFor(r => r.ProviderId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PaymentTermsId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CurrencyId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.RequiredDate).NotEmpty().WithMessage(Resource.Required).When(w=> w.ETA_W==false && w.ETD_W==false);

            RuleFor(r => r.ETD_E).NotEmpty().WithMessage(Resource.Required).When(w => w.ETD_W == true);
            RuleFor(r => r.ETD_S).NotEmpty().WithMessage(Resource.Required).When(w => w.ETD_W == true);
            RuleFor(r => r.ETA_E).NotEmpty().WithMessage(Resource.Required).When(w => w.ETA_W == true);
            RuleFor(r => r.ETA_S).NotEmpty().WithMessage(Resource.Required).When(w => w.ETA_W == true); 

            RuleFor(r => r.OpenPurchaseOrder).NotEmpty().WithMessage(Resource.Required);

            When(r => r.TypePurchase == true, () => {
                RuleFor(r => r.IntegratedCost).NotEmpty().WithMessage(Resource.Required);
            });

            When(r => r.TypePurchase == false, () => {//servicio
                RuleFor(r => r.TypeInvoice_Id).NotEmpty().WithMessage(Resource.Required); 
                When(r => r.Retention == true, () =>
                {
                    RuleFor(r => r.TaxesId).NotNull().WithMessage(Resource.Required);
                });

                When(r => r.IsManifiesto && r.POLinkToAnotherPO, () =>
                {
                    RuleFor(r => r.PO_ParentId).NotEmpty().WithMessage(Resource.Required);
                });
            });

            RuleFor(r => r.PaymentTermsId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Observations).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");

            When(r => r.ProviderForeign == true, () =>
            {
                RuleFor(a => a.ImportType).NotEmpty().WithMessage(Resource.Required);
                RuleFor(a => a.CustomAgentId).NotEmpty().WithMessage(Resource.Required);
            });

            When(r => r.OrderReference == true, () =>
            {
                RuleFor(a => a.CustomerId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(a => a.ReferenceId).NotEmpty().WithMessage(Resource.Required);
            });

            RuleFor(r => r.Items).NotNull().WithMessage(string.Format("{0} || {1}", Resource.AddAtLeastOneArticle, Resource.Service));
            RuleForEach(c => c.Items).SetValidator(new PurchaseDirectItemVMValidator());


            RuleFor(r => r.PurchaseOrderExternalId).NotEmpty().WithMessage(Resource.Required).When(w => w.PO_External == true);

            When(r => r.PO_External == true, () => {
                //RuleFor(r => r.PurchaseOrderExternalId).NotEmpty().WithMessage(Resource.Required);

                When(r => r.MultipleLoad == true, () => {
                    RuleFor(r => r.QuantityLoad).NotEmpty().WithMessage(Resource.Required);
                    RuleFor(r => r.QuantityLoad).GreaterThanOrEqualTo(2).WithMessage(Resource.GreaterThanOrEqualTo+" 2");
                    RuleFor(r => r.QuantityLoad).LessThanOrEqualTo(99).WithMessage(Resource.LessThanOrEqualTo+" 99");
                });

                //RuleFor(r => r.IncPO).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.IncPO).Length(8).WithMessage(string.Format("{0} 8", Resource.TheLengthMustBeEqualTo));
                RuleFor(r => r.RegionDestinationId).NotEmpty().WithMessage(Resource.Required);
            });


            RuleFor(a => a.IncotermId).NotEmpty().WithMessage(Resource.Required);

            When(a => a.LogisticCompany==true, () =>
            {
                When(a => a.InEnglish==false, () =>
                {
                    RuleFor(a => a.CityId)
                        .NotEmpty()
                        .WithMessage(Resource.Required);

                    RuleFor(a => a.StateId)
                        .NotEmpty()
                        .WithMessage(Resource.Required);

                    RuleFor(a => a.CountryId)
                        .NotEmpty()
                        .WithMessage(Resource.Required);
                });
            });







        }
    }
}