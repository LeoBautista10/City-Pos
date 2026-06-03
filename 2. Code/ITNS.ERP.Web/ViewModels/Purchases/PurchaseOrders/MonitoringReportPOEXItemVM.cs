using iTextSharp.text.pdf.qrcode;
using ITNS.ERP.Data;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders
{
    public class MonitoringReportPOEXItemVM
    {
        public int Id { get; set; }
        public int Id_Operation { get; set; }
        public string FolioOperation { get; set; }
        public string CustomerProvider { get; set; }
        public DateTime? RequiredDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string UM { get; set; }
        public string UM_Warehouse { get; set; }
        public decimal UnitValue { get; set; }
        public string Currency { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountTransfer { get; set; }
        public decimal Amount_Warehouse { get; set; }

        public decimal SubTotal { get; set; }
        public decimal SubTotal_MXN { get; set; }
        public decimal TotalIVA { get; set; }
        public decimal TotalIVA_MXN { get; set; }
        public decimal Total { get; set; }
        public decimal TotalMNX { get; set; }

        public string TypeOperation { get; set; }//ver OP
        public int TypeOperationOP { get; set; }
        public string Lote { get; set; }

        public decimal UnitCostMNXKG { get; set; }
        public decimal TotalCOstMXN { get; set; }
        public decimal Total_UnitCostMXN { get; set; }
        public string Warehouse { get; set; }
        public string Comments { get; set; }
        public decimal Charged { get; set; }

        public DateTime? DatePayout { get; set; }
        public DateTime? ProviderDatePayout { get; set; }
        public DateTime DateSale { get; set; }
        public decimal DaysBetweenInvoiceAndPayment { get; set; }
        public bool InvoiceP_Complement { get; set; }
        public bool CustomerWithCreditLine { get; set; }

        public bool LineCreditIsGreaterThan_110k { get; set; }

        public List<SelectListItem> InvoiceFileName { get; set; }
        public bool FromPortalP { get; set; }
        public string FromPortalP_URL { get; set; }
        public string UserUpload { get; set; }
        public bool Incoterm_TP { get; set; }   
        public decimal DistributionCost { get; set; }
        public int? ExpenseGroupId { get; set; }
        public string ExpenseGruop { get; set; }
        public int? ExpenseGruopOrder { get; set; }
        public MonitoringReportPOEXItemVM()
        {
           
        }
        //OP
        /// 1 = Picking sin factura
        /// 2 = Picking, facturado sin pagar
        /// 3 = Picking facturado pagado
        /// 4 = Picking facturado pagado parcial
        /// 5 = compra
        /// 6 = NC devolucion
        /// 7 = NC financiera
        /// 8 = Tranferencia entre almacenes
        /// 9 = Ajuste
        /// 11= PPInvoice
        /// 12= PPInvoiceNC
        public MonitoringReportPOEXItemVM(Model.PickingListItemLot PI, int OP, decimal UnitCostMNXKG)
        {
            this.TypeOperationOP = OP;
            this.CustomerProvider = string.Format("{0} | {1}", PI.PickingListItem.SaleItem.Sale.Customer.Code, PI.PickingListItem.SaleItem.Sale.Customer.Name);
            this.UM = PI.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code;
            this.UM_Warehouse = PI.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code;
            this.Lote = PI.Warehouse_LotItem.Warehouse_Lot.Lot.ToString();
            this.Warehouse = PI.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name;
            this.CustomerWithCreditLine = PI.PickingListItem.PickingList.Sale.Customer.CreditLimit;
            if (CustomerWithCreditLine)
                this.LineCreditIsGreaterThan_110k = (PI.PickingListItem.PickingList.Sale.Customer.CreditLimitValue > 110000);//MXN
            //this.UnitCostMNXKG = (this.UnitValue * this.ExchangeRate) / UM_ConversionVal;

            switch (OP)
            {
                case 1:
                    this.Id_Operation = PI.PickingListItem.Pil_PickingListId_FK;
                    this.FolioOperation = string.Format("{0}{1}", PI.PickingListItem.SaleItem.Sale.Company.CompanyStartFolio.PrefixPickingList, PI.PickingListItem.PickingList.Folio);

                    this.RequiredDate = PI.PickingListItem.SaleItem.RequiredDate;
                    this.DeliveryDate = PI.PickingListItem.DateOfDelivery;
                    this.Currency = PI.PickingListItem.SaleItem.Sale.Currency.Code.Trim();
                    this.ExchangeRate = PI.PickingListItem.SaleItem.Sale.ExchangeRate;
                    this.TypeOperation = Resource.PendingInvoice;
                    this.Amount = PI.Quantity;
                    this.Amount_Warehouse = PI.Quantity;
                    this.UnitValue = PI.PickingListItem.SaleItem.UnitPrice;
                    this.Comments = PI.PickingListItem.Observations;

                    decimal ivaSale = 0;
                    if (!PI.PickingListItem.SaleItem.Sale.Customer.Foreign && PI.PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId != 1)
                        ivaSale = PI.PickingListItem.SaleItem.Sale.IVA;

                    this.SubTotal = this.Amount * this.UnitValue;
                    this.TotalIVA = ivaSale == 0 ? 0 : (this.SubTotal * ivaSale) / 100;
                    this.DateSale = PI.PickingListItem.SaleItem.Sale.Authorized_Date.Value;

                    break;
                case 2:
                    this.Id_Operation = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().InvoiceId_FK;
                    this.FolioOperation = string.Format("{0}{1}", PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Company.CompanyStartFolio.PrefixInvoice, PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Folio);
                    this.RequiredDate = PI.PickingListItem.SaleItem.RequiredDate;
                    this.DeliveryDate = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Created_Date;

                    this.Currency = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Currency.Code;
                    this.ExchangeRate = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.ExchangeRate;
                    this.Comments = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Observations;

                    this.TypeOperation = Resource.Invoice2;

                    this.UnitValue = PI.PickingListItem.SaleItem.UnitPrice;

                    this.Amount = PI.Quantity;
                    this.Amount_Warehouse = PI.Quantity;
                    decimal iva1 = PI.PickingListItem.CFDI_InvoiceItem.First().Invoice.Total == PI.PickingListItem.CFDI_InvoiceItem.First().Invoice.SubTotal ? 0 : PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.IVA;

                    this.SubTotal = this.Amount * this.UnitValue;

                    this.TotalIVA = iva1 == 0 ? 0 : (this.SubTotal * iva1) / 100;
                    this.Charged = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.ToPay;
                    this.Charged *= this.ExchangeRate;
                    // this.UnitCostMNXKG = (this.UnitValue * this.ExchangeRate);
                    this.DateSale = PI.PickingListItem.SaleItem.Sale.Authorized_Date.Value;
                    break;
                case 3:
                case 4:
                    this.Id_Operation = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().InvoiceId_FK;
                    this.FolioOperation = string.Format("{0}{1}", PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Company.CompanyStartFolio.PrefixInvoice, PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Folio);

                    this.RequiredDate = PI.PickingListItem.SaleItem.RequiredDate;
                    this.DeliveryDate = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Created_Date;

                    this.Currency = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Currency.Code;
                    this.ExchangeRate = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.ExchangeRate;

                    this.TypeOperation = string.Format("{0} {1} ", Resource.Invoice, (OP == 3 ? Resource.Paidout : string.Format("{0} {1}", Resource.Payment, Resource.Partial)));

                    this.UnitValue = PI.PickingListItem.SaleItem.UnitPrice;
                    this.Comments = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Observations;

                    this.Amount = PI.Quantity;// invoiceItem.PickingListItem.Quantity;// .Quantity;
                    this.Amount_Warehouse = PI.Quantity;
                    decimal iva = PI.PickingListItem.CFDI_InvoiceItem.First().Invoice.Total == PI.PickingListItem.CFDI_InvoiceItem.First().Invoice.SubTotal ? 0 : PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.IVA;

                    this.SubTotal = this.Amount * this.UnitValue;
                    this.TotalIVA = iva == 0 ? 0 : (this.SubTotal * iva) / 100;
                    //this.UnitCostMNXKG = (this.UnitValue * this.ExchangeRate);
                    this.Charged = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.ToPay;
                    this.Charged *= this.ExchangeRate;

                    if (OP == 3)
                    {
                        if (PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.TransactionInvoice.Any())
                        {
                            var DataPayout = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.TransactionInvoice.Where(a => a.BankTransaction.Date_Bank != null);
                            if (DataPayout != null && DataPayout.Count() > 0)
                            {
                                //this.DatePayout = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.TransactionInvoice.OrderBy(a => a.BankTransaction.Date_Bank).FirstOrDefault().BankTransaction.Date_Bank;
                                this.DatePayout = DataPayout.OrderBy(a => a.BankTransaction.Date_Bank).FirstOrDefault().BankTransaction.Date_Bank.Value;
                                this.DaysBetweenInvoiceAndPayment = (this.DatePayout - this.DeliveryDate).Value.Days;
                            }
                        }
                        //this.DatePayout = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.TransactionInvoice.OrderBy(a => a.BankTransaction.Date_Bank).FirstOrDefault().BankTransaction.Date_Bank;   
                    }
                    this.DateSale = PI.PickingListItem.SaleItem.Sale.Authorized_Date.Value;
                    break;
                case 6:
                case 7:

                    break;


            }


            this.UnitCostMNXKG = UnitCostMNXKG;

            this.TotalIVA_MXN = this.TotalIVA * this.ExchangeRate;
            this.SubTotal_MXN = this.SubTotal * this.ExchangeRate;


            this.Total = this.SubTotal + this.TotalIVA;
            this.TotalMNX = this.Total * this.ExchangeRate;
            this.Total_UnitCostMXN = this.Amount_Warehouse * this.UnitCostMNXKG;
            this.Amount_Warehouse *= -1;
            this.Amount *= -1;
            this.Incoterm_TP = PI.PickingListItem.SaleItem.Sale.Incoterm.Code == "TP";

            if(this.Incoterm_TP)
            {
                this.DistributionCost = PI.Quantity * 1.30m;
                this.DistributionCost *= this.ExchangeRate;
            }
        }


        public MonitoringReportPOEXItemVM(Model.PickingListItemLot PI, int OP, decimal UnitCostMNXKG, ConfigurationLedgerLMXVM ConfigLedger)
        {
            this.TypeOperationOP = OP;
            this.CustomerProvider = string.Format("{0} | {1}", PI.PickingListItem.SaleItem.Sale.Customer.Code, PI.PickingListItem.SaleItem.Sale.Customer.Name);
            this.UM = PI.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code;
            this.UM_Warehouse = PI.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code;
            this.Lote = PI.Warehouse_LotItem.Warehouse_Lot.Lot.ToString();
            this.Warehouse = PI.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name;
            this.CustomerWithCreditLine = PI.PickingListItem.PickingList.Sale.Customer.CreditLimit;
            if (CustomerWithCreditLine)
                this.LineCreditIsGreaterThan_110k = (PI.PickingListItem.PickingList.Sale.Customer.CreditLimitValue > 110000);//MXN
            //this.UnitCostMNXKG = (this.UnitValue * this.ExchangeRate) / UM_ConversionVal;

            switch (OP)
            {
                case 1:
                    this.Id_Operation = PI.PickingListItem.Pil_PickingListId_FK;
                    this.FolioOperation = string.Format("{0}{1}", PI.PickingListItem.SaleItem.Sale.Company.CompanyStartFolio.PrefixPickingList, PI.PickingListItem.PickingList.Folio);

                    this.RequiredDate = PI.PickingListItem.SaleItem.RequiredDate;
                    this.DeliveryDate = PI.PickingListItem.DateOfDelivery;
                    this.Currency = PI.PickingListItem.SaleItem.Sale.Currency.Code.Trim();
                    this.ExchangeRate = PI.PickingListItem.SaleItem.Sale.ExchangeRate;
                    this.TypeOperation = Resource.PendingInvoice;
                    this.Amount = PI.Quantity;
                    this.Amount_Warehouse = PI.Quantity;
                    this.UnitValue = PI.PickingListItem.SaleItem.UnitPrice;
                    this.Comments = PI.PickingListItem.Observations;

                    decimal ivaSale = 0;
                    if (!PI.PickingListItem.SaleItem.Sale.Customer.Foreign && PI.PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId != 1)
                        ivaSale = PI.PickingListItem.SaleItem.Sale.IVA;

                    this.SubTotal = this.Amount * this.UnitValue;
                    this.TotalIVA = ivaSale == 0 ? 0 : (this.SubTotal * ivaSale) / 100;
                    this.DateSale = PI.PickingListItem.SaleItem.Sale.Authorized_Date.Value;

                    break;
                case 2:
                    this.Id_Operation = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().InvoiceId_FK;
                    this.FolioOperation = string.Format("{0}{1}", PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Company.CompanyStartFolio.PrefixInvoice, PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Folio);
                    this.RequiredDate = PI.PickingListItem.SaleItem.RequiredDate;
                    this.DeliveryDate = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Created_Date;

                    this.Currency = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Currency.Code;
                    this.ExchangeRate = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.ExchangeRate;
                    this.Comments = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Observations;

                    this.TypeOperation = Resource.Invoice2;

                    this.UnitValue = PI.PickingListItem.SaleItem.UnitPrice;

                    this.Amount = PI.Quantity;
                    this.Amount_Warehouse = PI.Quantity;
                    decimal iva1 = PI.PickingListItem.CFDI_InvoiceItem.First().Invoice.Total == PI.PickingListItem.CFDI_InvoiceItem.First().Invoice.SubTotal ? 0 : PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.IVA;

                    this.SubTotal = this.Amount * this.UnitValue;

                    this.TotalIVA = iva1 == 0 ? 0 : (this.SubTotal * iva1) / 100;
                    this.Charged = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.ToPay;
                    this.Charged *= this.ExchangeRate;
                    // this.UnitCostMNXKG = (this.UnitValue * this.ExchangeRate);
                    this.DateSale = PI.PickingListItem.SaleItem.Sale.Authorized_Date.Value;
                    break;
                case 3:
                case 4:
                    this.Id_Operation = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().InvoiceId_FK;
                    this.FolioOperation = string.Format("{0}{1}", PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Company.CompanyStartFolio.PrefixInvoice, PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Folio);

                    this.RequiredDate = PI.PickingListItem.SaleItem.RequiredDate;
                    this.DeliveryDate = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Created_Date;

                    this.Currency = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.Currency.Code;
                    this.ExchangeRate = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.ExchangeRate;

                    this.TypeOperation = string.Format("{0} {1} ", Resource.Invoice, (OP == 3 ? Resource.Paidout : string.Format("{0} {1}", Resource.Payment, Resource.Partial)));

                    this.UnitValue = PI.PickingListItem.SaleItem.UnitPrice;
                    this.Comments = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Observations;

                    this.Amount = PI.Quantity;// invoiceItem.PickingListItem.Quantity;// .Quantity;
                    this.Amount_Warehouse = PI.Quantity;
                    decimal iva = PI.PickingListItem.CFDI_InvoiceItem.First().Invoice.Total == PI.PickingListItem.CFDI_InvoiceItem.First().Invoice.SubTotal ? 0 : PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.IVA;

                    this.SubTotal = this.Amount * this.UnitValue;
                    this.TotalIVA = iva == 0 ? 0 : (this.SubTotal * iva) / 100;
                    //this.UnitCostMNXKG = (this.UnitValue * this.ExchangeRate);
                    this.Charged = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.ToPay;
                    this.Charged *= this.ExchangeRate;

                    if (OP == 3)
                    {
                        if (PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.TransactionInvoice.Any())
                        {
                            var DataPayout = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.TransactionInvoice.Where(a => a.BankTransaction.Date_Bank != null);
                            if (DataPayout != null && DataPayout.Count() > 0)
                            {

                                //this.DatePayout = DataPayout.OrderBy(a => a.BankTransaction.Date_Bank).FirstOrDefault().BankTransaction.Date_Bank.Value;
                                this.DatePayout = DataPayout.OrderByDescending(a => a.BankTransaction.Date_Bank).FirstOrDefault().BankTransaction.Date_Bank.Value;
                                this.DaysBetweenInvoiceAndPayment = (this.DatePayout - this.DeliveryDate).Value.Days;
                            }
                        }
                        //this.DatePayout = PI.PickingListItem.CFDI_InvoiceItem.FirstOrDefault().Invoice.TransactionInvoice.OrderBy(a => a.BankTransaction.Date_Bank).FirstOrDefault().BankTransaction.Date_Bank;   
                    }
                    this.DateSale = PI.PickingListItem.SaleItem.Sale.Authorized_Date.Value;
                    break;
                case 6:
                case 7:

                    break;


            }


            this.UnitCostMNXKG = UnitCostMNXKG;

            this.TotalIVA_MXN = this.TotalIVA * this.ExchangeRate;
            this.SubTotal_MXN = this.SubTotal * this.ExchangeRate;


            this.Total = this.SubTotal + this.TotalIVA;
            this.TotalMNX = this.Total * this.ExchangeRate;
            this.Total_UnitCostMXN = this.Amount_Warehouse * this.UnitCostMNXKG;
            this.Amount_Warehouse *= -1;
            this.Amount *= -1;
            if(ConfigLedger.EnableDistributionCost)
            {
                this.Incoterm_TP = PI.PickingListItem.SaleItem.Sale.Incoterm.Code == "TP";

                if (this.Incoterm_TP)
                {
                    this.DistributionCost = PI.Quantity * ConfigLedger.DistributionCost;
                    this.DistributionCost *= this.ExchangeRate;
                }
                
            }
        }

        public MonitoringReportPOEXItemVM(Model.PurchaseOrder po)
        {
            this.TypeOperationOP = 5;/// 5 compra
            this.CustomerProvider = string.Format("{0} | {1}", po.Provider.Code, po.Provider.Name);
            this.UM = po.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
            this.Lote = "--";
            this.Warehouse = po.Warehouse.Name;


            this.Id_Operation = po.Id;
            this.FolioOperation = string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.Folio);

            this.RequiredDate = po.RequiredDate;
            if (po.Reception.Any() && po.Received == true)
                this.DeliveryDate = po.Reception.FirstOrDefault().Created_Date;
            this.Currency = po.Quotation.Currency.Code.Trim();
            this.ExchangeRate = po.ExchangeRate;

            this.TypeOperation = string.Format("{0} {1}", Resource.Purchase, po.ArticleService ? Resource.Articles : Resource.Service);
            this.UnitValue = po.PurchaseOrderItem.FirstOrDefault().UnitCost;

            this.Comments = po.PurchaseOrderItem.FirstOrDefault().ObservationsProvider;

            this.Amount = po.PurchaseOrderItem.FirstOrDefault().Quantity;


            //this.Amount *= -1;

            this.TotalIVA = po.TotalIVA;
            this.SubTotal = po.Total - po.TotalIVA;
            this.Total = po.Total;

            this.TotalIVA_MXN = po.TotalIVA * po.ExchangeRate;
            this.SubTotal_MXN = this.SubTotal * po.ExchangeRate;
            this.TotalMNX = po.Total * po.ExchangeRate;



            this.SubTotal *= -1;
            this.TotalIVA *= -1;
            this.Total *= -1;
            this.SubTotal_MXN *= -1;
            this.TotalIVA_MXN *= -1;
            this.TotalMNX *= -1;

        }

        //Nota de credito dev/financiera
        public MonitoringReportPOEXItemVM(Model.CFDI_Invoice cfdi, string UM, string Lote, string Warehouse, decimal UnitCostMNXKG, List<CFDI_InvoiceItem> cfdi_to_applied = null)
        {
            this.TypeOperationOP = cfdi.Cat_TypeInvoiceId_FK == 3 ? 6 : 7;/// 6 NC_evolucion 7 NC Financiera

            this.Warehouse = Warehouse;


            this.CustomerProvider = string.Format("{0} | {1}", cfdi.Customer.Code, cfdi.Customer.Name);
            this.UM = UM;
            this.Lote = Lote;

            this.Id_Operation = cfdi.Id;
            this.FolioOperation = string.Format("{0}{1}", cfdi.Company.CompanyStartFolio.PrefixCreditNote, cfdi.Folio);

            this.RequiredDate = cfdi.Created_Date;
            this.DeliveryDate = cfdi.Created_Date;

            this.Currency = cfdi.Currency.Code.Trim();
            this.ExchangeRate = cfdi.ExchangeRate;

            this.TypeOperation = string.Format("{0}", cfdi.Cat_TypeInvoiceId_FK == 3 ? Resource.CreditNoteReturn : Resource.CreditNoteFinancial);


            this.UnitValue = cfdi.CFDI_InvoiceItem.FirstOrDefault().UnitPrice;
            this.Amount = cfdi.CFDI_InvoiceItem.FirstOrDefault().Quantity;

            //this.Amount *= -1;




            this.Comments = cfdi.CFDI_InvoiceItem.FirstOrDefault().Observations == "" ? cfdi.CFDI_InvoiceItem.FirstOrDefault().Invoice.Observations : cfdi.CFDI_InvoiceItem.FirstOrDefault().Observations;

            this.Amount_Warehouse = this.Amount;
            this.UM_Warehouse = this.UM;

            //this.Amount_Warehouse ;


            this.Total = cfdi.Total;
            this.SubTotal = cfdi.SubTotal;





            switch (TypeOperationOP)
            {
                case 6:
                    this.Total = cfdi.Total;
                    this.SubTotal = cfdi.SubTotal; 
                    break;
                case 7:
                    if (!string.IsNullOrEmpty(Lote) && cfdi_to_applied != null && cfdi_to_applied.Select(a => a.PickingListItem.PickingListItemLot.Where(b => b.Warehouse_LotItem.Warehouse_Lot.Lot == int.Parse(Lote)).FirstOrDefault()).FirstOrDefault() != null)
                    {
                        var _cfdi_to_applied = cfdi_to_applied.Select(a => a.PickingListItem.PickingListItemLot.Select(b => b.Quantity).ToList()).ToList();

                        var CurrentQuantityLot = cfdi_to_applied.Select(a => a.PickingListItem.PickingListItemLot.Where(b => b.Warehouse_LotItem.Warehouse_Lot.Lot == int.Parse(Lote)).FirstOrDefault()).FirstOrDefault();
                        List<decimal> quantity_lost_pick = new List<decimal>();

                        foreach (var item in _cfdi_to_applied)
                        {
                            foreach (decimal QuantityLot in item)
                                quantity_lost_pick.Add(QuantityLot);
                        }


                        decimal SumQuantityAllLots = quantity_lost_pick.Sum();


                        var resTotal = CurrentQuantityLot.Quantity * (cfdi.Total / SumQuantityAllLots);
                        var resSubtotal = CurrentQuantityLot.Quantity * (cfdi.SubTotal / SumQuantityAllLots);

                        this.Total = resTotal;
                        this.SubTotal = resSubtotal;
                        //this.SubTotal = resTotal;


                    }


                    this.Amount = 0;
                    this.Amount_Warehouse = 0;
                    break;


            }
            this.TotalIVA = cfdi.Total - cfdi.SubTotal;

            this.TotalIVA_MXN = this.TotalIVA * cfdi.ExchangeRate;
            this.SubTotal_MXN = this.SubTotal * cfdi.ExchangeRate;
            this.TotalMNX = this.Total * cfdi.ExchangeRate;
            this.UnitCostMNXKG = UnitCostMNXKG;
            this.Total_UnitCostMXN = this.Amount_Warehouse * this.UnitCostMNXKG;


            this.SubTotal *= -1;
            this.TotalIVA *= -1;
            this.Total *= -1;
            this.SubTotal_MXN *= -1;
            this.TotalIVA_MXN *= -1;
            this.TotalMNX *= -1;




        }

        //Nota de credito por Lote desde Hisotico de movimientos

        public MonitoringReportPOEXItemVM(Model.Warehouse_Historical Historical, Model.CFDI_Invoice cfdi, string UM, string Lote, string Warehouse, decimal UnitCostMNXKG)
        {
            this.TypeOperationOP = 6;/// 6 NC_devolucion 

            this.Warehouse = Warehouse;


            this.CustomerProvider = string.Format("{0} | {1}", cfdi.Customer.Code, cfdi.Customer.Name);
            this.UM = UM;
            this.Lote = Lote;

            this.Id_Operation = cfdi.Id;
            this.FolioOperation = string.Format("{0}{1}", cfdi.Company.CompanyStartFolio.PrefixCreditNote, cfdi.Folio);

            this.RequiredDate = cfdi.Created_Date;
            this.DeliveryDate = cfdi.Created_Date;

            this.Currency = cfdi.Currency.Code.Trim();
            this.ExchangeRate = cfdi.ExchangeRate;

            this.TypeOperation = string.Format("{0}", Resource.CreditNoteReturn);
            this.UnitValue = cfdi.CFDI_InvoiceItem.Where(a => a.Cat_ArticleId_FK == Historical.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK).FirstOrDefault().UnitPrice;
            this.Amount = Historical.Movement;

            // this.Amount *= -1;

            this.Comments = cfdi.CFDI_InvoiceItem.FirstOrDefault().Observations == "" ? cfdi.CFDI_InvoiceItem.FirstOrDefault().Invoice.Observations : cfdi.CFDI_InvoiceItem.FirstOrDefault().Observations;

            this.Amount_Warehouse = this.Amount;
            this.UM_Warehouse = this.UM;

            this.SubTotal = cfdi.CFDI_InvoiceItem.Where(a => a.Cat_ArticleId_FK == Historical.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK).FirstOrDefault().UnitPrice * this.Amount;///cfdi.CFDI_InvoiceItem.FirstOrDefault().UnitPrice * this.Amount;
            this.TotalIVA = cfdi.IVA > 0 ? ((this.SubTotal * cfdi.IVA) / 100) : 0;
            this.Total = this.SubTotal + this.TotalIVA;

            this.TotalIVA_MXN = this.TotalIVA * cfdi.ExchangeRate;
            this.SubTotal_MXN = this.SubTotal * cfdi.ExchangeRate;
            this.TotalMNX = this.Total * cfdi.ExchangeRate;
            this.UnitCostMNXKG = UnitCostMNXKG;
            this.Total_UnitCostMXN = this.Amount_Warehouse * this.UnitCostMNXKG;

            this.Charged = TotalMNX;

            this.SubTotal *= -1;
            this.TotalIVA *= -1;
            this.Total *= -1;
            this.SubTotal_MXN *= -1;
            this.TotalIVA_MXN *= -1;
            this.TotalMNX *= -1;
            this.Charged *= -1;
        }


        //Ajutes
        public MonitoringReportPOEXItemVM(Model.Adjust Adjust, string Lot, decimal UnitCostMNXKG)
        {
            this.Warehouse = Adjust.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name;
            this.TypeOperationOP = 9;

            this.CustomerProvider = Adjust.User.FullName;
            this.UM = Adjust.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code;
            this.Lote = Lot;

            var HistoricalMovement = Adjust.Warehouse_LotItem.Warehouse_Historical.Where(a => a.WHS_WarehouseLotItemId_FK == Adjust.WHS_WarehouseLotItemId_FK && a.Folio == Adjust.Folio).FirstOrDefault();

            this.Id_Operation = Adjust.Id;
            this.FolioOperation = string.Format("{0}{1}", Adjust.Company.CompanyStartFolio.PrefixAdjust, Adjust.Folio);

            this.RequiredDate = Adjust.Created_Date;
            this.DeliveryDate = Adjust.Created_Date;

            this.Currency = "MXN";
            this.ExchangeRate = 1;

            this.TypeOperation = string.Format("{0}", Resource.Adjustment);
            this.UnitValue = Adjust.Warehouse_LotItem.Warehouse_Lot.UnitCost;


            if (HistoricalMovement == null)
            {
                decimal Op = Adjust.NewQuantity - Adjust.CurrentQuantity;
                this.SubTotal = Op * this.UnitValue;
                this.Amount = Op;
            }
            else
            {
                this.SubTotal = HistoricalMovement.Movement * this.UnitValue;
                this.Amount = HistoricalMovement.Movement;
            }

            //decimal Op = Adjust.NewQuantity - Adjust.CurrentQuantity;
            //this.SubTotal = Op * this.UnitValue;
          
            this.Total = this.SubTotal;
            this.SubTotal_MXN = this.SubTotal;
            this.TotalMNX = this.Total;
            this.ExchangeRate = 1;

            //this.Amount = Op<1 && Adjust.NewQuantity>0?Op*-1:Op;
       
            this.Amount_Warehouse = this.Amount;
            this.UM_Warehouse = this.UM;
            this.UnitCostMNXKG = UnitCostMNXKG;
            this.Total_UnitCostMXN = this.Amount_Warehouse * this.UnitCostMNXKG;




            //this.SubTotal = 0m;
            //this.TotalIVA = 0m;
            //this.Total = 0m;
            this.TotalIVA_MXN = 0m;
            this.SubTotal_MXN = 0m;
            this.TotalMNX = 0m;
            this.UnitCostMNXKG = 0;
            this.Total_UnitCostMXN = 0;

            //this.SubTotal *= -1;
            //this.TotalIVA *= -1;
            //this.Total *= -1;
            //this.SubTotal_MXN *= -1;
            //this.TotalIVA_MXN *= -1;
            //this.TotalMNX *= -1;



        }


        //Transferencia
        public MonitoringReportPOEXItemVM(Model.Transfer transfer)
        {
            this.Warehouse = transfer.Warehouse_LotItem_End.Warehouse_Lot.WarehouseItem.Warehouse.Name;
            this.TypeOperationOP = 8;

            this.CustomerProvider = Resource.System;
            this.UM = transfer.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code;
            this.Lote = transfer.Warehouse_LotItem_End.Warehouse_Lot.Lot.ToString();

            this.Id_Operation = transfer.Id;
            this.FolioOperation = string.Format("{0}{1}", transfer.Company.CompanyStartFolio.PrefixTransferWarehouse, transfer.Folio);

            this.RequiredDate = transfer.Created_Date;
            this.DeliveryDate = transfer.Created_Date;

            this.Currency = "MXN";// string.Format("{0}", cfdi.Currency.Code);
            this.ExchangeRate = 1;// cfdi.ExchangeRate;

            this.TypeOperation = string.Format("{0}", Resource.Transfer);
            this.UnitValue = transfer.Warehouse_LotItem_Start.Warehouse_Lot.UnitCost;
            //this.Amount = transfer.Quantity;

            this.AmountTransfer = transfer.Quantity;// transfer.Warehouse_LotItem_End.CurrentQuantity;
            //this.Amount_Warehouse = transfer.Warehouse_LotItem_End.CurrentQuantity;
            this.UM_Warehouse = this.UM;



            this.SubTotal = 0m;//  this.UnitValue * this.Amount; ;
            this.TotalIVA = 0m; //cfdi.Total - cfdi.SubTotal;
            this.Total = 0m;// this.SubTotal;



            this.TotalIVA_MXN = 0m;// this.TotalIVA * this.ExchangeRate;
            this.SubTotal_MXN = 0m;//this.SubTotal * this.ExchangeRate;
            this.TotalMNX = 0m;// this.Total * this.ExchangeRate;
            this.UnitCostMNXKG = this.UnitValue * this.ExchangeRate;
            this.Total_UnitCostMXN = this.AmountTransfer * this.UnitCostMNXKG;

            //this.SubTotal *= -1;
            //this.TotalIVA *= -1;
            //this.Total *= -1;
            //this.SubTotal_MXN *= -1;
            //this.TotalIVA_MXN *= -1;
            //this.TotalMNX *= -1;
        }

        public MonitoringReportPOEXItemVM(Model.PPInvoice_ReturnItemLot lot)
        {
            this.Warehouse = lot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name;
            this.TypeOperationOP = 10;

            var ParentLot = Helpers.Utilities.GetLotItemParent(lot.Warehouse_LotItem);

            if (ParentLot.ReceptionItem != null)
                this.CustomerProvider = string.Format("{0} | {1}", ParentLot.ReceptionItem.First().Reception.PurchaseOrder.Provider.Code, ParentLot.ReceptionItem.First().Reception.PurchaseOrder.Provider.Name);



            this.UM = lot.PPInvoice_ReturnItem.Article.UnitOfMeasure.Code;
            this.Lote = ParentLot.Warehouse_Lot.Lot.ToString();

            this.Id_Operation = lot.PP_Invoice_ReturnItemId_FK;
            this.FolioOperation = string.Format("{0}{1}", lot.PPInvoice_ReturnItem.PPInvoice_Return.Company.CompanyStartFolio.PrefixReturnCreditNote, lot.PPInvoice_ReturnItem.PPInvoice_Return.Folio);

            this.RequiredDate = lot.PPInvoice_ReturnItem.PPInvoice_Return.Created_Date;
            this.DeliveryDate = lot.PPInvoice_ReturnItem.PPInvoice_Return.Created_Date;

            var PO = lot.PPInvoice_ReturnItem.PPInvoice_Return.PPInvoice.PPInvoiceOC.FirstOrDefault().PurchaseOrder;

            this.Currency = "MXN";//string.Format("{0}",PO.Quotation.Currency.Code);
            this.ExchangeRate = 1;//PO.ExchangeRate;

            this.TypeOperation = string.Format("{0} {1}", Resource.CreditNoteReturn, Resource.Provider);
            this.UnitValue = lot.PPInvoice_ReturnItem.UnitCost;
            this.Amount = lot.PPInvoice_ReturnItem.Quantity;

            this.AmountTransfer = 0;
            this.Amount_Warehouse = this.Amount;
            this.UM_Warehouse = this.UM;


            //lot.PPInvoice_ReturnItem.iv
            this.SubTotal = this.UnitValue * this.Amount;
            if (PO.IVA > 0)
                this.TotalIVA = (SubTotal * PO.IVA) / 100; //cfdi.Total - cfdi.SubTotal;

            this.Total = this.SubTotal + this.TotalIVA;



            this.TotalIVA_MXN = this.TotalIVA * this.ExchangeRate;
            this.SubTotal_MXN = this.SubTotal * this.ExchangeRate;
            this.TotalMNX = this.Total * this.ExchangeRate;
            this.UnitCostMNXKG = this.UnitValue * this.ExchangeRate;
            this.Total_UnitCostMXN = this.AmountTransfer * this.UnitCostMNXKG;

            this.Amount_Warehouse *= -1;
        }

        //para facturas deproveedor Reporte Ledger
        public MonitoringReportPOEXItemVM(PPInvoiceOC PPInvoiceM, decimal QuantityTotalPO, decimal QuantityPOItem, string URL = "")
        {

            if (PPInvoiceM.PPInvoice.Advance)
                this.TypeOperationOP = 13;
            else
                this.TypeOperationOP = (PPInvoiceM.PPInvoice.CreditNote ? 12 : 11);

            this.ExpenseGroupId = PPInvoiceM.PPInvoice.Cat_ExpenseGroupId_FK;
            this.ExpenseGruop = PPInvoiceM.PPInvoice?.OperatingExpenseGroup?.Name;
            var ExpenseOrder = PPInvoiceM.PPInvoice?.OperatingExpenseGroup?.Code;
            this.ExpenseGruopOrder = string.IsNullOrEmpty(ExpenseOrder) ? 0 : Convert.ToInt32(ExpenseOrder);
            this.Warehouse = PPInvoiceM.PurchaseOrder.Warehouse.Name;
            this.CustomerProvider = string.Format("{0} | {1}", PPInvoiceM.PPInvoice.Provider.Code, PPInvoiceM.PPInvoice.Provider.Name);
            this.UM = "$";
            this.Lote = "";

            this.Id_Operation = PPInvoiceM.PPInvoice.Id;
            this.FolioOperation = PPInvoiceM.PPInvoice.InvoiceFolio;


            this.RequiredDate = PPInvoiceM.PPInvoice.InvoiceDate;
            this.DeliveryDate = PPInvoiceM.PPInvoice.Created_Date;

            this.Currency = "MXN";//string.Format("{0}", PPInvoice.PPInvoice.Currency.Code);
            this.ExchangeRate = 1;//PPInvoice.PPInvoice.Rate;

            this.UnitValue = (((PPInvoiceM.PPInvoice.Amount) - PPInvoiceM.PPInvoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) + PPInvoiceM.PPInvoice.PPTaxs.Where(s => s.Retention).Sum(s => s.Total)) / (QuantityTotalPO == 0 ? 1 : QuantityTotalPO)) * QuantityPOItem;
            
            if (PPInvoiceM.PPInvoice.CN_PPInvoice.Count == 0 && PPInvoiceM.PPInvoice.CreditNote)
                this.UnitValue = PPInvoiceM.Amount;

            this.Amount = 0;
            this.UM_Warehouse = this.UM;
            this.SubTotal = this.UnitValue;
            this.TotalIVA = 0;// cfdi.Total - cfdi.SubTotal;
            this.Total = this.SubTotal;
            this.TotalIVA_MXN = 0m;// this.TotalIVA * this.ExchangeRate;
            this.SubTotal_MXN = this.SubTotal * this.ExchangeRate;
            this.TotalMNX = this.Total * this.ExchangeRate;
            this.UnitCostMNXKG = this.UnitValue * this.ExchangeRate;
            this.Total_UnitCostMXN = this.AmountTransfer * this.UnitCostMNXKG;
            this.TotalIVA_MXN = 0m;// this.TotalIVA * this.ExchangeRate;


            switch (this.TypeOperationOP)
            {
                case 11:
                    this.TypeOperation = string.Format("{0} {1} \n  {2} \n  {3}", Resource.Invoice, Resource.Provider,
                        PPInvoiceM.PPInvoice.TypeInvoiceProvider == null ? "" : PPInvoiceM.PPInvoice.TypeInvoiceProvider.Name, 
                        PPInvoiceM.PPInvoice.Outbound == null ? "" : PPInvoiceM.PPInvoice.Outbound == true ? "Outbound" : "Inbound"
                        );
                    if (PPInvoiceM.Expense_Amount == 1)
                    {
                        this.UnitValue = (PPInvoiceM.Amount / QuantityTotalPO) * PPInvoiceM.PPInvoice.Rate;
                        this.SubTotal = (PPInvoiceM.Amount / QuantityTotalPO) * QuantityPOItem;
                        this.Total = this.SubTotal;
                        this.SubTotal_MXN = (((PPInvoiceM.Amount/ QuantityTotalPO)* QuantityPOItem) * PPInvoiceM.PPInvoice.Rate) * -1;
                        this.TotalMNX = (((PPInvoiceM.Amount / QuantityTotalPO) * QuantityPOItem) * PPInvoiceM.PPInvoice.Rate) * -1;
                        this.UnitCostMNXKG = (( PPInvoiceM.Amount / QuantityTotalPO)   * PPInvoiceM.PPInvoice.Rate) * -1;
                        this.Total_UnitCostMXN = (((PPInvoiceM.Amount / QuantityTotalPO) * QuantityPOItem) * PPInvoiceM.PPInvoice.Rate) * -1;
                    }
                    else
                    {
                        this.SubTotal_MXN = (PPInvoiceM.Expense_Amount * QuantityPOItem) * -1;
                        this.TotalMNX = (PPInvoiceM.Expense_Amount * QuantityPOItem * this.ExchangeRate) * -1;
                        this.UnitCostMNXKG = (PPInvoiceM.Expense_Amount * this.ExchangeRate) * -1;
                        this.Total_UnitCostMXN = (PPInvoiceM.Expense_Amount * QuantityPOItem * this.ExchangeRate) * -1;
                    }
                    break;
                case 12:
                    CultureInfo ci = new CultureInfo("es-MX");
                    TextInfo textInfo = ci.TextInfo;

                    this.TypeOperation = textInfo.ToTitleCase(string.Format("{0} {1}", Resource.CreditNote, Resource.Expenses));
                    break;
                case 13:

                    bool DevolutionAdvance = PPInvoiceM.PPInvoice.PPTransactionDevolution.Any(a => a.Advance == true);
                    bool DevolutionW = PPInvoiceM.PPInvoice.PPTransactionDevolution.Any(a => a.Advance == false);

                    decimal ADevolution = 0;

                    if (DevolutionAdvance)
                    {
                        ADevolution = PPInvoiceM.PPInvoice.PPTransactionDevolution.Where(w => w.Advance == true).Sum(s=> s.BankTransaction.Deposit);
                    }

                    decimal Balance = PPInvoiceM.PPInvoice.PPInvoiceAdv_ADV.Sum(s => s.Amount * s.ExchangeRate);
                    if (Balance < 0)
                        Balance = 0;
                    Balance += (ADevolution);
                    this.TypeOperation = string.Format("{0} {1}", Resource.Invoice, Resource.Advance);

                    decimal InvoicePaid = PPInvoiceM.PPInvoice.Amount - PPInvoiceM.PPInvoice.ToPay;

                    this.SubTotal_MXN = -(InvoicePaid);
                    this.TotalMNX = -SubTotal_MXN;
                    this.UnitCostMNXKG = -SubTotal_MXN;
                    this.Total_UnitCostMXN = -SubTotal_MXN;

                    if (Math.Round(Balance) >= Math.Round((InvoicePaid)))
                    {
                        this.SubTotal_MXN = 0;
                        this.TotalMNX = 0;
                        this.UnitCostMNXKG = 0;
                        this.Total_UnitCostMXN = 0;
                    }
                    break;

            }

            if (PPInvoiceM.PPInvoice.Cat_TypeInvoiceId_FK == 30)
            {
                bool DevolutionW = PPInvoiceM.PurchaseOrder.PPInvoiceOC.Any(w => w.PPInvoice.Advance == true);

                decimal ADevolution = 0;

                if (DevolutionW)
                {
                    if (PPInvoiceM.PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Advance == true).FirstOrDefault().PPInvoice.PPTransactionDevolution.Any(w => w.Advance == false))
                    {
                        ADevolution = PPInvoiceM.PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Advance == true).FirstOrDefault().PPInvoice.PPTransactionDevolution.Where(w => w.Advance == false).Sum(s=> s.BankTransaction.Deposit);
                    }
                }

                decimal Balance = ADevolution;

                decimal InvoicePaid =  PPInvoiceM.PPInvoice.ToPay;

                this.SubTotal_MXN = -(InvoicePaid);
                this.TotalMNX = -SubTotal_MXN;
                this.UnitCostMNXKG = -SubTotal_MXN;
                this.Total_UnitCostMXN = -SubTotal_MXN;

                if (Balance == (InvoicePaid) )
                {
                    this.SubTotal_MXN = 0;
                    this.TotalMNX = 0;
                    this.UnitCostMNXKG = 0;
                    this.Total_UnitCostMXN = 0;
                }
            }
            this.InvoiceP_Complement = PPInvoiceM.PPInvoice.Complement;

            var dataPayP = PPInvoiceM.PPInvoice.PPTransactionInvoice.Where(a => a.BankTransaction != null);

            if (dataPayP != null && dataPayP.Count() > 0)
            {
                var pagos = dataPayP.Where(a => a.BankTransaction.Date_Bank != null);
                if (pagos != null && pagos.Count() > 0)
                {
                    var FirtsPay = pagos.OrderByDescending(a => a.BankTransaction.Date_Bank).FirstOrDefault();
                    if (FirtsPay != null)
                        this.ProviderDatePayout = FirtsPay.BankTransaction.Date_Bank;
                }

            }
            else
            {
                if (PPInvoiceM.PPInvoice.PP_InvoiceStatusID_FK == 5)//estatus 5=>Pagada
                {

                    if (PPInvoiceM.PPInvoice.PrograminDate == null)
                        this.ProviderDatePayout = PPInvoiceM.PPInvoice.Modified_Date;
                    else
                        this.ProviderDatePayout = PPInvoiceM.PPInvoice.PrograminDate;
                }
            }

            if (this.ProviderDatePayout == null)
            {
                if (PPInvoiceM.PPInvoice.INV_PPInvoice.Any())
                {
                    var CreditNote = PPInvoiceM.PPInvoice.INV_PPInvoice.Where(a => a.CN_PPInvoice.CreditNote).OrderBy(a => a.CN_PPInvoice.Created_Date).FirstOrDefault();
                    if(CreditNote!=null)
                        this.ProviderDatePayout = CreditNote.CN_PPInvoice.CN_PPInvoice.FirstOrDefault().CN_PPInvoice.Created_Date;
                
                }
            }

            this.FromPortalP = PPInvoiceM.PPInvoice.FromPortalP;
            this.InvoiceFileName = PPInvoiceM.PPInvoice.PPInvoiceFile.Select(s => new SelectListItem { Value = s.Id + "", Text = s.Name }).ToList();

            if (this.FromPortalP)
            {
                this.FromPortalP_URL = URL + PPInvoiceM.PPInvoice.ProviderRFC + "/";
                this.UserUpload = PPInvoiceM.PPInvoice.Provider.Name;
            }
            else
            {
                this.UserUpload = PPInvoiceM.PPInvoice.UserCreate.FullName;
            }
        }
        //Para notas de creidto ligadas manualmente a las POS
        public MonitoringReportPOEXItemVM(PPInvoiceOC PPInvoiceM, decimal QuantityTotalPO, decimal QuantityPOItem, int AmountPos, string URL = "")
        {

            if (PPInvoiceM.PPInvoice.Advance)
                this.TypeOperationOP = 13;
            else
                this.TypeOperationOP = (PPInvoiceM.PPInvoice.CreditNote ? 12 : 11);

            this.ExpenseGruop = PPInvoiceM.PPInvoice?.OperatingExpenseGroup?.Name;
            this.ExpenseGroupId = PPInvoiceM.PPInvoice.Cat_ExpenseGroupId_FK;
            var ExpenseOrder = PPInvoiceM.PPInvoice?.OperatingExpenseGroup?.Code;
            this.ExpenseGruopOrder = string.IsNullOrEmpty(ExpenseOrder) ? 0 : Convert.ToInt32(ExpenseOrder);

            this.Warehouse = PPInvoiceM.PurchaseOrder.Warehouse.Name;
            this.CustomerProvider = string.Format("{0} | {1}", PPInvoiceM.PPInvoice.Provider.Code, PPInvoiceM.PPInvoice.Provider.Name);
            this.UM = "$";
            this.Lote = "";

            this.Id_Operation = PPInvoiceM.PPInvoice.Id;
            this.FolioOperation = PPInvoiceM.PPInvoice.InvoiceFolio;


            this.RequiredDate = PPInvoiceM.PPInvoice.InvoiceDate;
            this.DeliveryDate = PPInvoiceM.PPInvoice.Created_Date;

            this.Currency = string.Format("{0}", PPInvoiceM.PPInvoice.Currency.Code);
            this.ExchangeRate = PPInvoiceM.PPInvoice.Rate;


            //this.UnitValue = ((PPInvoiceM.PPInvoice.Amount - PPInvoiceM.PPInvoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) + PPInvoiceM.PPInvoice.PPTaxs.Where(s => s.Retention).Sum(s => s.Total)) / (QuantityTotalPO == 0 ? 1 : QuantityTotalPO)) * QuantityPOItem;

            this.UnitValue = ((((PPInvoiceM.PPInvoice.CN_PPInvoice.Count==0? PPInvoiceM.Amount: PPInvoiceM.PPInvoice.Amount) / AmountPos) - (PPInvoiceM.PPInvoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) / AmountPos) + (PPInvoiceM.PPInvoice.PPTaxs.Where(s => s.Retention).Sum(s => s.Total) / AmountPos)) / ((QuantityTotalPO == 0 ? 1 : QuantityTotalPO))) * QuantityPOItem;

            if(PPInvoiceM.PPInvoice.CN_PPInvoice.Count ==0)
                this.UnitValue = PPInvoiceM.Amount;

            this.Amount = 0;
            this.UM_Warehouse = this.UM;
            this.SubTotal = this.UnitValue;
            this.TotalIVA = 0;// cfdi.Total - cfdi.SubTotal;
            this.Total = this.SubTotal;
            this.TotalIVA_MXN = 0m;// this.TotalIVA * this.ExchangeRate;
            this.SubTotal_MXN = this.SubTotal * this.ExchangeRate;
            this.TotalMNX = this.Total * this.ExchangeRate;
            this.UnitCostMNXKG = this.UnitValue * this.ExchangeRate;
            this.Total_UnitCostMXN = this.AmountTransfer * this.UnitCostMNXKG;
            this.TotalIVA_MXN = 0m;// this.TotalIVA * this.ExchangeRate;


            switch (this.TypeOperationOP)
            {
                case 11:
                    this.TypeOperation = string.Format("{0} {1} {2}", Resource.Invoice, Resource.Provider, PPInvoiceM.PPInvoice.Outbound == null ? "" : PPInvoiceM.PPInvoice.Outbound == true ? "Outbound" : "Inbound");
                    this.SubTotal_MXN = (PPInvoiceM.Expense_Amount * QuantityPOItem) * -1;
                    this.TotalMNX = (PPInvoiceM.Expense_Amount * QuantityPOItem * this.ExchangeRate) * -1;
                    this.UnitCostMNXKG = (PPInvoiceM.Expense_Amount * this.ExchangeRate) * -1;
                    this.Total_UnitCostMXN = (PPInvoiceM.Expense_Amount * QuantityPOItem * this.ExchangeRate) * -1;
                    break;
                case 12:
                    CultureInfo ci = new CultureInfo("es-MX");
                    TextInfo textInfo = ci.TextInfo;

                    this.TypeOperation = textInfo.ToTitleCase(string.Format("{0} {1}", Resource.CreditNote, Resource.Expenses));
                    break;
                case 13:
                    decimal Balance = PPInvoiceM.PPInvoice.PPInvoiceAdv_ADV.Sum(s => s.Amount * s.ExchangeRate);
                    this.TypeOperation = string.Format("{0} {1}", Resource.Invoice, Resource.Advance);
                    if (Math.Round(Balance) >= PPInvoiceM.PPInvoice.Amount)
                    {
                        this.SubTotal_MXN = 0;
                        this.TotalMNX = 0;
                        this.UnitCostMNXKG = 0;
                        this.Total_UnitCostMXN = 0;
                    }
                    this.SubTotal_MXN *= -1;
                    this.TotalMNX *= -1;
                    this.UnitCostMNXKG *= -1;
                    this.Total_UnitCostMXN *= -1;
                    break;

            }

            this.InvoiceP_Complement = PPInvoiceM.PPInvoice.Complement;

            var dataPayP = PPInvoiceM.PPInvoice.PPTransactionInvoice.Where(a => a.BankTransaction != null);

            if (dataPayP != null && dataPayP.Count() > 0)
            {
                var pagos = dataPayP.Where(a => a.BankTransaction.Date_Bank != null);
                if (pagos != null && pagos.Count() > 0)
                {
                    var FirtsPay = pagos.OrderByDescending(a => a.BankTransaction.Date_Bank).FirstOrDefault();
                    if (FirtsPay != null)
                        this.ProviderDatePayout = FirtsPay.BankTransaction.Date_Bank;
                }

            }
            else
            {
                if (PPInvoiceM.PPInvoice.PP_InvoiceStatusID_FK == 5)//estatus 5=>Pagada
                {
                    this.ProviderDatePayout = PPInvoiceM.PPInvoice.PrograminDate;
                }
            }

            this.FromPortalP = PPInvoiceM.PPInvoice.FromPortalP;
            this.InvoiceFileName = PPInvoiceM.PPInvoice.PPInvoiceFile.Select(s => new SelectListItem { Value = s.Id + "", Text = s.Name }).ToList();

            if (this.FromPortalP)
            {
                this.FromPortalP_URL = URL + PPInvoiceM.PPInvoice.ProviderRFC + "/";
                this.UserUpload = PPInvoiceM.PPInvoice.Provider.Name;
            }
            else
            {
                this.UserUpload = PPInvoiceM.PPInvoice.UserCreate.FullName;
            }
        }

        public MonitoringReportPOEXItemVM(PPInvoicePIK PPInvoiceM, decimal QuantityTotalPO, decimal QuantityPOItem, string URL = "")
        {

            if (PPInvoiceM.PPInvoice.Advance)
                this.TypeOperationOP = 13;
            else
                this.TypeOperationOP = (PPInvoiceM.PPInvoice.CreditNote ? 12 : 11);


            this.Warehouse = PPInvoiceM.PickingList.Sale.PurchaseOrder_Ref == null ? "" : PPInvoiceM.PickingList.Sale.PurchaseOrder_Ref.Warehouse.Name;
            this.CustomerProvider = string.Format("{0} | {1}", PPInvoiceM.PPInvoice.Provider.Code, PPInvoiceM.PPInvoice.Provider.Name);
            this.UM = "$";
            this.Lote = "";

            this.Id_Operation = PPInvoiceM.PPInvoice.Id;
            this.FolioOperation = PPInvoiceM.PPInvoice.InvoiceFolio;


            this.RequiredDate = PPInvoiceM.PPInvoice.InvoiceDate;
            this.DeliveryDate = PPInvoiceM.PPInvoice.Created_Date;

            this.Currency = string.Format("{0}", PPInvoiceM.PPInvoice.Currency.Code);
            this.ExchangeRate = PPInvoiceM.PPInvoice.Rate;

            this.UnitValue = ((PPInvoiceM.PPInvoice.Amount - PPInvoiceM.PPInvoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) + PPInvoiceM.PPInvoice.PPTaxs.Where(s => s.Retention).Sum(s => s.Total)) / (QuantityTotalPO == 0 ? 1 : QuantityTotalPO)) * QuantityPOItem;
            this.Amount = 0;
            this.UM_Warehouse = this.UM;
            this.SubTotal = (PPInvoiceM.PPInvoice.Amount - PPInvoiceM.PPInvoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) + PPInvoiceM.PPInvoice.PPTaxs.Where(s => s.Retention).Sum(s => s.Total));
            this.TotalIVA = PPInvoiceM.PPInvoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total);// cfdi.Total - cfdi.SubTotal;
            this.Total = PPInvoiceM.PPInvoice.Amount;
            this.TotalIVA_MXN = this.TotalIVA * this.ExchangeRate;
            this.SubTotal_MXN = this.SubTotal * this.ExchangeRate;
            this.TotalMNX = this.Total * this.ExchangeRate;
            this.UnitCostMNXKG = this.UnitValue * this.ExchangeRate;
            this.Total_UnitCostMXN = this.AmountTransfer * this.UnitCostMNXKG;


            switch (this.TypeOperationOP)
            {
                case 11:
                    this.TypeOperation = string.Format("{0} {1} {2}", Resource.Invoice, Resource.Provider, PPInvoiceM.PPInvoice.Outbound == null ? "" : PPInvoiceM.PPInvoice.Outbound == true ? "Outbound" : "Inbound");
                    this.SubTotal_MXN = (PPInvoiceM.Expense_Amount * QuantityPOItem) * -1;
                    this.TotalMNX = (PPInvoiceM.Expense_Amount * QuantityPOItem * this.ExchangeRate) * -1;
                    this.UnitCostMNXKG = (PPInvoiceM.Expense_Amount * this.ExchangeRate) * -1;
                    this.Total_UnitCostMXN = (PPInvoiceM.Expense_Amount * QuantityPOItem * this.ExchangeRate) * -1;
                    break;
                case 12:
                    CultureInfo ci = new CultureInfo("es-MX");
                    TextInfo textInfo = ci.TextInfo;
                    this.TypeOperation = textInfo.ToTitleCase(string.Format("{0} {1}", Resource.CreditNote, Resource.Expenses));
                    break;
                case 13:
                    this.TypeOperation = string.Format("{0} {1}", Resource.Invoice, Resource.Advance);
                    this.SubTotal_MXN *= -1;
                    this.TotalMNX *= -1;
                    this.UnitCostMNXKG *= -1;
                    this.Total_UnitCostMXN *= -1;
                    break;

            }

            this.InvoiceP_Complement = PPInvoiceM.PPInvoice.Complement;

            var dataPayP = PPInvoiceM.PPInvoice.PPTransactionInvoice.Where(a => a.BankTransaction != null);

            if (dataPayP != null && dataPayP.Count() > 0)
            {
                var pagos = dataPayP.Where(a => a.BankTransaction.Date_Bank != null);
                if (pagos != null && pagos.Count() > 0)
                {
                    var FirtsPay = pagos.OrderByDescending(a => a.BankTransaction.Date_Bank).FirstOrDefault();
                    if (FirtsPay != null)
                        this.ProviderDatePayout = FirtsPay.BankTransaction.Date_Bank;
                }

            }
            else
            {
                if (PPInvoiceM.PPInvoice.PP_InvoiceStatusID_FK == 5)//estatus 5=>Pagada
                {
                    this.ProviderDatePayout = PPInvoiceM.PPInvoice.PrograminDate;
                }
            }

            this.FromPortalP = PPInvoiceM.PPInvoice.FromPortalP;
            this.InvoiceFileName = PPInvoiceM.PPInvoice.PPInvoiceFile.Select(s => new SelectListItem { Value = s.Id + "", Text = s.Name }).ToList();

            if (this.FromPortalP)
            {
                this.FromPortalP_URL = URL + PPInvoiceM.PPInvoice.ProviderRFC + "/";
                this.UserUpload = PPInvoiceM.PPInvoice.Provider.Name;
            }
            else
            {
                this.UserUpload = PPInvoiceM.PPInvoice.UserCreate.FullName;
            }
        }

        public MonitoringReportPOEXItemVM(PPInvoiceWAR PPInvoiceM, decimal QuantityTotalPO, decimal QuantityPOItem, string URL = "", int? ArticleId = 0)
        {

            if (PPInvoiceM.PPInvoice.Advance)
                this.TypeOperationOP = 13;
            else
                this.TypeOperationOP = (PPInvoiceM.PPInvoice.CreditNote ? 12 : 11);


            this.Warehouse = PPInvoiceM.PurchaseOrder.Warehouse.Name;
            this.CustomerProvider = string.Format("{0} | {1}", PPInvoiceM.PPInvoice.Provider.Code, PPInvoiceM.PPInvoice.Provider.Name);
            this.UM = "$";
            this.Lote = "";

            this.Id_Operation = PPInvoiceM.PPInvoice.Id;
            this.FolioOperation = PPInvoiceM.PPInvoice.InvoiceFolio;

            this.ExpenseGruop = PPInvoiceM.PPInvoice?.OperatingExpenseGroup?.Name;
            this.ExpenseGroupId = PPInvoiceM.PPInvoice.Cat_ExpenseGroupId_FK;

            var ExpenseOrder = PPInvoiceM.PPInvoice?.OperatingExpenseGroup?.Code;
            this.ExpenseGruopOrder = string.IsNullOrEmpty(ExpenseOrder) ? 0 : Convert.ToInt32(ExpenseOrder);

            this.RequiredDate = PPInvoiceM.PPInvoice.InvoiceDate;
            this.DeliveryDate = PPInvoiceM.PPInvoice.Created_Date;

            this.Currency = "MXN";//string.Format("{0}", PPInvoice.PPInvoice.Currency.Code);
            this.ExchangeRate = 1;//PPInvoice.PPInvoice.Rate;

            this.UnitValue = (PPInvoiceM.PPInvoice.Amount - PPInvoiceM.PPInvoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) + PPInvoiceM.PPInvoice.PPTaxs.Where(s => s.Retention).Sum(s => s.Total));
            this.Amount = 0;
            this.UM_Warehouse = this.UM;
            this.SubTotal = this.UnitValue;
            this.TotalIVA = 0;// cfdi.Total - cfdi.SubTotal;
            this.Total = this.SubTotal;
            this.TotalIVA_MXN = 0m;// this.TotalIVA * this.ExchangeRate;
            this.SubTotal_MXN = this.SubTotal * this.ExchangeRate;
            this.TotalMNX = this.Total * this.ExchangeRate;
            this.UnitCostMNXKG = this.UnitValue * this.ExchangeRate;
            this.Total_UnitCostMXN = this.AmountTransfer * this.UnitCostMNXKG;
            this.TotalIVA_MXN = 0m;// this.TotalIVA * this.ExchangeRate;

            decimal KG_Day = PPInvoiceM.PPInvoice.PPInvoiceWAR.Where(w => w.CaT_ArticleId_FK == ArticleId && w.PO_PurchaseOrderId_FK == PPInvoiceM.PO_PurchaseOrderId_FK).Sum(s => s.KG_Day);
            switch (this.TypeOperationOP)
            {
                case 11:
                    this.TypeOperation = string.Format("{0} {1} {2}", Resource.Invoice, Resource.Provider, PPInvoiceM.PPInvoice.Outbound == null ? "" : PPInvoiceM.PPInvoice.Outbound == true ? "Outbound" : "Inbound");
                    this.SubTotal_MXN = (PPInvoiceM.Expense_Amount * KG_Day) * -1;
                    this.TotalMNX = (PPInvoiceM.Expense_Amount * KG_Day) * -1;
                    this.UnitCostMNXKG = (PPInvoiceM.Expense_Amount) * -1;
                    this.Total_UnitCostMXN = (PPInvoiceM.Expense_Amount * KG_Day) * -1;
                    break;
                case 12:
                    CultureInfo ci = new CultureInfo("es-MX");
                    TextInfo textInfo = ci.TextInfo;
                    this.TypeOperation = textInfo.ToTitleCase(string.Format("{0} {1}", Resource.CreditNote, Resource.Expenses));
                    break;
                case 13:
                    decimal Balance = PPInvoiceM.PPInvoice.PPInvoiceAdv_ADV.Sum(s => s.Amount * s.ExchangeRate);
                    this.TypeOperation = string.Format("{0} {1}", Resource.Invoice, Resource.Advance);
                    if (Math.Round(Balance) >= PPInvoiceM.PPInvoice.Amount)
                    {
                        this.SubTotal_MXN = 0;
                        this.TotalMNX = 0;
                        this.UnitCostMNXKG = 0;
                        this.Total_UnitCostMXN = 0;
                    }
                    this.SubTotal_MXN *= -1;
                    this.TotalMNX *= -1;
                    this.UnitCostMNXKG *= -1;
                    this.Total_UnitCostMXN *= -1;
                    break;

            }

            this.InvoiceP_Complement = PPInvoiceM.PPInvoice.Complement;

            var dataPayP = PPInvoiceM.PPInvoice.PPTransactionInvoice.Where(a => a.BankTransaction != null);

            if (dataPayP != null && dataPayP.Count() > 0)
            {
                var pagos = dataPayP.Where(a => a.BankTransaction.Date_Bank != null);
                if (pagos != null && pagos.Count() > 0)
                {
                    var FirtsPay = pagos.OrderByDescending(a => a.BankTransaction.Date_Bank).FirstOrDefault();
                    if (FirtsPay != null)
                        this.ProviderDatePayout = FirtsPay.BankTransaction.Date_Bank;
                }

            }
            else
            {
                if (PPInvoiceM.PPInvoice.PP_InvoiceStatusID_FK == 5)//estatus 5=>Pagada
                {
                    this.ProviderDatePayout = PPInvoiceM.PPInvoice.PrograminDate;
                }
            }

            this.FromPortalP = PPInvoiceM.PPInvoice.FromPortalP;
            this.InvoiceFileName = PPInvoiceM.PPInvoice.PPInvoiceFile.Select(s => new SelectListItem { Value = s.Id + "", Text = s.Name }).ToList();

            if (this.FromPortalP)
            {
                this.FromPortalP_URL = URL + PPInvoiceM.PPInvoice.ProviderRFC + "/";
                this.UserUpload = PPInvoiceM.PPInvoice.Provider.Name;
            }
            else
            {
                this.UserUpload = PPInvoiceM.PPInvoice.UserCreate.FullName;
            }
        }



        //Ajutes
        public MonitoringReportPOEXItemVM(Model.TransformationMaterialItemLot Adjust)
        {
            this.Warehouse = Adjust.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name;
            this.TypeOperationOP = 14;

            this.CustomerProvider = "";
            this.UM = Adjust.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code;
            this.Lote = Adjust.Warehouse_LotItem.Warehouse_Lot.Lot+"";
             
            this.Id_Operation = Adjust.Id;
            this.FolioOperation = string.Format("{0}{1}", Adjust.TransformationMaterialItem.TransformationMaterial.Company.CompanyStartFolio.PrefixConvertMP, Adjust.TransformationMaterialItem.TransformationMaterial.Folio);

            this.RequiredDate = Adjust.Created_Date;
            this.DeliveryDate = Adjust.Created_Date;

            this.Currency = "MXN";
            this.ExchangeRate = 1;

            this.TypeOperation = string.Format("{0}", Resource.ConvertMP);
            this.UnitValue = Adjust.Warehouse_LotItem.Warehouse_Lot.UnitCost;
             
            this.SubTotal = Adjust.Quantity * this.UnitValue;
            this.Total = this.SubTotal;
            this.SubTotal_MXN = this.SubTotal;
            this.TotalMNX = this.Total;
            this.ExchangeRate = 1; 

            this.Amount = Adjust.Quantity * -1;
            this.Amount_Warehouse = this.Amount;
            this.UM_Warehouse = this.UM;
            this.UnitCostMNXKG = UnitCostMNXKG;
            this.Total_UnitCostMXN = this.Amount_Warehouse * this.UnitCostMNXKG;
             
            this.TotalIVA_MXN = 0m;
            this.SubTotal_MXN = 0m;
            this.TotalMNX = 0m;
            this.UnitCostMNXKG = 0;
            this.Total_UnitCostMXN = 0;
        }
    }
}