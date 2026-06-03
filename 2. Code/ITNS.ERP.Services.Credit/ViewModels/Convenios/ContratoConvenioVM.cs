using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Convenios
{
    public class ContratoConvenioVM
    {
        public string NombrePDF { get; set; }
        public string HtmlContent { get; set; }
        public PDFResult PDFResult { get; set; }

    }
}
