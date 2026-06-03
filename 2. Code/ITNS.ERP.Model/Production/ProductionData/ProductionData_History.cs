using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ProductionData_History : CommonTableTrackingWithId
    {
        public ProductionData_History()
        {
            this.ProductionData_HistoryMachine = new HashSet<ProductionData_HistoryMachine>();
            this.ProductionData_HistoryArticle = new HashSet<ProductionData_HistoryArticle>();
        }

        public int Prd_ProductionDataId_FK { get; set; }
        public string Project { get; set; }
        public int Cat_ArticleId_FK { get; set; }
        public int MonthlyAmount { get; set; }
        public string Seller { get; set; }


        public virtual ProductionData ProductionData { get; set; }
        public virtual User User_Created { get; set; }
        public virtual User User_Modified { get; set; }
        public virtual ICollection<ProductionData_HistoryMachine> ProductionData_HistoryMachine { get; set; }
        public virtual ICollection<ProductionData_HistoryArticle> ProductionData_HistoryArticle { get; set; }
    }
}
