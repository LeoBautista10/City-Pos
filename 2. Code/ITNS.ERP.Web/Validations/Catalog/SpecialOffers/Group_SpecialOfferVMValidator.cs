using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.SpecialOffers
{
    public class Group_SpecialOfferVMValidator: AbstractValidator<Group_SpecialOfferVM>
    {
        public Group_SpecialOfferVMValidator()
        {
            RuleFor(r => r.Code).NotEmpty().WithMessage(Resource.CodeRequired)
                                .MaximumLength( 10).WithMessage(Resource.MaxStringLength + "10");


            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.NameRequired)
                                .MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(a => a.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");

            RuleFor(r => r.IsItAGiftGroup).NotNull().WithMessage(Resource.CodeRequired);
            RuleFor(a => a.Items).NotNull().WithMessage(Resource.AddAtLeastOneArticle);

            When(a => a.Items != null, () =>
            {
                RuleFor(a => a.Items).Must(a => a.Count()> 0).WithMessage(Resource.RequisitionError2);
                
            });
                                 
            

        }
    }
}