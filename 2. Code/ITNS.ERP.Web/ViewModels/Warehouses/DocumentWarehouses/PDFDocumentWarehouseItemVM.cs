using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.DocumentWarehouses
{
    public class PDFDocumentWarehouseItemVM
    {
        public string ArticleDetails { get; set; }
        public decimal Quantity { get; set; }
        public string Observations { get; set; }

        public PDFDocumentWarehouseItemVM(Model.DocumentWarehouseItem w)
        {
            this.ArticleDetails = string.Format("{0} | {1} | {2}", w.Article.Code, w.Article.Name, w.Article.UnitOfMeasure.Code);
            this.Quantity = w.Quantity;
            this.Observations = w.Observations;
        }

        public PDFDocumentWarehouseItemVM() { }
    }
}