using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreDatosClienteVM
	{
		public int Id { get; set; }
		public string Nombre { get; set; }
		public string ApPaterno { get; set; }
		public string ApMaterno { get; set; }
		public DateTime FechaNacimiento { get; set; }
		public string DirCalle { get; set; }
		public string DirCol { get; set; }
		public string DirCiudad { get; set; }
		public string DirEstado { get; set; }
		public string Email { get; set; }
		public string Telefono { get; set; }
		public string CURP { get; set; }
		public string INE { get; set; }
		public bool Activo { get; set; }
		public int CompanyId_FK { get; set; }
		public int Created_User { get; set; }
		public DateTime Created_Date { get; set; }
		public int? Modified_User { get; set; }
		public DateTime? Modified_Date { get; set; }


		public int Cat_CompanyId { get; set; }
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

		public string DireccionCompleta
		{
			get
			{
				return String.Format("{0} {1} {2}, {3} {4}, {5}, {6}", this.DirCalle, this.NumeroExterior, this.NumeroInterior, this.DirCol, this.City, this.State, this.CodigoPostal);
			}
		}

		public string NombreCompleto
		{
			get
			{
				return String.Format("{0} {1} {2}", this.Nombre, this.ApPaterno, this.ApMaterno);
			}
		}


		public CreDatosClienteVM()
		{
		}

		public CreDatosClienteVM(CreCliente m)
		{
			this.Id = m.Id;
			this.Nombre = m.Nombre;
			this.ApPaterno = m.ApPaterno;
			this.ApMaterno = m.ApMaterno;
			this.FechaNacimiento = m.FechaNacimiento;
			this.DirCalle = m.DirCalle;
			this.DirCol = m.DirCol;
			this.DirCiudad = m.DirCiudad;
			this.DirEstado = m.DirEstado;
			this.Email = m.Email;
			this.Telefono = m.Telefono;
			this.CURP = m.CURP;
			this.INE = m.INE;
			this.NumeroExterior = m.NumeroExterior;
			this.NumeroInterior = m.NumeroInterior;
			this.CodigoPostal = m.CodigoPostal;
			this.Activo = m.Activo;
			this.CompanyId_FK = m.CompanyId_FK;
			this.Created_Date = m.Created_Date;
			this.Created_User = m.Created_User;
			this.Modified_Date = m.Modified_Date;
			this.Modified_User = m.Modified_User;
			this.NumeroExterior = m.NumeroExterior;
			this.NumeroInterior = m.NumeroInterior;

			this.Cat_CompanyId = m.CompanyId_FK;
			this.Cat_CountryId = m.City?.State?.Cat_CountryId_FK;
			this.Cat_StateId = m.City?.Cat_StateId_FK;
			this.Cat_CityId = m.Cat_CityId_FK;
			this.City = m.City?.Name;
			this.State = m.City?.State?.Name;
			this.Country = m.City?.State?.Country?.Name;

			this.DirCiudad = m.City?.Name;
			this.DirEstado = m.City?.State?.Name;

		}

	}

}
