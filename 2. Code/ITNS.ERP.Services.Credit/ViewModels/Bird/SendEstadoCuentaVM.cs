using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Bird
{
    public class SendEstadoCuentaVM
    {
        public ReceiverVM receiver { get; set; }
        public BodyEdoCuenta body { get; set; }
    }
    public class BodyEdoCuenta
    {
        public string type { get; set; }
        public File file { get; set; }
    }



    public class File
    {
        public string text { get; set; }
        public List<File2> files { get; set; }
    }

    public class File2
    {
        public string contentType { get; set; }
        public string mediaUrl { get; set; }
        public string filename { get; set; }
    }



}
