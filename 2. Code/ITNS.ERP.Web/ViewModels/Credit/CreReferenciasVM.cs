using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreReferenciasVM: IValidatableObject
{
	public int Id { get; set; }
	public string Nombre { get; set; }
	public string ApPaterno { get; set; }
	public string ApMaterno { get; set; }
	public string Email { get; set; }
	public string Telefono { get; set; }
	public bool Activo { get; set; }
	public int ClienteId_FK { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }

	public string Calle { get; set; }
	public string Colonia { get; set; }
	public string NumeroExterior { get; set; }
	public string NumeroInterior { get; set; }
	public string CalleReferencia { get; set; }
	public string CodigoPostal { get; set; }
	public int? Cat_CountryId { get; set; }
	public string Country { get; set; }
	public int? Cat_StateId { get; set; }
	public string State { get; set; }
	public int? Cat_CityId { get; set; }
	public string City { get; set; }


	public CreReferenciasVM() {
		Activo = true;
		ApMaterno = string.Empty;
		ApPaterno = string.Empty;
		ClienteId_FK = 0;
		Email = string.Empty;
		Nombre = string.Empty;
		Telefono = string.Empty;
		Calle = string.Empty;
		Colonia = string.Empty;
		CalleReferencia = string.Empty;
		NumeroExterior = string.Empty;
		NumeroInterior = string.Empty;
		CalleReferencia = string.Empty;
		CodigoPostal = string.Empty;
		Cat_CountryId = 1;
		Country = string.Empty;
		Cat_StateId = 0;
		State = string.Empty;
		Cat_CityId = 0;
		City = string.Empty;
		Id = -1;
	}

	public CreReferenciasVM(CreReferencias m)
	{
		this.Id = m.Id;
		this.Nombre = m.Nombre;
		this.ApPaterno = m.ApPaterno;
		this.ApMaterno = m.ApMaterno;
		this.Email = m.Email;
		this.Telefono = m.Telefono;
		this.Activo = m.Activo;
		this.ClienteId_FK = m.ClienteId_FK;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
		this.Calle = m.Calle;
		this.Colonia = m.Colonia;
		this.CodigoPostal = m.CodigoPostal;
		this.NumeroExterior = m.NumeroExterior;
		this.NumeroInterior = m.NumeroInterior;
		this.CalleReferencia = m.CalleReferencia;

		this.Cat_CountryId = m.City?.State?.Cat_CountryId_FK;
		this.Cat_StateId = m.City?.Cat_StateId_FK;
		this.Cat_CityId = m.Cat_CityId_FK;
		this.City = m.City?.Name;
		this.State = m.City?.State?.Name;
		this.Country = m.City?.State?.Country?.Name;

	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreReferenciasVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
