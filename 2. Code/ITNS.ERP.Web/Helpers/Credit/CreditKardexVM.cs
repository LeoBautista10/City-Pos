using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.Helpers.Credit
{

    public class CreditKardexVM
    {
        public CreditKardexVM() {
            this.Error = new List<string>();
            this.ContactosCliente = new List<ContactoCliente>();
            this.Historial = new List<Historial>();
            this.Credito_RetailTypeSaleId_FK = null;
            this.Credito_ClubPagoReferencia = string.Empty;
        }

        public List<string> Error { get; set; }
        public List<ContactoCliente> ContactosCliente { get; set; }
        public string Modulo { get; set; } = string.Empty;
        public List<Historial> Historial { get; set; }

        #region Cliente
        public string Cliente_Id { get; set; }
        public string Cliente_Nombre { get; set; }
        public string Cliente_DireccionCalle { get; set; }
        public string Cliente_DireccionNumeroExterior { get; set; }
        public string Cliente_DireccionNumeroInterior { get; set; }
        public string Cliente_DireccionColonia { get; set; }
        public string Cliente_DireccionEstado { get; set; }
        public string Cliente_DireccionCodigoPostal { get; set; }
        public string Cliente_Celular { get; set; }
        public string Cliente_Correo { get; set; }
        public string Cliente_CURP { get; set; }
        public string Cliente_ProveedorIdentidad { get; set; }
        #endregion

        #region Buró
        public DateTime? Buro_FechaUltimaVerificacion { get; set; }
        public bool Buro_Vigente { get; set; }
        public bool Buro_InternoPersonas { get; set; }
        public bool Buro_InternoCelulares{ get; set; }
        public string Buro_TipoBloqueo { get; set; }
        #endregion

        #region Producto
        public string Producto_Nombre { get; set; }
        public decimal Producto_MontoMaximo { get; set; }
        public decimal Producto_PorcentajeEnganche { get; set; }
        public int Producto_DiasGracia { get; set; }
        public int Producto_DiasFraude { get; set; }
        public string Producto_Tipo { get; set; }
        #endregion

        #region Credito
        public int Credito_Id { get; set; }
        public string Credito_Origen { get; set; }
        public DateTime Credito_FechaAlta { get; set; }
        public DateTime Credito_FechaVigencia { get; set; }
        public decimal Credito_Monto { get; set; }
        public decimal Credito_TotalPagado { get; set; }
        public decimal Credito_Pendiente { get; set; }
        public int Credito_PlazoSemanas { get; set; }
        public string Credito_Estatus { get; set; }
        public decimal CalificacionBuroCredito { get; set; }
        public string Credito_CLABESTP { get; set; }
        public DateTime? Credito_FechaActivacion { get; set; }
        public string Credito_EquipoAdquirido { get; set; }
        public DateTime Credito_FechaModificacion { get; set; }
        public bool Credito_Activo { get; set; }
        public decimal Credito_PreAutorizado { get; set; }
        public int Credito_Sucursal_Id { get; set; }
        public string Credito_Sucursal_Nombre { get; set; }
        public decimal? CalificacionBuro { get; set; }
        public decimal? CalificacionCirculoCredito { get; set; }
        public int? Credito_RetailTypeSaleId_FK { get; set; }
        public string Credito_RetailTypeSaleName { get; set; }
        public string Credito_ClubPagoReferencia { get; set; }
        public Decimal? Credito_MontoPagoAutorizado { get; set; }

        public DateTime? Credito_VigenciaMontoPagoAutorizado { get; set; }
        public DateTime? Credito_FechaTermino { get; set; }


        public int? Credito_Convenio_Id { get; set; }
        public string Credito_Convenio_Nombre { get; set; }

        public int? Credito_Socio_Id { get; set; }
        public string Credito_Socio_Nombre { get; set; }

        #endregion

        #region EquipoAdquirido
        public string EquipoAdquirido_Estatus { get; set; }
        public string EquipoAdquirido_EstatusBloqueo { get; set; }
        public string EquipoAdquirido_IMEI { get; set; }
        public string EquipoAdquirido_Descripcion { get; set; }
        public string EquipoAdquirido_Marca { get; set; }
        public string EquipoAdquirido_Modelo { get; set; }
        public decimal EquipoAdquirido_PrecioVenta { get; set; }
        public string EquipoAdquirido_Articulo { get; set; }
        public string EquipoAdquirido_Candado { get; set; }

        #endregion


        #region FolioAutorizacion
        public int FolioAutorizacion_Id { get; set; } = 0;
        public Model.EstatusFolioAutorizacion FolioAutorizacion_Estatus { get; set; }
        public Model.TipoFolioAutorizacion FolioAutorizacion_Tipo{ get; set; }
        public DateTime FolioAutorizacion_Fecha { get; set; }
        public string FolioAutorizacion_SolicitadoPor { get; set; }
        #endregion

        #region EstadoCuenta
        public CreEstadoCuentaVM EstadoCuenta { get; set; }
        #endregion
    }

    public class ContactoCliente { 
        public string Nombre { get; set; }
        public string Celular { get; set; }
        public string Correo { get; set; }
    }

    public class Amortizacion { 
        public int NumeroPago { get; set; }
        public string FechaVencimiento { get; set; }
        public decimal Pendiente { get; set; } = 0;
        public string FechaPago { get; set; } = "PENDIENTE";
        public decimal Pagado { get; set; } = 0;
    }

    public class Historial
    {
        public int Idx { get; set; } = 0;
        public int EventoId { get; set; }
        public DateTime? Fecha { get; set; }
        public string Descripcion { get; set; }
        public decimal Monto { get; set; }
        public bool CambioEquipo { get; set; } = false;
        public string Tipo { get; set; }
        public string Estatus { get; set; }
    }


}