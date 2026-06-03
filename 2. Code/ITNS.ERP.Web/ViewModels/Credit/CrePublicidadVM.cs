using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CrePublicidadVM: IValidatableObject
{
	public int Id { get; set; }
	public string Nombre { get; set; }
	public string Descripcion { get; set; }
	public CanalPublicidad Canal { get; set; }
	public string FotoPath { get; set; }
	public bool Activo { get; set;  }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }
	public HttpPostedFileBase ArchivoImagen { get; set; }

	public CrePublicidadVM() { }

	public CrePublicidadVM(CrePublicidad m)
	{
		this.Id = m.Id;
		this.Nombre = m.Nombre;
		this.Descripcion = m.Descripcion;
		this.Canal = m.Canal;
		this.FotoPath = m.FotoPath;
		this.Activo = m.Activo;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CrePublicidadVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
