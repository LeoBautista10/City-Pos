using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.ProviderP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Finance
{
    public class CXPVM
    {
        public CXPVM()
        { 
            poId = new List<int>();
            ReceptionDateList = new List<SelectListItem>();
            Vsr = true;
        }

        public bool BlackList { get; set; }
        public int InvoiceId { get; set; }
        public string FolioInvoice { get; set; }
        public string CreatedUser { get; set; }
        public string FolioPO { get; set; }
        public int CompanyId { get; set; }
        public string Company { get; set; }
        public int CustomerId { get; set; }
        public int SaleId { get; set; }
        public string Provider { get; set; }
        public string ProviderRFC { get; set; }
        public int ProviderId { get; set; }
        public string Customer { get; set; }
        public int? CurrencyId { get; set; }
        public string Currency { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountExtra { get; set; }
        public decimal ToPay { get; set; }
        public decimal? Amount_T { get; set; }
        public decimal AmountER { get; set; }
        public decimal ExchangeRate { get; set; }
        public int PaymentDays { get; set; }
        public decimal AamountPayable { get; set; }
        public string InvoiceDate { get; set; }
        public int StatusID { get; set; }
        public string StatusName { get; set; }
        public DateTime PaymentDate { get; set; } 
        public DateTime LimitPaymentDate { get; set; }
        public DateTime InvoiceDateTime { get; set; }
        public DateTime? InvoiceDateTime_T { get; set; }
        public string ProgramDate { get; set; }
        public double PaymentDaysActual { get; set; }
        public string TipoDeComprobante { get; set; }
        public decimal Total { get; set; }

        public int position { get; set; }

        public List<SelectListItem> BankTransaction { get; set; }

        public bool National { get; set; }
        public int Complement { get; set; }
        public int TypeThird_Parties { get; set; }
        public bool ComplementF { get; set; }
        public bool CreditNote { get; set; }
        public bool Tax { get; set; }


        public bool Pediment { get; set; }
        public bool Impo { get; set; }


        public List<PPInvoiceFileVM> InvoiceFileName { get; set; }
        public bool FromPortalP { get; set; }
        public string FromPortalP_URL { get; set; }

        public HttpPostedFileBase xml { get; set; }
        public HttpPostedFileBase pdf { get; set; }
        public HttpPostedFileBase Other { get; set; }
         
        public decimal Tax_Amount { get; set; }
        public decimal IVA { get; set; }
        public decimal? Retention { get; set; }
        public int? TaxId { get; set; }

        // Reporte Porte de Montos 
        public decimal R_Subtotal { get; set; }
        public decimal R_IVA { get; set; }
        public decimal R_IVA_MX { get; set; }
        public decimal R_Total { get; set; }
        public decimal R_Total_MX { get; set; }
        public decimal R_Subtotal_USD { get; set; }
        public decimal R_Subtotal_MX { get; set; }



        public decimal TotalProduct { get; set; }
        public int? UnitOfMeasureID { get; set; }

        public List<int> poId { get; set; }
        public int purchaseId { get; set; }

        public string Comment { get; set; }
        public List<SelectListItem> Id_POProgram { get; set; }
        public List<SelectListItem> PickId { get; set; }
        public List<int> PPInvoiceWAR { get; set; }
        public string Authorization_Comment { get; set; }

        public int CommentID { get; set; }
        public bool Autorization { get; set; }
        public string User_Aut { get; set; }
        public decimal? Warranty { get; set; }
        public bool Advance { get; set; }
        public bool Third_Parties { get; set; }
        public bool CostIndirect { get; set; }
        public bool Sol_Paid { get; set; }
        public int? WCurrencyId { get; set; }
        public decimal? WarrantyPaid { get; set; }
        public decimal? WarrantyERate { get; set; }

        public string OVFolio { get; set; }
        public int? OVid { get; set; }
        public DateTime? ATD { get; set; }


        public List<SelectListItem> ReceptionDateList { get; set; }
        public List<SelectListItem> PurchaseOrderList { get; set; }
        public List<SelectListItem> CreditNoteList { get; set; }
        public List<SelectListItem> BranchList { get; set; }
        public decimal CreditNoteTotal { get; set; }
        public decimal PaidTotal { get; set; }
        public int TypeInvoiceId { get; set; }
        public int TypeInvoiceNCId { get; set; }
        public int InvoiceANTId { get; set; }
        public string UUID { get; set; }
        public string TypeInvoice { get; set; }
        public bool Vsr { get; set; }
        public string WayToPay_FK { get; set; }
        public string PaymentMethod_FK { get; set; }
        public string UseCFDI_FK { get; set; }
        public int? ExpenseAccountId { get; set; }

        public string JsonBranchExpense { get; set; }
        public List<int> CPInvoiceId { get; set; }
        public List<int> BranchId { get; set; }
        public List<SelectListItem> WarehouseName { get; set; }
        public bool GroupExpenseEnabled { get; set; }
        public int? Cat_ExpenseGroupId { get; set; }
        public CXPVM(PPInvoice Pin,bool ReceptionDate, string PrefixBankTran, string URL)
        {
            BankTransaction = new List<SelectListItem>();
            PurchaseOrderList = new List<SelectListItem>();
            ReceptionDateList = new List<SelectListItem>();
            this.Comment = Pin.Comment;

            this.WayToPay_FK = Pin.SAT_WayToPay;
            this.PaymentMethod_FK = Pin.SAT_PaymentMethod;
            this.BlackList = Pin.Provider.BlackList;
            this.TypeInvoice = Pin.TypeInvoiceProvider == null ? "" : Pin.TypeInvoiceProvider.Name;
            this.TypeInvoiceId = Pin.Cat_TypeInvoiceId_FK == null ? 0 : Pin.Cat_TypeInvoiceId_FK.Value;
            this.InvoiceId = Pin.Id;
            this.ComplementF = Pin.Complement;
            this.CreditNote = Pin.CreditNote;
            this.Tax = Pin.Tax;
            this.FolioInvoice = Pin.InvoiceFolio;
            this.CreatedUser = Pin.UserCreate.FullName;
            this.CompanyId = Pin.Cat_CompanyId_FK;
            this.Company = string.Format("{0} | {1}  ", Pin.Company.Name, Pin.Company.RFC);
            this.ProviderId = Pin.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} | {1}  ", Pin.Provider.Name, Pin.Provider.RFC);
            this.CurrencyId = Pin.Cat_CurrencyId_FK;
            this.Currency = Pin.Currency.Code;
            this.StatusID = Pin.PP_InvoiceStatusID_FK;
            this.StatusName = Pin.PPInvoiceStatus.Name; 
            if (Pin.PPInvoiceAdv_THI.Count() > 0 && Pin.Advance == false)
                this.StatusName += " " + Resource.Advance;
            this.Total = Pin.Amount;
            this.Amount = Pin.ToPay;
            this.ToPay = Pin.ToPay;
            this.ExchangeRate = Pin.Rate;
            this.AmountER = Pin.ToPay * Pin.Rate;
            this.UnitOfMeasureID = Pin.Cat_UnitOfMeasureID_FK;
            this.TotalProduct = Pin.TotalProduct;
            this.FromPortalP = Pin.FromPortalP;
            this.UUID = Pin.UUID;
            if (Pin.PPInvoiceHistorical.Count > 0)
            {
                foreach(var item in Pin.PPInvoiceHistorical)
                {
                    if(item.PP_InvoiceStatusID_FK == 2)
                    {
                        this.Authorization_Comment = item.Comments;
                        this.CommentID = item.Id;
                        break;
                    }
                }
            }

            if (this.FromPortalP)
            {
                this.FromPortalP_URL = URL + Pin.ProviderRFC + "/";
            }

            this.Retention = Pin.Retention;
            if (!Pin.Complement)
                this.PaymentDays = Pin.PPInvoiceOC.Count != 0 ? Pin.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PaymentTerms.Days : Pin.Provider.PaymentTerms.Days;
            else
                this.PaymentDays = Pin.Provider.PaymentTerms.Days;

            if (!Pin.Complement)
            {
                foreach (var OC in Pin.PPInvoiceOC)
                {
                    PurchaseOrderList.Add(new SelectListItem
                    {
                        Value = OC.PurchaseOrder.Id + "",
                        Text = string.Format("{0}{1}", Pin.Company.CompanyStartFolio.PrefixPurchaseOrder, OC.PurchaseOrder.Folio)
                    }
                );
                }
            }

            if (Pin.PPInvoiceOC.Count > 0)
            {
                this.Id_POProgram = new List<SelectListItem>();
                foreach(var item in Pin.PPInvoiceOC)
                {
                    SelectListItem po = new SelectListItem
                    {
                        Text = string.Format("{0}{1}", item.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, item.PurchaseOrder.Folio),
                        Value = item.PO_PurchaseOrderId_FK.ToString()
                    };
                    this.Id_POProgram.Add(po);
                }
            }
            if (Pin.PPInvoiceOC.Count > 0)
            {
                this.WarehouseName = new List<SelectListItem>();
                foreach (var item in Pin.PPInvoiceOC)
                {
                    SelectListItem po = new SelectListItem
                    {
                        Text = string.Format("{0}", item.PurchaseOrder.Warehouse.Name),
                        Value = item.PO_PurchaseOrderId_FK.ToString()
                    };
                    this.WarehouseName.Add(po);
                }
            }




            

            this.BranchList = new List<SelectListItem>();
            if (Pin.PPInvoiceBranch.Count != 0)
            {
                this.BranchList = Pin.PPInvoiceBranch.Select(s => new SelectListItem
                {
                    Text = string.Format("{0} | {1} {2}", s.Branch.Code, s.Branch.Name, string.Format("{0:c0}", s.Expense_Amount)),
                    Value = s.Branch.Id + ""
                }).ToList();

            }


            this.PickId = new List<SelectListItem>();
            if (Pin.PPInvoicePIK.Count != 0)
            {
                foreach (var po in Pin.PPInvoicePIK)
                {
                    SelectListItem item = new SelectListItem
                    {
                        Text = string.Format("{0}{1}", Pin.Company.CompanyStartFolio.PrefixPickingList, po.PickingList.Folio),
                        Value = po.PickingList.Id + ""
                    };
                    PickId.Add(item);
                }
            }
            this.PPInvoiceWAR = new List<int>(); 
            if (Pin.PPInvoiceWAR.Count != 0)
            {
                this.PPInvoiceWAR = Pin.PPInvoiceWAR.Select(s => s.PO_PurchaseOrderId_FK).ToList(); 
            }

            if (Pin.PrograminDate == null)
            {
                if (ReceptionDate)
                {
                    this.PaymentDate = Pin.Created_Date;
                    this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
                }
                else
                {
                    this.PaymentDate = Pin.InvoiceDate.Value;
                    this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
                }
            }
            else
            {
                this.PaymentDate = Pin.InvoiceDate.Value;
                this.LimitPaymentDate = Pin.PrograminDate.Value; 
            }

            this.PaymentDaysActual = Math.Ceiling( (LimitPaymentDate - DateTime.Now).TotalDays);
            this.InvoiceFileName = Pin.PPInvoiceFile.Select(s => new PPInvoiceFileVM { Value = s.Id + "", Text = s.Name, Admin = s.Created_User == 1 ? true : false }).ToList();
            this.ProgramDate = Pin.PrograminDate == null ? "" : Pin.PrograminDate.Value.ToShortDateString();

            if (Pin.PPTransactionInvoice.Count() != 0)
            {
                BankTransaction = new List<SelectListItem>();
                foreach (var tin in Pin.PPTransactionInvoice)
                {
                    this.PaidTotal += tin.Amount;
                    SelectListItem item = new SelectListItem();
                    item.Value = tin.Bk_BankTransactionId_FK + "";
                    item.Text = string.Format("{0}{1} - {2}  ", Pin.Company.CompanyStartFolio.PrefixBankTran,
                        tin.BankTransaction.Folio.ToString("0000"), tin.BankTransaction.Date_Bank.Value.ToShortDateString());
                    BankTransaction.Add(item);
                }
            }

            this.R_Total = Pin.Amount;
            this.Pediment = Pin.Pedimento;

            if (Pin.PPInvoiceHistorical.Count > 0)
            {
                foreach (var item in Pin.PPInvoiceHistorical)
                {
                    if (item.PP_InvoiceStatusID_FK == 2 && this.User_Aut != "")
                    {
                        this.User_Aut = item.User.FullName;
                    } 
                }
            }

            CreditNoteList = new List<SelectListItem>();
            if (Pin.INV_PPInvoice.Count > 0)
            {
                foreach (var item in Pin.INV_PPInvoice)
                {
                    CreditNoteTotal += item.Amount;
                    CreditNoteList.Add(new SelectListItem
                    {
                        Value = item.CN_PPInvoice.Id + "",
                        Text = string.Format("{0} - {1}  ", item.CN_PPInvoice.InvoiceFolio, string.Format("{0:c4}", item.Amount))
                    });
                }
            }

            this.Advance = Pin.Advance;
            this.Third_Parties = Pin.Third_Parties;
            this.Sol_Paid = Pin.Sol_Paid;

            this.Warranty = Pin.Warranty;
            this.WCurrencyId = Pin.Cat_WCurrencyId_FK;
            this.WarrantyERate = Pin.WarrantyERate;
            this.WarrantyPaid = Pin.WarrantyPaid;

            this.ReceptionDateList = new List<SelectListItem>();
            if (!Pin.Complement)
            {
                foreach (var OC in Pin.PPInvoiceOC)
                {
                    foreach (var T in OC.PurchaseOrder.Reception.Where(w => w.Cancel != true))
                    {
                        ReceptionDateList.Add(new SelectListItem
                        {
                            Value = T.Id + "",
                            Text = string.Format("{0}{1} - {2}  ", Pin.Company.CompanyStartFolio.PrefixReception, T.Folio.ToString("00"), T.Created_Date.ToShortDateString())
                        }
                    );
                    }
                }
            }
            this.Cat_ExpenseGroupId = Pin.Cat_ExpenseGroupId_FK;
        }
         
        public CXPVM(PPInvoice Pin, string URL)
        {
            BankTransaction = new List<SelectListItem>();
            PurchaseOrderList = new List<SelectListItem>();
            ReceptionDateList = new List<SelectListItem>();
            this.Comment = Pin.Comment;
            this.TypeInvoice = Pin.TypeInvoiceProvider == null ? "" : Pin.TypeInvoiceProvider.Name;
            this.TypeInvoiceId = Pin.Cat_TypeInvoiceId_FK == null ? 0 : Pin.Cat_TypeInvoiceId_FK.Value;
            this.BlackList = Pin.Provider.BlackList;
            this.InvoiceId = Pin.Id;
            this.ComplementF = Pin.Complement;
            this.CreditNote = Pin.CreditNote;
            this.Tax = Pin.Tax;
            this.FolioInvoice = Pin.InvoiceFolio;
            this.CompanyId = Pin.Cat_CompanyId_FK;
            this.Company = string.Format("{0} | {1}  ", Pin.Company.Name, Pin.Company.RFC);
            this.ProviderId = Pin.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} | {1}  ", Pin.Provider.Name, Pin.Provider.RFC);
            this.CurrencyId = Pin.Cat_CurrencyId_FK;
            this.Currency = Pin.Currency.Code;
            this.StatusID = Pin.PP_InvoiceStatusID_FK;
            this.StatusName = Pin.PPInvoiceStatus.Name;
            if (Pin.PPInvoiceAdv_THI.Count() > 0 && Pin.Advance == false)
                this.StatusName += " " + Resource.Advance;
            this.Total = Pin.Amount;
            this.Amount = Pin.ToPay;
            this.ToPay = Pin.ToPay;
            this.ExchangeRate = Pin.Rate;
            this.AmountER = Pin.ToPay * Pin.Rate;
            this.Retention = Pin.Retention;
            this.UnitOfMeasureID = Pin.Cat_UnitOfMeasureID_FK;
            this.TotalProduct = Pin.TotalProduct;
            this.UUID = Pin.UUID;

            if (!Pin.Complement)
                this.PaymentDays = Pin.PPInvoiceOC.Count != 0 ? Pin.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PaymentTerms.Days : Pin.Provider.PaymentTerms.Days;
            else
                this.PaymentDays = Pin.Provider.PaymentTerms.Days; 

            if (!Pin.Complement)
            {
                foreach (var OC in Pin.PPInvoiceOC)
                {
                    PurchaseOrderList.Add(new SelectListItem
                    {
                        Value = OC.PurchaseOrder.Id + "",
                        Text = string.Format("{0}{1}", Pin.Company.CompanyStartFolio.PrefixPurchaseOrder, OC.PurchaseOrder.Folio)
                    }
                );
                }
            }



            this.BranchList = new List<SelectListItem>();
            if (Pin.PPInvoiceBranch.Count != 0)
            {
                this.BranchList = Pin.PPInvoiceBranch.Select(s => new SelectListItem
                {
                    Text = string.Format("{0} | {1} {2}", s.Branch.Code, s.Branch.Name, string.Format("{0:c0}", s.Expense_Amount)),
                    Value = s.Branch.Id + ""
                }).ToList();

            }

            this.FromPortalP = Pin.FromPortalP;
            if (this.FromPortalP)
            {
                this.FromPortalP_URL = URL + Pin.ProviderRFC + "/";
            }
            this.PaymentDate = Pin.InvoiceDate.Value;
            this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);

            this.PaymentDaysActual = Math.Ceiling((LimitPaymentDate - DateTime.Now).TotalDays);
            this.InvoiceFileName = Pin.PPInvoiceFile.Select(s => new PPInvoiceFileVM { Value = s.Id + "", Text = s.Name, Admin = s.Created_User == 1 ? true : false }).ToList();
            this.ProgramDate = Pin.PrograminDate == null ? "" : Pin.PrograminDate.Value.ToShortDateString();

            if (Pin.PPTransactionInvoice.Count() != 0)
            {
                BankTransaction = new List<SelectListItem>();
                foreach (var tin in Pin.PPTransactionInvoice)
                {
                    SelectListItem item = new SelectListItem();
                    item.Value = tin.Bk_BankTransactionId_FK + "";
                    item.Text = string.Format("{0}{1} - {2}  ", Pin.Company.CompanyStartFolio.PrefixBankTran,
                        tin.BankTransaction.Folio.ToString("0000"), tin.BankTransaction.Date_Bank.Value.ToShortDateString());
                    BankTransaction.Add(item);
                }
            }
            if (Pin.PPInvoiceHistorical.Count > 0)
            {
                foreach (var item in Pin.PPInvoiceHistorical)
                {
                    if (item.PP_InvoiceStatusID_FK == 2 && this.User_Aut != "")
                    {
                        this.User_Aut = item.User.FullName;
                    }
                }
            }

            this.Warranty = Pin.Warranty;
            this.WCurrencyId = Pin.Cat_WCurrencyId_FK;
            this.WarrantyERate = Pin.WarrantyERate;
            this.WarrantyPaid = Pin.WarrantyPaid;
            this.ReceptionDateList = new List<SelectListItem>();
            if (!Pin.Complement)
            {
                foreach (var OC in Pin.PPInvoiceOC)
                {
                    foreach (var T in OC.PurchaseOrder.Reception.Where(w => w.Cancel != true))
                    {
                        ReceptionDateList.Add(new SelectListItem
                        {
                            Value = T.Id + "",
                            Text = string.Format("{0}{1} - {2}  ", Pin.Company.CompanyStartFolio.PrefixReception, T.Folio.ToString("00"), T.Created_Date.ToShortDateString())
                        }
                    );
                    }
                }
            }


            if (Pin.PPInvoiceOC.Count > 0)
            {
                this.Id_POProgram = new List<SelectListItem>();
                foreach (var item in Pin.PPInvoiceOC)
                {
                    SelectListItem po = new SelectListItem
                    {
                        Text = string.Format("{0}{1}", item.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, item.PurchaseOrder.Folio),
                        Value = item.PO_PurchaseOrderId_FK.ToString()
                    };
                    this.Id_POProgram.Add(po);
                }
            }

            this.PickId = new List<SelectListItem>();
            if (Pin.PPInvoicePIK.Count != 0)
            {
                foreach (var po in Pin.PPInvoicePIK)
                {
                    SelectListItem item = new SelectListItem
                    {
                        Text = string.Format("{0}{1}", Pin.Company.CompanyStartFolio.PrefixPickingList, po.PickingList.Folio),
                        Value = po.PickingList.Id + ""
                    };
                    PickId.Add(item);
                }
            }
            this.PPInvoiceWAR = new List<int>();
            if (Pin.PPInvoiceWAR.Count != 0)
            {
                this.PPInvoiceWAR = Pin.PPInvoiceWAR.Select(s => s.PO_PurchaseOrderId_FK).ToList();
            }
            this.Cat_ExpenseGroupId = Pin.Cat_ExpenseGroupId_FK;
        }
         
        public CXPVM(PPInvoice Pin, bool ReceptionDate, string PrefixBankTran, Currency USD_exchange, string URL)
        {
            BankTransaction = new List<SelectListItem>();
            PurchaseOrderList = new List<SelectListItem>();
            ReceptionDateList = new List<SelectListItem>();

            this.WayToPay_FK = Pin.SAT_WayToPay;
            this.PaymentMethod_FK = Pin.SAT_PaymentMethod;

            this.BlackList = Pin.Provider.BlackList;
            this.Comment = Pin.Comment;
            this.TypeInvoice = Pin.TypeInvoiceProvider == null ? "" : Pin.TypeInvoiceProvider.Name;
            this.TypeInvoiceId = Pin.Cat_TypeInvoiceId_FK == null ? 0 : Pin.Cat_TypeInvoiceId_FK.Value;
            this.InvoiceId = Pin.Id;
            this.ComplementF = Pin.Complement;
            this.CreditNote = Pin.CreditNote;
            this.Tax = Pin.Tax;
            this.FolioInvoice = Pin.InvoiceFolio;
            this.CompanyId = Pin.Cat_CompanyId_FK;
            this.Company = string.Format("{0} | {1}  ", Pin.Company.Name, Pin.Company.RFC);
            this.ProviderId = Pin.Cat_ProviderId_FK;
            this.Provider = Pin.Provider.Name;
            this.ProviderRFC = Pin.Provider.RFC;
            this.CurrencyId = Pin.Cat_CurrencyId_FK;
            this.Currency = Pin.Currency.Code;
            this.StatusID = Pin.PP_InvoiceStatusID_FK;
            this.StatusName = Pin.PPInvoiceStatus.Name;
            if (Pin.PPInvoiceAdv_THI.Count() > 0 && Pin.Advance== false)
                this.StatusName += " " + Resource.Advance;
            this.Total = Pin.Amount;
            this.Amount = Pin.ToPay;
            this.ExchangeRate = Pin.Rate;
            this.AmountER = Pin.ToPay * Pin.Rate;
            this.Retention = Pin.Retention;
            this.PaymentDays = Pin.PurchaseOrder != null ? Pin.PurchaseOrder.PaymentTerms.Days : Pin.Provider.PaymentTerms.Days;
            this.UnitOfMeasureID = Pin.Cat_UnitOfMeasureID_FK;
            this.TotalProduct = Pin.TotalProduct;
            this.UUID = Pin.UUID;



            this.BranchList = new List<SelectListItem>();
            if (Pin.PPInvoiceBranch.Count != 0)
            {
                this.BranchList = Pin.PPInvoiceBranch.Select(s => new SelectListItem
                {
                    Text = string.Format("{0} | {1} {2}", s.Branch.Code, s.Branch.Name, string.Format("{0:c0}", s.Expense_Amount)),
                    Value = s.Branch.Id + ""
                }).ToList();

            }
            this.FromPortalP = Pin.FromPortalP;
            if (this.FromPortalP)
            {
                this.FromPortalP_URL = URL + Pin.ProviderRFC + "/";
            }
            if (Pin.PurchaseOrder != null)
            {
                this.FolioPO = Pin.PurchaseOrder != null ? Pin.PurchaseOrder.Folio + "" : "";
            }

            if (ReceptionDate)
            {
                this.PaymentDate = Pin.Created_Date;
                this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
            }
            else
            {
                this.PaymentDate = Pin.InvoiceDate.Value;
                this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
            }

            this.PaymentDaysActual = Math.Ceiling((LimitPaymentDate - DateTime.Now).TotalDays);
            this.InvoiceFileName = Pin.PPInvoiceFile.Select(s => new PPInvoiceFileVM { Value = s.Id + "", Text = s.Name, Admin = s.Created_User == 1 ? true : false }).ToList();
            this.ProgramDate = Pin.PrograminDate == null ? "" : Pin.PrograminDate.Value.ToShortDateString();

            if (Pin.PPTransactionInvoice.Count() != 0)
            {
                BankTransaction = new List<SelectListItem>();
                foreach (var tin in Pin.PPTransactionInvoice)
                {
                    SelectListItem item = new SelectListItem();
                    item.Value = tin.Bk_BankTransactionId_FK + "";
                    item.Text = string.Format("{0}{1} - {2}  ", Pin.Company.CompanyStartFolio.PrefixBankTran,
                        tin.BankTransaction.Folio.ToString("0000"), tin.BankTransaction.Date_Bank.Value.ToShortDateString());
                    BankTransaction.Add(item);
                }
            }

            this.R_Total = Pin.Amount;

            //Reprote 

            if (Pin.Provider.Foreign)
            {
                this.R_Subtotal = this.R_Total;
                this.R_IVA = 0;
                this.R_Subtotal_USD = this.R_Subtotal;
            }
            else
            {
                if (Pin.Tax)
                {
                    this.R_Subtotal = Pin.Tax_Amount;
                    this.R_IVA = Pin.IVA;
                }
                else
                {
                    this.R_Subtotal = R_Total / (decimal)1.16;
                    this.R_IVA = R_Subtotal * (decimal).16;
                }
                
                this.R_Subtotal_USD = this.R_Subtotal;
            }

            this.R_Subtotal_MX = this.R_Subtotal * Pin.Rate;
            this.R_Total_MX = this.R_Total * Pin.Rate;
            this.R_IVA_MX = this.R_IVA * Pin.Rate; 
            this.Pediment = Pin.Pedimento;
            if (Pin.PPInvoiceHistorical.Count > 0)
            {
                foreach (var item in Pin.PPInvoiceHistorical)
                {
                    if (item.PP_InvoiceStatusID_FK == 2 && this.User_Aut != "")
                    {
                        this.User_Aut = item.User.FullName;
                    }
                }
            }
             
            this.Advance = Pin.Advance;
            this.Third_Parties = Pin.Third_Parties;
            this.Sol_Paid = Pin.Sol_Paid;

            this.Warranty = Pin.Warranty;
            this.WCurrencyId = Pin.Cat_WCurrencyId_FK;
            this.WarrantyERate = Pin.WarrantyERate;
            this.WarrantyPaid = Pin.WarrantyPaid;
            this.ReceptionDateList = new List<SelectListItem>();
            if (!Pin.Complement)
            {
                foreach (var OC in Pin.PPInvoiceOC)
                {
                    foreach (var T in OC.PurchaseOrder.Reception.Where(w => w.Cancel != true))
                    {
                        ReceptionDateList.Add(new SelectListItem
                        {
                            Value = T.Id + "",
                            Text = string.Format("{0}{1} - {2}  ", Pin.Company.CompanyStartFolio.PrefixReception, T.Folio.ToString("00"), T.Created_Date.ToShortDateString())
                        }
                    );
                    }
                }
            }
            this.Cat_ExpenseGroupId = Pin.Cat_ExpenseGroupId_FK;
        }
         
        public CXPVM(CXCCXPHistory Pin, bool ReceptionDate,string URL)
        {
            BankTransaction = new List<SelectListItem>();
            PurchaseOrderList = new List<SelectListItem>();
            ReceptionDateList = new List<SelectListItem>();
            this.BlackList = Pin.PPInvoice.Provider.BlackList;
            this.InvoiceId = Pin.Id;
            this.ComplementF = Pin.PPInvoice.Complement;
            this.CreditNote = Pin.PPInvoice.CreditNote;
            this.Tax = Pin.PPInvoice.Tax;
            this.FolioInvoice = Pin.PPInvoice.InvoiceFolio;
            this.CompanyId = Pin.PPInvoice.Cat_CompanyId_FK;
            this.Company = string.Format("{0} | {1}  ", Pin.PPInvoice.Company.Name, Pin.PPInvoice.Company.RFC);
            this.ProviderId = Pin.PPInvoice.Cat_ProviderId_FK;
            this.Provider = Pin.PPInvoice.Provider.Name;
            this.ProviderRFC = Pin.PPInvoice.Provider.RFC;
            this.CurrencyId = Pin.PPInvoice.Cat_CurrencyId_FK;
            this.Currency = Pin.Currency.Code;
            this.StatusID = Pin.PPInvoice.PP_InvoiceStatusID_FK;
            this.StatusName = Pin.PPInvoice.PPInvoiceStatus.Name;
            if (Pin.PPInvoice.PPInvoiceAdv_THI.Count() > 0 && Pin.PPInvoice.Advance == false)
                this.StatusName += " " + Resource.Advance;
            this.Total = Pin.PPInvoice.Amount;
            this.Amount = Pin.ToPaid;
            this.ExchangeRate = Pin.ExchangeRate;
            this.AmountER = Pin.ToPaid * Pin.ExchangeRate;
            this.Retention = Pin.PPInvoice.Retention;
            this.PaymentDays = Pin.PPInvoice.PurchaseOrder != null ? Pin.PPInvoice.PurchaseOrder.PaymentTerms.Days : Pin.PPInvoice.Provider.PaymentTerms.Days;
            this.UnitOfMeasureID = Pin.PPInvoice.Cat_UnitOfMeasureID_FK;
            this.TotalProduct = Pin.PPInvoice.TotalProduct;


            this.FromPortalP = Pin.PPInvoice.FromPortalP;
            if (this.FromPortalP)
            {
                this.FromPortalP_URL = URL + Pin.PPInvoice.ProviderRFC + "/";
            }
            if (Pin.PPInvoice.PurchaseOrder != null)
            {
                this.FolioPO = Pin.PPInvoice.PurchaseOrder != null ? Pin.PPInvoice.PurchaseOrder.Folio + "" : "";
            }

            if (ReceptionDate)
            {
                this.PaymentDate = Pin.Created_Date;
                this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
            }
            else
            {
                this.PaymentDate = Pin.PPInvoice.InvoiceDate.Value;
                this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
            }

            this.PaymentDaysActual = Math.Ceiling((LimitPaymentDate - Pin.Created_Date).TotalDays);
            this.InvoiceFileName = Pin.PPInvoice.PPInvoiceFile.Select(s => new PPInvoiceFileVM { Value = s.Id + "", Text = s.Name, Admin = s.Created_User == 1 ? true : false }).ToList();
            this.ProgramDate = Pin.PPInvoice.PrograminDate == null ? "" : Pin.PPInvoice.PrograminDate.Value.ToShortDateString();

            if (Pin.PPInvoice.PPTransactionInvoice.Count() != 0)
            {
                BankTransaction = new List<SelectListItem>();
                foreach (var tin in Pin.PPInvoice.PPTransactionInvoice)
                {
                    SelectListItem item = new SelectListItem();
                    item.Value = tin.Bk_BankTransactionId_FK + "";
                    item.Text = string.Format("{0}{1} - {2}  ", Pin.PPInvoice.Company.CompanyStartFolio.PrefixBankTran,
                        tin.BankTransaction.Folio.ToString("0000"), tin.BankTransaction.Date_Bank.Value.ToShortDateString());
                    BankTransaction.Add(item);
                }
            }

            this.R_Total = Pin.PPInvoice.Amount;

            //Reprote 

            if (Pin.PPInvoice.Provider.Foreign)
            {
                this.R_Subtotal = this.R_Total;
                this.R_IVA = 0;
                this.R_Subtotal_USD = this.R_Subtotal;
            }
            else
            {
                if (Pin.PPInvoice.Tax)
                {
                    this.R_Subtotal = Pin.PPInvoice.Tax_Amount;
                    this.R_IVA = Pin.PPInvoice.IVA;
                }
                else
                {
                    this.R_Subtotal = R_Total / (decimal)1.16;
                    this.R_IVA = R_Subtotal * (decimal).16;
                }

                this.R_Subtotal_USD = this.R_Subtotal;
            }

            this.R_Subtotal_MX = this.R_Subtotal * Pin.ExchangeRate;
            this.R_Total_MX = this.R_Total * Pin.ExchangeRate;
            this.R_IVA_MX = this.R_IVA * Pin.ExchangeRate; 
            this.Pediment = Pin.PPInvoice.Pedimento;

        }
         
        public CXPVM(PurchaseOrder Pin)
        {
            BankTransaction = new List<SelectListItem>();
            this.BlackList = Pin.Provider.BlackList;
            this.InvoiceId = Pin.Id;
            this.ComplementF = false;
            this.CreditNote = false;
            this.Tax =false;
            this.FolioInvoice = string.Format("{0}{1}  ", Pin.Company.CompanyStartFolio.PrefixPurchaseOrder, Pin.Folio);
            this.CompanyId = Pin.Cat_CompanyId_FK;
            this.Company = string.Format("{0} | {1}  ", Pin.Company.Name, Pin.Company.RFC);
            this.ProviderId = Pin.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} | {1}  ", Pin.Provider.Name, Pin.Provider.RFC);
            this.CurrencyId = Pin.Quotation.Cat_CurrencyId_FK;
            this.Currency = Pin.Quotation.Currency.Code;
            this.StatusID = Pin.Sys_PurchaseStatusId_FK;
            this.StatusName = Pin.PurchaseStatus.Name;
            this.Total = Pin.Total;
            this.Amount = Pin.Total;
            this.ExchangeRate = Pin.ExchangeRate;
            this.AmountER = Pin.Total * Pin.ExchangeRate;
            this.UnitOfMeasureID = null;
            this.TotalProduct = 0;
            this.FromPortalP = false;  

            this.Retention =0;
            this.PaymentDays = Pin.PaymentTerms.Days; 
            this.FolioPO = string.Format("{0}{1}  ", Pin.Company.CompanyStartFolio.PrefixPurchaseOrder, Pin.Folio);
            this.purchaseId = Pin.Id;

            if (Pin.PPInvoiceOC.Count > 0)
            {
                this.Id_POProgram = new List<SelectListItem>();
                foreach (var item in Pin.PPInvoiceOC)
                {
                    SelectListItem po = new SelectListItem
                    {
                        Text = string.Format("{0}{1}", item.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, item.PurchaseOrder.Folio),
                        Value = item.PO_PurchaseOrderId_FK.ToString()
                    };
                    this.Id_POProgram.Add(po);
                }
            } 

            if (Pin.Logistic.Count > 0)
            {
                var Log = Pin.Logistic.FirstOrDefault();
                this.PaymentDate = Log.ATA != null ? Log.ATA.Value : Log.ATD != null ? Log.ATD.Value : Pin.ETA_W == true ? Log.ETA.Value : Pin.ETD_W == true ? Log.ETD.Value : Pin.RequiredDate;
                this.ATD = Log.ATD;
                this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);

                this.PaymentDaysActual = Math.Ceiling((LimitPaymentDate - DateTime.Now).TotalDays);
                this.ProgramDate = this.PaymentDate.ToShortDateString();
            }
            else
            {
                this.PaymentDate = Pin.RequiredDate;
                this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);

                this.PaymentDaysActual = Math.Ceiling((LimitPaymentDate - DateTime.Now).TotalDays);
                this.ProgramDate = Pin.RequiredDate.ToShortDateString();
            }
            if (Pin.Sale.Count() != 0)
            {
                this.OVFolio = string.Format("{0}{1}", Pin.Company.CompanyStartFolio.PrefixSale, Pin.Sale.FirstOrDefault().Folio);
                this.OVid = Pin.Sale.FirstOrDefault().Id;
            }
            this.R_Total = Pin.Total;
            this.Pediment = false;  
            this.Advance = false;
            this.Third_Parties = false;
            this.Sol_Paid = false;
        }
         
        public CXPVM(PPInvoice Pin, bool ETA)
        {
            BankTransaction = new List<SelectListItem>();
            PurchaseOrderList = new List<SelectListItem>();
            ReceptionDateList = new List<SelectListItem>();

            this.WayToPay_FK = Pin.SAT_WayToPay;
            this.PaymentMethod_FK = Pin.SAT_PaymentMethod;

            this.BlackList = Pin.Provider.BlackList;
            this.Comment = Pin.Comment;
            this.TypeInvoice = Pin.TypeInvoiceProvider == null ? "" : Pin.TypeInvoiceProvider.Name;
            this.TypeInvoiceId = Pin.Cat_TypeInvoiceId_FK == null ? 0 : Pin.Cat_TypeInvoiceId_FK.Value;
            this.InvoiceId = Pin.Id;
            this.ComplementF = Pin.Complement;
            this.CreditNote = Pin.CreditNote;
            this.Tax = Pin.Tax;
            this.FolioInvoice = Pin.InvoiceFolio;
            this.CompanyId = Pin.Cat_CompanyId_FK;
            this.Company = string.Format("{0} | {1}  ", Pin.Company.Name, Pin.Company.RFC);
            this.ProviderId = Pin.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} | {1}  ", Pin.Provider.Name, Pin.Provider.RFC);
            this.CurrencyId = Pin.Cat_CurrencyId_FK;
            this.Currency = Pin.Currency.Code;
            this.StatusID = Pin.PP_InvoiceStatusID_FK;
            this.StatusName = Pin.PPInvoiceStatus.Name;
            if (Pin.PPInvoiceAdv_THI.Count() > 0 && Pin.Advance == false)
                this.StatusName += " " + Resource.Advance;



            this.BranchList = new List<SelectListItem>();
            if (Pin.PPInvoiceBranch.Count != 0)
            {
                this.BranchList = Pin.PPInvoiceBranch.Select(s => new SelectListItem
                {
                    Text = string.Format("{0} | {1} {2}", s.Branch.Code, s.Branch.Name, string.Format("{0:c0}", s.Expense_Amount)),
                    Value = s.Branch.Id + ""
                }).ToList();

            }
            this.Total = Pin.Amount;
            this.Amount = Pin.ToPay;
            this.ExchangeRate = Pin.Rate;
            this.AmountER = Pin.ToPay * Pin.Rate;
            this.UnitOfMeasureID = Pin.Cat_UnitOfMeasureID_FK;
            this.TotalProduct = Pin.TotalProduct;
            this.FromPortalP = Pin.FromPortalP;
            this.UUID = Pin.UUID;
            if (Pin.PPInvoiceHistorical.Count > 0)
            {
                foreach (var item in Pin.PPInvoiceHistorical)
                {
                    if (item.PP_InvoiceStatusID_FK == 2)
                    {
                        this.Authorization_Comment = item.Comments;
                        this.CommentID = item.Id;
                        break;
                    }
                }
            } 

            this.Retention = Pin.Retention;
            if (!Pin.Complement)
                this.PaymentDays = Pin.PPInvoiceOC.Count != 0 ? Pin.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PaymentTerms.Days : Pin.Provider.PaymentTerms.Days;
            else
                this.PaymentDays = Pin.Provider.PaymentTerms.Days;

            if (!Pin.Complement)
            {
                foreach (var OC in Pin.PPInvoiceOC)
                {
                    PurchaseOrderList.Add(new SelectListItem
                    {
                        Value = OC.PurchaseOrder.Id + "",
                        Text = string.Format("{0}{1}", Pin.Company.CompanyStartFolio.PrefixPurchaseOrder, OC.PurchaseOrder.Folio)
                    }
                );
                }
            }

            if (Pin.PPInvoiceOC.Count > 0)
            {
                this.Id_POProgram = new List<SelectListItem>();
                foreach (var item in Pin.PPInvoiceOC)
                {
                    SelectListItem po = new SelectListItem
                    {
                        Text = string.Format("{0}{1}", item.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, item.PurchaseOrder.Folio),
                        Value = item.PO_PurchaseOrderId_FK.ToString()
                    };
                    this.Id_POProgram.Add(po);
                }
            }
            this.PickId = new List<SelectListItem>();
            if (Pin.PPInvoicePIK.Count != 0)
            {
                foreach (var po in Pin.PPInvoicePIK)
                {
                    SelectListItem item = new SelectListItem
                    {
                        Text = string.Format("{0}{1}", Pin.Company.CompanyStartFolio.PrefixPickingList, po.PickingList.Folio),
                        Value = po.PickingList.Id + ""
                    };
                    PickId.Add(item);
                }
            }
            this.PPInvoiceWAR = new List<int>();
            if (Pin.PPInvoiceWAR.Count != 0)
            {
                this.PPInvoiceWAR = Pin.PPInvoiceWAR.Select(s => s.PO_PurchaseOrderId_FK).ToList();
            }

            if (Pin.PPInvoiceOC.Count() != 0)
            {
                var Po2 = Pin.PPInvoiceOC.FirstOrDefault();
                if (Po2.PurchaseOrder.Logistic.Count() != 0)
                {
                    var Log = Po2.PurchaseOrder.Logistic.FirstOrDefault();
                    this.ATD = Log.ATD; 
                }
            }

            if (Pin.PrograminDate == null)
            {
                if (Pin.PPInvoiceOC.Count() != 0 && Pin.Complement == false && Pin.CreditNote == false && Pin.Tax == false && Pin.Advance == false && Pin.Third_Parties == false)
                {
                    if (ETA)
                    {
                        var Po = Pin.PPInvoiceOC.FirstOrDefault();
                        this.PaymentDate = Po.PurchaseOrder.RequiredDate;
                        if (Po.PurchaseOrder.Logistic.Count() != 0)
                        {
                            var Log = Po.PurchaseOrder.Logistic.FirstOrDefault();
                            this.PaymentDate = Log.ATA != null ? Log.ATA.Value: Log.ATD != null ? Log.ATD.Value: Po.PurchaseOrder.ETA_W==true? Log.ETA.Value:Po.PurchaseOrder.ETD_W==true? Log.ETD.Value:Po.PurchaseOrder.RequiredDate;
                            this.ATD = Log.ATD;
                            this.ProgramDate = this.PaymentDate.ToShortDateString();

                        }
                        this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
                        if (Po.PurchaseOrder.Sale.Count() != 0)
                        {
                            this.OVFolio = string.Format("{0}{1}",Pin.Company.CompanyStartFolio.PrefixSale,Po.PurchaseOrder.Sale.FirstOrDefault().Folio);
                            this.OVid = Po.PurchaseOrder.Sale.FirstOrDefault().Id;
                        }
                    }
                    else
                    {
                        this.PaymentDate = Pin.InvoiceDate.Value;
                        this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
                    }
                }
                else
                {
                    this.PaymentDate = Pin.InvoiceDate.Value;
                    this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
                }
            }
            else
            {
                this.PaymentDate = Pin.InvoiceDate.Value;
                this.LimitPaymentDate = Pin.PrograminDate.Value;
            }

            this.PaymentDaysActual = Math.Ceiling((LimitPaymentDate - DateTime.Now).TotalDays);
            this.InvoiceFileName = Pin.PPInvoiceFile.Select(s => new PPInvoiceFileVM { Value = s.Id + "", Text = s.Name, Admin = s.Created_User == 1 ? true : false }).ToList();
            this.ProgramDate = Pin.PrograminDate == null ? "" : Pin.PrograminDate.Value.ToShortDateString();

            if (Pin.PPTransactionInvoice.Count() != 0)
            {
                BankTransaction = new List<SelectListItem>();
                foreach (var tin in Pin.PPTransactionInvoice)
                {
                    SelectListItem item = new SelectListItem();
                    item.Value = tin.Bk_BankTransactionId_FK + "";
                    item.Text = string.Format("{0}{1} - {2}  ", Pin.Company.CompanyStartFolio.PrefixBankTran,
                        tin.BankTransaction.Folio.ToString("0000"), tin.BankTransaction.Date_Bank.Value.ToShortDateString());
                    BankTransaction.Add(item);
                }
            }

            this.R_Total = Pin.Amount;
            this.Pediment = Pin.Pedimento;

            if (Pin.PPInvoiceHistorical.Count > 0)
            {
                foreach (var item in Pin.PPInvoiceHistorical)
                {
                    if (item.PP_InvoiceStatusID_FK == 2 && this.User_Aut != "")
                    {
                        this.User_Aut = item.User.FullName;
                    }
                }
            }


            this.Advance = Pin.Advance;
            this.Third_Parties = Pin.Third_Parties;
            this.Sol_Paid = Pin.Sol_Paid;

            this.Warranty = Pin.Warranty;
            this.WCurrencyId = Pin.Cat_WCurrencyId_FK;
            this.WarrantyERate = Pin.WarrantyERate;
            this.WarrantyPaid = Pin.WarrantyPaid;

            this.ReceptionDateList = new List<SelectListItem>();
            if (!Pin.Complement)
            {
                foreach (var OC in Pin.PPInvoiceOC)
                {
                    foreach (var T in OC.PurchaseOrder.Reception.Where(w => w.Cancel != true))
                    {
                        ReceptionDateList.Add(new SelectListItem
                        {
                            Value = T.Id + "",
                            Text = string.Format("{0}{1} - {2}  ", Pin.Company.CompanyStartFolio.PrefixReception, T.Folio.ToString("00"), T.Created_Date.ToShortDateString())
                        }
                    );
                    }
                }
            }
        }
         
        public CXPVM(PPInvoice Pin, bool ReceptionDate, string PrefixBankTran, string URL, bool limitinfo)
        {
            BankTransaction = new List<SelectListItem>();
            PurchaseOrderList = new List<SelectListItem>();
            ReceptionDateList = new List<SelectListItem>();



            this.BranchList = new List<SelectListItem>();
            if (Pin.PPInvoiceBranch.Count != 0)
            {
                this.BranchList = Pin.PPInvoiceBranch.Select(s => new SelectListItem
                {
                    Text = string.Format("{0} | {1} {2}", s.Branch.Code, s.Branch.Name, string.Format("{0:c0}", s.Expense_Amount)),
                    Value = s.Branch.Id + ""
                }).ToList();

            }

            this.WayToPay_FK = Pin.SAT_WayToPay;
            this.PaymentMethod_FK = Pin.SAT_PaymentMethod;

            this.Comment = Pin.Comment;

            this.TypeInvoice = Pin.TypeInvoiceProvider == null ? "" : Pin.TypeInvoiceProvider.Name;
            this.TypeInvoiceId = Pin.Cat_TypeInvoiceId_FK == null ? 0 : Pin.Cat_TypeInvoiceId_FK.Value;
            this.BlackList = Pin.Provider.BlackList;
            this.InvoiceId = Pin.Id;
            this.ComplementF = Pin.Complement;
            this.CreditNote = Pin.CreditNote;
            this.Tax = Pin.Tax;
            this.FolioInvoice = Pin.InvoiceFolio;
            this.CompanyId = Pin.Cat_CompanyId_FK;
            this.Company = string.Format("{0} | {1}  ", Pin.Company.Name, Pin.Company.RFC);
            this.ProviderId = Pin.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} | {1}  ", Pin.Provider.Name, Pin.Provider.RFC);
            this.CurrencyId = Pin.Cat_CurrencyId_FK;
            this.Currency = Pin.Currency.Code;
            this.StatusID = Pin.PP_InvoiceStatusID_FK;
            this.StatusName = Pin.PPInvoiceStatus.Name;
            if (Pin.PPInvoiceAdv_THI.Count() > 0 && Pin.Advance==false)
                this.StatusName += " " + Resource.Advance;
            this.Total = Pin.Amount;
            this.Amount = Pin.ToPay;
            this.ExchangeRate = Pin.Rate;
            this.AmountER = Pin.ToPay * Pin.Rate;
            this.UnitOfMeasureID = Pin.Cat_UnitOfMeasureID_FK;
            this.TotalProduct = Pin.TotalProduct;
            this.FromPortalP = Pin.FromPortalP;
            this.UUID = Pin.UUID; 

            if (this.FromPortalP)
            {
                this.FromPortalP_URL = URL + Pin.ProviderRFC + "/";
            }

            this.Retention = Pin.Retention;
            if (!Pin.Complement)
                this.PaymentDays = Pin.PPInvoiceOC.Count != 0 ? Pin.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PaymentTerms.Days : Pin.Provider.PaymentTerms.Days;
            else
                this.PaymentDays = Pin.Provider.PaymentTerms.Days;
             

            if (Pin.PrograminDate == null)
            {
                if (ReceptionDate)
                {
                    this.PaymentDate = Pin.Created_Date;
                    this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
                }
                else
                {
                    this.PaymentDate = Pin.InvoiceDate.Value;
                    this.LimitPaymentDate = PaymentDate.AddDays(this.PaymentDays);
                }
            }
            else
            {
                this.PaymentDate = Pin.InvoiceDate.Value;
                this.LimitPaymentDate = Pin.PrograminDate.Value;
            }

            this.PaymentDaysActual = Math.Ceiling((LimitPaymentDate - DateTime.Now).TotalDays);
            this.InvoiceFileName = Pin.PPInvoiceFile.Select(s => new PPInvoiceFileVM { Value = s.Id + "", Text = s.Name, Admin = s.Created_User == 1 ? true : false }).ToList();
            this.ProgramDate = Pin.PrograminDate == null ? "" : Pin.PrograminDate.Value.ToShortDateString();

            if (Pin.PPTransactionInvoice.Count() != 0)
            {
                BankTransaction = new List<SelectListItem>();
                foreach (var tin in Pin.PPTransactionInvoice)
                {
                    this.PaidTotal += tin.Amount;
                    SelectListItem item = new SelectListItem();
                    item.Value = tin.Bk_BankTransactionId_FK + "";
                    item.Text = string.Format("{0}{1} - {2}  ", Pin.Company.CompanyStartFolio.PrefixBankTran,
                        tin.BankTransaction.Folio.ToString("0000"), tin.BankTransaction.Date_Bank.Value.ToShortDateString());
                    BankTransaction.Add(item);
                }
            }

            this.R_Total = Pin.Amount;
            this.Pediment = Pin.Pedimento;
              
            CreditNoteList = new List<SelectListItem>();
            if (Pin.INV_PPInvoice.Count > 0)
            {
                foreach (var item in Pin.INV_PPInvoice)
                {
                    CreditNoteTotal += item.Amount;
                    CreditNoteList.Add(new SelectListItem
                    {
                        Value = item.CN_PPInvoice.Id + "",
                        Text = string.Format("{0} - {1}  ", item.CN_PPInvoice.InvoiceFolio, string.Format("{0:c4}", item.Amount))
                    });
                }
            }

            this.Advance = Pin.Advance;
            this.Third_Parties = Pin.Third_Parties;
            this.Sol_Paid = Pin.Sol_Paid;

            this.Warranty = Pin.Warranty;
            this.WCurrencyId = Pin.Cat_WCurrencyId_FK;
            this.WarrantyERate = Pin.WarrantyERate;
            this.WarrantyPaid = Pin.WarrantyPaid;

            this.ReceptionDateList = new List<SelectListItem>();


            if (Pin.PPInvoiceOC.Count > 0)
            {
                this.Id_POProgram = new List<SelectListItem>();
                foreach (var item in Pin.PPInvoiceOC)
                {
                    SelectListItem po = new SelectListItem
                    {
                        Text = string.Format("{0}{1}", item.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, item.PurchaseOrder.Folio),
                        Value = item.PO_PurchaseOrderId_FK.ToString()
                    };
                    this.Id_POProgram.Add(po);
                }
            }

            this.PickId = new List<SelectListItem>();
            if (Pin.PPInvoicePIK.Count != 0)
            {
                foreach (var po in Pin.PPInvoicePIK)
                {
                    SelectListItem item = new SelectListItem
                    {
                        Text = string.Format("{0}{1}", Pin.Company.CompanyStartFolio.PrefixPickingList, po.PickingList.Folio),
                        Value = po.PickingList.Id + ""
                    };
                    PickId.Add(item);
                }
            }
            this.PPInvoiceWAR = new List<int>();
            if (Pin.PPInvoiceWAR.Count != 0)
            {
                this.PPInvoiceWAR = Pin.PPInvoiceWAR.Select(s => s.PO_PurchaseOrderId_FK).ToList();
            }
        }
    }

    public class CXPDiotVM
    {
        public CXPDiotVM() { }

        public string RFC { get; set; }
        public string Name { get; set; }
        public decimal SubTotal { get; set; }
        public decimal IVA { get; set; }
        public decimal Total { get; set; }
        public string Pedimento { get; set; }
        public bool Pediment { get; set; }
    }

}