using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Purchases.Return
{
    public class ReturnItemVM
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string UM { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Quantity { get; set; }
        public decimal Received { get; set; }
        public decimal? ToReturn { get; set; }
        public decimal? QuantityLot { get; set; }
        public string JsonLot { get; set; }
        public decimal? Subtotal { get; set; }
        public int Lot { get; set; }
        public int LotItem { get; set; }
        public string NoSerie { get; set; }

        public ReturnItemVM(PurchaseOrderItem poi, decimal RatePPinvoice)
        {
            this.ArticleId = poi.Cat_ArticleId_FK.Value;
            this.ArticleCode = poi.Article.Code;
            this.ArticleName = poi.Article.Name;
            this.UM = poi.Article.UnitOfMeasure.Code;
            this.UnitCost = poi.UnitCost * RatePPinvoice; //poi.PurchaseOrder.ExchangeRate;
            this.Quantity = poi.Quantity;
            this.Received = poi.ReceptionItem.Sum(a => a.ToReceive);
        }

        public ReturnItemVM(PPInvoice_ReturnItem iri)
        {
            this.Id = iri.Id;
            this.ArticleId = iri.Cat_ArticleId_FK;
            this.ArticleCode = iri.Article.Code;
            this.ArticleName = iri.Article.Name;
            this.UM = iri.Article.UnitOfMeasure.Code;
            this.UnitCost = iri.UnitCost;
            this.Quantity = iri.Quantity;
            this.Received = iri.Received;
            this.ToReturn = iri.ToReturn;
            this.Subtotal = iri.UnitCost * iri.ToReturn;
        }

        public ReturnItemVM(PPInvoice_ReturnItemLot iril)
        {
            this.Id = iril.Id;
            this.ArticleId = iril.PPInvoice_ReturnItem.Cat_ArticleId_FK;
            this.ArticleCode = iril.PPInvoice_ReturnItem.Article.Code;
            this.ArticleName = iril.PPInvoice_ReturnItem.Article.Name;
            this.UM = iril.PPInvoice_ReturnItem.Article.UnitOfMeasure.Code;
            this.UnitCost = iril.PPInvoice_ReturnItem.UnitCost;
            this.Quantity = iril.PPInvoice_ReturnItem.Quantity;
            this.Received = iril.PPInvoice_ReturnItem.Received;
            this.ToReturn = iril.Quantity;
            this.Subtotal = iril.PPInvoice_ReturnItem.UnitCost * ToReturn;

            this.Lot = iril.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItem = iril.Warehouse_LotItem.Folio;
            this.NoSerie = iril.Warehouse_LotItem.NoSerie;
        }

        public ReturnItemVM() { }
    }
}