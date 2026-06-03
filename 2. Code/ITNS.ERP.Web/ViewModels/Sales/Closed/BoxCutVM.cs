using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Sales.Closed;
using ITNS.ERP.Web.ViewModels.Sales.POSReports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class BoxCutVM
    {
        public BoxCutVM() { this.BoxCutItemVM = new List<BoxCutItemVM>(); }

        public string Warehouse { get; set; }
        public int WHS_WarehouseId_FK {get;set;}
        public int Folio { get; set; }
        public string FolioS { get; set; }
        public decimal Difference { get; set; }
        public decimal Total { get; set; }
        public decimal TotalSystem { get; set; }
        public bool Complet { get; set; }
        public string Create_Date { get; set; }
        public string Invoices { get; set; }
        public DateTime Create_DDate { get; set; }
        public string Create_User { get; set; }
        public string Status { get; set; }
        public string StatusColor { get; set; }
        public int Id { get; set; }
        public int TabNumber { get; set; }
        public string Comment { get; set; }
        public bool Delete { get; set; }
        public bool Policy { get; set; }
        public string PolicyFolio { get; set; }
        public string PolicyDate { get; set; }
        public string PolicyStatusId { get; set; }
        public string PolicyStatus { get; set; }
        public bool SamePolicy { get; set; }
        public int PolicyId { get; set; }
        public Model.System.enums.Retail.StatusBoxCut StatusId { get; set; }
        public HttpPostedFileBase Files { get; set; }
        public List<BoxCutItemVM> BoxCutItemVM { get; set; }
        public List<BoxCutFileVM> BoxCutFileVM { get; set; }
        public List<WithdrawalBillVM> WithdrawalBillVM { get; set; }
        public List<POSReportVM> POSVM { get; set; }
        public List<BankTransactionVM> BankTransaction { get; set; }
        public BoxCutVM(BoxCut b)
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
            this.POSVM = new List<POSReportVM>();
            this.Create_DDate = b.Created_Date;
            this.Delete = false;
            foreach (var i in b.BoxCutItem)
            {
                var BI = new POS.BoxCutItemVM(i);
                if (b.BoxCutTransaction.Count() != 0)
                    if (b.BoxCutTransaction.Any(w => w.BankTransaction.Cat_RetailPaymentMethodId_FK == i.Cat_RetailPaymentMethodId_FK))
                        BI.DiffAuditoria = (BI.Total * BI.ExchangeRate) - b.BoxCutTransaction.Where(w => w.BankTransaction.Cat_RetailPaymentMethodId_FK == i.Cat_RetailPaymentMethodId_FK).Sum(s => s.BankTransaction.Deposit);
                BI.Bank = b.BoxCutTransaction.Where(w => w.BankTransaction.Cat_RetailPaymentMethodId_FK == i.Cat_RetailPaymentMethodId_FK).Sum(s => s.BankTransaction.Deposit);

                if (b.Status == StatusBoxCut.Incompleto && b.Warehouse.Company.CompanySystemAlteration.POSType==2)
                {
                    BI.Concilation = BI.Total;
                }

                this.BoxCutItemVM.Add(BI);
            }

            foreach (var i in b.BoxCutFile)
                this.BoxCutFileVM.Add(new POS.BoxCutFileVM(i));

            foreach (var i in b.BoxCutPOS)
                this.POSVM.Add(new POSReportVM(i.SA_POS));

            this.Total = this.BoxCutItemVM.Sum(s => s.Total * s.ExchangeRate);
            this.TotalSystem = this.BoxCutItemVM.Sum(s => s.TotalSystem);
            this.Difference = this.Total - this.TotalSystem;

            this.BankTransaction = new List<BankTransactionVM>();
            foreach (var i in b.BoxCutTransaction)
            {
                this.BankTransaction.Add(new BankTransactionVM(i.BankTransaction));
            }

            var pol = b.Warehouse.Company.SyncPOL.Where(w => w.ReferenceId == b.Id && w.Sys_PolicyProcessTypeId_FK == 140).ToList();
            if (pol.Count() == 0)
                Policy = false;
            else
            {
                Policy = true;
                PolicyDate = pol.FirstOrDefault().Record_Original_Date.ToShortDateString();
                PolicyStatus = pol.FirstOrDefault().SyncPOLStatus.Name;
                PolicyStatusId = pol.FirstOrDefault().Status+"";
                PolicyDate = pol.FirstOrDefault().Record_Original_Date.ToShortDateString();
                SamePolicy = pol.FirstOrDefault().Record_Original_Date.Date == b.Created_Date.Date ? true : false;
                PolicyFolio = pol.FirstOrDefault().Folio + "";
                PolicyId = pol.FirstOrDefault().Id;
            }
        }

        public BoxCutVM(BoxCut b, bool index)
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
            this.POSVM = new List<POSReportVM>();
            this.Create_DDate = b.Created_Date;
            this.Delete = false;
            foreach (var i in b.BoxCutItem)
            {
                var BI = new POS.BoxCutItemVM(i);
                if (b.BoxCutTransaction.Count() != 0)
                    if (b.BoxCutTransaction.Any(w => w.BankTransaction.Cat_RetailPaymentMethodId_FK == i.Cat_RetailPaymentMethodId_FK))
                        BI.DiffAuditoria = (BI.TotalSMX) - b.BoxCutTransaction.Where(w => w.BankTransaction.Cat_RetailPaymentMethodId_FK == i.Cat_RetailPaymentMethodId_FK).Sum(s => s.BankTransaction.Deposit);

                BI.Bank = b.BoxCutTransaction.Where(w => w.BankTransaction.Cat_RetailPaymentMethodId_FK == i.Cat_RetailPaymentMethodId_FK).Sum(s => s.BankTransaction.Deposit);
                this.BoxCutItemVM.Add(BI);
            }
             

            this.Total = this.BoxCutItemVM.Sum(s => s.Total * s.ExchangeRate);
            this.TotalSystem = this.BoxCutItemVM.Sum(s => s.TotalSystem);
            this.Difference = this.Total - this.TotalSystem;
             
        }


        public BoxCutVM(BoxCut b, string Report )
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
            this.POSVM = new List<POSReportVM>();
            this.Create_DDate = b.Created_Date;
            this.Delete = false;
            foreach (var i in b.BoxCutItem)
            {
                var BI = new POS.BoxCutItemVM(i);
                if (b.BoxCutTransaction.Count() != 0)
                    if (b.BoxCutTransaction.Any(w => w.BankTransaction.Cat_RetailPaymentMethodId_FK == i.Cat_RetailPaymentMethodId_FK))
                        BI.DiffAuditoria = (BI.TotalSMX) - b.BoxCutTransaction.Where(w => w.BankTransaction.Cat_RetailPaymentMethodId_FK == i.Cat_RetailPaymentMethodId_FK).Sum(s => s.BankTransaction.Deposit);

                BI.Bank = b.BoxCutTransaction.Where(w => w.BankTransaction.Cat_RetailPaymentMethodId_FK == i.Cat_RetailPaymentMethodId_FK).Sum(s => s.BankTransaction.Deposit);
                this.BoxCutItemVM.Add(BI);
            }  
            this.Total = this.BoxCutItemVM.Sum(s => s.Total * s.ExchangeRate);
            this.TotalSystem = this.BoxCutItemVM.Sum(s => s.TotalSystem);
            this.Difference = this.Total - this.TotalSystem;

            var pol = b.Warehouse.Company.SyncPOL.Where(w => w.ReferenceId == b.Id && w.Sys_PolicyProcessTypeId_FK == 140).ToList();
            if (pol.Count() == 0)
                Policy = false;
            else
            {
                Policy = true;
                PolicyDate = pol.FirstOrDefault().Record_Original_Date.ToShortDateString();
                PolicyStatus = pol.FirstOrDefault().SyncPOLStatus.Name;
                PolicyStatusId = pol.FirstOrDefault().Status + "";
                SamePolicy = pol.FirstOrDefault().Record_Original_Date.Date == b.Created_Date.Date ? true : false;
                PolicyFolio = pol.FirstOrDefault().Folio + "";
                PolicyId = pol.FirstOrDefault().Id;
            }

            foreach (var BI in b.BoxCutPOS.Where(w => w.SA_POS.SA_POSInvoice != null &&
                    (w.SA_POS.RetailTypeSale.Code == "MENUDEO"
                    || w.SA_POS.RetailTypeSale.Code == "APARTADO"
                    || w.SA_POS.RetailTypeSale.Code == "VTACTOTAL"
                    || w.SA_POS.RetailTypeSale.Code == "POSTPAGOTE"
                    || w.SA_POS.RetailTypeSale.Code == "PREPAGOTEL"
                    || w.SA_POS.RetailTypeSale.Code == "TIEMPOAIRE"
                    || w.SA_POS.RetailTypeSale.Code == "VENTACHIPS"
                    || w.SA_POS.RetailTypeSale.Code == "SORCONTADO"
                    || w.SA_POS.RetailTypeSale.Code == "VTAPUBCRE")).Select(w => w.SA_POS.SA_POSInvoice.CFDI_Invoice).Distinct())
            {
                this.Invoices += string.Format("{0}{1}", BI.Company.CompanyStartFolio.PrefixInvoice, BI.Folio) + " | ";
            }
        }

        public BoxCutVM(BoxCut b, int Report)
        {
            this.Id = b.Id;
            this.WHS_WarehouseId_FK = b.WHS_WarehouseId_FK;
            this.Warehouse = b.Warehouse.Name;
            this.Folio = b.Folio;   
            this.Status = StatusText(b.Status);
            this.StatusId = b.Status;
            this.StatusColor = StatusColorR(b.Status);
            this.FolioS = "1" + b.Warehouse.Code + b.Folio.ToString("D6"); 
            this.Create_DDate = b.Created_Date; 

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
                case StatusBoxCut.Revisado:
                    return Resource.Revised;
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
                case StatusBoxCut.Revisado:
                    return "alert-dark";
                default:
                    return "";
            }
        }
    } 

    public class BoxCutItemVM
    {
        public BoxCutItemVM() { }

        public int Id { get; set; }
        public int  RetailPaymentMethodId  { get; set; }
        public string RPMCode { get; set; }
        public int CurrencyId { get; set; }
        public string RetailPaymentMethod { get; set; }
        public decimal Total { get; set; }
        public decimal TotalSystem { get; set; }
        public decimal TotalMX { get; set; }
        public decimal TotalSMX { get; set; }
        public decimal Bank { get; set; }
        public decimal DiffAuditoria { get; set; }
        public decimal ExchangeRate { get; set; } 
        public decimal Concilation { get; set; }
        public bool ConcilationBC { get; set; }
        public BoxCutItemVM(BoxCutItem b)
        {
            this.Id = b.Id;
            this.RetailPaymentMethodId = b.Cat_RetailPaymentMethodId_FK;
            this.RPMCode = b.RetailPaymentMethod.Code;
            this.RetailPaymentMethod = b.RetailPaymentMethod.Name;
            this.Total = b.Total; 
            this.TotalSystem = b.TotalSystem;
            this.ExchangeRate = b.ExchangeRate;
            this.TotalMX = this.Total * this.ExchangeRate;
            this.TotalSMX = this.TotalSystem;
            this.CurrencyId = b.RetailPaymentMethod.Cat_CurrencyId_FK;
            this.ConcilationBC = b.RetailPaymentMethod.ConcilationBC;
            this.Concilation = b.Concilation; 
        }
    }
     
    public class BoxCutFileVM
    {
        public BoxCutFileVM() { }

        public int Id { get; set; }
        public string Name { get; set; }  
        public bool PDF { get; set; }
        public bool IMAGEN { get; set; }
        public string URL { get; set; }
        public string CreateDate { get; set; }
        public BoxCutFileVM(BoxCutFile b)
        {
            this.Id = b.Id;
            this.Name = b.Name;
            this.IMAGEN = Name == "" ? false : (Name.ToLower().Contains(".jpg") || Name.ToLower().Contains(".png")) ? true : false;
            this.PDF = Name == "" ? false : Name.ToLower().Contains(".pdf") ? true : false;
            this.URL = "~/Files/" + b.BoxCut.Warehouse.Cat_CompanyId_FK + "/" + "BoxCut" + "/" + b.BoxCut.Id + "/" + b.Name;
            this.CreateDate = b.Created_Date.ToString();
        }
    }
     
    public class ReportBCVM
    {
        public ReportBCVM() { }

        public DateTime DayWeek { get; set; }

        public List<BoxCutVM> BoxCut { get; set; }

    }

    public class ReportSaleGroupVM
    {
        public ReportSaleGroupVM() { }

        public int WId { get; set; }
        public string WName { get; set; }
        public int GId { get; set; }
        public string GName { get; set; }
        public string PName { get; set; }
        public decimal Total { get; set; }
        public DateTime Date { get; set; }
    }
}