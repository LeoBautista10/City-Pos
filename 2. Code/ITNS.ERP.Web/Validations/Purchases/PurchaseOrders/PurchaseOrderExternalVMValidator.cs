using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Validations.Purchases.PurchaseOrders
{
    public class PurchaseOrderExternalVMValidator : AbstractValidator<PurchaseOrderExternalVM>
    {
        public PurchaseOrderExternalVMValidator() 
        {
            RuleFor(a => a.FolioOriginal).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(a => a.ContractDate).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(a => a.BookingsTrafficDepartment).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(a => a.PurchasescPrintSymb).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(a => a.PurchaseIncotermCode).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(a => a.DealCardLine).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(a => a.CasesLoaded).NotNull().WithMessage(Resource.Required);
            //RuleFor(a => a.NetWeightLoaded).NotNull().WithMessage(Resource.Required);
            //RuleFor(a => a.NetWeightLoadedUnit).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(a => a.PurchasePrice).NotNull().WithMessage(Resource.Required);
            //RuleFor(a => a.PurchasePriceUnit).NotEmpty().WithMessage(Resource.Required);
            //RuleFor(a => a.PurchaseQuantity).NotNull().WithMessage(Resource.Required);
            //RuleFor(a => a.PurchaseQuantityUnit).NotEmpty().WithMessage(Resource.Required);

        }
    }
}