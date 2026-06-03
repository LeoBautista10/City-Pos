using ITNS.ERP.Data;
using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.Credit
{
    public class CreditParams
    {
        public static string ParamValueString(string Category, string Name) {
            string result = string.Empty;
            try
            {
                var Parametro = GetRecord(Category, Name);
                if (Parametro != null)
                {
                    result = Parametro.Valor.Trim();
                }
            }
            catch { result = string.Empty; }
            return result;
        }

        public static int ParamValueInteger(string Category, string Name)
        {
            int result = 0;
            try
            {
                string valor = ParamValueString(Category, Name);
                if (!string.IsNullOrEmpty(valor))
                {
                    result = Convert.ToInt32(valor);
                }
            }
            catch { result = 0; }
            return result;
        }

        public static decimal? ParamValueDecimal(string Category, string Name)
        {
            decimal? result = 0;
            try
            {
                string valor = ParamValueString(Category, Name);
                if (!string.IsNullOrEmpty(valor))
                {
                    result = Convert.ToDecimal(valor);
                }
            }
            catch { result = 0; }
            return result;
        }

        public static DateTime? ParamValueDateTime(string Category, string Name)
        {
            DateTime? result = null;
            try
            {
                string valor = ParamValueString(Category, Name);
                if (!string.IsNullOrEmpty(valor))
                {
                    result = Convert.ToDateTime(valor);
                }
            }
            catch { }
            return result;
        }

        public static bool? ParamValueBoolean(string Category, string Name)
        {
            bool? result = null;
            try
            {
                string valor = ParamValueString(Category, Name);
                if (!string.IsNullOrEmpty(valor))
                {
                    result = Convert.ToBoolean(valor);
                }
            }
            catch { }
            return result;
        }

        public static CreParametros GetRecord(string Category, string Name)
        {
            CreParametros result = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    result = _context.CreParametros.Single(a => a.Categoria == Category && a.Nombre == Name && a.Activo);
                }
            }
            catch { }
            return result;
        }

        public static bool SetParam(string Category, string Name, string Value)
        {
            bool result = false;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    CreParametros model = _context.CreParametros.FirstOrDefault(a => a.Categoria == Category && a.Nombre == Name);

                    if (model == null)
                    {
                        model = new CreParametros
                        {
                            Activo = true,
                            Categoria = Category,
                            Nombre = Name,
                            Valor = Value,
                            Created_Date = DateTime.Now,
                            Created_User = 1,
                            Tipo = "string",
                            Descripcion = Name,
                        };
                        _context.CreParametros.Add(model);
                    }
                    else
                    {
                        model.Valor = Value;
                        model.Modified_Date = DateTime.Now;
                        model.Modified_User = 1;
                        _context.SaveChanges();
                    }
                    _context.Commit();
                    result = true;
                }

            }
            catch { result = false; }
            return result;
        }

    }
}