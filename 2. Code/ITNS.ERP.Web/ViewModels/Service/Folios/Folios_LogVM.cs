using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Contract;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Service.Folios
{
    public class Folios_LogVM
    {
        public int? Id { get; set; }
        public string Date { get; set; }
        
        public int? FolioId { get; set; }
        public int? StatusId { get; set; }
        public int SubStatusId { get; set; }
        public string TypeChange { get; set; }
        public string Comment { get; set; }
        public string Hours { get; set; }
        public decimal? AverageTime { get; set; }
        public string User { get; set; }
        public string StatusFolio { get; set; }
        public string SubStatusFolio { get; set; }
        public List<Folios_LogBreathalyserVM> Lst_LogBreathalyserVM { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Folios_LogVM() { }
        public Folios_LogVM(Model.Folios_Log fl)
        {
            this.Id = fl.Id;
            this.Date = fl.Created_Date.ToString("yyyy-MM-dd");
            this.Hours = fl.Created_Date.ToString("HH:mm ");
            this.AverageTime = fl.AverageTime;
            this.CreatedDate = fl.Created_Date;
            this.User = fl.User.FullName;
            this.StatusFolio = fl.FoliosSubStatus.FoliosEstatus.Name;
            this.SubStatusFolio = fl.FoliosSubStatus.Name;
            this.TypeChange = fl.FoliosSubStatus.TypeChange;
            this.Comment = fl.Comment;
            this.StatusId = fl.FoliosSubStatus.FoliosEstatusId_FK;
            this.SubStatusId = fl.SubStatusFolioId_FK;

            var Lst_LogBreathalyser = new List<Folios_LogBreathalyserVM>();
            fl.Folios_Log_Breathalyser.ToList().ForEach(b => Lst_LogBreathalyser.Add(new Folios_LogBreathalyserVM(b)));
            this.Lst_LogBreathalyserVM = Lst_LogBreathalyser;
        }
    }
}