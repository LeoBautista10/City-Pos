using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.ProviderP
{
    public class AdvanceVM
    {
        public AdvanceVM() { }

        public int Id { get; set; }
        public string ProviderName { get; set; }
        public string CustomBrokerName { get; set; }
        public string Folio { get; set; }
        public string DateInvoice { get; set; }
        public string DatePayment { get; set; }
        public string FolioPayment { get; set; }
        public string WarDatePayment { get; set; }
        public string WarFolioPayment { get; set; }
        public string CurrencyCode { get; set; }
        public string POFolio { get; set; }
        public string Status { get; set; }
        public int StatusId { get; set; }
        public decimal Totaladv { get; set; }
        public decimal Total { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Balance { get; set; }
        public decimal Warranty { get; set; }
        public decimal WExchangeRate { get; set; }
        public string WCurrencyCode { get; set; }
        public List<PPInvoiceFileVM> InvoiceFileName { get; set; }
        public List<AdvanceVM> Third_Parties { get; set; }
        public List<PPInvoiceHistoricalVM> Bitacora { get; set; }
        public bool FromPortalP { get; set; }
        public string FromPortalP_URL { get; set; }

        #region Devolution 
        public bool DevolutionW { get; set; }
        public decimal WDevolution { get; set; }
        public string WConcilationFolio { get; set; }
        public int WConcilationId { get; set; }
        public bool DevolutionAdvance { get; set; }
        public decimal ADevolution { get; set; }
        public List<AdvanceDEVMV> AConcilation { get; set; }
        public List<AdvanceDEVMV> WConcilation { get; set; }
        #endregion
        public string PolicyFolio { get; set; }
        public int PolicyId { get; set; }
        public bool CustomsBroker { get; set; }
        public string StatusAdvanceName { get; set; }
        public int? StatusAdvanceId { get; set; }

        public string TypeInvoice { get; set; }
        public int? TypeInvoiceId { get; set; }
        public bool Complement { get; set; }
        public bool CreditNote { get; set; }
        public bool Third_PartiesBool { get; set; }
        public bool Policy { get; set; }
        public bool AdvancePaid { get; set; }
        public int? IdPayment { get; set; }

        public AdvanceVM(PPInvoice inv, string URL)
        {
            this.Id = inv.Id;
            this.Policy = true;

            this.Policy = inv.Company.SyncPOL.Any(s => s.ReferenceId == inv.Id
            && (s.Sys_PolicyProcessTypeId_FK == 220
            || s.Sys_PolicyProcessTypeId_FK == 221
            || s.Sys_PolicyProcessTypeId_FK == 222
            || s.Sys_PolicyProcessTypeId_FK == 224
            || s.Sys_PolicyProcessTypeId_FK == 223));

            this.ProviderName = inv.ProviderName;
            this.CustomBrokerName = inv.Provider.Name;
            this.Folio = inv.InvoiceFolio;
            this.DateInvoice = inv.InvoiceDate.Value.ToShortDateString();
            this.CurrencyCode = inv.Currency.Code;
            this.POFolio = inv.PPInvoiceOC.Count == 0 ? "" : inv.Company.CompanyStartFolio.PrefixPurchaseOrder+inv.PPInvoiceOC.FirstOrDefault().PurchaseOrder.Folio;
            this.Status = inv.PPInvoiceStatus.Name;
            this.AdvancePaid = false;
            if (inv.PPInvoiceAdv_THI.Count() > 0 && inv.Advance == false)
            {
                this.Status += " " + Resource.Advance;
                this.AdvancePaid = true;
            }
            this.StatusId = inv.PP_InvoiceStatusID_FK;
            this.Totaladv = inv.Amount - inv.INV_PPInvoice.Sum(s=> s.Amount);
            this.ExchangeRate = inv.Rate; 
            this.Balance =  inv.PPInvoiceAdv_THI.Sum(s => s.Amount * s.ExchangeRate)+ inv.PPTransactionInvoice.Sum(s => s.Amount * s.ExchangeRate);
            InvoiceFileName = inv.PPInvoiceFile.Select(s => new PPInvoiceFileVM { Value = s.Id + "", Text = s.Name, Admin = s.Created_User == 1 ? true : false }).ToList();
            this.FromPortalP = inv.FromPortalP;
            if (this.FromPortalP)
            {
                this.FromPortalP_URL = URL + inv.ProviderRFC + "/";
                if (inv.Third_Parties)
                    this.FromPortalP_URL = URL + inv.Provider.RFC + "/";
            }
            this.CustomsBroker = inv.Provider.CustomsBroker;
            this.StatusAdvanceId = inv.PP_AdvanceStatusID_FK;
            if (inv.PP_AdvanceStatusID_FK != null)
                this.StatusAdvanceName = inv.PPAdvanceStatus.Name;
            this.TypeInvoice = inv.TypeInvoiceProvider == null ? "" : inv.TypeInvoiceProvider.Name;
            this.TypeInvoiceId = inv.Cat_TypeInvoiceId_FK;
            this.Third_PartiesBool = inv.Third_Parties;
            this.Complement = inv.Complement;

            this.IdPayment = null;
            foreach (var T in inv.PPTransactionInvoice)
            {
                this.DatePayment = T.BankTransaction.Date_Bank.Value.ToShortDateString();
                this.FolioPayment = string.Format("{0}{1}", inv.Company.CompanyStartFolio.PrefixBankTran, T.BankTransaction.Folio);
                this.IdPayment = T.Bk_BankTransactionId_FK;
            }
        }
        public AdvanceVM(PPInvoice inv, bool Advance, string URL)
        {
            this.IdPayment = null;
            this.Id = inv.Id; 
            this.ProviderName = inv.ProviderName;
            this.CustomBrokerName = inv.Provider.Name;
            this.Folio = inv.InvoiceFolio;
            this.DateInvoice = inv.InvoiceDate.Value.ToShortDateString();
            this.CurrencyCode = inv.Currency.Code;
            this.POFolio = inv.PPInvoiceOC.Count == 0 ? "" : inv.Company.CompanyStartFolio.PrefixPurchaseOrder + inv.PPInvoiceOC.FirstOrDefault().PurchaseOrder.Folio;
            this.Status = inv.PPInvoiceStatus.Name; 
            if (inv.PPInvoiceAdv_THI.Count() > 0 && inv.Advance == false)
                this.Status += " " + Resource.Advance;
            this.StatusId = inv.PP_InvoiceStatusID_FK;
            this.Totaladv = inv.Amount - inv.INV_PPInvoice.Sum(s => s.Amount);
            this.ExchangeRate = inv.Rate;
            this.CustomsBroker = inv.Provider.CustomsBroker;
            this.FromPortalP = inv.FromPortalP;
            this.Third_Parties = new List<AdvanceVM>();
            this.TypeInvoiceId = inv.Cat_TypeInvoiceId_FK;

            if (inv.PPInvoiceOC.Count != 0)
            {
                foreach (var TP in inv.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Third_Parties == true
                && w.PPInvoice.NoAdvance==false
                && w.PPInvoice.Cat_ProviderId_FK == inv.Cat_ProviderId_FK
                && w.PPInvoice.PP_InvoiceStatusID_FK != 9
                && w.PPInvoice.Cat_TypeInvoiceId_FK != 26
                && w.PPInvoice.CreditNote==false
                ).Select(s => s.PPInvoice))
                {
                    var Third_Parties = new AdvanceVM(TP, URL);
                    if (!Third_Parties.CustomsBroker)
                        Third_Parties.Total = 0; 

                        this.Third_Parties.Add(Third_Parties);
                }

                foreach (var TP in inv.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Pedimento == true
                && w.PPInvoice.NoAdvance == false
                && w.PPInvoice.Cat_ProviderId_FK == inv.Cat_ProviderId_FK
                && w.PPInvoice.PP_InvoiceStatusID_FK != 9
                && w.PPInvoice.Third_Parties == false
                && w.PPInvoice.Cat_TypeInvoiceId_FK != 26
                && w.PPInvoice.CreditNote == false
                 ).Select(s => s.PPInvoice))
                {
                    var Third_Parties = new AdvanceVM(TP, URL);
                    if (!Third_Parties.CustomsBroker)
                        Third_Parties.Total = 0;
                     
                        this.Third_Parties.Add(Third_Parties);
                }

                foreach (var TP in inv.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Pedimento == false
                && w.PPInvoice.NoAdvance == false
                 && w.PPInvoice.Cat_ProviderId_FK == inv.Cat_ProviderId_FK
                && w.PPInvoice.PP_InvoiceStatusID_FK != 9
                && w.PPInvoice.Advance == false
                && w.PPInvoice.Cat_TypeInvoiceId_FK != 26
                && w.PPInvoice.Complement == true && w.PPInvoice.Third_Parties == false
                && w.PPInvoice.CreditNote == false
                  ).Select(s => s.PPInvoice))
                {
                    var Third_Parties = new AdvanceVM(TP, URL);

                    if (!Third_Parties.CustomsBroker)
                        Third_Parties.Total = 0;
                     
                        this.Third_Parties.Add(Third_Parties);
                }
            }

            InvoiceFileName = inv.PPInvoiceFile.Select(s => new PPInvoiceFileVM { Value = s.Id + "", Text = s.Name, Admin = s.Created_User == 1 ? true : false }).ToList();
            if (this.FromPortalP)
            {
                this.FromPortalP_URL = URL + inv.ProviderRFC + "/";

                if(inv.Third_Parties)
                    this.FromPortalP_URL = URL + inv.Provider.RFC + "/";
            }

            this.DevolutionAdvance = inv.PPTransactionDevolution.Any(a => a.Advance == true);
            this.DevolutionW = inv.PPTransactionDevolution.Any(a => a.Advance == false); 
            this.WConcilation = new List<AdvanceDEVMV>();
            if (this.DevolutionW)
            { 
                if (inv.Cat_CurrencyId_FK == inv.PPTransactionDevolution.Where(w => w.Advance == false).FirstOrDefault().BankTransaction.Bank.Cat_CurrencyId_FK)
                {
                    foreach (var DV in inv.PPTransactionDevolution.Where(w => w.Advance == false))
                    {
                        AdvanceDEVMV D = new AdvanceDEVMV();
                        D.AConcilationFolio = inv.Company.CompanyStartFolio.PrefixBankTran + DV.BankTransaction.Folio;
                        D.AConcilationId = DV.Bk_BankTransactionId_FK;
                        WConcilation.Add(D);
                        this.WDevolution += DV.BankTransaction.Deposit;
                    }
                }
                else
                    this.WDevolution = inv.Amount;

            }
            this.AConcilation = new List<AdvanceDEVMV>();
            if (this.DevolutionAdvance)
            {
                foreach (var DV in inv.PPTransactionDevolution.Where(w => w.Advance == true))
                {
                    AdvanceDEVMV D = new AdvanceDEVMV();
                    D.AConcilationFolio = inv.Company.CompanyStartFolio.PrefixBankTran + DV.BankTransaction.Folio;
                    D.AConcilationId = DV.Bk_BankTransactionId_FK;
                    AConcilation.Add(D);
                    this.ADevolution += DV.BankTransaction.Deposit;
                } 
            }

            this.Total = inv.Amount - inv.ToPay;

            foreach (var T in inv.PPTransactionInvoice.Where(w=> w.Warranty==false))
            {
                this.DatePayment = T.BankTransaction.Date_Bank.Value.ToShortDateString();
                this.FolioPayment = string.Format("{0}{1}",inv.Company.CompanyStartFolio.PrefixBankTran, T.BankTransaction.Folio);
            }
            foreach (var T in inv.PPTransactionInvoice.Where(w => w.Warranty == true))
            {
                if (inv.Cat_TypeInvoiceId_FK != 30)
                {
                    this.WarDatePayment = T.BankTransaction.Date_Bank.Value.ToShortDateString();
                    this.WarFolioPayment = string.Format("{0}{1}", inv.Company.CompanyStartFolio.PrefixBankTran, T.BankTransaction.Folio);
                    this.Total += T.BankTransaction.Withdraw;
                }
                else
                {
                    this.DatePayment = T.BankTransaction.Date_Bank.Value.ToShortDateString();
                    this.FolioPayment = string.Format("{0}{1}", inv.Company.CompanyStartFolio.PrefixBankTran, T.BankTransaction.Folio);
                }
            }

            if (Advance)
            {
                this.PolicyFolio = "";
               var pol = inv.Company.SyncPOL.Where(w => w.Concept.Contains(inv.InvoiceFolio) && w.Sys_PolicyProcessTypeId_FK == 251).FirstOrDefault();
                if (pol != null)
                {
                    this.PolicyFolio = pol.Folio+"";
                    this.PolicyId = pol.Id;
                }
                Bitacora = new List<PPInvoiceHistoricalVM>();
                foreach (var b in inv.PPInvoiceHistorical.Where(w => w.Comments!=null && w.Comments.Contains("ANT_Complemento")))
                {
                    Bitacora.Add(new PPInvoiceHistoricalVM(b));
                }
            }

            if (inv.Cat_TypeInvoiceId_FK != 30)
            {
                if (inv.PPInvoiceOC.Any(w => w.PurchaseOrder.PPInvoiceOC.Any(a => a.PPInvoice.Cat_TypeInvoiceId_FK == 30)))
                {
                    var po = inv.PPInvoiceOC.SelectMany(w => w.PurchaseOrder.PPInvoiceOC).ToList();
                    PPInvoice PPWarranty = po.Where(w => w.PPInvoice.Cat_TypeInvoiceId_FK == 30).FirstOrDefault().PPInvoice;

                    this.Warranty = PPWarranty.Amount;
                    this.WCurrencyCode = PPWarranty.Currency.Code;
                    this.WExchangeRate = PPWarranty.Rate;
                    foreach (var T in PPWarranty.PPTransactionInvoice.Where(w => w.Warranty == true))
                    {
                        this.WarDatePayment = T.BankTransaction.Date_Bank.Value.ToShortDateString();
                        this.WarFolioPayment = string.Format("{0}{1}", inv.Company.CompanyStartFolio.PrefixBankTran, T.BankTransaction.Folio);

                    }
                    if (PPWarranty.PPTransactionDevolution.Count()!=0)
                    if (PPWarranty.Cat_CurrencyId_FK == PPWarranty.PPTransactionDevolution.Where(w => w.Advance == false).FirstOrDefault().BankTransaction.Bank.Cat_CurrencyId_FK)
                    {
                        foreach (var DV in PPWarranty.PPTransactionDevolution.Where(w => w.Advance == false))
                        {
                            AdvanceDEVMV D = new AdvanceDEVMV();
                            D.AConcilationFolio = inv.Company.CompanyStartFolio.PrefixBankTran + DV.BankTransaction.Folio;
                            D.AConcilationId = DV.Bk_BankTransactionId_FK;
                            WConcilation.Add(D);
                            this.WDevolution += DV.BankTransaction.Deposit; 
                        }
                    }
                    else
                        this.WDevolution = inv.Amount;

                }
                else
                {
                    this.Warranty = inv.Warranty == null ? 0 : inv.Warranty.Value;
                    this.WCurrencyCode = inv.WCurrency != null ? inv.WCurrency.Code : "";
                    this.WExchangeRate = inv.WarrantyERate == null ? 0 : inv.WarrantyERate.Value;
                }
            }
            decimal Tran = 0;
            if(!inv.Advance)
                Tran = inv.PPTransactionInvoice.Sum(s => s.Amount * s.ExchangeRate);

            this.Balance = this.Total - (inv.PPInvoiceAdv_ADV.Sum(s => s.Amount* s.ExchangeRate)+ Tran);
            if (inv.Cat_TypeInvoiceId_FK == 30)
            {
                this.Balance -= (this.WDevolution);
            }
            else
            {
                this.Balance -= (this.ADevolution);
            }

            if (this.Balance < 0)
                this.Balance = 0;

            this.StatusAdvanceId = inv.PP_AdvanceStatusID_FK;
            if (inv.PP_AdvanceStatusID_FK != null)
                this.StatusAdvanceName = inv.PPAdvanceStatus.Name;
            this.TypeInvoice = inv.TypeInvoiceProvider == null ? "" : inv.TypeInvoiceProvider.Name;
            this.Third_PartiesBool = inv.Third_Parties;
            this.Complement = inv.Complement;
        }
    }

    public class AdvanceDEVMV
    {
        public AdvanceDEVMV() { }
        public string AConcilationFolio { get; set; }
        public int AConcilationId { get; set; }
    }
}