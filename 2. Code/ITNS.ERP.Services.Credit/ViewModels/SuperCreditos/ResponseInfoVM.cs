using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.SuperCreditos
{

    public class ResponseSuperCreditosVM
    {
        public string message { get; set; }
    }

    public class ResponseInfoVM
    {
        public string imei { get; set; }
        public string registered_date { get; set; }
        public string platform_type { get; set; }
        public string state { get; set; }
        public bool isLocked { get; set; }
        public string model { get; set; }
        public string lastContactTime { get; set; }
        public List<Phone> phone { get; set; }
        public List<Location> locations { get; set; }
    }

    public class Location
    {
        public string latitude { get; set; }
        public string located_time { get; set; }
        public string longitude { get; set; }
        public string added_time { get; set; }
    }

    public class Phone
    {
        public string phone_number { get; set; }
        public string carrier { get; set; }
    }

}
