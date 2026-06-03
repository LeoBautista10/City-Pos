using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.SpecialOffers
{
    public class SpecialOfferVMValidator: AbstractValidator<SpecialOfferVM>
    {
        public SpecialOfferVMValidator()
        {
         
            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.NameRequired)
                                .MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(a => a.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");

            RuleFor(r => r.DateStart).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.DateEnd).NotNull().WithMessage(Resource.Required);
            RuleFor(a => a.DateEnd).GreaterThan(a => a.DateStart).WithMessage(string.Format("{0} {1}", Resource.GreaterThan, Resource.DateStart));
            RuleFor(a => a.Items).NotNull().WithMessage(Resource.AddAtLeastOneSpecialOffer);

            When(a => a.Items != null, () =>
            {
                RuleFor(a => a.Items).Must(a => a.Count() > 0).WithMessage(Resource.AddAtLeastOneSpecialOffer);
                RuleForEach(a => a.Items).SetValidator(new SpecialOfferItemsVMValidator());
            });

            RuleFor(r => r.Days).NotNull().WithMessage(Resource.Required);

            When(a => a.Days != null, () => {
            RuleFor(a => a.Days).Must(a => a.Any(b => b.Enable == true) == true).WithMessage(Resource.SelectAnOption);
            });
            
        }

        public class SpecialOfferItemsVMValidator : AbstractValidator<SpecialOfferItemsVM>
        {
            public SpecialOfferItemsVMValidator()
            {
                RuleFor(r => r.Cat_GroupSpecialOfferId).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.SpecialOffer_Quantity).NotNull().WithMessage(Resource.Required)
                                                     .GreaterThan(0).WithMessage(Resource.QuantityGreatherThanZero);

                RuleFor(a => a.SpecialOfferItemGifts).NotNull().WithMessage(Resource.Required);
                RuleForEach(a => a.SpecialOfferItemGifts).SetValidator(new SpecialOfferItemsGiftVMValidator());
            }

        }

        public class SpecialOfferItemsGiftVMValidator:AbstractValidator<SpecialOfferItemGiftsVM>
        {

            public SpecialOfferItemsGiftVMValidator()
            {
                RuleFor(r => r.Cat_GroupGiftId).NotNull().WithMessage(Resource.Required);
                RuleFor(r => r.Gift_Quantity).NotNull().WithMessage(Resource.Required)
                                                     .GreaterThan(0).WithMessage(Resource.QuantityGreatherThanZero);

                
            }
        }
    }
}