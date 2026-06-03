using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.SafeUEM
{
    public class SearchVM
    {
        public List<Device> devices { get; set; }
        public int total { get; set; }
    }

    public class Device
    {
        public DateTime enrollTime { get; set; }
        public string family { get; set; }
        public List<string> groups { get; set; }
        public string id { get; set; }
        public Info info { get; set; }
        public object labelList { get; set; }
        public DateTime lastLocked { get; set; }
        public DateTime lastOffline { get; set; }
        public DateTime lastOnline { get; set; }
        public DateTime lastUnlocked { get; set; }
        public string name { get; set; }
        public bool online { get; set; }
        public int onlineState { get; set; }
        public string owner { get; set; }
        public string path { get; set; }
        public string status { get; set; }
    }

    public class Info
    {
        public string iMEI { get; set; }
        public string iMEI1 { get; set; }
        public string iMEI2 { get; set; }
    }
}
