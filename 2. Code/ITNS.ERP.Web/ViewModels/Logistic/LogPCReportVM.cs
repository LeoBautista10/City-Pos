using ITNS.ERP.Web.ViewModels.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Logistic
{
    public class LogPCReportVM
    {
        public LogPCReportVM() {
            this.DateWeek = new List<DateWeek>();
            this.Seller = new List<LogPCReportSellerVM>();
            this.Truck = new List<LogPCReportTruckVM>();
            this.Artcile = new List<LogPCReportArtcileVM>();


            this.DateWeekDay = new List<DateWeek>();
            this.SellerDay = new List<LogPCReportSellerVM>();
            this.TruckDay = new List<LogPCReportTruckVM>();
            this.ArtcileDay = new List<LogPCReportArtcileVM>();
        }
        #region Por semanas
        public List<DateWeek> DateWeek { get; set; } 
        public List<LogPCReportSellerVM> Seller { get; set; }
        public List<LogPCReportArtcileVM> Artcile { get; set; }
        public List<LogPCReportTruckVM> Truck { get; set; }
        #endregion


        #region Por semanas Dias
        public List<DateWeek> DateWeekDay { get; set; }
        public List<LogPCReportSellerVM> SellerDay { get; set; }
        public List<LogPCReportArtcileVM> ArtcileDay { get; set; }
        public List<LogPCReportTruckVM> TruckDay { get; set; }
        #endregion
    }
    public class LogPCReportSellerVM
    {
        public LogPCReportSellerVM()
        {
        }
        public int SellerId { get; set; }
        public string Seller { get; set; }
        public int QtySale { get; set; }
        public int QtyArticle { get; set; }
        public decimal KG { get; set; }
        public int weekNumber { get; set; }
    }

    public class LogPCReportArtcileVM
    {
        public LogPCReportArtcileVM()
        {
        }

        public int SellerId { get; set; }
        public int GroupId { get; set; }
        public int SubgroupId { get; set; }
        public int ArticleId { get; set; }

        public string Seller { get; set; }
        public string Group { get; set; }
        public string Subgroup { get; set; }
        public string Code { get; set; }
        public string Article { get; set; } 
        public int QtyArticle { get; set; }
        public decimal KG { get; set; }
        public int weekNumber { get; set; }
    }

    public class LogPCReportTruckVM
    {
        public LogPCReportTruckVM()
        {
        }
        public string Truck { get; set; }
        public decimal inUse { get; set; }
        public decimal Capacity { get; set; }
        public decimal Porcentage { get; set; }
        public int PLoadFull { get; set; }
        public int weekNumber { get; set; }
    }
}