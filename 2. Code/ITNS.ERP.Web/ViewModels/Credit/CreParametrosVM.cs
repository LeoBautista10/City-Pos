using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreParametrosVM: IValidatableObject
{
	public int Id { get; set; }
	public string Categoria { get; set; }
	public string Nombre { get; set; }
	public string Descripcion { get; set; }
	[AllowHtml]
	public string Valor { get; set; }
	public string ValorMinimo { get; set; }
	public string ValorMaximo { get; set; }
	public string Tipo { get; set; } = "string";
	public int CantidadDecimales { get; set; } = 0;
	public bool Activo { get; set;  }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }
	public string Created_User_Name { get; set; }
	public string Modified_User_Name { get; set; }

		public CreParametrosVM() {
		Tipo = "string";
		CantidadDecimales = 0;
	}

	public CreParametrosVM(CreParametros m)
	{
		this.Id = m.Id;
		this.Categoria = m.Categoria;
		this.Nombre = m.Nombre;
		this.Descripcion = m.Descripcion;
		this.Tipo = m.Tipo;
		this.CantidadDecimales = m.CantidadDecimales;
		this.Valor = m.Valor;
		this.ValorMinimo = m.ValorMinimo;
		this.ValorMaximo = m.ValorMaximo;
		this.Activo = m.Activo;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreParametrosVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
