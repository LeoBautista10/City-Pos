using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers
{
    public static class ConstName
    {
        public static string GetMount(int Mount)
        {
            switch (Mount)
            {
                case 1:
                    return Resource.M1;
                case 2:
                    return Resource.M2;
                case 3:
                    return Resource.M3;
                case 4:
                    return Resource.M4;
                case 5:
                    return Resource.M5;
                case 6:
                    return Resource.M6;
                case 7:
                    return Resource.M7;
                case 8:
                    return Resource.M8;
                case 9:
                    return Resource.M9;
                case 10:
                    return Resource.M10;
                case 11:
                    return Resource.M11;
                case 12:
                    return Resource.M12;
                default:
                    return "";
            }
        }

        public  enum Level
        {
            EficienciaRequisicionesCompra,
            EfectividadEntregaPTVentas,
            TiempoEntregaMPProduccion,
            TiempoEntregaMPComercializacion
        }

    }
    public static class Const_TypeInvoceProvider
    {
        public static int producto = 1;
        public static int Gastos_importacion = 2;
        public static int Flete_R = 3;
        public static int Honorarios = 4;
        public static int Almacenaje = 5;
        public static int Pedimento = 6;
        public static int Anticipo = 7;
        public static int Nota_Credito = 8;
        public static int Otro = 9;
        public static int Flete_SR = 10;
        public static int Ser_Logistica = 36;
    }
}