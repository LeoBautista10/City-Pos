using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class IndicatorsVM : GenericCatalogVM, IValidatableObject
    {

        public string UnitMeasurement { get; set; }
        public decimal? GreenValue { get; set; }
        public decimal? YellowValue { get; set; }
        public bool AscendingCalculation { get; set; }
        public int? AreaId { get; set; }
        public string Area { get; set; }
    
        public IndicatorsVM(Indicators i)
        {
            this.Id = i.Id;
            this.Code = i.Code;
            this.Name = i.Name;
            this.Description = i.Description;
            this.UnitMeasurement = i.UnitMeasurement;
            this.GreenValue = i.GreenValue;
            this.YellowValue = i.YellowValue;            
            this.Active = i.Active;
            this.AscendingCalculation = i.AscendingCalculation;
            this.AreaId = i.KPIS_AreasId_FK;
            this.Area = i.KPIS_Areas.Name;
        }

        public IndicatorsVM()
        {

        }


        public new IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new IndicatorsVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}