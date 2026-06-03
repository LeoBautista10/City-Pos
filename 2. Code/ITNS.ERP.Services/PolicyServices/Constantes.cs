using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.PolicyServices
{
    public static  class Constantes
    {
        #region Constantes
        public enum PolizaTipo
        {
            Ingresos = 1,
            Egresos = 2,
            Diario = 3,
            Orden = 4,
            Estadisticas = 5
        }
        public enum CuentaTipo
        {
            ActivoDeudora = 1,
            ActivoAcreedora = 2,
            PasivoDedudora = 3,
            PasivoAcreedora = 4,
            CapitalDeudora = 5,
            CapitalAcreedora = 6,
            ResultadosDeudora = 7,
            ResultadosAcreedora = 8,
            EstadisticasDeudora = 9,
            EstadisticasAcreedora = 10,
            OrdenDeudora = 11,
            OrdenaAcreedora = 12
        }
        public enum MovimientoTipo
        {
            Cargo = 1,
            Abono = 2
        }
        public enum CuentaDeMayor
        {
            Si = 1,
            No = 2,
            Titulo = 3,
            Subtitulo = 4
        }
        public enum MovimientosAlmacen
        {
            EntradaPorCompra = 10,
            EntradaPorCancelacionDeOrdenDeProduccion = 20,
            EntradaPorResultadoDeOrdenDeProduccion = 30,
            TransferenciaEntreAlmacenes = 40,
            SalidaDeAlmacenVale = 50
        }

        #endregion
    }
}
