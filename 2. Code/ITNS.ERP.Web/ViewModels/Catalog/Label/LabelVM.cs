using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; 
using System.Linq;
using System.Web.Mvc; 

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class LabelVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Template { get; set; } 
        public string Description { get; set; } 

        [AllowHtml]
        public string Body { get; set; }

        public int Heigth { get; set; }
        public int Width { get; set; }
        public int MarginX { get; set; }
        public int MarginY { get; set; }

        public bool Active { get; set; }

        public LabelVM(Label_Desing nt)
        {
            this.Id = nt.Id;
            this.Template = nt.TemplateName;
            this.Description = nt.Description;
            this.Body = nt.Body;
            this.Heigth = nt.Heigth;
            this.Width = nt.Width;
            this.MarginX = nt.MarginX;
            this.MarginY = nt.MarginY;
            this.Active = nt.Active;
        }

        public LabelVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new LabelVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}