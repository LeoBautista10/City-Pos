using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNS.ERP.Web.ViewModels.Invoice.InvoiceTaxDirect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Sales.InvoiceTaxDirect
{
    public class InvoiceTaxDirectVMValidator:AbstractValidator<InvoiceTaxDirectVM>
    {
        public InvoiceTaxDirectVMValidator()
        {
            RuleFor(r => r.TypeSaleId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.ValueTaxesId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.CustomerId).NotNull().WithMessage(Resource.Required);
           
            RuleFor(r => r.CurrencyId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_PaymentTermsId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_SAT_WayToPayId).NotNull().WithMessage(Resource.Required);
            RuleFor(r => r.Cat_SAT_PaymentMethodId).NotNull().WithMessage(Resource.Required);
     

            ////When(r => r.TypeSaleId == -5, () => { //POS
            ////    RuleFor(r => r.Whs_WarehouseId).NotNull().WithMessage(Resource.Required);
            ////});

            When(r => r.TypeSaleId == 1, () => { //Venta Mayoreo
                RuleFor(r => r.ShiptoId).GreaterThan(0).WithMessage(Resource.GreaterThan + " 0");
                RuleFor(r => r.Lst_Items).NotNull().WithMessage(Resource.Required);
                When(r => r.Lst_Items != null, () =>
                {
                    RuleFor(r => r.Lst_Items).Must(InvoiceOne).WithMessage(Resource.YouMustBillAtLeastPnePicking);
                });
            });

            RuleFor(r => r.PurchaseOrder).MaximumLength(300).WithMessage(Resource.MaxStringLength + " 300");
            RuleFor(r => r.Comments).MaximumLength(300).WithMessage(Resource.MaxStringLength + "300");
        }
        private bool InvoiceOne(IEnumerable<InvoicePOSVM> Items)
        {
            return Items.Any(a => a.ToInvoice);
        }


    }
}