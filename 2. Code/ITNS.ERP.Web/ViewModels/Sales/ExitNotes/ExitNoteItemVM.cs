using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class ExitNoteItemVM
    {
        public int? Id { get; set; }
        public int? Sa_SaleItemId { get; set; }
        public int? Index { get; set; }
        public decimal? NetWeight { get; set; }
        public decimal? Tara { get; set; }
        public decimal? TotalWeight { get; set; }
        public decimal? TotalLibras { get; set; }
        public bool Completed { get; set; }
        public decimal? UnitPrice { get; set; }
        public string FileNetWeigth { get; set; }
        public string FileTare { get; set; }
        public string Observation { get; set; }
        public ExitNoteItemVM(Model.ExitNoteItem i)
        {
            this.Id = i.Id;
            this.Sa_SaleItemId = i.Sa_SaleItemId_FK;
            this.Index = i.Index;
            this.NetWeight = i.NetWeight;
            this.Tara = i.Tara;
            this.TotalWeight = i.TotalWeight;
            this.Completed = i.Completed;
            this.UnitPrice = i.UnitPrice;
            this.FileNetWeigth =i.FileNetWeigth;
            this.FileTare = i.FileTare;
            this.Observation = i.Comments;

            if(i.SaleItem.UnitOfMeasure.UMC_Convert_UnitOfMeasureConversion.Any(a => a.UM_Base_UnitOfMeasure.Code == "LB"))
            {
                this.TotalLibras = i.SaleItem.UnitOfMeasure.UMC_Convert_UnitOfMeasureConversion.Where(a => a.UM_Base_UnitOfMeasure.Code == "LB").FirstOrDefault().Equivalent*i.TotalWeight;
            }


        }
        public ExitNoteItemVM()
        {

        }
    }
}