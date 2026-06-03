using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders
{
    public class PurchaseOrderItemVM
    {
        public int Id { get; set; }
        public int? ArticleId { get; set; }
        public string Article { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal ActualAverageUnitCost { get; set; }
        public decimal LastPurchaseCost { get; set; }
        public decimal SubTotal { get; set; }
        public string ObservationsProvider { get; set; }    
        public int Color { get;set; }///1=Green, 2=Yellow, 3=red
        public int? UnitOfMeasureConversionId { get; set; }
        public string  UnitOfMeasureConversion { get; set; }
        public string Brand { get; set; }
        public int? TotalCases { get; set; }

        public PurchaseOrderItemVM(PurchaseOrderItem poi)
        {
           
                this.Id = poi.Id;
                this.ArticleId = poi.Cat_ArticleId_FK;
                this.Article = string.Format("{0} | {1}", poi.Article.Code, poi.Article.Name); 
                this.Quantity = poi.Quantity;
                this.UnitCost = poi.UnitCost;
                this.ActualAverageUnitCost = decimal.Round((poi.Article.AverageCost / poi.PurchaseOrder.Quotation.Currency.ExchangeRate), 4);
                this.UnitOfMeasureConversionId = poi.UnitOfMeasureConversionId_FK;
                if (poi.UnitOfMeasureConversion != null)
                {
                    this.UnitOfMeasureConversion = poi.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
                    this.ActualAverageUnitCost /= poi.UnitOfMeasureConversion.Equivalent;
                    this.ActualAverageUnitCost = decimal.Round((poi.Article.AverageCost / poi.PurchaseOrder.Quotation.Currency.ExchangeRate), 4);

                }
                else
                {

                    this.UnitOfMeasureConversion = poi.Article.UnitOfMeasure.Code;
                }

                this.Brand = poi.Article.Brand ?? "";

                if (poi.PurchaseOrder.DirectPurchase)
                    this.LastPurchaseCost = poi.LastPurchaseCost;
                else
                    this.LastPurchaseCost = poi.RequisitionItem != null && poi.RequisitionItem.Count > 0 ? poi.RequisitionItem.Select(a => a.UnitCost).FirstOrDefault().Value : 0.00000m;

                this.LastPurchaseCost /= poi.PurchaseOrder.Quotation.Currency.ExchangeRate;


                this.SubTotal = poi.SubTotal;
                this.ObservationsProvider = poi.ObservationsProvider;
                //this.Color = this.ActualAverageUnitCost > (UnitCost * .10m) ? 1 : 2;
                if ((UnitCost * .10m) < (ActualAverageUnitCost * .10m))
                    this.Color = 1;
                else if ((UnitCost * .10m) == (ActualAverageUnitCost * .10m))
                    this.Color = 2;
                else
                    this.Color = 3;

            this.TotalCases = poi.TotalCases;
           
        }

        public PurchaseOrderItemVM() { }
    }
}