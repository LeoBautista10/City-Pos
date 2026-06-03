using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class TestFunctionsConvenioVM
    {
        public TipoTestFunctionsConvenios TipoTestFunctionsConvenios { get; set; }
    }
    public enum TipoTestFunctionsConvenios
    {
        PagoFraude = 01,
        PagoCapital = 02,
        DevolucionCredito = 03,
        OtorgacionCredito = 04,
        CancelacionCredito = 05,
        Fraude = 06,
    }
}