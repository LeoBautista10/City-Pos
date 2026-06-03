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
    public class ANP_EngineeringVM /*: IValidatableObject*/
    {
        public int? Id { get; set; }
        public string FolioTooling { get; set; }
        public string Observation { get; set; }
        public ANP_EngineeringVM() { }
        public ANP_EngineeringVM(ANP a)
        {
            this.Id= a.ANP_Engineering.Select(x => x.Id).FirstOrDefault();
            this.FolioTooling= a.ANP_Engineering.Select(x => x.FolioTooling).FirstOrDefault();
            this.Observation= a.ANP_Engineering.Select(x => x.Observation).FirstOrDefault();
        }
        //public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        //{
        //    var validator = new ANP_EngineeringVMValidator();
        //    var result = validator.Validate(this);
        //    return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        //}
    }
}