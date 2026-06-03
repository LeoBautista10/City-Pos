using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses
{
    public class WarehouseItemVM
    {
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public bool Selected { get; set; }
        public string Warhouse { get; set; }
        public int MaxArt { get; set; }
        public int Id { get; set; }


        public WarehouseItemVM(Article a)
        {
            this.ArticleId = a.Id;
            this.Article = string.Format("{0} | {1} | {2}", a.Code, a.Name, a.UnitOfMeasure.Code);
        }

        public WarehouseItemVM(WarehouseItem a)
        {
            this.ArticleId = a.Cat_ArticleId_FK;
            this.Article = string.Format("{0}-{1}-{2}-{3}-{4}-{5}-{6}-{7}",
                                                                    a.Article.Code,
                                                                    a.Article.Name,
                                                                    a.Article.Description,
                                                                    "Atibuto1",
                                                                    "C1",
                                                                    a.Article.Cat_Brand?.Name,
                                                                    "Modelo", 
                                                                    a.Article.UPC
                                                                    );
            this.MaxArt = Convert.ToInt32( a.MaxArticle);
            this.Warhouse = a.Warehouse.Code + " | " + a.Warehouse.Name;
            this.Id = a.Id;
        }

        public WarehouseItemVM() { }
    }
}