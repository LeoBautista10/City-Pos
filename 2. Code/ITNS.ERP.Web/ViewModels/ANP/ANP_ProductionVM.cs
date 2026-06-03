using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.RequestQuotations;
using ITNS.ERP.Web.ViewModels.SampleApplication;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace ITNS.ERP.Web.ViewModels
{
    public class ANP_ProductionVM /*: IValidatableObject*/
    {
        public int? Id { get; set; }
        public bool Production_Drawing { get; set; }
        public bool Produiction_Suaje { get; set; }
        public string Observation { get; set; }
        public ANP_ProductionVM() { }
        public ANP_ProductionVM(ANP a)
        {
            this.Id = a.ANP_Production.Select(x => x.Id).FirstOrDefault();
            this.Production_Drawing= a.ANP_Production.Select(x => x.Production_Drawing).FirstOrDefault();
            this.Produiction_Suaje= a.ANP_Production.Select(x => x.Produiction_Suaje).FirstOrDefault();
            this.Observation= a.ANP_Production.Select(x => x.Observation).FirstOrDefault();
        }
        //public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        //{
        //    var validator = new ANP_ProductionVMValidator();
        //    var result = validator.Validate(this);
        //    return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        //}
    }
}