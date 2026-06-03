using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    /// <summary>
    /// Es una tabla para guardar costos de series antes del 6 de agosto 2025  solo es para ckt
    /// </summary>
    public class CostoSerieLesPago
    {
        public int Id { get; set; }
        public string Serie { get; set; }
        public decimal Costo { get; set; }
    }
}
