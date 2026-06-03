using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Truora
{

    #region API

    public class TruoraValidationApiResponseVM<T>
    {
        public string validation_id { get; set; }
        public string ip_address { get; set; }
        public string account_id { get; set; }
        public string type { get; set; }
        public string validation_status { get; set; }
        public string creation_date { get; set; }
        public T details { get; set; }
        public string attachment_status { get; set; }
        public int remaining_retries { get; set; }
    }

    #endregion

}
