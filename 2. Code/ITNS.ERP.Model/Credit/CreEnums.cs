using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public enum TipoCredito {
        Simple = 01,
        Revolvente = 02
    }
    public enum Estatus
    {
        Activo = 01,
        Inactivo = 02
    }
    public enum CanalPago {
        [Display(Name = @"Efectivo")]
        Efectivo = 01,
        [Display(Name = @"SPEI")]
        SPEI = 02,
        [Display(Name = @"OXXO")]
        Oxxo = 03,
        [Display(Name = @"TVP")]
        TVP = 04,
        [Display(Name = @"PayPal")]
        PayPal = 05,
        [Display(Name = @"POS")]
        POS = 06,
        [Display(Name = @"STP CAPER")]
        STPCAPER = 07,
        [Display(Name = @"Conekta")]
        Conekta = 08,
        [Display(Name = @"Tarjeta de crédito")]
        TarjetaCredito = 09,
        [Display(Name = @"Tarjeta de débito")]
        TarjetaDebito = 10,
        [Display(Name = @"Conekta Tarjeta App")]
        ConektaTarjetaApp = 11,
        [Display(Name = @"Conekta Tarjeta Web")]
        ConektaTarjetaWeb = 12,
        [Display(Name = @"STP SOSA")]
        STPSOSA = 13,
        [Display(Name = @"Conekta Tarjeta App")]
        ConektaEfectivoApp = 14,
        [Display(Name = @"Conekta Tarjeta Web")]
        ConektaEfectivoWeb = 15,
        [Display(Name = @"STP_M")]
        STP_M = 50,
        [Display(Name = @"Conekta_M")]
        Conekta_M = 51,
        [Display(Name = @"Efevo_M")]
        Efevo_M = 52,

        [Display(Name = @"Financiera_M")]
        Financiera_M = 100,

        [Display(Name = @"Pago LesPago")]
        LesPago = 200,


    }
    public enum TipoComprobante {
        Agua = 01,
        Luz = 02,
        Telefono = 03,
        CURP = 04,
        INE = 05,
        Pasaporte = 06,
        Selfie = 07
    }
    public enum EstatusDispositivo
    {
        Activo = 01,
        Bloqueado = 02,
        BloqueadoAdmin = 03,
        EnBuro = 04,
        Inactivo = 05,
    }
    public enum EstatusBloqueo
    {
        Bloqueado = 01,
        Desbloqueado = 02,
    }
    public enum PropiedadDispositivo {
        CityCell = 01,
        Cliente = 02
    }
    public enum TipoCel
    {
        iOS = 01,
        Android = 02
    }
    public enum CanalPublicidad {
        WhatsApp = 01,
        App = 02,
        Correo = 03
    }

    public enum EstatusOrdenPago
    {
        Activa = 01,
        Vencida = 02,
        Pagada = 03
    }
    public enum ConektaEstatusOrdenPagoEfectivo
    {
        Activa = 01,
        Vencida = 02,
        Pagada = 03
    }
    public enum ConektaEstatusOrdenPagoTarjeta
    {
        [Display(Name = @"Activa")]
        Activa = 01,
        [Display(Name = @"Vencida")]
        Vencida = 02,
        [Display(Name = @"Pagada")]
        Pagada = 03,
        [Display(Name = @"Rechazada")]
        Rechazada = 04,
        [Display(Name = @"En proceso de pago")]
        EnProcesoPago = 5,
        [Display(Name = @"Token Utilizado")]
        TokenUtilizado = 6,
    }
    public enum EstatusCredito {
        [Display(Name = @"Pre Autorizado")]
        PreAutorizado = 00,
        [Display(Name = @"Activo En Tiempo")]
        ActivoEnTiempo = 01,//
        [Display(Name = @"Activo Retraso")]
        ActivoRetraso = 02,//
        [Display(Name = @"Fraude")]
        Fraude = 03,//
        [Display(Name = @"Terminado Fraude")]
        TerminadoFraude = 04,
        [Display(Name = @"Terminado Correcto")]
        TerminadoCorrecto = 05,//
        [Display(Name = @"Cancelado")]
        Cancelado = 06,//
        [Display(Name = @"Caducado")]
        Caducado = 10,
        [Display(Name = @"Cancelacion Aprobada")]
        CancelacionAprobada = 50,
        [Display(Name = @"Cancelacion Denegada")]
        CancelacionDenegada = 51,
        [Display(Name = @"Devolucion Aprobada")]
        DevolucionAprobada = 52,
        [Display(Name = @"Devolucion Denegada")]
        DevolucionDenegada = 53,
        [Display(Name = @"Terminado Cancelado")]
        TerminadoCancelado = 101,
        [Display(Name = @"Terminado Devolucion")]
        TerminadoDevolucion = 102,
        [Display(Name = @"Terminado Castigado")]
        TerminadoCastigado = 103,
    }

    public enum TipoAdquisicion {
        EquipoPropio = 01,
        Accesorios = 02
    }

    public enum TipoBloqueoPersona {
        Automatico = 01,
        Administrativo = 02
    }

    public enum TipoEstatusBuroPersona
    {
        EnBuro = 01,
        Liberado = 02
    }

    public enum TipoBloqueoCelular
    {
        Automatico = 01,
        Administrativo = 02
    }

    public enum TipoEstatusBuroCelular
    {
        EnBuro = 01,
        Liberado = 02
    }

    public enum TipoFolioAutorizacion
    {
        Swap = 01,
        CancelacionCredito = 02,
        CastigoCredito = 03,
        DevolucionCredito = 04,
        PagoAnticipado = 05,
        CambioDiaPago =06,

        SwapFinanciera = 21,
        CancelacionFinanciera = 22,
        DevolucionFinanciera = 24,
        PagoAnticipadoFinanciera = 25,
        CambioDiaPagoFinanciera = 26,

        RestructuraMonto = 50,
        RestructuraPlazo = 51,


    }

    public enum EstatusFolioAutorizacion
    {
        Pendiente = 01,
        Aprobado = 02,
        NoAprobado = 03,
        Terminado = 04,
        TerminadoAprobado = 10,
        TeminadoNoAprobado = 11,
    }

    public enum PagoCobertura
    {
        Capital = 01,
        Intereses = 02
    }

    public enum VinculacionCandado
    {
        QR = 01,
        API = 02
    }

    public enum ModoOperacion
    {
        Normal = 01,
        Manual = 02
    }

    public enum EstatusSolicitudCredito {
        Pendiente = 01,
        RechazadaMesa = 02,
        RechazadaProceso = 03,
        Aprobada = 04,
    }

    public enum TipoScriptAuditoria
    {
        TypeInt = 01,
        TypeList = 02,
    }

    public enum OrigenCredito
    {
        POS = 01,
        Financiero = 02,
    }

    public enum TipoMovimientoConvenio
    {
        Abono = 01,
        Cargo = 02,
    }
    public enum OrigenMovimientoConvenio
    {
        PagoFraude = 01,
        PagoCapital = 02,
        DevolucionCredito = 03,
        OtorgacionCredito = 04,
        CancelacionCredito = 05,
        Fraude = 06,
        AportacionCapital = 07,
        RetiroCapital = 08,
    }
    public enum TipoOperacionConvenioComisiones
    {
        // Transaccion Comisiones

        [Display(Name = @"Por Evaluación")]
        PorEvaluacion = 01,
        [Display(Name = @"Por Venta de Equipo")]
        PorVentaEquipo = 02,
        [Display(Name = @"Pago de Pago Inicial")]
        PagoDePagoInicial = 03,
        [Display(Name = @"Monto Financiado")]
        MontoFinanciado = 04,
        //[Display(Name = @"Por Pago Recibido")]
        //PorPagoRecibido = 05,
        [Display(Name = @"Cargo Mensual Renta Plataforma")]
        CargoMensualRentaPlataforma = 05,
        [Display(Name = @"Swap")]
        Swap = 06,
        [Display(Name = @"Devolucion")]
        Devolucion = 07,
        [Display(Name = @"Cancelacion")]
        Cancelacion = 08,
        [Display(Name = @"Fraude")]
        Fraude = 09,

        // Transaccion de Venta

        [Display(Name = @"Monto Venta")]
        MontoVenta = 51,
        [Display(Name = @"Pago Inicial")]
        PagoInicial = 52,
        [Display(Name = @"Recepcion Pago Sucursal")]
        RecepcionPagoSucursal = 53,
        [Display(Name = @"Recepcion Pago Financiera")]
        RecepcionPagoFinanciera = 54,

        // Transaccion Devoluciones
        [Display(Name = @"Devolución Por Evaluación")]
        DevolucionPorEvaluacion = 101,
        [Display(Name = @"Devolución Crédito Otorgado")]
        DevolucionCreditoOtorgado = 102,
        [Display(Name = @"Devolución Pago de Pago Inicial")]
        DevolucionPagoDePagoInicial = 103,
        [Display(Name = @"Devolución Monto Financiado")]
        DevolucionMontoFinanciado = 104,
        [Display(Name = @"Devolución Cargo Mensual Renta Plataforma")]
        DevolucionCargoMensualRentaPlataforma = 105,
        [Display(Name = @"Devolución Swap")]
        DevolucionSwap = 106,
        [Display(Name = @"Devolución Devolucion")]
        DevolucionDevolucion = 107,
        [Display(Name = @"Devolución Cancelacion")]
        DevolucionCancelacion = 108,
        [Display(Name = @"Devolución Fraude")]
        DevolucionFraude = 109,

        // Transaccion de Devolucion de Venta

        [Display(Name = @"Devolución Monto Venta")]
        DevolucionMontoVenta = 151,
        [Display(Name = @"Devolución Pago Inicial")]
        DevolucionPagoInicial = 152,
        [Display(Name = @"Devolucion Recepcion Pago Sucursal")]
        DevolucionRecepcionPagoSucursal = 153,
        [Display(Name = @"Devolucion Recepcion Pago Financiera")]
        DevolucionRecepcionPagoFinanciera = 154,

        // Notas de credito

        [Display(Name = @"Nota de crédito por devolución")]
        NotaCreditoDevolucion = 200,
        [Display(Name = @"Nota de crédito por cancelación")]
        NotaCreditoCancelacion = 201,

    }
    public enum TipoEventoConvenioComisiones
    {
        [Display(Name = @"Pago Comisión")]
        PagoComision = 01,
        [Display(Name = @"Cobro Servicio")]
        CobroServicio = 02,
        [Display(Name = @"Crédito Total")]
        CreditoTotal = 03,
    }
    public enum TipoMontoConvenioComisiones
    {
        [Display(Name = @"Monto")]
        Monto = 01,
        [Display(Name = @"Porcentaje %")]
        Porcentaje = 02,
    }

    public enum EntidadDestinoConvenioComisiones
    {
        [Display(Name = @"Socio")]
        Socio = 01,
    }

    public enum TipoReestructuraCredito
    {
        [Display(Name = @"Cambio Monto Semanal")]
        CambioMontoSemanal = 01,
        [Display(Name = @"Cambio Plazos")]
        CambioMontoPlazo = 02
    }
    public enum AppMsgPopupFiltro
    {
        Ambos = 1,
        Activos =2,
        Retraso =3,
    }
    public enum AppMsgToSendEstatus
    {
        [Display(Name = @"Enviado")]
        Enviado =1,
        [Display(Name = @"Pendiente")]
        Pendiente = 2
    }

    public enum AppLogTipo
    {
        [Display(Name = @"Login")]
        Login = 01,
        [Display(Name = @"Estado de cuenta")]
        EstadoDeCuenta = 02,
        [Display(Name = @"Realiza tu pago")]
        RealizaTuPago = 03,
        [Display(Name = @"Pago transferencia bancaria")]
        PagoTransferenciaBancaria = 04,
        [Display(Name = @"Pago OxxoPay")]
        PagoOxxoPay = 05,
        [Display(Name = @"Pago con tarjeta")]
        PagoConTarjeta = 06,
        [Display(Name = @"Sucursal citycell")]
        SucursalCityCell = 07,
        [Display(Name = @"Continuar pago con tarjeta")]
        ContinuarPagoConTarjeta = 08,
        [Display(Name = @"Preguntas frecuentes")]
        PreguntasFrecuentes = 09,
        [Display(Name = @"Contacto")]
        Contacto = 10,
        [Display(Name = @"Whatsapp")]
        Whatsapp = 11,
        [Display(Name = @"Correo")]
        Correo = 12,
        [Display(Name = @"Soporte")]
        Soporte = 13,
        [Display(Name = @"Sucursales")]
        Sucursales = 14,
        [Display(Name = @"Chat")]
        Chat = 15
    }
    public enum CalificacionCredito
    {
        [Display(Name = @"Días Retraso")]
        DiasRetraso = 01,

        [Display(Name = @"Terminado Excelente")]
        TerminadoExcelente = 02,

        [Display(Name = @"Terminado En Tiempo")]
        TerminadoEnTiempo = 03,

        [Display(Name = @"Terminado Con Retraso")]
        TerminadoConRetraso = 04,

        [Display(Name = @"Terminado Con Retraso Mayor")]
        TerminadoConRetrasoMayor = 05,

        [Display(Name = @"Cancelado")]
        Cancelado = 06,

        [Display(Name = @"Devuelto")]
        Devuelto = 07,

        [Display(Name = @"Fraude")]
        Fraude = 08,

    }
    public enum CriterioEvaluacionCliente
    {
        [Display(Name = "Edad (Rangos de edad)")]
        Edad = 1,

        [Display(Name = "Ocupación")]
        Ocupacion = 2,

        [Display(Name = "Nivel Educativo")]
        NivelEducativo = 3,

        [Display(Name = "Ingresos (Semanal)")]
        IngresosSemanal = 4,

        [Display(Name = "Antigüedad Laboral")]
        AntiguedadLaboral = 5,

        [Display(Name = "Estado Civil")]
        EstadoCivil = 6,

        [Display(Name = "Género")]
        Genero = 7,

        [Display(Name = "Dependientes Económicos")]
        DependientesEconomicos = 8,

        [Display(Name = "Tipo de Vivienda")]
        TipoVivienda = 9,

        [Display(Name = "Contrato Laboral")]
        ContratoLaboral = 10,

        [Display(Name = "Segunda Identificación")]
        SegundaIdentificacion = 11,
    }
    public enum TipoValor
    {
        @int = 1,
        @decimal = 2,
        @string = 3,
    }
    public enum CuotasMensuales
    {
        Plan3Meses = 3,
        Plan6Meses = 6,
        Plan9Meses = 9,
        Plan12Meses = 12,
        Plan18Meses = 18,
        Plan24Meses = 24
    }

    public enum ProveedorIdentidad
    {
        MetaMap = 0,
        Truora = 1,
    }
    public enum TipoTarjeta
    {
        [Display(Name = "Credito")]
        Credito = 1,

        [Display(Name = "Debito")]
        Debito = 1,
    }

    public enum TipoScoring
    {
        [Display(Name = "Buro")]
        Buro = 01,
        [Display(Name = "Circulo")]
        Circulo = 02,
        [Display(Name = "Moffin")]
        Moffin = 03,
        [Display(Name = "PromBuroCredito")]
        PromBuroCredito = 04,
        [Display(Name = "MaxBuroCredito")]
        MaxBuroCredito = 05,
        [Display(Name = "Modelias")]
        Modelias = 06
    }

    public enum ResultadoAprobacion
    {
        [Display(Name = "Aprobado")]
        Aprobado = 01,
        [Display(Name = "Rechazado")]
        Rechazado = 02
    }

    public enum RangoAsignado
    {
        [Display(Name = "Alto")]
        Alto = 01,
        [Display(Name = "Medio")]
        Medio = 02,
        [Display(Name = "Bajo")]
        Bajo = 03,
        [Display(Name = "Rechazado")]
        Rechazado = 04,
        [Display(Name = "Cero")]
        Cero = 05,
        
        [Display(Name = "Sin respuesta")]
        SinRespuesta = 100,

        [Display(Name = "Error")]
        Error = 101
    }

}
