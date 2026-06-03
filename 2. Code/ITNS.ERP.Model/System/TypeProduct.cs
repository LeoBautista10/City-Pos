using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TypeProduct : CommonTableTrackingWithId
    {
        public TypeProduct()
        {
            this.ArticleTypeProduct = new HashSet<ArticleTypeProduct>();
            this.WarehouseTypeProduct = new HashSet<WarehouseTypeProduct>();
        }

        public string Name { get; set; }
        public bool Active { get; set; }
        public bool DoTheProductsNeedAuthorization { get; set; }



        public virtual ICollection<ArticleTypeProduct> ArticleTypeProduct { get; set; }
        public virtual ICollection<WarehouseTypeProduct> WarehouseTypeProduct { get; set; }
    }
}
