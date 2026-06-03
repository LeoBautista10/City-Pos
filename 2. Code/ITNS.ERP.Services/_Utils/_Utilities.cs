using ITNS.ERP.Model;
using ITNS.ERP.Services.Notification.Entities;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services._Utils
{
   public static class _Utilities
    {
        public static int GetFolioParent(Warehouse_LotItem LotItem)
        {
            if (LotItem.Warehouse_LotItem_Parent != null)
            {
                var FolioParent = GetFolioParent(LotItem.Warehouse_LotItem_Parent);
                return FolioParent;
            }
            else
                return LotItem.Folio;
        }

        public static Warehouse_LotItem GetLotItemParent(Warehouse_LotItem LotItem)
        {
            if (LotItem.Warehouse_LotItem_Parent != null)
            {
                var LotItemParent = GetLotItemParent(LotItem.Warehouse_LotItem_Parent);
                return LotItemParent;
            }
            else
                return LotItem;
        }

        public static List<Warehouse_LotItem> GetLotItemChildrens(Warehouse_LotItem LotItem, int? WarehouseId)
        {
            List<Warehouse_LotItem> Result = new List<Warehouse_LotItem>();
            if (LotItem.Warehouse_LotItem_Children != null && LotItem.Warehouse_LotItem_Children.Any())
            {
                Result.Add(LotItem);
                foreach (var item in LotItem.Warehouse_LotItem_Children)
                {
                    if (item.Warehouse_LotItem_Children != null && item.Warehouse_LotItem_Children.Any())
                    {
                        Result.Add(item);
                        var _LotItems = GetChildrens(item.Warehouse_LotItem_Children);
                        Result.AddRange(_LotItems);
                    }
                    else
                        Result.Add(item);
                }
            }
            else
                Result.Add(LotItem);

            return Result.Where(a => WarehouseId == null || a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId).ToList();
        }
        private static List<Warehouse_LotItem> GetChildrens(ICollection<Warehouse_LotItem> LotItems)
        {
            List<Warehouse_LotItem> Result = new List<Warehouse_LotItem>();
            foreach (var item in LotItems)
            {
                if (item.Warehouse_LotItem_Children != null && item.Warehouse_LotItem_Children.Any())
                {
                    Result.Add(item);
                    var _LotItems = GetChildrens(item.Warehouse_LotItem_Children);
                    Result.AddRange(_LotItems);
                }
                else
                    Result.Add(item);
            }

            return Result;
        }

      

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

        public static string _BindDataToNotification<T>(T input, string template)
        {
            var result = string.Empty;
            if (input == null || string.IsNullOrEmpty(template))
            {
                return "";
            }

            try
            {
                var members = input.GetType().GetProperties();
                result = template;

                foreach (var member in members)
                {
                    var attributes = member.GetCustomAttributes(true);
                    foreach (var attribute in attributes)
                    {
                        if (attribute is NotificationEmailFieldAttribute)
                        {
                            try
                            {
                                var value = member.GetValue(input).ToString();
                                var proprName = string.Format("[{0}]", ((NotificationEmailFieldAttribute)attribute).FieldName);

                                result = result.Replace(proprName, value);
                            }
                            catch
                            { }
                        }

                    }
                }
            }
            catch { return ""; }

            return result;
        }


        /// <summary>
        /// DataTable to Excel
        /// </summary>
        /// <param name="data" Datos a importar</param>
        /// <param name="isColumnWritten">DataTable se importara nombres de la columna</param>
        /// <param name="sheetName">El nombre de la hoja de Excel que se importará.</param>
        /// <param name="fileName">path with name file</param>
        /// <returns>Número de filas de datos importados (incluida la fila con el nombre de la columna)</returns>
        public static byte[] DataTableToExcel(DataTable data, string sheetName, bool WithColumnName)
        {
            try
            {

                XSSFWorkbook workbook1 = new XSSFWorkbook();
                ISheet sheet = workbook1.CreateSheet(sheetName);
                sheet.CreateFreezePane(0, 1);//Congela la primera fila(encabezado)

                ///style
                var titleFont = workbook1.CreateFont();
                titleFont.Boldweight = (short)FontBoldWeight.Bold;
                titleFont.FontHeightInPoints = 10;
                titleFont.Color = NPOI.HSSF.Util.HSSFColor.Black.Index;

                var titleStyle = workbook1.CreateCellStyle();
                titleStyle.SetFont(titleFont);

                var BodyFont = workbook1.CreateFont();
                BodyFont.Boldweight = (short)FontBoldWeight.Normal;
                BodyFont.FontHeightInPoints = 10;
                BodyFont.Color = NPOI.HSSF.Util.HSSFColor.Black.Index;

                var BodyStyle = workbook1.CreateCellStyle();
                BodyStyle.SetFont(BodyFont);

                int count;
                int j;
                if (WithColumnName == true)
                {
                    IRow row = sheet.CreateRow(0);

                    for (j = 0; j < data.Columns.Count; ++j)
                    {
                        row.CreateCell(j).SetCellValue(data.Columns[j].ColumnName);
                        row.Cells[j].CellStyle = titleStyle;
                        sheet.AutoSizeColumn(j);
                    }
                    count = 1;
                }
                else
                    count = 0;


                int i;
                for (i = 0; i < data.Rows.Count; ++i)
                {
                    IRow row = sheet.CreateRow(count);
                    for (j = 0; j < data.Columns.Count; ++j)
                    {
                        var cell = row.CreateCell(j);

                        switch (data.Rows[i][j].GetType().Name.ToLower())
                        {
                            case "int":
                                cell.SetCellValue(int.Parse(data.Rows[i][j].ToString()));
                                break;
                            case "decimal":
                            case "double":
                            case "float":
                                cell.SetCellValue(Double.Parse(data.Rows[i][j].ToString()));
                                break;
                            case "DateTime":
                                cell.SetCellValue(DateTime.Parse(data.Rows[i][j].ToString()));
                                break;
                            case "string":
                            default:
                                cell.SetCellValue(data.Rows[i][j].ToString());
                                break;
                        }
                        cell.CellStyle = BodyStyle;

                    }
                    ++count;
                }

                var stream = new MemoryStream();
                workbook1.Write(stream);
                byte[] fileBytes = stream.ToArray();
                return fileBytes;
            }
            catch
            {
                return null;
            }


        }

        /// <summary>
        /// DataTable to Excel
        /// </summary>
        /// <param name="data" Datos a importar</param>
        /// <param name="isColumnWritten">DataTable se importara nombres de la columna</param>
        /// <param name="sheetName">El nombre de la hoja de Excel que se importará.</param>
        /// <param name="fileName">path with name file</param>
        /// <returns>Número de filas de datos importados (incluida la fila con el nombre de la columna)</returns>
        public static byte[] DataTableToExcel(List<Data_DT_to_xlsx> data_DTs)
        {
            try
            {

                XSSFWorkbook workbook1 = new XSSFWorkbook();

                foreach (var item in data_DTs)
                {
                    ISheet sheet = workbook1.CreateSheet(item.SheetName);
                    sheet.CreateFreezePane(0, 1);//Congela la primera fila(encabezado)

                    ///style
                    var titleFont = workbook1.CreateFont();
                    titleFont.Boldweight = (short)FontBoldWeight.Bold;
                    titleFont.FontHeightInPoints = 10;
                    titleFont.Color = NPOI.HSSF.Util.HSSFColor.Black.Index;

                    var titleStyle = workbook1.CreateCellStyle();
                    titleStyle.SetFont(titleFont);


                    var BodyFont = workbook1.CreateFont();
                    BodyFont.Boldweight = (short)FontBoldWeight.Normal;
                    BodyFont.FontHeightInPoints = 10;
                    BodyFont.Color = NPOI.HSSF.Util.HSSFColor.Black.Index;

                    var BodyStyle = workbook1.CreateCellStyle();
                    BodyStyle.SetFont(BodyFont);

                    int count;
                    int j;
                    if (item.WithColumnName == true)
                    {
                        IRow row = sheet.CreateRow(0);


                        for (j = 0; j < item.DT.Columns.Count; ++j)
                        {
                            row.CreateCell(j).SetCellValue(item.DT.Columns[j].ColumnName);

                            row.Cells[j].CellStyle = titleStyle;

                            sheet.AutoSizeColumn(j);
                        }
                        count = 1;
                    }
                    else
                        count = 0;


                    int i;
                    for (i = 0; i < item.DT.Rows.Count; ++i)
                    {
                        IRow row = sheet.CreateRow(count);
                        for (j = 0; j < item.DT.Columns.Count; ++j)
                        {
                            var cell = row.CreateCell(j);

                            switch (item.DT.Rows[i][j].GetType().Name.ToLower())
                            {
                                case "int":
                                    cell.SetCellValue(int.Parse(item.DT.Rows[i][j].ToString()));
                                    break;
                                case "decimal":
                                case "double":
                                case "float":
                                    cell.SetCellValue(Double.Parse(item.DT.Rows[i][j].ToString()));
                                    break;
                                case "DateTime":
                                    cell.SetCellValue(DateTime.Parse(item.DT.Rows[i][j].ToString()));
                                    break;
                                case "string":
                                default:
                                    cell.SetCellValue(item.DT.Rows[i][j].ToString());
                                    break;
                            }
                            cell.CellStyle = BodyStyle;

                        }
                        ++count;
                    }

                }


                var stream = new MemoryStream();
                workbook1.Write(stream);


                byte[] fileBytes = stream.ToArray();
                return fileBytes;
            }
            catch
            {
                return null;
            }


        }
        public class Data_DT_to_xlsx
        {
            public DataTable DT { get; set; }
            public string SheetName { get; set; }
            public bool WithColumnName { get; set; }
        }

        public static byte[] GenerateFileZip(IDictionary<string, byte[]> files)
        {
            using (var memoryStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                   foreach(var file in files)
                    {
                        var pdfEntry = archive.CreateEntry(file.Key, CompressionLevel.Optimal);
                        using (var entryStream = pdfEntry.Open())
                        {
                            entryStream.Write(file.Value, 0, file.Value.Length);
                        }
                    }

                   
                }

                return memoryStream.ToArray();
            }
        }
        #region Log2

        public static void AddLog2(string logMessage)
        {
            try
            {
                string LogPath = @"C:\WebApps\ERP\Prod\";
                string LogName = "SynchronizerReportsError.txt";
 

                Directory.CreateDirectory(LogPath);

                string FullPath = Path.Combine(LogPath, LogName);
                if (!File.Exists(FullPath))
                {
                    using (StreamWriter sw = File.CreateText(FullPath))
                        sw.WriteLine("");
                }

                using (StreamWriter w = File.AppendText(FullPath))
                    Log2(logMessage, w);

             
                Console.WriteLine(logMessage);

            }
            catch (Exception e)
            {


            }


        }

        private static void Log2(string logMessage, TextWriter w)
        {
            w.Write("\r\nLog Entry : ");
            w.WriteLine("{0} {1}", DateTime.Now.ToLongTimeString(),
                DateTime.Now.ToLongDateString());
            w.WriteLine("  :");
            w.WriteLine("  :{0}", logMessage);
            w.WriteLine("-------------------------------");
        }



        #endregion

        
    }
}
