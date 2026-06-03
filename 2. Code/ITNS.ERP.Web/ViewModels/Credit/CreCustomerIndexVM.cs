using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
	public class CreCustomerIndexVM 
	{
		public int Id { get; set; }
		public string Nombre { get; set; }
		public string ApPaterno { get; set; }
		public string ApMaterno { get; set; } = string.Empty;
		public string Email { get; set; }
		public string Telefono { get; set; }
		public string CURP { get; set; }
		public string INE { get; set; }
		public bool Activo { get; set; }
		public int CompanyId_FK { get; set; }


		public string NumeroExterior { get; set; }
		public string NumeroInterior { get; set; }
		public string CalleReferencia { get; set; }
		public string CodigoPostal { get; set; }
		public string DirCol { get; set; }
		public string DirCalle { get; set; }
		public string City { get; set; }
		public string State { get; set; }


		public bool Vigencia_INE { get; set; } = true;
		public bool Vigencia_Comprobante { get; set; } = true;

		public DateTime FechaRegistro { get; set; }

		public string TruoraProcessId { get; set; }

		public string ProveedorIdentidad { get; set; }

		public string NombreCompleto
		{
			get
			{
				return String.Format("{0} {1} {2}", this.Nombre, this.ApPaterno, string.IsNullOrEmpty(this.ApMaterno) ? string.Empty : this.ApMaterno);
			}
		}

		public string DireccionCompleta
		{
			get
			{
				return String.Format("{0} {1} {2}, {3} {4}, {5}, {6}", this.DirCalle, this.NumeroExterior, this.NumeroInterior, this.DirCol, this.City, this.State, this.CodigoPostal);
			}
		}

		public CreCustomerIndexVM() {}

		public CreCustomerIndexVM(CreCliente m)
		{
			this.Id = m.Id;
			this.Nombre = m.Nombre;
			this.ApPaterno = m.ApPaterno;
			if (!string.IsNullOrEmpty(m.ApMaterno))
            {
				this.ApMaterno = m.ApMaterno;
			}
			this.Email = m.Email;
			this.Telefono = m.Telefono;
			this.CURP = m.CURP;
			this.INE = m.INE;
			this.Activo = m.Activo;
			this.CompanyId_FK = m.CompanyId_FK;

			this.City = m.DirCiudad;
			this.State = m.DirEstado;
			this.DirCalle = m.DirCalle;
			this.DirCol = m.DirCol;
			this.Email = m.Email;
			this.Telefono = m.Telefono;
			this.CURP = m.CURP;
			this.INE = m.INE;
			this.NumeroExterior = m.NumeroExterior;
			this.NumeroInterior = m.NumeroInterior;
			this.CodigoPostal = m.CodigoPostal;

			this.FechaRegistro = m.Created_Date;


			var mp = m.CreCliente_MetaMap.Where(a => a.ClienteId == m.Id).FirstOrDefault();

			this.Vigencia_INE = true;
			this.Vigencia_Comprobante = true;

			foreach (var item in m.Comprobantes.Where(a=>a.Activo))
			{
				if (item.Tipo == Model.TipoComprobante.INE)
                {
					if (DateTime.Now >= item.Vigencia)
					{
						this.Vigencia_INE = false;
					}
				} else
                {
					if (DateTime.Now >= item.Vigencia)
					{
						this.Vigencia_Comprobante = false;
					}
				}
			}

		}

	}

}
