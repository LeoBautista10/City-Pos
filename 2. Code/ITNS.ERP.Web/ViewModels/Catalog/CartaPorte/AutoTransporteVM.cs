using ITNS.ERP.Web.Validations.Catalog.CartaPorte;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.CartaPorte
{
    public class AutoTransporteVM: IValidatableObject
    {
        public int? Id { get; set; }
        public int? Sys_SAT_CPorte_TipoPermisoId { get; set; }
        public string TipoPermiso { get; set; }
        public string NumPermiso { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

       public AutoTransporteVM(Model.AutoTransporte aut) 
        {
            this.Id = aut.Id;
            this.Sys_SAT_CPorte_TipoPermisoId = aut.Sys_SAT_CPorte_TipoPermisoId_FK;
            this.TipoPermiso =string.Format("{0} | {1}", aut.SAT_CPorte_TipoPermiso?.Code, aut.SAT_CPorte_TipoPermiso?.Description);
            this.NumPermiso = aut.NumPermiso;
            this.Description = aut.Description;
            this.Active = aut.Active;

        }
        public AutoTransporteVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            return new AutoTransporteVMValidator()
                                                  .Validate(this)
                                                  .Errors.Select(item =>
                                                   new ValidationResult(item.ErrorMessage,
                                                   new[] { item.PropertyName })
                                                   );
                
            
        }
    }
}