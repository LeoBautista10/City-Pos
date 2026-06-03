using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Credito
{
    public class dtoSolicitudFolioAutorizacion
    {
        public int TipoFolio { get; set; }
        public string BasePath { get; set; }
        public int CurrentCompanyId { get; set; }
        public int CurrentUserId { get; set; }
        public int CreditoId { get; set; }
        public string CURP { get; set; }
        public string ine_frontBase64 { get; set; }
        public string ine_backBase64 { get; set; }
        public string selfieBase64 { get; set; }
        public string imei { get; set; }
        public string motivo_cancelacion { get; set; }
        public string f1Base64 { get; set; }
        public string f2Base64 { get; set; }
        public string f3Base64 { get; set; }
        public string f4Base64 { get; set; }
        public string f5Base64 { get; set; }
        public string f6Base64 { get; set; }
    }
}
