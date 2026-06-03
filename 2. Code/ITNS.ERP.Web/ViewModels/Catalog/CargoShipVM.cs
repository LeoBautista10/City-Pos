using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CargoShipVM : GenericCatalogVM, IValidatableObject
    {
        

        public bool TypeTransport { get; set; }


        public CargoShipVM(CargoShip CS)
        {
            this.Id = CS.Id;
            this.Code = CS.Code;
            this.Name = CS.Name;
            this.TypeTransport = CS.TypeTransport;
            this.Description = CS.Description;
            this.Active = CS.Active;
        }
        public CargoShipVM()
        {

        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CargoShipVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}