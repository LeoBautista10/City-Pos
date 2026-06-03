using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Purchases.Quotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Purchases.Quotations
{
    public class DirectQuotationVM : IValidatableObject
    {
        public int Id { get; set; }
        public int Folio { get; set; }
        public string PrefixFolio { get; set; }
        public string Created_User { get; set; }
        public int? ProviderId { get; set; }
        public string Provider { get; set; }
        public int? GroupId { get; set; }
        public string Group { get; set; }
        public int? CurrencyId { get; set; }
        public string Currency { get; set; }
        public DateTime Date { get; set; }
        public string FoliosRequisitions { get; set; }
        public int PurchaseOrderId { get; set; }
        public string PurchaseOrder { get; set; }
        public string OrderReference { get; set; }
        public List<DirectQuotationItemVM> Item { get; set; }


        public DirectQuotationVM(Quotation q)
        {
            this.Id = q.Id;
            this.Folio = q.Folio;
            if (q.Direct == true)
                this.PrefixFolio = string.Format("{0}{1}", q.Company.CompanyStartFolio.PrefixDirectQuotation, q.Folio);
            else
                this.PrefixFolio = string.Format("{0}{1}", q.Company.CompanyStartFolio.PrefixQuotation, q.Folio);

            this.Date = q.Created_Date;
            this.Created_User = q.User.FullName;
            var _Provider = q.QuotationProvider.FirstOrDefault();
            this.Provider = string.Format("{0} | {1}", _Provider.Provider.Code, _Provider.Provider.Name);
            this.ProviderId = _Provider.Cat_ProviderId_FK;
            this.GroupId = q.Cat_GroupId_FK;
            this.Group = string.Format("{0} | {1}", q.Group.Code, q.Group.Name);
            this.CurrencyId = q.Cat_CurrencyId_FK;
            this.Currency = string.Format("{0} | {1}", q.Currency.Code, q.Currency.Name);
            this.PurchaseOrderId = q.PurchaseOrder.FirstOrDefault().Id;
            this.PurchaseOrder = string.Format("{0}{1}"
                ,q.PurchaseOrder.FirstOrDefault().Company.CompanyStartFolio.PrefixPurchaseOrder
                ,q.PurchaseOrder.FirstOrDefault().Folio);

            var Requesition = q.RequisitionItem.GroupBy(a => new
            {
                a.Requisition.Folio
                ,a.Requisition.Department.Code
                ,a.Requisition.Department.Name
                ,a.Requisition.Company.CompanyStartFolio.PrefixRequisition
            });

            foreach (var item in Requesition)
                this.FoliosRequisitions += string.Format("{0}{1}, ", item.Key.PrefixRequisition, item.Key.Folio);

            if (q.RequisitionItem != null)
            {
                var Sales = q.RequisitionItem
                    .Where(a => a.Requisition.OrderReference && a.Requisition.SA_SaleId_FK != null)
                    .GroupBy(a => new { a.Requisition.Sale.Folio, a.Requisition.Sale.Company.CompanyStartFolio.PrefixSale });

                foreach (var item in Sales)
                    this.OrderReference += string.Format("{0}{1}, ", item.Key.PrefixSale, item.Key.Folio);
            }
                

            List<DirectQuotationItemVM> Item = new List<DirectQuotationItemVM>();
            if (q.RequisitionItem != null)
                foreach (var item in q.RequisitionItem)
                    Item.Add(new DirectQuotationItemVM(item));
            this.Item = Item;
        }

        public DirectQuotationVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DirectQuotationVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}