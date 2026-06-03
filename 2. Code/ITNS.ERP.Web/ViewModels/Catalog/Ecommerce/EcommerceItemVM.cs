using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Ecommerce;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Ecommerce
{
    public class EcommerceItemVM : IValidatableObject
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string NameIndex { get; set; }
        public string NameUS { get; set; }
        public string Description { get; set; }
        public string DescriptionUS { get; set; }
        public int? GroupId { get; set; }
        public string Group { get; set; }
        public int? SubgroupId { get; set; }
        public string Subgroup { get; set; }
        public int? ThirdgroupId { get; set; }
        public string Group3 { get; set; }
        public int? Classification_1 { get; set; }
        public int? Classification_2 { get; set; }
        public int? Classification_3 { get; set; }
        public int? Classification_4 { get; set; }
        public int? Classification_5 { get; set; }
        public int? Classification_6 { get; set; }
        public int? Classification_7 { get; set; }
        public int? Classification_8 { get; set; }
        public int? Classification_9 { get; set; }
        public int? Classification_10 { get; set; }
        public int? Classification_11 { get; set; }
        public int? Classification_12 { get; set; }
        public int? Classification_13 { get; set; }
        public int? Classification_14 { get; set; }
        public int? Classification_15 { get; set; }
        public string Cl1 { get; set; }
        public string Cl2 { get; set; }
        public string Cl3 { get; set; }
        public string Cl4 { get; set; }
        public string Cl5 { get; set; }
        public string Cl6 { get; set; }
        public string Cl7 { get; set; }
        public string Cl8 { get; set; }
        public string Cl9 { get; set; }
        public string Cl10 { get; set; }
        public string Cl11 { get; set; }
        public string Cl12 { get; set; }
        public string Cl13 { get; set; }
        public string Cl14 { get; set; }
        public string Cl15 { get; set; }
        public decimal? Existence { get; set; }
        public bool CodeAutogenerate { get; set; }
        public bool Active { get; set; }
        public string Colors { get; set; }
        public bool ShowListColors { get; set; } = false;
        public List<EcommerceItemImageVM> Lst_ArticleImage { get; set; }
        public List<EcommerceArticleClassification1VM> Lst_Classification1 { get; set; }

        public string PathFiles { get; set; }
        public EcommerceItemVM() { }
        public EcommerceItemVM(Ecommerce_Cat_Article i)
        {
            this.Id = i.Id;
            this.CompanyId = i.Cat_CompanyId_FK;
            this.Code = i.Code;
            this.NameIndex = string.Format("{0} | {1}", i.Code, i.Name);
            this.Name =  i.Name;
            this.NameUS = i.NameUS;
            this.Description = i.Description;
            this.DescriptionUS = i.DescriptionUS;
            this.GroupId = i.Ecommerce_Cat_SubGroup.Ecommerce_Cat_GroupId_FK;
            this.Group = string.Format("{0}", i.Ecommerce_Cat_SubGroup.Ecommerce_Cat_Group.Description);
            this.SubgroupId = i.Ecommerce_Cat_SubGroupId_FK;
            this.Subgroup = string.Format("{0}", i.Ecommerce_Cat_SubGroup.Description);
            this.ThirdgroupId = i.Ecommerce_Cat_ThirdGroupId_FK;
            this.Group3 = i.Ecommerce_Cat_ThirdGroupId_FK!=null? string.Format("{0}", i.Ecommerce_Cat_ThirdGroup?.Description):"";

            this.Classification_1 = i.Ecommerce_Cat_Classification_1Id_FK;
            this.Classification_2 = i.Ecommerce_Cat_Classification_2Id_FK;
            this.Classification_3 = i.Ecommerce_Cat_Classification_3Id_FK;
            this.Classification_4 = i.Ecommerce_Cat_Classification_4Id_FK;
            this.Classification_5 = i.Ecommerce_Cat_Classification_5Id_FK;
            this.Classification_6 = i.Ecommerce_Cat_Classification_6Id_FK;
            this.Classification_7 = i.Ecommerce_Cat_Classification_7Id_FK;
            this.Classification_8 = i.Ecommerce_Cat_Classification_8Id_FK;
            this.Classification_9 = i.Ecommerce_Cat_Classification_9Id_FK;
            this.Classification_10 = i.Ecommerce_Cat_Classification_10Id_FK;
            this.Classification_11 = i.Ecommerce_Cat_Classification_11Id_FK;
            this.Classification_12 = i.Ecommerce_Cat_Classification_12Id_FK;
            this.Classification_13 = i.Ecommerce_Cat_Classification_13Id_FK;
            this.Classification_14 = i.Ecommerce_Cat_Classification_14Id_FK;
            this.Classification_15 = i.Ecommerce_Cat_Classification_15Id_FK;

            this.Cl1 = i.Ecommerce_Classification_1?.Name;
            this.Cl2 = i.Ecommerce_Classification_2?.Name;
            this.Cl3 = i.Ecommerce_Classification_3?.Name;
            this.Cl4 = i.Ecommerce_Classification_4?.Name;
            this.Cl5 = i.Ecommerce_Classification_5?.Name;
            this.Cl6 = i.Ecommerce_Classification_6?.Name;
            this.Cl7 = i.Ecommerce_Classification_7?.Name;
            this.Cl8 = i.Ecommerce_Classification_8?.Name;
            this.Cl9 = i.Ecommerce_Classification_9?.Name;
            this.Cl10 = i.Ecommerce_Classification_10?.Name;
            this.Cl11 = i.Ecommerce_Classification_11?.Name;
            this.Cl12 = i.Ecommerce_Classification_12?.Name;
            this.Cl13 = i.Ecommerce_Classification_13?.Name;
            this.Cl14 = i.Ecommerce_Classification_14?.Name;
            this.Cl15 = i.Ecommerce_Classification_15?.Name;

            this.Existence = i.Existence;
            this.Active = i.Active;

            var colors = i.Ecommerce_Article_Classification1?
                .GroupBy(c => c.Ecommerce_Classification_1.Name)
                .Select(g => $"{g.Sum(x => x.Existence):0} {g.Key}")
                .ToList()
                ?? new List<string>();

            this.Colors = colors.Count > 1
                ? string.Join(", ", colors)
                : colors.FirstOrDefault() ?? string.Empty;

            if (i.Ecommerce_Article_Classification1.Any())
                this.ShowListColors=true;


            if (i.EcommerceArticleImage != null)
            {
                List<EcommerceItemImageVM> ArticleImages = new List<EcommerceItemImageVM>();
                foreach (EcommerceArticleImage itemImage in i.EcommerceArticleImage)
                    ArticleImages.Add(new EcommerceItemImageVM(itemImage));
                this.Lst_ArticleImage = ArticleImages;
            }

            if (i.Ecommerce_Article_Classification1 != null)
            {
                List<EcommerceArticleClassification1VM> ArticleImages = new List<EcommerceArticleClassification1VM>();
                foreach (Ecommerce_Article_Classification1 itemImage in i.Ecommerce_Article_Classification1)
                    ArticleImages.Add(new EcommerceArticleClassification1VM(itemImage));
                this.Lst_Classification1 = ArticleImages;
            }
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new EcommerceItemVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}