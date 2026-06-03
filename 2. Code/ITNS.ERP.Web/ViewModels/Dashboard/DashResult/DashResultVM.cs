using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Dashboard.DashResult
{
    public class DashResultVM
    {
        public DashResultVM() { }


        public int CompanyId { get; set; } 
        public string Branch { get; set; }
        public string BranchCode { get; set; }
        public int type { get; set; } // 1 - Ingreso, 2 - Costo, 3 - Gasto
        public string typeName { get; set; }
        public int ArtcileId { get; set; }
        public bool ItsAPayment { get; set; }
        public string TypeSale { get; set; }
        public int? TypeSaleId { get; set; }
        public string Group { get; set; }
        public string Group2 { get; set; }
        public string Group3 { get; set; }
        public int? Group2Id { get; set; }
        public int? Group3Id { get; set; }

        public string Expense1 { get; set; }
        public string Expense2 { get; set; }

        public decimal Qty { get; set; }
        public decimal Total { get; set; }
        public decimal Totalpayjoy { get; set; }
        public decimal Unitcost { get; set; }
        public decimal UnitcostOC { get; set; }
        public decimal AverageCost { get; set; }
        public decimal TotalAV { get; set; }
        public decimal TotalOC { get; set; }

        public string Company { get; set; }
        public string Comment { get; set; }
        public string Origin { get; set; }
        public int TOrigin { get; set; }
        public string Folio { get; set; }
        public string Prov { get; set; }
        public string PettyCash { get; set; }
        public int RegisterId { get; set; }
        public int BranchId { get; set; }
        public int? ExpenseId { get; set; } 
         public string Mes { get; set; }
        public string Division { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Active { get; set; }

        public DashResultVM(PPInvoiceBranch v, DateTime Start, DateTime End)
        {

            var thisM = v.PPInvoice.PPTransactionInvoice
                .Where(w => w.BankTransaction.Date_Bank.Value >= Start
                && w.BankTransaction.Date_Bank.Value <= End).ToList();

            decimal Descuento = 0, Nc_Subtotal =0;
            foreach (var nc in v.PPInvoice.INV_PPInvoice)
            {
                Nc_Subtotal += nc.Amount * nc.PPInvoice.Rate;
                if (nc.CN_PPInvoice.PPTaxs.Any(a => a.IVA))
                {
                    var ivam = nc.CN_PPInvoice.PPTaxs.Where(a => a.IVA).Max(s => s.Tasa);
                    if (ivam < 1)
                        Nc_Subtotal = Nc_Subtotal / (1 + ivam);
                    else
                        Nc_Subtotal = Nc_Subtotal / (1 + ivam/100);

                }
            }
            Descuento = (Nc_Subtotal / v.PPInvoice.PPTransactionInvoice.Count()) * thisM.Count(); 
                 
            decimal expensesDiv = ((v.Expense_Amount / v.PPInvoice.PPTransactionInvoice.Count())*thisM.Count())-Descuento;

            //decimal RetencionOtr = 0, FacInv = 0; 
            //if (thisM.Sum(s => s.Amount * s.ExchangeRate) < v.PPInvoice.Amount * v.PPInvoice.Rate)
            //{
            //decimal  FacInv = (1 + v.PPInvoice.PPTaxs.Where(w => w.IVA).Select(s2 => (s2.Tasa > (decimal)0.99 ? s2.Tasa / 100 : s2.Tasa)).Sum(s3 => s3)
            //                  - v.PPInvoice.PPTaxs.Where(w => w.Retention && !(w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Select(s => (s.Tasa > (decimal)0.99 ? s.Tasa / 100 : s.Tasa)).Distinct().Sum(s => s)
            //                   + v.PPInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Select(s => (s.Tasa > (decimal)0.99 ? s.Tasa / 100 : s.Tasa)).Distinct().Sum(s => s));
            //decimal RetencionOtr = (v.PPInvoice.Amount - v.PPInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Sum(s => s.Total)) / FacInv;
            //expensesDiv = RetencionOtr;
            //}

            this.CompanyId = v.PPInvoice.Cat_CompanyId_FK;
            this.RegisterId = v.PP_InvoiceId_FK;
            this.BranchId = v.War_WarehouseId_FK;
            this.Company = v.PPInvoice.Company.Name;
            this.TOrigin = 1;
            this.Origin = "Factura";
            this.Folio = v.PPInvoice.InvoiceFolio;
            this.Branch = v.Branch.Code + " " + v.Branch.Name;
            this.BranchCode = v.Branch.Code;
            this.Mes = thisM.FirstOrDefault().BankTransaction.Date_Bank.Value.Month + "";
            this.type = 3;
            this.Group = "";
            this.Group2 = "";
            this.Group3 = "";
            this.TypeSale = "";
            this.Prov = v.PPInvoice.ProviderName;
            this.PettyCash = v.PPInvoice.UUID;
            this.ExpenseId = v.PPInvoice.Cat_TypeInvoiceId_FK.Value;
            var expense = v.PPInvoice.TypeInvoiceProvider.Name.Split('|');
            if (expense.Count()==2)
            {
                this.Expense1 = expense[0];
                this.Expense2 = expense[1]; 
            } 
            this.Qty = 1;
            this.Total = expensesDiv * -1;
            this.TotalAV = expensesDiv * -1;
            this.TotalOC = expensesDiv * -1;
            this.Comment = thisM.FirstOrDefault().BankTransaction.Concept +" | " + thisM.FirstOrDefault().BankTransaction.Date_Bank.Value.ToShortDateString();
        }

        public DashResultVM(BankTransactionBranch v)
        {
            this.CompanyId = v.Bank_File.BankTransaction.Bank.Cat_CompanyId_FK;
            this.RegisterId = v.Bank_FileId_FK;
            this.BranchId = v.War_WarehouseId_FK;
            this.Company = v.Bank_File.BankTransaction.Bank.Company.Name;
            this.TOrigin = 2;
            this.Origin = "Caja Chica";
            this.Folio = v.Bank_File.BankTransaction.Bank.Company.CompanyStartFolio.PrefixBankTran+v.Bank_File.BankTransaction.Folio;
            this.Branch = v.Branch.Code + " " + v.Branch.Name;
            this.type = 3;
            this.Group = "";
            this.Group2 = "";
            this.Group3 = "";
            this.TypeSale = "";
            this.PettyCash = v.Bank_File.BankTransaction.Bank.Name+" | "+v.Bank_File.BankTransaction.Bank.PettyCash.User.FullName;
            this.BranchCode = v.Branch.Code;
            this.Mes = v.Bank_File.BankTransaction.Date_Bank.Value.Month + "";
            this.Comment = v.Bank_File.Comment;

            this.ExpenseId = v.Bank_File.TypeInvoiceProvider.Id;
            var expense = v.Bank_File.TypeInvoiceProvider.Name.Split('|');
            if (expense.Count() == 2)
            {
                this.Expense1 = expense[0];
                this.Expense2 = expense[1];
            }
            decimal Expense_Amount = v.Bank_File.IVA == null ? v.Expense_Amount : v.Expense_Amount / (1 + v.Bank_File.IVA.Value);
            this.Qty = 1;
            this.Total = Expense_Amount * -1;
            this.TotalAV = Expense_Amount * -1;
            this.TotalOC = Expense_Amount * -1;
        }
        public DashResultVM(Kpi_BranchExpense v)
        {
            this.CompanyId = v.Branch.Cat_CompanyId_FK;
            this.RegisterId = v.Id;
            this.BranchId = v.War_WarehouseId_FK;
            this.Company = v.Branch.Company.Name;
            this.TOrigin = 3;
            this.Origin = "Manual";
            this.Folio = v.Date_Expense.ToShortDateString();
            this.Branch = v.Branch.Code + " " + v.Branch.Name;
            this.BranchCode = v.Branch.Code;
            this.type = 3;
            this.Group = "";
            this.Group2 = "";
            this.Group3 = "";
            this.TypeSale = "";
            this.Mes = v.Date_Expense.Month + "";
            this.ExpenseId = v.TypeInvoiceProvider.Id;
            this.Comment = v.Comment;
            var expense = v.TypeInvoiceProvider.Name.Split('|');
            if (expense.Count() == 2)
            {
                this.Expense1 = expense[0];
                this.Expense2 = expense[1];
            }
            this.Qty = 1;
            this.Total = v.Expense_Amount * -1;
            this.TotalAV = v.Expense_Amount * -1;
            this.TotalOC = v.Expense_Amount * -1;
        }

        public DashResultVM(Kpi_EDR_Log v)
        { 
            this.RegisterId = v.Id; 
            this.Company = v.Branch.Company.Name;
            this.TOrigin = 3; 
            this.Branch = v.Branch.Code + " " + v.Branch.Name;
            this.BranchCode = v.Branch.Code;
            this.type = v.TypeEDR;
            this.Group = v.SubGroup   != null ? v.SubGroup.Group.Name: "";
            this.Group2 = v.SubGroup != null ? v.SubGroup.Name : "";
            this.Group3 = v.ThirdGroup != null ? v.ThirdGroup.Name : "";
            this.TypeSale =v.TypeEDR==1 &&v.RetailTypeSale==null?"Manual": v.RetailTypeSale!=null?v.RetailTypeSale.Name:"";
            this.Mes = v.Date_MY.Month + "";
            if (v.TypeInvoiceProvider != null)
            {
                var expense = v.TypeInvoiceProvider.Name.Split('|');
                if (expense.Count() == 2)
                {
                    this.Expense1 = expense[0];
                    this.Expense2 = expense[1];
                }
            }
            this.Qty = v.Quantity ==null?0: v.Quantity.Value;
            this.Total = v.Total ;
            this.TotalAV = v.TotalAV;
            this.TotalOC = v.TotalOC;
        }
    }

    public class DashResultN1
    {
        public DashResultN1()
        {
            Mes = new List<NivelItem>();
        }
        public List<NivelItem> Mes { get; set; } 
        public string Tabla { get; set; }
    }

    public class NivelItem
    {
        public NivelItem()
        { 
        }
        public string Mes { get; set; }
        public string MesId { get; set; }
    }

    public class ReportLevel
    {
        public int CompanyId { get; set; }
        public string Company { get; set; }
        public List<MonthData> MonthlyTotals { get; set; }
        public List<BranchLevel> Branches { get; set; } 
    }

    public class BranchLevel
    {
        public int BranchId { get; set; }
        public string Branch { get; set; }
        public List<MonthData> MonthlyTotals { get; set; }
        public List<TypeLevel> Types { get; set; }  
    }

    public class TypeLevel
    {
        public int TypeNameId { get; set; }
        public string TypeName { get; set; }
        public List<MonthData> MonthlyTotals { get; set; }
        public List<GroupLevel> Groups { get; set; }   
    }

    public class GroupLevel
    {
        public int? GroupId { get; set; }
        public string Group { get; set; }
        public List<MonthData> MonthlyTotals { get; set; }
        public List<TypeSaleLevel> TypeSales { get; set; }  
    }

    public class TypeSaleLevel
    {
        public int? TypeSaleId { get; set; }
        public string TypeSale { get; set; } 
        public List<MonthData> MonthlyTotals { get; set; }  
    }

    public class MonthData
    {
        public string Mes { get; set; } // o int MesId
        public decimal Qty { get; set; }
        public decimal Total { get; set; }
        public decimal TotalAV { get; set; }
        public decimal TotalOC { get; set; }
    }
}