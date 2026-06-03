using ITNS.ERP.Data;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services.Credit.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IExecuteScrptSQLService
    {
        DataTable ProcessExecuteCreScrptSQL(ERPContext _context);
        string ExecuteCreScript(ERPContext _context, TipoScriptAuditoria Type, string ScriptSQl, string NombreScript, string NombreTabla);
        string ExecuteCreScript(ERPContext _context, TipoScriptAuditoria Type, string ScriptSQl, string NombreScript, string NombreTabla, string Campos);
    }
    public class ExecuteScrptSQLService : IExecuteScrptSQLService
    {

        public ExecuteScrptSQLService()
        {

        }
        public string ExecuteCreScript(ERPContext _context,TipoScriptAuditoria Type, string ScriptSQl,string NombreScript,string NombreTabla)
        {
            string Script = ScriptSQl
                .Replace("\r", " ") 
                .Replace("\n", " ") 
                .Replace("  ", " ") 
                .Trim();

            string NameTableWithS;
            string NameTableWithoutS;

            if (NombreTabla.EndsWith("s", StringComparison.OrdinalIgnoreCase))
            {
                NameTableWithS = NombreTabla;
                NameTableWithoutS = NombreTabla.Substring(0, NombreTabla.Length - 1);
            }
            else
            {
                NameTableWithS = NombreTabla + "s";
                NameTableWithoutS = NombreTabla;
            }

            string Result = null;
            switch (Type)
            {
                case TipoScriptAuditoria.TypeInt:
                    var Result1 = _context.Database.SqlQuery<int>(Script).ToList();
                    int ResultCount = Result1.FirstOrDefault();

                    Result =  $"Tb_{NameTableWithS}-{NombreScript} - Se encontraron : {ResultCount}  ";
                    break;
                case TipoScriptAuditoria.TypeList:


                    var Result2 = _context.Database.SqlQuery<ScriptSQLVM>(Script).ToList();
                    if (Result2.Count >= 1)
                    {
                        var ResultsId = string.Join(", ", Result2.Select(x => NameTableWithoutS + " " + x.Id));
                        Result = $"Tb_{NameTableWithS}-{NombreScript} - Se encontraron los/las siguientes {NameTableWithS} : {ResultsId}";
                    }
                    else{Result = $"Tb_{NameTableWithS}-{NombreScript} - No se encontraron {NameTableWithS}.";}
                    break;
                default:
                    break;
            }
            return Result;
        }
        public string ExecuteCreScript(ERPContext _context, TipoScriptAuditoria Type, string ScriptSQl, string NombreScript, string NombreTabla, string Campos)
        {
            string Script = ScriptSQl
                .Replace("\r", " ")
                .Replace("\n", " ")
                .Replace("  ", " ")
                .Trim();

            string NameTableWithS;
            string NameTableWithoutS;

            if (NombreTabla.EndsWith("s", StringComparison.OrdinalIgnoreCase))
            {
                NameTableWithS = NombreTabla;
                NameTableWithoutS = NombreTabla.Substring(0, NombreTabla.Length - 1);
            }
            else
            {
                NameTableWithS = NombreTabla + "s";
                NameTableWithoutS = NombreTabla;
            }

            string Result = null;
            switch (Type)
            {
                case TipoScriptAuditoria.TypeInt:
                    var Result1 = _context.Database.SqlQuery<int>(Script).ToList();
                    int ResultCount = Result1.FirstOrDefault();

                    Result = $"Tb_{NameTableWithS}-{NombreScript} - Se encontraron : {ResultCount}  ";
                    break;
                case TipoScriptAuditoria.TypeList:

                    var Result2 = _context.Database.SqlQuery<ScriptSQL2VM>(Script).ToList();
                    var listaCampos = Campos
                            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(c => c.Trim())
                            .ToList();
                    var JoinCampos = $"({ string.Join(",", listaCampos)})";

                    if (Result2.Count >= 1)
                    {


                        var ResultsCampos = string.Join(" | ", Result2.Select(x =>
                        {
                            var valoresCampos = new List<string>();

                            var tipo = x.GetType();

                            foreach (var campo in listaCampos)
                            {
                                var prop = tipo.GetProperty(campo);
                                if (prop != null)
                                {
                                    var valor = prop.GetValue(x);
                                    var texto = valor?.ToString();
                                    valoresCampos.Add(!string.IsNullOrWhiteSpace(texto) ? texto : "null");
                                }
                            }

                            return string.Join(", ", valoresCampos);
                        }));
                        Result = $"Tb_{NameTableWithS}-{NombreScript} - Se encontraron los/las siguientes {JoinCampos} : {ResultsCampos}";
                    }
                    else { Result = $"Tb_{NameTableWithS}-{NombreScript} - No se encontraron {JoinCampos}."; }
                    break;
                default:
                    break;
            }
            return Result;
        }
        public DataTable ProcessExecuteCreScrptSQL(ERPContext _context)
        {
            try
            {
                var ScriptsAuditoria = _context.Cre_AuditoriaScripts.ToList();
                List<CreAuditoriaResultados> AuditoriaResultados = new List<CreAuditoriaResultados>();

                foreach (var Auditoria in ScriptsAuditoria)
                {
                    string Script = Auditoria.ScriptSQL
                        .Replace("\r", "")
                        .Replace("\n", "")
                        .Trim();

                    TipoScriptAuditoria Type = Auditoria.TipoScriptAuditoria;

                    string NameTable = Auditoria.NombreTabla;

                    string NameTableWithS;
                    string NameTableWithoutS;

                    if (NameTable.EndsWith("s", StringComparison.OrdinalIgnoreCase))
                    {
                        NameTableWithS = NameTable;
                        NameTableWithoutS = NameTable.Substring(0, NameTable.Length - 1);
                    }
                    else
                    {
                        NameTableWithS = NameTable + "s";
                        NameTableWithoutS = NameTable;
                    }

                    switch (Type)
                    {
                        case TipoScriptAuditoria.TypeInt:
                            var Result = _context.Database.SqlQuery<int>(Script).ToList();
                            int ResultCount = Result.FirstOrDefault();
                            if (ResultCount >= 1)
                            {
                                var Descripcion = $"Tb_{NameTableWithS}-{Auditoria.NombreScript} - Se encontraron : {ResultCount}  ";

                                AuditoriaResultados.Add(new CreAuditoriaResultados
                                {
                                    FechaEjecucion = DateTime.Now,
                                    NombreScript = Auditoria.NombreScript,
                                    Resultado = ResultCount.ToString(),
                                    Descripcion = Descripcion,

                                    Created_Date = DateTime.Now,
                                    Created_User = 1,
                                });
                            }
                            break;
                        case TipoScriptAuditoria.TypeList:
                            if (!string.IsNullOrWhiteSpace(Auditoria.Campos) )
                            {
                                var Result2 = _context.Database.SqlQuery<ScriptSQL2VM>(Script).ToList();
                                var listaCampos = Auditoria.Campos
                                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                        .Select(c => c.Trim())
                                        .ToList();
                                var JoinCampos = $"({ string.Join(",", listaCampos)})";

                                if (Result2.Count >= 1)
                                {


                                    var ResultsCampos = string.Join(" | ", Result2.Select(x =>
                                    {
                                        var valoresCampos = new List<string>();

                                        var tipo = x.GetType();

                                        foreach (var campo in listaCampos)
                                        {
                                            var prop = tipo.GetProperty(campo);
                                            if (prop != null)
                                            {
                                                var valor = prop.GetValue(x);
                                                var texto = valor?.ToString();
                                                valoresCampos.Add(!string.IsNullOrWhiteSpace(texto) ? texto : "null");
                                            }
                                        }

                                        return string.Join(", ", valoresCampos);
                                    }));
                                    var Descripcion = $"Tb_{NameTableWithS}-{Auditoria.NombreScript} - Se encontraron los/las siguientes {JoinCampos} : {ResultsCampos}";
                                    AuditoriaResultados.Add(new CreAuditoriaResultados
                                    {
                                        FechaEjecucion = DateTime.Now,
                                        NombreScript = Auditoria.NombreScript,
                                        Resultado = Result2.Count().ToString(),
                                        Descripcion = Descripcion,
                                        
                                        Created_Date = DateTime.Now,
                                        Created_User = 1,
                                    });
                                }
                            }
                            else
                            {
                                var Result3 = _context.Database.SqlQuery<ScriptSQLVM>(Auditoria.ScriptSQL).ToList();
                                if (Result3.Count >= 1)
                                {
                                    var ResultsId = string.Join(", ", Result3.Select(x => NameTableWithoutS + " " + x.Id));
                                    var Descripcion = $"Tb_{NameTableWithS}-{Auditoria.NombreScript} - Se encontraron los/las siguientes {NameTableWithS} : {ResultsId}";
                                    AuditoriaResultados.Add(new CreAuditoriaResultados
                                    {
                                        FechaEjecucion = DateTime.Now,
                                        NombreScript = Auditoria.NombreScript,
                                        Resultado = Result3.Count().ToString(),
                                        Descripcion = Descripcion,

                                        Created_Date = DateTime.Now,
                                        Created_User = 1,
                                    });
                                }
                            }

                            break;
                        default:
                            break;
                    }
                }
                _context.Set<CreAuditoriaResultados>().AddRange(AuditoriaResultados);
                _context.SaveChanges();

                if (AuditoriaResultados.Count() < 1)
                    return null;

                var DataTable = CreateDataTable(AuditoriaResultados);
                if (DataTable == null)
                    return null;

                return DataTable;
            }
            catch (Exception)
            {

                return null;
            }
        }

        private DataTable CreateDataTable(List<CreAuditoriaResultados> auditoriaResultados)
        {
            try
            {
                DataTable dataTable = new DataTable("AuditoriaResultados");

                dataTable.Columns.Add("FechaEjecucion", typeof(DateTime));
                dataTable.Columns.Add("NombreScript", typeof(string));
                dataTable.Columns.Add("Resultado", typeof(string));
                dataTable.Columns.Add("Descripcion", typeof(string));

                foreach (var resultado in auditoriaResultados)
                {
                    DataRow row = dataTable.NewRow();
                    row["FechaEjecucion"] = resultado.FechaEjecucion;
                    row["NombreScript"] = resultado.NombreScript;
                    row["Resultado"] = resultado.Resultado;
                    row["Descripcion"] = resultado.Descripcion;
                    dataTable.Rows.Add(row);
                }

                return dataTable;
            }
            catch (Exception)
            {

                return null;
            }
        }

        public class ScriptSQLVM
        {
            public int Id { get; set; }
        }
        public class ScriptSQL2VM
        {
            public int Id { get; set; }
            public string Referencia1 { get; set; }
            public string Referencia2 { get; set; }
            public string Referencia3 { get; set; }
            public string Referencia4 { get; set; }
            public string IMEI1 { get; set; }
            public string NumSerie { get; set; }

        }
    }

}
