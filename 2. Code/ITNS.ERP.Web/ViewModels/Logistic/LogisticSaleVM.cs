using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Logistic
{
    public class LogisticSaleVM
    {
        public LogisticSaleVM() { }

        public int IdTruck { get; set; }
        public int Id { get; set; }
        public string Folio { get; set; }
        public string Customer { get; set; }
        public string Seller { get; set; }
        public string Shipto { get; set; }
        public string PrograminDate { get; set; }
        public DateTime Programin_Date { get; set; }
        public string totalKG { get; set; }
        public string Available { get; set; }
        public string Capacities { get; set; }
        public string Region { get; set; }

        public LogisticSaleVM(Model.Sale s) 
        {
            this.Id = s.Id;
            this.Folio = s.Company.CompanyStartFolio.PrefixSale + s.Folio;
            this.Customer = s.Customer.Name;
            this.Seller = s.User_Seller.FullName;
            this.Shipto = s.CustomerShipTo.FullAddres;
            this.PrograminDate = s.ProgramLoadDate ==null? s.CommitmentDate.ToShortDateString() : s.ProgramLoadDate.Value.ToShortDateString();
            this.Programin_Date = s.ProgramLoadDate == null ? s.CommitmentDate : s.ProgramLoadDate.Value;
            this.totalKG = string.Format("{0:n2}", s.SaleItem.Sum(s2 => s2.Quantity));
            this.Region = s.Warehouse.Region.Name;
        }
    }
}