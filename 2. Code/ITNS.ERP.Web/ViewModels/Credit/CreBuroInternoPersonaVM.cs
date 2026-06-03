using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreBuroInternoPersonaVM : IValidatableObject
	{
		public int Id { get; set; }
		public DateTime Ingreso { get; set; }
		public DateTime? Liberacion { get; set; }
		public TipoBloqueoPersona TipoBloqueo { get; set; }
		public TipoEstatusBuroPersona EstatusBuro { get; set; }
		public int UserIngreso { get; set; }
		public string ComentarioIngreso { get; set; }
		public int? UserLiberacion { get; set; }
		public string ComentarioLiberacion { get; set; }
		public int ClienteId_FK { get; set; }
		public int Created_User { get; set; }
		public DateTime Created_Date { get; set; }
		public int? Modified_User { get; set; }
		public DateTime? Modified_Date { get; set; }
		public string Nombre { get; private set; }
		public string CURP { get; private set; }

		public string FechaIngreso { get; private set; }
		public string FechaSalida { get; private set; }

		public CreBuroInternoPersonaVM() { }

		public CreBuroInternoPersonaVM(CreBuroInternoPersona m)
		{
			this.Id = m.Id;
			this.Ingreso = m.Ingreso;
			this.Liberacion = m.Liberacion;
			this.TipoBloqueo = m.TipoBloqueo;
			this.EstatusBuro = m.EstatusBuro;
			this.UserIngreso = m.UserIngreso;
			this.ComentarioIngreso = m.ComentarioIngreso;
			this.Liberacion = m.Liberacion;// == null? new DateTime(1900, 1, 1, 0, 0 ,0) : m.Liberacion;
			this.UserLiberacion = m.UserLiberacion;
			this.ComentarioLiberacion = m.ComentarioLiberacion;
			this.ClienteId_FK = m.ClienteId_FK;
			this.Created_User = m.Created_User;
			this.Created_Date = m.Created_Date;
			this.Modified_User = m.Modified_User;
			this.Modified_Date = m.Modified_Date;
			this.Nombre = string.Format("{0} {1} {2}", m.Cliente.Nombre, string.IsNullOrEmpty(m.Cliente.ApPaterno) ? string.Empty : m.Cliente.ApPaterno, string.IsNullOrEmpty(m.Cliente.ApMaterno) ? string.Empty : m.Cliente.ApMaterno);
			this.CURP = m.Cliente.CURP;
			this.FechaIngreso = m.Ingreso == null? string.Empty : m.Ingreso.ToString("dd/MM/yyyy");
			this.FechaSalida = m.Liberacion == null ? string.Empty : Convert.ToDateTime(m.Liberacion).ToString("dd/MM/yyyy");
		}

		public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
		{
			var validator = new CreBuroInternoPersonaVMValidator();
			var result = validator.Validate(this);
			return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
		}
	}

}