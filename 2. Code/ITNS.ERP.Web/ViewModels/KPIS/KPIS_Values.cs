using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.KPIS
{
    public class KPIS_Values:KPIS_ParametersVM
    {
        public KPIS_Values(Model.KPIS_Parameters parameters) 
        {
            this.Code = parameters.Indicators.Code;
            this.Name = parameters.Indicators.Name;
            this.Id = parameters.Id;
            this.Cat_CompanyId = parameters.Cat_CompanyId_FK;
            this.Year = parameters.Year;
            this.Cat_IndicatorId = parameters.Cat_IndicatorId_FK;
            this.Indicator = string.Format("{0} || {1}", parameters.Indicators.Code, parameters.Indicators.Name);
            this.UM = parameters.Indicators.UnitMeasurement;
             this.AreaId = parameters.Indicators.KPIS_AreasId_FK;
            this.Area = parameters.Indicators.KPIS_Areas.Name;
            this.Value1 = parameters.Indicators.GreenValue;
            this.Value2 = parameters.Indicators.YellowValue;
            this.AscendingCalculation = parameters.Indicators.AscendingCalculation;
            

            if (parameters.KPIS_ParametersItems != null)
            {
                List<KPIS_ParametersItemsVM> lst = new List<KPIS_ParametersItemsVM>();
                foreach (var parameter in parameters.KPIS_ParametersItems.Where(a => !a.ParameterOrValue))
                {
                    decimal CantObjetive = parameters.KPIS_ParametersItems.Where(a => a.Month == parameter.Month && a.ParameterOrValue).FirstOrDefault().Value.Value;
                    lst.Add(new KPIS_ParametersItemsVM(parameter,CantObjetive));
                }

                this.KPIS_ParametersItems = lst;

            }
        }
        public KPIS_Values() { }
    }
}