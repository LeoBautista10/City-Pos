using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreConsultaBuroVM: IValidatableObject
{
	public int Id { get; set; }
	public DateTime FechaConsulta { get; set; }
	public DateTime FechaFinVigencia { get; set; }
	public double Calificacion { get; set; }
	public bool Activo { get; set; }
	public int ClienteId_FK { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }

	public CreConsultaBuroVM() { }

	public CreConsultaBuroVM(CreConsultaBuro m)
	{
		this.Id = m.Id;
		this.FechaConsulta = m.FechaConsulta;
		this.FechaFinVigencia = m.FechaFinVigencia;
		this.Calificacion = m.Calificacion;
		this.Activo = m.Activo;
		this.ClienteId_FK = m.ClienteId_FK;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreConsultaBuroVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
