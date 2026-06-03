using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_QuoterVM
    {
        public decimal TotalMaterialCost { get; set; } 
        public decimal TotalCostMachine { get; set; }
        public decimal TotalCostMan { get; set; }
        public decimal TotalCostProcess { get; set; }

        //Sale & Admon
        public decimal TotalCostProduction { get; set; }
        public decimal SellingExpense { get; set; }
        public decimal SellingExpensePercentage { get; set; }
        public decimal AdmonExpenses { get; set; }
        public decimal AdmonExpensesPercentage { get; set; }
        public decimal OtherExpenses { get; set; }
        public decimal OtherExpensesPercentage { get; set; }
        public decimal FinancialExpenses { get; set; }
        public decimal FinancialExpensesPercentage { get; set; }
        public decimal TotalExpensesSalesAdmon { get; set; }
        public decimal TotalCost { get; set; }

        //Financing & Earnings
        public int QtyMonthly { get; set; } 
        public decimal TotalUnitCost { get; set; }
        public int CreditDays { get; set; } 
        public decimal CostFinancing { get; set; }
        public decimal DesiredProfit { get; set; }
        public decimal MonthlyValueProject { get; set; }
        public decimal MonthlyProfitProject { get; set; }
        public decimal UnitSellingPrice { get; set; }
        public decimal? UnitSellingPriceUSD { get; set; }
        public decimal FinancingRate { get; set; }
        public decimal Max { get; set; }
        public decimal Min { get; set; }
        public DateTime Date { get; set; }
        public List<RQ_QuoterMaterialVM> Materials { get; set; }
        public List<RQ_QuoterProcessVM> Processes { get; set; }
        public decimal? TypeChange { get; set; }

        public RQ_QuoterVM(RequestQuotation rq, decimal? TypeChange) 
        {
            List<RQ_QuoterMaterialVM> MaterialList = new List<RQ_QuoterMaterialVM>();
            List<RQ_QuoterProcessVM> ProcessList = new List<RQ_QuoterProcessVM>();

            //For Materials
            if(rq.RQ_PurchasesItem != null)
                foreach (var item in rq.RQ_PurchasesItem) 
                { MaterialList.Add(new RQ_QuoterMaterialVM(item,TypeChange)); }
            this.TotalMaterialCost = MaterialList.Sum(a => a.SubTotal);

            //For Process
            if (rq.RQ_ProcessItem != null)
                foreach (var item in rq.RQ_ProcessItem.OrderBy(a => a.Order))
                { ProcessList.Add(new RQ_QuoterProcessVM(item)); }
            this.TotalCostMachine = ProcessList.Sum(a => a.CostMachine);
            this.TotalCostMan = ProcessList.Sum(a => a.CostMan);
            this.TotalCostProcess = TotalCostMachine + TotalCostMan;


            //Sale & Admon
            this.TotalCostProduction = rq.RequestQuotationQuoter.TotalCostProduction;
            this.SellingExpensePercentage = rq.RequestQuotationQuoter.SellingExpensePercentage;
            this.AdmonExpensesPercentage = rq.RequestQuotationQuoter.AdmonExpensesPercentage;
            this.OtherExpensesPercentage = rq.RequestQuotationQuoter.OtherExpensesPercentage;
            this.FinancialExpensesPercentage = rq.RequestQuotationQuoter.FinancialExpensesPercentage;
            this.SellingExpense = rq.RequestQuotationQuoter.SellingExpense;
            this.AdmonExpenses = rq.RequestQuotationQuoter.AdmonExpenses;
            this.OtherExpenses = rq.RequestQuotationQuoter.OtherExpenses;
            this.FinancialExpenses = rq.RequestQuotationQuoter.FinancialExpenses;
            this.TotalExpensesSalesAdmon = rq.RequestQuotationQuoter.TotalExpensesSalesAdmon;
            this.TotalCost = rq.RequestQuotationQuoter.TotalCost;

            //Financing & Earnings
            this.QtyMonthly = rq.RequestQuotationMaterialData.QtyMonthly;
            this.TotalUnitCost = rq.RequestQuotationQuoter.TotalUnitCost;
            this.CreditDays = rq.RequestQuotationQuoter.CreditDays;
            this.FinancingRate = rq.RequestQuotationQuoter.FinancingRate;
            this.CostFinancing = rq.RequestQuotationQuoter.CostFinancing;
            this.DesiredProfit = rq.RequestQuotationQuoter.DesiredProfit;
            this.UnitSellingPrice = rq.RequestQuotationQuoter.UnitSellingPrice;
            this.UnitSellingPriceUSD = rq.RequestQuotationQuoter.UnitSellingPriceUSD;
            this.MonthlyValueProject = rq.RequestQuotationQuoter.MonthlyValueProject;
            this.MonthlyProfitProject = rq.RequestQuotationQuoter.MonthlyProfitProject;
            this.Max = rq.RequestQuotationQuoter.Max.Value;
            this.Min = rq.RequestQuotationQuoter.Min.Value;

            this.Materials = MaterialList;
            this.Processes = ProcessList;

            this.TypeChange = TypeChange;
        }

        public RQ_QuoterVM(RequestQuotation rq, RequestQuotationParametersSalesExpensesAndAdmon rqsa, decimal? TypeChange)
        {
            List<RQ_QuoterMaterialVM> Materials = new List<RQ_QuoterMaterialVM>();
            List<RQ_QuoterProcessVM> Processes = new List<RQ_QuoterProcessVM>();

            // For Materials
            if (rq.RQ_PurchasesItem != null)
                foreach (var item in rq.RQ_PurchasesItem)
                    Materials.Add(new RQ_QuoterMaterialVM(item,TypeChange));
            
            this.TotalMaterialCost = Materials.Sum(a => a.SubTotal);

            // For Processes
            if (rq.RQ_ProcessItem != null)
                foreach (var item in rq.RQ_ProcessItem)
                    Processes.Add(new RQ_QuoterProcessVM(item));

            this.TotalCostMachine = Processes.Sum(a => a.CostMachine);
            this.TotalCostMan = Processes.Sum(a => a.CostMan);
            this.TotalCostProcess = TotalCostMachine + TotalCostMan;

            //Sales & Admon
            this.TotalCostProduction = TotalCostProcess + TotalMaterialCost;
            this.SellingExpensePercentage = rqsa.SellingExpense;
            this.AdmonExpensesPercentage = rqsa.AdmonExpenses;
            this.OtherExpensesPercentage = rqsa.OtherExpenses;
            this.FinancialExpensesPercentage = rqsa.FinancialExpenses;

            this.SellingExpense = this.TotalCostProduction * SellingExpensePercentage / 100;
            this.AdmonExpenses = this.TotalCostProduction * AdmonExpensesPercentage / 100;
            this.OtherExpenses = this.TotalCostProduction * OtherExpensesPercentage / 100;
            this.FinancialExpenses = this.TotalCostProduction * FinancialExpensesPercentage / 100;

            this.TotalExpensesSalesAdmon = this.SellingExpense + this.AdmonExpenses + this.OtherExpenses + this.FinancialExpenses;
            this.TotalCost = this.TotalExpensesSalesAdmon + this.TotalCostProduction;

            //Financing & Earnings
            this.QtyMonthly = rq.RequestQuotationMaterialData.QtyMonthly;
            this.TotalUnitCost = (this.TotalExpensesSalesAdmon + this.TotalCostProduction) / this.QtyMonthly;
            this.CreditDays = rq.Customer.PaymentTerms.Days;
            this.FinancingRate = rqsa.FinancingRate;
            this.CostFinancing = (this.TotalUnitCost * (rqsa.FinancingRate / 100) * this.CreditDays) / 360;
            this.DesiredProfit = rqsa.DesiredProfit;
            this.UnitSellingPrice = (this.TotalUnitCost + this.CostFinancing) / (1 - (this.DesiredProfit / 100));
            var operationUSD = ((this.TotalUnitCost + this.CostFinancing) / (1 - (this.DesiredProfit / 100)));

            this.UnitSellingPriceUSD = TypeChange == null ? operationUSD : operationUSD / TypeChange;

            this.TypeChange = TypeChange;


            this.MonthlyValueProject = this.UnitSellingPrice * this.QtyMonthly;
            this.MonthlyProfitProject = (this.MonthlyValueProject - ((this.TotalUnitCost + this.CostFinancing) * this.QtyMonthly));

            this.Processes = Processes;
            this.Materials = Materials;
            this.Date = rq.Created_Date;
        }

        public RQ_QuoterVM() { }
    }
}