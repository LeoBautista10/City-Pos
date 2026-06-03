using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ProductionData : CommonTableTrackingWithId
    {
        public ProductionData()
        {
            this.ProductionDataMachine = new HashSet<ProductionDataMachine>();
            this.ProductionDataArticle = new HashSet<ProductionDataArticle>();
            this.ProductionData_History = new HashSet<ProductionData_History>();
            this.ProductionDataImages = new HashSet<ProductionDataImages>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public int? RequestQuotationd_FK { get; set; }
        public int? SampleApplicationId_FK { get; set; }
        public int? ANPId_FK { get; set; }
        public string Project { get; set; }
        public int Cat_ArticleId_FK { get; set; }
        public int MonthlyAmount { get; set; }
        public int Cat_CustomerId_FK { get; set; }
        public string PartCustomer { get; set; }
        public string Seller { get; set; }
        public int StandardPack { get; set; }


        public virtual Article Article { get; set; }
        public virtual Company Company { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual User User_Created { get; set; }
        public virtual User User_Modified { get; set; }
        public virtual ICollection<ProductionDataMachine> ProductionDataMachine { get; set; }
        public virtual ICollection<ProductionDataArticle> ProductionDataArticle { get; set; }
        public virtual ICollection<ProductionData_History> ProductionData_History { get; set; }
        public virtual ICollection<ProductionDataImages> ProductionDataImages { get; set; }
    }
}
