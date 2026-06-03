using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Reports
{
    public class ReportParametersItemsVM
    {
        public int ReportParameterId { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; }
        public decimal? Value { get; set; }
        public string ValueShort { get; set; }
        public bool ParameterOrValue { get; set; }
        public int? Color { get; set; }
        public decimal PercentageCal { get; set; }
        public decimal? PercentageCompleted { get; set; }
        public string UM { get; set; }

        public ReportParametersItemsVM()
        {
            
        }
    }
}