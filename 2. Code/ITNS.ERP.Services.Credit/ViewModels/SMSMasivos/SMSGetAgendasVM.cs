using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.SMSMasivos
{
    public class SMSGetAgendasVM : SMSReponseVM
    {
        public List<SMSGetAgendasResultVM> result { get; set; }

    }
    public class SMSGetAgendasResultVM
    {
        public string agenda_name { get; set; }
        public string agenda_description { get; set; }
        public string agenda_creation_date { get; set; }
        public string list_key { get; set; }
    }
}
