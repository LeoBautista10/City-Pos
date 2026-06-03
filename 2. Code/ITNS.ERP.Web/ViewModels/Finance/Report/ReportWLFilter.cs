using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class ReportWLFilter
    {
        public ReportWLFilter()
        {
            ReportWL = new List<Finance.ReportWL>();
            ReportWLPP = new List<Finance.ReportWL>();
            ReportWLBank = new List<Finance.ReportWL>();
            EndDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(1).AddDays(-1); 
        }

        
        public DateTime EndDate { get; set; } 
        public decimal ExchangeRate { get; set; }
        public int Currency { get; set; }


        public decimal Win_C { get; set; }
        public decimal Lost_C { get; set; }
        public decimal Win_P { get; set; }
        public decimal Lost_P { get; set; }

        #region Bank
        public decimal Bank  { get; set; }
        public decimal Bank_MXN { get; set; }
        public decimal BANK_PreClosed { get; set; }
        public decimal BANK_Closed { get; set; }
        public decimal BANK_Revaluation { get; set; }
        #endregion

        #region Client
        public decimal Client { get; set; }
        public decimal Client_MXN { get; set; }
        public decimal Client_PreClosed { get; set; }
        public decimal Client_Closed { get; set; }
        public decimal Client_Revaluation { get; set; }
        #endregion

        #region Prov
        public decimal Prov { get; set; }
        public decimal Prov_MXN { get; set; }
        public decimal Prov_PreClosed { get; set; }
        public decimal Prov_Closed { get; set; }
        public decimal Prov_Revaluation { get; set; }
        #endregion

        public List<ReportWL> ReportWL { get; set; }
        public List<ReportWL> ReportWLPP { get; set; }
        public List<ReportWL> ReportWLBank { get; set; }
    }
}