using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Labels
{
    public class ReceptionItemVM
    {
        public int Id { get; set; }
        public string Company { get; set; }
        public int ArticleCode { get; set; }
        public string Article_Code { get; set; }
        public string ArticleName { get; set; }
        public string Serie { get; set; }
        public int Lot { get; set; }
        public int Folio { get; set; }//ID
        public int LotItemFolio { get; set; }
        public decimal Quantity { get; set; }
        public string Provider { get; set; }
        public string UM_Code { get; set; }
        public string LabelNumber { get; set; }
        public string CPU { get; set; }
        public string FullPath { get; set; }
        public string ProductCode { get; set; }
        public string NameProductWithLabel { get; set; }
        public ReceptionItemVM(Model.ReceptionItem r)
        {
            this.Id = r.Id;
            this.Company = r.Reception.Company.Name;
            this.ArticleName =string.Format("{0} | {1}", r.PurchaseOrderItem.Article.Code, r.PurchaseOrderItem.Article.Name);
            this.ArticleCode = r.PurchaseOrderItem.Cat_ArticleId_FK.Value;
            this.Serie = r.NoSerialized;
            
            var LotData = Helpers.Utilities.GetLotItemParent(r.Warehouse_LotItem);



            this.Lot = LotData.Warehouse_Lot.Lot;//r.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemFolio = LotData.Folio;
            this.Quantity = r.ToReceive; ;
            this.Provider = r.PurchaseOrderItem.PurchaseOrder.Provider.Name;

            



        }

        public ReceptionItemVM(Model.ReceptionItem r,string Label)
        {
            this.Id = r.Id;
            this.Company = r.Reception.Company.Name;
            this.ArticleName = string.Format("{0} | {1}", r.PurchaseOrderItem.Article.Code, r.PurchaseOrderItem.Article.Name);
            this.ArticleCode = r.PurchaseOrderItem.Cat_ArticleId_FK.Value;
            this.Serie = r.NoSerialized;

            var LotData = Helpers.Utilities.GetLotItemParent(r.Warehouse_LotItem);



            this.Lot = LotData.Warehouse_Lot.Lot;//r.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemFolio = LotData.Folio;
            this.Quantity = r.ToReceive; ;
            this.Provider = r.PurchaseOrderItem.PurchaseOrder.Provider.Name;

            this.ProductCode = r.PurchaseOrderItem.Article.Code;

            this.NameProductWithLabel= string.Format("{0}{1}", Label, r.PurchaseOrderItem.Article.Code);

        }

        


        public ReceptionItemVM(Model.Warehouse_LotItem r,string LabelNumber, string CPU)
        {
            this.Id = r.Id;
            this.Company = r.Warehouse_Lot.WarehouseItem.Warehouse.Company.Name;
            this.Article_Code = r.Warehouse_Lot.WarehouseItem.Article.Code;
            this.ArticleName = string.Format("{0}",r.Warehouse_Lot.WarehouseItem.Article.Name);
            this.ArticleCode = r.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
            
            this.UM_Code = r.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code;
            var LotData = Helpers.Utilities.GetLotItemParent(r);



            this.Lot = LotData.Warehouse_Lot.Lot;//r.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.Serie = LotData.NoSerie;
            this.LotItemFolio = LotData.Folio;
            this.Quantity = r.Quantity;
            this.Provider = "";
            this.LabelNumber = LabelNumber;
            this.CPU = CPU;

           

        }

        public ReceptionItemVM(Model.Warehouse_LotItem r, string LabelNumber, string CPU, string Label)
        {
            this.Id = r.Id;
            this.Company = r.Warehouse_Lot.WarehouseItem.Warehouse.Company.Name;
            this.Article_Code = r.Warehouse_Lot.WarehouseItem.Article.Code;
            this.ArticleName = string.Format("{0}", r.Warehouse_Lot.WarehouseItem.Article.Name);
            this.ArticleCode = r.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
            this.ProductCode = r.Warehouse_Lot.WarehouseItem.Article.Code;
            this.UM_Code = r.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code;
            var LotData = Helpers.Utilities.GetLotItemParent(r);



            this.Lot = LotData.Warehouse_Lot.Lot;//r.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.Serie = LotData.NoSerie;
            this.LotItemFolio = LotData.Folio;
            this.Quantity = r.Quantity;
            this.Provider = "";
            this.LabelNumber = LabelNumber;
            this.CPU = CPU;

            this.NameProductWithLabel = string.Format("{0}{1}", Label, r.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code);

        }


        public ReceptionItemVM()
        {

        }



        public ReceptionItemVM(Model.MassTransferItemSol r, string Label)
        {
     
            this.Id = r.Id;
            this.ArticleName = string.Format("{0} | {1}", r.Article.Code, r.Article.Name);
            this.ArticleCode = r.Cat_ArticleId_FK;
            this.Quantity = r.Quantity; ;
            this.ProductCode = r.Article.Code;
            this.NameProductWithLabel = string.Format("{0}{1}", Label, r.Article.Code);

        }
        public ReceptionItemVM(Model.MassTransferItem r, string Label)
        {
            var LotData = Helpers.Utilities.GetLotItemParent(r.Warehouse_LotItem_Start);
            this.Id = r.Id;
            //this.Company = r.Reception.Company.Name;
            this.ArticleName = string.Format("{0} | {1}", r.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Code, r.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Name);
            this.ArticleCode = r.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
            this.Serie = LotData.NoSerie;
            this.Lot = LotData.Warehouse_Lot.Lot;//r.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.LotItemFolio = LotData.Folio;
            this.Quantity = r.Quantity; ;
            //this.Provider = r.PurchaseOrderItem.PurchaseOrder.Provider.Name;

            this.ProductCode = r.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Code;
            this.NameProductWithLabel = string.Format("{0}{1}", Label, r.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Code);

        }


    }
}