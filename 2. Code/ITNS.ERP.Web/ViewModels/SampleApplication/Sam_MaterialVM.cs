using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.SampleApplication;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.SampleApplication
{
    public class Sam_MaterialVM : IValidatableObject
    {
        public int MaterialId { get; set; }
        public string Material { get; set; }
        public string BatchOfMaterial { get; set; }
        public decimal? ConsumedAmount { get; set; }
        public string Observation { get; set; }

        //anp

        public string Code { get; set; }
        public string MaterialName { get; set; }

        public Sam_MaterialVM(SampleApplicationMaterial sam)
        {
            this.MaterialId = sam.ArticleId_FK;
            this.Material = string.Format("{0}|{1}", sam.Article.Code, sam.Article.Name);
            this.BatchOfMaterial = sam.BatchOfMaterial;
            this.ConsumedAmount = sam.ConsumedAmount;
            this.Observation = sam.Observation;

            this.Code = sam.Article.Code;
            this.MaterialName = sam.Article.Name;
        }

        public Sam_MaterialVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new MaterialVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}