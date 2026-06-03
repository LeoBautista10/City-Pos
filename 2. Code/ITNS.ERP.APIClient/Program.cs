using FirebirdSql.Data.FirebirdClient;
using ITNS.ERP.APIClient.ViewModel; 
using System; 
using System.IO; 
using System.Net.Http;
using System.Net.Http.Headers; 
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Reflection;
using System.Data;
using System.Linq; 
using System.Transactions;
using System.Data.SqlClient;
using System.Configuration;

namespace ITNS.ERP.APIClient
{
    class Program
    {
        private static Uri BaseAddress = new Uri("http://localhost:44370/"); 
        private static string  _jwt;
        private static string SyncPOLDb;
        private static string connectionString;
        public static async Task Main()
        {
            #region Traer Parametros de APP.Config
            Configuration ConfigApp = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
            string URL_ERP_API = ConfigApp.AppSettings.Settings["URL_ERP_API"].Value;
            string UserName = ConfigApp.AppSettings.Settings["UserName"].Value;
            string Pass = ConfigApp.AppSettings.Settings["Pass"].Value;
            string CompanyRFC = ConfigApp.AppSettings.Settings["CompanyRFC"].Value;
            SyncPOLDb = ConfigApp.AppSettings.Settings["SyncPOLDb"].Value;
            connectionString = ConfigurationManager.ConnectionStrings["ERPConnection"].ConnectionString;
            #endregion 

            #region Inicializamos el consumo de la api
            BaseAddress = new Uri(URL_ERP_API);
            var http = new HttpClient { BaseAddress = BaseAddress, Timeout = TimeSpan.FromSeconds(30) };
            _jwt = await LoginAsync(http, "/api/login", UserName, Pass, CompanyRFC);
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _jwt);

            await GetPolicyAsync(http, "/api/Policy");
             List <ResultPolVM> Processing = await UpdateRecords();
            await PostPolicyAsync(http, "/api/Policy", Processing);

            #endregion
        }

        private static async Task<string> LoginAsync(HttpClient http, string loginPath, string user, string pass, string CompanyRFC)
        {
            var body = new LoginRequest { Username = user, Password = pass, CompanyRFC = CompanyRFC };
            var myContent = JsonConvert.SerializeObject(body);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var resp = await http.PostAsync(loginPath, byteContent);

            if (!resp.IsSuccessStatusCode)
            {
                var errorText = await resp.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Login falló ({(int)resp.StatusCode}). Respuesta: {errorText}");
            }

            var json = await resp.Content.ReadAsStringAsync();
            LoginResponse parsed = JsonConvert.DeserializeObject<LoginResponse>(json) ;

            if (string.IsNullOrWhiteSpace(parsed.Token))
                throw new InvalidOperationException("La respuesta de login no contiene token.");
            
            return parsed.Token;
        }

        private static async Task<List<SyncPOLVM>> GetPolicyAsync(HttpClient http, string Path )
        {   
            var resp = await http.GetAsync(Path);   
            if (!resp.IsSuccessStatusCode)
            {
                var errorText = await resp.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Traer Polizas Fallo falló ({(int)resp.StatusCode}). Respuesta: {errorText}");
            }

            var json = await resp.Content.ReadAsStringAsync();
            List<SyncPOLVM> parsed = JsonConvert.DeserializeObject<List<SyncPOLVM>>(json);

            var table = ToDataTable(parsed);
             
            using (var conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();

                using (var bulk = new SqlBulkCopy(conn,
                         SqlBulkCopyOptions.TableLock | SqlBulkCopyOptions.FireTriggers | SqlBulkCopyOptions.CheckConstraints,
                         null  ))
                {
                    bulk.DestinationTableName = "dbo.SyncPOLVM";  
                    bulk.BulkCopyTimeout = 0;   
                    bulk.BatchSize = 5000;  
                     
                    foreach (DataColumn col in table.Columns)
                        bulk.ColumnMappings.Add(col.ColumnName, col.ColumnName);

                    await bulk.WriteToServerAsync(table);
                }
                 
            }

            return parsed;
        }
         
        private static async Task<bool> PostPolicyAsync(HttpClient http, string Path, List<ResultPolVM> Processing )
        { 
            var myContent = JsonConvert.SerializeObject(Processing);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var resp = await http.PostAsync(Path, byteContent);


            if (!resp.IsSuccessStatusCode)
            {
                var errorText = await resp.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Enviar Polizas Fallo falló ({(int)resp.StatusCode}). Respuesta: {errorText}");
            }
            string IDS = idListupdate(Processing);

            using (var cn = new SqlConnection(connectionString))
            {
                cn.Open();
                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = @"UPDATE [dbo].[SyncPOLVM] SET Send = 1  where [ENCIDPOLIZA] IN (" + IDS+")";
                    cmd.ExecuteReader();
                     
                }
            }  
            return true;
        }

        #region SyncPOL 
        public static async Task<List<ResultPolVM>> UpdateRecords()
        {
            List<ResultPolVM> result = new List<ResultPolVM>();

            Log("Recuperación de status de pólizas. Iniciando proceso...", true);
            bool fb = true;
            try
            {
                DataSet ds = GetSyncPOLResultsFB();
                if (ds == null)
                {
                    Log("Recuperación de status de pólizas. DataSet SyncPOL nulo.");
                    fb = false;
                }
                else
                {
                    if (ds.Tables.Count == 0)
                    {
                        Log("Recuperación de status de pólizas. DataSet SyncPOL sin registros.");
                        fb = false;
                    }

                    DataTable dt = ds.Tables[0];
                    if (dt == null)
                    {
                        Log("Recuperación de status de pólizas. DataTable SyncPOL nulo.");
                        fb = false;
                    }

                    if (dt.Rows.Count == 0)
                    {
                        Log("Recuperación de status de pólizas. DataTable SyncPOL sin registros.");
                        fb = false;
                    }

                    if (fb)
                    {

                        foreach (DataRow dr in dt.Rows)
                        {
                            ResultPolVM vm = new ResultPolVM();
                            vm.idempresa = Convert.ToInt32(dr["idempresa"].ToString());
                            vm.iddocumento = Convert.ToInt32(dr["id"].ToString());
                            vm.estado = Convert.ToInt32(dr["valor"].ToString());
                            vm.mensaje = dr["resultado"].ToString();
                            vm.fecha = Convert.ToDateTime(dr["fecha"]);

                            result.Add(vm);
                        }
                    }
                }

            }
            catch (Exception ex) { Log("Error - " + ex.Message); }

            Log("Recuperación de status de pólizas. Proceso terminado.");
            return result;
        }
        public static DataSet GetSyncPOLResultsFB()
        {
            DataSet ds = new DataSet();
            string dbPath = SyncPOLDb;
            string ids = idList();
            string cadena = @"User = sysdba; Password = masterkey; Database = " + dbPath + "; Datasource = localhost; Port = 3050; Dialect = 3";
            string sql = @"SELECT idempresa, iddocumento as id, estado as valor, mensaje as resultado, fecha FROM procesados WHERE iddocumento IN (" + ids + ")";

            try
            {
                using (FbConnection connect = new FbConnection(cadena))
                {
                    connect.Open();
                    using (FbCommand fmd = connect.CreateCommand())
                    {
                        fmd.CommandText = sql;
                        fmd.CommandType = CommandType.Text;

                        FbDataAdapter da = new FbDataAdapter(fmd);
                        da.Fill(ds);
                    }
                }
            }
            catch (Exception ex) { Log(ex.Message); return null; }

            return ds;
        } 
        private static string idList()
        {
            string list = "";
            try
            {
                List<int> ids = new List<int>();
                using (var cn = new SqlConnection(connectionString))
                {
                    cn.Open();
                    using (var cmd = cn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT distinct  [ENCIDPOLIZA] FROM [dbo].[SyncPOLVM] where Send = 0 ";
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    ids.Add(Convert.ToInt32(reader.GetValue(i)));
                                } 
                            }
                        }
                    }
                }
                if (ids != null)
                 list = JsonConvert.SerializeObject(ids); 
            }
            catch (Exception ex) { Log("Error - " + ex.Message); }
            list = list.Replace("[", "");
            list = list.Replace("]", "");
            return list;
        }

        private static string idListupdate(List<ResultPolVM> vm)
        {
            string list = "";
            try
            {
                List<int> ids = vm.Select(s=> s.iddocumento).ToList(); 
                if (ids != null)
                    list = JsonConvert.SerializeObject(ids);
            }
            catch (Exception ex) { Log("Error - " + ex.Message); }
            list = list.Replace("[", "");
            list = list.Replace("]", "");
            return list;
        }
        #endregion 

        #region Log 
        private static void Log(string logMessage, bool Delete = false)
        {
            try
            {
                string LogPath = System.IO.Path.GetDirectoryName("Log");
                string LogName = "Synchronizer.log";

                string FullPath = Path.Combine(LogPath, LogName);

                if (File.Exists(FullPath) && (bool)Delete)
                {
                    File.Delete(FullPath);
                }

                if (!File.Exists(FullPath))
                {
                    using (StreamWriter sw = File.CreateText(FullPath))
                        sw.WriteLine("");
                }

                using (StreamWriter w = File.AppendText(FullPath))
                    Log(logMessage, w);

                using (StreamReader r = File.OpenText(FullPath))
                    DumpLog(r);
            }
            catch { }
        }

        private static void Log(string logMessage, TextWriter w)
        {
            w.WriteLine("{0} {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), logMessage);
        }

        private static void DumpLog(StreamReader r)
        {
            string line;
            while ((line = r.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }

        #endregion

        #region Helpers

        public static DataTable ToDataTable<T>(IEnumerable<T> data)
        {
            var table = new DataTable();
            if (data == null) return table;

            var props = typeof(T)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead)
                .ToArray();

            foreach (var p in props)
            {
                var propType = p.PropertyType;
                var underlying = Nullable.GetUnderlyingType(propType) ?? propType;

                table.Columns.Add(p.Name, underlying);
            }

            foreach (var item in data)
            {
                var row = table.NewRow();
                foreach (var p in props)
                {
                    var value = p.GetValue(item, null);
                    row[p.Name] = value ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }

            return table;
        }
        #endregion
    }
}
