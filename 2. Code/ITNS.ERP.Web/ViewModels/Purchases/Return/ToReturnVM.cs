using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Purchases.Return;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Purchases.Return
{
    public class ToReturnVM //: IValidatableObject
    {
        public int Id { get; set; }
        public string ReturnFolio { get; set; }
        public DateTime ReturnDate { get; set; }
        public string PurchaseOrder { get; set; }
        public string Provider { get; set; }
        public string InvoiceFolio { get; set; }
        public string Date { get; set; }
        public string RequiredDate { get; set; }
        public string Currency { get; set; }
        public string Warehouse { get; set; }
        public decimal? IVA { get; set; }
        public decimal? TotalIVA { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Total { get; set; }
        public decimal CreditNoteTotal { get; set; }
        public string SCreditNoteTotal { get; set; }
        public List<ReturnItemVM> Item { get; set; }


        public ToReturnVM(PPInvoice_Return ir)
        {
            var PO = ir.PPInvoice.PPInvoiceOC.FirstOrDefault().PurchaseOrder;

            this.Id = ir.Id;
            this.ReturnFolio = string.Format("{0}{1}"
                ,ir.Company.CompanyStartFolio.PrefixReturnCreditNote
                ,ir.Folio
                );
            this.ReturnDate = ir.Created_Date;
            this.PurchaseOrder = string.Format("{0}{1}"
                ,PO.Company.CompanyStartFolio.PrefixPurchaseOrder
                ,PO.Folio
                );
            this.Provider = string.Format("{0} | {1}"
                ,ir.PPInvoice.Provider.Code
                ,ir.PPInvoice.Provider.Name
                );
            this.InvoiceFolio = ir.PPInvoice.InvoiceFolio;
            this.Date = string.Format("{0:yyyy-MM-dd}", PO.Created_Date);
            this.RequiredDate = string.Format("{0:yyyy-MM-dd}", PO.RequiredDate);
            this.Currency = string.Format("{0} | {1}"
                ,PO.Quotation.Currency.Code
                ,PO.Quotation.Currency.Name
                );
            this.Warehouse = string.Format("{0} | {1}"
                ,PO.Warehouse.Code
                ,PO.Warehouse.Name
                );
            this.IVA = PO.IVA;

            List<ReturnItemVM> Item = new List<ReturnItemVM>();
            if (ir.PPInvoice_ReturnItem != null)
                foreach (var item in ir.PPInvoice_ReturnItem)
                    Item.Add(new ReturnItemVM(item));
            this.Item = Item;
        }

        public ToReturnVM() { }


        //public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        //{
        //    var validator = new ReturnVMValidator();
        //    var result = validator.Validate(this);
        //    return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        //}
    }
}