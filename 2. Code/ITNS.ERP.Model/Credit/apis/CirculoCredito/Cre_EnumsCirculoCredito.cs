using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.CirculoCredito
{
    public enum TipoSexo
    {
        F = 01, //Femenino
        M = 02, //Masculino
    }
    public enum IdentificadorCAN
    {
        Activo = 01,
        Cancelado = 02,
    }
    public enum HistoricoCAN
    {
        Activo = 01,
        Cancelado = 02,
        No_Reportado = 3,
    }
}
