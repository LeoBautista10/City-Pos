using ITNS.ERP.Web.ViewModels.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.NetSuite
{
    public class SaleItemFullFields:SaleItemVM
    {
        public int? ArticleId { get; set; }
        public int? UnitOfMeasureId { get; set; }
        public DateTime? RequiredDate { get; set; }
        public string Comments { get; set; } 

        public SaleItemFullFields(SaleItemVM i)
        {  
            this.Code = i.Code;
            this.Article = i.Article; 
            this.UnitOfMeasure = i.UnitOfMeasure;
            this.Amount = i.Amount;
            this.UnitPrice = i.UnitPrice;
            
        }
        public SaleItemFullFields() { }
    }
}