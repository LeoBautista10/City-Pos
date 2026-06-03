using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.Dtos.TiempoAire
{
    public static class TiempoAireCodes
    {
        public static Dictionary<int, string> ResponseCode = new Dictionary<int, string>()
        {
             {0,"Aprobada o Transacción Exitosa" },
             {1,"Teléfono no Valido"},
             {2,"Destino no disponible (No se pudo abonar)"},
             {3,"Monto no Valido"},
             {4,"Teléfono no susceptible de abono"},
             {5,"Crédito no disponible o saldo Insuficiente"},
             {6 ,"Mantenimiento Telcel en curso"},
             {7 ,"Rechazo por tabla de Transacciones Llena"},
             {8 ,"Rechazo por Timeout interno"},
             {9 ,"Transacción Invalida"},
             {10 ,"No se pudo consultar"},
             {11 ,"Suscripción vigente, solo puede contratar dentro de las últimas 24hrs"},
             {12 ,"Transacción invalida"},
             {14 ,"Activación no permitida para la región"},
             {15 ,"Mantenimiento, reintente más tarde"},
             {22 ,"Subdistribuidor no autorizado para vender"},
             //{22 ,"No es posible conectar con COHOST"},
             {23 ,"TIEMPO DE ESPERA AGOTADO COHOST"},
             //{26 ,"Error en la venta
             {26 ,"Error en la venta,TIEMPO DE ESPERA AGOTADO esperando a CoHOST"},
             {30 ,"Error de formato o Ticket invalido"},
             {34 ,"TRANSACCION YA EXISTENTE"},
             {35 ,"Teléfono no Valido"},
             {41 ,"No existe movimiento"},
             {44 ,"Destino no disponible (No se pudo reversar)"},
             {72 ,"Desconexión de la Telefónica"},
             {73 ,"Telefónica desconectada"},
             {74 ,"Valor invalido en campo"},
             {87 ,"TELEFONO NO VALIDO PARA RECARGA"},
             {91 ,"Telefónica en Mantenimiento"},
             {92 ,"Telefónica en Mantenimiento"},
             {93 ,"Telefónica en Mantenimiento"},
             {96 ,"Telefónica en Mantenimiento"},
             {97 ,"Mantenimiento de la plataforma en curso"},
             {98 ,"Telefónica en Mantenimiento"},
             {99 ,"Telefónica en Mantenimiento"},
             {150 ,"Se exceden Saldo Prepago y/o Limite Crédito"},
             {153 ,"Transacción No existente (proceso de consulta)"},
             {218 ,"Reintente de nuevo por favor"},
             {703 ,"Mantenimiento en Curso"},
             {702 ,"Región no permitida para transaccionar"},
             {999 ,"Mantenimiento de la plataforma en curso"},
             {-1111 ,"Ocurrio un error inesperado"},
        };

        public static Dictionary<int, string> ArcadialCodes = new Dictionary<int, string>()
        {
             {0,"Transacción Exitosa."},
             {1,"Teléfono no válido, El número de teléfono no es prepago de este proveedor o no está activo"},
             {2,"Destino no Disponible Error del proveedor"},
             {3," Monto o producto no valido El SKU del producto o el monto de la operación no es valido"},
             {4 ,"El Teléfono no es válido para abono de tiempo aire"},
             {5,"Crédito no disponible, No tiene crédito disponible para realizar la venta "},
             {6 ,"Mantenimiento en Curso, Ventana de mantenimiento programada."},
             {7 ,"Tabla de Transacciones llena, Error en la escritura en la base de datos."},
             {8,"Timeout Interno No se recibió respuesta a tiempo."},
             {9 ,"Autorizador no disponible,Error del proveedor."},
             {10," Gestor de servicios no disponible, Error en el proveedor Mayor información *264 "},
             {11 ,"Cuenta con una suscripción vigente,Rechazo en el proveedor sólo puede contratar dentro de las últimas 24hrs de la suscripción actual."},
             {12,"actualmente tiene activo otro paquete."},
             {13 ,"Para dar de alta producto de Roaming Internacional debe existir producto nacional; en caso de no tenerlo, no podrá activar el servicio."},
             {14 ,"Activación no permitida para la región,Rechazo por el proveedor, La región no está permitida "},
             {26 ,"No se permiten recargas consecutivas,La transacción inmediata anterior fue realizada a los mimos número de teléfono o referencia"},
             {28 ,"No se permiten recargas al mismo número de teléfono o referencia en menos de 5 minutos"},
             {34 ,"Existe una venta en progreso al mismo numero de teléfono o referencia"},
             {35 ,"Monto maximo alcanzado para el numero,El monto máximo de venta se ha alcanzado en el día para este número o referencia default 3,000 "},
             {66 ,"Error de Base de datos"},
             {30 ,"Error de formato, Alguno de los parámetros no está en el formato correcto "},
             {99 ,"No se puede procesar la transacción ya que hay otra transacción de características similares en proceso,Transacción Duplicada "},
             {65 ,"No existe transacción, La transacción solicitada no existe"},
             {67 ,"Transacción en progreso,La transacción ya se envió al proveedor, y se está esperando su respuesta "},
            {-1111 ,"Ocurrio un error inesperado"}
        };
    }

    public  class  TiempoAireResponse
    {
       public  string Result { get; set; }
       public  int? StatusCodeResponse { get; set; }
       public bool IsSuccess { get; set; }

        public TiempoAireResponse()
        {

        }
    }

}
