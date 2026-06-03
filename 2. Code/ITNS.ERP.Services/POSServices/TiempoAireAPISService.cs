
using System;

namespace ITNS.ERP.Services.POSServices.TiempoAire
{
    public interface ITiempoAireAPISService
    {
     RecargasTiempoAireService.sku[] GetServices(string User, string Password);
        string RealizarRecarga2(string Usuario, string Password, string CodigoEmpresa, int Sucursal, string CodigoServicio, string CodigoServicio2, string Telefono, decimal Value, int IdTicket, DateTime HoraLocal, bool reintento);
        
    }
    public class TiempoAireAPISService : ITiempoAireAPISService
    {
        // using System.Xml.Serialization;
        // XmlSerializer serializer = new XmlSerializer(typeof(Envelope));
        // using (StringReader reader = new StringReader(xml))
        // {
        //    var test = (Envelope)serializer.Deserialize(reader);
        // }
        public RecargasTiempoAireService.sku[] GetServices(string UserName, string Password)
        {

            var TiempoAireClient = new RecargasTiempoAireService.ServicioClient("ServicioPort");
            TiempoAireClient.ClientCredentials.UserName.UserName = UserName;
            TiempoAireClient.ClientCredentials.UserName.Password = Password;

            RecargasTiempoAireService.sku[] ResponseEmpty = null;

            try
            {
                var Response = TiempoAireClient.catalogoServicios();

                if (Response.respuesta.codigoRespuesta == 0)
                {
                    return Response.sku;
                }
                else
                {

                    return ResponseEmpty;
                }
            }
            catch (Exception e)
            {

               return ResponseEmpty;
            }


            

        }

        public  string RealizarRecarga2(string Usuario, string Password,string CodigoEmpresa, int Sucursal, string CodigoServicio, string CodigoServicio2, string Telefono,decimal Value, int IdTicket,  DateTime HoraLocal, bool reintento)
        {

            //Stopwatch timeMeasure = new Stopwatch();
            //timeMeasure.Start();


            RecargasTiempoAire2Service.Conex_solicitarRequest solicitarRequest = new RecargasTiempoAire2Service.Conex_solicitarRequest();

            if (solicitarRequest.Body == null)
                solicitarRequest.Body = new RecargasTiempoAire2Service.Conex_solicitarRequestBody();



            solicitarRequest.Body.INI =Usuario ;// "battycell"; //usuario
            solicitarRequest.Body.IDENT = "+JNS0/bAa/=hOA7FbL#b8PfEhYaGTn";//fijo
            solicitarRequest.Body.AP = "Selia";//fijo

            solicitarRequest.Body._0 =reintento? "74LidarR":"";
            solicitarRequest.Body._1 = Sucursal.ToString();//Tienda
            solicitarRequest.Body._2 = "001";//Id Caja
            solicitarRequest.Body._3 = string.Format("{0:yyyyMMddHHmmss}", HoraLocal) ;//Fecha y Hora

            solicitarRequest.Body._7 = CodigoServicio;//Codigo Trxtype
            solicitarRequest.Body._82 = Telefono;//No. Teléfono con 10 dígitos

            solicitarRequest.Body._45 =((int)decimal.Truncate(Value)).ToString();//monto en centavos
            solicitarRequest.Body._19 = IdTicket.ToString();//Ticket de caja a 8 digitos
            solicitarRequest.Body._163 = CodigoServicio2;//txrsubtype
            solicitarRequest.Body._161 = CodigoEmpresa;//Código de empresa Proporcionado por MAS CELULAr
            solicitarRequest.Body.FIN = Password;//"2LXjgRqr";//COntraseña

            RecargasTiempoAire2Service.SamConexSoapClient client = new RecargasTiempoAire2Service.SamConexSoapClient();
            client.ChannelFactory.Endpoint.Binding.SendTimeout = TimeSpan.FromSeconds(46);

            return  client.Conex_solicitar(solicitarRequest.Body.INI, solicitarRequest.Body.IDENT, solicitarRequest.Body.AP, solicitarRequest.Body._0, solicitarRequest.Body._1,
                solicitarRequest.Body._2, solicitarRequest.Body._3, solicitarRequest.Body._7, solicitarRequest.Body._82, solicitarRequest.Body._45, solicitarRequest.Body._19,
                solicitarRequest.Body._163, solicitarRequest.Body._161, solicitarRequest.Body.FIN);
        }

    }

    
}
