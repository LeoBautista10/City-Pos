using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.RequestQuotations;
using ITNS.ERP.Web.ViewModels.RequestQuotations;
using ITNS.ERP.Web.ViewModels.SampleApplication;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace ITNS.ERP.Web.ViewModels
{
    public class ANP_QualityVM/* : IValidatableObject*/
    {
        public int? Id { get; set; }
        public string FolioRelase { get; set; }
        public bool SpecialIndcation { get; set; }
        public bool PPAP { get; set; }
        public string Observation { get; set; }
        public ANP_QualityVM() { }
        public ANP_QualityVM(ANP a) 
        {
            this.Id = a.ANP_Quality.Select(x => x.Id).FirstOrDefault();
            this.FolioRelase = a.ANP_Quality.Select(x => x.FolioRelease).FirstOrDefault();
            this.SpecialIndcation = a.ANP_Quality.Select(x => x.SpecialInidication).FirstOrDefault();
            this.PPAP = a.ANP_Quality.Select(x => x.PPAP).FirstOrDefault();
            this.Observation = a.ANP_Quality.Select(x => x.Observation).FirstOrDefault();
        }



        //public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        //{
        //    var validator = new ANP_QualityVMValidator();
        //    var result = validator.Validate(this);
        //    return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        //}
    }
}