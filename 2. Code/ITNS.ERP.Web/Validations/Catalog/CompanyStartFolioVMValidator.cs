using FluentValidation;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;

namespace ITNS.ERP.Web.Validations.Catalog
{
    public class CompanyStartFolioVMValidator : AbstractValidator<CompanyStartFolioVM>
    {
        public CompanyStartFolioVMValidator()
        {
            RuleFor(r => r.Requisition).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixRequisition).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixRequisition).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.Quotation).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixQuotation).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixQuotation).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.DirectQuotation).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixDirectQuotation).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixDirectQuotation).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.PurchaseOrder).NotEmpty().WithMessage(Resource.Required);

            

            RuleFor(r => r.PrefixPurchaseOrder).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixPurchaseOrder).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.Sale).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixSale).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixSale).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.PickingList).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixPickingList).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixPickingList).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.Reception).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixReception).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixReception).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.Invoice).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixInvoice).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixInvoice).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.Adjust).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixAdjust).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixAdjust).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.BankTran).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixBankTran).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixBankTran).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.TransferWarehouse).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixTransferWarehouse).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixTransferWarehouse).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.Planning).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixPlanning).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixPlanning).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.CreditNote).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixCreditNote).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixCreditNote).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.DocumentWarehouse).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixDocumentWarehouse).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixDocumentWarehouse).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.ReturnDocumentWarehouse).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixReturnDocumentWarehouse).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixReturnDocumentWarehouse).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.FinishedProduct).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixFinishedProduct).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixFinishedProduct).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.ConvertMP).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixConvertMP).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixConvertMP).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.Maintenance).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixMaintenance).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixMaintenance).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.ReturnCreditNote).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixReturnCreditNote).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixReturnCreditNote).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.MassTransfer).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixMassTransfer).NotEmpty().WithMessage(Resource.Required);
            RuleFor(r => r.PrefixMassTransfer).Length(0, 3).WithMessage(Resource.MaxStringLength + "3");

            RuleFor(r => r.PrefixINCPO).MaximumLength(3).WithMessage(Resource.MaxStringLength + " 3");
        }
    }
}