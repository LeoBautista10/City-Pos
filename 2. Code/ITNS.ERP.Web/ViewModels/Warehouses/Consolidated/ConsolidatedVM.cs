using ITNS.ERP.Web.Validations.Warehouses.Consolidated;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Consolidated
{
    public class ConsolidatedVM : IValidatableObject
    {
        public int Id { get; set; }
        public int Folio { get; set; }
        public decimal Quantity { get; set; }
        public string LotItemFolios { get; set; }
        public int? WarehouseId { get; set; }
        public int? ArticleId { get; set; }
        public string Article { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleName { get; set; }
        public string Warehouse { get; set; }
        public string User { get; set; }
        public DateTime Date { get; set; }
        public bool Active { get; set; }
        public List<ConsolidatedItemVM> Item { get; set; }


        public ConsolidatedVM(Model.Consolidated c)
        {
            
            this.Id = c.Id;
            this.Folio = c.Folio;
            this.WarehouseId = c.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0} | {1}"
                ,c.Warehouse.Code
                ,c.Warehouse.Name
                );
            this.ArticleId = c.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}"
                ,c.Article.Code
                ,c.Article.Name
                );
            this.ArticleCode = c.Article.Code;
            this.ArticleName = c.Article.Name;
            this.User = c.User.FullName;
            this.Date = c.Created_Date;
            this.Active = c.Active;

            List<ConsolidatedItemVM> Item = new List<ConsolidatedItemVM>();
            if (c.ConsolidatedItem != null)
                foreach (var item in c.ConsolidatedItem)
                {
                    this.LotItemFolios += string.Format("{0}, ", item.Warehouse_LotItem.Folio);
                    Item.Add(new ConsolidatedItemVM(item));
                }
                    
            this.Item = Item;

            this.Quantity = Item.Sum(a => a.Quantity);
        }

        public ConsolidatedVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ConsolidatedVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}