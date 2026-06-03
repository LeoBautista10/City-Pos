using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Dashboard.Purchases
{
    public class DashboarPurchases
    {
        public DashboarPurchases()
        {
            this.Group = new List<DashListPurchases>();
        } 

        public List<DashListPurchases> Group { get; set; }  

        public string week1 { get; set; }
        public string week2 { get; set; }
        public string week3 { get; set; }
        public string week4 { get; set; }
        public List<DateWeek> DateWeek { get; set; } 
    }

    public class DashListPurchases
    {
        public DashListPurchases() { }
        public int? Id_PurchaseItem { get; set; }
        public string PoFolio { get; set; }
        public int? Id_po { get; set; }
        public int? Id_Logistic { get; set; }
        public int? Id_Article { get; set; }
        public string Article { get; set; }
         
        public int? GroupId { get; set; }
        public string Group { get; set; }
        public int? SubGroupId { get; set; }
        public string SubGroup { get; set; }
        public string Brand { get; set; }
        public int? BrandId { get; set; }
        public int? ClassId { get; set; }
        public string Class { get; set; }

        public decimal Quantity { get; set; }   
        public DateTime Reception { get; set; }
        public int Days { get; set; }
        public bool Invetory { get; set; }
        public bool Sale { get; set; }
        public int? Id_Sale { get; set; }
        public int position { get; set; }
        public DashListPurchases(PurchaseOrderItem I)
        {
            this.Id_Article = I.Cat_ArticleId_FK;
            this.Id_po = I.PurchaseOrder.Id;
            this.Id_Logistic = I.PurchaseOrder.Logistic.Count() == 0 ? 0 : I.PurchaseOrder.Logistic.FirstOrDefault().Id;

            this.Class = I.Article.Class.Name;
            this.ClassId = I.Article.Cat_ClassId_FK;
            this.Article = string.Format("{0} - {1}", I.Article.Code, I.Article.Name);
            this.PoFolio = string.Format("{0}{1}", I.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, I.PurchaseOrder.Folio);
            this.Group = I.Article.SubGroup.Group.Name;
            this.GroupId = I.Article.SubGroup.Group.Id;

            this.SubGroup = I.Article.SubGroup.Name;
            this.SubGroupId = I.Article.SubGroup.Id;

            this.Brand = I.Article.Cat_Brand == null ? "" : I.Article.Cat_Brand.Name;
            this.BrandId = I.Article.Cat_BrandId_FK;
            this.Quantity = I.Quantity / I.UnitOfMeasureConversion.Equivalent;  

            this.Id_PurchaseItem = I.Id;
            DateTime CreateDate = new DateTime();

            if (I.PurchaseOrder.Logistic.Count != 0)
                CreateDate = I.PurchaseOrder.Logistic.FirstOrDefault().ETA ==null? I.Created_Date: I.PurchaseOrder.Logistic.FirstOrDefault().ETA.Value;
            else
                CreateDate = I.PurchaseOrder.ETA_S == null ? I.PurchaseOrder.RequiredDate:I.PurchaseOrder.ETA_S.Value;

            this.Reception = CreateDate; 

            this.Invetory = false;
            if (I.PurchaseOrder.Received !=null)
                if (I.PurchaseOrder.Received.Value==true)
                this.Invetory = true;

            this.Sale = false;
            if (I.PurchaseOrder.Sale.Where(w => w.SA_StatusId_FK != 7).Count() != 0)
            {
                this.Sale = true;
                this.Id_Sale = I.PurchaseOrder.Sale.Where(w => w.SA_StatusId_FK != 7).FirstOrDefault().Id;
            }
            if (I.ReceptionItem.Count() != 0)
            {
                if (I.ReceptionItem.FirstOrDefault().Warehouse_LotItem.Warehouse_LotItem_Children.Count() == 0)
                { 
                    this.Quantity = I.ReceptionItem.FirstOrDefault().Warehouse_LotItem.CurrentQuantity +
                       (I.ReceptionItem.FirstOrDefault().Warehouse_LotItem.Warehouse_Reserved == null ? 0
                       : I.ReceptionItem.FirstOrDefault().Warehouse_LotItem.Warehouse_Reserved.Quantity);
                }
                else
                {
                    this.Quantity = 0;

                     this.Quantity += I.ReceptionItem.FirstOrDefault().Warehouse_LotItem.CurrentQuantity +
                       (I.ReceptionItem.FirstOrDefault().Warehouse_LotItem.Warehouse_Reserved == null ? 0
                       : I.ReceptionItem.FirstOrDefault().Warehouse_LotItem.Warehouse_Reserved.Quantity);

                    foreach (var Chil in I.ReceptionItem.FirstOrDefault().Warehouse_LotItem.Warehouse_LotItem_Children)
                    {
                        this.Quantity += Chil.CurrentQuantity +
                         (Chil.Warehouse_Reserved == null ? 0
                         : Chil.Warehouse_Reserved.Quantity); 
                    }
                }
            }
        }


        public DashListPurchases(TransformationMaterialItemLot I)
        {
            this.Id_Article = I.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;

            this.Class = I.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Class.Name;
            this.ClassId = I.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_ClassId_FK;
            this.Article = string.Format("{0} - {1}", I.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code, I.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name);

            this.Group = I.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Name;
            this.GroupId = I.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Id;

            this.SubGroup = I.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Name;
            this.SubGroupId = I.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Id;

            this.Brand = I.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_Brand == null ? "" : I.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name;
            this.BrandId = I.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_BrandId_FK;
            this.Quantity = I.Quantity;

            this.Id_PurchaseItem = I.Id;
            DateTime CreateDate = new DateTime();

            var WI = I.TransformationMaterialItem.TransformationMaterial.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == true).FirstOrDefault().TransformationMaterialItemLot.FirstOrDefault().Warehouse_LotItem;
            var LotItemOriginal2 = Utilities.GetLotItemParent(WI);

            PurchaseOrder PO = LotItemOriginal2.ReceptionItem.Count() > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder : null;

            if (PO != null)
            {
                this.Id_po = PO.Id;
                this.Id_Logistic = PO.Logistic.Count() == 0 ? 0 : PO.Logistic.FirstOrDefault().Id;
                this.PoFolio = string.Format("{0}{1}", PO.Company.CompanyStartFolio.PrefixPurchaseOrder, PO.Folio);

                if (PO.Logistic.Count != 0)
                    CreateDate = PO.Logistic.FirstOrDefault().ETA == null ? I.Created_Date : PO.Logistic.FirstOrDefault().ETA.Value;
                else
                    CreateDate = PO.ETA_S == null ? PO.RequiredDate : PO.ETA_S.Value;

                this.Reception = CreateDate;

                this.Invetory = false;
                if (PO.Received != null)
                    if (PO.Received.Value == true)
                        this.Invetory = true;

                this.Sale = false;
                if (PO.Sale.Where(w => w.SA_StatusId_FK != 7).Count() != 0)
                {
                    this.Sale = true;
                    this.Id_Sale = PO.Sale.Where(w => w.SA_StatusId_FK != 7).FirstOrDefault().Id;
                }
                if (I.Warehouse_LotItem.Warehouse_LotItem_Children.Count() == 0)
                {
                    this.Quantity = I.Warehouse_LotItem.CurrentQuantity +
                       (I.Warehouse_LotItem.Warehouse_Reserved == null ? 0
                       : I.Warehouse_LotItem.Warehouse_Reserved.Quantity);
                }
                else
                {
                    this.Quantity = 0;

                    this.Quantity += I.Warehouse_LotItem.CurrentQuantity +
                      (I.Warehouse_LotItem.Warehouse_Reserved == null ? 0
                      : I.Warehouse_LotItem.Warehouse_Reserved.Quantity);

                    foreach (var Chil in I.Warehouse_LotItem.Warehouse_LotItem_Children)
                    {
                        this.Quantity += Chil.CurrentQuantity +
                         (Chil.Warehouse_Reserved == null ? 0
                         : Chil.Warehouse_Reserved.Quantity);
                    }
                }
            }
        }
    }
}