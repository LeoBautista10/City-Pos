using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class CompanyStartFolio : CommonTableTracking
    {
        public CompanyStartFolio()
        {
        }

        public int Cat_CompanyId_FK { get; set; }
        public int Requisition { get; set; }
        public string PrefixRequisition { get; set; }
        public int Quotation { get; set; }
        public string PrefixQuotation { get; set; }
        public int DirectQuotation { get; set; }
        public string PrefixDirectQuotation { get; set; }
        public int PurchaseOrder { get; set; }
        public string PrefixPurchaseOrder { get; set; }
        public int Sale { get; set; }
        public string PrefixSale { get; set; }
        public int PickingList { get; set; }
        public string PrefixPickingList { get; set; }
        public int Reception { get; set; }
        public string PrefixReception { get; set; }
        public int Invoice { get; set;}
        public string PrefixInvoice { get; set; }
        public int Adjust { get; set; }
        public string PrefixAdjust { get; set; }
        public int BankTran { get; set; }
        public string PrefixBankTran { get; set; }
        public int TransferWarehouse { get; set; }
        public string PrefixTransferWarehouse { get; set; }
        public int Planning { get; set; }
        public string PrefixPlanning { get; set; }
        public int DocumentWarehouse { get; set; }
        public string PrefixDocumentWarehouse { get; set; }
        public int CreditNote { get; set; }
        public string PrefixCreditNote { get; set; }
        public int ReturnDocumentWarehouse { get; set; }
        public string PrefixReturnDocumentWarehouse { get; set; }
        public int FinishedProduct { get; set; }
        public string PrefixFinishedProduct { get; set; }
        public int ConvertMP { get; set; }
        public string PrefixConvertMP { get; set; }
        public int Maintenance { get; set; }
        public string PrefixMaintenance { get; set; }
        public int ReturnCreditNote { get; set; }
        public string PrefixReturnCreditNote { get; set; }
        public int MassTransfer { get; set; }
        public string PrefixMassTransfer { get; set; }
        public string PrefixINCPO { get; set; }
        public int? Contract { get; set; }
        public string PrefixContract { get; set; }
        public int? HelpDesk { get; set; }
        public string PrefixHelpDesk { get; set; }
        public int? HelpDeskAppoiment { get; set; }
        public string PrefixHelpDeskAppoiment { get; set; }
        public string PrefixInvoiceTraslate { get; set; }
        public int PettyCashRequests { get; set; }
        public string PrefixPettyCashRequests { get; set; }
        public int? PerDiemFormat { get; set; }
        public string PrefixPerDiemFormat { get; set; }
        public int? Voucher { get; set; }
        public string PrefixVoucher { get; set; }
        public virtual Company Company { get; set; }
    }
}
