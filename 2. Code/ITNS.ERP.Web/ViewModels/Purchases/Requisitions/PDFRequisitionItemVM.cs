using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.Requisitions
{
    public class PDFRequisitionItemVM
    {
        public string Article_Code { get; set; }
        public string Article_Name { get; set; }
        public string UnitMeasurement { get; set; }
        public decimal Quantity { get; set; }
        public decimal? Unitary_price { get; set; }
        public string Observations { get; set; }
        public string CostCenter { get; set; }

        public PDFRequisitionItemVM(Model.RequisitionItem re)
        {
            this.Article_Code = re.Article.Code;
            this.Article_Name = re.Article.Name;
            this.UnitMeasurement = re.UnitOfMeasureConversion == null ? re.Article.UnitOfMeasure.Name : re.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Name;
            this.Quantity = re.Quantity;
            this.Unitary_price = re.UnitCost;
            this.Observations = re.Observations;
            this.CostCenter = string.Format("{0} | {1}", re.CostCenter?.Code, re.CostCenter?.Name);
        }
        public PDFRequisitionItemVM() { }
    }
}