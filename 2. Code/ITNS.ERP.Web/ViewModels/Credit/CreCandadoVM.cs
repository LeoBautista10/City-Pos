using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreCandadoVM : IValidatableObject
{
	public int Id { get; set; }

	public string Nombre { get; set; }
	public string Descripcion { get; set; }
	public TipoCel SistemaOperativo { get; set; }
	public bool QR { get; set; }
	public string QRImagen { get; set; }
	public bool Activo { get; set; }

	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }

	public bool API { get; set; }
	public VinculacionCandado? Vinculacion { get; set; }

	public CreCandadoVM() { }

	public CreCandadoVM(CreCandado m)
	{
		this.Id = m.Id;

		this.Nombre = m.Nombre;
		this.Descripcion = m.Descripcion;
		this.QR = m.QR;
		this.QRImagen = m.QRImagen;
		this.SistemaOperativo = m.SistemaOperativo;
		this.Activo = m.Activo;

		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;

		this.Vinculacion = m.Vinculacion;
		this.API = m.API;
	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreCandadoVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
