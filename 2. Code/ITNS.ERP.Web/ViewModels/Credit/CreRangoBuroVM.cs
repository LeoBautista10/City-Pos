using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreRangoBuroVM: IValidatableObject
{
	public int Id { get; set; }
	public string Nombre { get; set; }
	public double CalifMin { get; set; }
	public double CalifMax { get; set; }
	public decimal MaxCredito { get; set; }
	public int ProductoId_FK { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }
	public decimal? Profit { get; set; } = 0;
	public decimal? Interest { get; set; } = 0;
	public CreRangoBuroVM() { }

	public CreRangoBuroVM(CreRangoBuro m)
	{
		this.Id = m.Id;
		this.Nombre = m.Nombre;
		this.CalifMin = m.CalifMin;
		this.CalifMax = m.CalifMax;
		this.MaxCredito = m.MaxCredito;
		this.Profit = m.Profit;
		this.Interest = m.Interest;
		this.ProductoId_FK = m.ProductoId_FK;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreProdRangoBuroVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
