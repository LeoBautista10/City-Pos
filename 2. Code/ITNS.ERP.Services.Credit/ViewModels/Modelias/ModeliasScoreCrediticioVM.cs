using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Modelias
{

    #region Methods

    public class ModeliasScoreCrediticioResultVM
    {
        public string Id { get; set; }
        public int Score { get; set; }
        public RangoAsignado RangoAsignado { get; set; }
    }

    #endregion

    #region API
    public class ModeliasScoreCrediticioRequestApiVM
    {
        public string id { get; set; }
        public string curp { get; set; }
        public string email { get; set; }
        public string cellphone { get; set; }
        public DateTime timestamp { get; set; }
        public string transaction_id { get; set; }
    }

    public class ModeliasScoreCrediticioResponseApiVM
    {
        public string request_id { get; set; }
        public string transaction_id { get; set; }
        public string id_solicitante { get; set; }
        public int score { get; set; }
        public string risk_level { get; set; }
        public string decision { get; set; }
        public DateTime timestamp { get; set; }
        public string error_code { get; set; }
        public string message { get; set; }
    }

    #endregion
}
