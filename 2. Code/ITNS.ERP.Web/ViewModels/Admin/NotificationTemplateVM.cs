using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Admin;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.EnterpriseServices.Internal;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Admin
{
    public class NotificationTemplateVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Template { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string SpanishLegend { get; set; }
        public string EnglishLegend { get; set; }

        [AllowHtml]
        public string Body { get; set; }


        public NotificationTemplateVM(NotificationTemplate nt)
        {
            this.Id = nt.Id;
            this.Template = nt.TemplateName;
            this.Description = nt.Description;
            this.Body = nt.Body;
            this.Subject = nt.Subject;
            this.SpanishLegend = nt.SpanishLegend ?? "";
            this.EnglishLegend = nt.EnglishLegend ?? "";
        }

        public NotificationTemplateVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new NotificationTemplateVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}