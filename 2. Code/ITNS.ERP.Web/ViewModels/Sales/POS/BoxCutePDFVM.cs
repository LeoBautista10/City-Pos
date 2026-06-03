using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class BoxCutePDFVM: BoxCutVM
    {
        public bool Img { get; set; }
    
        public BoxCutePDFVM() { }
        public BoxCutePDFVM(BoxCut b)
        {
            this.Id = b.Id;
            this.WHS_WarehouseId_FK = b.WHS_WarehouseId_FK;
            this.Warehouse = b.Warehouse.Name;
            this.Folio = b.Folio;
            this.Difference = b.Difference;
            this.Complet = b.Complet;
            this.Create_User = b.User.FullName;
            this.Create_Date = b.Created_Date.ToString();
            this.Status = StatusText(b.Status);
            this.StatusId = b.Status;
            this.StatusColor = StatusColorR(b.Status);
            this.FolioS = "1" + b.Warehouse.Code + b.Folio.ToString("D6");
            this.Comment = b.Comment;
            this.BoxCutItemVM = new List<BoxCutItemVM>();
            this.BoxCutFileVM = new List<BoxCutFileVM>();
            this.Create_DDate = b.Created_Date;
            this.Delete = false;
            foreach (var i in b.BoxCutItem)
                this.BoxCutItemVM.Add(new Sales.POS.BoxCutItemVM(i));

            foreach (var i in b.BoxCutFile)
                this.BoxCutFileVM.Add(new Sales.POS.BoxCutFileVM(i));

            this.Total = this.BoxCutItemVM.Sum(s => s.Total * s.ExchangeRate);
            this.TotalSystem = this.BoxCutItemVM.Sum(s => s.TotalSystem);
            this.Difference = this.Total - this.TotalSystem;
        }

        private string StatusText(StatusBoxCut id)
        {
            switch (id)
            {
                case StatusBoxCut.Incompleto:
                    return Resource.Incompleto;
                case StatusBoxCut.SinDeposito:
                    return Resource.SinDeposito;
                case StatusBoxCut.PendienteAuditoria:
                    return Resource.PendienteAuditoria;
                case StatusBoxCut.Discrepancia:
                    return Resource.Discrepancia;
                case StatusBoxCut.Completo:
                    return Resource.Complete;
                case StatusBoxCut.Automatico:
                    return Resource.Automatic;
                default:
                    return "";
            }
        }
        private string StatusColorR(StatusBoxCut id)
        {
            switch (id)
            {
                case StatusBoxCut.Incompleto:
                    return "";
                case StatusBoxCut.SinDeposito:
                    return "bg-danger text-white";
                case StatusBoxCut.PendienteAuditoria:
                    return "alert-warning";
                case StatusBoxCut.Discrepancia:
                    return "alert-info";
                case StatusBoxCut.Completo:
                    return "alert-success";
                case StatusBoxCut.Automatico:
                    return "alert-primary";
                default:
                    return "";
            }
        }


        
    }

}