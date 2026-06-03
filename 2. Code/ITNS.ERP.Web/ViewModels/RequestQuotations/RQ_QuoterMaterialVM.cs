using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_QuoterMaterialVM
    {
        public string MaterialCode { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal CostFreeOnBoard { get; set; }
        public decimal CostFreeOnBoardMNX { get; set; }
        public decimal CalculationOfMaterial { get; set; }
        public decimal SubTotal { get; set; }
        public decimal? CostFree { get; set; }

        public RQ_QuoterMaterialVM(RequestQuotationPurchasesItems rqpi, decimal? TypeChangeToday)
        {
            this.MaterialCode = string.Format("{0} | {1}", rqpi.Article.Code, rqpi.Article.Name);
            this.UnitOfMeasure = string.Format("{0} | {1}", rqpi.Article.UnitOfMeasure.Code, rqpi.Article.UnitOfMeasure.Name);
            this.CostFreeOnBoard = rqpi.CostFreeOnBoard.Value;
            //this.CostFreeOnBoardMNX = rqpi.CostFreeOnBoard.Value * (decimal)rqpi.RequestQuotation.RequestQuotationPurchase.ExchangeRate;
            this.CalculationOfMaterial = rqpi.CalculationOfMaterial == null ? 1 : rqpi.CalculationOfMaterial.Value;
            
            this.CostFree = rqpi.CostFree;


            decimal highestValue = 0;
            if (rqpi.CostFree.HasValue && rqpi.CostFree.Value > 0)
            {
                highestValue = rqpi.CostFree.Value;
            }
            else
            {
                highestValue = this.CostFreeOnBoard;
            }


            this.SubTotal = this.CalculationOfMaterial * highestValue;
        }

        public RQ_QuoterMaterialVM() { }
    }
}