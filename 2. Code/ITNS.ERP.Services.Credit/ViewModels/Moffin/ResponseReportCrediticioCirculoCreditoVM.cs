using ITNS.ERP.Services.Credit.ViewModels.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Moffin
{
    public class ResponseReportCrediticioCirculoCreditoVM 
    {
        public MoffinResponseReportCirculoCreditoVM response { get; set; }
    }
    public class MoffinResponseReportCirculoCreditoVM : Response_CC_ReportCrediticioFicoPLDCheckVM
    {

    }
}
