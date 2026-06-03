using ITNS.ERP.Web.Validations.Catalog.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Services
{
    public class TypeOfTransportVM: GenericCatalogVM, IValidatableObject
    {
        public bool ReservationRequired { get; set; } = false;

        public TypeOfTransportVM(Model.TypeOfTransport et) {
            this.Id = et.Id;
            this.Code = et.Code;
            this.Name = et.Name;
            this.Description = et.Description;
            this.Active = et.Active;
            this.ReservationRequired = et.ReservationRequired;
        }

        public TypeOfTransportVM() { }

        public new IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new TypeOfTransportVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}