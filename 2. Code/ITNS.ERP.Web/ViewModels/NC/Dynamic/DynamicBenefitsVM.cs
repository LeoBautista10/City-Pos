using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Validations.NC;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.NC.Dynamic
{
    public class DynamicBenefitsVM : IValidatableObject
    {
        public int Id { get; set; }
        public string NomConvenio { get; set; }
        public int ConvenioId { get; set; }

        public string NomSocio { get; set; }
        public int SocioId { get; set; }
        public int DinamicoId { get; set; }

        public int? Valor { get; set; }
        public int? Enganche { get; set; }
        public int? Intereses { get; set; }
        public DynamicBenefitsVM() { }
        public DynamicBenefitsVM(Cre_DinamicoBeneficios DinamicoBeneficios)
        {
            this.Id = DinamicoBeneficios.Id;

            this.ConvenioId = DinamicoBeneficios.Cre_Dinamico.Cre_ConvenioId_FK;
            this.NomConvenio = DinamicoBeneficios.Cre_Dinamico.Cre_Convenio.Name;

            this.SocioId = DinamicoBeneficios.Cre_Dinamico.Cre_SocioId_FK;
            this.NomSocio = DinamicoBeneficios.Cre_Dinamico.Cre_Socio.Name;

            this.DinamicoId = DinamicoBeneficios.Cre_Dinamico_FK;

            this.Valor = DinamicoBeneficios.Valor;
            this.Enganche = DinamicoBeneficios.Enganche;
            this.Intereses = DinamicoBeneficios.Intereses;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DynamicBenefitsVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }


    }

}