using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Purchases.PurchaseOrders;
using ITNS.ERP.Web.ViewModels.Purchases.Requisitions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders
{
    public class PurchaseOrderVM : IValidatableObject
    {
        public int Id { get; set; }
        public int? CompanyId { get; set; } 
        public int Folio { get; set; }
        public string PrefixFolio { get; set; }
        public DateTime Date { get; set; }
        public DateTime RequiredDate { get; set; }
        public int StatusId { get; set; }
        public int ProviderId { get; set; }
        public string Provider { get; set; }
        public int CurrencyId { get; set; }
        public string Currency { get; set; }
        public int? PaymentTermsId { get; set; }
        public string PaymentTerms { get; set; }
        public int? WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public string Group { get; set; }
        public bool? OpenPurchaseOrder { get; set; }
        public bool Foreign { get; set; }
        public int? CustomAgentId { get; set; }
        public bool? ImportType { get; set; }
        public bool? IntegratedCost { get; set; }
        public int IVA { get; set; }
        public decimal TotalIVA { get; set; }
        public decimal Subtotal { get; set; }
        public decimal SubtotalMXN { get; set; }
        public decimal Total { get; set; }
        public bool? Authorize { get; set; }
        public string Authorized_Comments { get; set; }
        public bool CanAuthorize { get; set; }
        public bool CanCancel { get; set; }
        public bool CanClose { get; set; }
        public string OrderReference { get; set; }
        public int? OrderReferenceId { get; set; }
        public string FoliosRequisitions { get; set; }
        public int QuotationId { get; set; }
        public string FolioQuotation { get; set; }
        public bool? DirectQuotation { get; set; }
        public bool EditAfter { get; set; }
        public List<PurchaseOrderItemVM> Item { get; set; }
        public List<PurchaseOrderAuthorizationVM> Authorization { get; set; }
        public List<PurchaseOrderFilesVM> Files { get; set; }
        public List<string> ObservationsFiles { get; set; }
        public decimal? RetentionAmount { get; set; }
        public bool Retention { get; set; }
        public string RetentionRate { get; set; }
        public int? TaxeId { get; set; }
        public bool ZeroRate { get; set; }
        public int? PO_ParentId_FK { get; set; }
        public string PO_ParentFolio { get; set; }
        public int? IncotermId { get; set; }
        public string IncotermName { get; set; }
        public bool? FullReceived { get; set; }
        public int? RequisitionId { get; set; }
        public List<RequisitionItemVM> lst_RequisitionItemVM { get; set; }
        public string Observation { get; set; }
        public bool? DirectPurchase { get; set; }

        public string InvoiceFolio { get; set; }
        public string InvoiceStatus { get; set; }
        public DateTime? DateInvoice { get; set; }
        public DateTime? DatePaid { get; set; }
        public string CreatedBy { get; set; }
        public string IncPO { get; set; }
        public decimal Exchangerate { get; set; }
        public List<int> Folios_Multiloads { get; set; }
        public int? FolioParent { get; set; }
        public List<string> Lst_InvoicesAdvance { get; set; }
        public List<SelectListItem> Lst_BKAdvance { get; set; }
        #region Logistic
        public bool ETD_W { get; set; }
        public DateTime? ETD_S { get; set; }
        public DateTime? ETD_E { get; set; }
        public bool ETA_W { get; set; }
        public DateTime? ETA_S { get; set; }
        public DateTime? ETA_E { get; set; }
        #endregion

        public string CodeWarehouse { get; set; }
        public string Division { get; set; }
        public string Zona { get; set; }
        public string Plaza { get; set; }
        public string State { get; set; }
        public string City { get; set; }

        public bool Warning { get; set; }
        public bool IsThisPurchaseOnConsignment { get; set; }
        public Dictionary<int, string> Receptions { get; set; }
        public string ProviderReciveFromFullAddress { get; set; }
      

        public PurchaseOrderVM(PurchaseOrder po, CompanyAuthorizationRange AuthorizationRange, int UserId)
        {

            this.Id = po.Id;
            this.Folio = po.Folio;
            this.PrefixFolio = string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.Folio);


            this.Date = po.Created_Date;
            this.RequiredDate = po.RequiredDate;
            this.StatusId = po.Sys_PurchaseStatusId_FK;
            this.ProviderId = po.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.CurrencyId = po.Quotation.Cat_CurrencyId_FK;
            this.Currency = string.Format("{0}", po.Quotation.Currency.Code);
            this.PaymentTermsId = po.Cat_PaymentTermId_FK;
            this.PaymentTerms = string.Format("{0} | {1}", po.PaymentTerms.Code, po.PaymentTerms.Name);
            this.Group = string.Format("{0} | {1}", po.Quotation.Group.Code, po.Quotation.Group.Name);
            this.EditAfter = po.Reception.Any();
            this.IVA = Convert.ToInt32(po.IVA);
            this.TotalIVA = po.TotalIVA;
            Subtotal = (po.RetentionAmount == null ? po.Total : po.RetentionAmount.Value + po.Total);
            this.Subtotal -= TotalIVA;
            this.SubtotalMXN = this.Subtotal * po.ExchangeRate;
            this.Exchangerate = po.ExchangeRate;
            this.Total = po.Total;
            this.OpenPurchaseOrder = po.OpenPurchaseOrder;
            this.DirectPurchase = po.DirectPurchase;

            this.Foreign = po.Provider.Foreign;
            this.ImportType = po.ImportType;
            this.IntegratedCost = po.IntegratedCost;
            if (po.IntegratedCost == null)
            {
                if (po.Provider.Foreign)
                    this.IntegratedCost = true;
                else
                    this.IntegratedCost = false;
            }

            if (po.Quotation.RequisitionItem != null)
            {
                var Sales = po.Quotation.RequisitionItem
                    .Where(a => a.Requisition.OrderReference && a.Requisition.SA_SaleId_FK != null)
                    .GroupBy(a => new { a.Requisition.Sale.Folio, a.Requisition.Sale.Company.CompanyStartFolio.PrefixSale });

                foreach (var item in Sales)
                {
                    if (po.Sys_PurchaseStatusId_FK != 26)
                    {
                        this.OrderReference += string.Format("{0}{1}, ", item.Key.PrefixSale, item.Key.Folio);
                        this.OrderReferenceId = item.FirstOrDefault().Requisition.SA_SaleId_FK;
                    }
                }

                var Reqs = po.Quotation.RequisitionItem
                        .GroupBy(a => new { a.Requisition.Folio, a.Requisition.Company.CompanyStartFolio.PrefixRequisition });

                var ReqsIds = po.Quotation.RequisitionItem;
                foreach (var item in ReqsIds)
                    this.RequisitionId = item.Req_RequisitionId_FK;

                List<RequisitionItemVM> lst_req = new List<RequisitionItemVM>();
                foreach (var item in ReqsIds)
                    lst_req.Add(new RequisitionItemVM() { RequisitionId = item.Req_RequisitionId_FK, Code = string.Format("{0}{1} ", item.Requisition.Company.CompanyStartFolio.PrefixRequisition, item.Requisition.Folio) });

                this.lst_RequisitionItemVM = lst_req;

            }

            if (po.Sale != null)
            {
                if (po.Sale.Count != 0)
                {
                    if (po.Sys_PurchaseStatusId_FK != 26)
                    {
                        this.OrderReference = "";
                        this.OrderReferenceId = null;
                        foreach (var item in po.Sale)
                        {
                            this.OrderReference += string.Format("{0}{1}, ", po.Company.CompanyStartFolio.PrefixSale, item.Folio);
                            this.OrderReferenceId = item.Id;
                        }
                    }
                    else
                    {
                        this.OrderReference = "";
                        this.OrderReferenceId = null;
                    }
                }
            }

            this.QuotationId = po.Qtn_QuotationId_FK;
            this.DirectQuotation = po.Quotation.Direct;
            switch (po.Quotation.Direct)
            {
                case true:
                    this.FolioQuotation = string.Format("{0}{1}", po.Quotation.Company.CompanyStartFolio.PrefixDirectQuotation, po.Quotation.Folio);
                    break;
                case false:
                    this.FolioQuotation = string.Format("{0}{1}", po.Quotation.Company.CompanyStartFolio.PrefixQuotation, po.Quotation.Folio);
                    break;
            }

            if (po.WHS_WarehouseId_FK != null)
            {
                this.WarehouseId = po.WHS_WarehouseId_FK;
                this.Warehouse = string.Format("{0} | {1}", po.Warehouse.Code, po.Warehouse.Name);


                this.CodeWarehouse = po.Warehouse.Code;
                this.Division = po.Warehouse.Division?.Name;
                this.Zona = po.Warehouse.Zone?.Name;
                this.Plaza = po.Warehouse.Plaza?.Name;
                this.State = po.Warehouse.City?.State?.Name;
                this.City = po.Warehouse.City?.Name;

            }

            if (po.Cat_Prodvider_CBId_FK != null)
                this.CustomAgentId = po.Cat_Prodvider_CBId_FK;


            this.CanCancel = false;
            if (po.Sys_PurchaseStatusId_FK == 24 && po.Reception.All(a => a.Cancel))
                this.CanCancel = true;

            this.CanClose = false;
            if (po.Sys_PurchaseStatusId_FK == 24 && po.Received == false && po.Reception.Any())
                this.CanClose = true;


            this.CanAuthorize = false;
            if (po.Sys_PurchaseStatusId_FK > 20 && po.Sys_PurchaseStatusId_FK < 24)
            {
                switch (po.Sys_PurchaseStatusId_FK)
                {
                    case 21:
                        if (AuthorizationRange.Admin_UserId1_FK == UserId)
                            this.CanAuthorize = true;
                        break;
                    case 22:
                        if (AuthorizationRange.Admin_UserId2_FK == UserId)
                            this.CanAuthorize = true;
                        break;
                    case 23:
                        if (AuthorizationRange.Admin_UserId3_FK == UserId)
                            this.CanAuthorize = true;
                        break;
                }
            }


            List<PurchaseOrderItemVM> Item = new List<PurchaseOrderItemVM>();
            if (po.PurchaseOrderItem != null)
                foreach (var item in po.PurchaseOrderItem)
                    Item.Add(new PurchaseOrderItemVM(item));
            this.Item = Item;

            List<PurchaseOrderAuthorizationVM> Authorization = new List<PurchaseOrderAuthorizationVM>();
            if (po.PurchaseOrderHistorical != null)
                foreach (var item in po.PurchaseOrderHistorical)
                    Authorization.Add(new PurchaseOrderAuthorizationVM(item));
            this.Authorization = Authorization;

            List<PurchaseOrderFilesVM> item_file = new List<PurchaseOrderFilesVM>();
            if (po.PurchaseOrderFile != null)
                foreach (var item in po.PurchaseOrderFile)
                    item_file.Add(new PurchaseOrderFilesVM(item));
            this.Files = item_file;

            this.Retention = po.Retention;
            this.RetentionAmount = po.RetentionAmount;
            this.TaxeId = po.Cat_ValueTaxesId_FK;
            this.RetentionRate = po.RetentionRate == null ? "0" : po.RetentionRate.Value.ToString("0.##");

            this.ZeroRate = po.IVA == 0 && !this.Foreign;
            this.PO_ParentId_FK = po.PO_ParentId_FK;
            this.PO_ParentFolio = po.PO_Parent != null ? string.Format("{0}{1}", po.PO_Parent.Company.CompanyStartFolio.PrefixPurchaseOrder, po.PO_Parent.Folio) : "";
            this.IncotermId = po.Cat_IncotermId_FK;
            this.IncotermName = po.Cat_IncotermId_FK != null ? string.Format("{0} | {1}", po.Incoterm.Code, po.Incoterm.Name) : "";
            this.FullReceived = po.Received;
            if (po.Quotation != null && po.Quotation.RequisitionItem.Any())
                this.Observation = po.Quotation.RequisitionItem.FirstOrDefault().Requisition.Observations;

            if (po.Provider.Indirect)
            { }
            else
            {
                if (po.PPInvoiceOC.Where(w => w.PPInvoice.Complement == false && w.PPInvoice.PP_InvoiceStatusID_FK != 9 && w.PPInvoice.Advance == false).Count() > 0)
                {
                    foreach (var pp in po.PPInvoiceOC.Where(w => w.PPInvoice.Complement == false && w.PPInvoice.PP_InvoiceStatusID_FK != 9 && w.PPInvoice.Advance == false && w.PPInvoice.CreditNote == false)
                        .Select(s => s.PPInvoice))
                    {
                        this.InvoiceFolio = pp.InvoiceFolio;
                        this.InvoiceStatus = pp.PPInvoiceStatus.Name;
                        this.DateInvoice = pp.InvoiceDate;
                        if (pp.PrograminDate != null)
                            this.DatePaid = pp.PrograminDate;
                        if (pp.PPTransactionInvoice.Count > 0)
                            this.DatePaid = pp.PPTransactionInvoice.Max(s => s.BankTransaction.Date_Bank);
                        this.CanCancel = false;
                    }
                }
            }

            if (po.PurchaseOrderItem.Any(a => a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == 5 || b.Sys_TypeProductId_FK == 4)))
            {
                foreach (var pp in po.PPInvoiceOC.Where(w => (w.PPInvoice.PP_InvoiceStatusID_FK != 9 || (w.PPInvoice.PP_InvoiceStatusID_FK != 2 && w.PPInvoice.FromPortalP)) && w.PPInvoice.Complement && !w.PPInvoice.Advance && !w.PPInvoice.CreditNote)
                      .Select(s => s.PPInvoice))
                {
                    this.InvoiceFolio = pp.InvoiceFolio;
                    this.InvoiceStatus = pp.PPInvoiceStatus.Name;
                    this.DateInvoice = pp.InvoiceDate;
                    if (pp.PrograminDate != null)
                        this.DatePaid = pp.PrograminDate;
                    if (pp.PPTransactionInvoice.Count > 0)
                        this.DatePaid = pp.PPTransactionInvoice.Max(s => s.BankTransaction.Date_Bank);

                    this.CanCancel = false;
                }

            }

            if (po.PPInvoiceOC.Any(w => w.PPInvoice.PP_InvoiceStatusID_FK == 5 && w.PPInvoice.Advance == true))
            {
                this.CanCancel = false;
                List<string> PP_invoices = new List<string>();
                foreach (var ppInvoices in po.PPInvoiceOC.Where(w => w.PPInvoice.PP_InvoiceStatusID_FK == 5 && w.PPInvoice.Advance == true))
                    PP_invoices.Add(string.Format("Id: {0} | Folio: {1} | Date: {2}", ppInvoices.PPInvoice.Id, ppInvoices.PPInvoice.InvoiceFolio, ppInvoices.PPInvoice.Created_Date));


                this.Lst_InvoicesAdvance = PP_invoices;

            }
            Lst_BKAdvance = new List<SelectListItem>();
            foreach (var bk in po.BankTransaction)
            {
                SelectListItem item = new SelectListItem
                {
                    Value = bk.Id + "",
                    Text = string.Format("{0}{1} - {2}  ", bk.Bank.Company.CompanyStartFolio.PrefixBankTran,
                    bk.Folio.ToString("0000"), bk.Date_Bank.Value.ToShortDateString())
                };
                Lst_BKAdvance.Add(item);
            }



            //this.IncPO = string.Format("{0}{1}", po.PurchaseOrderExternal_INC?.Company.CompanyStartFolio.PrefixINCPO, po.PurchaseOrderExternal_INC?.Folio);
            this.IncPO = string.Format("{0}{1}", po.PurchaseOrderExternal_INC?.Company.CompanyStartFolio.PrefixINCPO, po.IncPO);
            this.CreatedBy = po.User.FullName;

            #region Logistic
            this.ETD_W = po.ETD_W;
            this.ETD_S = po.ETD_S;
            this.ETD_E = po.ETD_E;

            this.ETA_W = po.ETA_W;
            this.ETA_S = po.ETA_S;
            this.ETA_E = po.ETA_E;
            #endregion


            this.Warning = false;

            if (po.RequiredDate <= DateTime.Now && (po.Received == null || po.Received == false))
            {
                this.Warning = true;
            }



            this.IsThisPurchaseOnConsignment = po.IsThisPurchaseOnConsignment;

            if (po.Reception.Count > 0)
            {
                string RePrefix = po.Company.CompanyStartFolio.PrefixReception;
                this.Receptions = new Dictionary<int, string>();
                po.Reception.ToList()
                            .ForEach(a => Receptions.Add(a.Id, string.Format("{0}{1}", RePrefix, a.Folio)));
            }


            if (po.IsManifiesto && po.PurchaseOrderItem.Any(a => a.ReceptionItem.Count > 0))
            {
                this.Subtotal = po.PurchaseOrderItem.Where(a => a.Hidden).Sum(a => a.SubTotal);
                this.Total = this.Subtotal;
                this.SubtotalMXN = this.Subtotal;
            }
            this.ProviderReciveFromFullAddress = po.ProviderReciveFrom?.FullAddres;
        }

        public PurchaseOrderVM(PurchaseOrder po)
        {


            this.Id = po.Id;
            this.Folio = po.Folio;



            this.PrefixFolio = string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.Folio);
            this.Date = po.Created_Date;
            this.RequiredDate = po.RequiredDate;
            this.StatusId = po.Sys_PurchaseStatusId_FK;
            this.ProviderId = po.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.CurrencyId = po.Quotation.Cat_CurrencyId_FK;
            this.Currency = string.Format("{0}", po.Quotation.Currency.Code);
            this.PaymentTermsId = po.Cat_PaymentTermId_FK;
            this.PaymentTerms = string.Format("{0} | {1}", po.PaymentTerms.Code, po.PaymentTerms.Name);
            this.Group = string.Format("{0} | {1}", po.Quotation.Group.Code, po.Quotation.Group.Name);
            this.EditAfter = po.Reception.Any();
            this.IVA = Convert.ToInt32(po.IVA);
            this.TotalIVA = po.TotalIVA;
            Subtotal = (po.RetentionAmount == null ? po.Total : po.RetentionAmount.Value + po.Total);
            this.Subtotal -= TotalIVA;
            this.SubtotalMXN = this.Subtotal * po.ExchangeRate;
            this.Exchangerate = po.ExchangeRate;
            this.Total = po.Total;
            this.OpenPurchaseOrder = po.OpenPurchaseOrder;
            this.DirectPurchase = po.DirectPurchase;

            this.Foreign = po.Provider.Foreign;
            this.ImportType = po.ImportType;
            this.IntegratedCost = po.IntegratedCost;
            if (po.IntegratedCost == null)
            {
                if (po.Provider.Foreign)
                    this.IntegratedCost = true;
                else
                    this.IntegratedCost = false;
            }

            if (po.Quotation.RequisitionItem != null)
            {
                var Sales = po.Quotation.RequisitionItem
                    .Where(a => a.Requisition.OrderReference && a.Requisition.SA_SaleId_FK != null)
                    .GroupBy(a => new { a.Requisition.Sale.Folio, a.Requisition.Sale.Company.CompanyStartFolio.PrefixSale });

                foreach (var item in Sales)
                {
                    if (po.Sys_PurchaseStatusId_FK != 26)
                    {
                        this.OrderReference += string.Format("{0}{1}, ", item.Key.PrefixSale, item.Key.Folio);
                        this.OrderReferenceId = item.FirstOrDefault().Requisition.SA_SaleId_FK;
                    }
                }

                var Reqs = po.Quotation.RequisitionItem
                        .GroupBy(a => new { a.Requisition.Folio, a.Requisition.Company.CompanyStartFolio.PrefixRequisition });

                var ReqsIds = po.Quotation.RequisitionItem;
                foreach (var item in ReqsIds)
                    this.RequisitionId = item.Req_RequisitionId_FK;

                List<RequisitionItemVM> lst_req = new List<RequisitionItemVM>();
                foreach (var item in ReqsIds)
                    lst_req.Add(new RequisitionItemVM() { RequisitionId = item.Req_RequisitionId_FK, Code = string.Format("{0}{1} ", item.Requisition.Company.CompanyStartFolio.PrefixRequisition, item.Requisition.Folio) });

                this.lst_RequisitionItemVM = lst_req;

            }

            if (po.Sale != null)
            {
                if (po.Sale.Count != 0)
                {
                    if (po.Sys_PurchaseStatusId_FK != 26)
                    {
                        this.OrderReference = "";
                        this.OrderReferenceId = null;
                        foreach (var item in po.Sale)
                        {
                            this.OrderReference += string.Format("{0}{1}, ", po.Company.CompanyStartFolio.PrefixSale, item.Folio);
                            this.OrderReferenceId = item.Id;
                        }
                    }
                    else
                    {
                        this.OrderReference = "";
                        this.OrderReferenceId = null;
                    }
                }
            }

            this.QuotationId = po.Qtn_QuotationId_FK;
            this.DirectQuotation = po.Quotation.Direct;
            switch (po.Quotation.Direct)
            {
                case true:
                    this.FolioQuotation = string.Format("{0}{1}", po.Quotation.Company.CompanyStartFolio.PrefixDirectQuotation, po.Quotation.Folio);
                    break;
                case false:
                    this.FolioQuotation = string.Format("{0}{1}", po.Quotation.Company.CompanyStartFolio.PrefixQuotation, po.Quotation.Folio);
                    break;
            }

            if (po.WHS_WarehouseId_FK != null)
            {
                this.WarehouseId = po.WHS_WarehouseId_FK;
                this.Warehouse = string.Format("{0} | {1}", po.Warehouse.Code, po.Warehouse.Name);
                this.CodeWarehouse = po.Warehouse.Code;
                this.Division = po.Warehouse.Division?.Name;
                this.Zona = po.Warehouse.Zone?.Name;
                this.Plaza = po.Warehouse.Plaza?.Name;
                this.State = po.Warehouse.City?.State?.Name;
                this.City = po.Warehouse.City?.Name;
            }

            if (po.Cat_Prodvider_CBId_FK != null)
                this.CustomAgentId = po.Cat_Prodvider_CBId_FK;






            List<PurchaseOrderItemVM> Item = new List<PurchaseOrderItemVM>();
            if (po.PurchaseOrderItem != null)
                foreach (var item in po.PurchaseOrderItem)
                    Item.Add(new PurchaseOrderItemVM(item));
            this.Item = Item;



            this.Retention = po.Retention;
            this.RetentionAmount = po.RetentionAmount;
            this.TaxeId = po.Cat_ValueTaxesId_FK;
            this.RetentionRate = po.RetentionRate == null ? "0" : po.RetentionRate.Value.ToString("0.##");

            this.ZeroRate = po.IVA == 0 && !this.Foreign;
            this.PO_ParentId_FK = po.PO_ParentId_FK;
            this.PO_ParentFolio = po.PO_Parent != null ? string.Format("{0}{1}", po.PO_Parent.Company.CompanyStartFolio.PrefixPurchaseOrder, po.PO_Parent.Folio) : "";
            this.IncotermId = po.Cat_IncotermId_FK;
            this.IncotermName = po.Cat_IncotermId_FK != null ? string.Format("{0} | {1}", po.Incoterm.Code, po.Incoterm.Name) : "";
            this.FullReceived = po.Received;
            if (po.Quotation != null && po.Quotation.RequisitionItem.Any())
                this.Observation = po.Quotation.RequisitionItem.FirstOrDefault().Requisition.Observations;



            this.IncPO = string.Format("{0}{1}", po.PurchaseOrderExternal_INC?.Company.CompanyStartFolio.PrefixINCPO, po.PurchaseOrderExternal_INC?.Folio);

            #region Logistic
            this.ETD_W = po.ETD_W;
            this.ETD_S = po.ETD_S;
            this.ETD_E = po.ETD_E;

            this.ETA_W = po.ETA_W;
            this.ETA_S = po.ETA_S;
            this.ETA_E = po.ETA_E;
            #endregion

            this.IsThisPurchaseOnConsignment = po.IsThisPurchaseOnConsignment;

            if (po.IsManifiesto)
            {
                this.Subtotal = po.PurchaseOrderItem.Where(a => a.Hidden).Sum(a => a.SubTotal);
                this.Total = this.Subtotal;
                this.SubtotalMXN = this.Subtotal;
            }
            this.ProviderReciveFromFullAddress = po.ProviderReciveFrom?.FullAddres;
        }
        public PurchaseOrderVM()
        {
            this.IsThisPurchaseOnConsignment = false;

        }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new PurchaseOrderVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }

}