using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.STP
{
    public class STPResponseHealthCheckVM
    {
        public string status { get; set; }
        public string totalDuration { get; set; }
        public STPResponseHealthCheckVMEntriesVM entries { get; set; }
    }
    public class STPResponseHealthCheckVMEntriesVM
    {
        [JsonProperty("SQL Server")]
        public STPResponseHealthCheckSQLServerVM SQLServer { get; set; }

        [JsonProperty("STP API Health Check")]
        public STPAPIHealthCheckVM STPAPIHealthCheck { get; set; }
    }
    public class STPResponseHealthCheckSQLServerVM
    {
        public string duration { get; set; }
        public string status { get; set; }
        public List<object> tags { get; set; }
    }

    public class STPAPIHealthCheckVM
    {
        public string description { get; set; }
        public string duration { get; set; }
        public string exception { get; set; }
        public string status { get; set; }
        public List<object> tags { get; set; }
    }
}
