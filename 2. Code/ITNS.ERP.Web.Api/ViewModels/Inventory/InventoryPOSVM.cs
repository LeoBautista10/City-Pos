using ITNS.ERP.Web.Api.ViewModels.Catalogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;

namespace ITNS.ERP.Web.Api.ViewModels.Inventory
{
    public class InventoryPOSVM: ArticlePOSVM
    {
        public string Serie { get; set; }
        public decimal CurrentQuantity { get; set; }
        public InventoryPOSVM(Model.Warehouse_LotItem wli,int CurrentCompanyId, int? WarehousePriceList_Id)
        {
            var LotItemParent = GetLotItemParent(wli);
            var ArticleData = wli.Warehouse_Lot.WarehouseItem.Article;

            this.Id = ArticleData.Id;
            this.Code = ArticleData.Code;
            this.Name = ArticleData.Name;
            this.Description = ArticleData.Description;
            this.Group1 = ArticleData.SubGroup.Group.Name;
            this.Group2 = ArticleData.SubGroup.Name;
            this.Group3 = ArticleData.ThirdGroup?.Name;
            this.Model = ArticleData.Classification_2?.Name;
            this.Screen = ArticleData.Classification_3?.Name;
            this.MemoryRom = ArticleData.Classification_5?.Name;
            this.FrontCamera = ArticleData.Classification_6?.Name;
            this.RearCamera = ArticleData.Classification_7?.Name;
            this.SO = ArticleData.Classification_8?.Name;
            this.Processor = ArticleData.Classification_9?.Name;
            this.Red = ArticleData.Classification_10?.Name;
            this.Battery = ArticleData.Classification_11?.Name;
            this.fingerprint = ArticleData.Classification_12?.Name;
            this.Color = ArticleData.Classification_1?.Name;
            this.Serie = LotItemParent.NoSerie;
            var priceItem = ArticleData.PriceListItems.FirstOrDefault(c => c.Cat_PriceListId_FK == WarehousePriceList_Id);
            this.Price = priceItem != null ? priceItem.Price : -1;
            this.CurrentQuantity = wli.CurrentQuantity;
            var ImageData = ArticleData.ArticleImage?.Where(img => img.Active);


            if (ImageData != null)
            {
                List<string> ArticleImages = new List<string>();

                foreach (var item in ImageData)
                {
                    
                        
                        ArticleImages.Add(item.NameFile);
                       
                    
                }
                this.Image = ArticleImages;



            }


        }

        public InventoryPOSVM(Model.WarehouseItem WI, int CurrentCompanyId, int? WarehousePriceList_Id)
        {
            
            var ArticleData = WI.Article;

            this.Id = ArticleData.Id;
            this.Code = ArticleData.Code;
            this.Name = ArticleData.Name;
            this.Description = ArticleData.Description;
            this.Group1 = ArticleData.SubGroup.Group.Name;
            this.Group2 = ArticleData.SubGroup.Name;
            this.Group3 = ArticleData.ThirdGroup?.Name;
            this.Model = ArticleData.Classification_2?.Name;
            this.Screen = ArticleData.Classification_3?.Name;
            this.MemoryRom = ArticleData.Classification_5?.Name;
            this.FrontCamera = ArticleData.Classification_6?.Name;
            this.RearCamera = ArticleData.Classification_7?.Name;
            this.SO = ArticleData.Classification_8?.Name;
            this.Processor = ArticleData.Classification_9?.Name;
            this.Red = ArticleData.Classification_10?.Name;
            this.Battery = ArticleData.Classification_11?.Name;
            this.fingerprint = ArticleData.Classification_12?.Name;
            this.Color = ArticleData.Classification_1?.Name;
            //this.Serie = LotItemParent.NoSerie;
            var priceItem = ArticleData.PriceListItems.Where(c => c.Cat_PriceListId_FK == WarehousePriceList_Id)
                                                      .FirstOrDefault();      

            this.Price = priceItem != null ? priceItem.Price : 999999;
            this.CurrentQuantity = WI.Quantity;// wli.CurrentQuantity;

            if(ArticleData.ArticleImage!=null && ArticleData.ArticleImage.Any())
                this.Image = ArticleData.ArticleImage.Where(a=>a.Active).Select(a => a.NameFile).ToList();
            

           

        }

        public Model.Warehouse_LotItem GetLotItemParent(Model.Warehouse_LotItem wli)
        {
            if (wli.Warehouse_LotItem_Parent != null)
            {
                var Parent = GetLotItemParent(wli.Warehouse_LotItem_Parent);
                return Parent;
            }
            else
                return wli;
        }
    }
}