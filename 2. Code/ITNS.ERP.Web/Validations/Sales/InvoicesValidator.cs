using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Invoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Sales
{
    public class InvoicesValidator : AbstractValidator<InvoiceVM>
    {
        public InvoicesValidator()
        {
            RuleFor(r => r.CustomerId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_CurrencyId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_SAT_WayToPayId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_PaymentTermsId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_SAT_PaymentMethodId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Observations).MaximumLength( 300).WithMessage(Resource.MaxStringLength + " 300");
            RuleFor(r => r.Reference).MaximumLength(200).WithMessage(Resource.MaxStringLength + " 200");

            //RuleFor(r => r.PurchaseOrder).NotEmpty().WithMessage(Resource.Required);



            RuleFor(r => r.TypeSale).NotNull().WithMessage(Resource.Required);
            //When(r => r.TypeSale == 5, () => { //Ventas POS
            //    RuleFor(r => r.WarehouseId).NotEmpty().WithMessage(Resource.Required);
            //    RuleFor(r => r.DateStart).NotEmpty().WithMessage(Resource.Required);
            //    RuleFor(r => r.DateEnd).NotEmpty().WithMessage(Resource.Required);
            //    RuleFor(r => r.Lst_PosItems).NotNull().WithMessage(Resource.Required);

            //    RuleFor(r => r.ImpuestoTrasladadoId).NotNull().WithMessage(Resource.Required);
            //});

            //When(r => r.TypeSale != 5, () => {
                RuleFor(r => r.ShipTo).NotEmpty().WithMessage(Resource.Required);
                RuleFor(r => r.Lst_items).NotNull().WithMessage(Resource.YouMustBillAtLeastPnePicking);
            //});

            When(m => m.TypeSale == 2 || m.TypeSale==4, () => {
                RuleFor(r => r.Retention).NotNull().WithMessage(Resource.Required);
                When(m => m.Retention == true, () => {
                    RuleFor(r => r.ValueTaxesId).NotEmpty().WithMessage(Resource.Required);
                });

                RuleFor(r => r.Discount).NotNull().WithMessage(Resource.Required);
                When(m => m.Discount == true, () => {
                    RuleFor(r => r.DiscountRate).NotEmpty().WithMessage(Resource.Required);
                });

            });

            When(r => r.OrderReference, () =>
            {
                RuleFor(r => r.ReferenceId).NotEmpty().WithMessage(Resource.Required);
            });

            RuleFor(r => r.AddCfDI_Transfer).NotNull().WithMessage(Resource.Required);

            When(r => r.AddCfDI_Transfer == true, () => {
                RuleFor(r => r.WithCartaPorte).NotNull().WithMessage(Resource.Required);

                When(r => r.WithCartaPorte == true, () => {

                    RuleFor(r => r.InvoiceTransferInformationVM).NotNull().WithMessage(Resource.Required2);
                    RuleFor(c => c.InvoiceTransferInformationVM).SetValidator(new InvoiceTransferInformationVMValidator(true,false));
                });
            });


            When(r => r.AddCfDI_Transfer == false, () => {
                RuleFor(r => r.WithCartaPorte).NotNull().WithMessage(Resource.Required);

                When(r => r.WithCartaPorte == true, () => {

                    RuleFor(r => r.InvoiceTransferInformationVM).NotNull().WithMessage(Resource.Required2);
                    RuleFor(c => c.InvoiceTransferInformationVM).SetValidator(new InvoiceTransferInformationVMValidator(true,true));
                });
            });

            When(r => r.AddInvoicesToLink == true, () =>
            {
                RuleFor(r => r.Lst_InvoicesRelated).NotNull().WithMessage(Resource.Required2);
                RuleForEach(c => c.Lst_InvoicesRelated).SetValidator(new InvoicesRelatedVMValidator());
            });
        }
    }
}