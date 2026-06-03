using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreClienteExVM : IValidatableObject
	{
		public int Id { get; set; }
		public string Nombre { get; set; }
		public string ApPaterno { get; set; }
		public string ApMaterno { get; set; } = string.Empty;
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
		public bool TieneCreditos { get; set; }

		public decimal? CalificacionBuro { get; set; }
		public DateTime? FechaConsultaBuro { get; set; }

		public string RFC { get; set; }

		public bool EnBuroInterno { get; set; }
		public int CreditoPreAutorizadoId { get; set; }
		public string CreditoSqid { get; set; }
		public int CreditoSucursal { get; set; }
		public string CreditoSucursalNombre { get; set; }

		public DateTime? AppAccountCreatedAt { get; set; }
		public string ClienteSqid { get; set; }
		public int AppAccountId { get; set; }
		public string UserSqid { get; set; }

		public string INEFrontImageSource { get; set; }
		public string INEBackImageSource { get; set; }
		public string ArchivoComprobanteBase64 { get; set; }
		public string INEFrontBase64 { get; set; }
		public string INEBackBase64 { get; set; }

		public int TipoComprobante { get; set; }

		public bool Vigencia_INE { get; set; } = false;
		public bool Vigencia_Comprobante { get; set; } = false;

		public string Genero { get; set; }

		public CreCliente_MetaMap MetaMap {get; set;}

		public List<CreReferenciasExVM> Referencias { get; set; }
		public List<CreComprobantesExVM> Comprobantes { get; set; }
		public List<CreCreditoVM> Creditos { get; set; }

		public string TruoraProcessId { get; set; }
		public string ProveedorIdentidad { get; set; }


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

		public string FechaNacimientoString { get { return FechaNacimiento.ToString("yyyy-MM-dd"); } }
		public int CreditoId { get; set; }
		public EstatusCredito EstatusCredito { get; set; }


		public CreClienteExVM()
		{
			this.Referencias = new List<CreReferenciasExVM>();
			this.Comprobantes = new List<CreComprobantesExVM>();
			this.Creditos = new List<CreCreditoVM>();
			this.ApMaterno = string.Empty;
			this.Genero = string.Empty;
		}

		public CreClienteExVM(CreCliente m)
		{
			this.Id = m.Id;
			this.Nombre = m.Nombre;
			this.ApPaterno = m.ApPaterno;
			this.ApMaterno = string.IsNullOrEmpty(m.ApMaterno) ? string.Empty : m.ApMaterno;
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

			this.CalificacionBuro = m.CalificacionBuro;
			if (m.FechaConsultaBuro != null) {
				this.FechaConsultaBuro = m.FechaConsultaBuro;
			}

			if (m.RFC != null)
			{
				this.RFC = m.RFC;
			}

			this.Referencias = new List<CreReferenciasExVM>();
			this.Comprobantes = new List<CreComprobantesExVM>();
			this.Creditos = new List<CreCreditoVM>();

			var mp = m.CreCliente_MetaMap.Where(a => a.ClienteId == m.Id).FirstOrDefault();
			if (mp != null)
			{
				this.MetaMap = new CreCliente_MetaMap();
				this.MetaMap = mp;
			}

			foreach (var item in m.Referencias)
			{
				Referencias.Add(new CreReferenciasExVM(item));
			}

			foreach (var item in m.Comprobantes.Where(a=>a.Activo))
			{
				if (item.Tipo == Model.TipoComprobante.INE)
                {
					if (DateTime.Now <= item.Vigencia)
					{
						this.Vigencia_INE = true;
						Comprobantes.Add(new CreComprobantesExVM(item));
					}
				} else
                {
					if (DateTime.Now <= item.Vigencia)
					{
						this.Vigencia_Comprobante = true;
						Comprobantes.Add(new CreComprobantesExVM(item));
					}
				}
			}

			foreach (var item in m.Creditos)
			{
				Creditos.Add(new CreCreditoVM(item));
			}

			if (m.Genero != null)
			{
				this.Genero = m.Genero;
			}
		}

		public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
		{
			var validator = new CreClienteExVMValidator();
			var result = validator.Validate(this);
			return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
		}
	}

}
