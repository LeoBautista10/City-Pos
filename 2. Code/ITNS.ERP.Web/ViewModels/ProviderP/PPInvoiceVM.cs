using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.ProviderP
{
    public class PPInvoiceVM
    {
        public PPInvoiceVM() { }

        public int ID { get; set; }
        public string Invoice { get; set; }
        public string ProviderName { get; set; }
        public string ClientRFC { get; set; }
        public string ProviderRFC { get; set; }
        public string Comment { get; set; }
        public List<SelectListItem> POId { get; set; }
        public string UUID { get; set; }
        public string Amount { get; set; }
        public string AmountOC { get; set; }
        public string ToPay { get; set; }
        public decimal AmountMXN { get; set; }
        public string TypeCoin { get; set; }
        public string Rate { get; set; }
        public string InvoiceDate { get; set; }
        public string AuthorizedDate { get; set; }
        public string PrograminDate { get; set; }
        public int StatusID { get; set; }
        public int? StatusAdvanceId { get; set; }
        public bool Cancel { get; set; }
        public string Status { get; set; }
        public string StatusAdvanceName { get; set; }
        public int PDF { get; set; }
        public int PDF2 { get; set; }
        public int XML { get; set; }
        public string Extension { get; set; }
        public bool Complement { get; set; }
        public int Complement_int { get; set; }
        public bool CreditNote { get; set; }
        public bool InvoiceCP { get; set; }
        public bool Tax { get; set; }
        public bool FromPortalP { get; set; }
        public string FromPortalP_URL { get; set; }

        public decimal Subtotal { get; set; }
        public string SubAmount { get; set; }
        public string IVA { get; set; }
        public string Retention { get; set; }
        public string Reception { get; set; }

        public string PPinvoiceHistoricalJson { get; set; }
        public List<string> NCFolio { get; set; }
        public List<SelectListItem> PayDate { get; set; }
        public List<SelectListItem> ReceptionDate { get; set; }
        public List<PPInvoiceFileVM> InvoiceFileName { get; set; }
        public List<SelectListItem> PickId { get; set; }
        public List<SelectListItem> POIdPick { get; set; }

        public bool Select { get; set; }

        public int? Cat_UnitOfMeasureID_FK { get; set; }
        public decimal TotalProduct { get; set; }
        public string PP_POSelect { get; set; }
        public string UnitOfMeasureCode { get; set; }
        public string UserUpload { get; set; }
        public decimal PO_Relation { get; set; }
        public decimal PO_Expense { get; set; }
        public bool AutFA { get; set; }
        public bool Flete { get; set; }
        public bool Almacenaje { get; set; }
        public bool Impo { get; set; }
        public bool Policy { get; set; }
        public string User_Aut { get; set; }
        public string Comment_Reject { get; set; }
        public bool Advance { get; set; }
        public bool Third_Parties { get; set; }
        public bool CostIndirect { get; set; }
        public string CreateDate { get; set; }
        public string TypeInvoice { get; set; }
        public int? TypeInvoiceId { get; set; }
        public int IsLogistic { get; set; }
        public bool? Outbound { get; set; }

        public DateTime? STARTWarehouseDate { get; set; }
        public DateTime? ENDWarehouseDate { get; set; }
        public int? WarehouseId_FK { get; set; }
        public string Warehouse { get; set; }
        public List<int> PPInvoiceWAR { get; set; }
        public List<SelectListItem> POIdWar { get; set; }
        public decimal ExpenseWar { get; set; }
        public List<AdvanceVM> Third_PartiesList { get; set; }
        public List<SelectListItem> DevAdvances { get; set; }
        public List<string> PPInvoiceCP { get; set; }
        public bool in_use { get; set; }
        public bool Sol_Paid { get; set; }
        public string TipoDeComprobante { get; set; }
        public string WayToPay { get; set; }
        public string PaymentMethod { get; set; }
        public decimal TotalAdv { get; set; }
        public decimal TotalComthir { get; set; }
        public decimal TotalCom { get; set; }
        public decimal TotalWar { get; set; }
        public decimal TotalWarER { get; set; }
        public string  WarCur { get; set; }
        public decimal ADevolution { get; set; }
        public string PolicyFolio { get; set; }
        public int PolicyId { get; set; }
        public List<SelectListItem> BranchList { get; set; }
        public List<SelectListItem> CenterCostList { get; set; }
        public string JsonCenterCost { get; set; }
        public string ExpenseGroup { get; set; }
        public PPInvoiceVM(PPInvoice IN, string prefixPo, string URL="", bool AutFA=false)
        {
            this.WayToPay = IN.SAT_WayToPay;
            this.PaymentMethod = IN.SAT_PaymentMethod;
            this.STARTWarehouseDate = IN.STARTWarehouseDate;
            this.Comment = IN.Comment;
            this.ENDWarehouseDate = IN.ENDWarehouseDate;
            this.WarehouseId_FK = IN.WarehouseId_FK;
            this.Warehouse = IN.Warehouse == null ? "" : IN.Warehouse.Name;
            this.in_use = false;
            this.Outbound = IN.Outbound;
            this.CreateDate = IN.Created_Date.ToString();
            this.ID = IN.Id;
            this.AutFA = AutFA;
            this.Reception = "";
            this.Policy = true;
            this.InvoiceCP = IN.InvoiceCP;
            this.Advance = IN.Advance;
            this.Third_Parties = IN.Third_Parties;
            this.Sol_Paid = IN.Sol_Paid;
            this.TypeInvoice = IN.TypeInvoiceProvider == null ? "" : IN.TypeInvoiceProvider.Name;
            this.TypeInvoiceId = IN.Cat_TypeInvoiceId_FK ==null?0:IN.Cat_TypeInvoiceId_FK;
            this.IsLogistic = 0;
            this.TipoDeComprobante = IN.TipoDeComprobante;
            this.CostIndirect = IN.CostIndirect;
            if (IN.Provider.ProviderGroup.Any(s => s.Group.Name == "FLETES"))
                this.IsLogistic = 1;

            if (AutFA == true)
            {
                if (IN.Provider.ProviderGroup.Any(s => s.Group.Name == "ALMACENAJE"))
                    this.Almacenaje = true;
                if (IN.Provider.ProviderGroup.Any(s => s.Group.Name == "FLETES"))
                    this.Flete = true;
                if (IN.Provider.ProviderGroup.Any(s => s.Group.Name == "IMPORTACION"))
                    this.Impo = true; 
            }
            this.Invoice = IN.InvoiceFolio;
            this.ProviderName = IN.Provider.Name;
            if(this.Third_Parties)
                this.ProviderName = string.Format("AA: {0} | \n{1}", IN.Provider.Name, IN.ProviderName) ;

            this.ClientRFC = IN.ClientRFC;
            this.ProviderRFC = IN.ProviderRFC;
            this.UUID = IN.UUID;
            this.Amount = IN.Amount.ToString("$#.00");
            this.FromPortalP = IN.FromPortalP;
            if (this.FromPortalP)
            {
                if (IN.Third_Parties)
                    this.FromPortalP_URL = URL + IN.Provider.RFC + "/";
                else
                    this.FromPortalP_URL = URL + IN.ProviderRFC + "/";
                this.UserUpload = IN.Provider.Name;
            }
            else
            {
                this.UserUpload = IN.UserCreate.FullName;
            }

            this.Subtotal = Math.Round((IN.Amount + IN.PPTaxs.Where(w => w.Retention).Sum(s => s.Total) - IN.PPTaxs.Where(w => w.IVA).Sum(s => s.Total) - IN.IVA) * IN.Rate, 2);
            this.SubAmount = Subtotal.ToString("$#.00");
            this.IVA = (IN.PPTaxs.Where(w => w.IVA).Sum(s => s.Total) + IN.IVA).ToString("$#.00");
            this.Retention = (IN.PPTaxs.Where(w => w.Retention).Sum(s => s.Total)).ToString("$#.00");

            //if (!IN.Provider.Foreign)
            //{
            //    this.SubAmount = (IN.Amount / (decimal)1.16).ToString("$#.00");
            //    this.IVA = (IN.Amount - (IN.Amount / (decimal)1.16)).ToString("$#.00");
            //}
            //else
            //{
            //    this.SubAmount = IN.Amount.ToString("$#.00");
            //    this.IVA = "$0.00";
            //}

            this.Cat_UnitOfMeasureID_FK = IN.Cat_UnitOfMeasureID_FK;
            this.UnitOfMeasureCode = IN.UnitOfMeasure != null ? IN.UnitOfMeasure.Code : "";
            this.TotalProduct = IN.TotalProduct;
            this.PP_POSelect = IN.PP_POSelect;

            this.TypeCoin = IN.TypeCoin;
            if (IN.InvoiceDate != null)
                this.InvoiceDate = IN.InvoiceDate.Value.ToString();
            if (IN.AuthorizedDate != null)
                this.AuthorizedDate = IN.AuthorizedDate.Value.ToString();
            this.StatusID = IN.PP_InvoiceStatusID_FK;
            this.Status = IN.PPInvoiceStatus.Name;

            if (IN.PPInvoiceAdv_THI.Count() > 0 && IN.Advance == false)
                this.Status += " " + Resource.Advance;

            this.POId = new List<SelectListItem>();
            decimal totalOC = 0;
            this.PO_Relation = 0;
            this.PO_Expense = 0;
            if (IN.PPInvoiceOC.Count != 0)
            {
                decimal ExchangeRatePO = 0;
                foreach (var po in IN.PPInvoiceOC)
                {
                    SelectListItem item = new SelectListItem
                    {
                        Text = string.Format("{0}{1}", prefixPo, po.PurchaseOrder.Folio),
                        Value = po.PurchaseOrder.Id + ""
                    };
                    totalOC += po.PurchaseOrder.Total; 
                    ExchangeRatePO = po.PurchaseOrder.ExchangeRate;
                    this.POId.Add(item);
                    this.PO_Relation = po.Amount;
                    this.PO_Expense = po.Expense_Amount;
                }
            }

            this.PickId = new List<SelectListItem>();
            this.POIdPick = new List<SelectListItem>();
            if (IN.PPInvoicePIK.Count != 0)
            { 
                foreach (var po in IN.PPInvoicePIK)
                {
                    SelectListItem item = new SelectListItem
                    {
                        Text = string.Format("{0}{1}", IN.Company.CompanyStartFolio.PrefixPickingList, po.PickingList.Folio),
                        Value = po.PickingList.Id + ""
                    };
                    PickId.Add(item);

                    foreach (var pii in po.PickingList.PickingListItem)
                    {
                        if (pii.PickingListItemLot.Count != 0)
                        {
                            var lotP = Helpers.Utilities.GetLotItemParent(pii.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
                            if (lotP.ReceptionItem.Count() != 0)
                            {
                                
                                SelectListItem itempo = new SelectListItem
                                {
                                    Text = string.Format("{0}{1}", IN.Company.CompanyStartFolio.PrefixPurchaseOrder, lotP.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio),
                                    Value = lotP.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Id + ""
                                };
                                if (lotP.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Sys_PurchaseStatusId_FK != 26)
                                {
                                    POIdPick.Add(itempo);
                                }
                            }
                        }
                    }
                }
            }

            this.Rate = IN.Rate.ToString("$#.0000");
            this.ToPay = IN.ToPay.ToString("$#.00");
            this.AmountMXN = (IN.Rate == 0 ? 1 : IN.Rate) * IN.Amount;
            this.AmountOC = totalOC.ToString("$#.00");

            if (IN.PrograminDate != null)
                this.PrograminDate = IN.PrograminDate.Value.ToShortDateString();

            InvoiceFileName = IN.PPInvoiceFile.Select(s => new PPInvoiceFileVM { Value = s.Id + "", Text = s.Name, Admin = s.Created_User==1?true:false }).ToList();


            List<PPInvoiceHistoricalVM> ItemPIH = new List<PPInvoiceHistoricalVM>();
            if (IN.PPInvoiceHistorical != null)
                foreach (var item in IN.PPInvoiceHistorical)
                    ItemPIH.Add(new PPInvoiceHistoricalVM(item));

            this.PPinvoiceHistoricalJson = JsonConvert.SerializeObject(ItemPIH);
            this.Complement = IN.Complement;
            this.Complement_int = IN.Complement == true ? 1 : 0;
            this.CreditNote = IN.CreditNote;
            NCFolio = new List<string>();
            foreach (var nc in IN.INV_PPInvoice)
            {
                NCFolio.Add(string.Format("NC{0}-{1}", nc.CN_PPInvoice.InvoiceFolio, nc.Amount.ToString("$#.00")));
            }
            this.Tax = IN.Tax;

            Cancel = false;
            if (IN.PP_InvoiceStatusID_FK == 1 || IN.PP_InvoiceStatusID_FK == 2 || IN.PP_InvoiceStatusID_FK == 4 || IN.PP_InvoiceStatusID_FK == 13 || IN.PP_InvoiceStatusID_FK == 11 || IN.PP_InvoiceStatusID_FK == 12)
            { 
                if (IN.CN_PPInvoice.Count == 0 && IN.INV_PPInvoice.Count == 0)
                {
                    if (IN.Complements.Count == 0)
                    {
                        Cancel = true;
                    }
                }
            }
            PayDate = new List<SelectListItem>();
            string PRef = IN.Company.CompanyStartFolio.PrefixBankTran;
            foreach (var T in IN.PPTransactionInvoice)
            {
                PayDate.Add(new SelectListItem
                {
                    Value = T.BankTransaction.Id+"",
                    Text= string.Format("{0}{1} - {2}  ", PRef, T.BankTransaction.Folio.ToString("00"), T.BankTransaction.Date_Bank.Value.ToShortDateString())  
                }
                ); ;
            }
            this.ReceptionDate = new List<SelectListItem>();
            if (!IN.Complement)
            {
                foreach (var OC in IN.PPInvoiceOC)
                {
                    foreach (var T in OC.PurchaseOrder.Reception.Where(w=> w.Cancel!=true))
                    {
                        ReceptionDate.Add(new SelectListItem
                        {
                            Value = T.Id + "",
                            Text = string.Format("{0}{1} - {2}  ", IN.Company.CompanyStartFolio.PrefixReception, T.Folio.ToString("00"), T.Created_Date.ToShortDateString())
                        }
                    );
                    }
                }
            }
            if (IN.PPInvoiceHistorical.Count > 0)
            {
                foreach (var item in IN.PPInvoiceHistorical)
                {
                    if (item.Comments != null)
                    {
                        if (item.PP_InvoiceStatusID_FK == 2 && this.User_Aut != "" && !item.Comments.Contains(Resource.PO_assigned))
                        {
                            this.User_Aut = item.User.FullName;
                        }
                        if (item.PP_InvoiceStatusID_FK == 13 && this.Comment_Reject != "")
                        {
                            this.Comment_Reject = item.Comments;
                        }
                    }
                }
            }

            this.PPInvoiceWAR = new List<int>();
            this.ExpenseWar = 0;
            this.POIdWar = new List<SelectListItem>();
            if (IN.PPInvoiceWAR.Count != 0)
            {
                this.PPInvoiceWAR = IN.PPInvoiceWAR.Select(s => s.PO_PurchaseOrderId_FK).ToList();
                this.POIdWar = IN.PPInvoiceWAR.Where(w=> w.PurchaseOrder.Sys_PurchaseStatusId_FK!=26).Select(s => new SelectListItem
                {
                    Text = string.Format("{0}{1}", prefixPo, s.PurchaseOrder.Folio),
                    Value = s.PurchaseOrder.Id + ""
                }).ToList(); 

                this.ExpenseWar = IN.PPInvoiceWAR.FirstOrDefault().Expense_Amount;
            }

            this.BranchList = new List<SelectListItem>();
            if (IN.PPInvoiceBranch.Count != 0)
            { 
                this.BranchList = IN.PPInvoiceBranch.Select(s => new SelectListItem
                {
                    Text = string.Format("{0} | {1} {2}", s.Branch.Code, s.Branch.Name, string.Format("{0:c02}",s.Expense_Amount)),
                    Value = s.Branch.Id + ""
                }).ToList();
                 
            }
          

            if (IN.Advance)
            {
                this.Third_PartiesList = new List<AdvanceVM>();
                if (IN.PPInvoiceOC.Count != 0)
                {  
                    foreach (var TP in IN.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Third_Parties == true
                                && w.PPInvoice.NoAdvance==false
                                && w.PPInvoice.Cat_ProviderId_FK == IN.Cat_ProviderId_FK
                                && w.PPInvoice.PP_InvoiceStatusID_FK != 9
                                && w.PPInvoice.Cat_TypeInvoiceId_FK != 26
                                && w.PPInvoice.CreditNote == false
                                ).Select(s => s.PPInvoice))
                    {
                        var Third_Parties = new AdvanceVM(TP, URL);
                        if (!Third_Parties.CustomsBroker)
                            Third_Parties.Total = 0;

                        this.Third_PartiesList.Add(Third_Parties);
                    }

                    foreach (var TP in IN.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Pedimento == true
                    && w.PPInvoice.NoAdvance == false
                    && w.PPInvoice.Cat_ProviderId_FK == IN.Cat_ProviderId_FK
                    && w.PPInvoice.PP_InvoiceStatusID_FK != 9
                    && w.PPInvoice.Third_Parties == false
                    && w.PPInvoice.Cat_TypeInvoiceId_FK != 26
                    && w.PPInvoice.CreditNote == false
                     ).Select(s => s.PPInvoice))
                    {
                        var Third_Parties = new AdvanceVM(TP, URL);
                        if (!Third_Parties.CustomsBroker)
                            Third_Parties.Total = 0;

                        this.Third_PartiesList.Add(Third_Parties);
                    }

                    foreach (var TP in IN.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Pedimento == false
                     && w.PPInvoice.NoAdvance == false
                     && w.PPInvoice.Cat_ProviderId_FK == IN.Cat_ProviderId_FK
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
                        this.Third_PartiesList.Add(Third_Parties);
                    }

                    this.TotalComthir = this.Third_PartiesList.Sum(s => s.Totaladv- s.Balance);
                }


                DevAdvances = new List<SelectListItem>(); 
                foreach (var T in IN.PPTransactionDevolution)
                {
                    DevAdvances.Add(new SelectListItem
                    {
                        Value = T.BankTransaction.Id + "",
                        Text = string.Format("{0}-{1}{2} - {3}  ", T.Advance==true?"A":"G",PRef, T.BankTransaction.Folio.ToString("00"), T.BankTransaction.Date_Bank.Value.ToShortDateString())
                    }
                    ); 
                }

                this.TotalAdv = IN.Amount;

                this.TotalCom  = IN.PPInvoiceAdv_ADV.Sum(s => s.Amount*s.ExchangeRate);
                if (IN.PPInvoiceOC.Any(w => w.PurchaseOrder.PPInvoiceOC.Any(a => a.PPInvoice.Cat_TypeInvoiceId_FK == 30)))
                {
                    var po = IN.PPInvoiceOC.SelectMany(w => w.PurchaseOrder.PPInvoiceOC).ToList();
                    PPInvoice PPWarranty = po.Where(w => w.PPInvoice.Cat_TypeInvoiceId_FK == 30).FirstOrDefault().PPInvoice;

                    if (PPWarranty.PP_InvoiceStatusID_FK == 5)
                    {
                        this.TotalWar = PPWarranty.Amount;
                        this.TotalWarER = PPWarranty.Rate;
                        this.WarCur = PPWarranty.Currency.Code;
                    }
                    if (IN.PPTransactionDevolution.Any(a => a.Advance == false))
                    {
                        this.TotalWar = 0;
                        this.TotalWarER = 0;
                    }
                }
                else
                {
                    if (IN.WarrantyPaid == 0)
                    {
                        this.TotalWar = (IN.Warranty == 0 || IN.Warranty == null) ? 0 : IN.Warranty.Value;
                        this.TotalWarER = IN.WarrantyERate == 0 || IN.WarrantyERate == null ? 0 : IN.WarrantyERate.Value;
                        this.WarCur = IN.WCurrency == null ? "" : IN.WCurrency.Code;
                        
                    }
                    if (IN.PPTransactionDevolution.Any(a => a.Advance == false))
                    {
                        this.TotalWar = 0;
                        this.TotalWarER = 0;
                    }
                }    
                this.PolicyFolio = "";
                var pol = IN.Company.SyncPOL.Where(w => w.Concept.Contains(IN.InvoiceFolio) && w.Sys_PolicyProcessTypeId_FK == 251).FirstOrDefault();
                if (pol != null)
                {
                    this.PolicyFolio = pol.Folio + " - " + pol.Created_Date.ToShortDateString();
                    this.PolicyId = pol.Id;
                }
                foreach (var DV in IN.PPTransactionDevolution.Where(a => a.Advance == true))
                {
                    this.ADevolution += DV.BankTransaction.Deposit;
                }
            }

            if (IN.InvoiceCP)
            {
                this.PPInvoiceCP = new List<string>();
                foreach (var CP in IN.CP_PPInvoice.Where(w=> w.PPInvoice.PP_InvoiceStatusID_FK!=9))
                {
                    this.PPInvoiceCP.Add(CP.PPInvoice.InvoiceFolio);
                }
            }

            if (IN.Provider.Indirect && IN.Company.PolicyClass==1)
            { 
                this.Policy = IN.Company.SyncPOL.Any(s => s.ReferenceId == IN.Id 
                && (s.Sys_PolicyProcessTypeId_FK == 220
                || s.Sys_PolicyProcessTypeId_FK == 221
                || s.Sys_PolicyProcessTypeId_FK == 222
                || s.Sys_PolicyProcessTypeId_FK == 224
                || s.Sys_PolicyProcessTypeId_FK == 223));
            }

            this.StatusAdvanceId = IN.PP_AdvanceStatusID_FK;
            this.StatusAdvanceName = IN.PP_AdvanceStatusID_FK == null ? "" : IN.PPAdvanceStatus.Name;
            this.ExpenseGroup = IN.OperatingExpenseGroup==null?"": string.Format("{0} | {1}", IN.OperatingExpenseGroup?.Code, IN.OperatingExpenseGroup?.Name);
        }

        public PPInvoiceVM(PPInvoice IN, string prefixPo, string prefixRE, string URL = "")
        {
            this.WayToPay = IN.SAT_WayToPay;
            this.PaymentMethod = IN.SAT_PaymentMethod;
            this.STARTWarehouseDate = IN.STARTWarehouseDate;
            this.ENDWarehouseDate = IN.ENDWarehouseDate;
            this.WarehouseId_FK = IN.WarehouseId_FK;
            this.Warehouse = IN.Warehouse == null ? "" : IN.Warehouse.Name;
            this.CreateDate = IN.Created_Date.ToString();
            this.ID = IN.Id;
            this.Invoice = IN.InvoiceFolio;
            this.ProviderName = IN.ProviderName;
            this.ClientRFC = IN.ClientRFC;
            this.ProviderRFC = IN.ProviderRFC;
            this.InvoiceCP = IN.InvoiceCP;
            this.UUID = IN.UUID;
            this.Amount = IN.Amount.ToString("$#.00");
            this.AmountMXN = (IN.Rate == 0 ? 1 : IN.Rate) * IN.Amount;
            this.FromPortalP = IN.FromPortalP;
            this.Policy = true;
            this.TypeInvoice = IN.TypeInvoiceProvider == null ? "" : IN.TypeInvoiceProvider.Name;
            this.TypeInvoiceId = IN.Cat_TypeInvoiceId_FK == null ? 0 : IN.Cat_TypeInvoiceId_FK;
            this.IsLogistic = 0;
            this.CostIndirect = IN.CostIndirect;
            this.TipoDeComprobante = IN.TipoDeComprobante;
            if (IN.Provider.ProviderGroup.Any(s => s.Group.Name == "FLETES"))
                this.IsLogistic = 1;
            if (this.FromPortalP)
            {
                if (IN.Third_Parties)
                    this.FromPortalP_URL = URL + IN.Provider.RFC + "/";
                else
                    this.FromPortalP_URL = URL + IN.ProviderRFC + "/";
            }
            this.Subtotal = Math.Round((IN.Amount + IN.PPTaxs.Where(w => w.Retention).Sum(s => s.Total) - IN.PPTaxs.Where(w => w.IVA).Sum(s => s.Total) - IN.IVA) * IN.Rate, 2);
            this.SubAmount = Subtotal.ToString("$#.00");
            this.IVA = (IN.PPTaxs.Where(w => w.IVA).Sum(s => s.Total) + IN.IVA).ToString("$#.00");
            this.Retention = (IN.PPTaxs.Where(w => w.Retention).Sum(s => s.Total)).ToString("$#.00");
            //if (!IN.Provider.Foreign)
            //{
            //    this.SubAmount = (IN.Amount / (decimal)1.16).ToString("$#.00");
            //    this.IVA = (IN.Amount - (IN.Amount / (decimal)1.16)).ToString("$#.00");
            //}
            //else
            //{
            //    this.SubAmount = IN.Amount.ToString("$#.00");
            //    this.IVA = "$0.00";
            //}

            this.Cat_UnitOfMeasureID_FK = IN.Cat_UnitOfMeasureID_FK;
            this.UnitOfMeasureCode = IN.UnitOfMeasure != null ? IN.UnitOfMeasure.Code : "";
            this.TotalProduct = IN.TotalProduct;
            this.PP_POSelect = IN.PP_POSelect;

            this.Rate = IN.Rate.ToString("$#.0000");
            this.TypeCoin = IN.TypeCoin;
            if (IN.InvoiceDate != null)
                this.InvoiceDate = IN.InvoiceDate.Value.ToString();
            if (IN.AuthorizedDate != null)
                this.AuthorizedDate = IN.AuthorizedDate.Value.ToString();
            this.StatusID = IN.PP_InvoiceStatusID_FK;
            this.Status = IN.PPInvoiceStatus.Name;
            if (IN.PPInvoiceAdv_THI.Count() > 0 && IN.Advance == false)
                this.Status += " " + Resource.Advance;

            this.POId = new List<SelectListItem>();
            decimal totalOC = 0;
            if (IN.PPInvoiceOC.Count != 0)
            {
                foreach (var po in IN.PPInvoiceOC)
                {
                    SelectListItem item = new SelectListItem
                    {
                        Text = string.Format("{0}{1}", prefixPo, po.PurchaseOrder.Folio),
                        Value = po.PurchaseOrder.Id + ""
                    };
                    if (po.PurchaseOrder.Sys_PurchaseStatusId_FK != 16)
                    {
                        totalOC += po.PurchaseOrder.Total;
                        this.POId.Add(item);
                    }
                }
            }
            this.AmountOC = totalOC.ToString("$#.00");
            this.PickId = new List<SelectListItem>();
            this.POIdPick = new List<SelectListItem>();
            if (IN.PPInvoicePIK.Count != 0)
            {
                foreach (var po in IN.PPInvoicePIK)
                {
                    SelectListItem item = new SelectListItem
                    {
                        Text = string.Format("{0}{1}", IN.Company.CompanyStartFolio.PrefixPickingList, po.PickingList.Folio),
                        Value = po.PickingList.Id + ""
                    };
                    PickId.Add(item);

                    SelectListItem itempo = new SelectListItem
                    {
                        Text = string.Format("{0}{1}", IN.Company.CompanyStartFolio.PrefixPurchaseOrder, po.PickingList.Sale.PurchaseOrder_Ref.Folio),
                        Value = po.PickingList.Sale.PurchaseOrder_Ref.Id + ""
                    };
                    POIdPick.Add(itempo);
                }
            }


            this.BranchList = new List<SelectListItem>();
            if (IN.PPInvoiceBranch.Count != 0)
            {
                this.BranchList = IN.PPInvoiceBranch.Select(s => new SelectListItem
                {
                    Text = string.Format("{0} | {1} {2}", s.Branch.Code, s.Branch.Name, string.Format("{0:c0}", s.Expense_Amount)),
                    Value = s.Branch.Id + ""
                }).ToList();

            }

            if (IN.PrograminDate != null)
                this.PrograminDate = IN.PrograminDate.Value.ToShortDateString();

            InvoiceFileName = IN.PPInvoiceFile.Select(s => new PPInvoiceFileVM { Value = s.Id + "", Text = s.Name, Admin = s.Created_User == 1 ? true : false }).ToList();


            List<PPInvoiceHistoricalVM> ItemPIH = new List<PPInvoiceHistoricalVM>();
            if (IN.PPInvoiceHistorical != null)
                foreach (var item in IN.PPInvoiceHistorical)
                    ItemPIH.Add(new PPInvoiceHistoricalVM(item));

            this.PPinvoiceHistoricalJson = JsonConvert.SerializeObject(ItemPIH);
            this.Complement = IN.Complement;
            this.Complement_int = IN.Complement == true ? 1 : 0;

            foreach (var r in IN.Complements)
            {
                Reception= Reception + string.Format("{0}{1}", prefixRE, r.Reception.Folio)+" | ";
            }
            this.Tax = IN.Tax;

            Cancel = false;
            if (IN.PP_InvoiceStatusID_FK == 1 || IN.PP_InvoiceStatusID_FK == 2 || IN.PP_InvoiceStatusID_FK == 4 || IN.PP_InvoiceStatusID_FK == 13 || IN.PP_InvoiceStatusID_FK == 11 || IN.PP_InvoiceStatusID_FK == 12)
            {
                if (IN.CN_PPInvoice.Count == 0 && IN.INV_PPInvoice.Count == 0)
                {
                    if (IN.Complements.Count == 0)
                    {
                        Cancel = true;
                    }
                }
            }

            this.PPInvoiceWAR = new List<int>();
            this.ExpenseWar = 0;
            if (IN.PPInvoiceWAR.Count != 0)
            {
                this.PPInvoiceWAR = IN.PPInvoiceWAR.Select(s => s.PO_PurchaseOrderId_FK).ToList();
                this.ExpenseWar = IN.PPInvoiceWAR.FirstOrDefault().Expense_Amount;
            }
            this.ExpenseGroup = IN.OperatingExpenseGroup == null ? "" : string.Format("{0} | {1}", IN.OperatingExpenseGroup?.Code, IN.OperatingExpenseGroup?.Name);
        }

        public PPInvoiceVM(PPInvoice IN,  string URL = "" )
        {      
            this.CreateDate = IN.Created_Date.ToString();
            this.ID = IN.Id;  
            this.Policy = true;
            this.InvoiceCP = IN.InvoiceCP;
            this.Advance = IN.Advance;
            this.Third_Parties = IN.Third_Parties;
            this.Sol_Paid = IN.Sol_Paid;
            this.TypeInvoice = IN.TypeInvoiceProvider == null ? "" : IN.TypeInvoiceProvider.Name;
            this.TypeInvoiceId = IN.Cat_TypeInvoiceId_FK == null ? 0 : IN.Cat_TypeInvoiceId_FK;
            this.IsLogistic = 0;
            this.TipoDeComprobante = IN.TipoDeComprobante;


            this.CostIndirect = IN.CostIndirect;
            this.Invoice = IN.InvoiceFolio;
            this.ProviderName = IN.Provider.Name;
            if (this.Third_Parties)
                this.ProviderName = string.Format("AA: {0} | \n{1}", IN.Provider.Name, IN.ProviderName);

            this.ClientRFC = IN.ClientRFC;
            this.ProviderRFC = IN.ProviderRFC;
            this.UUID = IN.UUID;
            this.Amount = IN.Amount.ToString("$#.00");
            this.FromPortalP = IN.FromPortalP;
            if (this.FromPortalP)
            {
                if (IN.Third_Parties)
                    this.FromPortalP_URL = URL + IN.Provider.RFC + "/";
                else
                    this.FromPortalP_URL = URL + IN.ProviderRFC + "/";
                this.UserUpload = IN.Provider.Name;
            }
            else
            {
                this.UserUpload = IN.UserCreate.FullName;
            }
            this.Subtotal = Math.Round((IN.Amount + IN.PPTaxs.Where(w => w.Retention).Sum(s => s.Total) - IN.PPTaxs.Where(w => w.IVA).Sum(s => s.Total) - IN.IVA) * IN.Rate, 2);
            this.SubAmount = Subtotal.ToString("$#.00");
            this.IVA = (IN.PPTaxs.Where(w => w.IVA).Sum(s => s.Total) + IN.IVA).ToString("$#.00");
            this.Retention = (IN.PPTaxs.Where(w => w.Retention).Sum(s => s.Total)).ToString("$#.00");
             
            this.Cat_UnitOfMeasureID_FK = IN.Cat_UnitOfMeasureID_FK;
            this.UnitOfMeasureCode = IN.UnitOfMeasure != null ? IN.UnitOfMeasure.Code : "";
            this.TotalProduct = IN.TotalProduct;
            this.PP_POSelect = IN.PP_POSelect;

            this.TypeCoin = IN.TypeCoin;
            if (IN.InvoiceDate != null)
                this.InvoiceDate = IN.InvoiceDate.Value.ToString();
            if (IN.AuthorizedDate != null)
                this.AuthorizedDate = IN.AuthorizedDate.Value.ToString();
            this.StatusID = IN.PP_InvoiceStatusID_FK;
            this.Status = IN.PPInvoiceStatus.Name;

            if (IN.PPInvoiceAdv_THI.Count() > 0 && IN.Advance == false)
                this.Status += " " + Resource.Advance;

            this.POId = new List<SelectListItem>();
            decimal totalOC = 0;
            this.PO_Relation = 0;
            this.PO_Expense = 0; 

            this.Rate = IN.Rate.ToString("$#.0000");
            this.ToPay = IN.ToPay.ToString("$#.00");
            this.AmountMXN = (IN.Rate == 0 ? 1 : IN.Rate) * IN.Amount;
            this.AmountOC = totalOC.ToString("$#.00");

            if (IN.PrograminDate != null)
                this.PrograminDate = IN.PrograminDate.Value.ToShortDateString();

            InvoiceFileName = IN.PPInvoiceFile.Select(s => new PPInvoiceFileVM { Value = s.Id + "", Text = s.Name, Admin = s.Created_User == 1 ? true : false }).ToList();


            List<PPInvoiceHistoricalVM> ItemPIH = new List<PPInvoiceHistoricalVM>();
            if (IN.PPInvoiceHistorical != null)
                foreach (var item in IN.PPInvoiceHistorical)
                    ItemPIH.Add(new PPInvoiceHistoricalVM(item));

            this.PPinvoiceHistoricalJson = JsonConvert.SerializeObject(ItemPIH);
            this.Complement = IN.Complement;
            this.Complement_int = IN.Complement == true ? 1 : 0;
            this.CreditNote = IN.CreditNote;
            NCFolio = new List<string>();
          
            this.Tax = IN.Tax;

            Cancel = false;
            if (IN.PP_InvoiceStatusID_FK == 1 || IN.PP_InvoiceStatusID_FK == 2 || IN.PP_InvoiceStatusID_FK == 4 || IN.PP_InvoiceStatusID_FK == 13 || IN.PP_InvoiceStatusID_FK == 11 || IN.PP_InvoiceStatusID_FK == 12)
            {
                if (IN.CN_PPInvoice.Count == 0 && IN.INV_PPInvoice.Count == 0)
                {
                    if (IN.Complements.Count == 0)
                    {
                        Cancel = true;
                    }
                }
            }
            PayDate = new List<SelectListItem>();
            string PRef = IN.Company.CompanyStartFolio.PrefixBankTran;
            foreach (var T in IN.PPTransactionInvoice)
            {
                PayDate.Add(new SelectListItem
                {
                    Value = T.BankTransaction.Id + "",
                    Text = string.Format("{0}{1} - {2}  ", PRef, T.BankTransaction.Folio.ToString("00"), T.BankTransaction.Date_Bank.Value.ToShortDateString())
                }
                ); ;
            }
         
            if (IN.PPInvoiceHistorical.Count > 0)
            {
                foreach (var item in IN.PPInvoiceHistorical)
                {
                    if (item.Comments != null)
                    {
                        if (item.PP_InvoiceStatusID_FK == 2 && this.User_Aut != "" && !item.Comments.Contains(Resource.PO_assigned))
                        {
                            this.User_Aut = item.User.FullName;
                        }
                        if (item.PP_InvoiceStatusID_FK == 13 && this.Comment_Reject != "")
                        {
                            this.Comment_Reject = item.Comments;
                        }
                    }
                }
            }

            this.PPInvoiceWAR = new List<int>();
            this.ExpenseWar = 0;
            this.POIdWar = new List<SelectListItem>();
         
            if (IN.Provider.Indirect && IN.Company.PolicyClass == 1)
            {
                this.Policy = IN.Company.SyncPOL.Any(s => s.ReferenceId == IN.Id
                && (s.Sys_PolicyProcessTypeId_FK == 220
                || s.Sys_PolicyProcessTypeId_FK == 221
                || s.Sys_PolicyProcessTypeId_FK == 222
                || s.Sys_PolicyProcessTypeId_FK == 224
                || s.Sys_PolicyProcessTypeId_FK == 223));
            }

            this.StatusAdvanceId = IN.PP_AdvanceStatusID_FK;
            this.StatusAdvanceName = IN.PP_AdvanceStatusID_FK == null ? "" : IN.PPAdvanceStatus.Name;

            CenterCostList = new List<SelectListItem>();
            if (IN.Kpi_CenterCostExp.Count != 0)
            {
                this.CenterCostList = IN.Kpi_CenterCostExp.Select(s => new SelectListItem
                {
                    Text = string.Format("{0} | {1} ", s.CenterCost, string.Format("{0:c02}", s.Total)),
                    Value =  ""
                }).ToList();

            }
            this.ExpenseGroup = IN.OperatingExpenseGroup == null ? "" : string.Format("{0} | {1}", IN.OperatingExpenseGroup?.Code, IN.OperatingExpenseGroup?.Name);
        }
    }

    public class PPInvoiceFileVM 
    {
        public PPInvoiceFileVM() { } 
        public string Text { get; set; } 
        public string Value { get; set; }
        public bool Admin { get; set; }

    }
}