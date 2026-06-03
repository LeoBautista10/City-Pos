using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.CirculoCredito
{
    public class ResponseScoreCreditoVM
    {
        public string folioConsulta { get; set; }
        public string folio { get; set; }
        public Score score { get; set; }
    }
    public class Score
    {
        public string nombreScore { get; set; }
        public int valor { get; set; }
        public List<string> razones { get; set; }
    }
}