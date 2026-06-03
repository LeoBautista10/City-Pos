using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.KPIS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.KPIS
{
    public class KPIS_ParametersVM: IValidatableObject
    {
        public int? Id { get; set; }
        public int? AreaId { get; set; }
        public string Area { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int? Cat_CompanyId { get; set; }
        public int? Year { get; set; }
        public int? Cat_IndicatorId { get; set; }
        public string Indicator { get; set; }
        public string UM { get; set; }
        public bool AscendingCalculation { get; set; }
        public List<KPIS_ParametersItemsVM> KPIS_ParametersItems { get; set; }

        public decimal? Value1 { get; set; }
        public decimal? Value2 { get; set; }
        
        public int? EndMonthWithValue { get; set; }

        public bool Closed { get; set; }


        public KPIS_ParametersVM(KPIS_Parameters parameters)
        {
            this.Code = parameters.Indicators.Code;
            this.Name = parameters.Indicators.Name;
            this.Id = parameters.Id;
            this.Cat_CompanyId = parameters.Cat_CompanyId_FK;
            this.Year = parameters.Year;
            this.Cat_IndicatorId = parameters.Cat_IndicatorId_FK;
            this.Indicator = string.Format("{0} | {1}", parameters.Indicators.Code, parameters.Indicators.Name);
            this.AscendingCalculation = parameters.Indicators.AscendingCalculation;
            this.UM = parameters.Indicators.UnitMeasurement;
            this.AreaId = parameters.Indicators.KPIS_AreasId_FK;
            this.Area = parameters.Indicators.KPIS_Areas.Name;
            this.Value1 = parameters.Indicators.GreenValue;
            this.Value2 = parameters.Indicators.YellowValue;
            this.Closed = parameters.Closed;


            if (parameters.KPIS_ParametersItems != null)
            {
                List<KPIS_ParametersItemsVM> lst = new List<KPIS_ParametersItemsVM>();
                foreach (var parameter in parameters.KPIS_ParametersItems.Where(a => a.ParameterOrValue))
                {
                    decimal CantObjetive = parameters.KPIS_ParametersItems.Where(a => a.Month ==parameter.Month && a.ParameterOrValue).FirstOrDefault().Value.Value;
                    lst.Add(new KPIS_ParametersItemsVM(parameter,CantObjetive));
                }
                this.KPIS_ParametersItems = lst;

                var MonthWithvalue = parameters.KPIS_ParametersItems.Where(a => !a.ParameterOrValue).OrderBy(a=>a.Month);

                foreach(var month in MonthWithvalue)
                {
                    if(month.Value == null || month.Value == 0)
                    {
                        this.EndMonthWithValue = month.Month;
                        break;
                    }
                }
                
            }

        }
        public KPIS_ParametersVM(){ }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new KPIS_ParametersVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}
 