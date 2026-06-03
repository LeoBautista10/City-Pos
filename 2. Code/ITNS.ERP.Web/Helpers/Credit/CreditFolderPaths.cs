using ITNS.ERP.Data;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.Credit
{
    public class CreditFolderPaths
    {
        public static string CustomerFolder(int CompanyId, int CustomerId) {
            string result = ValorParametro("RutaArchivos", "RutaArchivosCliente");
            result = result.Replace("[CustomerId]", CustomerId.ToString());
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public static string CustomerPersonalProofFolder(int CompanyId, int CustomerId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosClienteIdentificacion");
            result = result.Replace("[CustomerId]", CustomerId.ToString());
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public static string CustomerPersonalProofOfAddressFolder(int CompanyId, int CustomerId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosClienteDireccion");
            result = result.Replace("[CustomerId]", CustomerId.ToString());
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public static string AdvertisingFolder(int CompanyId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosPublicidad");
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public static string CreditCancelFolder(int CompanyId, int CreditId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosCreditoCancelacion");
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("[CreditId]", CreditId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public static string CreditPayDayChangeFolder(int CompanyId, int CreditId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosCreditoCambioDiaPago");
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("[CreditId]", CreditId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public static string CreditReturnFolder(int CompanyId, int CreditId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosCreditoDevolucion");
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("[CreditId]", CreditId.ToString());
            result = result.Replace("~", "");
            return result;
        }

        public static string CreditSwapFolder(int CompanyId, int CreditId)
        {
            string result = ValorParametro("RutaArchivos", "RutaArchivosCreditoSwap");
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("[CreditId]", CreditId.ToString());
            result = result.Replace("~", "");
            return result;
        }

        public static string ValorParametro(string Category, string Name) {
            string result = string.Empty;
            using (ERPContext _context = new ERPContext())
            {
                var Parametro = _context.CreParametros.Single(a => a.Categoria == Category && a.Nombre == Name);
                if (Parametro != null)
                {
                    result = Parametro.Valor.Trim();
                }
            }
            return result;
        }
    }
}