using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Catalogs
{
    public class ArticleVM
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string NameUS { get; set; }
        public string Description { get; set; }
        public string DescriptionUS { get; set; }
        public decimal? AverageCost { get; set; }
        public bool Active { get; set; }

        public bool? Lot { get; set; }
        public bool? Serialized { get; set; }
        public bool? Expire { get; set; }
        public bool? Inventory { get; set; }
        public bool? IsAsset { get; set; }

        public string SAT_ProdServ_Key { get; set; }
        public string SAT_ProdServ_KeyDescription { get; set; }


        public int? UnitOfMeasureId { get; set; }
        public string UnitOfMeasure { get; set; }
        public int? TypeId { get; set; }
        public string Type { get; set; }
        public int? ClassId { get; set; }
        public string Class { get; set; }
        public int? GroupId { get; set; }
        public string Group { get; set; }
        public int? SubgroupId { get; set; }
        public int? AccountId { get; set; }
        public string Subgroup { get; set; }
        public int? TypeProduct { get; set; }
        public string TypeProducts { get; set; }
        public IEnumerable<int> WarehouseIds { get; set; }
        public IEnumerable<int> ProductSpecificationIds { get; set; }
        //public List<ArticleAgreementVM> AgreementItem { get; set; }
        //public List<ArticlePriceVM> PriceItem { get; set; }
        public int? Index { get; set; }//Used in CI Article

        //ComercioExterior
        public string TariffFraction { get; set; }
        public string Brand { get; set; }
        public int? SAT_CustomsUnitOfMeasureId { get; set; }
        public decimal? StandardMeasurement { get; set; }
        public int? NumberDays { get; set; }
        public int? BrandId { get; set; }

        //public List<ArticleImageVM> Lst_ArticleImage { get; set; }
        public string PathFiles { get; set; }

        public ArticleVM()
        {

        }
    }
}