using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.KPIS
{
    public class KPIS_ParametersItemsVM
    {
        public int? Id { get; set; }
        public int? KPIS_ParametersId { get; set; }
        public int? Month { get; set; }
        public decimal? Value { get; set; }
        public string AbbreviateValue { get; set; } 
        public bool? ParameterOrValue { get; set; } //True=Paramter False=value
        public int? Color { get; set; }  //1=verde,2=amarillo,3=rojo
        public bool? ClosingHere { get; set; } 
        public decimal? PercentageComplete { get; set; }
        public decimal? PercentageCal { get; set; }
        public decimal? CantObjetive { get; set; }
        public string AbbreviateCantObjetive { get; set; }
        public bool AscendingCalculation { get; set; }
        public bool Closed { get; set; }
        public decimal? FinalBalance_CXC { get; set; }
        public decimal? FinalBalance_CXP { get; set; }
        public decimal InitBalanceCXC { get; set; }
        public decimal InitBalanceCXP { get; set; }

        public KPIS_ParametersItemsVM(Model.KPIS_ParametersItems P, decimal CantObjetive) 
        {
            this.Id = P.Id;
            this.KPIS_ParametersId = P.KPIS_ParametersId_FK;
            this.Month = P.Month;
            this.ParameterOrValue = P.ParameterOrValue;
            this.Color = P.Color;
            this.Value = P.Value;
            this.AbbreviateValue = Helpers.Utilities.AbbreviateNumber(P.Value);
            this.PercentageComplete = P.PercentageComplete;
            this.CantObjetive = CantObjetive;
            this.AbbreviateCantObjetive = Helpers.Utilities.AbbreviateNumber(CantObjetive);
            this.Closed = P.Closed;
        }
        public KPIS_ParametersItemsVM() { }
    }
}