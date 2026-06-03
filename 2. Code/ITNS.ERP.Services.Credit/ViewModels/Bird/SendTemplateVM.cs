using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Bird
{
    public class SendTemplateVM
    {
        public ReceiverVM receiver { get; set; }
        public Template template { get; set; }
    }
    public class Template
    {
        public string projectId { get; set; }
        public string version { get; set; }
        public string locale { get; set; }
        public List<ParameterTP> parameters { get; set; }
    }
    public class ParameterTP
    {
        public string type { get; set; }
        public string key { get; set; }
        public string value { get; set; }
    }
}
