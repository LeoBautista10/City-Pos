using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Bank;
using ITNS.ERP.Model.System.enums.Finance;
using ITNS.ERP.Web.Validations.Bank;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.ProviderP;
using ITNS.ERP.Web.ViewModels.Sync;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Bank
{
    public class BankTransactionVM : IValidatableObject
    {
        public int? Id { get; set; }
        public string Folio { get; set; }
        public DateTime CreateDate { get; set; }
        public string BankReferent { get; set; }
        public string Concept { get; set; }
        public decimal? Deposit { get; set; }
        public decimal? Withdraw { get; set; }
        public decimal? Balance { get; set; }
        public string Bank_Code { get; set; }
        public int? BankId { get; set; }
        public int? BankDesId { get; set; }
        public int? TypeTransactionId { get; set; }
        public int? ProviderId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? SalesOrderId { get; set; }
        public Model.System.enums.Vale.ValeApplyTo? ValeApplyTo { get; set; }
        public int? ValeId { get; set; }
        public int? TemplateId { get; set; }
        public string TypeTransactionName { get; set; }
        public string Name { get; set; }
        public string AccountNumber { get; set; }
        public string CurrencyName { get; set; }
        public decimal BalanceBank { get; set; }
        public string OperationNumber { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal CVD_TOTAL { get; set; }

        public string Text_Withdraw { get; set; }
        public decimal Amount { get; set; }
        public string Text_Amount { get; set; }
        public string DateTransaction { get; set; }
         
        public bool Concilation { get; set; }
        public string UserConcilation { get; set; }
        public DateTime DateConcilation { get; set; }
        public DateTime DateBank { get; set; }
        public string DateBank_ST { get; set; }
        public string CPFolio { get; set; }
        public string Account { get; set; } 

        public bool CXP { get; set; }
        public bool CXC { get; set; }
        public bool Tax { get; set; }
        public bool Advance { get; set; } 
        public bool Ch_Cancel { get; set; }

        public List<BankTransactionVM> BankTransaction { get; set; }
        public PolicyVM PolicyVM { get; set; }
        public decimal? DepositMXN { get; set; }
        public decimal? WithdrawMXN { get; set; }

        public int? CustomerId { get; set; }
        public string Customer { get; set; }
        public string Currency { get; set; }

        public int TypePolyce { get; set; }
        public string JsonCenterCost { get; set; }

        //For new column in transaction detail
        public decimal? AmountWhenBankInDollars { get; set; }
        public bool Edit { get; set; }
        public string ProviderName { get; set; }
        public string PurchaseOrder { get; set; }
        public string Vale { get; set; }
        public bool bankIsAPettyCash { get; set; } = false;
        public StatusTransaction Status { get; set; }
        public StatusTransaction StatusEx { get; set; }
        public string Observation { get; set; }

        public int? WayToPayId { get; set; }
        public string WayToPay { get; set; }


        public int? PaymethodsId { get; set; }
        public string Paymethods { get; set; }
        public string StatusExName { get; set; }
        public string StatusExColor { get; set; }
        public string PettyCashManager { get; set; }
        public string Bank { get; set; }
        public HttpPostedFileBase FilePDF { get; set; }
        public List<HttpPostedFileBase> FilePDFs { get; set; }
        public List<BankFileVM> Files { get; set; }

        public List<BkTransaccionPPInvoiceVM> Items { get; set; }
        public List<BkTransaccionExpenses> ItemsEx { get; set; }


        public StatusTransaction? Authorize { get; set; }
        public string CommentsAuthorization { get; set; }
        public DateTime? DateAuthorization { get; set; }
        public string UserAuthorizer { get; set; }
        public DateTime DateBoxCut { get; set; }
        public string BankOrigin { get; set; }
        public string BankDestino { get; set; }

        public int SaveAndSend { get; set; }
        public bool userCreate { get; set; }
        public string Bank_Name { get; set; }
        public string Provaider { get; set; }
        public decimal InvoiceAmount { get; set; }
        public List<CostCenterVM> CC { get; set; }

        public int? Pol_diarioId { get; set; }
        public int Folio_Id { get; set; }
        public string FilesFormatted { get; set; }
        public BankTransactionVM(Model.Bank b, string PrefixBankTran)
        {
            this.Files = new List<BankFileVM>();
            BankId = b.Id;
            TypePolyce = b.Company.PolicyClass;
            Name = b.Name;
            AccountNumber = b.Name;
            CurrencyName = b.Currency.Name;
            BankTransaction = new List<BankTransactionVM>();
            BalanceBank = b.Balance;
            foreach (var bt in b.BankTransaction)
            {
                BankTransaction.Add(new BankTransactionVM(bt, PrefixBankTran));
            }
            if (b.PettyCash != null)
            {
                this.PettyCashManager = b.PettyCash.User.FullName;
            }
            PolicyVM = new PolicyVM();
        }
        public BankTransactionVM(Model.Bank b, string PrefixBankTran, bool detail )
        {
            this.Files = new List<BankFileVM>();
            BankId = b.Id;
            TypePolyce = b.Company.PolicyClass;
            Name = b.Name;
            AccountNumber = b.Name;
            CurrencyName = b.Currency.Name;
            BankTransaction = new List<BankTransactionVM>();
            BalanceBank = b.Balance;
           
            if (b.PettyCash != null)
            {
                this.PettyCashManager = b.PettyCash.User.FullName;
            }
            PolicyVM = new PolicyVM();
        }
        public BankTransactionVM(BankTransaction bt, string PrefixBankTran)
        {
            this.Pol_diarioId = bt.Pol_DiarioId_FK;
            this.WayToPayId = bt.Sys_SAT_WayToPayId_FK;
            this.WayToPay = bt.Sys_SAT_WayToPayId_FK == null ? "" : bt.SAT_WayToPay.Name;
            this.Bank = bt.Bank.Name;
            if (bt.Bank.PettyCash != null)
            {
                this.PettyCashManager = bt.Bank.PettyCash.User.FullName;
            }
            this.Authorize = bt.StatusEX;
            this.CommentsAuthorization = bt.CommentsAuthorization;
            this.DateAuthorization = bt.DateAuthorization;
            this.UserAuthorizer = bt.UserAuthorization == null ? "" : bt.UserAuthorization.FullName;

            this.StatusExName = StatusText(bt.StatusEX);
            this.StatusExColor = StatusColorR(bt.StatusEX);
            this.PaymethodsId = bt.Cat_RetailPaymentMethodId_FK;
            this.Paymethods = bt.Cat_RetailPaymentMethodId_FK == null ? "" : bt.RetailPaymentMethod.Name;
            this.TypePolyce = bt.Bank.Company.PolicyClass;
            this.ProviderId = bt.Cat_ProviderId_FK;
            this.ProviderName = bt.Provider != null ? bt.Provider.Name : "";
            this.PurchaseOrder = bt.PurchaseOrder != null ? bt.Bank.Company.CompanyStartFolio.PrefixPurchaseOrder+ bt.PurchaseOrder.Folio : "";
            this.Vale = bt.Vales?.Folio.ToString("D4");
            this.Concept = bt.Concept;
            this.Id = bt.Id;
            this.Deposit = bt.Deposit;
            this.BankReferent = bt.BankReferent;
            this.Bank_Name = bt.Bank.Bank_Name;
            this.Withdraw = bt.Withdraw;
            this.Balance = bt.Balance;
            this.BankId = bt.Cat_BankId_FK;
            this.TypeTransactionId = bt.Cat_TypeTransactionId_FK;
            this.TypeTransactionName = bt.TypeTransaction.Name;
            this.CreateDate = bt.Created_Date;
            this.Folio= string.Format("{0}{1}  ", PrefixBankTran, bt.Folio.ToString("0000"));
            this.Folio_Id = bt.Folio;
            if(bt.CFDI_Invoice!=null)
                this.CPFolio = string.Format("{0}{1}  ", "CP", bt.CFDI_Invoice.Folio.ToString("0000"));
            this.Text_Withdraw = string.Format("{0:c4}", bt.Withdraw + bt.Deposit);
            this.Amount = (Deposit.Value+ Withdraw.Value) - bt.PPTransactionInvoice.Sum(s => s.Amount);
            this.Text_Amount= string.Format("{0:c4}", Amount);
            this.DateTransaction = bt.Created_Date.ToString();
            this.Concilation = bt.Concilation;
            this.OperationNumber = bt.OperationNumber;
            this.DateBank = bt.Date_Bank.Value;
            this.DateBank_ST = bt.Date_Bank.Value.ToShortDateString();
            this.Name = bt.Bank.Name;
            this.CurrencyName = bt.Bank.Currency.Name;
            this.Currency = bt.Bank.Currency.Code;
            this.ExchangeRate = bt.ExchangeRate.Value;
            this.Ch_Cancel = bt.Ch_Cancel;
            if (this.Concilation)
            {
                this.UserConcilation = bt.UserCon.FullName;
                this.DateConcilation = bt.Date_Concilation.Value;
            }
            if (bt.Ch_Cancel)
            {
                this.DateConcilation = bt.Date_Concilation.Value;
            }
            PolicyVM = new PolicyVM();
            this.CXP = false;
            this.CXC = false;
            this.Tax = false;
            this.Advance = false;

            if (bt.PPTransactionInvoice.Count>0)
            {
                this.CXP = true;
                if (bt.PPTransactionInvoice.Any(a => a.PPInvoice.Tax == true))
                    this.Tax = true;
                if (bt.PPTransactionInvoice.Any(a => a.PPInvoice.Advance == true))
                    this.Advance = true;
            }
            if (bt.TransactionInvoice.Count > 0)
            {
                this.CXC = true; 
            }
            this.DepositMXN = bt.Deposit * bt.ExchangeRate; 
            this.WithdrawMXN = bt.Withdraw * bt.ExchangeRate;

            if (bt.Bank.Cat_CurrencyId_FK != 1 && bt.Bank.Cat_CurrencyId_FK != 3)
            {
                this.AmountWhenBankInDollars = (Deposit.Value + Withdraw.Value) * bt.ExchangeRate;
            }

            if (bt.Bank.Is_layout && bt.Concilation==false)
            {
                if (bt.PPTransactionInvoice.Count() != 0)
                    if (!bt.Bank.Company.SyncPOL.Any(s => s.ReferenceId == bt.Id && s.Sys_PolicyProcessTypeId_FK == 230))
                        this.Edit = true;
            }
            this.Files = new List<BankFileVM>();
            foreach (var f in bt.Bank_File)
            {
                this.Files.Add(new BankFileVM(f)); 
            }

            this.Observation = bt.Observation;
            this.StatusEx = bt.StatusEX;
            if (bt.StatusEX == StatusTransaction.Authorized || bt.StatusEX == StatusTransaction.Deposit)
            {
                this.Authorize = StatusTransaction.Authorized;
            }
            if (bt.BankTransactionDestinations.Count() != 0)
            {
                string FolioOrigin = string.Format("{0}{1}  ", PrefixBankTran, bt.BankTransactionDestinations.FirstOrDefault().Folio.ToString("0000"));
                this.BankOrigin = bt.BankTransactionDestinations.FirstOrDefault().Bank.Name + " | " + FolioOrigin; 
            }
            if (bt.BankTransactionOrigin  != null)
            {
                if (bt.BankTransactionOrigin.BankTransactionDestinations.Count() != 0)
                {
                    string FolioDestino = string.Format("{0}{1}  ", PrefixBankTran, bt.BankTransactionOrigin.Folio.ToString("0000")); 
                    this.BankDestino = bt.BankTransactionOrigin.BankTransactionDestinations.FirstOrDefault().BankDes.Name+" | "+ FolioDestino;
                }
            } 
            this.Provaider = bt.Provider?.Name;
        }
          
        public BankTransactionVM(BankTransaction bt, int CurrentUser =0)
        {
            this.Pol_diarioId = bt.Pol_DiarioId_FK;

            if (bt.Bank.PettyCash != null)
            {
                this.PettyCashManager = bt.Bank.PettyCash.User.FullName;
            }

            this.Bank = bt.Bank.Name;
            this.Authorize = bt.StatusEX;
            this.CommentsAuthorization = bt.CommentsAuthorization;
            this.DateAuthorization = bt.DateAuthorization;
            this.UserAuthorizer = bt.UserAuthorization==null?"":bt.UserAuthorization.FullName;

            userCreate = false;
            if (CurrentUser == bt.Created_User)
                userCreate =  true;

            this.StatusExName = StatusText(bt.StatusEX);
            this.StatusExColor = StatusColorR(bt.StatusEX);
            this.WayToPayId = bt.Sys_SAT_WayToPayId_FK;
            this.WayToPay = bt.Sys_SAT_WayToPayId_FK == null ? "" : bt.SAT_WayToPay.Name;
            this.PaymethodsId = bt.Cat_RetailPaymentMethodId_FK;
            this.Paymethods = bt.Cat_RetailPaymentMethodId_FK == null ? "" : bt.RetailPaymentMethod.Name;
            this.ProviderId = bt.Cat_ProviderId_FK;
            this.ProviderName = bt.Provider != null ? bt.Provider.Name : "";
            this.PurchaseOrder = bt.PurchaseOrder != null ? bt.Bank.Company.CompanyStartFolio.PrefixPurchaseOrder + bt.PurchaseOrder.Folio : "";
            this.Vale = bt.Vales?.Folio.ToString("D4");
            this.Concept = bt.Concept;
            this.Id = bt.Id;
            this.Deposit = bt.Deposit;
            this.BankReferent = bt.BankReferent;
            this.Bank_Name = bt.Bank.Bank_Name;
            this.Withdraw = bt.Withdraw;
            this.Balance = bt.Balance;
            this.BankId = bt.Cat_BankId_FK;
            this.Bank_Code = bt.Bank.Is_PettyCash ? string.Format("{0} | {1}", bt.Bank.Code, bt.Bank.PettyCash.User.FullName) : bt.Bank.Code.ToString();

            this.TypeTransactionId = bt.Cat_TypeTransactionId_FK;
            this.TypeTransactionName = bt.TypeTransaction.Name;
            this.CreateDate = bt.Created_Date;
            this.Folio = string.Format("{0}{1}  ", bt.Bank.Company.CompanyStartFolio.PrefixBankTran, bt.Folio.ToString("0000"));
            this.Folio_Id = bt.Folio;
            if (bt.CFDI_Invoice != null)
                this.CPFolio = string.Format("{0}{1}  ", "CP", bt.CFDI_Invoice.Folio.ToString("0000"));
            this.Text_Withdraw = string.Format("{0:c4}", bt.Withdraw + bt.Deposit);
            this.Amount = (Deposit.Value + Withdraw.Value) - bt.PPTransactionInvoice.Sum(s => s.Amount);
            this.Text_Amount = string.Format("{0:c4}", Amount);
            this.DateTransaction = bt.Created_Date.ToString();
            this.Concilation = bt.Concilation;
            this.OperationNumber = bt.OperationNumber;
            this.DateBank = bt.Date_Bank.Value;
            this.DateBank_ST = bt.Date_Bank.Value.ToShortDateString();
            this.Name = bt.Bank.Name;
            this.CurrencyName = bt.Bank.Currency.Name;
            this.ExchangeRate = bt.ExchangeRate.Value;
            this.Ch_Cancel = bt.Ch_Cancel;
            if (this.Concilation)
            {
                this.UserConcilation = bt.UserCon.FullName;
                this.DateConcilation = bt.Date_Concilation.Value;
            }
            if (bt.Ch_Cancel)
            {
                this.DateConcilation = bt.Date_Concilation.Value;
            }
            PolicyVM = new PolicyVM();
            this.CXP = false;
            this.CXC = false;
            this.Tax = false;

            if (bt.BoxCutTransaction.Count > 0)
            {
                this.DateBoxCut = bt.BoxCutTransaction.FirstOrDefault().BoxCut.Created_Date;
            }

            if (bt.TransactionInvoice.Count > 0)
            {
                this.CXC = true;  
            }
            if (bt.PPTransactionInvoice.Count > 0)
            {
                this.CXP = true;
                if (bt.PPTransactionInvoice.Any(a => a.PPInvoice.Tax == true))
                    this.Tax = true;
            }
            if (bt.TransactionInvoice.Count() > 0)
            {
                if(bt.Bank.Cat_CurrencyId_FK==1)
                {
                    this.ExchangeRate = 1;
                }
                else
                this.ExchangeRate = bt.TransactionInvoice.FirstOrDefault().Invoice.ExchangeRate;
                this.DepositMXN = bt.Deposit * this.ExchangeRate;  
                this.Currency = bt.Bank.Currency.Code;
                this.Customer = bt.TransactionInvoice.Count() > 0 ? bt.TransactionInvoice.FirstOrDefault().Invoice.Customer.Name : "";
            }
            if (bt.PPTransactionInvoice.Count() > 0)
            {
                if (bt.Bank.Cat_CurrencyId_FK == 1)
                {
                    this.ExchangeRate = 1;
                }
                else
                this.ExchangeRate = bt.PPTransactionInvoice.FirstOrDefault().PPInvoice.Rate;
                this.DepositMXN = bt.Withdraw* this.ExchangeRate;
                this.Currency = bt.Bank.Currency.Code;
                this.Customer = bt.PPTransactionInvoice.Count() > 0 ? bt.PPTransactionInvoice.FirstOrDefault().PPInvoice.ProviderName : "";
            }
             

            BalanceBank = bt.Bank.Balance;
            this.Status = bt.Status;
            this.Observation = bt.Observation;
            this.StatusEx = bt.StatusEX;
            this.Provaider = bt.Provider?.Name;

            if (bt.Bank_File != null && bt.Bank_File.Any())
            {
                this.FilesFormatted = string.Join("; ",
                    bt.Bank_File.Select(f =>
                        $"{bt.Date_Bank.Value:yyyyMMdd}_{bt.OperationNumber}_{f.Name}"
                    )
                );
            }
        }

        public BankTransactionVM(BankTransaction bt, bool edit)
        {

            this.Pol_diarioId = bt.Pol_DiarioId_FK;
            if (bt.Bank.PettyCash != null)
            {
                this.PettyCashManager = bt.Bank.PettyCash.User.FullName;
            }

            this.InvoiceAmount = bt.PPTransactionInvoice?.Count() == 0 ? 0 : bt.PPTransactionInvoice.Sum(s => s.PPInvoice.AmountMXN);
            this.Bank = bt.Bank.Name;
            this.Authorize = bt.StatusEX;
            this.CommentsAuthorization = bt.CommentsAuthorization;
            this.DateAuthorization = bt.DateAuthorization;
            this.UserAuthorizer = bt.UserAuthorization == null ? "" : bt.UserAuthorization.FullName;

            this.StatusExName = StatusText(bt.StatusEX);
            this.StatusExColor = StatusColorR(bt.StatusEX);
            this.WayToPayId = bt.Sys_SAT_WayToPayId_FK;
            this.WayToPay = bt.Sys_SAT_WayToPayId_FK == null ? "" : bt.SAT_WayToPay.Name;
            this.PaymethodsId = bt.Cat_RetailPaymentMethodId_FK;
            this.Paymethods = bt.Cat_RetailPaymentMethodId_FK == null ? "" : bt.RetailPaymentMethod.Name;
            this.ProviderId = bt.Cat_ProviderId_FK;
            this.ProviderName = bt.Provider != null ? bt.Provider.Name : "";
            this.PurchaseOrder = bt.PurchaseOrder != null ? bt.Bank.Company.CompanyStartFolio.PrefixPurchaseOrder + bt.PurchaseOrder.Folio : "";
            this.Vale = bt.Vales?.Folio.ToString("D4");
            this.Concept = bt.Concept;
            this.Id = bt.Id;
            this.Deposit = bt.Deposit;
            this.BankReferent = bt.BankReferent;
            this.Bank_Name = bt.Bank.Bank_Name;
            this.Withdraw = bt.Withdraw;
            this.Balance = bt.Balance;
            this.BankId = bt.Cat_BankId_FK;
            this.Bank_Code = bt.Bank.Is_PettyCash ? string.Format("{0} | {1}", bt.Bank.Code, bt.Bank.PettyCash.User.FullName) : bt.Bank.Code.ToString();

            this.TypeTransactionId = bt.Cat_TypeTransactionId_FK;
            this.TypeTransactionName = bt.TypeTransaction.Name;
            this.CreateDate = bt.Created_Date;
            this.Folio = string.Format("{0}{1}  ", bt.Bank.Company.CompanyStartFolio.PrefixBankTran, bt.Folio.ToString("0000"));
            if (bt.CFDI_Invoice != null)
                this.CPFolio = string.Format("{0}{1}  ", "CP", bt.CFDI_Invoice.Folio.ToString("0000"));
            this.Text_Withdraw = string.Format("{0:c4}", bt.Withdraw + bt.Deposit);
            this.Amount = (Deposit.Value + Withdraw.Value) - bt.PPTransactionInvoice.Sum(s => s.Amount);
            this.Text_Amount = string.Format("{0:c4}", Amount);
            this.DateTransaction = bt.Created_Date.ToString();
            this.Concilation = bt.Concilation;
            this.OperationNumber = bt.OperationNumber;
            this.DateBank = bt.Date_Bank.Value;
            this.DateBank_ST = bt.Date_Bank.Value.ToShortDateString();
            this.Name = bt.Bank.Name;
            this.CurrencyName = bt.Bank.Currency.Name;
            this.ExchangeRate = bt.ExchangeRate.Value;
            this.Ch_Cancel = bt.Ch_Cancel;
            if (this.Concilation)
            {
                this.UserConcilation = bt.UserCon.FullName;
                this.DateConcilation = bt.Date_Concilation.Value;
            }
            if (bt.Ch_Cancel)
            {
                this.DateConcilation = bt.Date_Concilation.Value;
            }
            PolicyVM = new PolicyVM();
            this.CXP = false;
            this.CXC = false;
            this.Tax = false;

            if (bt.BoxCutTransaction.Count > 0)
            {
                this.DateBoxCut = bt.BoxCutTransaction.FirstOrDefault().BoxCut.Created_Date;
            }

            if (bt.TransactionInvoice.Count > 0)
            {
                this.CXC = true;
            }
            if (bt.PPTransactionInvoice.Count > 0)
            {
                this.CXP = true;
                if (bt.PPTransactionInvoice.Any(a => a.PPInvoice.Tax == true))
                    this.Tax = true;
            }
            if (bt.TransactionInvoice.Count() > 0)
            {
                if (bt.Bank.Cat_CurrencyId_FK == 1)
                {
                    this.ExchangeRate = 1;
                }
                else
                    this.ExchangeRate = bt.TransactionInvoice.FirstOrDefault().Invoice.ExchangeRate;
                this.DepositMXN = bt.Deposit * this.ExchangeRate;
                this.Currency = bt.Bank.Currency.Code;
                this.Customer = bt.TransactionInvoice.Count() > 0 ? bt.TransactionInvoice.FirstOrDefault().Invoice.Customer.Name : "";
            }
            if (bt.PPTransactionInvoice.Count() > 0)
            {
                if (bt.Bank.Cat_CurrencyId_FK == 1)
                {
                    this.ExchangeRate = 1;
                }
                else
                    this.ExchangeRate = bt.PPTransactionInvoice.FirstOrDefault().PPInvoice.Rate;
                this.DepositMXN = bt.Withdraw * this.ExchangeRate;
                this.Currency = bt.Bank.Currency.Code;
                this.Customer = bt.PPTransactionInvoice.Count() > 0 ? bt.PPTransactionInvoice.FirstOrDefault().PPInvoice.ProviderName : "";
            }

            this.ItemsEx = new List<BkTransaccionExpenses>();
            foreach (var f in bt.Bank_File)
            {
                this.ItemsEx.Add(new BkTransaccionExpenses(f));
            }
            this.Items = new List<BkTransaccionPPInvoiceVM>();
            foreach (var f in bt.PPTransactionInvoice)
            {
                this.Items.Add(new BkTransaccionPPInvoiceVM(f));
            }

            BalanceBank = bt.Bank.Balance;
            this.Status = bt.Status;
            this.Observation = bt.Observation;
            this.StatusEx = bt.StatusEX;
            this.Provaider = bt.Provider?.Name;



            if (bt.Bank_File != null && bt.Bank_File.Any())
            {
                this.FilesFormatted = string.Join("; ",
                    bt.Bank_File.Select(f =>
                        $"{bt.Date_Bank.Value:yyyyMMdd}_{bt.OperationNumber}_{f.Name}"
                    )
                );
            }

        }

        public BankTransactionVM()
        {
            BankTransaction = new List<BankTransactionVM>();
            PolicyVM = new PolicyVM();
            this.bankIsAPettyCash = false;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new BankTransactionVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }


        private string StatusText(StatusTransaction id)
        {
            switch (id)
            {
                case StatusTransaction.Created:
                    return Resource.Created;
                case StatusTransaction.Authorized:
                    return Resource.Authorized;
                case StatusTransaction.Rejected:
                    return Resource.Rejected;
                case StatusTransaction.Deposit:
                    return "Repuesto";
                case StatusTransaction.PendingToSend:
                    return "Pendiente por enviar";
                default:
                    return "";
            }
        }
        private string StatusColorR(StatusTransaction id)
        {
            switch (id)
            { 
                case StatusTransaction.Rejected:
                    return "bg-danger text-white";
                case StatusTransaction.Created:
                    return "alert-warning";
                case StatusTransaction.Authorized:
                    return "alert-success";
                case StatusTransaction.Deposit:
                    return "alert-info";
                case StatusTransaction.PendingToSend:
                    return "alert-warning";
                default:
                    return "";
            }
        }
    }
}