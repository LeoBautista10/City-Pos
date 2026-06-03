using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.KPIS
{
    public class ProductionToSalesVM
    {
        public string Sale { get; set; }
        public decimal Sale_Quantity { get; set; }
        public DateTime Sale_Date { get; set; }
        public DateTime Sale_AuthorizationDate { get; set; }
        public DateTime Sale_RequiredDate { get; set; }
        public string Article_Code { get; set; }
        public string Article_Name { get; set; }
        public decimal Price { get; set; }
        public decimal ExchangeRate { get; set; }
        public string Planning { get; set; }
        public DateTime? Planning_Date { get; set; }
        public DateTime? Planning_ClosingDate { get; set; }
        public decimal Planning_Quantity { get; set; }
        public decimal Planning_ManufacturedQuantity { get; set; }
        public bool OnTime { get; set; }
        public decimal DelayDays { get; set; }
        public int RankDelayDays { get; set; }
        public bool ProductionEfficiency { get; set; }


        public ProductionToSalesVM(PlanningClose pc)
        {
            try
            {
                this.Sale = string.Format("{0}{1}-{2}"
               , pc.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
               , pc.PlanningHead.SaleItem.Sale.Folio
               , pc.PlanningHead.SaleItem.Index
               );
                this.Sale_Quantity = pc.PlanningHead.SaleItem.Quantity;
                this.Sale_Date = pc.PlanningHead.SaleItem.Sale.Created_Date;
                this.Sale_AuthorizationDate = pc.PlanningHead.SaleItem.Sale.Authorized_Date.Value;
                this.Sale_RequiredDate = pc.PlanningHead.SaleItem.RequiredDate;
                this.Article_Code = pc.PlanningHead.SaleItem.Article.Code;
                this.Article_Name = pc.PlanningHead.SaleItem.Article.Name;
                this.Price = pc.PlanningHead.SaleItem.UnitPrice * pc.PlanningHead.SaleItem.Sale.ExchangeRate;
                this.ExchangeRate = pc.PlanningHead.SaleItem.Sale.ExchangeRate;
                this.Planning = string.Format("{0}{1}"
                    , pc.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                    , pc.PlanningHead.Folio
                    );
                this.Planning_Date = pc.PlanningHead.Created_Date;
                this.Planning_ClosingDate = pc.Created_Date;
                this.Planning_Quantity = pc.PlanningHead.PlanningMachine.FirstOrDefault().QtyPize;
                this.Planning_ManufacturedQuantity = pc.Quantity;

                TimeSpan DelayDays = this.Planning_ClosingDate.Value.Trim(TimeSpan.TicksPerDay) - this.Sale_RequiredDate.Trim(TimeSpan.TicksPerDay);
                if (DelayDays.TotalDays > 0)
                {
                    this.OnTime = false;
                    this.DelayDays = Convert.ToDecimal(DelayDays.TotalDays);
                }
                else
                {
                    this.OnTime = true;
                    this.DelayDays = 0;
                }

                if (this.Planning_Quantity > this.Planning_ManufacturedQuantity)
                    this.ProductionEfficiency = false;
                else
                    this.ProductionEfficiency = true;

                if (this.DelayDays > 0)
                {
                    decimal rank = this.DelayDays / 5;
                    this.RankDelayDays = rank > 0 && rank < 0 ? 1 : int.Parse(Math.Round(rank).ToString());
                }
                else
                    this.RankDelayDays = 0;
            }
            catch (Exception e)
            {

                int linenum = Convert.ToInt32(e.StackTrace.Substring(e.StackTrace.LastIndexOf(' ')));
            }
           
        }

        public ProductionToSalesVM(PlanningHead ph)
        {
            try
            {
                this.Sale = string.Format("{0}{1}-{2}"
             , ph.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
             , ph.SaleItem.Sale.Folio
             , ph.SaleItem.Index
             );
                this.Sale_Quantity = ph.SaleItem.Quantity;
                this.Sale_Date = ph.SaleItem.Sale.Created_Date;
                this.Sale_AuthorizationDate = ph.SaleItem.Sale.Authorized_Date.Value;
                this.Sale_RequiredDate = ph.SaleItem.RequiredDate;
                this.Article_Code = ph.SaleItem.Article.Code;
                this.Article_Name = ph.SaleItem.Article.Name;
                this.Price = ph.SaleItem.UnitPrice * ph.SaleItem.Sale.ExchangeRate;
                this.ExchangeRate = ph.SaleItem.Sale.ExchangeRate;
                this.Planning = string.Format("{0}{1}"
                    , ph.Company.CompanyStartFolio.PrefixPlanning
                    , ph.Folio
                    );
                this.Planning_Date = ph.Created_Date;
                //this.Planning_ClosingDate = ph.Created_Date;
                this.Planning_Quantity = ph.PlanningMachine.FirstOrDefault().QtyPize;
                this.Planning_ManufacturedQuantity = 0;

                TimeSpan DelayDays = DateTime.Now.Trim(TimeSpan.TicksPerDay) - this.Sale_RequiredDate.Trim(TimeSpan.TicksPerDay);
                this.OnTime = false;
                this.DelayDays = Convert.ToDecimal(DelayDays.TotalDays);
                this.ProductionEfficiency = false;

                if (this.DelayDays > 0)
                {
                    decimal rank = this.DelayDays / 5;
                    this.RankDelayDays = rank > 0 && rank < 0 ? 1 : int.Parse(Math.Round(rank).ToString());
                }
                else
                    this.RankDelayDays = 0;
            }
            catch (Exception e)
            {

                int linenum = Convert.ToInt32(e.StackTrace.Substring(e.StackTrace.LastIndexOf(' ')));
            }
         
        }

        public ProductionToSalesVM(SaleItem si)
        {
            try
            {
                this.Sale = string.Format("{0}{1}-{2}"
                           , si.Sale.Company.CompanyStartFolio.PrefixSale
                           , si.Sale.Folio
                           , si.Index
                           );
                this.Sale_Quantity = si.Quantity;
                this.Sale_Date = si.Sale.Created_Date;
                this.Sale_AuthorizationDate = si.Sale.Authorized_Date.Value;
                this.Sale_RequiredDate = si.RequiredDate;
                this.Article_Code = si.Article.Code;
                this.Article_Name = si.Article.Name;
                this.Price = si.UnitPrice * si.Sale.ExchangeRate;
                this.ExchangeRate = si.Sale.ExchangeRate;

                TimeSpan DelayDays = DateTime.Now.Trim(TimeSpan.TicksPerDay) - this.Sale_RequiredDate.Trim(TimeSpan.TicksPerDay);
                this.OnTime = false;
                this.DelayDays = Convert.ToDecimal(DelayDays.TotalDays);
                this.ProductionEfficiency = false;

                if (this.DelayDays > 0)
                {
                    decimal rank = this.DelayDays / 5;
                    this.RankDelayDays = rank > 0 && rank < 0 ? 1 : int.Parse(Math.Round(rank).ToString());
                }
                else
                    this.RankDelayDays = 0;
            }
            catch (Exception e)
            {

                int linenum = Convert.ToInt32(e.StackTrace.Substring(e.StackTrace.LastIndexOf(' ')));
            }
       
        }

        public ProductionToSalesVM() { }
    }
}