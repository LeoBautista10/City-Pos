using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreCelFotosVM: IValidatableObject
{
	public int Id { get; set; }	
	public string Nombre { get; set; }
	public string FotoPath { get; set; }
	public bool Activo { get; set; }
	public DateTime FechaAlta { get; set; }
	public DateTime FechaUltimaModificacion { get; set; }
	public int DispositivoId_FK { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }

	public CreCelFotosVM() { }

	public CreCelFotosVM(CreCelFotos m)
	{
		this.Id = m.Id;
		this.Nombre = m.Nombre;
		this.FotoPath = m.FotoPath;
		this.Activo = m.Activo;
		this.FechaAlta = m.FechaAlta;
		this.FechaUltimaModificacion = m.FechaUltimaModificacion;
		this.DispositivoId_FK = m.DispositivoId_FK;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreCelFotosVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
