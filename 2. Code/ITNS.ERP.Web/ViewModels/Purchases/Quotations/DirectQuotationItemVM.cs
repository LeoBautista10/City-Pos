using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Purchases.Quotations
{
    public class DirectQuotationItemVM
    {
        public int RequisitionId { get; set; }
        public int RequisitionItemId { get; set; }
        public string Folio { get; set; }
        public DateTime RequiredDate { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal RequisitionQuantity { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? SubTotal { get; set; }
        public bool Selected { get; set; }
        public string UnitOfMeasureConversion { get; set; }
        public int? UnitOfMeasureConversionId { get; set; }

        public DirectQuotationItemVM(RequisitionItem ri, int ProviderId, Currency Currency)
        {
            this.RequisitionId = ri.Req_RequisitionId_FK;
            this.RequisitionItemId = ri.Id;
            this.Folio = string.Format("{0}{1}",  ri.Requisition.Company.CompanyStartFolio.PrefixRequisition, ri.Requisition.Folio);
            this.RequiredDate = ri.Requisition.RequiredDate;
            this.ArticleId = ri.Cat_ArticleId_FK.Value;
            this.Article = string.Format("{0} | {1} | {2}", ri.Article.Code, ri.Article.Name, ri.Article.UnitOfMeasure.Code);

            var ProviderAgreement = ri.Article.ArticleProviderAgreement.FirstOrDefault(a => a.Cat_ProviderId_FK == ProviderId);
            this.UnitCost = (ProviderAgreement.Cost * ProviderAgreement.Currency.ExchangeRate) / Currency.ExchangeRate;

            this.RequisitionQuantity = ri.Quantity;
            this.Quantity = ri.Quantity;
            this.SubTotal = this.UnitCost.Value * this.Quantity.Value;
            this.Selected = false;
            this.UnitOfMeasureConversion = ri.UnitOfMeasureConversion == null ? ri.Article.UnitOfMeasure.Code : ri.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
            this.UnitOfMeasureConversionId = ri.UnitOfMeasureConversionId_FK;
        }

        public DirectQuotationItemVM(RequisitionItem ri, Currency Currency)
        {
            this.RequisitionId = ri.Req_RequisitionId_FK;
            this.RequisitionItemId = ri.Id;
            this.Folio = string.Format("{0}{1}", ri.Requisition.Company.CompanyStartFolio.PrefixRequisition, ri.Requisition.Folio);
            this.RequiredDate = ri.Requisition.RequiredDate;
            this.ArticleId = ri.Cat_ArticleId_FK.Value;
            this.Article = string.Format("{0} | {1} | {2}", ri.Article.Code, ri.Article.Name, ri.Article.UnitOfMeasure.Code);

            this.RequisitionQuantity = ri.Quantity;
            this.Quantity = ri.Quantity;
            var PurchaseOrderItem = ri.Article.PurchaseOrderItem.OrderBy(a => a.Created_Date).FirstOrDefault();
            
            if (PurchaseOrderItem != null)
            {
                this.UnitCost = PurchaseOrderItem.UnitCost * PurchaseOrderItem.PurchaseOrder.Quotation.Currency.ExchangeRate / Currency.ExchangeRate;
                if(PurchaseOrderItem.UnitOfMeasureConversion != null)
                    this.UnitCost *= PurchaseOrderItem.UnitOfMeasureConversion.Equivalent;
                    
                if(ri.UnitOfMeasureConversion!=null)
                    this.UnitCost /= ri.UnitOfMeasureConversion.Equivalent;


                this.SubTotal = ri.Quantity * this.UnitCost;

                this.UnitCost = decimal.Round(this.UnitCost.Value, 4);
                this.SubTotal = decimal.Round(this.SubTotal.Value, 4);
            }
            else
            {
                this.UnitCost = 0;
                this.SubTotal = 0;
            }
            this.UnitOfMeasureConversion = ri.UnitOfMeasureConversion == null ? ri.Article.UnitOfMeasure.Code : ri.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
            this.UnitOfMeasureConversionId = ri.UnitOfMeasureConversionId_FK;
            this.Selected = false;
        }

        public DirectQuotationItemVM(RequisitionItem ri)
        {
            this.RequisitionId = ri.Req_RequisitionId_FK;
            this.RequisitionItemId = ri.Id;
            this.Folio = string.Format("{0}{1}", ri.Requisition.Company.CompanyStartFolio.PrefixRequisition, ri.Requisition.Folio);
            this.RequiredDate = ri.Requisition.RequiredDate;
            this.ArticleId = ri.Cat_ArticleId_FK.Value;
            this.Article = string.Format("{0} | {1} | {2}", ri.Article.Code, ri.Article.Name, ri.Article.UnitOfMeasure.Code);
            
            this.UnitCost = ri.PurchaseOrderItem.UnitCost;
            this.RequisitionQuantity = ri.Quantity;
            this.SubTotal = ri.Quantity * ri.PurchaseOrderItem.UnitCost;
            this.Quantity = ri.Quantity;
            
            this.Selected = true;
            this.UnitOfMeasureConversion = ri.UnitOfMeasureConversion == null ? ri.Article.UnitOfMeasure.Code : ri.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
            this.UnitOfMeasureConversionId = ri.UnitOfMeasureConversionId_FK;
        }

        public DirectQuotationItemVM() { }
    }
}