using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.Requisitions
{
    public class RequisitionItemVM
    {
        public int Id { get; set; }
        public int? ArticleId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public bool Manual { get; set; }
        public int? UnitOfMeasureId { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string Observations { get; set; }
        public int? QuotationId { get; set; }
        public int RequisitionId { get; set; }
        public string ForQuotation { get; set; }
        public string Currency { get; set; }
        public string Group { get; set; }
        public string Subgroup { get; set; }
        public string AccountCode { get; set; }
        public string Account { get; set; }
        public decimal? SuggestPrice { get; set; }
        public bool CostCenterActive { get; set; }
        public int? CostCenterId { get; set; }
        public string CostCenter { get; set; }
        public string CostCenter_Code { get; set; }

        public RequisitionItemVM(RequisitionItem ri)
        {
            this.Id = ri.Id;
            this.RequisitionId = ri.Req_RequisitionId_FK;
            this.ForQuotation = string.Format("{0} -  {1} | {2}", ri.Requisition.Folio, ri.Requisition.Department.Code, ri.Requisition.Department.Name);
            this.QuotationId = ri.Qtn_QuotationId_FK;
            if (ri.Cat_ArticleId_FK != null)
            {
                this.ArticleId = ri.Cat_ArticleId_FK;
                this.Code = ri.Article.Code;
                this.Name = ri.Article.Name;
                if (ri.Article.SubGroup != null)
                {
                    this.Group = ri.Article.SubGroup.Group == null ? "" : ri.Article.SubGroup.Group.Name;
                    this.Subgroup = ri.Article.SubGroup.Name;
                    if (ri.Article.SubGroup.Account != null) {
                        this.AccountCode = string.Format("{0}-{1}-{2}", ri.Article.SubGroup.Account.Position1, ri.Article.SubGroup.Account.Position2, ri.Article.SubGroup.Account.Position3);
                        this.Account = ri.Article.SubGroup.Account.Description;
                    }
                }
                this.UnitOfMeasureId = ri.UnitOfMeasureConversion == null ? ri.Article.Cat_UnitOfMeasureId_FK : ri.UnitOfMeasureConversionId_FK;
                this.UnitOfMeasure = ri.UnitOfMeasureConversion == null ? string.Format("{0} | {1}", ri.Article.UnitOfMeasure.Code, ri.Article.UnitOfMeasure.Name) : string.Format("{0} | {1}", ri.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code, ri.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Name);
                this.Manual = false;
            }
            else
            {
                this.ArticleId = ri.Req_ManualArticleId_FK;
                this.Code = Resource.Manual;
                this.Name = ri.Requisition_ManualArticle.Name;
                this.UnitOfMeasureId = ri.Requisition_ManualArticle.Cat_UnitOfMeasureId_FK;
                this.UnitOfMeasure = string.Format("{0} | {1}", ri.Requisition_ManualArticle.UnitOfMeasure.Code, ri.Requisition_ManualArticle.UnitOfMeasure.Name);
                this.Manual = true;
            }
            if (ri.Quotation != null)
            {
                this.Currency = ri.Quotation.Currency.Code;
                this.ExchangeRate = ri.Quotation.Currency.ExchangeRate;
            }

            this.Quantity = ri.Quantity;
            this.UnitCost = ri.UnitCost;
            this.Observations = ri.Observations;
            this.SuggestPrice = ri.SuggestPrice;

            this.CostCenterId = ri.Cat_CostCenterId_FK;
            this.CostCenter_Code =  ri.CostCenter?.Code;
            this.CostCenter = ri.CostCenter?.Name;
            this.CostCenterActive = ri.Requisition.Company.CompanySystemAlteration.CostCenter;

        }

        public RequisitionItemVM(RequisitionItem ri, bool report )
        {
            this.Id = ri.Id;
            this.RequisitionId = ri.Req_RequisitionId_FK;
            this.ForQuotation = string.Format("{0} -  {1} | {2}", ri.Requisition.Folio, ri.Requisition.Department.Code, ri.Requisition.Department.Name);
            this.QuotationId = ri.Qtn_QuotationId_FK;
            if (ri.Cat_ArticleId_FK != null)
            {
                this.ArticleId = ri.Cat_ArticleId_FK;
                this.Code = ri.Article.Code;
                this.Name = ri.Article.Name;
                this.UnitOfMeasureId = ri.UnitOfMeasureConversion == null ? ri.Article.Cat_UnitOfMeasureId_FK : ri.UnitOfMeasureConversionId_FK;
                this.UnitOfMeasure = ri.UnitOfMeasureConversion == null ? string.Format("{0} | {1}", ri.Article.UnitOfMeasure.Code, ri.Article.UnitOfMeasure.Name) : string.Format("{0} | {1}", ri.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code, ri.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Name);
                this.Manual = false;
                if (ri.Article.SubGroup != null)
                {
                    this.Group = ri.Article.SubGroup.Group == null ? "" : ri.Article.SubGroup.Group.Name;
                    this.Subgroup = ri.Article.SubGroup.Name;
                    if (ri.Article.SubGroup.Account != null)
                    {
                        this.AccountCode = string.Format("{0}-{1}-{2}", ri.Article.SubGroup.Account.Position1, ri.Article.SubGroup.Account.Position2, ri.Article.SubGroup.Account.Position3);
                        this.Account = ri.Article.SubGroup.Account.Description;
                    }
                }
            }
            else
            {
                this.ArticleId = ri.Req_ManualArticleId_FK;
                this.Code = Resource.Manual;
                this.Name = ri.Requisition_ManualArticle.Name;
                this.UnitOfMeasureId = ri.Requisition_ManualArticle.Cat_UnitOfMeasureId_FK;
                this.UnitOfMeasure = string.Format("{0} | {1}", ri.Requisition_ManualArticle.UnitOfMeasure.Code, ri.Requisition_ManualArticle.UnitOfMeasure.Name);
                this.Manual = true;
            }
            if (ri.Quotation != null)
            {
                this.Currency = ri.Quotation.Currency.Code;
                this.ExchangeRate = ri.Quotation.Currency.ExchangeRate;
            }

            this.Quantity = ri.Quantity;
            this.UnitCost = ri.UnitCost;
            this.Observations = ri.Observations;
            this.SuggestPrice = ri.SuggestPrice;
            this.CostCenterId = ri.Cat_CostCenterId_FK;
            this.CostCenterActive = ri.Requisition.Company.CompanySystemAlteration.CostCenter;
            this.CostCenter_Code = ri.CostCenter?.Code;
            this.CostCenter = ri.CostCenter?.Name;


            if (ri.PurchaseOrderItem != null)
                if (ri.PurchaseOrderItem.ReceptionItem.Count > 0)
                {
                    this.ExchangeRate = ri.PurchaseOrderItem.ReceptionItem.FirstOrDefault().Reception.ExchangeRate;
                    this.Quantity = ri.PurchaseOrderItem.Quantity;
                    this.UnitCost = ri.PurchaseOrderItem.UnitCost;
                }

        }


        public RequisitionItemVM(Article ri)
        {
            this.ArticleId = ri.Id;
            this.Code = ri.Code;
            this.Name = ri.Name;
            if (ri.SubGroup != null)
            {
                this.Group = ri.SubGroup.Group == null ? "" : ri.SubGroup.Group.Name;
                this.Subgroup = ri.SubGroup.Name;
                if (ri.SubGroup.Account != null)
                {
                    this.AccountCode = string.Format("{0}-{1}-{2}", ri.SubGroup.Account.Position1, ri.SubGroup.Account.Position2, ri.SubGroup.Account.Position3);
                    this.Account = ri.SubGroup.Account.Description;
                }
            }
            this.UnitOfMeasureId = ri.UnitOfMeasure.UMC_Base_UnitOfMeasureConversion.FirstOrDefault().Id;
            this.UnitOfMeasure = string.Format("{0} | {1}", ri.UnitOfMeasure.Code, ri.UnitOfMeasure.Name);
            this.Manual = false; 
            this.UnitCost = ri.AverageCost; 
        }
        public RequisitionItemVM() { }
    }
}