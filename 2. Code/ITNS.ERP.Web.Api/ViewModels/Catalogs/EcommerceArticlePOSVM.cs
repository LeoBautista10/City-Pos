using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Catalogs
{
    public class EcommerceArticlePOSVM
    {
        public int IdEcommerce { get; set; }
        public int itemId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Group1 { get; set; }
        public string Group2 { get; set; }
        public string Group3 { get; set; }
        public string Model { get; set; }

        public string Screen { get; set; }
        public string MemoryRam { get; set; }
        public string MemoryRom { get; set; }
        public string FrontCamera { get; set; }
        public string RearCamera { get; set; }

        public string SO { get; set; }
        public string Processor { get; set; }
        public string Red { get; set; }
        public string Battery { get; set; }
        public string fingerprint { get; set; }
        public string Color { get; set; }
        public decimal? Price { get; set; }
        public bool Active { get; set; }
        public List<Ecommerce_Article_Classification1VM> LstAttribute { get; set; }
        //public List<EcommerceArticleImageGropupVM> Image { get; set; }

        
        public EcommerceArticlePOSVM() { }
        public EcommerceArticlePOSVM(Model.Ecommerce_Cat_Article a, int? WarehousePriceList_Id) 
        {
            this.IdEcommerce = a.Id;
            this.itemId = a.Cat_ArticleOriginalId_FK;
            this.Code = a.Code;
            this.Name = a.Name;
            this.Description = a.Description;
            this.Group1 = a.Ecommerce_Cat_SubGroup.Ecommerce_Cat_Group.Name;
            this.Group2 = a.Ecommerce_Cat_SubGroup.Name;
            this.Group3 = a.Ecommerce_Cat_ThirdGroup?.Name;
            this.Model = a.Ecommerce_Classification_2?.Name;
            this.Screen = a.Ecommerce_Classification_3?.Name;
            this.MemoryRam = a.Ecommerce_Classification_4?.Name;
            this.MemoryRom = a.Ecommerce_Classification_5?.Name;
            this.FrontCamera = a.Ecommerce_Classification_6?.Name;
            this.RearCamera = a.Ecommerce_Classification_7?.Name;
            this.SO = a.Ecommerce_Classification_8?.Name;
            this.Processor = a.Ecommerce_Classification_9?.Name;
            this.Red = a.Ecommerce_Classification_10?.Name;
            this.Battery = a.Ecommerce_Classification_11?.Name;
            this.fingerprint = a.Ecommerce_Classification_12?.Name;
            this.Color = a.Ecommerce_Classification_1?.Name;
            //var priceItem = a.PriceListItems.FirstOrDefault(c => c.Cat_PriceListId_FK == WarehousePriceList_Id);
            //this.Price = priceItem != null ? priceItem.Price : -1;

            var ImageData = a.EcommerceArticleImage?.Where(img => img.Active);
            var priceItem = a.Article.PriceListItems
                             .FirstOrDefault(c => c.Cat_PriceListId_FK == WarehousePriceList_Id);

            if (priceItem == null)
            {
                return; 
            }
            if (a.Ecommerce_Article_Classification1 != null)
            {
                List<Ecommerce_Article_Classification1VM> lstAttribute = new List<Ecommerce_Article_Classification1VM>();
                foreach (Ecommerce_Article_Classification1 itemImage in a.Ecommerce_Article_Classification1)
                    lstAttribute.Add(new Ecommerce_Article_Classification1VM(itemImage, WarehousePriceList_Id));
                this.LstAttribute = lstAttribute;
            }
            this.Active = a.Active;
            //if (a.EcommerceArticleImage != null)
            //{
            //    Image = a.EcommerceArticleImage
            //        .Where(i => i.Active)
            //        .GroupBy(i => i.Cat_ArticleOreiginalId_FK)
            //        .Select(g => new EcommerceArticleImageGropupVM
            //        {
            //            itemId = g.Key,
            //            Images = g.Select(img => new EcommerceArticleImageVM
            //            {
            //                Id = img.Id,
            //                NameFile = img.NameFile,
            //            }).ToList()
            //        })
            //        .ToList();
            //}






        }

    }
}