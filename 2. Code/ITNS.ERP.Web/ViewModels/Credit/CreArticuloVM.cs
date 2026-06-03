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
	public class CreArticuloVM : IValidatableObject
	{
		public int Id { get; set; }

		public string Codigo { get; set; }
		public string Modelo { get; set; }
		public bool Activo { get; set; }

		public bool Selected { get; set; } = false;

		public int Created_User { get; set; }
		public DateTime Created_Date { get; set; }
		public int? Modified_User { get; set; }
		public DateTime? Modified_Date { get; set; }
		public decimal? PrecioMinimo { get; set; } = 0;
		public decimal? PrecioMaximo { get; set; } = 0;
		public decimal? PrecioListaSugerido { get; set; } = 0;
		public bool RequiereCandado { get; set; }

		public decimal? PorcentajeEnganche { get; set; } = 0;

		public string Imagen { get; set; }


		public IEnumerable<SelectListItem> Marcas { get; set; }
		public IEnumerable<SelectListItem> ComboCandados { get; set; }
		public IEnumerable<SelectListItem> TiposProducto { get; set; }
		public IEnumerable<SelectListItem> ProductosCredito { get; set; }

		public int? CandadoId_FK { get; set; }
		public TipoCel? SistemaOperativo { get; set; }

		public int MarcaId_FK { get; set; }
		public CreMarca Marca {get; set;}
		public CreCandado CandadoAsignado { get; set; }

		public List<int> Candados { get; set; } = new List<int>();

		public List<CreArticuloCaracteristicasVM> Caracteristicas { get; set; } = new List<CreArticuloCaracteristicasVM>();

		public int? TipoProductoId_FK { get; set; }
		public CreTipoProducto TipoProducto { get; set; }

		public int? ProductoCreditoId_FK { get; set; }

		public CreArticuloVM() {
			this.PrecioListaSugerido = 0;
			this.PrecioMinimo = 0;
			this.PrecioMaximo = 0;
			this.Caracteristicas = new List<CreArticuloCaracteristicasVM>();
		}

		public CreArticuloVM(CreArticulo m)
		{
			this.Id = m.Id;

			this.Codigo = m.Codigo;
			this.Marca = m.Marca;
			this.Modelo = m.Modelo;
			this.Activo = m.Activo;
			this.MarcaId_FK = m.MarcaId_FK;
			this.CandadoId_FK = m.CandadoId_FK;
			this.RequiereCandado = m.RequiereCandado;

			this.Created_Date = m.Created_Date;
			this.Created_User = m.Created_User;
			this.Modified_Date = m.Modified_Date;
			this.Modified_User = m.Modified_User;

			if (m.Marca != null)
			{
				this.Marca = m.Marca;
			}

			if (m.CandadoAsignado != null)
			{
				this.CandadoAsignado = m.CandadoAsignado;
			}

			if (m.SistemaOperativo != null)
			{
				this.SistemaOperativo = m.SistemaOperativo;
			}

			if (m.TipoProductoId_FK != null)
            {
				this.TipoProductoId_FK = m.TipoProductoId_FK;
				this.TipoProducto = m.TipoProducto;
            }

			if (m.CreProductoId_FK != null)
            {
				this.ProductoCreditoId_FK = m.CreProductoId_FK;
            }

			this.PrecioMinimo = m.PrecioMinimo;
			this.PrecioMaximo = m.PrecioMaximo;
			this.PrecioListaSugerido = m.PrecioListaSugerido;

			if (m.PorcentajeEnganche!= null)
			{
				this.PorcentajeEnganche = m.PorcentajeEnganche;
			}

			this.Imagen = m.Imagen;

		}

		public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
		{ 
			var validator = new CreArticuloVMValidator(); 
			var result = validator.Validate(this); 
			return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
		} 
	}

}
