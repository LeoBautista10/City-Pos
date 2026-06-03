using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.Closed
{
    public class BC_ReportPaymentsVM
    {
        public BC_ReportPaymentsVM() { 
            Branch = new List<BC_ReportPaymentsBranchVM>();
            Items = new List<BC_ReportPaymentsItemVM>();
        }
        public DateTime Date { get; set; }
        public List<BC_ReportPaymentsBranchVM> Branch { get; set; }
        public List<BC_ReportPaymentsItemVM> Items { get; set; }
    }
    public class BC_ReportPaymentsItemVM
    {
        public BC_ReportPaymentsItemVM() { }
        public int BranchId { get; set; } 
        public decimal Capture { get; set; }
        public decimal Bank { get; set; }
        public decimal DiffAuditoria { get; set; }


        public BC_ReportPaymentsItemVM(BoxCut b) 
        {
            this.BranchId = b.WHS_WarehouseId_FK;
            foreach (var i in b.BoxCutItem)
            {
                var BI = new POS.BoxCutItemVM(i);

                if (b.Warehouse.Company.CompanySystemAlteration.POSType != 2)
                {
                    if (b.BoxCutTransaction.Count() != 0)
                        if (b.BoxCutTransaction.Any(w => w.BankTransaction.Cat_RetailPaymentMethodId_FK == i.Cat_RetailPaymentMethodId_FK))
                            BI.DiffAuditoria = (BI.Total * BI.ExchangeRate) - b.BoxCutTransaction.Where(w => w.BankTransaction.Cat_RetailPaymentMethodId_FK == i.Cat_RetailPaymentMethodId_FK).Sum(s => s.BankTransaction.Deposit);

                    BI.Bank = b.BoxCutTransaction.Where(w => w.BankTransaction.Cat_RetailPaymentMethodId_FK == i.Cat_RetailPaymentMethodId_FK).Sum(s => s.BankTransaction.Deposit);

                    if (i.RetailPaymentMethod.Code == "EFVO" || i.RetailPaymentMethod.Code == "TD" || i.RetailPaymentMethod.Code == "TC" || i.RetailPaymentMethod.Code == "DOLARES")
                    {
                        this.Capture += (BI.Total * BI.ExchangeRate);
                        this.Bank += BI.Bank;
                        this.DiffAuditoria += BI.DiffAuditoria;
                    }
                }
                else
                {
                    if (i.RetailPaymentMethod.ConcilationBC)
                    {
                        this.Capture += (BI.Total * BI.ExchangeRate);
                        this.DiffAuditoria += (BI.Total * BI.ExchangeRate) - BI.Concilation;
                        this.Bank += BI.Concilation;
                    }
                }
            }
            this.Bank = this.Bank * -1;
        }
    }
    public class BC_ReportPaymentsBranchVM
    {
        public BC_ReportPaymentsBranchVM() { }
        public int BranchId { get; set; }
        public string Branch { get; set; } 
    }
}