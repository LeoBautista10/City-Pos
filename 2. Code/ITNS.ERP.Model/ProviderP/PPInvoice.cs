using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{ 
    public class PPInvoice : CommonTableTrackingWithId
    {
        public PPInvoice()
        {
            this.PPInvoiceHistorical = new HashSet<PPInvoiceHistorical>();
            this.PPInvoiceFile = new HashSet<PPInvoiceFile>();
            this.Complements = new HashSet<Complement>();
            this.PPTransactionInvoice = new HashSet<PPTransactionInvoice>();
            this.INV_PPInvoice = new HashSet<PPInvoiceCN>();
            this.CN_PPInvoice = new HashSet<PPInvoiceCN>();
            this.WinLostHistoryItem = new HashSet<WinLostHistoryItem>();
            this.PPInvoiceOC = new HashSet<PPInvoiceOC>();
            this.PPInvoice_Return = new HashSet<PPInvoice_Return>();
            this.PPFactoring = new HashSet<PPFactoring>();
            this.Receptions = new HashSet<Reception>();
            this.PPTaxs = new HashSet<PPTaxs>();
            this.CXCCXPHistory = new HashSet<CXCCXPHistory>();
            this.PPInvoiceAdv_ADV = new HashSet<PPInvoiceAdv>();
            this.PPInvoiceAdv_THI = new HashSet<PPInvoiceAdv>();
            this.PPTransactionDevolution = new HashSet<PPTransactionDevolution>();
            this.WarehousePOItem_Historical = new HashSet<WarehousePOItem_Historical>();
            this.PPInvoicePIK = new HashSet<PPInvoicePIK>();
            this.PPInvoiceWAR = new HashSet<PPInvoiceWAR>();
            this.PPInvoiceBranch = new HashSet<PPInvoiceBranch>();
        }
         
        public string InvoiceFolio { get; set; }
        public string ClientRFC { get; set; }
        public string ProviderRFC { get; set; }
        public string ProviderName { get; set; }
        public string Voucher { get; set; }
        public string TypeCoin { get; set; }
        public decimal LastMonthRate { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        public decimal ToPay { get; set; }
        public decimal AmountMXN { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string UUID { get; set; }
        public int PP_InvoiceStatusID_FK { get; set; }
        public int? PP_AdvanceStatusID_FK { get; set; }
        public int? PO_PurchaseOrderId_FK { get; set; }
        
        public DateTime? AuthorizedDate { get; set; }
        public DateTime? PrograminDate { get; set; }
        public int Cat_CurrencyId_FK { get; set; } 
        public int Cat_CompanyId_FK { get; set; }
        public int Cat_ProviderId_FK { get; set; }
        public bool Complement { get; set; } // Si la factura es de tipo gasto
        public bool CreditNote { get; set; } // la factura es una NC
        public string TipoDeComprobante { get; set; }
        public bool Tax { get; set; } // impuesto, normalmente se usa en pedimentos
        public decimal IVA { get; set; }
        public decimal Tax_Amount { get; set; }
        public decimal Retention { get; set; }
        public int? Cat_ValueTaxesId_FK { get; set; }
        public bool Pedimento { get; set; } // La factura es pedimento
        public bool? UsedPediment { get; set; }
        public DateTime? DateFinish { get; set; }
        public int? UserFinish_FK { get; set; } 
        public string Comment { get; set; }
        public bool FromPortalP { get; set; } // el origen de la factura es el portal de proveedores

        public int? Cat_UnitOfMeasureID_FK { get; set; }
        public decimal TotalProduct { get; set; }
        public string PP_POSelect { get; set; }
         
        public bool Third_Parties { get; set; } // la factura es de terceros
        public bool Sol_Paid { get; set; } // solicitud de pago (se usa para CTY)
        public bool Advance { get; set; } // es un anticipo para agente aduanal
        public bool InvoiceCP { get; set; } // es un complemento de pago

        public decimal? Warranty { get; set; }
        public int? Cat_WCurrencyId_FK { get; set; }
        public decimal? WarrantyPaid { get; set; }
        public decimal? WarrantyERate { get; set; }
        public int? Cat_TypeInvoiceId_FK { get; set; }
        public bool? Outbound { get; set; }
         
        public DateTime? STARTWarehouseDate { get; set; }
        public DateTime? ENDWarehouseDate { get; set; }
        public int? WarehouseId_FK { get; set; }
        public int? Cat_SubGroupId_FK { get; set; }
        public int? Cat_AccountExpense_Id_FK { get; set; }


        public string  SAT_WayToPay  { get; set; }
        public string  SAT_PaymentMethod  { get; set; }
        public string  SAT_UseCFDI  { get; set; }
        public bool NoAdvance { get; set; } 
        public bool CostIndirect { get; set; }

        public bool? Synchronized { get; set; } = false;
        public int? Cat_ExpenseGroupId_FK { get; set; } 
        public virtual Account AccountExpense { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual PurchaseOrder PurchaseOrder { get; set; } 
        public virtual PPInvoiceStatus PPInvoiceStatus { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual Currency WCurrency { get; set; }
        public virtual Company Company { get; set; }
        public virtual Provider Provider { get; set; }
        public virtual User UserFinish { get; set; }
        public virtual User UserCreate { get; set; }
        public virtual ValueTaxes ValueTaxes { get; set; }
        public virtual UnitOfMeasure UnitOfMeasure { get; set; }
        public virtual TypeInvoiceProvider TypeInvoiceProvider { get; set; }
        public virtual PPInvoiceStatus PPAdvanceStatus { get; set; }
        public virtual SubGroup SubGroup { get; set; }
        public virtual OperatingExpenseGroup OperatingExpenseGroup { get; set; }

        public virtual ICollection<PPInvoiceHistorical> PPInvoiceHistorical { get; set; }
        public virtual ICollection<PPInvoiceFile> PPInvoiceFile { get; set; }
        public virtual ICollection<Complement> Complements { get; set; }
        public virtual ICollection<PPTransactionInvoice> PPTransactionInvoice { get; set; }
        public virtual ICollection<PPInvoiceCN> INV_PPInvoice { get; set; }
        public virtual ICollection<PPInvoiceCN> CN_PPInvoice { get; set; }
        public virtual ICollection<WinLostHistoryItem> WinLostHistoryItem { get; set; }
        public virtual ICollection<PPInvoiceOC> PPInvoiceOC { get; set; }
        public virtual ICollection<PPInvoice_Return> PPInvoice_Return { get; set; }
        public virtual ICollection<PPFactoring> PPFactoring { get; set; }
        public virtual ICollection<Reception> Receptions { get; set; }
        public virtual ICollection<PPTaxs> PPTaxs { get; set; }
        public virtual ICollection<CXCCXPHistory> CXCCXPHistory { get; set; }
        public virtual ICollection<PPInvoiceAdv> PPInvoiceAdv_ADV { get; set; }
        public virtual ICollection<PPInvoiceAdv> PPInvoiceAdv_THI { get; set; }
        public virtual ICollection<PPTransactionDevolution> PPTransactionDevolution { get; set; }
        public virtual ICollection<WarehousePOItem_Historical> WarehousePOItem_Historical { get; set; }
        public virtual ICollection<PPInvoicePIK> PPInvoicePIK { get; set; }
        public virtual ICollection<PPInvoiceWAR> PPInvoiceWAR { get; set; }

        public virtual ICollection<PPInvoiceCP> CPINV_PPInvoice { get; set; }
        public virtual ICollection<PPInvoiceCP> CP_PPInvoice { get; set; }
        public virtual ICollection<PPInvoiceBranch> PPInvoiceBranch { get; set; }
        public virtual ICollection<Kpi_CenterCostExp> Kpi_CenterCostExp { get; set; }

        
       
    }
}