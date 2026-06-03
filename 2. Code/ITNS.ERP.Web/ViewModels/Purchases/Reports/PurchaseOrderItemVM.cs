using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.Reports
{
    public class PurchaseOrderItemVM
    {
        public decimal Quantity { get; set; }
        public string Unit { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public string Comments { get; set; }
        public decimal SubTotal { get; set; }
        public string ObservationsProvider { get; set; }
        public string Brand { get; set; }
        public string Type { get; set; }
        public bool Hidden { get; set; }
        public int Cases { get; set; }//LFI
        public string ArticleName { get; set; }


        public PurchaseOrderItemVM(Model.PurchaseOrderItem i)
        {
            this.Quantity = i.Quantity;
            this.Unit =i.UnitOfMeasureConversion==null? string.Format("{0}", i.Article.UnitOfMeasure.Code) : string.Format("{0}", i.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code);
            this.Code = string.Format("{0}", i.Article.Code);
            //this.Description = i.Article.Name;
            this.ArticleName = i.Article.Name;
            if (i.PurchaseOrder.Provider.Foreign)
                this.Description = string.Format("{0}  {1}", i.Article.NameUS,(String.IsNullOrEmpty(i.Article.DescriptionUS)?i.Article.Description:i.Article.DescriptionUS));
            else
                this.Description = string.Format("{0}  {1}", i.Article.Name, i.Article.Description);

            this.UnitPrice = i.UnitCost;
            this.SubTotal = i.SubTotal;
            this.ObservationsProvider = i.ObservationsProvider;
            this.Brand = i.Article.Cat_Brand ==null?"" : i.Article.Cat_Brand.Name;
            this.Type = i.Article.Type == null ? "" : i.Article.Type.Name;
            this.Hidden = i.Hidden;


            if (i.PurchaseOrder.Company.CompanySystemAlteration.RequiredBoxesAtRecepcion)
                this.Cases = i.TotalCases??0;

    
        



        }
        public PurchaseOrderItemVM() { }
    }
}