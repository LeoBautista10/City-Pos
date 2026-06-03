using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreProdPlazosVM: IValidatableObject
{
	public int Id { get; set; }
	public int SemanasPlazo { get; set; }
	public bool Activo { get; set; }
	public int ProductoId_FK { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }
	public decimal? InteresOrdinarioAnual { get; set; }

	public CreProdPlazosVM() { }

	public CreProdPlazosVM(CreProdPlazos m)
	{
		this.Id = m.Id;
		this.SemanasPlazo = m.SemanasPlazo;
		this.Activo = m.Activo;
		this.ProductoId_FK = m.ProductoId_FK;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
		this.InteresOrdinarioAnual = m.InteresOrdinarioAnual;
	}

		public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreProdPlazosVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
