using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Helpers
{
    public static class GenderHelper
    {
        public static string Combo(string Current = "", string Name = "Genero", bool Required = true)
        {
            string required = Required ? "required" : string.Empty;

            string content = $@"
<select class='form-control' name='{Name}' id='{Name}' {required}>
<option value=''>Seleccione una opción</option>
<option value='H'>H | Hombre</option>
<option  value='M'>M | Mujer</option>
</select>
            ";

            content = content.Replace("value='" + Current + "'", "value='" + Current + "' selected");

            return content;
        }

    }
}