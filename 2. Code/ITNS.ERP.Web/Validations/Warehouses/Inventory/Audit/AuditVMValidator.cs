using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Warehouses.Inventory.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Warehouses.Inventory.Audit
{
    public class AuditVMValidator: AbstractValidator<AuditVM>
    {
        public AuditVMValidator()
        {
            RuleFor(r => r.Items).NotNull().WithMessage(Resource.YouMustAddOneArticle);
            RuleFor(r => r.Items).NotNull().WithMessage(Resource.YouMustAddOneArticle);

        }
    }
    public class AuditItemsVMValidator : AbstractValidator<AuditItemsVM>
    {
        public AuditItemsVMValidator()
        {
            RuleFor(r => r.QuantityRead).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.QuantityRead).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
        }
    }
}