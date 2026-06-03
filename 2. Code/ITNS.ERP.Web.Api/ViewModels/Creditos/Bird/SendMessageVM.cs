using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.Bird
{
    public class SendMessageVM
    {
        public ReceiverVM receiver { get; set; }
        public Body body { get; set; }
    }
    public class Body
    {
        public string type { get; set; }
        public Text text { get; set; }
    }

    public class Text
    {
        public string text { get; set; }
    }
}