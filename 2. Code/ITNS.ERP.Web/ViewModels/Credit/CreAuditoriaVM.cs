using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Validations.Credit;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreAuditoriaVM : IValidatableObject
    {
        public int Id { get; set; }
        public string NameScript{ get; set; }
        public string NameTable { get; set; }
        public TipoScriptAuditoria TypeScript { get; set; }
        public string ScriptSQL { get; set; }
        public DateTime CreateDate { get; set; }

        public bool Create { get; set; }
        public List<string> Campos { get; set; }
        public List<SelectListItem> ListaCampos { get; set; }

        public CreAuditoriaVM(CreAuditoriaScripts Auditoria)
        {
            Id = Auditoria.Id;
            NameScript = Auditoria.NombreScript;
            NameTable = Auditoria.NombreTabla;
            TypeScript = Auditoria.TipoScriptAuditoria;
            ScriptSQL = Auditoria.ScriptSQL;
            CreateDate = Auditoria.Created_Date;
            Create = this.Create;
            Campos = Auditoria.Campos?.Split(',').Select(c => c.Trim()).ToList();
        }
        public CreAuditoriaVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CreAuditoriaVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}