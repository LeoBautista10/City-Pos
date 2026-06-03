using ITNS.ERP.Model;
using System; 
using System.Linq; 

namespace ITNS.ERP.Web.ViewModels.Production.Planning
{
    public class PlanningVM
    {
        public int Id { get; set; }
        public int SaleId { get; set; }
        public string SaleFolio { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public string Group { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public int UnitOfMeasureId { get; set; }
        public string UnitOfMeasureCode { get; set; }

        public bool ProductionData { get; set; }

        public decimal Quantity { get; set; }
        public decimal LastPrice { get; set; }
        public decimal UnitPrice { get; set; }
        public string Comments { get; set; }
        public bool? SoldOut { get; set; }
        public bool? Invoiced { get; set; }
        public decimal QuantityPickingList { get; set; }
        public decimal QuantityInvoiced { get; set; }
        public DateTime RequiredDate { get; set; }
        public DateTime Created_Date { get; set; }
         
        public decimal QtyPlaning { get; set; }
        public decimal QtyPending { get; set; }
        public decimal Produced { get; set; }

        public string CustomerName { get; set; }
        public string Customer { get; set; }
        public string DatesPlanning { get; set; }
        

        public PlanningVM(SaleItem Si,string PrefixSale)
        {
            this.Id = Si.Id;
            this.SaleId = Si.SA_SaleId_FK;
            this.SaleFolio = string.Format("{0}{1}-{2}", PrefixSale, Si.Sale.Folio, Si.Index);
            this.ArticleId = Si.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}", Si.Article.Code, Si.Article.Name);
            this.Group = string.Format("{0} | {1}", Si.Article.SubGroup.Group.Code, Si.Article.SubGroup.Group.Name);
            this.ArticleCode = Si.Article.Code;
            this.ArticleName = Si.Article.Name;
            this.UnitOfMeasureId = Si.Cat_UnitOfMeasureId_FK;
            this.UnitOfMeasureCode = Si.UnitOfMeasure.Code;
            this.ProductionData = Si.Article.ProductionData.Count == 0 ? false : true;
            this.Quantity = Si.Quantity;
            this.LastPrice = Si.LastPrice;
            this.UnitPrice = Si.UnitPrice;
            this.Comments = Si.Comments;
            this.SoldOut = Si.SoldOut;
            this.Invoiced = Si.Invoiced;
            this.QuantityPickingList = Si.QuantityPickingList;
            this.QuantityInvoiced = Si.QuantityInvoiced;
            this.Created_Date = Si.Sale.Created_Date;
            this.RequiredDate = Si.RequiredDate; 
            this.CustomerName = Si.Sale.Customer.Name;
            this.Customer = string.Format("{0} | {1}", Si.Sale.Customer.Code, Si.Sale.Customer.Name);

            this.QtyPlaning = Si.PlanningHead.Sum(s => s.QtyPize); 
            this.QtyPending = Quantity - QtyPlaning;
            this.Produced = Si.PlanningHead.Sum(b => b.PlanningFinishedProduct.Sum(c => c.Quantity));

            if (Si.PlanningHead.Any())
                foreach (var item in Si.PlanningHead)
                    this.DatesPlanning += string.Format("{0}-{1}, ", item.PlanningMachine.FirstOrDefault().PlanningWeek.Year, item.PlanningMachine.FirstOrDefault().PlanningWeek.Week);
        }

        public PlanningVM() { }
    }
}