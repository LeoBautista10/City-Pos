using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ProviderItemsVM
    {
        public int ProviderId { get; set; }
        public int ItemId { get; set; }
        public string Code { get; set; }
        public string ItemName { get; set; }
        public string FullName { get; set; }
        public string ItemBrand { get; set; }
        public string ItemGroup { get; set; }
        public bool Selected { get; set; }
        public ProviderItemsVM(Model.Article item)
        {
            this.ItemId = item.Id;
            this.Code = item.Code;
            this.ItemName = item.Name;
            this.FullName = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code);
            this.ItemBrand = item.Cat_Brand?.Name;
            this.ItemGroup = item.SubGroup.Group.Name;
        }

        public ProviderItemsVM(Model.ProviderItems i) {

            this.ItemId = i.Cat_ItemId_FK;
            this.Code = i.Article.Code;
            this.ItemName = i.Article.Name;
            this.FullName = string.Format("{0} | {1} | {2}", i.Article.Code, i.Article.Name, i.Article.UnitOfMeasure.Code);
            this.ItemBrand = i.Article?.Cat_Brand?.Name;
            this.ItemGroup = i.Article.SubGroup.Group.Name;
        }
        public ProviderItemsVM() { }

    }
}