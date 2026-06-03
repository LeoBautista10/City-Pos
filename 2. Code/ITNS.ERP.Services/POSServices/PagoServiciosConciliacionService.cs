using ITNS.ERP.Data.Extensions.Sales.POS;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model.System.enums.Retail;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using WinSCP;

namespace ITNS.ERP.Services.POSServices
{

    /// <summary>
    ///         var date = new DateTime(2025, 05, 16);
    //var FullPath = _pagoServiciosConciliacionService.GenerateReconciliationFile(CurrentCompanyId, date, date, CurrentPathFiles);
    //_pagoServiciosConciliacionService.UploadFileToFTP(FullPath, "sftp.arcadial.lat", "citycellusr");

    /// </summary>
    public interface IPagoServiciosConciliacionService
    {
         string GenerateReconciliationFile(int CompanyId,DateTime Datestart, DateTime DateEnd, string Path);
        bool UploadFileToFTP(string PathFile, string Ftp_Url, string Ftp_User, string PathPPK);
    }

   public class PagoServiciosConciliacionService : IPagoServiciosConciliacionService
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.SA_POS> _POSRepository;
        private readonly IEntityBaseRepository<Model.RetailTypeSale> _RetailTypeSaleRepository;
        #endregion

        #region Constructor
        public PagoServiciosConciliacionService(IEntityBaseRepository<Model.SA_POS> POSRepository,
            IEntityBaseRepository<Model.RetailTypeSale> RetailTypeSaleRepository)
        {
            _POSRepository = POSRepository;
            _RetailTypeSaleRepository = RetailTypeSaleRepository;
        }
        #endregion


        public string GenerateReconciliationFile(int CompanyId, DateTime Datestart, DateTime DateEnd, string PathToSave)
        {
            string ClienteId = "D03";

            var Status = new List<POSStatus>() { POSStatus.VentaCerrada };
            var TypeSaleId = _RetailTypeSaleRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                      a.ExternalConnection != null &&
                                                                      a.ExternalConnection.Code == "ARCADIAL").Id;

            var PosData = _POSRepository.GetPOs(Datestart, DateEnd, CompanyId, null, null, TypeSaleId, null, null, null, "", null, null, null, Status);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(string.Format( "HDR{0}{1}{2}", Datestart.Year, Datestart.Month, Datestart.Day)); 
            int NRegistros = 1;
            string IdCadena = "00001", TiendaId = "00001", IdTerminal = "1000000000";

           
                foreach (var item in PosData)
                {
                    var POItem = item.SA_POSItems.First();
                    string NRegistro = NRegistros.ToString().PadLeft(6, '0');
                    string Fecha = string.Format("{0:yyyyMMdd}", item.Created_Date);
                    string Hora = string.Format("{0:HHmmss}", item.Created_Date);
                    string AuthorizationCode = POItem.AuthorizationCode?.PadLeft(20, '0');
                    string Reference = POItem.PhoneNumber?.PadLeft(40, '0');
                    string SKU = POItem.External_SKU?.PadRight(15, ' ');
                    string TotalItem = ((int)(decimal.Round(POItem.Total, 2) * 100)).ToString().PadLeft(10, '0');
                    string Location = string.Format("{0}{1}{2}", IdCadena, TiendaId, IdTerminal);

                    sb.AppendLine(string.Format("REG{0}{1}{2}{3}{4}{5}{6}{7}", NRegistro,Fecha,Hora,AuthorizationCode,Reference,SKU, TotalItem, Location));

                   
                    NRegistros++;
                }

                sb.Append("TRL");
                sb.Append(NRegistros.ToString().PadLeft(6, '0'));
                int Total = (int)decimal.Round(PosData.Sum(a => a.SA_POSItems.Where(b => !string.IsNullOrEmpty(b.PhoneNumber)).Sum(c => c.Total)), 2) * 100;
                sb.Append(Total.ToString().PadLeft(12, '0'));

                string FIleName = string.Format("{0:yyyyMMdd}{1}.txt", Datestart, ClienteId);
                string FullPath = Path.Combine(PathToSave, FIleName);
                System.IO.File.WriteAllText(FullPath, sb.ToString());
          

           
            return FullPath;
        }

     
        public bool UploadFileToFTP(string PathFile, string Ftp_Url, string Ftp_User, string PathPPK)
        {
            try
            {
                using (SftpClient sftpClient = new SftpClient(GetSftpConnection
                                                 (Ftp_Url, Ftp_User, 22, PathPPK)))// @"H:\citycellusr.ppk")))
                {
                    Console.WriteLine("Connect to server");
                    sftpClient.Connect();
                    Console.WriteLine("Creating FileStream object to stream a file");
                    using (FileStream fs = new FileStream(PathFile, FileMode.Open))
                    {
                        sftpClient.BufferSize = 1024;
                        sftpClient.UploadFile(fs,string.Format("data/out/{0}",Path.GetFileName(PathFile)) , true);
                        
                    }
                    sftpClient.Dispose();
                }

            }
            catch (Exception e)
            {

                return false;
            }
            return true;
        }

        private static ConnectionInfo GetSftpConnection(string host, string username, int port, string publicKeyPath)
        {
            return new ConnectionInfo(host, port, username, privateKeyObject(username, publicKeyPath));
        }

        private static AuthenticationMethod[] privateKeyObject(string username, string publicKeyPath)
        {
            PrivateKeyFile privateKeyFile = new PrivateKeyFile(publicKeyPath);
            PrivateKeyAuthenticationMethod privateKeyAuthenticationMethod =
               new PrivateKeyAuthenticationMethod(username, privateKeyFile);
            return new AuthenticationMethod[] { privateKeyAuthenticationMethod };
        }
    }
}
