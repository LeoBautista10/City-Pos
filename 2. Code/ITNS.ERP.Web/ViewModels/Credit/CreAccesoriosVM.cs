using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreAccesoriosVM: IValidatableObject
{
	public int Id { get; set; }
	public int InventarioId_FK { get; set; }
	public decimal CostoOriginal { get; set; }
	public decimal PrecioOriginal { get; set; }
	public bool Evaluacion { get; set; }
	public int CreditoId_FK { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }

	public CreAccesoriosVM() { }

	public CreAccesoriosVM(CreAccesorios m)
	{
		this.Id = m.Id;
		this.InventarioId_FK = m.InventarioId_FK;
		this.CostoOriginal = m.CostoOriginal;
		this.PrecioOriginal = m.PrecioOriginal;
		this.Evaluacion = m.Evaluacion;
		this.CreditoId_FK = m.CreditoId_FK;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreAccesoriosVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
