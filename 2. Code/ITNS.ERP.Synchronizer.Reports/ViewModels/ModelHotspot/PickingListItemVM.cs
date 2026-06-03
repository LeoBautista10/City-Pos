using ITNS.ERP.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.ModelHotspot
{
    public class PickingListItemVM
    {
        [JsonIgnore]
        public int? Id { get; set; }
        [JsonIgnore]
        public int? Pil_PickingListId { get; set; }
        [JsonIgnore]
        public int? SA_SaleItemId { get; set; }
        [JsonIgnore]
        public decimal? Quantity { get; set; }
        [JsonIgnore]
        public string Observations { get; set; }
        [JsonIgnore]
        public bool? Invoiced { get; set; }
        [JsonIgnore]
        public decimal? AmountInvoiced { get; set; }
        public List<PickingListItemLotVM> Lst_PickingListItemLotVM { get; set; }
        [JsonIgnore]
        public int? ArticleId { get; set; }
        
        public string CodigoArticulo { get; set; }
        [JsonIgnore]
        public string SKU { get; set; }
        [JsonIgnore]
        public int? UnitOfMeasureId { get; set; }
        [JsonIgnore]
        public string UnitOfMeasure { get; set; }
       
        public decimal? Cantidad { get; set; }
        [JsonIgnore]
        public DateTime RequiredDate { get; set; }
        [JsonIgnore]
        public decimal? Delivered { get; set; }
        [JsonIgnore]
        public decimal? ToDeliver { get; set; }
        [JsonIgnore]
        public decimal? QuantityPickingList { get; set; }
        [JsonIgnore]
        public decimal? ArticleAvailableInStore { get; set; }
        [JsonIgnore]
        public decimal? QuantityToBeSupplied { get; set; }
        [JsonIgnore]
        public string ObservationAarehouse { get; set; }
        [JsonIgnore]
        public string JsonLots { get; set; }
        [JsonIgnore]
        public string Code_SAT { get; set; }
        [JsonIgnore]
        public decimal? UnitPrice { get; set; }
        [JsonIgnore]
        public decimal? Remaining { get; set; }
        [JsonIgnore]
        public decimal? Invoice { get; set; }
        [JsonIgnore]
        public string Code { get; set; }
        [JsonIgnore]

        public bool? Accepted { get; set; }
        [JsonIgnore]
        public DateTime? PickingDate { get; set; }
        [JsonIgnore]
        public bool Kit { get; set; }
        [JsonIgnore]
        public string ArticleKit { get; set; }
        [JsonIgnore]
        public ArticleVM ArticleVM { get; set; }
        [JsonIgnore]
        public SAT_TaxRegime SAT_TaxRegime { get; set; }
        [JsonIgnore]
        public Customer Customer { get; set; }

      
        public PickingListItemVM(PickingListItem p)
        {
            this.Id = p.Id;
            this.Pil_PickingListId = p.Pil_PickingListId_FK;
            this.SA_SaleItemId = p.SA_SaleItemId_FK;
            this.Quantity = p.Quantity;
            this.Observations = p.Observations;
            this.Invoiced = p.Invoiced;
            this.AmountInvoiced = p.AmountInvoiced;

            //data-sale
            this.SA_SaleItemId = p.SA_SaleItemId_FK;
            this.ArticleId = p.SaleItem.Cat_ArticleId_FK;
            this.CodigoArticulo = string.Format("{0}", p.SaleItem.Article.Code);
            this.UnitOfMeasure = string.Format("{0}", p.SaleItem.UnitOfMeasure.Code);
            if(p.SaleItem.Article.ArticleSellerCenter!=null && p.SaleItem.Article.ArticleSellerCenter.Any())
                this.SKU = p.SaleItem.Article.ArticleSellerCenter.Where(a => a.SellerCenterId_FK == p.PickingList.Sale.Cat_CustomerId_FK).FirstOrDefault()?.SKU;


            if (p.Cat_ArticleKitItemId_FK != null)
            {
                this.CodigoArticulo = string.Format("{0}", p.SaleItem.Article.Code);
            }
            this.Cantidad = p.SaleItem.Quantity;
            this.RequiredDate = p.SaleItem.RequiredDate;
            this.QuantityPickingList = p.Quantity;
            this.QuantityToBeSupplied = p.AssortedQuantity;
            this.ObservationAarehouse = p.ObservationAarehouse;
            this.ArticleVM = new ArticleVM(p.SaleItem.Article);
            //this.SAT_TaxRegime = p.SaleItem.Sale.Customer.SAT_TaxRegime;
            //this.Customer = p.SaleItem.Sale.Customer;



            if (p.PickingListItemLot != null)
            {
                List<PickingListItemLotVM> lst = new List<PickingListItemLotVM>();

                foreach (var item in p.PickingListItemLot)
                    lst.Add(new PickingListItemLotVM(item));

                this.Lst_PickingListItemLotVM = lst;
                //this.JsonLots = Json.Encode(this.Lst_PickingListItemLotVM);

                //data  Store
                this.ArticleAvailableInStore = p.SaleItem.Article.WarehouseItem
                                                                        .Where(a => a.Cat_ArticleId_FK == p.SaleItem.Cat_ArticleId_FK &&
                                                                               a.WHS_WarehouseId_FK == p.SaleItem.Sale.WHS_WarehouseId_FK)
                                                                        .Select(a => a.Quantity).Sum();


                this.Cantidad = p.SaleItem.Quantity;
                this.RequiredDate = p.SaleItem.RequiredDate;

                this.Delivered = p.SaleItem.QuantityPickingList;
                this.ToDeliver = (p.SaleItem.Quantity - p.SaleItem.QuantityPickingList);
                this.PickingDate = p.DateOfDelivery;

                this.Accepted = p.Accepted;

                }
           

                
            

        }
        public PickingListItemVM(PickingListItem p, string Supply)
        {
            this.Id = p.Id;
            this.Pil_PickingListId = p.Pil_PickingListId_FK;
            this.SA_SaleItemId = p.SA_SaleItemId_FK;
            this.Observations = p.Observations;
            this.QuantityPickingList = p.Quantity;
            //data-sale
            this.Cantidad = p.SaleItem.Quantity;
            this.CodigoArticulo = string.Format("{0}", p.SaleItem.Article.Code);
            this.ArticleId = p.SaleItem.Cat_ArticleId_FK;
            this.UnitOfMeasure = string.Format("{0}-{1}", p.SaleItem.UnitOfMeasure.Code, p.SaleItem.UnitOfMeasure.Name);
            this.RequiredDate = p.SaleItem.RequiredDate;

            //data  Store
            this.ArticleAvailableInStore = p.SaleItem.Article.WarehouseItem
                                                                    .Where(a => a.Cat_ArticleId_FK == p.SaleItem.Cat_ArticleId_FK &&
                                                                           a.WHS_WarehouseId_FK == p.SaleItem.Sale.WHS_WarehouseId_FK)
                                                                    .Select(a => a.Quantity).Sum();
            //this.QuantityToBeSupplied = p.Quantity < this.ArticleAvailableInStore ? p.Quantity : this.ArticleAvailableInStore;

        }


        

        public PickingListItemVM() { }
    }
}