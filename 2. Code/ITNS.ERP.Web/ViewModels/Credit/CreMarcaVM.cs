using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreMarcaVM : IValidatableObject
{
	public int Id { get; set; }

	public string Nombre { get; set; }
	public bool Activo { get; set; }

	public List<CreArticuloVM> Articulos { get; set; }

	public bool Selected { get; set; } = false;

	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }

	public CreMarcaVM() {
		this.Articulos = new List<CreArticuloVM>();
	}

	public CreMarcaVM(CreMarca m)
	{
		this.Id = m.Id;

		this.Nombre = m.Nombre;
		this.Activo = m.Activo;
		if (m.Articulos != null)
        {
			if (this.Articulos == null)
			{
				this.Articulos = new List<CreArticuloVM>();
			}
			foreach (var item in m.Articulos)
            {
				this.Articulos.Add(new CreArticuloVM(item));
			}
		}

		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreMarcaVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
