using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web;

namespace ITNS.ERP.Services.Stamped
{
    public class CancelInvoice
    {
           
        static private string PatXML_ConTimbre = "";

        public ResponseStamped Cancel(
              string PathPFX
            , string PasswordSAT
            , string UUID
            , string ReceptorRFC
            , string EmisorRFC
            , string UserPac
            , string PasswordPac
            , decimal TotalInvoice
            , string DefaulPath
            , int CompanyID
            , int Folio 
            , bool CurrentAppPruduction
            , Model.System.enums.PacTimbrado CurrentPac
            , string PathCER
            , string PathKEY
            , bool CancelFiscalOnly=false
            )
        {
            try
            {
                string DefaulFolder = HttpContext.Current.Server.MapPath(DefaulPath);
                string pathString = "";
                string DefaulFolderXSLT = HttpContext.Current.Server.MapPath("~/Files/SAT_Files/");

                switch (CurrentPac)
                {
                    case Model.System.enums.PacTimbrado.FacturaCenter:
                        ServiceReferenceFact.RespuestaCFDi respuestaCFDI = new ServiceReferenceFact.RespuestaCFDi();
                        ServiceReferenceFact.TimbradoClient oTimbrado = new ServiceReferenceFact.TimbradoClient();



                        respuestaCFDI = oTimbrado.VerStatus(UserPac, PasswordPac, UUID, double.Parse(TotalInvoice.ToString()), EmisorRFC, ReceptorRFC);
                         
                        if (!CurrentAppPruduction)// si no esta en produccion pasa en atumatico a vigente, esto para poder hacer pruebas
                            respuestaCFDI.Mensaje = "Vigente";


                        if (respuestaCFDI.Mensaje == "Vigente")
                        {
                              
                            if (CancelFiscalOnly)
                                pathString = Path.Combine(DefaulFolder, CompanyID.ToString(), "Manual", "Cancelacion", Folio.ToString());
                            else
                                pathString = Path.Combine(DefaulFolder, CompanyID.ToString(), "Cancelacion", Folio.ToString());


                            Directory.CreateDirectory(pathString);

                            //if (!File.Exists(pathString + @"\" + Folio + "_Timbrado.xml"))
                            //{
                            FileStream fs_t = null;
                            using (fs_t = File.Create(pathString + @"\" + Folio + "_Timbrado.xml"))
                            {
                            }
                            //} 

                            byte[] bPFX = File.ReadAllBytes(PathPFX);

                            PatXML_ConTimbre = pathString + @"\" + Folio + "_Timbrado.xml";

                            ServiceReferenceFact.RespuestaCFDi respuestaCFDII = new ServiceReferenceFact.RespuestaCFDi();

                            if (CurrentAppPruduction)
                            {
                                ///productivo
                                ///Se manda al pac a cancelar
                                //respuestaCFDII = oTimbrado.CancelarAsincrono(UserPac, PasswordPac, bPFX, UUID, PasswordSAT, double.Parse(TotalInvoice.ToString()), CompanyRFC, CustomerRFC);
                                respuestaCFDII = oTimbrado.CancelarAsincrono(UserPac, PasswordPac, bPFX, UUID, PasswordSAT, double.Parse(TotalInvoice.ToString()), EmisorRFC, ReceptorRFC, "02", "");

                                if (respuestaCFDII.Documento == null)
                                {
                                    FileStream fs = null;
                                    using (fs = File.Create(pathString + "/" + Folio + "_log_timbrado.txt"))
                                    {
                                    }
                                    string log = pathString + "/" + Folio + "_log_timbrado.txt";

                                    using (StreamWriter writer =
                                    new StreamWriter(log))
                                    {
                                        writer.Write(DateTime.Now);
                                        writer.WriteLine(Folio);
                                        writer.WriteLine(respuestaCFDII.Mensaje);
                                    }

                                    return new ResponseStamped(respuestaCFDII.Mensaje, true);

                                }
                                else
                                {
                                    File.WriteAllBytes(PatXML_ConTimbre, respuestaCFDII.Documento);
                                    ServiceReferenceFact.RespuestaCFDi respuestaCFDIII = new ServiceReferenceFact.RespuestaCFDi();

                                    respuestaCFDIII = oTimbrado.VerStatus(UserPac, PasswordPac, UUID, double.Parse(TotalInvoice.ToString()), EmisorRFC, ReceptorRFC);


                                    if (respuestaCFDIII.Mensaje == "Cancelado")
                                        return new ResponseStamped("9", false);
                                    else
                                        return new ResponseStamped("8", false);
                                }
                            }
                            else
                            {
                                ///Pruebas
                                return new ResponseStamped("9", false);
                            }
                        }
                        else
                        {
                            if (respuestaCFDI.Mensaje == "No Encontrado")
                                return new ResponseStamped(Resource.ErrorNofountInvoiceSat, true);
                            else
                                return new ResponseStamped(Resource.ErrorCancelInvoice, true);
                        }

                        break;

                    case Model.System.enums.PacTimbrado.SolucionFactible:
                        string prod_endpoint = "TimbradoEndpoint_PRODUCCION";
                        string test_endpoint = "TimbradoEndpoint_TESTING";

                        TimbrarCFDIPac2.TimbradoPortTypeClient portClient = null;
                        portClient = (CurrentAppPruduction)
                            ? new TimbrarCFDIPac2.TimbradoPortTypeClient(prod_endpoint)
                            : portClient = new TimbrarCFDIPac2.TimbradoPortTypeClient(test_endpoint);

                        if (CancelFiscalOnly)
                            pathString = Path.Combine(DefaulFolder, CompanyID.ToString(), "Manual", "Cancelacion", Folio.ToString());
                        else
                            pathString = Path.Combine(DefaulFolder, CompanyID.ToString(), "Cancelacion", Folio.ToString());
                        try
                        {

                            string[] UUIDs = new string[1];

                            UUIDs[0] = UUID + "|02|";

                            System.Console.WriteLine("Sending request...");
                            System.Console.WriteLine("EndPoint = " + portClient.Endpoint.Address);

                            var derCertCSD = File.ReadAllBytes(DefaulFolderXSLT + PathCER);
                            var derKeyCSD = File.ReadAllBytes(DefaulFolderXSLT + PathKEY);

                            TimbrarCFDIPac2.CFDICancelacion response = portClient.cancelar(UserPac, PasswordPac, UUIDs, derCertCSD, derKeyCSD, PasswordSAT);

                            System.Console.WriteLine("Información de la transacción");
                            System.Console.WriteLine(response.status);
                            System.Console.WriteLine(response.mensaje);
                            System.Console.WriteLine("Resultados recibidos" + response.resultados.Length);
                            TimbrarCFDIPac2.CFDIResultadoCancelacion[] resultados = response.resultados;

                            Console.WriteLine(resultados);

                            if (resultados[0].status == 200)
                            {
                                return new ResponseStamped("9", false);
                            }
                            else
                            {
                                if (CurrentAppPruduction == false)
                                    return new ResponseStamped("9", false);
                                else
                                    return new ResponseStamped("8", false);
                                
                            }

                        }
                        catch (Exception ex)
                        { 
                            //return false;
                            return new ResponseStamped(ex.StackTrace, true);

                        }
                        break;
                }
            }
            catch
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);

            }
            return new ResponseStamped(Resource.AnUnexpectedError, true);
        } 

        public ResponseStamped Cancel_01(
      string PathPFX
    , string PasswordSAT
    , string UUID
    , string ReceptorRFC
    , string EmisorRFC
    , string UserPac
    , string PasswordPac
    , decimal TotalInvoice
    , string DefaulPath
    , int CompanyID
    , int Folio
    , bool CurrentAppPruduction
    , string UUID_Sustitucion
    , Model.System.enums.PacTimbrado CurrentPac
    , string PathCER
    , string PathKEY
    , bool CancelFiscalOnly = false
            )
        {
            try
            {

                string DefaulFolder = HttpContext.Current.Server.MapPath(DefaulPath);
                string pathString = "";
                string DefaulFolderXSLT = HttpContext.Current.Server.MapPath("~/Files/SAT_Files/");

                switch (CurrentPac)
                {
                    case Model.System.enums.PacTimbrado.FacturaCenter:
                        ServiceReferenceFact.RespuestaCFDi respuestaCFDI = new ServiceReferenceFact.RespuestaCFDi();
                        ServiceReferenceFact.TimbradoClient oTimbrado = new ServiceReferenceFact.TimbradoClient();

                        respuestaCFDI = oTimbrado.VerStatus(UserPac, PasswordPac, UUID, double.Parse(TotalInvoice.ToString()), EmisorRFC, ReceptorRFC);


                        if (!CurrentAppPruduction)// si no esta en produccion pasa en atumatico a vigente, esto para poder hacer pruebas
                            respuestaCFDI.Mensaje = "Vigente";


                        if (respuestaCFDI.Mensaje == "Vigente")
                        {

                            if (CancelFiscalOnly)
                                pathString = Path.Combine(DefaulFolder, CompanyID.ToString(), "Manual", "Cancelacion", Folio.ToString());
                            else
                                pathString = Path.Combine(DefaulFolder, CompanyID.ToString(), "Cancelacion", Folio.ToString());


                            Directory.CreateDirectory(pathString);

                            FileStream fs_t = null;
                            using (fs_t = File.Create(pathString + @"\" + Folio + "_Timbrado.xml"))
                            {
                            }

                            byte[] bPFX = File.ReadAllBytes(PathPFX);

                            PatXML_ConTimbre = pathString + @"\" + Folio + "_Timbrado.xml";

                            ServiceReferenceFact.RespuestaCFDi respuestaCFDII = new ServiceReferenceFact.RespuestaCFDi();

                            if (CurrentAppPruduction)
                            {
                                ///productivo
                                ///Se manda al pac a cancelar 
                                respuestaCFDII = oTimbrado.CancelarAsincrono(UserPac, PasswordPac, bPFX, UUID, PasswordSAT, double.Parse(TotalInvoice.ToString()), EmisorRFC, ReceptorRFC, "01", UUID_Sustitucion);

                                if (respuestaCFDII.Documento == null)
                                {
                                    FileStream fs = null;
                                    using (fs = File.Create(pathString + "/" + Folio + "_log_timbrado.txt"))
                                    {
                                    }
                                    string log = pathString + "/" + Folio + "_log_timbrado.txt";

                                    using (StreamWriter writer =
                                    new StreamWriter(log))
                                    {
                                        writer.Write(DateTime.Now);
                                        writer.WriteLine(Folio);
                                        writer.WriteLine(respuestaCFDII.Mensaje);
                                    }

                                    return new ResponseStamped(respuestaCFDII.Mensaje, true);

                                }
                                else
                                {
                                    File.WriteAllBytes(PatXML_ConTimbre, respuestaCFDII.Documento);
                                    ServiceReferenceFact.RespuestaCFDi respuestaCFDIII = new ServiceReferenceFact.RespuestaCFDi();

                                    respuestaCFDIII = oTimbrado.VerStatus(UserPac, PasswordPac, UUID, double.Parse(TotalInvoice.ToString()), EmisorRFC, ReceptorRFC);


                                    if (respuestaCFDIII.Mensaje == "Cancelado")
                                        return new ResponseStamped("9", false);
                                    else
                                        return new ResponseStamped("8", false);
                                }
                            }
                            else
                            {
                                ///Pruebas
                                return new ResponseStamped("9", false);
                            }
                        }
                        else
                        {
                            if (respuestaCFDI.Mensaje == "No Encontrado")
                                return new ResponseStamped(Resource.ErrorNofountInvoiceSat, true);
                            else
                                return new ResponseStamped(Resource.ErrorCancelInvoice, true);
                        }

                        break;

                    case Model.System.enums.PacTimbrado.SolucionFactible:
                        string prod_endpoint = "TimbradoEndpoint_PRODUCCION";
                        string test_endpoint = "TimbradoEndpoint_TESTING";

                        TimbrarCFDIPac2.TimbradoPortTypeClient portClient = null;
                        portClient = (CurrentAppPruduction)
                            ? new TimbrarCFDIPac2.TimbradoPortTypeClient(prod_endpoint)
                            : portClient = new TimbrarCFDIPac2.TimbradoPortTypeClient(test_endpoint);
                         
                        if (CancelFiscalOnly)
                            pathString = Path.Combine(DefaulFolder, CompanyID.ToString(), "Manual", "Cancelacion", Folio.ToString());
                        else
                            pathString = Path.Combine(DefaulFolder, CompanyID.ToString(), "Cancelacion", Folio.ToString());
                        try
                        { 
                             
                            string[] UUIDs = new string[1];

                            UUIDs[0] =UUID+"|01|"+UUID_Sustitucion;

                            System.Console.WriteLine("Sending request...");
                            System.Console.WriteLine("EndPoint = " + portClient.Endpoint.Address);

                            var derCertCSD = File.ReadAllBytes(DefaulFolderXSLT+PathCER) ;
                            var derKeyCSD = File.ReadAllBytes(DefaulFolderXSLT + PathKEY) ;

                            TimbrarCFDIPac2.CFDICancelacion response = portClient.cancelar(UserPac, PasswordPac, UUIDs, derCertCSD, derKeyCSD, PasswordSAT);

                            System.Console.WriteLine("Información de la transacción");
                            System.Console.WriteLine(response.status);
                            System.Console.WriteLine(response.mensaje);
                            System.Console.WriteLine("Resultados recibidos" + response.resultados.Length);
                            TimbrarCFDIPac2.CFDIResultadoCancelacion[] resultados = response.resultados;

                            Console.WriteLine(resultados);

                            if (resultados[0].status == 200)
                            { 
                                return new ResponseStamped("9", false); 
                            }
                            else
                            {  
                                return new ResponseStamped("8", false);
                            } 

                        }
                        catch (Exception ex)
                        {
                             
                            //return false;
                            return new ResponseStamped(ex.StackTrace, true); 
                             
                        }
                        break;

                }

                return new ResponseStamped(Resource.ErrorCancelInvoice, true);

            }
            catch
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);

            }

        }

    }
}
