using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.CirculoCredito
{
    public class CirculoCreditoGuardIAnScoreVM
    {
        public GuardIAnCreditReportVM creditReport { get; set; }

    }
    public class GuardIAnCreditReportVM
    {
        public string idFolioConsultaReporte { get; set; }
        public string folioOtorgante { get; set; }
    }
}
