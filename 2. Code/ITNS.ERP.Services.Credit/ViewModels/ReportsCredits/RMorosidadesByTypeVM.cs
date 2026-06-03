using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ReportsCredits
{
    public class RMorosidadesByTypeVM
    {
        public int CantidadTotalTipo { get; set; }
        public int CantidadTotalCreditos { get; set; }
        public string NombreTipo { get; set; }

        public List<RMorosidadByTypeVM> Morosidad = new List<RMorosidadByTypeVM>();

    }
    public class RMorosidadByTypeVM
    {
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public List<RMorosidadByTypeDetailVM> MorosidadDetail = new List<RMorosidadByTypeDetailVM>();

    }
    public class RMorosidadByTypeDetailVM
    {
        public string Zona { get; set; }
        public string Estado { get; set; }
        public string Ciudad { get; set; }
        public string Plaza { get; set; }
        public string Sucursal { get; set; }
        public string Vendedor { get; set; }
        public int CreditoId { get; set; }
    }
}
