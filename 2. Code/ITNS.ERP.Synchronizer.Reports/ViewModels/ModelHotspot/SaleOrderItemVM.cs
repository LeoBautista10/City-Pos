using ITNS.ERP.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.Sales
{
   public class SaleOrderItemVM
    {
        [JsonIgnore]
        public int? Id { get; set; }
        [JsonIgnore]
        public int Index { get; set; }
        [JsonIgnore]
        public string OVFolio { get; set; }
        [JsonIgnore]
        public string OVStatus { get; set; }
        [JsonIgnore]
        public int OVStatusId { get; set; }
        [JsonIgnore]
        public int OVId { get; set; }
        [JsonIgnore]
        public int TypeSaleId { get; set; }
        [JsonIgnore]
        public int? ArticleId { get; set; }
        public string CodigoAtrticulo { get; set; }
        [JsonIgnore]
        public string Article { get; set; }
        [JsonIgnore]
        public string ArticleSAT { get; set; }
        [JsonIgnore]
        public string UnitOfMeasure { get; set; }
        [JsonIgnore]
        public string UnitSAT { get; set; }
        [JsonIgnore]
        public string Custummer { get; set; }
        [JsonIgnore]
        public string Seller { get; set; }
        [JsonIgnore]
        public string Currency { get; set; }
        [JsonIgnore]
        public string CurrencyCode { get; set; }
        [JsonIgnore]
        public string TypeSale { get; set; }
        [JsonIgnore]

        public decimal? LastPrice { get; set; }
        [JsonIgnore]

        public bool Produce { get; set; }
        
        public decimal? Cantidad { get; set; }
        [JsonIgnore]
        public decimal? SubTotal { get; set; }
        [JsonIgnore]
        public string Comments { get; set; }
        [JsonIgnore]
        public bool? SoldOut { get; set; }
        [JsonIgnore]
        public string ObservationForArticle { get; set; }
        [JsonIgnore]
        public int? UnitOfMeasureId { get; set; }

        [JsonIgnore]
        public bool Gift { get; set; }
        
        public decimal? PrecioUnitario { get; set; }
        [JsonIgnore]
        public DateTime? RequiredDate { get; set; }
        [JsonIgnore]
        public decimal? QuantityPickingList { get; set; }
        [JsonIgnore]

        public bool? Planned { get; set; }
        [JsonIgnore]
        public bool FreePrice { get; set; }
        [JsonIgnore]
        public bool AutCreditLimit { get; set; }
 
        

        public SaleOrderItemVM(SaleItem cr)
        {
            
            this.CodigoAtrticulo =cr.Article.Code;
            this.Cantidad = cr.Quantity;
            this.PrecioUnitario = cr.UnitPrice;
        }

    }
}
