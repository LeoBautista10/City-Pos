using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Validations.NC;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.NC.Dynamic
{
    public class DynamicClientWeightingVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public decimal? Ponderacion { get; set; }
        public decimal TotalPonderacion { get; set; }
        public DynamicClientWeightingVM() { }
        public DynamicClientWeightingVM(Cre_DinamicoPonderacionCliente DinamicoPonderacionCliente)
        {
            this.Id = DinamicoPonderacionCliente.Id;

            this.Tipo = Utilities.GetDisplayName(DinamicoPonderacionCliente.Tipo);
            this.Ponderacion = DinamicoPonderacionCliente.Ponderacion;
        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DynamicClientWeightingVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}