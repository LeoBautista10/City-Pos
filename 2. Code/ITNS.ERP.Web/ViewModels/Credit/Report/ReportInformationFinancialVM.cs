using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Credit.Report
{
    public class ReportInformationFinancialVM
    {
        public Dictionary<string, List<Model.CreCredito>> CreditosPorMes { get; set; }

        public ReportInformationFinancialVM(List<Model.CreCredito> creditos)
        {
            CreditosPorMes = creditos
                .GroupBy(c => c.Created_Date.ToString("yyyy-MM")) 
                .ToDictionary(g => g.Key, g => g.ToList());
        }
    }
}
