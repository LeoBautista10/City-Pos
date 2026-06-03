using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreLesPagoCargaVM 
	{
		public int Id { get; set; }

		public LesPagoTipoOperacion TipoOperacion { get; set; }
		public LesPagoEstatus Estatus { get; set; }
		public int RegistrosTotales { get; set; }
		public bool Activo { get; set; }
		public bool Procesada { get; set; } = false;
		public string Avance { get; set; }

		public int Created_User { get; set; }
		public DateTime Created_Date { get; set; }
		public int? Modified_User { get; set; }
		public DateTime? Modified_Date { get; set; }

		public DateTime? FechaInicial { get; set; }
		public DateTime? FechaFinal { get; set; }

		public CreLesPagoCargaVM() { }

		public CreLesPagoCargaVM(CreLesPagoCarga m) 
		{
			Id = m.Id;
			Activo = m.Activo;
			TipoOperacion = m.TipoOperacion;
			Estatus = m.Estatus;
			RegistrosTotales = m.RegistrosTotales;
			Created_Date = m.Created_Date;
			Created_User = m.Created_User;
		}


		public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
		{ 
			var validator = new CreLesPagoCargaVMValidator(); 
			var result = validator.Validate(this); 
			return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
		} 
		}

}
