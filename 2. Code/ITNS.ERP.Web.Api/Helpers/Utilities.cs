using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace ITNS.ERP.Web.Api.Helpers
{
    public static class Utilities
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


        public static void Log(string logMessage, bool Delete = false)
        {
            string LogPath = @"D:\WebApp\ERP\ITNS\"; //System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            string LogName = "Synchronizer_SellerCenter.log";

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

        public static bool ValidateEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }

        public static string GetSHA256(string str)
        {
            SHA256 sha256 = SHA256Managed.Create();
            ASCIIEncoding encoding = new ASCIIEncoding();
            byte[] stream = null;
            StringBuilder sb = new StringBuilder();
            stream = sha256.ComputeHash(encoding.GetBytes(str));
            for (int i = 0; i < stream.Length; i++) sb.AppendFormat("{0:x2}", stream[i]);
            return sb.ToString();
        }

        public static decimal NoDecimals(this decimal input)
        {
            return Math.Round(input);
        }

        public static int GetPaggingCount(int count, int pageSize)
        {
            var extraCount = count % pageSize > 0 ? 1 : 0;
            return (count < pageSize) ? 1 : (count / pageSize) + extraCount;
        }
        public static DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            DateTime unixBaseTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            return unixBaseTime.AddSeconds(unixTimeStamp).ToLocalTime();
        }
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
        public static void SaveLogger(string lines, string path, string name)
        {
            try
            {
              
                string folderPath = Path.Combine(path, name);

                VerifyDir(folderPath);

                string fileName = DateTime.Now.ToString("yyyyMM_dd") + "_" + name + ".txt";
                string fullPath = Path.Combine(folderPath, fileName);

                using (StreamWriter file = new StreamWriter(fullPath, true))
                {
                    file.WriteLine(lines);
                }
            }
            catch
            {
                
            }
        }

    }
}