using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.Closed
{
    public class ErrorCashAuditVM
    {
        public int CashOutItemId { get; set; }
        public int CashOutId { get; set; }
        public int CashOut_Folio { get; set; }
        public string CashOut_FOlioS { get; set; }
        public int WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public decimal TotalSystem { get; set; }
        public decimal TotalCashOut { get; set; }
        public decimal Diference { get; set; }
        public bool ToAdjust { get; set; }
        public DateTime Date_CashOut { get; set; }

        public ErrorCashAuditVM(Model.BoxCutItem CashAuditItem) {
            this.WarehouseId = CashAuditItem.BoxCut.WHS_WarehouseId_FK;
            this.Warehouse = string.Format("{0} | {1}", CashAuditItem.BoxCut.Warehouse.Code, CashAuditItem.BoxCut.Warehouse.Name);
            this.CashOutItemId = CashAuditItem.Id;
            this.CashOutId = CashAuditItem.POS_BoxCutId_FK;
            this.CashOut_Folio = CashAuditItem.BoxCut.Folio;
            this.CashOut_FOlioS =  "1" +CashAuditItem.BoxCut .Warehouse.Code + CashAuditItem.BoxCut.Folio.ToString("D6");
            this.TotalSystem = CashAuditItem.TotalSystem;
            this.TotalCashOut = CashAuditItem.BoxCut.BoxCutWithdrawal.Sum(a => a.Withdrawal.Total);
            this.Diference = this.TotalSystem - TotalCashOut;
            this.ToAdjust = this.TotalCashOut != this.TotalSystem;
            this.Date_CashOut = CashAuditItem.BoxCut.Created_Date;
        }

        public ErrorCashAuditVM() { }

    }
}