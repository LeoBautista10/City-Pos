using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Sales.POS.PayJoyBalance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Sales.POS
{
    public class PayJoyBalanceVMValidator: AbstractValidator<PayJoyBalanceVM>
    {
        public PayJoyBalanceVMValidator()
        {
         
            When(a => a.Action == "Create", () => {
                RuleFor(r => r.TrasanccionDate).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.FileUpload).NotNull().WithMessage(Resource.Required);
            });

            //When(a => a.Action.Equals("ToInvoicePayJoyBalance"), () =>
            //{
            //    //RuleFor(r => r.Items).NotNull().WithMessage(Resource.Required);
            //    RuleFor(r => r.BranchOfficeId).NotNull().WithMessage(Resource.Required);
            //});

            When(a => a.Action == "ToInvoicePayJoyBalance", () =>
            {
                RuleFor(r => r.BranchOfficeId).NotNull().WithMessage(Resource.Required);
            });
           
        }
    }
}