using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreAmortizacionVM: IValidatableObject
{
	public int Id { get; set; }
	public int? Idx { get; set; } = 0;
	public DateTime FechaVencimientoOriginal { get; set; }
	public DateTime FechaVencim { get; set; }
	public decimal MontoTotal { get; set; }
	public decimal Capital { get; set; }
	public decimal Intereses { get; set; }
	public bool Activo { get; set; }
	public DateTime FechaPago { get; set; }
	public int CreditoId_FK { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }
	public List<CrePagoAmortizacionVM> Pagos { get; set; }
	public decimal TotalPagado { get; set; }
	public decimal? SaldoPendienteCapital { get; set; }
	public decimal? SaldoPendienteIntereses { get; set; }

	public CreAmortizacionVM() {
		Pagos = new List<CrePagoAmortizacionVM>();
	}

	public CreAmortizacionVM(CreAmortizacion m)
	{
		this.Id = m.Id;
		this.Idx = m.Idx;
		this.FechaVencim = m.FechaVencim;
		this.MontoTotal = m.MontoTotal;
		this.Capital = m.Capital;
		this.Intereses = m.Intereses;
		this.Activo = m.Activo;
		if (m.FechaPago != null)
        {
			this.FechaPago = m.FechaPago.Value;
		}
		if (m.FechaVencimientoOriginal != null)
        {
			this.FechaVencimientoOriginal = m.FechaVencimientoOriginal.Value;
		}
		this.CreditoId_FK = m.CreditoId_FK;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
		this.SaldoPendienteCapital = m.SaldoPendienteCapital;
		this.SaldoPendienteIntereses = m.SaldoPendienteIntereses;

		if(m.PagosAmortizacion != null)
            {
				if (this.Pagos == null) {
					this.TotalPagado = m.PagosAmortizacion.Sum(a => a.MontoPago);
					this.Pagos = new List<CrePagoAmortizacionVM>();
					foreach(var pago in m.PagosAmortizacion)
                    {
						Pagos.Add(new CrePagoAmortizacionVM(pago));
                    }
				}
			}
		}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreAmortizacionVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
