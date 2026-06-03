using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders
{
    public class PurchaseDirectItemVM
    {
        public int? Id { get; set; }
        public int? ArticleId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int? UnitOfMeasureId { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public string Observations { get; set; }
        public string Description { get; set; }
        public bool ProductService { get; set; }
        public decimal ActualAverageCost { get; set; }
        public decimal LastPurchaseCost { get; set; }
        public decimal? SubTotal { get; set; }
        public int Color { get; set; }
        public string Brand { get; set; }
        public int? BrandId { get; set; }
        public int? BuyerId { get; set; }
        public string Buyer { get; set; }
        public  IEnumerable<SelectListItem>  Buyers { get; set; }
        public bool Hidden {get; set;}
        public string ItemDescriptionAnalisis { get; set; }
        public decimal? AVGCase { get; set; }
        public int? TotalCases { get; set; }

        public PurchaseDirectItemVM(PurchaseOrderItem poi, int? DecimalPrecision)
        {
            this.Id = poi.Id;
            this.ArticleId = poi.Cat_ArticleId_FK;
            this.Code = poi.Article.Code;
            this.Name = poi.Article.Name;    
            this.Brand = poi.Brand != null ? poi.Brand.Name:"" ;

            this.Buyer =poi.Buyers!=null?string.Format("{0}|{1}", poi.Buyers.Code, poi.Buyers.Name):"";
            this.BuyerId = poi.Cat_BuyerId_FK;
            
            this.Description = poi.DescriptionService;
            this.UnitOfMeasureId = poi.UnitOfMeasureConversionId_FK;
            this.UnitOfMeasure = poi.UnitOfMeasureConversion ==null? "": poi.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
            this.Quantity = poi.Quantity;
            this.UnitCost = poi.UnitCost;
            this.Observations = poi.ObservationsProvider;
            this.ProductService = true;

            this.SubTotal = decimal.Round(
     (this.Quantity * this.UnitCost).Value,
     DecimalPrecision ?? 4,
     MidpointRounding.AwayFromZero
 );


            this.ActualAverageCost = decimal.Round((poi.Article.AverageCost/poi.PurchaseOrder.ExchangeRate) / (poi.UnitOfMeasureConversion==null?1: poi.UnitOfMeasureConversion.Equivalent), 4);
            decimal? LASTpurchaseCost = poi.RequisitionItem.Select(a => a.UnitCost).FirstOrDefault();
            this.LastPurchaseCost = LASTpurchaseCost == null ? 0 :decimal.Round( (LASTpurchaseCost.Value),4);

            this.Buyers = GetBuyers(poi.PurchaseOrder.Company.Buyers,BuyerId);
            this.Hidden = poi.Hidden;

             IEnumerable<SelectListItem> GetBuyers(ICollection<Buyers> buyers, int? BuyerId)
            {
                foreach (var item in buyers.Where(a => a.Active))
                    yield return new SelectListItem { Text = string.Format("{0}|{1}", item.Code, item.Name), Value = item.Id.ToString(), Selected = (BuyerId == item.Id) };
            }


            this.ItemDescriptionAnalisis = string.Format("{0}", poi.Article?.GetFullName_POSAnalisis);///para analisis de ventas para no afectar lo que ya esta 

            if (poi.PurchaseOrder.Company.CompanySystemAlteration.ConsignmentPurchases)
            {
                if ( this.Quantity <= 0)
                    this.Quantity = 0.0001m;
            }

            this.TotalCases = poi.TotalCases;

        }



        public PurchaseDirectItemVM() { }

    }




}