using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Ecommerce_Cat_Article : CommonTableTrackingWithId
    {
        public Ecommerce_Cat_Article()
        {
            this.Ecommerce_Article_Classification1 = new HashSet<Ecommerce_Article_Classification1>();
            this.EcommerceArticleImage = new HashSet<EcommerceArticleImage>();
        }
        public int Cat_CompanyId_FK { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string NameUS { get; set; }
        public string Description { get; set; }
        public string DescriptionUS { get; set; }
        public int Ecommerce_Cat_SubGroupId_FK { get; set; }
        public int? Ecommerce_Cat_ThirdGroupId_FK { get; set; }
        public int? Ecommerce_Cat_Classification_1Id_FK { get; set; }
        public int? Ecommerce_Cat_Classification_2Id_FK { get; set; }
        public int? Ecommerce_Cat_Classification_3Id_FK { get; set; }
        public int? Ecommerce_Cat_Classification_4Id_FK { get; set; }
        public int? Ecommerce_Cat_Classification_5Id_FK { get; set; }
        public int? Ecommerce_Cat_Classification_6Id_FK { get; set; }
        public int? Ecommerce_Cat_Classification_7Id_FK { get; set; }
        public int? Ecommerce_Cat_Classification_8Id_FK { get; set; }
        public int? Ecommerce_Cat_Classification_9Id_FK { get; set; }
        public int? Ecommerce_Cat_Classification_10Id_FK { get; set; }
        public int? Ecommerce_Cat_Classification_11Id_FK { get; set; }
        public int? Ecommerce_Cat_Classification_12Id_FK { get; set; }
        public int? Ecommerce_Cat_Classification_13Id_FK { get; set; }
        public int? Ecommerce_Cat_Classification_14Id_FK { get; set; }
        public int? Ecommerce_Cat_Classification_15Id_FK { get; set; }
        public decimal? Existence { get; set; }
        public bool Active { get; set; }
        public int Cat_ArticleOriginalId_FK { get; set; }
        public virtual Article Article { get; set; }
        public virtual Company Company { get; set; }
        public virtual Ecommerce_Cat_SubGroup Ecommerce_Cat_SubGroup { get; set; }
        public virtual Ecommerce_Cat_ThirdGroup Ecommerce_Cat_ThirdGroup { get; set; }
        public virtual Ecommerce_Classification_1 Ecommerce_Classification_1 { get; set; }
        public virtual Ecommerce_Classification_2 Ecommerce_Classification_2 { get; set; }
        public virtual Ecommerce_Classification_3 Ecommerce_Classification_3 { get; set; }
        public virtual Ecommerce_Classification_4 Ecommerce_Classification_4 { get; set; }
        public virtual Ecommerce_Classification_5 Ecommerce_Classification_5 { get; set; }
        public virtual Ecommerce_Classification_6 Ecommerce_Classification_6 { get; set; }
        public virtual Ecommerce_Classification_7 Ecommerce_Classification_7 { get; set; }
        public virtual Ecommerce_Classification_8 Ecommerce_Classification_8 { get; set; }
        public virtual Ecommerce_Classification_9 Ecommerce_Classification_9 { get; set; }
        public virtual Ecommerce_Classification_10 Ecommerce_Classification_10 { get; set; }
        public virtual Ecommerce_Classification_11 Ecommerce_Classification_11 { get; set; }
        public virtual Ecommerce_Classification_12 Ecommerce_Classification_12 { get; set; }
        public virtual Ecommerce_Classification_13 Ecommerce_Classification_13 { get; set; }
        public virtual Ecommerce_Classification_14 Ecommerce_Classification_14 { get; set; }
        public virtual Ecommerce_Classification_15 Ecommerce_Classification_15 { get; set; }

        public virtual ICollection<Ecommerce_Article_Classification1> Ecommerce_Article_Classification1 { get; set; }

        public virtual ICollection<EcommerceArticleImage> EcommerceArticleImage { get; set; }

    }
}
