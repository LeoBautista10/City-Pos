using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Stamped.Utilities
{
   public static class Tofixed
    {
        public static decimal _Tofixed(decimal value, int length)
        {
            if (value.ToString().Contains("."))
            {
                string[] param = value.ToString().Split('.');

                if (param[1].Length >= length)
                    return Convert.ToDecimal(param[0] + "." + param[1].Substring(0, length));
                else
                    return Convert.ToDecimal(param[0] + "." + param[1].Substring(0, param[1].Length));
            }
            else
            {
                return Convert.ToDecimal(string.Format("{0:0.00}", value));
            }
        }
    }

    public static class Helpers
    {
        public static string SecuenciasDeEscape(string TextEspecial)
        {
            string TextSecuence = TextEspecial.Replace('“', '|');
            TextSecuence = TextSecuence.Replace("|", " &quot;");
            TextSecuence = TextSecuence.Replace("&", "&amp;");
            TextSecuence = TextSecuence.Replace("<", "&lt;");
            TextSecuence = TextSecuence.Replace(">", "&gt;");
            TextSecuence = TextSecuence.Replace("‘", "&apos;");

            return TextSecuence;
        }
    }


}
