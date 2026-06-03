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
    public class DynamicCreditPointsVM : IValidatableObject
    {
        public int Id { get; set; }

        public string NomConvenio { get; set; }
        public int ConvenioId { get; set; }

        public string NomSocio { get; set; }
        public int SocioId { get; set; }

        public int DinamicoId { get; set; }

        public string CalificacionCredito { get; set; }
        public int? Puntos { get; set; }
        public DynamicCreditPointsVM(){ }
        public DynamicCreditPointsVM(Cre_DinamicoPuntosCreditos DinamicoPuntosCreditos)
        {
            this.Id = DinamicoPuntosCreditos.Id;

            this.ConvenioId = DinamicoPuntosCreditos.Cre_Dinamico.Cre_ConvenioId_FK;
            this.NomConvenio = DinamicoPuntosCreditos.Cre_Dinamico.Cre_Convenio.Name;

            this.SocioId = DinamicoPuntosCreditos.Cre_Dinamico.Cre_SocioId_FK;
            this.NomSocio = DinamicoPuntosCreditos.Cre_Dinamico.Cre_Socio.Name;

            this.DinamicoId = DinamicoPuntosCreditos.Cre_Dinamico_FK;


            this.CalificacionCredito = Utilities.GetDisplayName(DinamicoPuntosCreditos.CalificacionCredito);
            this.Puntos = DinamicoPuntosCreditos.Puntos;
        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new DynamicCreditPointsVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}