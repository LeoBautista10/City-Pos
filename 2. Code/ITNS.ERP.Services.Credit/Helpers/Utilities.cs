using ITNS.ERP.Data;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.ViewModels;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NPOI.SS.Util;
using System.Net.Http;
using System.Drawing;
using ICSharpCode.SharpZipLib.Zip;

namespace ITNS.ERP.Services.Credit.Helpers
{
    public static class Utilities
    {
        public static decimal NoDecimals(this decimal input)
        {
            return Math.Round(input);
        }

        public static void AddCrePagoAmortizacion(this CrePagoAmortizacion PagoAmortizacion, CreDatosPagoVM Pago)
        {
            PagoAmortizacion.FechaPago = Pago.FechaPago;
            PagoAmortizacion.MontoPago = Pago.MontoPago;
            PagoAmortizacion.CanalPago = (CanalPago)Enum.ToObject(typeof(CanalPago), Pago.CanalPago);
            PagoAmortizacion.PagoCobertura = (PagoCobertura)Enum.ToObject(typeof(PagoCobertura), Pago.CoberturaPago);
            PagoAmortizacion.AmortizacionId_FK = Pago.AmortizacionId;
            PagoAmortizacion.Created_Date = DateTime.Now;
            PagoAmortizacion.Created_User = Pago.UserId;
            PagoAmortizacion.PagoId_FK = Pago.TablaPagosId_FK;
        }

        public static void LogError(string ErrorDescription, int UserId, int CurrentCompanyId)
        {
            using (ERPContext _context = new ERPContext())
            {
                ErrorLog err = new ErrorLog
                {
                    AppName = "ERP",
                    CompanyId = CurrentCompanyId,
                    ErrorDescription = ErrorDescription,
                    Created_Date = DateTime.Now,
                    Created_User = UserId,
                };
                _context.ErrorLog.Add(err);
                _context.SaveChanges();
            }
        }

        public static void LogError(Exception exception, int UserId, int CurrentCompanyId)
        {
            string ErrorDescription = string.Empty;
            ErrorDescription += "Message: " + exception.Message + " | ";
            ErrorDescription += "Source: " + exception.Source + " | ";
            ErrorDescription += "StackTrace: " + exception.StackTrace + " | ";
            ErrorDescription += "Message: " + exception.Message + " | ";
            if (exception.InnerException != null)
            {

                ErrorDescription += "Inner Exception Message: " + exception.InnerException.Message + " | ";
                ErrorDescription += "Inner Exception Source: " + exception.InnerException.Source + " | ";
                ErrorDescription += "Inner Exception StackTrace: " + exception.InnerException.StackTrace + " | ";
            }
            LogError(ErrorDescription, UserId, CurrentCompanyId);

            //using (ERPContext _context = new ERPContext())
            //{
            //    string ErrorDescription = string.Empty;
            //    ErrorDescription += "Message: " + exception.Message + " | ";
            //    ErrorDescription += "Source: " + exception.Source + " | ";
            //    ErrorDescription += "StackTrace: " + exception.StackTrace + " | ";
            //    ErrorDescription += "Message: " + exception.Message + " | ";
            //    if (exception.InnerException != null)
            //    {

            //        ErrorDescription += "Inner Exception Message: " + exception.InnerException.Message + " | ";
            //        ErrorDescription += "Inner Exception Source: " + exception.InnerException.Source + " | ";
            //        ErrorDescription += "Inner Exception StackTrace: " + exception.InnerException.StackTrace + " | ";
            //    }
            //    LogError(ErrorDescription, UserId, CurrentCompanyId);
            //}
        }

        public static SurnamesVM SeparateSurnames(string Surnames)
        {
            SurnamesVM surnamesVM = new SurnamesVM();
            if (!string.IsNullOrWhiteSpace(Surnames))
            {
                var palabras = Surnames.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                string apPaternoAcumulado = string.Empty;
                if (palabras.Length > 0)
                {
                    string apPaterno = palabras[0];
                    var CantidadApellidos = palabras.Where(x => x.Length > 3 || GetSpecialSurnames().Contains(x)).Count();
                    if (CantidadApellidos >= 4)
                    {
                        bool FirstSurnameFound = false;

                        for (int i = 0; i < palabras.Length; i++)
                        {
                            if (palabras[i].Length > 3 || GetSpecialSurnames().Contains(palabras[i]))
                            {
                                if (FirstSurnameFound)
                                {
                                    apPaternoAcumulado += palabras[i];
                                    surnamesVM.ApPaterno = apPaternoAcumulado;
                                    surnamesVM.ApMaterno = palabras.Length > (i + 1) ? string.Join(" ", palabras.Skip(i + 1)) : null;
                                    break;
                                }
                                FirstSurnameFound = true;
                            }
                            apPaternoAcumulado += palabras[i] + " ";
                        }
                    }
                    else if (palabras[0].Length > 3 || GetSpecialSurnames().Contains(apPaterno))
                    {
                        surnamesVM.ApPaterno = apPaterno;
                        surnamesVM.ApMaterno = palabras.Length > 1 ? string.Join(" ", palabras.Skip(1)) : null;
                    }
                    else
                    {
                        for (int i = 0; i < palabras.Length; i++)
                        {
                            if (palabras[i].Length > 3 || GetSpecialSurnames().Contains(palabras[i]))
                            {
                                apPaternoAcumulado += palabras[i];
                                surnamesVM.ApPaterno = apPaternoAcumulado;
                                surnamesVM.ApMaterno = palabras.Length > (i + 1) ? string.Join(" ", palabras.Skip(i + 1)) : null;
                                break;
                            }
                            apPaternoAcumulado += palabras[i] + " ";
                        }

                    }
                }

            }

            return surnamesVM;
        }
        public static List<string> GetSpecialSurnames()
        {
            return new List<string>
            {
                "May",
                "Gil",
                "Paz",
                "Chi",
                "Puc",
                "Moo",
                "Noh",
                "Ake"
            };
        }

        public static bool ValidateEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }
        public static string ReplacePlaceholders<T>(T model, string template)
        {
            if (string.IsNullOrEmpty(template) || model == null)
                return template;

            var propiedades = typeof(T).GetProperties();

            foreach (var propiedad in propiedades)
            {
                var valor = propiedad.GetValue(model)?.ToString() ?? string.Empty;
                template = template.Replace($"[{propiedad.Name}]", valor);
            }

            return template;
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

                        //////sheet.AutoSizeColumn(j);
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
                                cell.SetCellValue(double.Parse(data.Rows[i][j].ToString()));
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
                byte[] fileBytes;


                using (MemoryStream stream = new MemoryStream())
                {
                    workbook1.Write(stream);
                    fileBytes = stream.ToArray();
                }

                //  var stream = new MemoryStream();
                // workbook1.Write(stream);
                //byte[] fileBytes = stream.ToArray();
                return fileBytes;
            }
            catch (Exception e)
            {
                return null;
            }


        }

        public static byte[] ConvertToZip(byte[] Bytes, string NameArchive, string keyZip = null)
        {
            using (MemoryStream zipStream = new MemoryStream())
            using (ZipOutputStream zipOutput = new ZipOutputStream(zipStream))
            {
                zipOutput.SetLevel(9);
                if (!string.IsNullOrWhiteSpace(keyZip))
                {
                    zipOutput.Password = keyZip;
                }
                var entry = new ZipEntry(ZipEntry.CleanName(NameArchive))
                {
                    DateTime = DateTime.Now,
                    Size = Bytes.Length
                };

                zipOutput.PutNextEntry(entry);
                zipOutput.Write(Bytes, 0, Bytes.Length);
                zipOutput.CloseEntry();
                zipOutput.Finish();

                return zipStream.ToArray();
            }
        }


        public static byte[] DataTableToExcel(
            Dictionary<string, (string Titulo, DataTable Data)> dataTables,
            bool withColumnName,
            string fecha,
            string logoUrl,
            Dictionary<string, string> infoAdicional = null,
            int EndColum = 20,
            string HexColor = "#FFFFFF")
        {
            try
            {
                XSSFWorkbook workbook = new XSSFWorkbook();

                foreach (var item in dataTables)
                {
                    var sheetName = item.Key;
                    var titulo = item.Value.Titulo;
                    var data = item.Value.Data;

                    var sheet = workbook.CreateSheet(sheetName);

                    var titleFont = workbook.CreateFont();
                    titleFont.FontHeightInPoints = 16;
                    titleFont.IsBold = true;
                    var titleStyle = workbook.CreateCellStyle();
                    titleStyle.SetFont(titleFont);
                    titleStyle.Alignment = HorizontalAlignment.Left;

                    var dateFont = workbook.CreateFont();
                    dateFont.FontHeightInPoints = 10;
                    dateFont.IsBold = true;

                    var dateStyle = workbook.CreateCellStyle();
                    dateStyle.SetFont(dateFont);
                    dateStyle.Alignment = HorizontalAlignment.Left;

                    var headerFont = workbook.CreateFont();
                    headerFont.IsBold = true;
                    headerFont.FontHeightInPoints = 11;

                    var headerStyle = workbook.CreateCellStyle();
                    headerStyle.SetFont(headerFont);
                    headerStyle.FillForegroundColor = IndexedColors.Grey25Percent.Index;
                    headerStyle.FillPattern = FillPattern.SolidForeground;
                    headerStyle.Alignment = HorizontalAlignment.Center;
                    headerStyle.VerticalAlignment = VerticalAlignment.Center;
                    headerStyle.WrapText = true;

                    var bodyFont = workbook.CreateFont();
                    bodyFont.FontHeightInPoints = 10;

                    var bodyStyle = workbook.CreateCellStyle();
                    bodyStyle.VerticalAlignment = VerticalAlignment.Center;
                    bodyStyle.Alignment = HorizontalAlignment.Center;
                    bodyStyle.SetFont(bodyFont);

                    int currentRow = 0;

                    if (!string.IsNullOrEmpty(logoUrl))
                    {
                        byte[] logoBytes = DownloadImageFromUrl(logoUrl);
                        if (logoBytes != null)
                        {
                            int pictureIdx = workbook.AddPicture(logoBytes, PictureType.PNG);
                            var drawing = sheet.CreateDrawingPatriarch();
                            var anchor = new XSSFClientAnchor(0, 0, 0, 0, 0, 0, 1, 2);
                            drawing.CreatePicture(anchor, pictureIdx);
                        }
                    }

                    sheet.CreateRow(currentRow++);

                    sheet.AddMergedRegion(new CellRangeAddress(currentRow, currentRow, 2, 6));
                    var rowTitle = sheet.CreateRow(currentRow);
                    var cellTitle = rowTitle.CreateCell(2);
                    cellTitle.SetCellValue(titulo);
                    cellTitle.CellStyle = titleStyle;

                    var cellDate = rowTitle.CreateCell(8);
                    cellDate.SetCellValue("Fecha: " + fecha);
                    cellDate.CellStyle = dateStyle;

                    currentRow++;

                    sheet.CreateRow(currentRow++);

                    if (infoAdicional != null)
                    {
                        foreach (var kvp in infoAdicional)
                        {
                            if (!string.IsNullOrEmpty(kvp.Key) && kvp.Key.StartsWith("empty", StringComparison.OrdinalIgnoreCase))
                            {
                                sheet.CreateRow(currentRow++);
                                continue;
                            }

                            var row = sheet.CreateRow(currentRow++);
                            var cell = row.CreateCell(0);
                            cell.SetCellValue($"{kvp.Key} : {kvp.Value}");
                            cell.CellStyle = dateStyle;
                        }

                        sheet.CreateRow(currentRow++);
                    }

                    if (withColumnName)
                    {
                        var headerRow = sheet.CreateRow(currentRow++);
                        for (int c = 0; c < data.Columns.Count; c++)
                        {
                            var hcell = headerRow.CreateCell(c);
                            hcell.SetCellValue(data.Columns[c].ColumnName);
                            hcell.CellStyle = headerStyle;
                        }
                    }

                    for (int r = 0; r < data.Rows.Count; r++)
                    {
                        var row = sheet.CreateRow(currentRow++);
                        for (int c = 0; c < data.Columns.Count; c++)
                        {
                            var val = data.Rows[r][c];
                            var cell = row.CreateCell(c);

                            if (val is int i) cell.SetCellValue(i);
                            else if (val is double d) cell.SetCellValue(d);
                            else if (val is float f) cell.SetCellValue((double)f);
                            else if (val is decimal de) cell.SetCellValue((double)de);
                            else if (val is DateTime dt) cell.SetCellValue(dt);
                            else cell.SetCellValue(val?.ToString() ?? "");

                            cell.CellStyle = bodyStyle;
                        }
                    }

                    int startRow = 0;
                    int endRow = currentRow;
                    int startCol = 0;
                    int endCol = EndColum;

                    for (int r = startRow; r <= endRow; r++)
                    {
                        var row = sheet.GetRow(r) ?? sheet.CreateRow(r);
                        for (int c = startCol; c <= endCol; c++)
                        {
                            var cell = row.GetCell(c) ?? row.CreateCell(c);
                            var newStyle = workbook.CreateCellStyle();
                            newStyle.CloneStyleFrom(cell.CellStyle);
                            var customColor = new XSSFColor(System.Drawing.ColorTranslator.FromHtml(HexColor));
                            ((XSSFCellStyle)newStyle).SetFillForegroundColor(customColor);
                            newStyle.FillPattern = FillPattern.SolidForeground;
                            cell.CellStyle = newStyle;
                        }
                    }

                    for (int c = 0; c < data.Columns.Count; c++)
                        sheet.AutoSizeColumn(c);
                }

                using (var ms = new MemoryStream())
                {
                    workbook.Write(ms);
                    return ms.ToArray();
                }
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

        public static string GetDisplayName(this Enum value)
        {
            return value.GetType()
              .GetMember(value.ToString())
              .First()
              .GetCustomAttribute<DisplayAttribute>()
              ?.GetName();
        }

        public static string ConvertDateTimeToString_dd_MM_yyyy_hh_mm_ss_tt(DateTime dateTime)
        {
            return dateTime.ToString("dd-MM-yyyy hh:mm:ss tt");
        }

        private static byte[] DownloadImageFromUrl(string imageUrl)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    return client.GetByteArrayAsync(imageUrl).Result; 
                }
            }
            catch
            {
                return null; 
            }
        }
        public static string DateFormatViews(DateTime Fecha)
        {
            return Fecha.ToString("yyyy-MM-dd H:mm:ss");
        }

        public static string ConvertImageToBase64(string Path)
        {
            try
            {
                byte[] imageByteData = System.IO.File.ReadAllBytes(Path);
                string imageBase64Data = Convert.ToBase64String(imageByteData);
                return string.Format("data:image/png;base64,{0}", imageBase64Data);
            }
            catch { return ""; }
        }
        public static Image Base64ToImage(string base64String)
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
            ms.Write(imageBytes, 0, imageBytes.Length);
            return Image.FromStream(ms, true);

        }
        public static DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            DateTime unixBaseTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            return unixBaseTime.AddSeconds(unixTimeStamp).ToLocalTime();
        }

        public static int CalculateAge(DateTime birthDate)
        {
            var today = DateTime.Today;

            int age = today.Year - birthDate.Year;

            if (birthDate.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }
        public static (decimal Subtotal, decimal IVA) CalculateInvoice(decimal total, decimal tasaIVA)
        {
            decimal exactSubtotal = total / (1 + tasaIVA);

            decimal subtotal = Math.Round(exactSubtotal, 2, MidpointRounding.ToEven);

            decimal iva = Math.Round(total - subtotal, 2, MidpointRounding.ToEven);

            return (subtotal, iva);
        }




    }
}
