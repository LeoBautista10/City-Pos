using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog.PriceLists;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Catalog.PriceLists
{
    public class PriceListVMValidator: AbstractValidator<PriceListVM>
    {
        public PriceListVMValidator()
        {
            //RuleFor(r => r.Folio).NotEmpty().WithMessage(Resource.CodeRequired)
            //                    .MaximumLength(10).WithMessage(Resource.MaxStringLength + "10");

            RuleFor(r => r.Name).NotEmpty().WithMessage(Resource.CodeRequired)
                     .MaximumLength(120).WithMessage(Resource.MaxStringLength + "120");

            RuleFor(r => r.Description).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");

            RuleFor(r => r.DateStart).NotNull().WithMessage(Resource.CodeRequired);
            RuleFor(r => r.DateEnd).NotNull().WithMessage(Resource.CodeRequired);
            RuleFor(r => r.DateStart).LessThan(r => r.DateEnd).WithMessage(string.Format("{0} {1}", Resource.LessThan, Resource.DateEnd));
            RuleFor(r => r.Active).NotNull().WithMessage(Resource.CodeRequired);

            When(r => r.Action != "Create", () => {
                RuleFor(r => r.PriceListItems).NotNull().WithMessage(Resource.Required);
                RuleForEach(r => r.PriceListItems).SetValidator(new PriceListItemsVMValidator());
            });
            
                                           
            

        }
    }
}