using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.PriceLists
{
    public class PriceListItemsVM
    {
        public int? Id { get; set; }
        public int? Cat_PriceListId { get; set; }
        public string PriceListName { get; set; }
        public int? Cat_ItemId { get; set; }
        public string Item { get; set; }

        public decimal? OldPrice { get; set; }
        public decimal? Change { get; set; }
        public decimal? Price { get; set; }
        
        public int? GroupId { get; set; }
        public string Group { get; set; }
        public int? SubgroupId { get; set; } 
        public string SubGroup { get; set; }
        public int Group3Id { get; set; }
        public string Group3 { get; set; }


        public string Type { get; set; }
        public string Class { get; set; }
        public string Clasification1 { get; set; }
        public string Clasification2 { get; set; }
        public string Clasification3 { get; set; }
        public string Clasification4 { get; set; }
        public string Clasification5 { get; set; }
        public bool EnableBtnDelete { get; set; }
        //public decimal? AverageCost { get; set; }
        public PriceListItemsVM(Model.PriceListItems PLItems, bool Edit=false) {
            this.Id = PLItems.Id;
            this.Cat_PriceListId = PLItems.Cat_PriceListId_FK;
            this.Cat_ItemId = PLItems.Cat_ItemId_FK;
            this.OldPrice = PLItems.Price;
            if (Edit)
                this.Price = PLItems.Price;

            this.Item = PLItems.Article.GetFullName_POS;
            this.Group = PLItems.Article.SubGroup.Group.Name;
            this.SubGroup = PLItems.Article.SubGroup.Name;
            this.Type = PLItems.Article.Type.Name;
            this.Clasification1 = PLItems.Article?.Classification_1?.Name;
            this.Clasification2 = PLItems.Article?.Classification_2?.Name;
            this.Clasification3 = PLItems.Article?.Classification_3?.Name;
            this.Clasification4 = PLItems.Article?.Classification_4?.Name;
            this.Clasification5 = PLItems.Article?.Classification_5?.Name;
            this.Group3 = PLItems.Article.ThirdGroup?.Name;

            this.PriceListName = PLItems.PriceList.Name;
            //this.AverageCost = PLItems.Article.AverageCost;
        }
        public PriceListItemsVM() { }
    }
}