using ITNS.ERP.Services.POSServices.Dtos;
using ITNS.ERP.Services.POSServices.Dtos.Hit;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace ITNS.ERP.Services.POSServices
{
    public interface IHitServices
    {
        Respuesta ConsultaSaldo(string cuenta);
        Respuesta Recarga(string producto, string telefono, decimal importe, DateTime fechaCliente, string cuenta = "", string identificador = "");
        Respuesta Servicio(string servicio, string referencia, decimal importe, DateTime fechaCliente, string telefono, string correoElectronico = "", string cuenta = "", string identificador = "");
        Respuesta Pin(string pin, string telefono, decimal importe, DateTime fechaCliente, string correoElectronico = "", string cuenta = "", string identificador = "");
        Respuesta Paquete(string paquete, string telefono, decimal importe, DateTime fechaCliente, string cuenta = "", string identificador = "");
        Respuesta ConsultarTransaccion(string identificador, string cuenta = "");
        void SetCredentials(string UserName, string Password, bool ProjectInProduction);
    }
    public class HitServices : IHitServices
    {

        private string _user;
        private string _password;
        private  bool _ProjectInProduction;
        private string _EdpointHost;

        private readonly string[] CodesReintentos = { "-1","08", "28","17", "18"};
        private readonly string[] CodesNoReintentos = { "00","01","02","03","04","05","06","07","10","11","12","13","14","15","16","19"
        ,"20","21","22","23","24","25","26","27","29"};


        public void SetCredentials(string userName, string password, bool ProjectInProduction)
        {
            _user = userName;
            _password = EncryptionService.Decrypt(password) ;
            _ProjectInProduction = ProjectInProduction;
            _EdpointHost = _ProjectInProduction ? "Hit_Production" : "Hit_Testing";

        }

        public Respuesta ConsultaSaldo(string cuenta = "")
        {

            using (var clienteHit = new HitService.OperacionesClient(_EdpointHost))
            {
                clienteHit.ClientCredentials.UserName.UserName = _user;
                clienteHit.ClientCredentials.UserName.Password = _password;
                clienteHit.Open();
                var resultado = clienteHit.ConsultarSaldo(null);
                var xml = XDocument.Parse(resultado);
                var respuesta = new Respuesta();
                try
                {
                    if (xml.Root != null)
                    {
                        respuesta.Codigo = xml.Root.Attribute("Código")?.Value;
                        var datosElement = xml.Root.Element("Datos");
                        if (datosElement != null)
                        {
                            foreach (var dato in datosElement.Elements("Dato"))
                            {
                                var nombre = dato.Attribute("Nombre")?.Value;
                                var valor = dato.Attribute("Valor")?.Value;
                                if (!string.IsNullOrEmpty(nombre) && !string.IsNullOrEmpty(valor))
                                {
                                    respuesta.Datos.Add(new DatosRespuesta
                                    {
                                        Nombre = nombre,
                                        Valor = valor
                                    });
                                }
                            }
                        }
                        else
                        {
                            ///no contiene datos
                        }
                    }
                }
                catch (Exception e)
                {

                    throw;
                }
                
                return respuesta;
            }
        }

        public Respuesta Recarga(string producto, string telefono, decimal importe, DateTime fechaCliente, string cuenta = "",string identificador = "")
        {
            using (var clienteHit = new HitService.OperacionesClient(_EdpointHost))
            {
                clienteHit.ChannelFactory.Endpoint.Binding.SendTimeout = TimeSpan.FromSeconds(56);

                var fechaFomatter = string.Format("{0:yyyyMMddHHmmss}", fechaCliente);
                clienteHit.ClientCredentials.UserName.UserName = _user;
                clienteHit.ClientCredentials.UserName.Password = _password;
                var respuesta = new Respuesta();
                var timeHit = Stopwatch.StartNew();
                try
                {
                    clienteHit.Open();
                    var resultado = clienteHit.Recarga(producto, telefono, importe, fechaFomatter, cuenta, identificador);
                    var xml = XDocument.Parse(resultado);
                    

                    if (xml.Root != null)
                    {
                        respuesta.Codigo = xml.Root.Attribute("Código")?.Value;
                       
                            
                        respuesta.Descripcion = xml.Root.Attribute("Descripción")?.Value;
                        respuesta.Sugerencia = xml.Root.Attribute("Sugerencia")?.Value;
                        respuesta.Referencia = xml.Root.Attribute("Referencia")?.Value;
                        var datosElement = xml.Root.Element("Datos");
                        if (datosElement != null)
                        {
                            foreach (var dato in datosElement.Elements("Dato"))
                            {
                                var nombre = dato.Attribute("Nombre")?.Value;
                                var valor = dato.Attribute("Valor")?.Value;
                                if (!string.IsNullOrEmpty(nombre) && !string.IsNullOrEmpty(valor))
                                {
                                    respuesta.Datos.Add(new DatosRespuesta
                                    {
                                        Nombre = nombre,
                                        Valor = valor
                                    });
                                }
                            }
                        }
                        if (CodesReintentos.Contains(respuesta.Codigo) || (respuesta.Codigo == "00" && !respuesta.Datos.Any()))
                        {
                            respuesta = Reintentos(timeHit, identificador, cuenta);
                            if (respuesta.Datos.Count() > 0)
                            {
                                respuesta.Codigo = respuesta.Datos.First(x => x.Nombre == "Código Respuesta").Valor;
                                respuesta.Descripcion = respuesta.Datos.First(x => x.Nombre == "Respuesta").Valor;
                            }
                        }
                        else
                        {
                            
                        }
                    }

                }
                catch (TimeoutException) 
                {
                
                    respuesta = Reintentos(timeHit, identificador, cuenta);
                    if (respuesta.Datos.Count() > 0)
                    {
                        respuesta.Codigo = respuesta.Datos.First(x => x.Nombre == "Código Respuesta").Valor;
                        respuesta.Descripcion = respuesta.Datos.First(x => x.Nombre == "Respuesta").Valor;
                    }
                }
                catch (Exception)
                {

                    throw;
                }
             

                return respuesta;

            }
        }
        public Respuesta Servicio(string servicio, string referencia, decimal importe, DateTime fechaCliente, string telefono, string correoElectronico = "", string cuenta = "", string identificador = "")
        {
            using (var clienteHit = new HitService.OperacionesClient(_EdpointHost))
            {
                clienteHit.ChannelFactory.Endpoint.Binding.SendTimeout = TimeSpan.FromSeconds(56);
                var fechaFomatter = string.Format("{0:yyyyMMddHHmmss}", fechaCliente);
                clienteHit.ClientCredentials.UserName.UserName = _user;
                clienteHit.ClientCredentials.UserName.Password = _password;
                
               
               
                var respuesta = new Respuesta();
                var timeHit = Stopwatch.StartNew();
                try
                {
                    clienteHit.Open();
                    var resultado = clienteHit.Servicio(servicio, referencia, importe, fechaFomatter, telefono, correoElectronico, cuenta, identificador);
                    var xml = XDocument.Parse(resultado);

                    if (xml.Root != null)
                    {
                        respuesta.Codigo = xml.Root.Attribute("Código")?.Value;
                        respuesta.Descripcion = xml.Root.Attribute("Descripción")?.Value;
                        respuesta.Sugerencia = xml.Root.Attribute("Sugerencia")?.Value;
                        respuesta.Referencia = xml.Root.Attribute("Referencia")?.Value;
                        var datosElement = xml.Root.Element("Datos");
                        if (datosElement != null)
                        {
                            foreach (var dato in datosElement.Elements("Dato"))
                            {
                                var nombre = dato.Attribute("Nombre")?.Value;
                                var valor = dato.Attribute("Valor")?.Value;
                                if (!string.IsNullOrEmpty(nombre) && !string.IsNullOrEmpty(valor))
                                {
                                    respuesta.Datos.Add(new DatosRespuesta
                                    {
                                        Nombre = nombre,
                                        Valor = valor
                                    });
                                }
                            }
                        }
                        if (CodesReintentos.Contains(respuesta.Codigo) || (respuesta.Codigo == "00" && !respuesta.Datos.Any()))
                        {
                            respuesta = Reintentos(timeHit, identificador, cuenta);
                            if (respuesta.Datos.Count() > 0)
                            {
                                respuesta.Codigo = respuesta.Datos.First(x => x.Nombre == "Código Respuesta").Valor;
                                respuesta.Descripcion = respuesta.Datos.First(x => x.Nombre == "Respuesta").Valor;
                            }
                        }
                        else
                        {
                            ///no contiene datos
                        }
                    }
                }
                catch (TimeoutException)
                {
                    respuesta = Reintentos(timeHit, identificador, cuenta);
                    if (respuesta.Datos.Count() > 0)
                    {
                        respuesta.Codigo = respuesta.Datos.First(x => x.Nombre == "Código Respuesta").Valor;
                        respuesta.Descripcion = respuesta.Datos.First(x => x.Nombre == "Respuesta").Valor;
                    }
                }
                catch (Exception e)
                {

                    throw;
                }
             
                return respuesta;
            }
        }
        public Respuesta Pin(string pin, string telefono, decimal importe, DateTime fechaCliente, string correoElectronico= "", string cuenta = "", string identificador = "")
        {
            _Utils._Utilities.AddLog2($"Pin Operacion start { DateTime.Now},Identificador: {identificador} PIn: {pin}, Tel: {telefono}, Importe: {importe}, email: {correoElectronico}  ");
            
            

            using (var clienteHit = new HitService.OperacionesClient(_EdpointHost))
            {
                clienteHit.ChannelFactory.Endpoint.Binding.SendTimeout = TimeSpan.FromSeconds(56);

                var fechaFomatter = string.Format("{0:yyyyMMddHHmmss}", fechaCliente);
                clienteHit.ClientCredentials.UserName.UserName = _user;
                clienteHit.ClientCredentials.UserName.Password = _password;
                var respuesta = new Respuesta();
                var timeHit = Stopwatch.StartNew();
                try
                {
                    clienteHit.Open();
                    var resultado = clienteHit.Pin(pin, telefono, importe, fechaFomatter, correoElectronico, cuenta, identificador);
                    var xml = XDocument.Parse(resultado);

                    if (xml.Root != null)
                    {
                        _Utils._Utilities.AddLog2(xml.ToString());

                        respuesta.Codigo = xml.Root.Attribute("Código")?.Value;
                        respuesta.Descripcion = xml.Root.Attribute("Descripción")?.Value;
                        respuesta.Sugerencia = xml.Root.Attribute("Sugerencia")?.Value;
                        respuesta.Referencia = xml.Root.Attribute("Referencia")?.Value;
                        var datosElement = xml.Root.Element("Datos");
                        if (datosElement != null)
                        {
                            foreach (var dato in datosElement.Elements("Dato"))
                            {
                                var nombre = dato.Attribute("Nombre")?.Value;
                                var valor = dato.Attribute("Valor")?.Value;
                                if (!string.IsNullOrEmpty(nombre) && !string.IsNullOrEmpty(valor))
                                {
                                    respuesta.Datos.Add(new DatosRespuesta
                                    {
                                        Nombre = nombre,
                                        Valor = valor
                                    });
                                }
                            }
                        }
                        if (CodesReintentos.Contains(respuesta.Codigo) || (respuesta.Codigo == "00" && !respuesta.Datos.Any()))
                        {
                            respuesta = Reintentos(timeHit, identificador, cuenta);
                            if (respuesta.Datos.Count() > 0)
                            {
                                respuesta.Codigo = respuesta.Datos.First(x => x.Nombre == "Código Respuesta").Valor;
                                respuesta.Descripcion = respuesta.Datos.First(x => x.Nombre == "Respuesta").Valor;
                            }
                        }
                        else
                        {
                            ///no contiene datos
                        }
                    }
                }
                catch (TimeoutException)
                {
                    respuesta = Reintentos(timeHit, identificador, cuenta);
                    if (respuesta.Datos.Count() > 0)
                    {
                        respuesta.Codigo = respuesta.Datos.First(x => x.Nombre == "Código Respuesta").Valor;
                        respuesta.Descripcion = respuesta.Datos.First(x => x.Nombre == "Respuesta").Valor;
                    }

                }
              
                catch (Exception e)
                {

                    _Utils._Utilities.AddLog2("Error al generar la venta Paquete" + identificador);
                    _Utils._Utilities.AddLog2(e.Message);
                    _Utils._Utilities.AddLog2(e.InnerException?.Message);
                }
               
                return respuesta;
            }
        }

        public Respuesta Paquete(string paquete, string telefono, decimal importe, DateTime fechaCliente, string cuenta = "", string identificador = "")
        {
            using (var clienteHit = new HitService.OperacionesClient(_EdpointHost))
            {
                clienteHit.ChannelFactory.Endpoint.Binding.SendTimeout = TimeSpan.FromSeconds(56);
                var fechaFomatter = string.Format("{0:yyyyMMddHHmmss}", fechaCliente);
                clienteHit.ClientCredentials.UserName.UserName = _user;
                clienteHit.ClientCredentials.UserName.Password = _password;



                var respuesta = new Respuesta();
                var timeHit = Stopwatch.StartNew();
               
                try
                {
                    clienteHit.Open();
                    var resultado = clienteHit.Paquete(paquete, telefono, importe, fechaFomatter, cuenta, identificador);
                    var xml = XDocument.Parse(resultado);
                    if (xml.Root != null)
                    {
                        respuesta.Codigo = xml.Root.Attribute("Código")?.Value;
                        respuesta.Descripcion = xml.Root.Attribute("Descripción")?.Value;
                        respuesta.Sugerencia = xml.Root.Attribute("Sugerencia")?.Value;
                        respuesta.Referencia = xml.Root.Attribute("Referencia")?.Value;
                        var datosElement = xml.Root.Element("Datos");
                        if (datosElement != null)
                        {
                            foreach (var dato in datosElement.Elements("Dato"))
                            {
                                var nombre = dato.Attribute("Nombre")?.Value;
                                var valor = dato.Attribute("Valor")?.Value;
                                if (!string.IsNullOrEmpty(nombre) && !string.IsNullOrEmpty(valor))
                                {
                                    respuesta.Datos.Add(new DatosRespuesta
                                    {
                                        Nombre = nombre,
                                        Valor = valor
                                    });
                                }
                            }
                        }
                        if (CodesReintentos.Contains(respuesta.Codigo) || (respuesta.Codigo == "00" && !respuesta.Datos.Any()))
                        {
                            respuesta = Reintentos(timeHit, identificador, cuenta);
                            if (respuesta.Datos.Count() > 0)
                            {
                                respuesta.Codigo = respuesta.Datos.First(x => x.Nombre == "Código Respuesta").Valor;
                                respuesta.Descripcion = respuesta.Datos.First(x => x.Nombre == "Respuesta").Valor;
                            }
                        }
                        else
                        {
                            ///no contiene datos
                        }
                    }
                }
                catch (TimeoutException)
                {
                    respuesta = Reintentos(timeHit, identificador, cuenta);
                    if (respuesta.Datos.Count() > 0)
                    {
                        respuesta.Codigo = respuesta.Datos.First(x => x.Nombre == "Código Respuesta").Valor;
                        respuesta.Descripcion = respuesta.Datos.First(x => x.Nombre == "Respuesta").Valor;
                    }
                }
                catch (Exception e)
                {

                    _Utils._Utilities.AddLog2("Error al generar la venta Paquete" + identificador);
                    _Utils._Utilities.AddLog2(e.Message);
                    _Utils._Utilities.AddLog2(e.InnerException?.Message);
                }
                //var serializer = new XmlSerializer(typeof(Respuesta));
                //using (var sw = new StringWriter())
                //{
                //    serializer.Serialize(sw, respuesta);
                //    string xml = sw.ToString();


                //}
                return respuesta;
            }
        }
        
        private Respuesta Reintentos (Stopwatch timeHit, string identificador, string cuenta = "")
        {
            _Utils._Utilities.AddLog2($"Reintentos=>");
            Respuesta reference = null;
            int intentos = 0;
            while (timeHit.Elapsed.TotalSeconds < 65)
            {
                intentos++;
                try
                {
               
                    reference = ConsultarTransaccion(identificador, cuenta);
                    var codigoResp = reference.Datos
                                                .FirstOrDefault(x => x.Nombre == "Código Respuesta");
                    _Utils._Utilities.AddLog2($"Intento #{intentos} - Código respuesta (DATOS): {codigoResp?.Valor ?? "SIN VALOR"}");
                    if (reference.Codigo == "00" &&
                        codigoResp != null &&
                        CodesNoReintentos.Contains(codigoResp.Valor))
                        break;
                }
                catch
                {

                }
                Thread.Sleep(2000);
            }

            timeHit.Stop();

            _Utils._Utilities.AddLog2($"Total de intentos realizados: {intentos}");

            return reference;

        }

        public Respuesta ConsultarTransaccion(string identificador, string cuenta = "")
        {
            using (var clienteHit = new HitService.OperacionesClient(_EdpointHost))
            {
               
                clienteHit.ClientCredentials.UserName.UserName = _user;
                clienteHit.ClientCredentials.UserName.Password = _password;
                clienteHit.Open();
                var resultado = clienteHit.ConsultarTransaccion(identificador, cuenta);
                var xml = XDocument.Parse(resultado);
                var respuesta = new Respuesta();
                try
                {
                    if (xml.Root != null)
                    {
                        respuesta.Codigo = xml.Root.Attribute("Código")?.Value;
                        respuesta.Descripcion = xml.Root.Attribute("Descripción")?.Value;
                        respuesta.Sugerencia = xml.Root.Attribute("Sugerencia")?.Value;
                        respuesta.Referencia = xml.Root.Attribute("Referencia")?.Value;
                        var datosElement = xml.Root.Element("Datos");
                        if (datosElement != null)
                        {
                            foreach (var dato in datosElement.Elements("Dato"))
                            {
                                var nombre = dato.Attribute("Nombre")?.Value;
                                var valor = dato.Attribute("Valor")?.Value;
                                if (!string.IsNullOrEmpty(nombre) && !string.IsNullOrEmpty(valor))
                                {
                                    respuesta.Datos.Add(new DatosRespuesta
                                    {
                                        Nombre = nombre,
                                        Valor = valor
                                    });
                                }
                            }
                        }
                        else
                        {
                            ///no contiene datos
                        }
                    }
                }
                catch (Exception e)
                {

                    throw;
                }
                _Utils._Utilities.AddLog2(
                        $"Consulta Operacion=> identificador: {identificador}, " +
                        $"Código: {respuesta.Codigo}, " +
                        $"Descripción: {respuesta.Descripcion}, " +
                        $"Sugerencia: {respuesta.Sugerencia}, " +
                        $"Referencia: {respuesta.Referencia}, " +
                        $"Datos: {string.Join(" | ", respuesta.Datos.Select(d => $"{d.Nombre}={d.Valor}"))}"
                        );

                return respuesta;
            }
        }

        /// -- > clienteHit.Transferir no existe en el contexto
        //public string Transferir(string cuentaDestino, decimal importe, string cuentaOrigen = "", string comentarios = "")
        //{
        //    using (var clienteHit = new HitService.OperacionesClient())
        //    {

        //        clienteHit.ClientCredentials.UserName.UserName = _user;
        //        clienteHit.ClientCredentials.UserName.Password = _password;
        //        clienteHit.Open();
        //        var resultado = clienteHit.Transferir(cuentaDestino, importe, cuentaOrigen, comentarios);
        //        return resultado;
        //    }
        //}

    }
}
