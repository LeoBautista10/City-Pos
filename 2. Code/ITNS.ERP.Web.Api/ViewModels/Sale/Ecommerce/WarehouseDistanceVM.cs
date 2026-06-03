using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.Ecommerce
{
    public class WarehouseDistanceVM
    {
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }

        public string Latitud { get; set; }
        public string Longitud { get; set; }

        public double DistanciaKm { get; set; }

        public bool CumpleStock { get; set; }
    }
}