using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Production.Planning
{
    public class MaterialsWDatesVM
    {
        public string PlanningMD { get; set; }
        public string ArticleMD { get; set; }
        public string OrderMD { get; set; }
        public DateTime OrderDateMD { get; set; }
        public DateTime RequiredDateMD { get; set; }
        public string MaterialMD { get; set; }
        public decimal QtyPiecesMaterialMD { get; set; }
        public decimal TotalMaterialMD { get; set; }
        public decimal QtyPlannedMD { get; set; }
        public decimal QtyPendingMD { get; set; }
        public decimal QtyScheduledMD { get; set; }

        public MaterialsWDatesVM(PlanningMaterial pmd, bool? QtyScheduled)
        {
            this.PlanningMD = string.Format("{0}{1}", pmd.PlanningHead.Company.CompanyStartFolio.PrefixPlanning, pmd.PlanningHead.Folio);
            this.ArticleMD = string.Format("{0} | {1}", pmd.PlanningHead.SaleItem.Article.Code, pmd.PlanningHead.SaleItem.Article.Name);
            this.OrderMD = string.Format("{0}{1}-{2}"
                , pmd.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                , pmd.PlanningHead.SaleItem.Sale.Folio
                , pmd.PlanningHead.SaleItem.Index
                );
            this.OrderDateMD = pmd.PlanningHead.SaleItem.Sale.Created_Date;
            this.RequiredDateMD = pmd.PlanningHead.SaleItem.RequiredDate;
            this.MaterialMD = string.Format("{0} | {1}", pmd.Article.Code, pmd.Article.Name);
            this.QtyPiecesMaterialMD = pmd.PlanningHead.PlanningMachine.FirstOrDefault().QtyPize;
            this.TotalMaterialMD = pmd.QtyPize;
            //this.QtyPlannedMD = pmd.PlanningHead.sa
            //this.QtyPendingMD =
            //this.QtyScheduledMD = pmd.PlanningHead.PlanningMachine.FirstOrDefault().Scheduled == true? pmd.ho
        }

        public MaterialsWDatesVM() { }
    }
}