using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Invoice.Traslate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Sales
{
    public class InvoiceTraslateVMValidator: AbstractValidator<InvoiceTraslateVM>
    {
        public InvoiceTraslateVMValidator()
        {

            RuleFor(r => r.FromInvoice).NotNull().WithMessage(Resource.Required);
            When(r => r.FromInvoice == true, () => {
                RuleFor(r => r.CustomerId).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.InvoiceId).NotNull().WithMessage(Resource.Required);
            });

            ////When(r => r.FromInvoice == false, () => {
            ////    When(r => r.WithCartaPorte == false, () => {
            ////        RuleFor(r => r.WithCartaPorte).NotEqual(false).WithMessage(Resource.Required);
            ////    });
            ////});

            RuleFor(r => r.WithCartaPorte).NotNull().WithMessage(Resource.Required);


            RuleFor(r => r.InvoiceTransferInformationVM).NotNull().WithMessage(Resource.Required2);

            When(r => r.WithCartaPorte == true, () => {    
                RuleFor(c => c.InvoiceTransferInformationVM).SetValidator(new InvoiceTransferInformationVMValidator(true));
            });

            When(r => r.WithCartaPorte == false, () => {
                RuleFor(c => c.InvoiceTransferInformationVM).SetValidator(new InvoiceTransferInformationVMValidator(false));
            });
        }
    }
}