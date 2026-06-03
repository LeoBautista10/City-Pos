using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreDispositivoVM: IValidatableObject
{
	public int Id { get; set; }
	public int InventarioId_FK { get; set; }
	public PropiedadDispositivo Propiedad { get; set; }
	public EstatusDispositivo Estatus { get; set; }
	public EstatusBloqueo EstatusBloqueo { get; set; }
	public TipoCel TipoCel { get; set; }
	public string IMEI1 { get; set; }
	public string IMEI2 { get; set; }
	public string NumSerie { get; set; }
	public string CelMarca { get; set; }
	public string CelModelo { get; set; }
	public string CelColor { get; set; }
	public string CelCapacidad { get; set; }
	public decimal CostoOriginal { get; set; }
	public decimal PrecioOriginal { get; set; }
	public decimal PrecioLista { get; set; }
	public int CreditoId_FK { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }
	public string DescripcionPOS { get; set; } = string.Empty;


	public string CelPantalla { get; set; } = string.Empty;
	public string CelRAM { get; set; } = string.Empty;
	public string CelROM { get; set; } = string.Empty;
	public string CelCamaraFrontal { get; set; } = string.Empty;
	public string CelCamaraTrasera { get; set; } = string.Empty;
	public string CelSistemaOperativo { get; set; } = string.Empty;
	public string CelProcesador { get; set; } = string.Empty;
	public string CelRed { get; set; } = string.Empty;
	public string CelBateria { get; set; } = string.Empty;
	public string CelHuella { get; set; } = string.Empty;

    public string CelArticulo { get; set; }

	public CreCliente Cliente { get; set; }
	public string CandadoDescripcion { get; set; }

	public int? CandadoId_FK { get; set; }
	public int? SA_POSId_FK { get; set; }
	public string TAG { get; set; }
	public string sqid { get; set; }
	public string SA_POSId_sqid { get; set; }
	public string CreditoId_sqid { get; set; }

		public CreDispositivoVM() {

		this.CelBateria = string.Empty;
		this.CelCamaraFrontal = string.Empty;
		this.CelCamaraTrasera = string.Empty;
		this.CelCapacidad = string.Empty;
		this.CelColor = string.Empty;
		this.CelHuella = string.Empty;
		this.CelMarca = string.Empty;
		this.CelModelo = string.Empty;
		this.CelPantalla = string.Empty;
		this.CelProcesador = string.Empty;
		this.CelRAM = string.Empty;
		this.CelROM = string.Empty;
		this.CelRed = string.Empty;
		this.CelSistemaOperativo = string.Empty;
		this.CelArticulo = string.Empty;
			this.TAG = string.Empty;
	}

	public CreDispositivoVM(CreDispositivo m)
	{
		this.Id = m.Id;
		this.InventarioId_FK = m.InventarioId_FK;
		this.Propiedad = m.Propiedad;
		this.Estatus = m.Estatus;
		this.EstatusBloqueo = m.EstatusBloqueo;
		this.TipoCel = m.TipoCel;
		this.IMEI1 = m.IMEI1;
		this.IMEI2 = m.IMEI2;
		this.NumSerie = m.NumSerie;
		this.CelMarca = m.CelMarca;
		this.CelModelo = m.CelModelo;
		this.CelColor = m.CelColor;
		this.CelCapacidad = m.CelCapacidad;
		this.CostoOriginal = m.CostoOriginal;
		this.PrecioOriginal = m.PrecioOriginal;
		this.CelRAM = m.CelRAM;
		this.PrecioLista = 0;
		if (m.PrecioLista != null)
        {
			this.PrecioLista = Convert.ToDecimal(m.PrecioLista);

		}
		if (!string.IsNullOrEmpty(m.DescripcionPOS))
        {
			this.DescripcionPOS = m.DescripcionPOS;
        }
		this.CreditoId_FK = m.CreditoId_FK;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
		if(m.Credito!=null)
        {
			this.Cliente = m.Credito.Cliente;
        }
		if(m.CelArticulo!=null)
        {
			this.CelArticulo = m.CelArticulo;
        }
		if (m.CandadoId_FK != null)
        {
			this.CandadoId_FK = m.CandadoId_FK;
			this.CandadoDescripcion = m.Candado?.Descripcion ?? string.Empty;
		}
	}
	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreDispositivoVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
