using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreComprobantesRelacionadosVM: IValidatableObject
{
	public int Id { get; set; }
	public string ImagePath { get; set; }
	public int ComprobantesId_FK { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }

	public CreComprobantesRelacionadosVM() { }

	public CreComprobantesRelacionadosVM(CreComprobantesRelacionados m)
	{
		this.Id = m.Id;
		this.ImagePath = m.ImagePath;
		this.ComprobantesId_FK = m.ComprobantesId_FK;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreComprobantesRelacionadosVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
