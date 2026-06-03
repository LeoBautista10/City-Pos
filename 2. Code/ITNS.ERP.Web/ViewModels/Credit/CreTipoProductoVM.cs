using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreTipoProductoVM: IValidatableObject
{
	public int Id { get; set; }
	public string Codigo { get; set; }
	public string Nombre { get; set; }
	public string Descripcion { get; set;  }
    public bool Activo { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }
	public List<CreTipoProductoCaracteristicasVM> Caracteristicas { get; set; } = new List<CreTipoProductoCaracteristicasVM>();


	public CreTipoProductoVM() { 
		this.Caracteristicas = new List<CreTipoProductoCaracteristicasVM>();
	}

	public CreTipoProductoVM(CreTipoProducto m)
	{
		this.Id = m.Id;
		this.Codigo = m.Codigo;
		this.Activo = m.Activo;
		this.Nombre = m.Nombre;
		this.Descripcion = m.Descripcion;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreTipoProductoVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
