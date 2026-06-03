using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services._Utils
{
  

    public class GS1Campo
    {
        public string AI { get; set; }
        public string Tipo { get; set; }
        public object Valor { get; set; }
    }
    public class GS1Interpretacion
    {
        public List<GS1Campo> Campos { get; set; }

        public GS1Interpretacion()
        {
            Campos = new List<GS1Campo>();
        }

        public void AgregarCampo(string ai, string tipo, string valor, int extraPlaces)
        {
            object valorFinal = valor;

            try
            {
                if (extraPlaces > 0 && double.TryParse(valor, out double num))
                {
                    // Lógica original: Insertar decimal según extraPlaces
                    string vStr = num.ToString();
                    if (vStr.Length > extraPlaces)
                    {
                        int pos = vStr.Length - extraPlaces;
                        string conDecimal = vStr.Substring(0, pos) + "." + vStr.Substring(pos);
                        valorFinal = double.Parse(conDecimal, CultureInfo.InvariantCulture);
                    }
                }
            }
            catch { /* Ignorar errores de casteo como en JS */ }

            Campos.Add(new GS1Campo { AI = ai, Tipo = tipo, Valor = valorFinal });
        }

        public string Mostrar()
        {
            return string.Join("\n", Campos.Select(c => $"{c.Tipo} (AI {c.AI}): {c.Valor}"));
        }

        public GS1Campo ObtenerPorAI(string ai)
        {
            return Campos.FirstOrDefault(c => c.AI == ai);
        }
    }

    public class AIDefinicion
    {
        public string Campo { get; set; }
        public object Longitud { get; set; } // Puede ser int o "variable"
        public int ExtraPlaces { get; set; }
    }

    public static class GS1Parser
    {
        private static readonly Dictionary<string, AIDefinicion> iaDefiniciones = new Dictionary<string, AIDefinicion>
    {
        // Identificadores de producto
    {"00", new AIDefinicion { Campo = "SSCC", Longitud = 18, ExtraPlaces = 0 }},
    {"01", new AIDefinicion { Campo = "GTIN", Longitud = 14, ExtraPlaces = 0 }},
    {"02", new AIDefinicion { Campo = "GTIN del contenedor", Longitud = 14, ExtraPlaces = 0 }},
    {"10", new AIDefinicion { Campo = "Número de lote", Longitud = 0, ExtraPlaces = 0 }},
    {"11", new AIDefinicion { Campo = "Fecha de producción", Longitud = 6, ExtraPlaces = 0 }},
    {"12", new AIDefinicion { Campo = "Fecha de vencimiento secundaria", Longitud = 6, ExtraPlaces = 0 }},
    {"13", new AIDefinicion { Campo = "Fecha de embalaje", Longitud = 6, ExtraPlaces = 0 }},
    {"15", new AIDefinicion { Campo = "Fecha de consumo preferente", Longitud = 6, ExtraPlaces = 0 }},
    {"16", new AIDefinicion { Campo = "Fecha de caducidad", Longitud = 6, ExtraPlaces = 0 }},
    {"17", new AIDefinicion { Campo = "Fecha de caducidad", Longitud = 6, ExtraPlaces = 0 }},
    {"20", new AIDefinicion { Campo = "Indicador de variante de producto", Longitud = 2, ExtraPlaces = 0 }},

    // Información de cantidad y peso
    
    {"30", new AIDefinicion { Campo = "Cantidad variable", Longitud = 0, ExtraPlaces = 0 }},
    {"310", new AIDefinicion { Campo = "Peso neto en kg", Longitud = 6, ExtraPlaces = 1 }}, // 310x
    {"311", new AIDefinicion { Campo = "Product Length/1st Dimension, in meters", Longitud = 6, ExtraPlaces = 1 }}, // 310x
    {"312", new AIDefinicion { Campo = "Product Width/Diameter/2nd Dimension, in meters", Longitud = 6, ExtraPlaces = 1 }}, // 310x
    {"313", new AIDefinicion { Campo = "Product Width/Diameter/2nd Dimension, in meters", Longitud = 6, ExtraPlaces = 1 }}, // 310x
    {"314", new AIDefinicion { Campo = "Product Area, in square meters", Longitud = 6, ExtraPlaces = 1 }}, // 310x
    {"315", new AIDefinicion { Campo = "Product Volume, in liters", Longitud = 6, ExtraPlaces = 1 }}, // 310x
    {"316", new AIDefinicion { Campo = "product Volume, in cubic meters", Longitud = 6, ExtraPlaces = 1 }}, // 310x
    {"320", new AIDefinicion { Campo = "Peso bruto en kg", Longitud = 6, ExtraPlaces = 1 }}, // 320x
    {"321", new AIDefinicion { Campo = "Product Length/1st Dimension, in inches", Longitud = 6, ExtraPlaces = 1 }}, // 320x
    {"322", new AIDefinicion { Campo = "Product Length/1st Dimension, in feet", Longitud = 6, ExtraPlaces = 1 }}, // 320x
    {"323", new AIDefinicion { Campo = "Product Length/1st Dimension, in yards", Longitud = 6, ExtraPlaces = 1 }}, // 320x
    {"324", new AIDefinicion { Campo = "Product Width/Diameter/2nd Dimension, in inches", Longitud = 6, ExtraPlaces = 1 }}, // 320x
    {"325", new AIDefinicion { Campo = "Product Width/Diameter/2nd Dimension, in feet", Longitud = 6, ExtraPlaces = 1 }}, // 320x
    {"326", new AIDefinicion { Campo = "Product Width/Diameter/2nd Dimension, in yards", Longitud = 6, ExtraPlaces = 1 }}, // 320x
    {"327", new AIDefinicion { Campo = "Product Depth/Thickness/3rd Dimension, in inches", Longitud = 6, ExtraPlaces = 1 }}, // 320x
    {"328", new AIDefinicion { Campo = "Product Depth/Thickness/3rd Dimension, in feet", Longitud = 6, ExtraPlaces = 1 }}, // 320x
    {"329", new AIDefinicion { Campo = "Product Depth/Thickness/3rd Dimension, in yards", Longitud = 6, ExtraPlaces = 1 }}, // 320x
    {"330", new AIDefinicion { Campo = "Container Gross Weight (Kg)", Longitud = 6, ExtraPlaces = 1 }}, // 330x

    {"34", new AIDefinicion { Campo = "Peso bruto en lb", Longitud = 6, ExtraPlaces = 2 }}, // 340x
    {"35", new AIDefinicion { Campo = "Volumen en litros", Longitud = 6, ExtraPlaces = 2 }}, // 350x
    {"36", new AIDefinicion { Campo = "Volumen en m3", Longitud = 6, ExtraPlaces = 2 }}, // 360x

    // Información de dimensiones
    {"37", new AIDefinicion { Campo = "Cantidad por unidad logística", Longitud = "variable", ExtraPlaces = 0 }},
    {"38", new AIDefinicion { Campo = "Cantidad de artículos", Longitud = "variable", ExtraPlaces = 0 }},
    {"39", new AIDefinicion { Campo = "Cantidad de artículos por unidad", Longitud = "variable", ExtraPlaces = 0 }},

    // # Información de ubicación
    {"410", new AIDefinicion { Campo = "GLN del remitente físico", Longitud = 13, ExtraPlaces = 0 }},
    {"411", new AIDefinicion { Campo = "GLN del remitente de factura", Longitud = 13, ExtraPlaces = 0 }},
    {"412", new AIDefinicion { Campo = "GLN del destinatario de factura", Longitud = 13, ExtraPlaces = 0 }},
    {"413", new AIDefinicion { Campo = "GLN del pagador", Longitud = 13, ExtraPlaces = 0 }},
    {"414", new AIDefinicion { Campo = "GLN del destino físico", Longitud = 13, ExtraPlaces = 0 }},
    {"415", new AIDefinicion { Campo = "GLN del comprador", Longitud = 13, ExtraPlaces = 0 }},
    {"416", new AIDefinicion { Campo = "GLN del proveedor", Longitud = 13, ExtraPlaces = 0 }},
    {"420", new AIDefinicion { Campo = "Código postal del destino", Longitud = "variable", ExtraPlaces = 0 }},
    {"421", new AIDefinicion { Campo = "Código postal del país de destino", Longitud = "variable", ExtraPlaces = 0 }},

    ///# Información de seguimiento
    {"21", new AIDefinicion { Campo = "Número de serie", Longitud = "variable", ExtraPlaces = 0 }},
    {"22", new AIDefinicion { Campo = "Número de versión del producto", Longitud = "variable", ExtraPlaces = 0 }},
    {"240", new AIDefinicion { Campo = "Identificación adicional del producto", Longitud = "variable", ExtraPlaces = 0 }},
    {"241", new AIDefinicion { Campo = "Número de cliente", Longitud = "variable", ExtraPlaces = 0 }},
    {"250", new AIDefinicion { Campo = "Número de referencia secundaria", Longitud = "variable", ExtraPlaces = 0 }},
    {"251", new AIDefinicion { Campo = "Número de referencia de mercancía", Longitud = "variable", ExtraPlaces = 0 }},

    //# Información de precios
    {"392", new AIDefinicion { Campo = "Precio por unidad con moneda", Longitud = "variable", ExtraPlaces = 0 }},
    {"393", new AIDefinicion { Campo = "Precio total con moneda", Longitud = "variable", ExtraPlaces = 0 }},

    //# Información de activos
    {"8001", new AIDefinicion { Campo = "Número global de identificación de activos{ campo:GIAI)", Longitud = "variable", ExtraPlaces = 0 }},
    {"8002", new AIDefinicion { Campo = "Número global de identificación de retorno{ campo:GRAI)", Longitud = "variable", ExtraPlaces = 0 }},
    {"8003", new AIDefinicion { Campo = "Número global de identificación de objetos{ campo:GIAI)", Longitud = "variable", ExtraPlaces = 0 }},
    {"8004", new AIDefinicion { Campo = "Número de identificación de servicios", Longitud = "variable", ExtraPlaces = 0 }},

    //# Información de transporte
    {"8005", new AIDefinicion { Campo = "Peso neto en kg", Longitud = 6, ExtraPlaces = 0 }},
    {"8006", new AIDefinicion { Campo = "Número de serie + GTIN", Longitud = 18, ExtraPlaces = 0 }},
    {"8010", new AIDefinicion { Campo = "Número de identificación de contenedor", Longitud = "variable", ExtraPlaces = 0 }},
    {"8011", new AIDefinicion { Campo = "Número de identificación de contenedor extendido", Longitud = "variable", ExtraPlaces = 0 }},

    //# Información de logística
    {"8020", new AIDefinicion { Campo = "Número de licencia de transporte", Longitud = "variable", ExtraPlaces = 0 }},
    {"8026", new AIDefinicion { Campo = "Número de identificación de dirección de envío", Longitud = "variable", ExtraPlaces = 0 }},

    //# Información de seguridad
    {"91", new AIDefinicion { Campo = "Información interna de empresa", Longitud = "variable", ExtraPlaces = 0 }},
    {"92", new AIDefinicion { Campo = "Información interna de empresa", Longitud = "variable", ExtraPlaces = 0 }},
    {"93", new AIDefinicion { Campo = "Información interna de empresa", Longitud = "variable", ExtraPlaces = 0 }},
    {"94", new AIDefinicion { Campo = "Información interna de empresa", Longitud = "variable", ExtraPlaces = 0 }},
    {"95", new AIDefinicion { Campo = "Información interna de empresa", Longitud = "variable", ExtraPlaces = 0 }},
    {"96", new AIDefinicion { Campo = "Información interna de empresa", Longitud = "variable", ExtraPlaces = 0 }},
    {"97", new AIDefinicion { Campo = "Información interna de empresa", Longitud = "variable", ExtraPlaces = 0 }},
    {"98", new AIDefinicion { Campo = "Información interna de empresa", Longitud = "variable", ExtraPlaces = 0 }},
    {"99", new AIDefinicion { Campo = "Información interna de empresa", Longitud = "variable", ExtraPlaces = 0 }},
        };

        public static GS1Interpretacion GetDataFromBarCodeGS1128(string codigo)
        {

            var interpretacion = new GS1Interpretacion();
            int i = 0;

            while (i < codigo.Length)
            {
                string ia = null;
                AIDefinicion definicion = null;

                // Buscar IA de 4, 3 o 2 dígitos
                foreach (int l in new[] { 4, 3, 2 })
                {
                    if (i + l <= codigo.Length)
                    {
                        string posibleIA = codigo.Substring(i, l);
                        if (iaDefiniciones.ContainsKey(posibleIA))
                        {
                            ia = posibleIA;
                            definicion = iaDefiniciones[ia];
                            i += l;
                            break;
                        }
                    }
                }

                if (ia == null)
                {
                    interpretacion.AgregarCampo(codigo.Substring(i), "Desconocido", "No interpretado",0);
                    break;
                }

                string valor;
                string decimalPlaces = "0";

                if (definicion.Longitud.ToString() == "variable")
                {

                    //////////int j = i;
                    //////////string ia2 = null;

                    //////////foreach (int l in new[] { 4, 3, 2 })
                    //////////{
                    //////////    if (j + l <= codigo.Length)
                    //////////    {
                    //////////        string posibleIA = codigo.Substring(j, l);
                    //////////        if (iaDefiniciones.ContainsKey(posibleIA))
                    //////////        {
                    //////////            ia2 = posibleIA;
                    //////////            break;
                    //////////        }
                    //////////    }
                    //////////}

                    //////////int fin = (ia2 == null) ? codigo.Length : j;
                    //////////valor = codigo.Substring(i, fin - i);
                    //////////i = fin;
                    
                    if (ia == "21" || ia == "10")
                    {
                        valor = codigo.Substring(i);
                        i = codigo.Length; // Finalizar procesamiento
                    }
                    else
                    {
                        // Lógica actual de búsqueda (solo si estás seguro de que hay más campos después)
                        int fin = codigo.Length;
                        valor = codigo.Substring(i, fin - i);
                        i = fin;
                    }
                }
                else
                {
                    if (definicion.ExtraPlaces > 0)
                    {
                        decimalPlaces = codigo.Substring(i, definicion.ExtraPlaces);
                        i += definicion.ExtraPlaces;
                    }

                    // Convertir longitud a int (asumiendo que definicion.Longitud es numérico si no es "variable")
                    int len =(int)definicion.Longitud;
                    valor = codigo.Substring(i, Math.Min(len, codigo.Length - i));
                    i += len;
                }

                interpretacion.AgregarCampo(ia, definicion.Campo, valor,Convert.ToInt32(decimalPlaces));
            }

            return interpretacion;

        }
    }
}
