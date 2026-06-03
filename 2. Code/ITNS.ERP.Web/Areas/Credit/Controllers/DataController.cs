using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.Mvc;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;


namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DataController : BaseController
    {

        public DataController(IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
        }

        public ActionResult Index(string Id = "")
        {
            ViewBag.Tabla = Id;
            ViewBag.Html = string.Empty;
            if (!string.IsNullOrEmpty(Id))
            {
                ViewBag.Html = ExportHeadersToHtml(GetDataPage(Id));
            }
            return View(getTablesName());
        }

        public string Query(string Id, string search = "", string offset = "0", string limit = "10")
        {
            if (!string.IsNullOrEmpty(Id))
            {
                string jsonData = "[]";
                var tbl = GetDataPage(Id, string.Empty, string.Empty);
                if (tbl != null)
                {
                    var rc = tbl.Rows.Count;
                    var all = tbl.Rows.Count;
                    string data = string.Empty;
                    if (string.IsNullOrEmpty(search)) {
                        data = DataTableToJsonObj(GetDataPage(Id, search, offset, limit));
                    } else
                    {
                        tbl = GetDataPage(Id, search, string.Empty, string.Empty);
                        rc = tbl.Rows.Count;
                        tbl = GetDataPage(Id, search, offset, limit);
                        data = DataTableToJsonObj(tbl);
                    }
                    jsonData = "{\"total\":" + rc + ",\"totalNotFiltered\":" + all + ",\"rows\":";
                    jsonData += data;
                    jsonData += "}";
                }
                return jsonData;
            }
            return "[]";
        }

        private DataTable GetDataPage(string TableName,string search = "", string offset = "0", string limit = "10")
        {
            DataSet dataSet = new DataSet();
            DataTable table = new DataTable();
            try
            {
                string sql = "SELECT * FROM [" + TableName + "] WITH(NOLOCK)  ";
                if (!string.IsNullOrEmpty(search)) {
                    sql += "WHERE " + Search(TableName, search);
                }
                sql += " ORDER BY Id ";
                if (!string.IsNullOrEmpty(offset))
                {
                    sql += " OFFSET " + offset + " ROWS FETCH NEXT " + limit + " ROWS ONLY ";
                }

                using (SqlConnection connection = new SqlConnection(ConnectionString()))
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dataSet, TableName);
                    table = dataSet.Tables[0];
                }
            }
            catch { }
            return table;
        }

        private string Search(string TableName, string Search)
        {
            int c = 0;
            StringBuilder result = new StringBuilder();
            foreach ( var field in getColumnsName(TableName))
            {
                c++;
                if (c == 1)
                {
                    result.Append(field + " LIKE '%" + Search + "%' ");
                }
                else
                {
                    result.Append("OR " + field + " LIKE '%" + Search + "%' ");
                }
            }
            return result.ToString();
        }

        private string ExportHeadersToHtml(DataTable dt)
        {
            if (dt == null) return string.Empty;

            StringBuilder strHTMLBuilder = new StringBuilder();
            strHTMLBuilder.Append("<table>");
            strHTMLBuilder.Append("<thead>");
            strHTMLBuilder.Append("<tr>");
            foreach (DataColumn myColumn in dt.Columns)
            {
                strHTMLBuilder.Append("<th data-field=\"" + myColumn.ColumnName + "\" data-sortable=\"true\">");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</th>");
            }
            strHTMLBuilder.Append("</tr>");
            strHTMLBuilder.Append("</thead>");

            strHTMLBuilder.Append("</table>");
            string Htmltext = strHTMLBuilder.ToString();
            return Htmltext;
        }

        private List<string> getTablesName()
        {
            List<string> list = new List<string>();
            using (SqlConnection connection = new SqlConnection(ConnectionString()))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' ORDER BY TABLE_NAME";
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(reader.GetString(0));
                    }
                }
            }
            return list;
        }

        private List<string> getColumnsName(string TableName)
        {
            List<string> list = new List<string>();
            using (SqlConnection connection = new SqlConnection(ConnectionString()))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = $"select c.name from sys.columns c inner join sys.tables t on t.object_id = c.object_id and t.name = '{TableName}' and t.type = 'U'";
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(reader.GetString(0));
                    }
                }
            }
            return list;
        }

        private string ConnectionString()
        {
            return System.Configuration.ConfigurationManager.ConnectionStrings["ERPConnection"].ConnectionString;
        }

        private string DataTableToJsonObj(DataTable dt)
        {
            StringBuilder JsonString = new StringBuilder();
            if (dt != null && dt.Rows.Count > 0)
            {
                JsonString.Append("[");
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    JsonString.Append("{");
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        if (j < dt.Columns.Count - 1)
                        {
                            JsonString.Append("\"" + dt.Columns[j].ColumnName.ToString() + "\":" + "\"" + dt.Rows[i][j].ToString() + "\",");
                        }
                        else if (j == dt.Columns.Count - 1)
                        {
                            JsonString.Append("\"" + dt.Columns[j].ColumnName.ToString() + "\":" + "\"" + dt.Rows[i][j].ToString() + "\"");
                        }
                    }
                    if (i == dt.Rows.Count - 1)
                    {
                        JsonString.Append("}");
                    }
                    else
                    {
                        JsonString.Append("},");
                    }
                }
                JsonString.Append("]");
                return JsonString.ToString();
            }
            else
            {
                return null;
            }
        }

    }

    
}