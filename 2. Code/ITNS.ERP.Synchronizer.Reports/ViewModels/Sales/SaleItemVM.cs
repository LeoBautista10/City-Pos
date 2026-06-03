using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.Sales
{
   public class SaleItemVM
    {
        public int? Id { get; set; }
        public int Index { get; set; }
        public string OVFolio { get; set; }
        public string OVStatus { get; set; }
        public int OVStatusId { get; set; }
        public int OVId { get; set; }
        public int TypeSaleId { get; set; }

        public int? ArticleId { get; set; }
        public string Code { get; set; }
        public string Article { get; set; }
        public string ArticleName { get; set; }
        public string ArticleSAT { get; set; }
        public string UnitOfMeasure { get; set; }
        public string UnitSAT { get; set; }



        public string Custummer { get; set; }
        public string Seller { get; set; }
        public string Currency { get; set; }
        public string CurrencyCode { get; set; }
        public string TypeSale { get; set; }

        public decimal? LastPrice { get; set; }

        public bool Produce { get; set; }
        public decimal? Amount { get; set; }
     
        public decimal? SubTotal { get; set; }
        public decimal? SubTotal_MXN { get; set; }
        public string Comments { get; set; }
        public bool? SoldOut { get; set; }
        public string ObservationForArticle { get; set; }
        public int? UnitOfMeasureId { get; set; }
 

        public bool Gift { get; set; }
        public decimal? UnitPrice { get; set; }
        public DateTime? RequiredDate { get; set; }
        public decimal? QuantityPickingList { get; set; }

        public bool? Planned { get; set; }
        public bool FreePrice { get; set; }
        public bool AutCreditLimit { get; set; }
 
        public ItemVM ArticleVM { get; set; }

        

        public SaleItemVM(SaleItem cr)
        {
            this.Id = cr.Id;
            this.OVId = cr.SA_SaleId_FK;
            this.OVFolio = string.Format("{0}{1}", cr.Sale.Company.CompanyStartFolio.PrefixSale, cr.Sale.Folio); ;
            this.OVStatus = cr.Sale.Sale_Status.Name;
            this.OVStatusId = cr.Sale.SA_StatusId_FK;
            this.Index = cr.Index;
            this.ArticleId = cr.Cat_ArticleId_FK;
            this.Code = cr.Article.Code;
            this.ArticleName = cr.Article.Name;
            this.Article = String.Format("{0} | {1}", cr.Article.Code, cr.Article.Name);
            this.ArticleSAT = string.Format("{0} | {1}", cr.Article.SAT_ProdServ_Key, cr.Article.SAT_ProdServ_KeyDescription);
            this.UnitOfMeasure = string.Format("{0}", cr.UnitOfMeasure.Name);
            this.UnitOfMeasureId = cr.Cat_UnitOfMeasureId_FK;
            this.UnitSAT = string.Format("{0} - {1}", cr.UnitOfMeasure.CodeSat, cr.UnitOfMeasure.DescriptionSAT);
            this.LastPrice = cr.LastPrice;
            this.Produce = cr.Produce;
            this.Amount = cr.Quantity;
            this.UnitPrice = cr.UnitPrice;
            this.SoldOut = cr.SoldOut;
            this.ObservationForArticle = cr.Comments;
            this.SubTotal = cr.Quantity * cr.UnitPrice;
            this.SubTotal_MXN = this.SubTotal * (cr.Sale?.ExchangeRate)??1;
            this.Gift = cr.Article.Gift;
            this.Comments = cr.Comments;
            this.RequiredDate = cr.RequiredDate;
            this.Planned = cr.PlanningHead.Count >= 1 || cr.PickingListItem.Count >= 1;
            this.FreePrice = cr.FreePrice;
            //this.ArticleVM = new ArticleVM(cr.Article);
            


            this.Custummer = cr.Sale.Customer.Name;
            this.Seller = cr.Sale.User_Seller == null ? "" : cr.Sale.User_Seller.FullName;
            this.Currency = cr.Sale.Currency.Name;
            this.CurrencyCode = cr.Sale.Currency.Code;
            this.TypeSale = cr.Sale.TypeSale.Name;
            this.TypeSaleId = cr.Sale.Sys_TypeSaleId_FK;
            this.AutCreditLimit = cr.Sale.AutCreditLimit;
            this.QuantityPickingList = cr.QuantityPickingList;

            this.ArticleVM = new ItemVM(cr.Article);

        }

    }
}
