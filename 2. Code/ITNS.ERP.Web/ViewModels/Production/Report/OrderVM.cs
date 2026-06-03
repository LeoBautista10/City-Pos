using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Production.Report
{
    public class OrderVM
    {
        public string Order { get; set; }
        public string Seller { get; set; }
        public string Customer { get; set; }
        public string Article { get; set; }
        public DateTime RequiredDate { get; set; }
        public DateTime Created_Date { get; set; }
        public string Material1 { get; set; }
        public decimal Material1_Quantity { get; set; }
        public string Material2 { get; set; }
        public decimal? Material2_Quantity { get; set; }
        public string Material3 { get; set; }
        public decimal? Material3_Quantity { get; set; }
        public string DatesPlanning { get; set; }
        public decimal Requested { get; set; }
        public decimal Planned { get; set; }
        public decimal Scheduled { get; set; }
        public decimal Pending { get; set; }
        public decimal Produced { get; set; }
        public decimal? UnitPrice { get; set; }
        public string Currency { get; set; }


        public OrderVM(SaleItem si)
        {
            this.Order = string.Format("{0}{1}-{2}"
                ,si.Sale.Company.CompanyStartFolio.PrefixSale
                ,si.Sale.Folio
                ,si.Index
                );
            this.Seller = si.Sale.User_Created_User.FullName;
            this.Customer = string.Format("{0} | {1}"
                ,si.Sale.Customer.Code
                ,si.Sale.Customer.Name
                );
            this.Article = string.Format("{0} | {1}"
                ,si.Article.Code
                ,si.Article.Name
                );
            this.RequiredDate = si.RequiredDate;
            this.Created_Date = si.Created_Date;

            #region Material

            if (si.Article.ProductionData.Any())
            {
                int Count = 1;
                var ProductionData = si.Article.ProductionData.FirstOrDefault();
                if (ProductionData.ProductionDataArticle.Any())
                    foreach (var item in ProductionData.ProductionDataArticle)
                    {
                        switch (Count)
                        {
                            case 1:
                                this.Material1 = string.Format("{0} | {1}"
                                    ,item.Article.Code
                                    ,item.Article.Name
                                    );
                                this.Material1_Quantity = Math.Round(si.Quantity * item.Quantity / ProductionData.MonthlyAmount, 6);
                                break;
                            case 2:
                                this.Material2 = string.Format("{0} | {1}"
                                    , item.Article.Code
                                    , item.Article.Name
                                    );
                                this.Material2_Quantity = Math.Round(si.Quantity * item.Quantity / ProductionData.MonthlyAmount, 6);
                                break;
                            case 3:
                                this.Material3 = string.Format("{0} | {1}"
                                    , item.Article.Code
                                    , item.Article.Name
                                    );
                                this.Material3_Quantity = Math.Round(si.Quantity * item.Quantity / ProductionData.MonthlyAmount, 6);
                                break;
                        }

                        Count++;
                    }
            }

            #endregion

            this.Requested = si.Quantity;
            if (si.PlanningHead != null)
            {
                this.Planned = si.PlanningHead.Sum(a => a.QtyPize);
                this.Scheduled = si.PlanningHead.Where(a => a.PlanningMachine.Any(b => b.Scheduled == true)).Sum(a => a.QtyPize);
                this.Pending = this.Requested - this.Planned;

                if (si.PlanningHead.Any(a => a.PlanningFinishedProduct != null))
                    this.Produced = si.PlanningHead.Sum(a => a.PlanningFinishedProduct.Sum(b => b.Quantity));

                if (si.PlanningHead.Any())
                    foreach (var item in si.PlanningHead)
                        this.DatesPlanning += string.Format("{0}-{1}, ", item.PlanningMachine.FirstOrDefault().PlanningWeek.Year, item.PlanningMachine.FirstOrDefault().PlanningWeek.Week);
            }

            this.UnitPrice = si.UnitPrice;
            this.Currency = si.Sale.Currency.Code;
        }

        public OrderVM() { }
    }
}