using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Sales
{
    public class SaleVMValidator: AbstractValidator<SaleVM>
    {
        public SaleVMValidator()
        {
            RuleFor(r => r.WHS_WarehouseId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PurchaseOrder).Length(0, 120).WithMessage(Resource.MaxStringLength + "120");
            RuleFor(r => r.CurrencyId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CustomerId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.IncotermId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PaymentTermId).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.CommitmentDate).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.Observations).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");
            RuleFor(r => r.ObservationsForCustomer).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");
            RuleFor(r => r.CommentsAuthorization).Length(0, 300).WithMessage(Resource.MaxStringLength + "300");
            RuleFor(r => r.PursherOrderId).NotEmpty().When(w=> w.OrderReference==true).WithMessage(Resource.Required);

            RuleFor(r => r.SaleItemVM).NotNull().WithMessage(Resource.AddAtLeastOneArticle);

            When(r => r.SaleReference == true, () => {
                RuleFor(r => r.SaleReferenceId).NotEmpty().WithMessage(Resource.Required);
            });
     
            When(r => r.TypeSaleId == Model.System.enums.Sales.EnumTypeSales.PedidoArticulo, () => {//Sale, articles with price default
                RuleForEach(c => c.SaleItemVM).SetValidator(new SaleItemsVMValidator());

                When(r => r.CounterSale == true, () => {
                    RuleFor(r => r.SellerId).NotEmpty().WithMessage(Resource.Required);
                });
            });


            When(r => r.TypeSaleId == Model.System.enums.Sales.EnumTypeSales.NotaSalida, () => {//Exit order
                    RuleForEach(c => c.SaleItemVM).SetValidator(new ExitNoteItemsValidator());
            });


            When(r => r.FromSellerCenter == false, () => {

                RuleFor(a => a.CustomerShipToId).NotEmpty().WithMessage(String.Format("Shipto {0}", Resource.Required));
            });

            When(r => r.FromSellerCenter, () => {//sale from seller center
                RuleFor(a=>a.CustomerShipToVM).SetValidator(new CustomerShipToVMValidator());
                RuleFor(a => a.Sale_InvoiceToVM).SetValidator(new Sale_InvoiceToVMValidator());
            });




        }
    }
}