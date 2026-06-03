using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Catalog
{
    public class ArticleVM
    {

        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string DescriptionUS { get; set; }
        public string Brand { get; set; }
        public decimal? AverageCost { get; set; }
        public string UnitOfMeasure { get; set; }
        public string Type { get; set; }
        public string Class { get; set; }
        public string Group { get; set; }
        public string Subgroup { get; set; }
        public int? TypeProduct { get; set; }
        public string TypeProducts { get; set; }
        public bool Active { get; set; }
        public string SAT_ProdServ_Key { get; set; }
        public string SAT_ProdServ_KeyDescription { get; set; }
        public DateTime CreateDate { get; set; }
        public ArticleVM() { }

        public ArticleVM(Article a) 
        {
            this.Code = a.Code;
            this.Name = a.Name;
            this.Description = a.Description;
            this.DescriptionUS = a.DescriptionUS;
            this.Brand = a.Cat_Brand==null?"": a.Cat_Brand.Name;
            this.AverageCost = a.AverageCost;
            this.UnitOfMeasure = string.Format("{0} | {1}", a.UnitOfMeasure.Code, a.UnitOfMeasure.Name);
            this.Type= string.Format("{0} | {1}", a.Type.Code, a.Type.Name);
            this.Class = string.Format("{0} | {1}", a.Class.Code, a.Class.Name);
            this.Group = string.Format("{0} | {1}", a.SubGroup.Group.Code, a.SubGroup.Group.Name);
            this.Subgroup = string.Format("{0} | {1}", a.SubGroup.Code, a.SubGroup.Name);
            this.Active = a.Active;
            this.SAT_ProdServ_Key = a.SAT_ProdServ_Key;
            this.SAT_ProdServ_KeyDescription = a.SAT_ProdServ_KeyDescription;
            this.CreateDate = a.Created_Date;
            if (a.ArticleTypeProduct != null && a.ArticleTypeProduct.Count > 0)
            {
                if (a.ArticleTypeProduct.Count == 1)
                    this.TypeProduct = a.ArticleTypeProduct.FirstOrDefault().Sys_TypeProductId_FK;
                else
                {
                    int TypeProductId = a.ArticleTypeProduct.FirstOrDefault(b => b.Sys_TypeProductId_FK != 2).Sys_TypeProductId_FK;

                    switch (TypeProductId)
                    {
                        case 1:
                            this.TypeProduct = -5;
                            break;
                        case 5:
                            this.TypeProduct = -6;
                            break;
                    }
                }

                foreach (var item in a.ArticleTypeProduct)
                    switch (item.Sys_TypeProductId_FK)
                    {
                        case 1:
                            this.TypeProducts += string.Format("{0}, ", Resource.RawMaterial);
                            break;
                        case 2:
                            this.TypeProducts += string.Format("{0}, ", Resource.FinishedProduct);
                            break;
                        case 3:
                            this.TypeProducts += string.Format("{0}, ", Resource.Miscellaneous);
                            break;
                        case 4:
                            this.TypeProducts += string.Format("{0}, ", Resource.Service);
                            break;
                        case 5:
                            this.TypeProducts += string.Format("{0}, ", Resource.Indirect);
                            break;
                    }
            }
        }



    }
}
