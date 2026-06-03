using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreLogLlamadasVM: IValidatableObject
{
	public int Id { get; set; }
	public string PersonaContactada { get; set; }
	public string Comentarios { get; set; }
	public DateTime? CompromisoPago { get; set; }
	public int CreditoId_FK { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }
	public string AgenteCobranza { get; set; }
	public string FechaCompromisoPago 
	{ get 
		{
			return CompromisoPago == null ? "NO" : Convert.ToDateTime(CompromisoPago).ToString("dd/MM/yyyy");
		} 
	}


	public CreLogLlamadasVM() { }

	public CreLogLlamadasVM(CreLogLlamadas m)
	{
		this.Id = m.Id;
		this.PersonaContactada = m.PersonaContactada;
		this.Comentarios = m.Comentarios;
		this.CompromisoPago = m.CompromisoPago;
		this.CreditoId_FK = m.CreditoId_FK;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreLogLlamadasVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
