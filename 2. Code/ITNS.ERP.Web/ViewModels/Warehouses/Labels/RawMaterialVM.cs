using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Labels
{
    public class RawMaterialVM
    {
        public int LotItemId { get; set; }
        public string ArticleCode { get; set; }
        public string Articledescription { get; set; }
        public string ShortArticledescription { get; set; }
        public int Lot { get; set; }
        public int LotItemFolio { get; set; }
        public decimal Quantity { get; set; }
        public decimal Width { get; set; }
        public decimal Long { get; set; }
        public decimal M2 { get; set; }
        public string Weight { get; set; }
        public string Thickness { get; set; }
        public string DZA { get; set; }
        public DateTime? Adhesive1 { get; set; }
        public DateTime? Adhesive2 { get; set; }
        public DateTime Reception { get; set; }
        public string SReception { get; set; }


        public RawMaterialVM(Warehouse_LotItem wli)
        {
            this.ArticleCode = wli.Warehouse_Lot.WarehouseItem.Article.Code;
            this.Articledescription = wli.Warehouse_Lot.WarehouseItem.Article.Name;
            this.Lot = wli.Warehouse_Lot.Lot;
            this.LotItemFolio = wli.Folio;
            this.Reception = wli.Created_Date;
            this.SReception = wli.Created_Date.ToString("yyyy-MM-dd");

            if (this.Articledescription.Count() > 40)
                this.ShortArticledescription = this.Articledescription.Substring(0, 40);
            else
                this.ShortArticledescription = this.Articledescription;
        }

        public RawMaterialVM() { }
    }
}