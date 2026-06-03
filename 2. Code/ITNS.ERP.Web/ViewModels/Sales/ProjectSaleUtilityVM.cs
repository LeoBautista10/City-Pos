using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class ProjectSaleUtilityVM
    {
        public int Id { get; set; }
        public string Sale { get; set; }
        public string Customer { get; set; }
        public string Seller { get; set; }
        public DateTime Date { get; set; }
        public decimal Total_Project { get; set; }
        public decimal? Total_DW { get; set; }
        public decimal? Total_PIL { get; set; }
        public decimal? Profit { get; set; }
        public decimal? PercentageProfit { get; set; }
        public IEnumerable<ProjectSaleUtility_DWVM> ListDW { get; set; }
        public IEnumerable<ProjectSaleUtility_PILVM> ListPIL { get; set; }


        public ProjectSaleUtilityVM(Model.Sale s)
        {
            this.Id = s.Id;
            this.Sale = string.Format("{0}{1}"
                ,s.Company.CompanyStartFolio.PrefixSale
                ,s.Folio
                );
            this.Customer = string.Format("{0}{1}"
                ,s.Customer.Code
                ,s.Customer.Name
                );
            this.Seller = s.User_Created_User.FullName;
            this.Date = s.Created_Date;
            this.Total_Project = s.Sale_ProjectConcept.Sum(a => a.Sale_ProjectConceptItem.Sum(b => b.Quantity * b.UnitPrice));
        }

        public ProjectSaleUtilityVM() { }
    }
}