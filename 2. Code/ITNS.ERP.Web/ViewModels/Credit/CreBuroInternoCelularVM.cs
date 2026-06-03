using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{

	public class CreBuroInternoCelularVM : IValidatableObject
	{
		public int Id { get; set; }
		public string NumCelular { get; set; }
		public string Tipo { get; set; }
		public string Marca { get; set; }
		public string Modelo { get; set; }
		public string IMEI1 { get; set; }
		public string IMEI2 { get; set; }
		public DateTime Ingreso { get; set; }
		public DateTime Liberacion { get; set; }
		public TipoBloqueoCelular TipoBloqueo { get; set; }
		public TipoEstatusBuroCelular EstatusBuro { get; set; }
		public int UserIngreso { get; set; }
		public string ComentarioIngreso { get; set; }
		public int UserLiberacion { get; set; }
		public string ComentarioLiberacion { get; set; }
		public int ClienteId_FK { get; set; }
		public int Created_User { get; set; }
		public DateTime Created_Date { get; set; }
		public int? Modified_User { get; set; }
		public DateTime? Modified_Date { get; set; }
		public string FechaIngreso { get; private set; }
		public string FechaSalida { get; private set; }

		public CreBuroInternoCelularVM() { }

		public CreBuroInternoCelularVM(CreBuroInternoCelular m)
		{
			this.Id = m.Id;
			this.NumCelular = m.NumCelular;
			this.Tipo = m.Tipo;
			this.Marca = m.Marca;
			this.Modelo = m.Modelo;
			this.IMEI1 = m.IMEI1;
			this.IMEI2 = m.IMEI2;
			this.Ingreso = m.Ingreso;
			if (m.Liberacion != null) {
				this.Liberacion = Convert.ToDateTime(m.Liberacion);
			}
			this.TipoBloqueo = m.TipoBloqueo;
			this.EstatusBuro = m.EstatusBuro;
			this.UserIngreso = m.UserIngreso;
			this.ComentarioIngreso = m.ComentarioIngreso;
			if (m.UserLiberacion != null) {
				this.UserLiberacion = Convert.ToInt32(m.UserLiberacion);
			}
			this.ComentarioLiberacion = m.ComentarioLiberacion;
			if (m.ClienteId_FK != null) {
				this.ClienteId_FK = Convert.ToInt32(m.ClienteId_FK);
			}
			this.Created_User = m.Created_User;
			this.Created_Date = m.Created_Date;
			this.Modified_User = m.Modified_User;
			this.Modified_Date = m.Modified_Date;
				this.FechaIngreso = m.Ingreso == null ? string.Empty : m.Ingreso.ToString("dd/MM/yyyy");
				this.FechaSalida = m.Liberacion == null ? string.Empty : Convert.ToDateTime(m.Liberacion).ToString("dd/MM/yyyy");
			}

		public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		var validator = new CreBuroInternoCelularVMValidator();
		var result = validator.Validate(this);
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
	}
}


}
