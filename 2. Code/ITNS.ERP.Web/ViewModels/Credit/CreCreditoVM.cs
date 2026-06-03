using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ITNS.ERP.Web.ViewModels.Credit
{
public class CreCreditoVM: IValidatableObject
{
	public int Id { get; set; }
	public string NombreProducto { get; set; }
	public string DescripcionProducto { get; set; }
	public decimal MontoMaximoCredito { get; set; }
	public decimal CalifBuroCredito { get; set; }
	public decimal InteresOrdinarioAnual { get; set; }
	public int DiasGracia { get; set; }
	public int DiasFraude { get; set; }
	public int SemanasPlazo { get; set; }
	public TipoCredito TipoCredito { get; set; }
	public TipoAdquisicion TipoAdquisicion { get; set; }
	public decimal ReactivacionLinea { get; set; }
	public decimal TotalCredito { get; set; }
	public decimal TotalCapital { get; set; }
	public decimal TotalIntereses { get; set; }
	public decimal TotalEnganche { get; set; }
	public decimal MontoPagoInicial { get; set; }
	public decimal CapitalPagado { get; set; }
	public decimal InteresPagado { get; set; }
	public string PathFotoEntrega { get; set; }
	public decimal EnganchePagado { get; set; }
	public decimal MinCalifMin { get; set; }
	public decimal MinCalifMax { get; set; }
	public decimal MinCreditoMax { get; set; }
	public decimal MedCalifMin { get; set; }
	public decimal MedCalifMax { get; set; }
	public decimal MedCreditoMax { get; set; }
	public decimal AltoCalifMin { get; set; }
	public decimal AltoCalifMax { get; set; }
	public decimal AltoCreditoMax { get; set; }
	public bool Activo { get; set; }
	public int ClienteId_FK { get; set; }
	public int ProductoId_FK { get; set; }
	public int CompanyId_FK { get; set; }
	public int WarehouseId_FK { get; set; }
	public int VendedorId_FK { get; set; }
	public int Created_User { get; set; }
	public DateTime Created_Date { get; set; }
	public int? Modified_User { get; set; }
	public DateTime? Modified_Date { get; set; }
	public string NombreCliente { get; set; }
	public decimal MontoPreAutorizado { get; set; }
	public decimal? PagoAdicional { get; set; }
	public DateTime FechaVigenciaPre { get; set; }
	public string DireccionCliente { get; set; }
	public EstatusCredito EstatusCredito { get; set; }
	public bool PuedeCancelarse { get; set; }
	public bool PuedeDevolverse { get; set; }
	public bool PuedeCambiarse { get; set; }
	public string TelefonoCliente { get; set; }
	public string CorreoCliente { get; set; }
	public decimal DownPaymentAmount { get; set; }
	public decimal WeeklyAmount { get; set; }
	public decimal TotalAmount { get; set; }
	public decimal WeeksToSettlePayment { get; set; }
	public string IMEI { get; set; }
	public List<CreAmortizacionVM> Amortizaciones { get; set; }
	public int? FolioAutorizacion { get; set; }
	public EstatusFolioAutorizacion FolioAutorizacionEstatus { get; set; }
	public string TextoStatus { get; set; } = string.Empty;
	public string ClienteCURP { get; set; } = string.Empty;
	public int SA_POS_Id { get; set; } = 0;
	public DateTime? FechaActivacion { get; set; }
	public decimal TotalPagado { get; set; }
	public decimal SaldoPendiente { get; set; }
	public string SucursalNombre { get; set; }
	public int DiasCancelacion { get; set; }
	public int DiasDevolucion { get; set; }
	public int DiasSwap { get; set; }
	public int? SA_POSId_FK { get; set; }
	public decimal PagoPendienteCantidad { get; set; } = 0;
	public int PagoPendienteSemana { get; set; } = 0;

	public EstatusCredito Credito_Estatus { get; set; }
	public TipoFolioAutorizacion FolioAutorizacion_Tipo { get; set; }
	public EstatusFolioAutorizacion FolioAutorizacion_Estatus { get; set; }
	public int FolioAutorizacion_Id { get; set; } = 0;

	public decimal? CalifiCirculoCredito { get; set; } = 0;
	public decimal? CalifBuro { get; set; } = 0;

	public ModoOperacion? ModoOperacion { get; set; }
	public OrigenCredito? OrigenCredito { get; set; }

	public decimal? PrecioOriginalEquipo { get; set; }

    public int? RetailTypeSaleId_FK { get; set; }
    public string RetailTypeSaleName { get; set; }
    public string ClubPagoReferencia { get; set; }

    public Decimal? MontoPagoAutorizado { get; set; }

    public DateTime? VigenciaMontoPagoAutorizado { get; set; }

    public int ConvenioId { get; set; }
    public string ConvenioNombre { get; set; }
    public int SocioId { get; set; }
    public string SocioNombre { get; set; }

	public int? TemplateCreditoId_FK { get; set; }

	public bool EsRenovacion { get; set; }


	public CreCreditoVM() { Amortizaciones = new List<CreAmortizacionVM>(); }

	public CreCreditoVM(CreCredito m)
	{
		this.Id = m.Id;
		this.NombreProducto = m.NombreProducto;
		this.DescripcionProducto = m.DescripcionProducto;
		this.MontoMaximoCredito = m.MontoMaximoCredito;
		this.CalifBuroCredito = m.CalifBuroCredito;
		this.InteresOrdinarioAnual = m.InteresOrdinarioAnual;
		this.DiasGracia = m.DiasGracia;
		this.DiasFraude = m.DiasFraude;
		this.SemanasPlazo = m.SemanasPlazo;
		this.TipoCredito = m.TipoCredito;
		this.TipoAdquisicion = m.Tipo;
		this.ReactivacionLinea = m.ReactivacionLinea;
		this.TotalCredito = m.TotalCredito;
		this.TotalCapital = m.TotalCapital;
		this.TotalIntereses = m.TotalIntereses;
		if (m.MontoPagoInicial != null) {
			this.MontoPagoInicial = m.MontoPagoInicial.Value;
		}
		this.CapitalPagado = m.CapitalPagado;
		this.InteresPagado = m.InteresPagado;
		this.PathFotoEntrega = m.PathFotoEntrega;
		this.MinCalifMin = m.MinCalifMin;
		this.MinCalifMax = m.MinCalifMax;
		this.MinCreditoMax = m.MinCreditoMax;
		this.MedCalifMin = m.MedCalifMin;
		this.MedCalifMax = m.MedCalifMax;
		this.MedCreditoMax = m.MedCreditoMax;
		this.AltoCalifMin = m.AltoCalifMin;
		this.AltoCalifMax = m.AltoCalifMax;
		this.AltoCreditoMax = m.AltoCreditoMax;
		this.Activo = m.Activo;
		this.ClienteId_FK = m.ClienteId_FK;
		this.ProductoId_FK = m.ProductoId_FK;
		this.CompanyId_FK = m.CompanyId_FK;
		this.WarehouseId_FK = m.WarehouseId_FK;
		this.VendedorId_FK = m.VendedorId_FK;
		this.Created_Date = m.Created_Date;
		this.Created_User = m.Created_User;
		this.Modified_Date = m.Modified_Date;
		this.Modified_User = m.Modified_User;
		this.NombreCliente = string.Format("{0} {1} {2}", m.Cliente.Nombre, m.Cliente.ApPaterno, m.Cliente.ApMaterno);
		this.DireccionCliente = string.Format("{0} {1} {2} {3} {4} {5}", m.Cliente.DirCalle, m.Cliente.NumeroExterior, m.Cliente.NumeroInterior, m.Cliente.City?.Name, m.Cliente.City?.State?.Name, m.Cliente.CodigoPostal);
		this.MontoPreAutorizado = m.MontoPreAutorizado;
		this.PagoAdicional = m.PagoAdicional;
		this.FechaVigenciaPre = m.FehaVigenciaPre;
		this.EstatusCredito = m.Estatus;
		this.TelefonoCliente = m.Cliente.Telefono;
		this.CorreoCliente = m.Cliente.Email;
		this.IMEI = string.Empty;
		this.ClienteCURP = m.Cliente.CURP;
		this.DiasCancelacion = 0;
		this.DiasDevolucion = 0;
		this.DiasSwap = 0;
		this.Credito_Estatus = m.Estatus;
		this.SaldoPendiente = m.TotalCredito - (m.CapitalPagado + m.InteresPagado);
		this.CalifBuro = m.CalifBuro;
		this.CalifiCirculoCredito = m.CalifiCirculoCredito;
		this.ModoOperacion = m.ModoOperacion;
		this.PrecioOriginalEquipo = m.PrecioOriginalEquipo;

		if (m.Producto.DiasCancelacion != null)
        {
			this.DiasCancelacion = (int)m.Producto.DiasCancelacion;
		}
		if (m.Producto.DiasDevolucion != null)
        {
			this.DiasDevolucion = (int)m.Producto.DiasDevolucion;
		}
		if (m.Producto.DiasAceptacionSwap != null)
        {
			this.DiasSwap = (int)m.Producto.DiasAceptacionSwap;
		}
		this.SucursalNombre = string.Format("{0} {1}", m.Warehouse.Code, m.Warehouse.Name);
		if (m.FechaActivacionCredito !=null)
        {
			this.FechaActivacion = m.FechaActivacionCredito;
		}


		if (m.RetailTypeSaleId_FK != null)
		{
			if (m.RetailTypeSale != null)
			{
				RetailTypeSaleName = m.RetailTypeSale.Name;
			}
		}

		if (!string.IsNullOrEmpty(m.ClubPagoReferencia))
		{
			ClubPagoReferencia = m.ClubPagoReferencia;
		}

		if (m.MontoPagoAutorizado!= null)
		{
			MontoPagoAutorizado = m.MontoPagoAutorizado;
		}

		if (m.VigenciaMontoPagoAutorizado!= null)
		{
			VigenciaMontoPagoAutorizado = m.VigenciaMontoPagoAutorizado;
		}

		if (m.OrigenCredito!= null)
		{
			OrigenCredito = m.OrigenCredito;
		}


		if (m.ConvenioId != null)
		{
			ConvenioId = Convert.ToInt32(m.ConvenioId);
		}
		if (m.SocioId != null)
		{
			SocioId = Convert.ToInt32(m.SocioId);
		}

		if (!string.IsNullOrEmpty(m.ConvenioNombre))
		{
			ConvenioNombre = m.ConvenioNombre;
		}
		if (!string.IsNullOrEmpty(m.SocioNombre))
		{
			SocioNombre = m.SocioNombre;
		}

		if (m.TemplateCreditoId_FK != null)
		{
			TemplateCreditoId_FK = Convert.ToInt32(m.TemplateCreditoId_FK);
		}


		var rel = m.CreSA_POS_Credito.FirstOrDefault(a => a.CreditoId == m.Id);
		if (rel != null) {
			this.SA_POS_Id = rel.SA_POSId;
			this.DownPaymentAmount = rel.SA_POS.SA_POSCreditPayJoy.DownPaymentAmount;
			this.WeeklyAmount = rel.SA_POS.SA_POSCreditPayJoy.WeeklyAmount;
			this.TotalAmount = rel.SA_POS.SA_POSCreditPayJoy.TotalAmount;
			this.WeeksToSettlePayment = rel.SA_POS.SA_POSCreditPayJoy.WeeksToSettlePayment;
			var dispositivo = m.Dispositivos.FirstOrDefault();
			if (dispositivo != null)
            {
				this.IMEI = dispositivo.IMEI1;
			}
		}
		if (m.SA_POSId_FK != null)
        {
			this.SA_POSId_FK = m.SA_POSId_FK;
		}
		if (m.Amortizaciones!=null)
        {
			if (this.Amortizaciones == null) {
				Amortizaciones = new List<CreAmortizacionVM>();
			}
			foreach(var am in m.Amortizaciones)
            {
				Amortizaciones.Add(new CreAmortizacionVM(am));
            }
        }

	}

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) 
	{ 
		var validator = new CreCreditoVMValidator(); 
		var result = validator.Validate(this); 
		return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName })); 
	} 
}

}
