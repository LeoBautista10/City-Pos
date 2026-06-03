using ITNS.ERP.Web.Validations.Catalog.CartaPorte;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace ITNS.ERP.Web.ViewModels.Catalog.CartaPorte
{
    public class RemolquesVM : IValidatableObject
    {
        
        public int? Id { get; set; }
        public int? Sys_SubTipoRemolqueId { get; set; }
        public string Sys_SubtipoRemolque { get; set; }
        public string Placa { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public RemolquesVM(Model.Remolques r)
        {
            this.Id = r.Id;
            this.Sys_SubTipoRemolqueId = r.Sys_SubTipoRemolqueId_Fk;
            this.Sys_SubtipoRemolque = string.Format("{0} || {1}", r.SAT_CPorte_SubTipoRemolque.Code, r.SAT_CPorte_SubTipoRemolque.Description);
            this.Placa = r.Placa;
            this.Description = r.Description;
            this.Active = r.Active;


        }
        public RemolquesVM()
        {

        }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            return new RemolquesVMValidator()
                                                  .Validate(this)
                                                  .Errors.Select(item =>
                                                   new ValidationResult(item.ErrorMessage,
                                                   new[] { item.PropertyName })
                                                   );


        }

    }
}