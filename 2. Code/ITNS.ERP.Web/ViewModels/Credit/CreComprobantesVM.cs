using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreComprobantesVM: IValidatableObject
{
	public int Id { get; set; }
	public TipoComprobante Tipo { get; set; }
	public string ImagePath { get; set; }
	public DateTime Vigencia { get; set; }
	public DateTime? FechaEmision { get; set; }
	public bool Activo { get; set; }
	public int ClienteId_FK { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }
	public List<string> FechaEmisionComprobante { get; set; }

	public CreComprobantesVM() { }

	public CreComprobantesVM(CreComprobantes m)
	{
		this.Id = m.Id;
		this.Tipo = m.Tipo;
		this.ImagePath = m.ImagePath;
		this.Vigencia = m.Vigencia;
		this.FechaEmision = m.FechaEmision;
		this.Activo = m.Activo;
		this.ClienteId_FK = m.ClienteId_FK;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreComprobantesVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
