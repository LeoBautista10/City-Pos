using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CrePagoAmortizacionVM: IValidatableObject
{
	public int Id { get; set; }
	public DateTime FechaPago { get; set; }
	public decimal MontoPago { get; set; }
	public CanalPago CanalPago { get; set; }
	public int AmortizacionId_FK { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }

	public CrePagoAmortizacionVM() { }

	public CrePagoAmortizacionVM(CrePagoAmortizacion m)
	{
		this.Id = m.Id;
		this.FechaPago = m.FechaPago;
		this.MontoPago = m.MontoPago;
		this.CanalPago = m.CanalPago;
		this.AmortizacionId_FK = m.AmortizacionId_FK;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CrePagoAmortizacionVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
