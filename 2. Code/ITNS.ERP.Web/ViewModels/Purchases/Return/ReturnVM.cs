using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Purchases.Return;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Purchases.Return
{
    public class ReturnVM : IValidatableObject
    {
        public int Id { get; set; }
        public bool? Status { get; set; }
        public string ReturnFolio { get; set; }
        public DateTime ReturnDate { get; set; }
        public int PurchaseOrderId { get; set; }
        public string PurchaseOrder { get; set; }
        public int ProviderId { get; set; }
        public string Provider { get; set; }
        public string InvoiceFolio { get; set; }
        public string Date { get; set; }
        public string RequiredDate { get; set; }
        public string Currency { get; set; }
        public string Warehouse { get; set; }
        public int? WarehouseId { get; set; }
        public decimal? IVA { get; set; }
        public decimal? TotalIVA { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Total { get; set; }
        public decimal CreditNoteTotal { get; set; }
        public string SCreditNoteTotal { get; set; }
        public List<ReturnItemVM> Item { get; set; }


        public ReturnVM(PurchaseOrder po, decimal RatePPInvoice)
        {
            this.PurchaseOrderId = po.Id;
            this.PurchaseOrder = string.Format("{0}{1}"
                ,po.Company.CompanyStartFolio.PrefixPurchaseOrder
                ,po.Folio
                );
            this.Date = string.Format("{0:yyyy-MM-dd}", po.Created_Date);
            this.RequiredDate = string.Format("{0:yyyy-MM-dd}", po.RequiredDate);
            this.Currency = string.Format("{0} | {1}"
                ,po.Quotation.Currency.Code
                ,po.Quotation.Currency.Name
                );
            this.Warehouse = string.Format("{0} | {1}"
                ,po.Warehouse.Code
                ,po.Warehouse.Name
                );
            this.IVA = po.IVA;

            List<ReturnItemVM> Item = new List<ReturnItemVM>();
            if (po.PurchaseOrderItem != null)
                foreach (var item in po.PurchaseOrderItem)
                    Item.Add(new ReturnItemVM(item,RatePPInvoice));
            this.Item = Item;
        }

        public ReturnVM(PPInvoice_Return ir)
        {
            var PO = ir.PPInvoice.PPInvoiceOC.FirstOrDefault().PurchaseOrder;

            this.Id = ir.Id;
            this.ReturnFolio = string.Format("{0}{1}"
                ,ir.Company.CompanyStartFolio.PrefixReturnCreditNote
                ,ir.Folio
                );
            this.Status = ir.Status;
            this.ReturnDate = ir.Created_Date;
            this.PurchaseOrderId = PO.Id;
            this.PurchaseOrder = string.Format("{0}{1}"
                ,PO.Company.CompanyStartFolio.PrefixPurchaseOrder
                ,PO.Folio
                );
            this.ProviderId = ir.PPInvoice.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} | {1}"
                ,ir.PPInvoice.Provider.Code
                ,ir.PPInvoice.Provider.Name
                );
            this.InvoiceFolio = ir.PPInvoice.InvoiceFolio;
            this.CreditNoteTotal = ir.PPInvoice.AmountMXN;
            this.SCreditNoteTotal = ir.PPInvoice.AmountMXN.ToString("C2");
            this.Date = string.Format("{0:yyyy-MM-dd}", PO.Created_Date);
            this.RequiredDate = string.Format("{0:yyyy-MM-dd}", PO.RequiredDate);
            this.Currency = string.Format("{0} | {1}"
                ,PO.Quotation.Currency.Code
                ,PO.Quotation.Currency.Name
                );
            this.WarehouseId = PO.WHS_WarehouseId_FK.Value;
            this.Warehouse = string.Format("{0} | {1}"
                ,PO.Warehouse.Code
                ,PO.Warehouse.Name
                );

            List<ReturnItemVM> Item = new List<ReturnItemVM>();
            if (ir.PPInvoice_ReturnItem != null)
                foreach (var item in ir.PPInvoice_ReturnItem)
                    Item.Add(new ReturnItemVM(item));
            this.Item = Item;

            this.IVA = PO.IVA;
            this.Subtotal = Item.Sum(a => a.UnitCost * a.ToReturn);
            this.TotalIVA = this.Subtotal * this.IVA / 100;
            this.Total = this.Subtotal + this.TotalIVA;
        }

        public ReturnVM(PPInvoice_Return ir, bool Detail)
        {
            var PO = ir.PPInvoice.PPInvoiceOC.FirstOrDefault().PurchaseOrder;

            this.Id = ir.Id;
            this.ReturnFolio = string.Format("{0}{1}"
                , ir.Company.CompanyStartFolio.PrefixReturnCreditNote
                , ir.Folio
                );
            this.Status = ir.Status;
            this.ReturnDate = ir.Created_Date;
            this.PurchaseOrderId = PO.Id;
            this.PurchaseOrder = string.Format("{0}{1}"
                , PO.Company.CompanyStartFolio.PrefixPurchaseOrder
                , PO.Folio
                );
            this.ProviderId = ir.PPInvoice.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} | {1}"
                , ir.PPInvoice.Provider.Code
                , ir.PPInvoice.Provider.Name
                );
            this.InvoiceFolio = ir.PPInvoice.InvoiceFolio;
            this.CreditNoteTotal = ir.PPInvoice.AmountMXN;
            this.SCreditNoteTotal = ir.PPInvoice.AmountMXN.ToString("C6");
            this.Date = string.Format("{0:yyyy-MM-dd}", PO.Created_Date);
            this.RequiredDate = string.Format("{0:yyyy-MM-dd}", PO.RequiredDate);
            this.Currency = string.Format("{0} | {1}"
                , PO.Quotation.Currency.Code
                , PO.Quotation.Currency.Name
                );
            this.WarehouseId = PO.WHS_WarehouseId_FK.Value;
            this.Warehouse = string.Format("{0} | {1}"
                , PO.Warehouse.Code
                , PO.Warehouse.Name
                );

            List<ReturnItemVM> Item = new List<ReturnItemVM>();
            if (ir.PPInvoice_ReturnItem != null)
            {
                foreach (var item in ir.PPInvoice_ReturnItem)
                    foreach (var item2 in item.PPInvoice_ReturnItemLot)
                        Item.Add(new ReturnItemVM(item2));
            }
            this.Item = Item;

            this.IVA = PO.IVA;
            this.Subtotal = Item.Sum(a => a.UnitCost * a.ToReturn);
            this.TotalIVA = this.Subtotal * this.IVA / 100;
            this.Total = this.Subtotal + this.TotalIVA;
        }

        public ReturnVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ReturnVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}