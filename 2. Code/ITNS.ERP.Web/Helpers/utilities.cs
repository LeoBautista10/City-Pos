 
using ITNS.ERP.Data;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Ecommerce;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Entity.Validation;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions; 
using System.Web;
using System.Web.Mvc;
using static ITNS.ERP.Services.Credit.Services.ExecuteScrptSQLService;

namespace ITNS.ERP.Web.Helpers
{
    public static class Utilities
    {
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
        public static string ToAlpha(this String toSanitize)
        {
            if (toSanitize == null) return "";
            if (toSanitize.Length == 0) return "";
            string html = HttpUtility.HtmlDecode(toSanitize);
            html = Regex.Replace(html, "[^a-zA-Z=\u00C0-\u024F0-9-\u0020]", string.Empty);
            return html;
        }
        public static int ToInt32(this String toClean)
        {
            try
            {
                string result = toClean.ToAlpha();
                return Int32.Parse(result);
            }
            catch { return 0; }
        }
        public static void ClearLog(int PolicyProcess)
        {
            try
            {
                using (ERPContext _context = new ERPContext())
                {

                    List<ErrorLog> items = _context.ErrorLog.Where(d => d.ProcessId == PolicyProcess).ToList();
                    foreach (var item in items)
                        _context.ErrorLog.Remove(item);

                    _context.SaveChanges();
                }
            }
            catch { }
        }

        public static void Log(int PolicyProcess, Exception ex, int ReferenceId = 0)
        {
            SaveLog(PolicyProcess, ex.Message + " " + ex.InnerException + " " + ex.StackTrace, ReferenceId);
        }

        public static void SaveLog(int PolicyProcess, string Error, int ReferenceId = 0)
        {
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    ErrorLog err = new ErrorLog
                    {
                        AppName = "ERP",
                        ProcessId = PolicyProcess,
                        ErrorDescription = Error,
                        ReferenceId = Convert.ToInt32(ReferenceId),
                        Created_Date = DateTime.Now,
                        Created_User = 1

                    };
                    _context.ErrorLog.Add(err);
                    _context.SaveChanges();
                }
            }
            catch { }
        }

        public static string RenderPartialViewToString(this Controller controller, string viewName, object model)
        {
            if (string.IsNullOrEmpty(viewName))
            {
                viewName = controller.ControllerContext.RouteData.GetRequiredString("action");
            }

            controller.ViewData.Model = model;

            using (var sw = new StringWriter())
            {
                // Find the partial view by its name and the current controller context.
                ViewEngineResult viewResult = ViewEngines.Engines.FindPartialView(controller.ControllerContext, viewName);

                // Create a view context.
                var viewContext = new ViewContext(controller.ControllerContext, viewResult.View, controller.ViewData, controller.TempData, sw);

                // Render the view using the StringWriter object.
                viewResult.View.Render(viewContext, sw);

                return sw.GetStringBuilder().ToString();
            }
        }

        public static DateTime Trim(this DateTime date, long roundTicks)
        {
            return new DateTime(date.Ticks - date.Ticks % roundTicks, date.Kind);
        }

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
                        //////cell.CellStyle = BodyStyle;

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




        public static byte[] DataTablesToExcelMultiples(List<Tuple<DataTable, string>> tablesWithNames, bool withColumnNames)
        {
            try
            {
                XSSFWorkbook workbook = new XSSFWorkbook(); // Create a new workbook

                var titleFont = workbook.CreateFont();
                titleFont.Boldweight = (short)FontBoldWeight.Bold;
                titleFont.FontHeightInPoints = 10;
                titleFont.Color = NPOI.HSSF.Util.HSSFColor.Black.Index;

                var titleStyle = workbook.CreateCellStyle();
                titleStyle.SetFont(titleFont);

                var bodyFont = workbook.CreateFont();
                bodyFont.Boldweight = (short)FontBoldWeight.Normal;
                bodyFont.FontHeightInPoints = 10;
                bodyFont.Color = NPOI.HSSF.Util.HSSFColor.Black.Index;

                var bodyStyle = workbook.CreateCellStyle();
                bodyStyle.SetFont(bodyFont);

                // Loop through each DataTable and create a corresponding sheet
                foreach (var tableWithName in tablesWithNames)
                {
                    var dataTable = tableWithName.Item1;
                    var sheetName = tableWithName.Item2;

                    ISheet sheet = workbook.CreateSheet(sheetName); // Create sheet with name
                    sheet.CreateFreezePane(0, 1); // Freeze the first row

                    int count;
                    int j;
                    if (withColumnNames)
                    {
                        IRow row = sheet.CreateRow(0); // Create a new row for headers

                        for (j = 0; j < dataTable.Columns.Count; ++j)
                        {
                            row.CreateCell(j).SetCellValue(dataTable.Columns[j].ColumnName);
                            row.Cells[j].CellStyle = titleStyle;
                        }
                        count = 1; // Data starts after header
                    }
                    else
                    {
                        count = 0; // No header, data starts from row 0
                    }

                    for (int i = 0; i < dataTable.Rows.Count; ++i)
                    {
                        IRow row = sheet.CreateRow(count);
                        for (j = 0; j < dataTable.Columns.Count; ++j)
                        {
                            var cell = row.CreateCell(j);

                            switch (dataTable.Rows[i][j].GetType().Name.ToLower())
                            {
                                case "int":
                                    cell.SetCellValue(int.Parse(dataTable.Rows[i][j].ToString()));
                                    break;
                                case "decimal":
                                case "double":
                                case "float":
                                    cell.SetCellValue(double.Parse(dataTable.Rows[i][j].ToString()));
                                    break;
                                case "datetime":
                                    cell.SetCellValue(DateTime.Parse(dataTable.Rows[i][j].ToString()));
                                    break;
                                case "string":
                                default:
                                    cell.SetCellValue(dataTable.Rows[i][j].ToString());
                                    break;
                            }
                            cell.CellStyle = bodyStyle;
                        }
                        ++count;
                    }
                }

                byte[] fileBytes;
                using (MemoryStream stream = new MemoryStream())
                {
                    workbook.Write(stream);
                    fileBytes = stream.ToArray();
                }

                return fileBytes;
            }
            catch (Exception e)
            {
                return null;
            }
        }



        /// <summary>
        /// abbreviate numbers
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static string AbbreviateNumber(decimal? Num)
        {
            decimal num = Num == null ? 0 : Num.Value;

            if (num >= 100000000)
                return (num / 1000000).ToString("0.#M");

            if (num >= 1000000)
                return (num / 1000000).ToString("0.##M");

            if (num >= 100000)
                return (num / 1000).ToString("0.#k");

            if (num >= 10000)
                return (num / 1000).ToString("0.##k");


            return num.ToString("#,0");
        }

        public static class MemberInfoGetting
        {
            public static string GetMemberName<T>(Expression<Func<T>> memberExpression)
            {
                MemberExpression expressionBody = (MemberExpression)memberExpression.Body;
                return expressionBody.Member.Name;
            }
        }

        public static bool DetermineWeekend(DateTime Date)
        {
            if (Date.DayOfWeek == DayOfWeek.Saturday || Date.DayOfWeek == DayOfWeek.Sunday)
                return true;
            else
                return false;


        }

        public static int GetTotalWeekendDays(this DateTime StarDate, DateTime EndDate)
        {

            bool isWorkingDay(int days)
            {
                var currentDate = StarDate.AddDays(days);
                return currentDate.DayOfWeek == DayOfWeek.Saturday || currentDate.DayOfWeek == DayOfWeek.Sunday;
            }

            return Enumerable.Range(0, (EndDate - StarDate).Days).Count(isWorkingDay);
        }

        public static string RemoveDiacritics(this String s)
        {
            String normalizedString = s.Normalize(NormalizationForm.FormD);
            StringBuilder stringBuilder = new StringBuilder();

            for (int i = 0; i < normalizedString.Length; i++)
            {
                Char c = normalizedString[i];
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    stringBuilder.Append(c);
            }

            return stringBuilder.ToString();
        }

        public static string ValidateTextCellNPOI(ICell Value)
        {
            if (Value == null)
                return "";

            if (Value.CellType == CellType.Numeric)
                return Value.NumericCellValue.ToString();
            else
                return Value.StringCellValue;
        }

        public static int GetIntCellNPOI(ICell cell)
        {
            if (cell == null) return 0;
            if (cell.CellType == CellType.Numeric)
                return (int)cell.NumericCellValue;

            if (int.TryParse(cell.ToString(), out int value))
                return value;

            return 0;
        }

        public static decimal GetDecimalCellNPOI(ICell cell)
        {
            if (cell == null) return 0m;

            if (cell.CellType == CellType.Numeric)
                return Convert.ToDecimal(cell.NumericCellValue, CultureInfo.InvariantCulture);

            // Por si viene como texto: "7200.00"
            var texto = cell.ToString();
            if (decimal.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out var v))
                return v;

            // Intento con cultura local (por si usa coma)
            if (decimal.TryParse(texto, NumberStyles.Any, CultureInfo.CurrentCulture, out v))
                return v;

            return 0m;
        }

        public static bool GetBoolCellNPOI(ICell cell)
        {
            if (cell == null) return false;

            if (cell.CellType == CellType.Boolean)
                return cell.BooleanCellValue;

            var texto = cell.ToString().Trim();
            if (bool.TryParse(texto, out bool b))
                return b;

            // Por si manejas "1"/"0", "Si"/"No", etc.
            if (texto == "1" || texto.Equals("si", StringComparison.OrdinalIgnoreCase) || texto.Equals("sí", StringComparison.OrdinalIgnoreCase))
                return true;
            if (texto == "0" || texto.Equals("no", StringComparison.OrdinalIgnoreCase))
                return false;

            return false;
        }

        public static DateTime GetDateTimeCellNPOI(ICell cell)
        {
            if (cell == null) return DateTime.MinValue;

            if (cell.CellType == CellType.Numeric && DateUtil.IsCellDateFormatted(cell))
                return cell.DateCellValue;

            // Por si viene como texto, ej. "30/12/2025 17:10"
            var texto = cell.ToString().Trim();
            if (DateTime.TryParse(texto, out var dt))
                return dt;

            return DateTime.MinValue;
        }




        public static PriceList GetPriceListLastChild(PriceList PL)
        {
            if (PL.PriceList_Children.Any(a => a.Active))
                return GetPriceListLastChild(PL.PriceList_Children.First(a => a.Active));
            else
                return PL;
        }

        public static string GetDayByDayOfWeek(DayOfWeek Day)
        {
            switch (Day)
            {

                case DayOfWeek.Sunday:
                    return Resource.Sunday;
                case DayOfWeek.Monday:
                    return Resource.Monday;
                case DayOfWeek.Tuesday:
                    return Resource.Tuesday;
                case DayOfWeek.Wednesday:
                    return Resource.Wednesday;
                case DayOfWeek.Thursday:
                    return Resource.Thursday;
                case DayOfWeek.Friday:
                    return Resource.Friday;
                case DayOfWeek.Saturday:
                    return Resource.Saturday;
                default:
                    return "";

            }

        }

        public static string GetIdCCP()
        {


            StringBuilder sb = new StringBuilder(Guid.NewGuid().ToString());
            sb[0] = 'C';
            sb[1] = 'C';
            sb[2] = 'C';

            return sb.ToString();
        }

        public static int GetRegionPhoneNumber(string Phone)
        {
            var PhoneChar = Phone.ToCharArray();
            if (Phone.Length > 3)
            {

                int NPhone2 = int.Parse(string.Format("{0}{1}{2}", PhoneChar[0], PhoneChar[1], PhoneChar[2]));
                if (Regions.ContainsKey(NPhone2))
                    return Regions[NPhone2];
                else
                {
                    int NPhone = int.Parse(string.Format("{0}{1}", PhoneChar[0], PhoneChar[1]));
                    if (Regions.ContainsKey(NPhone))
                    {
                        return Regions[NPhone];
                    }

                }

                return -1;




            }
            else
                return -1;
        }


        #region LogFile
        public static void VerifyDir(string path)
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(path);
                if (!dir.Exists)
                {
                    dir.Create();
                }
            }
            catch { }
        }

        public static void SaveLogger(string lines, string path)
        {
            VerifyDir(path);
            string fileName = +DateTime.Now.Year + DateTime.Now.Month.ToString("00") + "_Log.txt";
            try
            {
                System.IO.StreamWriter file = new System.IO.StreamWriter(path + fileName, true);
                file.WriteLine(lines);
                file.Close();
            }
            catch (Exception e)
            { }
        }

        public static void SaveLoggerNoSerie(string lines, string path)
        {
            VerifyDir(path);
            string fileName = +DateTime.Now.Year + DateTime.Now.Month.ToString("00") + "_Log.txt";
            try
            {
                System.IO.StreamWriter file = new System.IO.StreamWriter(path + fileName, true);
                file.WriteLine(lines);
                file.Close();
            }
            catch (Exception e)
            { }
        }
        #endregion

        public static decimal Decimals(this decimal input, int Decimals = 2)
        {
            return Math.Round(input, Decimals, MidpointRounding.AwayFromZero);
        }

        public static decimal NoDecimals(this decimal input)
        {
            return Math.Round(input);
        }


        private static readonly Dictionary<int, int> Regions = new Dictionary<int, int>()
        {
            {55,9},
            {56,9},
            {427,9},
            {441,9},
            {483,9},
            {591,9},
            {734,9},
            {736,9},
            {738,9},
            {743,9},
            {745,9},
            //{746,9},
            {748,9},
            {759,9},
            {761,9},
            {763,9},
            {771,9},
            {772,9},
            {773,9},
            {774,9},
            {775,9},
            {776,9},
            {778,9},
            {779,9},
            //{789,9},
            {791,9},
            {777,9},
            {729,9},

        };

        public static DateTime DateBegin(this DateTime input)
        {
            return new DateTime(input.Year, input.Month, input.Day, 0, 0, 0);
        }

        public static DateTime DateEnd(this DateTime input)
        {
            return new DateTime(input.Year, input.Month, input.Day, 23, 59, 59);
        }

        public static int MonthsApart(this DateTime iniDate, DateTime endDate)
        {
            int months = (endDate.Year - iniDate.Year) * 12 + endDate.Month - iniDate.Month;
            if (endDate.Day < iniDate.Day - 1)
            {
                months--;
            }
            if (iniDate.Day == 1 && DateTime.DaysInMonth(endDate.Year, endDate.Month) == endDate.Day)
            {
                months++;
            }
            return Math.Abs(months);
        }

        public static DateTime NextDayOfWeekA(this DateTime dt, DayOfWeek day)
        {
            var d = new GregorianCalendar().AddDays(dt, -((int)dt.DayOfWeek) + (int)day);
            return (d.Day < dt.Day) ? d.AddDays(7) : d;
        }

        public static DateTime NextDayOfWeek(this DateTime from, DayOfWeek dayOfTheWeek)
        {
            var date = from.Date.AddDays(1);
            var days = ((int)dayOfTheWeek - (int)date.DayOfWeek + 7) % 7;
            return date.AddDays(days);
        }


        public static Int64 DateDiff(this DateTime StartDate, String DatePart, DateTime EndDate)
        {
            Int64 DateDiffVal = 0;
            System.Globalization.Calendar cal = System.Threading.Thread.CurrentThread.CurrentCulture.Calendar;
            TimeSpan ts = new TimeSpan(EndDate.Ticks - StartDate.Ticks);
            switch (DatePart.ToLower().Trim())
            {
                #region year
                case "year":
                case "yy":
                case "yyyy":
                    DateDiffVal = (Int64)(cal.GetYear(EndDate) - cal.GetYear(StartDate));
                    break;
                #endregion

                #region quarter
                case "quarter":
                case "qq":
                case "q":
                    DateDiffVal = (Int64)((((cal.GetYear(EndDate)
                                        - cal.GetYear(StartDate)) * 4)
                                        + ((cal.GetMonth(EndDate) - 1) / 3))
                                        - ((cal.GetMonth(StartDate) - 1) / 3));
                    break;
                #endregion

                #region month
                case "month":
                case "mm":
                case "m":
                    DateDiffVal = (Int64)(((cal.GetYear(EndDate)
                                        - cal.GetYear(StartDate)) * 12
                                        + cal.GetMonth(EndDate))
                                        - cal.GetMonth(StartDate));
                    break;
                #endregion

                #region day
                case "day":
                case "d":
                case "dd":
                    DateDiffVal = (Int64)ts.TotalDays;
                    break;
                #endregion

                #region week
                case "week":
                case "wk":
                case "ww":
                    DateDiffVal = (Int64)(ts.TotalDays / 7);
                    break;
                #endregion

                #region hour
                case "hour":
                case "hh":
                    DateDiffVal = (Int64)ts.TotalHours;
                    break;
                #endregion

                #region minute
                case "minute":
                case "mi":
                case "n":
                    DateDiffVal = (Int64)ts.TotalMinutes;
                    break;
                #endregion

                #region second
                case "second":
                case "ss":
                case "s":
                    DateDiffVal = (Int64)ts.TotalSeconds;
                    break;
                #endregion

                #region millisecond
                case "millisecond":
                case "ms":
                    DateDiffVal = (Int64)ts.TotalMilliseconds;
                    break;
                #endregion

                default:
                    throw new Exception(String.Format("DatePart \"{0}\" is unknown", DatePart));
            }
            return DateDiffVal;
        }

        public static IEnumerable<SelectListItem> WeekDays(int? WeekDay)
        {
            foreach (DayOfWeek item in Enum.GetValues(typeof(DayOfWeek)))
            {
                yield return new SelectListItem
                {
                    Text = DayOfWeekName(item)
                    ,
                    Value = Convert.ToInt32(item).ToString()
                    ,
                    Selected = WeekDay == null ? false : Convert.ToInt32(item) == WeekDay
                };
            }
        }

        public static string DayOfWeekName(DayOfWeek dow)
        {
            switch (dow)
            {
                case System.DayOfWeek.Sunday:
                    return "Domingo";
                case System.DayOfWeek.Monday:
                    return "Lunes";
                case System.DayOfWeek.Tuesday:
                    return "Martes";
                case System.DayOfWeek.Wednesday:
                    return "Miércoles";
                case System.DayOfWeek.Thursday:
                    return "Jueves";
                case System.DayOfWeek.Friday:
                    return "Viernes";
                case System.DayOfWeek.Saturday:
                    return "Sábado";
            }
            return string.Empty;
        }



        public static bool POSLoock(int WarehouseId, bool IsBranchBlocked, DayOfWeek? Day)
        {
            using (ERPContext _context = new ERPContext())
            {
                CultureInfo ci = CultureInfo.CurrentCulture;
                int currentWeek = ci.Calendar.GetWeekOfYear(DateTime.Now, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                int currentYear = DateTime.Now.Year;

                bool loock = false;

                if (IsBranchBlocked && Day.HasValue)
                {
                    int currentDay = (int)DateTime.Now.DayOfWeek;
                    int specifiedDay = (int)Day.Value;

                    currentDay = currentDay == 0 ? 7 : currentDay;
                    specifiedDay = specifiedDay == 0 ? 7 : specifiedDay;

                    if (currentDay >= specifiedDay)
                    {
                        loock = _context.PreInventoryPorgram_Inventory
                            .Where(x => x.PreInventoryProgram.WHS_WarehouseId_FK == WarehouseId
                                        && x.PreInventoryProgram.Week == currentWeek
                                        && x.PreInventoryProgram.Created_Date.Year == currentYear) 
                            .Any(x => !x.IsClosed);
                    }
                }

                return loock;
            }
        }



        public static string SeparateByCapitalLetter(this string s)
        {

            if (string.IsNullOrEmpty(s))
                return s;

            var _regexp = new Regex(@"
                (?<=[A-Z])(?=[A-Z][a-z]) |
                 (?<=[^A-Z])(?=[A-Z]) |
                 (?<=[A-Za-z])(?=[^A-Za-z])", RegexOptions.IgnorePatternWhitespace);


            return _regexp.Replace(s, " ").Trim();

        }


        public static string GetDisplayName(this Enum value)
        {
            return value.GetType()
              .GetMember(value.ToString())
              .First()
              .GetCustomAttribute<DisplayAttribute>()
              ?.GetName();
        }

     

        public static int GetPaggingCount(int count, int pageSize)
        {
            var extraCount = count % pageSize > 0 ? 1 : 0;
            return (count < pageSize) ? 1 : (count / pageSize) + extraCount;
        }



        public static IEnumerable<Exception> GetInnerExceptions(this Exception ex, int maxDepth = 5)
        {
            if (ex == null || maxDepth <= 0)
            {
                yield break;
            }

            yield return ex;

            if (ex is AggregateException ax)
            {
                foreach (var i in ax.InnerExceptions.SelectMany(ie => GetInnerExceptions(ie, maxDepth - 1)))
                    yield return i;
            }

            foreach (var i in GetInnerExceptions(ex.InnerException, maxDepth - 1))
                yield return i;
        }


        public static IEnumerable<TSource> FromHierarchy<TSource>(this TSource source,
                                                                  Func<TSource, TSource> nextItem,
                                                                  Func<TSource, bool> canContinue)
        {
            for (var current = source; canContinue(current); current = nextItem(current))
            {
                yield return current;
            }
        }

        public static IEnumerable<TSource> FromHierarchy<TSource>(
            this TSource source,
            Func<TSource, TSource> nextItem)
            where TSource : class
        {
            return FromHierarchy(source, nextItem, s => s != null);
        }

        public static string GetaAllMessages(this Exception exception)
        {
            var messages = exception.FromHierarchy(ex => ex.InnerException)
                .Select(ex => ex.Message);
            return String.Join(Environment.NewLine, messages);
        }

        public static string GetEntityValidationErrors(this DbEntityValidationException ee) {
            var errorMessage = string.Empty;
            foreach (var error in ee.EntityValidationErrors)
            {
                foreach (var thisError in error.ValidationErrors)
                {
                    errorMessage += thisError.ErrorMessage + "|";
                }
            }
            return errorMessage;
        }

        public static string ReplaceWithPropertyValues(this string input, object obj)
        {
            // Get the type of the object
            System.Type type = obj.GetType();

            // Iterate over the properties of the object
            foreach (PropertyInfo property in type.GetProperties())
            {
                // Get the value of the property
                object value = property.GetValue(obj);

                // Create a placeholder for the property value
                string placeholder = $"{{{property.Name}}}";


                // Replace the placeholder with the property value
                input = input.Replace(placeholder, value == null ? string.Empty : value.ToString());
            }

            return input;
        }


        public static bool IsMail(this string emailaddress)
        {
            try
            {
                if (string.IsNullOrEmpty(emailaddress))

                    return false;

                Regex check = new Regex(@"^(?!.*\.\.)([a-zA-Z0-9._%+-]+)@([a-zA-Z0-9-]+\.)+[a-zA-Z]{2,}$");
                return check.IsMatch(emailaddress);

                //emailaddress = emailaddress.ToLower();

                //Regex validateEmailRegex = new Regex(@"[äÄëËïÏöÖüÜÜáéíóúáéíóúÁÉÍÓÚÂÊÎÔÛâêîôûàèìòùÀÈÌÒÙñÑ;: ]+");
                //bool caracteres_especiales = validateEmailRegex.IsMatch(emailaddress);

                //if (caracteres_especiales == true)
                //    return false;


                //validateEmailRegex = new Regex("(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*|\"(?:[\\x01-\\x08\\x0b\\x0c\\x0e-\\x1f\\x21\\x23-\\x5b\\x5d-\\x7f]|\\\\[\\x01-\\x09\\x0b\\x0c\\x0e-\\x7f])*\")@(?:(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?|\\[(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?|[a-z0-9-]*[a-z0-9]:(?:[\\x01-\\x08\\x0b\\x0c\\x0e-\\x1f\\x21-\\x5a\\x53-\\x7f]|\\\\[\\x01-\\x09\\x0b\\x0c\\x0e-\\x7f])+)\\])");
                //bool cuenta_correo = validateEmailRegex.IsMatch(emailaddress); // returns True

                //return cuenta_correo;
            }
            catch { }
            {
                return false;
            }
        }


        public static DateTime StartOfWeek(this DateTime date,
                               DayOfWeek startOfWeekDay = DayOfWeek.Sunday)
        {
            while (date.DayOfWeek != startOfWeekDay)
            {
                date = date.AddDays(-1);
            }
            return date;
        }

        public static DateTime EndOfWeek(this DateTime date,
                                         DayOfWeek startOfWeekDay = DayOfWeek.Sunday)
        {
            return date.StartOfWeek(startOfWeekDay).AddDays(7).AddSeconds(-1);
        }

        public static IEnumerable<SelectListItem> GetEnumSelectList<TEnum>(TEnum? selectedValue = null) where TEnum : struct, Enum
        {
            return Enum.GetValues(typeof(TEnum))
                .Cast<TEnum>()
                .Select(t => new SelectListItem
                {
                    Text = GetDisplayName(t),
                    Value = ((int)(object)t).ToString(),
                    Selected = selectedValue.HasValue && t.Equals(selectedValue.Value)
                });
        }

        public static string DateFormatViews(DateTime Fecha)
        {
            return Fecha.ToString("yyyy-MM-dd H:mm:ss");
        }
        public static IEnumerable<SelectListItem> GetCatalogSelectList(ScriptSQL2VM modelo)
        {
            if (modelo == null)
                return Enumerable.Empty<SelectListItem>();

            var tipo = modelo.GetType();
            var propiedades = tipo.GetProperties();

            return propiedades.Select(prop => new SelectListItem
            {
                Value = prop.Name,
                Text = prop.Name
            });
        }
        public static IEnumerable<SelectListItem> GetCatalogSelectList(ScriptSQL2VM modelo, List<string> seleccionados = null)
        {
            var propiedades = modelo.GetType().GetProperties();

            return propiedades.Select(prop => new SelectListItem
            {
                Value = prop.Name,
                Text = prop.Name,
                Selected = seleccionados != null && seleccionados.Contains(prop.Name)
            });
        }

        public static string FormatDecimal(decimal? value, int? decimalPrecision)
        {
            decimal finalValue = value ?? 0m; 

            if (decimalPrecision != null)
            {
                return finalValue.ToString(
                    "N" + decimalPrecision,
                    CultureInfo.CurrentCulture
                );
            }

            return finalValue.ToString(CultureInfo.CurrentCulture);
        }

        //public static decimal GetIntegratedCost(Model.PurchaseOrderItem PoItem)
        //{

        //}

        public static IEnumerable<List<T>> Batch<T>(this List<T> source, int size)
        {
            for (int i = 0; i < source.Count; i += size)
                yield return source.GetRange(i, Math.Min(size, source.Count - i));
        }




        public static void GroupsLog(int CompanyId, int GroupId, string CodeOriginal, string NameOriginal, string CodeActual, string NameActual, int userId, TypeGroup typeGroup)
        {
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    Ecommerce_GroupLog err = new Ecommerce_GroupLog
                    {
                        Cat_CompanyId_FK = CompanyId,
                        GroupId = GroupId,
                        CodeOriginal = CodeOriginal,
                        NameOriginal = NameOriginal,
                        CodeActual = CodeActual,
                        NameActual = NameActual,
                        Created_Date = DateTime.Now,
                        Created_User = userId,
                        Group= typeGroup

                    };
                    _context.Ecommerce_GroupLog.Add(err);
                    _context.SaveChanges();
                }
            }
            catch(Exception e)
            {
            }
        }


        public static bool IsNumeric(this string str)
        {
            if (string.IsNullOrEmpty(str)) return false;
            foreach (char c in str)
            {
                if (c < '0' || c > '9') // Verifica si el carácter no es un dígito
                    return false;
            }
            return true;
        }

        public static string RedirectPostForm(string url, Dictionary<string, string> data)
        {
            var dt = DateTime.Now.ToOADate();

            var form = $"<form id='_{dt}_' method='post' action='{url}'>";

            foreach (var item in data)
                form += $"<input type='hidden' name='{item.Key}' value='{item.Value}' />";

            form += "</form>";

            form += "<script>document.getElementById('_" + dt + "_').submit();</script>";

            return form;
        }


    }
}