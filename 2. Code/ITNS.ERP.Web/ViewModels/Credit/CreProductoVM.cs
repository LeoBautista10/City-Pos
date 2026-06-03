using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreProductoVM: IValidatableObject
{
	public int Id { get; set; }
	public TipoCredito TipoCredito { get; set; }
	public string NombreProducto { get; set; }
	public string DescripcionProducto { get; set; }
	public decimal MontoMaximoCredito { get; set; }
	public decimal Enganche { get; set; }
	public decimal InteresOrdinarioAnual { get; set; }
	public int DiasGracia { get; set; }
	public int DiasFraude { get; set; }
	public decimal? ReactivacionLinea { get; set; }
	public bool Activo { get; set; }
	public int CompanyId_FK { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }
	public List<CreProdComisionesVM> Comisiones { get; set; }
	public List<CreProdPlazosVM> Plazos { get; set; }
	public List<CreRangoBuroVM> RangosBuro { get; set; }
	public int? DiasCancelacion { get; set; }
	public int? DiasAceptacionSwap { get; set; }
	public int? DiasDevolucion { get; set; }
	public decimal? MaxMontoPago { get; set; }
	public OrigenCredito? Origen { get; set; }

	public CreProductoVM() {
		Comisiones = new List<CreProdComisionesVM>();
		Plazos = new List<CreProdPlazosVM>();
		RangosBuro = new List<CreRangoBuroVM>();
		CreRangoBuroVM item;
		item = new CreRangoBuroVM
		{
			Id = -1,
			Nombre = "Rango Bajo",
			CalifMin = 0,
			CalifMax = 0,
			MaxCredito = 0,
		};
		RangosBuro.Add(item);
		item = new CreRangoBuroVM
		{
			Id = -1,
			Nombre = "Rango Medio",
			CalifMin = 0,
			CalifMax = 0,
			MaxCredito = 0,
		};
		RangosBuro.Add(item);
		item = new CreRangoBuroVM
		{
			Id = -1,
			Nombre = "Rango Alto",
			CalifMin = 0,
			CalifMax = 0,
			MaxCredito = 0,
		};
		RangosBuro.Add(item);
			this.DiasCancelacion = 0;
	}

	public CreProductoVM(CreProducto m)
	{
		this.Id = m.Id;
		this.TipoCredito = m.TipoCredito;
		this.NombreProducto = m.NombreProducto;
		this.DescripcionProducto = m.DescripcionProducto;
		this.MontoMaximoCredito = m.MontoMaximoCredito;
		this.Enganche = m.Enganche;
		this.InteresOrdinarioAnual = m.InteresOrdinarioAnual;
		this.DiasGracia = m.DiasGracia;
		this.DiasFraude = m.DiasFraude;
		this.ReactivacionLinea = m.ReactivacionLinea;
		this.Activo = m.Activo;
		this.CompanyId_FK = m.CompanyId_FK;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
		this.Origen = m.Origen;

		if (m.DiasCancelacion != null)
        {

			this.DiasCancelacion = m.DiasCancelacion;

		}

		if (m.DiasAceptacionSwap != null)
        {

			this.DiasAceptacionSwap = m.DiasAceptacionSwap;

		}
		if (m.DiasDevolucion != null)
        {

			this.DiasDevolucion = m.DiasDevolucion;

		}
		if (m.MaxMontoPago!= null)
        {

			this.MaxMontoPago = m.MaxMontoPago;

		}

		Comisiones = new List<CreProdComisionesVM>();
		Plazos = new List<CreProdPlazosVM>();
		RangosBuro = new List<CreRangoBuroVM>();

		if (m.Comisiones != null) {
			foreach (var comision in m.Comisiones) {
				Comisiones.Add(new CreProdComisionesVM(comision));
			}
		}
		if (m.Plazos != null) {
			foreach (var plazo in m.Plazos.OrderBy(a=>a.SemanasPlazo)) {
				Plazos.Add(new CreProdPlazosVM(plazo));
			}
		}
		if (m.RangoBuro != null) {
			foreach (var rango in m.RangoBuro) {
				RangosBuro.Add(new CreRangoBuroVM(rango));
			}
		} else
            {

				RangosBuro = new List<CreRangoBuroVM>();
				CreRangoBuroVM item;
				item = new CreRangoBuroVM
				{
					Id = -1,
					Nombre = "Rango Bajo",
					CalifMin = 0,
					CalifMax = 0,
					MaxCredito = 0,
					Profit = 0,
				};
				RangosBuro.Add(item);
				item = new CreRangoBuroVM
				{
					Id = -1,
					Nombre = "Rango Medio",
					CalifMin = 0,
					CalifMax = 0,
					MaxCredito = 0,
					Profit = 0,
				};
				RangosBuro.Add(item);
				item = new CreRangoBuroVM
				{
					Id = -1,
					Nombre = "Rango Alto",
					CalifMin = 0,
					CalifMax = 0,
					MaxCredito = 0,
					Profit = 0,
				};
				RangosBuro.Add(item);


			}
		}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreProductoVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
