using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Catalogs
{
    public class ArticlePOSVM
    {
        public int Id { get; set; }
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
        public List<string> Image { get; set; }
        public string Brand { get; set; }

        public ArticlePOSVM() { }
        public ArticlePOSVM(Model.Article a, int? WarehousePriceList_Id)
        {
            this.Id = a.Id;
            this.Code = a.Code;
            this.Name =a.Name;
            this.Description =a.Description;
            this.Group1 =a.SubGroup.Group.Name;
            this.Group2 =a.SubGroup.Name;
            this.Group3 =a.ThirdGroup?.Name;
            this.Model = a.Classification_2?.Name ;
            this.Screen = a.Classification_3?.Name;
            this.MemoryRam = a.Classification_4?.Name;
            this.MemoryRom = a.Classification_5?.Name;
            this.FrontCamera = a.Classification_6?.Name;
            this.RearCamera = a.Classification_7?.Name;
            this.SO = a.Classification_8?.Name;
            this.Processor = a.Classification_9?.Name;
            this.Red = a.Classification_10?.Name;
            this.Battery = a.Classification_11?.Name;
            this.fingerprint = a.Classification_12?.Name;
            this.Color = a.Classification_1?.Name;
            var priceItem = a.PriceListItems.FirstOrDefault(c => c.Cat_PriceListId_FK == WarehousePriceList_Id);
            this.Price = priceItem != null ? priceItem.Price : -1;

            var ImageData = a.ArticleImage?.Where(img => img.Active);


            if (ImageData != null && ImageData.Count()>0)
                this.Image = ImageData.Select(f => f.NameFile).ToList();

            this.Brand = a.Cat_Brand?.Name;

        }

    }
}