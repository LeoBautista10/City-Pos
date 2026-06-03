using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ZoneVM : IValidatableObject
    {
        public int? Id { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public bool Active { get; set; }

    public ZoneVM(Model.Zone b)
    {

        this.Id = b.Id;
        this.Code = b.Code;
        this.Name = b.Name;
        this.Description = b.Description;
        this.Active = b.Active;
    }

    public ZoneVM() { }


    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var validator = new ZoneVMValidator();
        var result = validator.Validate(this);
        return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}