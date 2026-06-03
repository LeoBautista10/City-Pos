using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.CirculoCredito
{
    public class ResponseScoreCreditoVM
    {
        public string folioConsulta { get; set; }
        public string folio { get; set; }
        public CC_Score score { get; set; }
    }
    public class CC_Score
    {
        public string nombreScore { get; set; }
        public int valor { get; set; }
        public List<string> razones { get; set; }
    }
}
