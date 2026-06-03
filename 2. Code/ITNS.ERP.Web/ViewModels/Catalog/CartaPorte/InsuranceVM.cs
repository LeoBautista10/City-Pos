using ITNS.ERP.Web.Validations.Catalog.CartaPorte;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.CartaPorte
{
    public class InsuranceVM: IValidatableObject
    {
        public int? Id { get; set; }
        public string AseguraCarga { get; set; }
        public string PolizaCarga { get; set; }
        public string AseguraRespCivil { get; set; }
        public string PolizaRespCivil { get; set; }
        public string AseguraMedAmbiente { get; set; }
        public string PolizaMedAmbiente { get; set; }

        public decimal? PrimaSeguro { get; set; }
        public bool Active { get; set; }


        public InsuranceVM(Model.Seguros s)
        {
            this.Id = s.Id;
            this.AseguraCarga = s.AseguraCarga;
            this.PolizaCarga = s.PolizaCarga;
            this.AseguraRespCivil = s.AseguraRespCivil;
            this.PolizaRespCivil = s.PolizaRespCivil;
            this.AseguraMedAmbiente = s.AseguraMedAmbiente;
            this.PolizaMedAmbiente = s.PolizaMedAmbiente;

            this.PrimaSeguro = s.PrimaSeguro;
            this.Active = s.Active;

        }
        public InsuranceVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            return new InsuranceVMValidator()
                                                  .Validate(this)
                                                  .Errors.Select(item =>
                                                   new ValidationResult(item.ErrorMessage,
                                                   new[] { item.PropertyName })
                                                   );


        }
    }
}