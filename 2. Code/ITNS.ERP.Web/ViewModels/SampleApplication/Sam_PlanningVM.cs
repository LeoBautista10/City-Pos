using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.SampleApplication;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace ITNS.ERP.Web.ViewModels.SampleApplication
{
    public class Sam_PlanningVM : IValidatableObject
    {
        public int MaterialId { get; set; }
        public string Material { get; set; }
        public bool? InStock { get; set; }
        public DateTime? DateScheduled { get; set; }
        public DateTime? DateReceived { get; set; }

        public Sam_PlanningVM(SampleApplicationMaterial sam)
        {
            this.MaterialId = sam.ArticleId_FK;
            this.Material = string.Format("{0}|{1}", sam.Article.Code, sam.Article.Name);
            this.InStock = sam.InStock;
            this.DateScheduled = sam.DateScheduled;
            this.DateReceived = sam.DateReceived;
        }

        public Sam_PlanningVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new PlanningVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}