using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreParametroEnvioCorreoVM
    {
        public int DiasPrevios { get; set; }
        public bool Email { get; set; }
        public bool SMS { get; set; }
        public bool WhatsApp { get; set; }

        public CreParametroEnvioCorreoVM() { }

    }

}