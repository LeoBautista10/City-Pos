using ITNS.ERP.Model;
using System;

namespace ITNS.ERP.Web.ViewModels.Production.ProductionData
{
    public class ProductionDataHistoryVM
    {
        public int Id { get; set; }
        public int ProductionDataId { get; set; }
        public DateTime Date { get; set; }

        public ProductionDataHistoryVM(ProductionData_History pdh)
        {
            this.Id = pdh.Id;
            this.ProductionDataId = pdh.Prd_ProductionDataId_FK;

            if (pdh.Modified_Date == null)
                this.Date = pdh.Created_Date;
            else
                this.Date = pdh.Modified_Date.Value;
        }

        public ProductionDataHistoryVM() { }
    }
}