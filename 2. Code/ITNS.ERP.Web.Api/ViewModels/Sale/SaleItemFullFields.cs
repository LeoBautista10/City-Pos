using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale
{
    public class SaleItemFullFields:SaleItemVM
    {
        public int? ArticleId { get; set; }
        public int? UnitOfMeasureId { get; set; }
        public DateTime? RequiredDate { get; set; }
        public string Comments { get; set; } 

        public SaleItemFullFields(SaleItemVM i)
        {


            this.ArticleSKU = i.ArticleSKU;
            this.Description = i.Description;

            this.UMCode = i.UMCode;
            this.Amount = i.Amount;
            this.UnitPrice = i.UnitPrice;
            this.IDZoho = i.IDZoho;
        }
        public SaleItemFullFields() { }
    }
}