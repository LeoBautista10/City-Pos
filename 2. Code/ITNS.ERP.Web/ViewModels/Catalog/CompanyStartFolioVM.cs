using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CompanyStartFolioVM
    {
        public int? Requisition { get; set; }
        public string PrefixRequisition { get; set; }
        public int? Quotation { get; set; }
        public string PrefixQuotation { get; set; }
        public int? DirectQuotation { get; set; }
        public string PrefixDirectQuotation { get; set; }
        public int? PurchaseOrder { get; set; }
        public string PrefixPurchaseOrder { get; set; }
        public int? Sale { get; set; }
        public string PrefixSale { get; set; }
        public int? PickingList { get; set; }
        public string PrefixPickingList { get; set; }
        public int? Reception { get; set; }
        public string PrefixReception { get; set; }
        public int? Invoice { get; set; }
        public string PrefixInvoice { get; set; }
        public int? Adjust { get; set; }
        public string PrefixAdjust { get; set; }
        public int? BankTran { get; set; }
        public string PrefixBankTran { get; set; }
        public int? TransferWarehouse { get; set; }
        public string PrefixTransferWarehouse { get; set; }
        public int? Planning { get; set; }
        public string PrefixPlanning { get; set; }
        public int? DocumentWarehouse { get; set; }
        public string PrefixDocumentWarehouse { get; set; }
        public int? CreditNote { get; set; }
        public string PrefixCreditNote { get; set; }
        public int? ReturnDocumentWarehouse { get; set; }
        public string PrefixReturnDocumentWarehouse { get; set; }
        public int? FinishedProduct { get; set; }
        public string PrefixFinishedProduct { get; set; }
        public int? ConvertMP { get; set; }
        public string PrefixConvertMP { get; set; }
        public int? Maintenance { get; set; }
        public string PrefixMaintenance { get; set; }
        public int? ReturnCreditNote { get; set; }
        public string PrefixReturnCreditNote { get; set; }
        public int? MassTransfer { get; set; }
        public string PrefixMassTransfer { get; set; }
        public string PrefixINCPO { get; set; }
        public int? Contract { get; set; }
        public string PrefixContract { get; set; }
        public int? HelpDesk { get; set; }
        public string PrefixHelpDesk { get; set; }
        public int? HelpDeskAppoiment { get; set; }
        public string PrefixHelpDeskAppoiment { get; set; }

        public string PrefixInvoiceTraslate { get; set; }
        public int? PettyCashRequests { get; set; }
        public string PrefixPettyCashRequests { get;set; }
        public int? PerDiemFormat { get; set; }
        public string PrefixPerDiemFormat { get; set; }
        public int? Voucher { get; set; }
        public string PrefixVoucher { get; set; }
        public CompanyStartFolioVM() 
        {
            this.Requisition = 1;
            this.PrefixRequisition = "REQ";

            this.Quotation = 1;
            this.PrefixQuotation = "COT";

            this.DirectQuotation = 1;
            this.PrefixDirectQuotation = "DIT";

            this.PurchaseOrder = 1000;
            this.PrefixPurchaseOrder = "OC";

            this.Sale = 1000;
            this.PrefixSale = "OV";

            this.PickingList = 1;
            this.PrefixPickingList = "PIC";

            this.Reception = 1;
            this.PrefixReception = "REC";

            this.Invoice = 1000;
            this.PrefixInvoice = "FAC";

            this.Adjust = 1;
            this.PrefixAdjust = "AJT";

            this.BankTran = 1;
            this.PrefixBankTran = "CON";

            this.TransferWarehouse = 1;
            this.PrefixTransferWarehouse = "TNS";

            this.Planning = 1;
            this.PrefixPlanning = "PLN";

            this.DocumentWarehouse = 1;
            this.PrefixDocumentWarehouse = "VLP";

            this.CreditNote = 1;
            this.PrefixCreditNote = "NOC";

            this.ReturnDocumentWarehouse = 1;
            this.PrefixReturnDocumentWarehouse = "REG";

            this.FinishedProduct = 1;
            this.PrefixFinishedProduct = "PT";

            this.ConvertMP = 1;
            this.PrefixConvertMP = "CMP";

            this.Maintenance = 1;
            this.PrefixMaintenance = "MA";

            this.ReturnCreditNote = 1;
            this.PrefixReturnCreditNote = "RNC";

            this.MassTransfer = 1;
            this.PrefixMassTransfer = "TMA";
             
            this.PrefixINCPO = "INC";

            this.Contract = 1;
            this.PrefixContract = "CON";

            this.HelpDesk = 1;
            this.PrefixHelpDesk = "HPD";

            this.HelpDeskAppoiment = 1;
            this.PrefixHelpDeskAppoiment = "AHD";

            this.PrefixInvoiceTraslate = "FT";

            this.PrefixPettyCashRequests = "CCH";
            this.PettyCashRequests = 1000;

            this.PerDiemFormat = 100;
            this.PrefixPerDiemFormat = "FDV";

            this.Voucher = 1;
            this.PrefixVoucher = "VAL";
        }
        public CompanyStartFolioVM(CompanyStartFolio csf)
        {
            
               
            this.Requisition = csf.Requisition;
            this.PrefixRequisition = csf.PrefixRequisition;
            this.Quotation = csf.Quotation;
            this.PrefixQuotation = csf.PrefixQuotation;
            this.DirectQuotation = csf.DirectQuotation;
            this.PrefixDirectQuotation = csf.PrefixDirectQuotation;
            this.PurchaseOrder = csf.PurchaseOrder;
            this.PrefixPurchaseOrder = csf.PrefixPurchaseOrder;
            this.Sale = csf.Sale;
            this.PrefixSale = csf.PrefixSale;
            this.PickingList = csf.PickingList;
            this.PrefixPickingList = csf.PrefixPickingList;
            this.Reception = csf.Reception;
            this.PrefixReception = csf.PrefixReception;
            this.Invoice = csf.Invoice;
            this.PrefixInvoice = csf.PrefixInvoice;
            this.Adjust = csf.Adjust;
            this.PrefixAdjust = csf.PrefixAdjust;
            this.BankTran = csf.BankTran;
            this.PrefixBankTran = csf.PrefixBankTran;
            this.TransferWarehouse = csf.TransferWarehouse;
            this.PrefixTransferWarehouse = csf.PrefixTransferWarehouse;
            this.Planning = csf.Planning;
            this.PrefixPlanning = csf.PrefixPlanning;
            this.DocumentWarehouse = csf.DocumentWarehouse;
            this.PrefixDocumentWarehouse = csf.PrefixDocumentWarehouse;
            this.CreditNote = csf.CreditNote;
            this.PrefixCreditNote = csf.PrefixCreditNote;
            this.ReturnDocumentWarehouse = csf.ReturnDocumentWarehouse;
            this.PrefixReturnDocumentWarehouse = csf.PrefixReturnDocumentWarehouse;
            this.FinishedProduct = csf.FinishedProduct;
            this.PrefixFinishedProduct = csf.PrefixFinishedProduct;
            this.ConvertMP = csf.ConvertMP;
            this.PrefixConvertMP = csf.PrefixConvertMP;
            this.Maintenance = csf.Maintenance;
            this.PrefixMaintenance = csf.PrefixMaintenance;
            this.ReturnCreditNote = csf.ReturnCreditNote;
            this.PrefixReturnCreditNote = csf.PrefixReturnCreditNote;
            this.MassTransfer = csf.MassTransfer;
            this.PrefixMassTransfer = csf.PrefixMassTransfer;
            this.PrefixINCPO = csf.PrefixINCPO;

            this.Contract = csf.Contract;
            this.PrefixContract = csf.PrefixContract;

            this.HelpDesk = csf.HelpDesk;
            this.PrefixHelpDesk = csf.PrefixHelpDesk;

            this.HelpDeskAppoiment = csf.HelpDeskAppoiment;
            this.PrefixHelpDeskAppoiment = csf.PrefixHelpDeskAppoiment;
            this.PrefixInvoiceTraslate = csf.PrefixInvoiceTraslate;
            this.PrefixPettyCashRequests = csf.PrefixPettyCashRequests;
            this.PettyCashRequests = csf.PettyCashRequests;

            this.PerDiemFormat = csf.PerDiemFormat;
            this.PrefixPerDiemFormat = csf.PrefixPerDiemFormat;

            this.Voucher = csf.Voucher;
            this.PrefixVoucher = csf.PrefixVoucher;
        }

    }
}