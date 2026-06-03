//using ExcelDataReader;
using ITNS.ERP.Data;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Synchronizer.Reports.ViewModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Reflection;
using ITNS.ERP.Synchronizer.Reports.ViewModels.ledger;
using ITNS.ERP.Synchronizer.Reports.ViewModels.Dasboard;
using ITNS.ERP.Synchronizer.Reports.ViewModels.Warehouse;
using ITNS.ERP.Synchronizer.Reports.ViewModels.Invoices;
using ITNS.ERP.Synchronizer.Reports.ViewModels.Invoices.Reports;
using ITNS.ERP.Synchronizer.Reports.ViewModels.Sales;
using Newtonsoft.Json;
using ITNS.ERP.Synchronizer.Reports.ViewModels.ModelHotspot;
using System.Threading.Tasks;
using System.Net.Http;

namespace ITNS.ERP.Synchronizer.Reports
{
    public  class Program
    {
        public static readonly int CompanyId=1;//solo funciona para LMX
        
        private static string FilesLocation;

        static void Main(string[] args)
        {

            Console.WriteLine("iniciando sincronizacion de reportes....");
            Configuration ConfigApp = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);

            string FileLoc = ConfigApp.AppSettings.Settings["FilesLocation"].Value;
            FilesLocation = FileLoc;

            if (string.IsNullOrEmpty(FileLoc))
            {
                Utilities.AddLog2("Sync Reports: No fue posible leer el archivo de configuracion");
                return;
            }

            if (!System.IO.Directory.Exists(FileLoc))
                System.IO.Directory.CreateDirectory(FileLoc);


            //GetSaleReport();
            /*GetLedger();*/
            ////InventoryDetail();
            //GetDasboardPurchaseOrder_OCItem();

            //GetRuteoReport();

            //GetHistoricInvoices();
            ////GetCustomers();

            //GetSales();
            //GetCXC();

            /////GetInvoiceiItemSpecificCostLot();


            //GetOrdenPerItem();

        }

        public static void GetSaleReport()
        {
            DateTime DateStart = new DateTime(2020,08, 01);//new DateTime(DateTime.Now.Year, 01, 01); //
            DateTime DateEnd =  DateTime.Now;//DateStart.AddMonths(1).AddDays(-1);
            

            ERPContext _Context = new ERPContext();
            
                IEnumerable<CFDI_Invoice> InvoicesData =
                                            _Context.CFDI_Invoice.Where(a =>
                                                                            a.Created_Date >= DateStart &&
                                                                            a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                                            a.Cat_CompanyId_FK == CompanyId &&
                                                                              a.Cat_SAT_TypeDocumentId_FK == 1 &&
                                                 a.Cat_TypeInvoiceId_FK != 4 &&
                                                 (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)).OrderByDescending(a => a.Folio);

            Currency USD_exchange = _Context.Currency.Where(a => a.Id == 2).FirstOrDefault();
            

            if (InvoicesData != null)
                {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Invoice, typeof(string));
                DT.Columns.Add(Resource.PurchaseOrder, typeof(string));
                DT.Columns.Add(Resource.Date + " " + Resource.Sale, typeof(DateTime));
                DT.Columns.Add(Resource.DueDate + " " + Resource.Invoice, typeof(DateTime));
                DT.Columns.Add(Resource.Date + " " + Resource.Pay, typeof(DateTime));
                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add(Resource.Lot, typeof(string));
                DT.Columns.Add(Resource.Code, typeof(string));
                DT.Columns.Add(Resource.Article, typeof(string));
                DT.Columns.Add(Resource.Group, typeof(string));
                DT.Columns.Add(Resource.Subgroup, typeof(string));
                DT.Columns.Add(Resource.Brand, typeof(string));
                DT.Columns.Add(Resource.Customer, typeof(string));
                DT.Columns.Add(Resource.City, typeof(string));
                DT.Columns.Add(Resource.State, typeof(string));
                DT.Columns.Add(Resource.Seller, typeof(string));
                DT.Columns.Add(Resource.Quantity, typeof(decimal));
                DT.Columns.Add(Resource.Currency, typeof(string));
                DT.Columns.Add(Resource.ExchangeRate, typeof(decimal));
                DT.Columns.Add(Resource.UnitPrice, typeof(decimal));
                DT.Columns.Add(Resource.Subtotal, typeof(decimal));
                DT.Columns.Add(Resource.Subtotal + " MXN", typeof(decimal));
                DT.Columns.Add(Resource.SpecificCost, typeof(decimal));
                DT.Columns.Add(Resource.OtherExpenses, typeof(decimal));
                DT.Columns.Add(Resource.Utility, typeof(decimal));
                DT.Columns.Add(Resource.Utility + " %", typeof(decimal));
                DT.Columns.Add(Resource.Sale + " " + Resource.PurchaseOrder + " %", typeof(decimal));



                List<KPI_SaleDetail> lst = new List<KPI_SaleDetail>();

                foreach (var item in InvoicesData)
                  lst.Add( Load_KPI_SaleDetail(item,USD_exchange,DateEnd));

                foreach (var item in lst.SelectMany(s => s.Margen))
                {
                    DT.Rows.Add(
                   item.Invoice,
                   item.PurchaseOrder,
                   item.SaleDate,
                   item.InvoiceDueDate,
                   item.BankDate,
                   item.Status,
                   item.Lote,
                   item.ArticleCode,
                   item.ArticleName,
                   item.Group,
                   item.SubGroup,
                   item.Brand,

                   item.CustumerName,
                   item.City,
                   item.State,
                   item.pusherName,

                   item.Qty,
                   item.CurrencyCode,
                   item.ExchangeRate,
                   item.UnitCost,
                   item.Total,
                   item.TotalMXN,
                   item.SpecificCost,
                   item.Expense,
                   item.Utility,
                   item.UtilityPercentage,
                   lst.Where(a=>a.Invoice==item.Invoice).FirstOrDefault().Direct_POR

                   );


                }



                string FileName = "Current_Year";//string.Format("{0}_{1}_{2}", Resource.Invoices, filters.DateStart.ToString("yyyy_MM_dd"), filters.DateEnd.ToString("yyyy_MM_dd"));
                var FileBytes =Utilities. DataTableToExcel(DT, FileName, true);

                if (FileBytes != null)
                {
                    try
                    {
                        File.WriteAllBytes(FilesLocation+@"\DetalleKPI_ventas.xlsx", FileBytes);
                    }
                    catch (Exception e)
                    {

                        
                    }
                    
                }
            }
            //}



        }

        private static void GetLedger()
        {
            Console.WriteLine("Empieza la sincronizacion del ledger....");


            List<LedgerVM> Lst_Data = new List<LedgerVM>();

            DateTime DateStart = new DateTime(2020, 08, 01);
            DateTime DateEnd = DateTime.Now;



            ERPContext _Context = new ERPContext();

            IEnumerable<PurchaseOrder> PO_Data = _Context.PurchaseOrder.Where(a => a.Created_Date >= DateStart
                       && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                       && a.Cat_CompanyId_FK == CompanyId
                       && a.Sys_PurchaseStatusId_FK==24
                       //&& a.Id==3461
                       && a.PO_External).OrderBy(a => a.Folio);

            string LabelProviderInvoice= string.Format("{0} {1} ", Resource.Invoice, Resource.Provider); 
            foreach (PurchaseOrder item in PO_Data.AsParallel())
            {
                int UM_id_Base = item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK;
                int UM_Id_Final = item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK;
                
                decimal UM = _Context.UnitOfMeasureConversion.Where(a => a.UM_Base_UnitOfMeasureId_FK == UM_id_Base && a.UM_Convert_UnitOfMeasureId_FK == UM_Id_Final).FirstOrDefault().Equivalent;
                //_UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK)

                Lst_Data.Add(new LedgerVM(item, UM, null, "", true));
            }
            
            
            if(Lst_Data!=null&& Lst_Data.Count > 0)
            {
                DataTable DT_Ledger = new DataTable();

                DT_Ledger.Columns.Add(Resource.PO, typeof(string));
                DT_Ledger.Columns.Add(Resource.Article, typeof(string));
                DT_Ledger.Columns.Add(Resource.Operation, typeof(string));
                DT_Ledger.Columns.Add(Resource.Folio  , typeof(string));
                DT_Ledger.Columns.Add(Resource.TypeInvoice, typeof(string));
                DT_Ledger.Columns.Add(string.Format("{0}/{1}",Resource.Customer, Resource.Provider), typeof(string));
                DT_Ledger.Columns.Add(Resource.Date, typeof(DateTime));
                DT_Ledger.Columns.Add(Resource.Currency, typeof(string));
                DT_Ledger.Columns.Add(Resource.UnitValue, typeof(decimal));
                DT_Ledger.Columns.Add(Resource.Subtotal, typeof(decimal));
                DT_Ledger.Columns.Add(Resource.Tax, typeof(decimal));
                DT_Ledger.Columns.Add(Resource.Total, typeof(decimal));
                DT_Ledger.Columns.Add(Resource.ExchangeRate, typeof(decimal));
                DT_Ledger.Columns.Add(string.Format("{0} MXN", Resource.Subtotal), typeof(decimal));
                DT_Ledger.Columns.Add(string.Format("{0} MXN", Resource.Tax), typeof(decimal));
                DT_Ledger.Columns.Add(string.Format("{0} MXN", Resource.Total), typeof(decimal));

                //DataTable DT_OnlyOtherExpenses = DT_Ledger;

                DataTable DT_OnlyOtherExpenses = new DataTable();

                DT_OnlyOtherExpenses.Columns.Add(Resource.PO, typeof(string));
                DT_OnlyOtherExpenses.Columns.Add(Resource.Article, typeof(string));
                DT_OnlyOtherExpenses.Columns.Add(Resource.Operation, typeof(string));
                DT_OnlyOtherExpenses.Columns.Add(Resource.Folio, typeof(string));
                DT_OnlyOtherExpenses.Columns.Add(Resource.TypeInvoice, typeof(string));
                DT_OnlyOtherExpenses.Columns.Add(string.Format("{0}/{1}", Resource.Customer, Resource.Provider), typeof(string));
                DT_OnlyOtherExpenses.Columns.Add(Resource.Date, typeof(DateTime));
                DT_OnlyOtherExpenses.Columns.Add(Resource.Currency, typeof(string));
                DT_OnlyOtherExpenses.Columns.Add(Resource.UnitValue, typeof(decimal));
                DT_OnlyOtherExpenses.Columns.Add(Resource.Subtotal, typeof(decimal));
                DT_OnlyOtherExpenses.Columns.Add(Resource.Tax, typeof(decimal));
                DT_OnlyOtherExpenses.Columns.Add(Resource.Total, typeof(decimal));
                DT_OnlyOtherExpenses.Columns.Add(Resource.ExchangeRate, typeof(decimal));
                DT_OnlyOtherExpenses.Columns.Add(string.Format("{0} MXN", Resource.Subtotal), typeof(decimal));
                DT_OnlyOtherExpenses.Columns.Add(string.Format("{0} MXN", Resource.Tax), typeof(decimal));
                DT_OnlyOtherExpenses.Columns.Add(string.Format("{0} MXN", Resource.Total), typeof(decimal));



                DataTable DT_LedgerSimplifiedFortSellers = new DataTable();

                DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Status, typeof(string));
                DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Folio, typeof(string));
                DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} PO", Resource.Date), typeof(DateTime));
                DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Provider, typeof(string));
                DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Article, typeof(string));
                DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Group, typeof(string));
                DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Brand, typeof(string));
                DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.BuyerInitials, typeof(string));
                DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} PO", Resource.ExchangeRate), typeof(decimal));
                DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} {1}", Resource.ExchangeRate,Resource.Invoice), typeof(decimal));
                DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.UnitCost, typeof(decimal));
                DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} KG MXN", Resource.AdditionalCosts), typeof(decimal));
                DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} KG MXN", Resource.TotalCost), typeof(decimal));
                DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("KG {0}", Resource.Bought), typeof(decimal));
                DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("KG {0}", Resource.Sold), typeof(decimal));
                DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Utility, typeof(decimal));
                DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0}/KG MXN", Resource.Utility), typeof(decimal));
                DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} MXN", Resource.EstimatedProfit), typeof(decimal));
                DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Comments, typeof(string));
                DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.ClosingDate, typeof(string));
                DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.AdvanceInvoice, typeof(string));

                try
                {

                    foreach (var item in Lst_Data)
                    {

                        foreach (var PoItem in item.LegderItems.OrderBy(a => a.ArticleId))
                        {
                            if (PoItem == null)
                                continue;

                            if (PoItem.Items == null)
                                continue;
                            //Facturas(documentos cfdi)
                            List<int> CFDI_key = new List<int>() { 2, 3, 4, 6, 7, 8 };

                            var Cfdis = PoItem.Items.Where(a => CFDI_key.Contains(a.TypeOperationOP));

                            //Facturas proveedor
                            var CfdisP = PoItem.Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 9);


                            //Facturas de anticipo
                            var CfdisAdvance = PoItem.Items.Where(a => a.TypeOperationOP == 13).ToList();




                            decimal Amount_Warehouse = PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse);
                            decimal PendingReceivable = PoItem.PendingReceivable;// Cfdis.Sum(a => a.Charged);
                            decimal QuantitySold = PoItem.QuantitySold;// PoItem.AmountWarehouse - (PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse));
                            bool ClosePO = false;
                            string StatustLedger_Txt = "";
                            int StatusLedger = item.StatusLedger;

                            #region Ledger simplified for sellers

                            decimal OtherCost = CfdisP.Sum(a => a.TotalMNX);// / itemPo.Amount;

                            // if (OtherCost < 0) se quita por indicaciones de Jorg

                            OtherCost *= -1;
                            OtherCost /= PoItem.AmountKG;

                            string _cfdisAdvanced = "";
                            switch (StatusLedger)
                            {
                                case 100://1
                                    StatustLedger_Txt = Resource.Operation;
                                    break;
                                case 101://2
                                    StatustLedger_Txt = Resource.Sold;
                                    break;
                                case 102:
                                    StatustLedger_Txt = Resource.ReadyToClose;
                                    break;
                                case 103:
                                    StatustLedger_Txt = Resource.Authorized;
                                    break;
                                case 104:
                                    StatustLedger_Txt = Resource.AuthorizationDenied;
                                    break;
                                case 105:
                                    StatustLedger_Txt = Resource.Closed;

                                    break;
                            }


                            CfdisAdvance?.ForEach(a => _cfdisAdvanced += string.Format("{0} {1:c2}", a.FolioOperation, a.TotalMNX));



                            DT_LedgerSimplifiedFortSellers.Rows.Add(
                                StatustLedger_Txt,
                                item.PrefixFolio,
                                item.CreateDate,
                                item.Provider,
                                PoItem.Article,
                                PoItem.Group,
                                PoItem.Brand,
                                PoItem.BuyerInitials,
                                item.ExchangeRatePO,
                                item.ExchangeRateInvoicePP,
                                PoItem.UnitCostMNXKG,
                                OtherCost,
                                OtherCost + PoItem.UnitCostMNXKG,
                                PoItem.AmountWarehouse,
                                QuantitySold,
                                PoItem.ProfitPertsentage,
                                PoItem.ProfitKG,
                                PoItem.EstimatedProfit,
                                item.CommentsReject,
                                item.DateClosePO,
                                _cfdisAdvanced
                                //CfdisAdvance
                                );
                            #endregion



                            foreach (var cfdi in Cfdis)
                            {
                                string TypeInvoice = "";

                                if (cfdi.TypeOperation.Contains(LabelProviderInvoice))
                                    TypeInvoice= cfdi.TypeOperation.Replace(LabelProviderInvoice, "");
                                
                                

                                DT_Ledger.Rows.Add(
                                    item.PrefixFolio,
                                    PoItem.Article,
                                        string.IsNullOrEmpty(TypeInvoice) ? cfdi.TypeOperation : LabelProviderInvoice,
                                //cfdi.TypeOperation,
                                cfdi.FolioOperation,
                                TypeInvoice,
                                 cfdi.CustomerProvider,
                                 cfdi.DeliveryDate,
                                 cfdi.Currency, cfdi.UnitValue, cfdi.SubTotal, cfdi.TotalIVA, cfdi.Total,
                                cfdi.ExchangeRate, cfdi.SubTotal_MXN, cfdi.TotalIVA_MXN, cfdi.TotalMNX);

                            }

                            DT_Ledger.Rows.Add(
                                item.PrefixFolio,
                                PoItem.Article,
                           Resource.PurchaseOrder,
                           item.Folio,
                           "",
                            item.Provider,
                            item.DeliveryDate,
                            item.Currency, PoItem.UnitValue, PoItem.Subtotal, PoItem.TotalIVA, PoItem.Total,
                           item.ExchangeRate, PoItem.SubtotalMXN, PoItem.TotalIVA_MXN, PoItem.TotalMXN);

                            foreach (var cfdi in CfdisAdvance)
                            {
                                string TypeInvoice = "";

                                if (cfdi.TypeOperation.Contains(LabelProviderInvoice))
                                    TypeInvoice = cfdi.TypeOperation.Replace(LabelProviderInvoice, "");



                                DT_Ledger.Rows.Add(
                                    item.PrefixFolio,
                                    PoItem.Article,
                                        string.IsNullOrEmpty(TypeInvoice) ? cfdi.TypeOperation : LabelProviderInvoice,
                               //cfdi.TypeOperation,
                               cfdi.FolioOperation,
                               TypeInvoice,
                               ///(cfdi.TypeInvoice ?? ""),
                                cfdi.CustomerProvider,
                                cfdi.DeliveryDate,
                                cfdi.Currency, cfdi.UnitValue, cfdi.SubTotal, cfdi.TotalIVA, cfdi.Total,
                               cfdi.ExchangeRate, cfdi.SubTotal_MXN, cfdi.TotalIVA_MXN, cfdi.TotalMNX);


                            }


                            foreach (var cfdi in CfdisP)
                            {
                                string TypeInvoice = "";

                                if (cfdi.TypeOperation.Contains(LabelProviderInvoice))
                                    TypeInvoice = cfdi.TypeOperation.Replace(LabelProviderInvoice, "");



                                DT_Ledger.Rows.Add(
                                    item.PrefixFolio,
                                    PoItem.Article,
                                    string.IsNullOrEmpty(TypeInvoice)? cfdi.TypeOperation:LabelProviderInvoice,
                              //cfdi.TypeOperation,
                              cfdi.FolioOperation,
                                       TypeInvoice,
                               ///(cfdi.TypeInvoice ?? ""),
                               cfdi.CustomerProvider,
                               cfdi.DeliveryDate,
                               cfdi.Currency, cfdi.UnitValue, cfdi.SubTotal, cfdi.TotalIVA, cfdi.Total,
                               cfdi.ExchangeRate, cfdi.SubTotal_MXN, cfdi.TotalIVA_MXN, cfdi.TotalMNX);



                            }

                            foreach (var cfdi in CfdisP)
                            {
                                string TypeInvoice = "";

                                if (cfdi.TypeOperation.Contains(LabelProviderInvoice))
                                    TypeInvoice = cfdi.TypeOperation.Replace(LabelProviderInvoice, "");



                                DT_OnlyOtherExpenses.Rows.Add(
                                        item.PrefixFolio,
                                   PoItem.Article,
                                    string.IsNullOrEmpty(TypeInvoice) ? cfdi.TypeOperation : LabelProviderInvoice,
                             //cfdi.TypeOperation,
                             cfdi.FolioOperation,
                                      TypeInvoice,
                              ///(cfdi.TypeInvoice ?? ""),
                              cfdi.CustomerProvider,
                              cfdi.DeliveryDate,
                              cfdi.Currency, cfdi.UnitValue, cfdi.SubTotal, cfdi.TotalIVA, cfdi.Total,
                              cfdi.ExchangeRate, cfdi.SubTotal_MXN, cfdi.TotalIVA_MXN, cfdi.TotalMNX);
                            }
                        }
                    }

                }
                catch (Exception e)
                {

                    Console.WriteLine("err" + e.Message);
                }

                

                
                List<Utilities.Data_DT_to_xlsx> Lst_Data_dts = new List<Utilities.Data_DT_to_xlsx>();

                
                Utilities.Data_DT_to_xlsx data_dt = new Utilities.Data_DT_to_xlsx() { 
                DT=DT_Ledger,
                SheetName="Ledger",
                WithColumnName=true
                };

                Utilities.Data_DT_to_xlsx data_dt1 = new Utilities.Data_DT_to_xlsx()
                {
                    DT = DT_OnlyOtherExpenses,
                    SheetName ="OtrosGastos",
                    WithColumnName = true
                };

                Lst_Data_dts.Add(data_dt);
                Lst_Data_dts.Add(data_dt1);
                var FileBytes=Utilities.DataTableToExcel(Lst_Data_dts);
                Console.WriteLine("Empieza la obtnecion de los bytes....");
                if (FileBytes != null)
                {
                    try
                    {
                        Console.WriteLine("Empieza la escritura de ledger_gastos en disco ...");
                        File.WriteAllBytes(FilesLocation+@"\ledger_gastos.xlsx", FileBytes);
                        Console.WriteLine("se creo ledger_gastos en disco ...");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("ocurrio un error la escritura ledger_gastos...");
                        Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de gastos "+e.Message);

                    }

                }

                var FileBytesLedgerSimplifiedFortSellers = Utilities.DataTableToExcel(DT_LedgerSimplifiedFortSellers, "Resumen_Ledger_ventas", true);
                try
                {
                    Console.WriteLine("Empieza la escritura de Resumen_Ledger_ventas en disco ...");
                    File.WriteAllBytes(FilesLocation + @"\Resumen_Ledger_ventas.xlsx", FileBytesLedgerSimplifiedFortSellers);
                    Console.WriteLine("se creo Resumen_Ledger_ventas en disco ...");
                }
                catch (Exception e)
                {
                    Console.WriteLine("ocurrio un error la escritura de Resumen_Ledger_ventas en disco ...");
                    Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de  Resumen_Ledger_ventas" + e.Message);
                }
            }

        }

        public static void GetDasboardPurchaseOrder_OCItem()
        {
            DateTime DateStart = new DateTime(2021, 01, 01);// DateTime.Now.AddMonths(-5);
            DateTime DateEnd = DateTime.Now;

            ERPContext _Context = new ERPContext();

            IEnumerable<PurchaseOrderItem> PO_Data = _Context.PurchaseOrderItem
                                                    .Where(a =>
                                                                a.PurchaseOrder.Created_Date >= DateStart &&
                                                                a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                                a.PurchaseOrder.Cat_CompanyId_FK == 1 &&//lmx 
                                                                a.PurchaseOrder.Sys_PurchaseStatusId_FK==24
                                                                );

            if (PO_Data == null)
                return;

            List<PurchaseOrderItemVM> lst_PO_item = new List<PurchaseOrderItemVM>();

            foreach (var item in PO_Data.AsParallel())
                lst_PO_item.Add(new PurchaseOrderItemVM(item));



            if (lst_PO_item.Count <= 0)
                return;

            #region OC_por_producto
            DataTable DT = new DataTable();

            DT.Columns.Add(Resource.Status, typeof(string));
            DT.Columns.Add(Resource.Folio, typeof(string));
            DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Request2), typeof(DateTime));
            DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Reception), typeof(DateTime));
            DT.Columns.Add(Resource.Provider, typeof(string));
            DT.Columns.Add(Resource.Group, typeof(string));
            DT.Columns.Add(Resource.Subgroup, typeof(string));
            DT.Columns.Add(Resource.Class, typeof(string));
            DT.Columns.Add(Resource.Code, typeof(string));
            DT.Columns.Add(Resource.Name, typeof(string));
            DT.Columns.Add(Resource.Brand, typeof(string));
            DT.Columns.Add(Resource.Buyer, typeof(string));
            DT.Columns.Add(Resource.UnitOfMeasureAbbreviated, typeof(string));
            DT.Columns.Add(Resource.Currency, typeof(string));
            DT.Columns.Add(Resource.ExchangeRate, typeof(decimal));
            DT.Columns.Add(Resource.Quantity, typeof(decimal));
            DT.Columns.Add(string.Format("{0} KG", Resource.Quantity), typeof(decimal));
            DT.Columns.Add(Resource.UnitCost, typeof(decimal));
            DT.Columns.Add(Resource.Subtotal, typeof(decimal));
            DT.Columns.Add(Resource.Total, typeof(decimal));
            DT.Columns.Add(string.Format("{0} MXN", Resource.UnitCost), typeof(decimal));
            DT.Columns.Add(string.Format("{0} MXN", Resource.Subtotal), typeof(decimal));
            DT.Columns.Add(Resource.Incoterm, typeof(string));
            DT.Columns.Add(Resource.City, typeof(string));

            foreach (var item in lst_PO_item)
            {
                string StatusRow = "";
                switch (item.StatusId)
                {
                    case 20:
                        StatusRow = Resource.Created;
                        break;
                    case 21:
                        StatusRow = string.Format("{0} 1", Resource.InAuthorization);
                        break;
                    case 22:
                        StatusRow = string.Format("{0} 2", Resource.InAuthorization);
                        break;
                    case 23:
                        StatusRow = string.Format("{0} 3", Resource.InAuthorization);
                        break;
                    case 24:
                        StatusRow = Resource.Authorized;
                        break;
                    case 25:
                        StatusRow = Resource.Rejected;
                        break;
                    case 26:
                        StatusRow = Resource.Cancelled;
                        break;
                }
                DT.Rows.Add(
                    StatusRow,
                    item.Folio,
                    item.RequiredDate,
                    item.ReceptionDate,
                    item.Provider,
                    item.Group,
                    item.SubGroup,
                    item.Class,
                    item.ArticleCode,
                    item.ArticleName,
                    item.Brand,
                    item.Buyer2,
                    item.UM,
                    item.Currency,
                    item.ExchangeRate,
                    item.Quantity,
                    item.QuantityKG,
                    item.UnitCost,
                    item.Subtotal,
                    item.Total,
                    item.UnitCostMXN,
                    item.SubtotalMXN,
                    item.Incoterm,
                    item.CityIncoterm
                    );
            }

            #endregion

            #region OC_por_Producto que aun no tiene fecha de recepcion
            DataTable DT_without_DateReception = new DataTable();

            DT_without_DateReception.Columns.Add(Resource.Status, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Folio, typeof(string));
            DT_without_DateReception.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Request2), typeof(DateTime));
            DT_without_DateReception.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Reception), typeof(DateTime));
            DT_without_DateReception.Columns.Add(Resource.Provider, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Group, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Subgroup, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Class, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Code, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Name, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Brand, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Buyer, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.UnitOfMeasureAbbreviated, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Currency, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.ExchangeRate, typeof(decimal));
            DT_without_DateReception.Columns.Add(Resource.Quantity, typeof(decimal));
            DT_without_DateReception.Columns.Add(string.Format("{0} KG", Resource.Quantity), typeof(decimal));
            DT_without_DateReception.Columns.Add(Resource.UnitCost, typeof(decimal));
            DT_without_DateReception.Columns.Add(Resource.Subtotal, typeof(decimal));
            DT_without_DateReception.Columns.Add(Resource.Total, typeof(decimal));
            DT_without_DateReception.Columns.Add(string.Format("{0} MXN", Resource.UnitCost), typeof(decimal));
            DT_without_DateReception.Columns.Add(string.Format("{0} MXN", Resource.Subtotal), typeof(decimal));
            DT_without_DateReception.Columns.Add(Resource.Incoterm, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.City, typeof(string));

            foreach (var item in lst_PO_item.Where(a=>a.ReceptionDate==null))
            {
                string StatusRow = "";
                switch (item.StatusId)
                {
                    case 20:
                        StatusRow = Resource.Created;
                        break;
                    case 21:
                        StatusRow = string.Format("{0} 1", Resource.InAuthorization);
                        break;
                    case 22:
                        StatusRow = string.Format("{0} 2", Resource.InAuthorization);
                        break;
                    case 23:
                        StatusRow = string.Format("{0} 3", Resource.InAuthorization);
                        break;
                    case 24:
                        StatusRow = Resource.Authorized;
                        break;
                    case 25:
                        StatusRow = Resource.Rejected;
                        break;
                    case 26:
                        StatusRow = Resource.Cancelled;
                        break;
                }
                DT_without_DateReception.Rows.Add(
                    StatusRow,
                    item.Folio,
                    item.RequiredDate,
                    item.ReceptionDate,
                    item.Provider,
                    item.Group,
                    item.SubGroup,
                    item.Class,
                    item.ArticleCode,
                    item.ArticleName,
                    item.Brand,
                    item.Buyer2,
                    item.UM,
                    item.Currency,
                    item.ExchangeRate,
                    item.Quantity,
                    item.QuantityKG,
                    item.UnitCost,
                    item.Subtotal,
                    item.Total,
                    item.UnitCostMXN,
                    item.SubtotalMXN,
                    item.Incoterm,
                    item.CityIncoterm
                    );
            }

            #endregion

            

            List<Utilities.Data_DT_to_xlsx> Lst_Data_dts = new List<Utilities.Data_DT_to_xlsx>
            {
                new Utilities.Data_DT_to_xlsx()
                {
                    DT = DT,
                    SheetName = "OC_Por_Producto",
                    WithColumnName = true
                },
                new Utilities.Data_DT_to_xlsx()
                {
                    DT=DT_without_DateReception,
                    SheetName="OC_No_Fechas_Recepcion",
                    WithColumnName=true
                }
            };
            var FileBytes = Utilities.DataTableToExcel(Lst_Data_dts);

            if (FileBytes != null)
            {
                try
                {
                    File.WriteAllBytes(FilesLocation + @"\OC_Por_Producto.xlsx", FileBytes);

                }
                catch (Exception e)
                {

                    Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de OC_por_producto " + e.Message);
                }

            }









        }
      
        public static void InventoryDetail()
        {
            try
            {
                ICollection<WarehouseLotVM> Result = new List<WarehouseLotVM>();

                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.Warehouse, typeof(string));
                dt.Columns.Add(Resource.Provider, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Code, Resource.Article), typeof(string));
                dt.Columns.Add(Resource.Article, typeof(string));
                dt.Columns.Add(Resource.Brand, typeof(string));
                dt.Columns.Add(Resource.Group, typeof(string));
                dt.Columns.Add(Resource.Subgroup, typeof(string));
                dt.Columns.Add(Resource.Class, typeof(string));
                dt.Columns.Add("UM", typeof(string));
                dt.Columns.Add(Resource.Id, typeof(string));
                dt.Columns.Add(Resource.Lot, typeof(string));
                dt.Columns.Add(Resource.Consolidated, typeof(string));
                dt.Columns.Add(Resource.Shelf, typeof(string));
                dt.Columns.Add(Resource.PO, typeof(string));
                dt.Columns.Add(Resource.NoSerie, typeof(string));
                dt.Columns.Add(Resource.Reception, typeof(string));
                dt.Columns.Add(Resource.Date + " " + Resource.Reception, typeof(string));
                dt.Columns.Add(Resource.Days, typeof(string));
                dt.Columns.Add(Resource.Order, typeof(string));
                dt.Columns.Add(Resource.Planning, typeof(string));
                dt.Columns.Add(String.Format("{0} {1}", Resource.Planning, Resource.Date), typeof(string));
                dt.Columns.Add(String.Format("{0} # {1}", Resource.Planning, Resource.Days), typeof(string));

                dt.Columns.Add(string.Format("{0} {1}", Resource.Temporary, Resource.Import), typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Integration, Resource.Complete), typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.PackagingID, Resource.Date), typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Expiration, Resource.Date), typeof(string));
                dt.Columns.Add(Resource.Initial, typeof(decimal));
                dt.Columns.Add(Resource.Balance, typeof(decimal));
                dt.Columns.Add(Resource.Reserved, typeof(decimal));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Total, Resource.Quantity), typeof(decimal));
                dt.Columns.Add(string.Format("{0}", Resource.PalletContent), typeof(string));
                dt.Columns.Add(string.Format("{0}", Resource.UnitCost), typeof(decimal));
                dt.Columns.Add(string.Format("{0}", Resource.AverageCost), typeof(decimal));
                dt.Columns.Add(Resource.Subtotal, typeof(decimal));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Subtotal, Resource.UnitCost), typeof(decimal));

                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;
                ERPContext _Context = new ERPContext();

                var InventoryData = _Context.Warehouse_LotItem.Where(a => a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == 1
                && (
                    (a.CurrentQuantity > 0 && a.Warehouse_Reserved == null)
                       || (a.CurrentQuantity > 0 && a.Warehouse_Reserved != null)
                         || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                   )
                 && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)

                ).OrderBy(o => o.Warehouse_Lot.Lot).ToList();





                foreach (var item in InventoryData)
                {
                  
                    var _Item = new WarehouseLotVM(item);

                    if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId))
                    {
                        var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                        Item.CurrentQuantity += _Item.CurrentQuantity;
                        Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                        Item.Subtotal += _Item.Subtotal;
                    }
                    else
                        Result.Add(new WarehouseLotVM(item));


                }


                foreach(var _Data in Result)
                {
                    dt.Rows.Add(
                       _Data.Warehouse,
                       _Data.ProviderName,
                       _Data.ItemCode,
                       _Data.Article,
                       _Data.Brand,
                       _Data.Group,
                       _Data.SubGroup,
                       _Data.Class,
                       _Data.UnitOfMeasure,
                       string.Format("{0:n0}", _Data.Folio),
                       string.Format("{0:n0}", _Data.Lot),
                       string.Format("{0:n0}", _Data.ConsolidatedFolio),
                       _Data.Shelf,
                       _Data.PO,
                       _Data.NoSerie,
                       _Data.Reception,
                       _Data.ReceptionDate,
                       _Data.DaysPassed,
                       _Data.Order,
                       _Data.Planning,
                       string.Format("{0:yyyy-MM-dd}", _Data.PlanningDate),
                       _Data.PlanningDay,
                       (_Data.TemporaryImport ? Resource.Yes : Resource.No),
                       (_Data.IntegratedCost ? Resource.Yes : Resource.No),
                       string.Format("{0:yyyy-MM-dd}", _Data.PackingDate),
                       string.Format("{0:yyyy-MM-dd}", _Data.ExpireDate),
                       string.Format("{0:n6}", _Data.Quantity),
                       string.Format("{0:n6}", _Data.CurrentQuantity),
                       string.Format("{0:n6}", _Data.Reserved),
                       string.Format("{0:n6}", _Data.TotalCurrentQuantity),
                       _Data.PalletDescription,
                       string.Format("{0:n6}", _Data.UnitCost),
                       string.Format("{0:n6}", _Data.AverageCost),
                       string.Format("{0:n6}", _Data.AverageCost * _Data.TotalCurrentQuantity),
                       string.Format("{0:n6}", _Data.UnitCost * _Data.TotalCurrentQuantity)
                       );
                }


                string fileName = string.Format("{0}_{1}", Resource.Detail, Resource.Inventory);
                

                
                var FileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (FileBytes != null)
                {
                    try
                    {
                        File.WriteAllBytes(FilesLocation + @"\Detalle_Inventario.xlsx", FileBytes);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Sync Reports:Detalle_Inventario, Ocurrio un error al tratar de crear el archivo de xlsx " + e.Message);
                        Utilities.AddLog2("Sync Reports:Detalle_Inventario, Ocurrio un error al tratar de crear el archivo de xlsx " + e.Message);
                    }

                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Sync Reports:Detalle_Inventario, Ocurrio un error al tratar de parsear los datos " + e.Message);
                Utilities.AddLog2("Sync Reports:Detalle_Inventario, Ocurrio un error al tratar de parsear los datos " + e.Message);
            }
        }

        public static void GetRuteoReport()
        {
            DateTime DateStart = new DateTime(2022, 1, 01);//new DateTime(DateTime.Now.Year, 1, 01);//solicitado por jorg
            DateTime DateEnd = DateTime.Now;


            ERPContext _Context = new ERPContext();

            IEnumerable<SaleItem> InvoicesData =
                                        _Context.SaleItem.Where(a =>  a.Sale.ProgramLoadDate >= DateStart &&
                                                                        a.Sale.ProgramLoadDate < DbFunctions.AddDays(DateEnd, 1) &&
                                                                        a.Sale.Cat_CompanyId_FK == CompanyId &&
                                                                        a.Sale.SA_StatusId_FK != 7 ).Include(i=> i.PickingListItem.Select(s=> s.PickingListItemLot.Select(s2=> s2.Warehouse_LotItem.Warehouse_Lot))).OrderByDescending(a => a.Sale.Folio);

            Currency USD_exchange = _Context.Currency.Where(a => a.Id == 2).FirstOrDefault();


            if (InvoicesData != null)
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Programming, typeof(DateTime));
                DT.Columns.Add(Resource.Truck, typeof(string)); 
                DT.Columns.Add(Resource.Seller, typeof(string));
                DT.Columns.Add("TIF", typeof(string));
                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.Article, typeof(string));
                DT.Columns.Add(Resource.Description, typeof(string));
                DT.Columns.Add(Resource.TypeMovement, typeof(string));
                DT.Columns.Add(Resource.Lot, typeof(string));
                DT.Columns.Add(Resource.Sale, typeof(string));
                DT.Columns.Add(Resource.DateOf+" Pedido", typeof(string));
                DT.Columns.Add(Resource.Movement, typeof(decimal));
                DT.Columns.Add(Resource.Group, typeof(string));
                DT.Columns.Add(Resource.Customer, typeof(string));  


                List<KPI_SaleDetail> lst = new List<KPI_SaleDetail>(); 

                foreach (var item in InvoicesData)
                {
                    if (item.PickingListItem.Count != 0)
                    {
                        foreach (var item2 in item.PickingListItem)
                        {
                            foreach (var item3 in item2.PickingListItemLot)
                            {
                                DT.Rows.Add(
                                   item.Sale.ProgramLoadDate,
                                   item.Sale.IdentificacionVehicular.Name,
                                   item.Sale.User_Seller.FullName,
                                   item.Sale.Company.Name,
                                   item.Sale.Warehouse.Name,
                                   item.Article.Code,
                                   item.Article.Name,
                                   "PIC" + item2.PickingList.Folio,
                                   item3.Warehouse_LotItem.Warehouse_Lot.Lot,
                                   "OV" + item.Sale.Folio,
                                   item.Sale.CommitmentDate,
                                   item3.Quantity,
                                   item.Article.SubGroup.Group.Name,
                                   item.Sale.Customer.Name
                                   );
                            }
                        }
                    }
                    else
                    {
                        DT.Rows.Add(
                           item.Sale.ProgramLoadDate,
                           item.Sale.IdentificacionVehicular.Name,
                           item.Sale.User_Seller.FullName,
                           item.Sale.Company.Name,
                           item.Sale.Warehouse.Name,
                           item.Article.Code,
                           item.Article.Name,
                           "OV" + item.Sale.Folio,
                           "",
                           "OV" + item.Sale.Folio,
                           item.Sale.CommitmentDate,
                           item.Quantity,
                           item.Article.SubGroup.Group.Name,
                           item.Sale.Customer.Name
                           );

                    }
                }  
                string FileName = "Current_Year";//string.Format("{0}_{1}_{2}", Resource.Invoices, filters.DateStart.ToString("yyyy_MM_dd"), filters.DateEnd.ToString("yyyy_MM_dd"));
                var FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes != null)
                {
                    try
                    {
                        File.WriteAllBytes(FilesLocation + @"\ReporteDeRuteo.xlsx", FileBytes);
                    }
                    catch (Exception e)
                    {


                    }

                }
            }
            //}



        }

        private static void GetHistoricInvoices()
        {

            Console.WriteLine("Empieza la sincronizacion de Historico_facturas....");

            DateTime DateStart =  new DateTime(2020, 08, 01); 
            DateTime DateEnd = DateTime.Now;


            ERPContext _Context = new ERPContext();


            IEnumerable<CFDI_Invoice> InvoicesData =
                                        _Context.CFDI_Invoice.Where(a =>
                                                                        a.Created_Date >= DateStart 
                                                                        && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                                        && a.Cat_CompanyId_FK == CompanyId
                                                                        && a.Cat_SAT_TypeDocumentId_FK == 1 
                                                                        && a.Cat_SAT_TypeRelationId_FK == 6
                                                                        && a.Cat_TypeInvoiceId_FK == 1
                                                                        && ((a.Folio >= 1000 && (a.FromPortalC == false || a.FromPortalC == null)) || a.FromPortalC == true))
                                                                            .OrderByDescending(a => a.Folio)
                                                                            .Include(a => a.InvoiceRelationAP
                                                                            .Select(s => s.Invoice_NC));



            if (InvoicesData != null)
            {

                Console.WriteLine("Empieza el procesamiento de datos para Historico_facturas....");
                Currency MXN_exchange = _Context.Currency.Where(a => a.Id == 1).FirstOrDefault();
                Currency USD_exchange = _Context.Currency.Where(a => a.Id == 2).FirstOrDefault();

                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Origin, typeof(string));
                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add("Tiene NC", typeof(string));
                DT.Columns.Add("UUID", typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(Resource.Seller, typeof(string));
                DT.Columns.Add(Resource.BilledBy, typeof(string));
                DT.Columns.Add(Resource.Customer, typeof(string));
                DT.Columns.Add(Resource.ConsignedTo, typeof(string));
                DT.Columns.Add(Resource.BillingDate, typeof(DateTime));
                DT.Columns.Add(Resource.Currency, typeof(string));
                DT.Columns.Add(Resource.ExchangeRate, typeof(decimal));
                DT.Columns.Add(string.Format("{0} USD", Resource.Amount), typeof(decimal));
                DT.Columns.Add(string.Format("{0} MXN", Resource.Amount), typeof(decimal));
                DT.Columns.Add(Resource.PickingList, typeof(string));

                for (int i = 0; i < DT.Columns.Count; i++)
                    DT.Columns[i].AllowDBNull = true;

                try
                {
                    foreach (var item in InvoicesData)
                    {
                        InvoiceVM vm = new InvoiceVM(item);
                        string Status_text = "";
                        switch (vm.StatusID)
                        {
                            case 1:
                                Status_text = Resource.Pending2;
                                break;
                            case 2:
                                Status_text = Resource.Received;
                                break;
                            case 3:
                                Status_text = Resource.InvoiceWithCN;
                                break;
                            case 4:
                                Status_text = Resource.Programmed;
                                break;
                            case 5:
                                Status_text = Resource.Paidout;
                                break;
                            case 6:
                                Status_text = Resource.Partial;
                                break;
                            case 7:
                                Status_text = Resource.Applied;
                                break;
                            case 8:
                                Status_text = Resource.PreCancel;
                                break;
                            case 9:
                                Status_text = Resource.Cancelled;
                                break;
                            case 10:
                                Status_text = Resource.CanceledWithErrors;
                                break;
                            case 15:
                                Status_text = Resource.UnauthorizedCancellation;
                                break;

                        }

                        string FOliosPicking = "";

                        vm.Lst_items.GroupBy(a => new { a.FolioNomenclature, a.PickingListId }).Select(a => a.First()).ToList().ForEach(pick => {

                            FOliosPicking += (pick.FolioNomenclature != "" && pick.FolioNomenclature != null) ?
                                             string.Format("{0} ", pick.FolioNomenclature) : string.Empty;
                        });




                        DT.Rows.Add(
                                    (vm.FromPortalC ? "Portal Clientes" : "Azul"),
                                    Status_text,
                                    (vm.StatusID != 3 && vm.HaveAnyCN) ? "Si" : "No",
                                    vm.UUID,
                                    vm.FolioNomenclature,
                                    (vm.Seller == null ? string.Empty : vm.Seller.LastOrDefault()),
                                    vm.User,
                                    vm.Customer,
                                    vm.ShipTos,
                                    vm.Date,
                                    vm.Currency,
                                    vm.ExchangeRate,
                                    vm.AmountUSD,
                                    vm.AmounMNX,
                                    FOliosPicking
                                    );


                    }

                }
                catch (Exception e)
                {

                    throw;
                }
               

                var FileBytesLedgerSimplifiedFortSellers = Utilities.DataTableToExcel(DT, "Historico_facturas", true);
                try
                {
                    Console.WriteLine("Empieza la escritura de Historico_facturas en disco ...");
                    File.WriteAllBytes(FilesLocation + @"\Historico_facturas.xlsx", FileBytesLedgerSimplifiedFortSellers);
                    Console.WriteLine("se creo Historico_facturas en disco ...");
                }
                catch (Exception e)
                {
                    Console.WriteLine("ocurrio un error la escritura de Historico_facturas en disco ...");
                    Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de  Historico_facturas" + e.Message);
                }

            }

            



        }

        private static void GetCustomers()
        {

            Console.WriteLine("Empieza la sincronizacion de Clientes....");



            ERPContext _Context = new ERPContext();


            IEnumerable<Customer> CustomerData =
                                        _Context.Customer.Where(a=>a.Active==true);

            



            if (CustomerData != null)
            {

                Console.WriteLine("Empieza el procesamiento de datos para CLientes....");
                

                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Code, typeof(string));
                DT.Columns.Add(Resource.RFC, typeof(string));
                DT.Columns.Add(Resource.Name, typeof(string));
                DT.Columns.Add(Resource.LegalName, typeof(string));
                DT.Columns.Add(Resource.Currency, typeof(string));
                DT.Columns.Add(Resource.Seller, typeof(string));
                DT.Columns.Add(Resource.PaymentMethod, typeof(string));
                DT.Columns.Add(Resource.WayToPay, typeof(string));
                DT.Columns.Add(Resource.UseOfCFDI, typeof(string));
                DT.Columns.Add(Resource.TaxRegime, typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit,Resource.Days), typeof(decimal));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Insurance2), typeof(decimal));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Extra), typeof(decimal));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Limit), typeof(decimal));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Invoiced), typeof(decimal));
                DT.Columns.Add(string.Format("{0}-{1} (F+OV)", Resource.Credit, Resource.Used), typeof(decimal));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Available2), typeof(decimal));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Exceeded), typeof(string));
                DT.Columns.Add(Resource.Country, typeof(string));
                DT.Columns.Add(Resource.State, typeof(string));
                DT.Columns.Add(Resource.City, typeof(string));
                DT.Columns.Add(Resource.Street, typeof(string));
                DT.Columns.Add(Resource.OutdoorNumber, typeof(string));
                DT.Columns.Add(Resource.InteriorNumber, typeof(string));
                DT.Columns.Add(Resource.Colony, typeof(string));
                DT.Columns.Add(Resource.PostalCode, typeof(string));
                DT.Columns.Add(Resource.Email, typeof(string));
                DT.Columns.Add(Resource.Foreign, typeof(string));
                DT.Columns.Add(Resource.CreatedDate, typeof(DateTime));
                DT.Columns.Add(Resource.Region, typeof(string));
                DT.Columns.Add(Resource.CustomerType, typeof(string));
                DT.Columns.Add(Resource.Active, typeof(string));
                DT.Columns.Add(Resource.Comments, typeof(string));
                for (int i = 0; i < DT.Columns.Count; i++)
                    DT.Columns[i].AllowDBNull = true;

                foreach (var item in CustomerData)
                {
                    try
                    {
                        decimal CreditLimitValue = 0, TotalInvoiced = 0, CreditUsed = 0, CreditAvailable = 0, InsuranceCompanyCredit = 0, ExtraCredit = 0;
                        if (item.CreditLimit)
                        {

                            
                            CreditLimitValue = item.CreditLimitValue;
                            InsuranceCompanyCredit = item.InsuranceCompanyCredit??0;
                            ExtraCredit = item.ExtraCredit ?? 0;
                            TotalInvoiced = item.CFDI_Invoice.Where(a => a.Cat_SAT_TypeDocumentId_FK == 1 && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 2 || a.InvoiceStatusId_FK == 6)).Sum(a => a.ToPay * a.ExchangeRate);
                            CreditUsed = item.CreditUsed;
                            CreditAvailable = CreditLimitValue - CreditUsed;
                        }

                        DT.Rows.Add(
                            item.Code,
                            item.RFC,
                            item.Name,
                            item.CustomerBillTo.LegalName,
                            item.Currency.Code,
                            item.User?.FullName,
                            string.Format("{0} | {1}", item.SAT_PaymentMethod.Code, item.SAT_PaymentMethod.Name),
                            string.Format("{0} | {1}", item.SAT_WayToPay.Code, item.SAT_WayToPay.Name),
                            string.Format("{0} | {1}", item.SAT_UseCFDI.Code, item.SAT_UseCFDI.Description),
                            item.SAT_TaxRegime==null?"": string.Format("{0} | {1}", item.SAT_TaxRegime?.Code, item.SAT_TaxRegime?.Name),
                            item.PaymentTerms.Days,
                           InsuranceCompanyCredit,
                           ExtraCredit,
                           CreditLimitValue,
                           TotalInvoiced,
                           CreditUsed,
                           CreditAvailable,
                           (TotalInvoiced > CreditLimitValue ? Resource.Yes : Resource.No),//CreditExceded
                           item.City.State.Country.Name,
                           item.City.State.Name,
                           item.City.Name,
                           item.Street,
                           item.OutdoorNumber,
                           item.InteriorNumber,
                           item.Colony,
                           item.PostalCode,
                           item.Email,
                           (item.Foreign ? Resource.Yes : Resource.No),
                           item.Created_Date,
                           (item.Region==null?"": item.Region.Name),
                           (item.CustomerType==null?"": item.CustomerType?.Name),
                           (item.Active ? Resource.Yes : Resource.No),
                           item.Comments
                            );;
                    }
                    catch (Exception e)
                    {

                        
                    }
                }







                


                var FileBytesLedgerSimplifiedFortSellers = Utilities.DataTableToExcel(DT, "Clientes", true);
                try
                {
                    Console.WriteLine("Empieza la escritura de Clientes en disco ...");
                    File.WriteAllBytes(FilesLocation + @"\Clientes.xlsx", FileBytesLedgerSimplifiedFortSellers);
                    Console.WriteLine("se creo Historico_facturas en disco ...");
                }
                catch (Exception e)
                {
                    Console.WriteLine("ocurrio un error la escritura de Clientes en disco ...");
                    Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de  Clientes" + e.Message);
                }

            }





        }
       
        //CFDI_Invoice
        public static void GetNotaCreditoDevolucion()
        {
            //revisar folios
            ERPContext _Contextet = new ERPContext();
            ICollection<DiscountCreditNoteVM> Result = new List<DiscountCreditNoteVM>();
            IEnumerable<CFDI_Invoice> CustomerData = _Contextet.CFDI_Invoice.Where(
                                                                                    x=>x.Cat_SAT_TypeDocumentId_FK == 2 &&
                                                                                    x.Cat_SAT_TypeRelationId_FK == 3
                                                                                    ).Include(a => a.InvoiceRelationNC.Select(s => s.Invoice_OR))
                                                                                     .Include(a => a.InvoiceRelationNC.Select(s => s.Invoice_AP))
                                                                                     .OrderByDescending(a => a.Folio)
                                                                                     .ToList();

            foreach (var item in CustomerData)
            {
                Result.Add(new DiscountCreditNoteVM(item));
            }
            string json = JsonConvert.SerializeObject(Result);
        }
        public static void GetNotaCreditoDescuento()
        {


            ERPContext _Contextet = new ERPContext();
            ICollection<RefundCreditNoteVM> Result = new List<RefundCreditNoteVM>();
            IEnumerable<CFDI_Invoice> CustomerData = _Contextet.CFDI_Invoice.Where(a => a.Cat_SAT_TypeDocumentId_FK == 2
                                                                                    && a.Cat_SAT_TypeRelationId_FK == 1)
                                                                                    .OrderByDescending(a => a.Folio)
                                                                                    .ToList();


            var USD = _Contextet.ExchangeRateHistoric.Where(a=>a.CurrencyId_FK==2).ToList();// (a => a.Id == 2, i => i.ExchangeRateHistoric);
            //var MNX = _Contextet.ExchangeRateHistoric.Where(a => a.Id == 1, i => i.ExchangeRateHistoric);

            foreach (var item in CustomerData)
            {

                List<int> InvoiceIdAPP = item.InvoiceRelationNC.Where(w => w.InvoiceId_AP != null).Select(s => s.InvoiceId_AP.Value).ToList();
                //var InvoiceAPP = _Contextet.CFDI_Invoice.Where(a => InvoiceIdAPP.Contains(a.Id)).Select(a => a.Company.CompanyStartFolio.PrefixInvoice + a.Folio).ToList();
                var InvoiceAPP = _Contextet.CFDI_Invoice.Where(a => InvoiceIdAPP.Contains(a.Id)).Select(a => a.Company.CompanyStartFolio.PrefixInvoice + a.Folio).FirstOrDefault();

                List<int> InvoiceIdOR = item.InvoiceRelationNC.Where(w => w.InvoiceId_OR != null).Select(s => s.InvoiceId_OR.Value).ToList();
                //var InvoiceOri = _Contextet.CFDI_Invoice.Where(a => InvoiceIdAPP.Contains(a.Id)).Select(a => a.Company.CompanyStartFolio.PrefixInvoice + a.Folio).ToList();
                var InvoiceOri = _Contextet.CFDI_Invoice.Where(a => InvoiceIdAPP.Contains(a.Id)).Select(a => a.Company.CompanyStartFolio.PrefixInvoice + a.Folio).FirstOrDefault();

                Result.Add(new RefundCreditNoteVM(item,USD, InvoiceAPP, InvoiceOri));
            }
           string json = JsonConvert.SerializeObject(Result);
            
        }
        public static void GetEdoCuenta()
        {
            ERPContext _Contextet = new ERPContext();
            
            ICollection<CXcVM> InvoicesLst = new List<CXcVM>();

            IEnumerable<CFDI_Invoice> InvoicesData = _Contextet.CFDI_Invoice
                .Where(a=>(a.Cat_TypeInvoiceId_FK == 1 || 
                          a.Cat_TypeInvoiceId_FK == 4 || 
                          a.Cat_TypeInvoiceId_FK == 5 || 
                          a.Cat_TypeInvoiceId_FK == 8) &&
                          (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6)
                          )
                .OrderByDescending(a=>a.Created_Date)
                .ToList();

            foreach (var item in InvoicesData)
                InvoicesLst.Add(new CXcVM(item));

            IEnumerable<CFDI_Invoice> CreditNoteData = _Contextet.CFDI_Invoice
               .Where(a => (a.Cat_TypeInvoiceId_FK == 2 ||
                         a.Cat_TypeInvoiceId_FK == 3) &&
                         (a.InvoiceStatusId_FK != 9 || a.InvoiceStatusId_FK != 10)&&
                         a.InvoiceRelationNC.Any(b=>b.InvoiceId_AP==null)
                         )
               .OrderByDescending(a => a.Created_Date)
               .ToList();

            ICollection<CXcVM> CreditNoteLst = new List<CXcVM>();

            foreach (var item in CreditNoteData)
            {
                CXcVM c = new CXcVM(item);
                c.Amount *= -1;
                c.AmountER *= -1;
                CreditNoteLst.Add(c);
            }

            List<AccountStatusVM> lst_AccountStatusVM = new List<AccountStatusVM>();
            foreach (var customer in InvoicesLst.Select(a => a.Customer).Distinct())
            {
                foreach(var item in InvoicesLst.Where(a => a.Customer == customer))
                {
                    var AccountData= new AccountStatusVM() {
                        CodigoCliente = item.Customer,
                    FolioFactura=item.FolioInvoice,
                    DiasDePago=item.PaymentDays,
                   FechaFacturacion=item.PaymentDate,
                   FechaCobro=item.LimitPaymentDate,
                   DiasCobro=item.PaymentDaysActual,
                   Total=decimal.Round( item.Amount,4),
                   ProcentajeCreditoUsuado=(item.CreditUsed??0)*100
                    };

                    if(item.PaymentDaysActual>=0)
                        AccountData.AlCorriente =decimal.Round( item.Amount * item.ExchangeRate,4);

                    if (item.PaymentDaysActual < 0 && item.PaymentDaysActual >= -30)
                        AccountData.Dias30 =decimal.Round( item.Amount * item.ExchangeRate,4);

                    if (item.PaymentDaysActual < -30 && item.PaymentDaysActual >= -60)
                        AccountData.Dias60 = decimal.Round(item.Amount * item.ExchangeRate,4);

                    if (item.PaymentDaysActual < -60)
                        AccountData.Dias90 =decimal.Round( item.Amount * item.ExchangeRate,4);

                    if (item.CreditLimit != null && item.CreditLimit != 0 && item.CreditLimit > 1)
                        AccountData.PorcentajeCarteraVencida = (InvoicesLst.Where(a => a.Customer == customer).Sum(b => b.Amount) / item.CreditLimit ?? 0)*100;
                    else
                        AccountData.PorcentajeCarteraVencida = 0;

                    lst_AccountStatusVM.Add(AccountData);
                }

                foreach(var item in CreditNoteLst.Where(a => a.Customer == customer))
                {
                    var AccountData = new AccountStatusVM()
                    {
                        CodigoCliente = item.Customer,
                        FolioFactura = item.FolioInvoice,
                        DiasCobro =0,
                        Total =decimal.Round( item.Amount,4),
                        ProcentajeCreditoUsuado = 0
                    };
                    lst_AccountStatusVM.Add(AccountData);
                }
            }

            
            string json = JsonConvert.SerializeObject(lst_AccountStatusVM);
        }
  
        private static void GetInvoiceiItemSpecificCostLot()
        {
            try
            {
                Console.WriteLine("Empieza la sincronizacion de Facturacion por articulo costo especifico....");

                DateTime DateStart = new DateTime(2020, 08, 01);
                //DateTime DateStart = new DateTime(2024, 01, 01);

                DateTime DateEnd =DateTime.Now;


                ERPContext _Context = new ERPContext();





                IEnumerable<CFDI_Invoice> DataInvoices = _Context.CFDI_Invoice.Where(
                                                  a => a.Created_Date >= DateStart
                                                  && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                  && a.Cat_CompanyId_FK == CompanyId
                                                  && a.Cat_SAT_TypeDocumentId_FK == 1
                                                  && a.Cat_TypeInvoiceId_FK != 4
                                                  && a.Cat_TypeInvoiceId_FK != 8
                                                  && (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)
                                                  && (a.Folio >= a.Company.CompanyStartFolio.Invoice)
                                                  ).Include(a => a.InvoiceRelationNC)
                                                    .OrderByDescending(a => a.Folio).ToList();


                if (DataInvoices != null)
                {

                    Console.WriteLine("Empieza el procesamiento de datos para Facturacion por articulo costo especifico....");


                    DataTable DT = new DataTable();

                    DT.Columns.Add("Invoice", typeof(string));
                    DT.Columns.Add("Date", typeof(DateTime));
                    DT.Columns.Add("Sales order", typeof(string));

                    DT.Columns.Add("PO", typeof(string));
                    DT.Columns.Add("Supplier", typeof(string));
                    DT.Columns.Add(string.Format("{0} ({1})","Invoice", "Supplier"), typeof(string));
                    DT.Columns.Add(string.Format("{0} MXN", Resource.Total), typeof(decimal));

                    DT.Columns.Add(string.Format("{0}-{1}", Resource.Required2, Resource.Date), typeof(DateTime));
                    DT.Columns.Add(Resource.Seller, typeof(string));
                    DT.Columns.Add(Resource.Customer, typeof(string));
                    DT.Columns.Add(Resource.ConsignedTo, typeof(string));

                    DT.Columns.Add(Resource.Code, typeof(string));
                    DT.Columns.Add(Resource.Article, typeof(string));
                    DT.Columns.Add(Resource.Name, typeof(string));
                    DT.Columns.Add(Resource.Brand, typeof(string));
                    DT.Columns.Add(Resource.Group, typeof(string));
                    DT.Columns.Add(Resource.Subgroup, typeof(string));
                    DT.Columns.Add(Resource.Class, typeof(string));
                    DT.Columns.Add(Resource.Buyer, typeof(string));
                    DT.Columns.Add(Resource.Warehouse, typeof(string));
                    DT.Columns.Add(Resource.Lot, typeof(string));
                    DT.Columns.Add("Quantity", typeof(decimal));

                    DT.Columns.Add(Resource.Currency, typeof(string));
                    DT.Columns.Add(Resource.ExchangeRate, typeof(decimal));
                    DT.Columns.Add(Resource.UnitPrice, typeof(decimal));
                    DT.Columns.Add(Resource.Subtotal, typeof(decimal));
                    DT.Columns.Add(Resource.VAT, typeof(decimal));
                    DT.Columns.Add(Resource.Total, typeof(decimal));
                    DT.Columns.Add(string.Format("{0} USD", Resource.Subtotal), typeof(decimal));
                    DT.Columns.Add(string.Format("{0} MXN", Resource.Subtotal), typeof(decimal));
                    DT.Columns.Add(string.Format("{0} MXN", Resource.VAT), typeof(decimal));
                    DT.Columns.Add(string.Format("{0} MXN", Resource.UnitPrice), typeof(decimal));
                    DT.Columns.Add(Resource.SpecificCost, typeof(decimal));

                    DT.Columns.Add(string.Format("{0} /KG MXN", "Additional costs"), typeof(decimal));
                    DT.Columns.Add(string.Format("{0} /KG MXN", Resource.TotalCost), typeof(decimal));
                    DT.Columns.Add(string.Format("{0} ({1})", Resource.UnitCost, Resource.Average), typeof(decimal));
                    DT.Columns.Add(string.Format("{0} /KG MXN Total", Resource.SpecificCost), typeof(decimal));

                    DT.Columns.Add(string.Format("{0} /KG MXN Total", "Additional costs"), typeof(decimal));
                    DT.Columns.Add(Resource.TotalCost, typeof(decimal));
                    
                    DT.Columns.Add(Resource.Utility, typeof(decimal));
                    DT.Columns.Add(string.Format("{0} %", Resource.Utility), typeof(string));
                    DT.Columns.Add(string.Format("{0} {1}", Resource.Utility, Resource.Total), typeof(decimal));
                    DT.Columns.Add(Resource.Comments, typeof(string));
                    DT.Columns.Add("Fecha Pago PO", typeof(DateTime));
                    DT.Columns.Add("Fecha Cobro OV", typeof(DateTime));
                    DT.Columns.Add(string.Format("Dias trascurridos, pago PO-Cobro OV", typeof(int))); 
                    DT.Columns.Add("Facturas Relacionadas", typeof(string));
                    DT.Columns.Add("Fecha de vencimiento", typeof(DateTime));

                    for (int i = 0; i < DT.Columns.Count; i++)
                        DT.Columns[i].AllowDBNull = true;

                    List<InvoiceReportVM> Result = new List<InvoiceReportVM>();
                    Currency USD_exchange = _Context.Currency.Where(a => a.Id == 2)
                                                                                   .FirstOrDefault();//.Include(a => a.ExchangeRateHistoric);


                    foreach (CFDI_Invoice Cfdi in DataInvoices.AsParallel())
                    {
                        Console.WriteLine("Procesando Factura " + Cfdi.Folio);
                  
                        
                        foreach (CFDI_InvoiceItem CfdiItem in Cfdi.CFDI_InvoiceItem.AsParallel())
                            Result.Add(new InvoiceReportVM(CfdiItem, USD_exchange));
                        
                    }

                    IEnumerable<CFDI_Invoice> DataInvoicesNC = _Context.CFDI_Invoice.Where(
                                                                       a => a.Created_Date >= DateStart
                                                                       && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                                       && a.Cat_CompanyId_FK == CompanyId
                                                                       && (a.Cat_TypeInvoiceId_FK == 2 || a.Cat_TypeInvoiceId_FK == 3)
                                                                       && (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)
                                                                       && (a.Folio >= a.Company.CompanyStartFolio.Invoice)
                                                                       ).Include(a => a.InvoiceRelationNC)
                                                                         .OrderByDescending(a => a.Folio).ToList();


                    foreach (CFDI_Invoice Cfdi in DataInvoicesNC)
                    {
                        Console.WriteLine("Procesando NC " + Cfdi.Folio);
                        foreach (CFDI_InvoiceItem CfdiItem in Cfdi.CFDI_InvoiceItem.AsParallel())
                        {
                            Result.Add(new InvoiceReportVM(CfdiItem, USD_exchange));
                        }
                    }

                    Console.WriteLine("se termino de consultar a la db....");

                    foreach (var Invoice in Result)
                    {
                        Console.WriteLine("insertando a la tb a convertir a excel "+Invoice.Id_PO);
                        foreach (var item in Invoice.Lts_Lots.AsParallel())
                        {
                            string FacturasP = "";
                            if (item.FolioInvoiceProvider != null)
                            {
                                foreach (string FactP in item.FolioInvoiceProvider)
                                {
                                    FacturasP += FactP + ", ";
                                }
                            }
                            decimal? _Utility = 0;
                            if (item.Utility < 0 && item.Amount < 0)
                                _Utility = item.Utility * (item.Amount * -1);
                            else
                                _Utility = item.Utility * item.Amount;


                            string _PO_Folio = "";
                            if ((Invoice.TypeOperarion == 2 || Invoice.TypeOperarion == 3) && Invoice.Lst_NC_InvociceAP != null)
                            {
                                if (Invoice.Lst_NC_InvociceAP.Any(a => a.POs != null))
                                {
                                    foreach (var _Invoice in Invoice.Lst_NC_InvociceAP.Where(a => a.POs.Count > 0))
                                    {
                                        foreach (var PO in _Invoice.POs)
                                        {
                                            _PO_Folio = PO.Folio;
                                        }
                                    }

                                }

                            }


                            try
                            {
                                decimal? _quantity = (item.Quantity < 0 ? item.Quantity * -1 : item.Quantity);
                                decimal gatosAdicionesXKG = decimal.Round(item.OtherCost, 4) / (item.PO_Amount_Item == 0 ? 1 : item.PO_Amount_Item);
                                gatosAdicionesXKG *= -1;
                                gatosAdicionesXKG = item.OtherCost;

                                TimeSpan? difFechas = (item.DatePaid_PO - item.FechaCobroFactura);



                                DT.Rows.Add(
                                    Invoice.Invoice,
                                    Invoice.DateInvoice,
                                    Invoice.Order,

                                    (item.Id_PO > 0 ? item.FolioPO + " " + _PO_Folio : _PO_Folio),
                                    item.ProviderPO,
                                    FacturasP,
                                   (item.CostTotal < 0 ? item.CostTotal * -1 : item.CostTotal),
                                    //item.FollioInvoiceTotalP,

                                    Invoice.SaleItemRequiredDate,
                                    Invoice.Seller,
                                    Invoice.Customer,
                                    item.ShipTo,

                                    Invoice.Code,
                                    Invoice.CodeProd,
                                    Invoice.Article,
                                    Invoice.Brand,
                                    Invoice.Group,
                                    Invoice.SubGroup,
                                    Invoice.Class,
                                    Invoice.Buyer,
                                    Invoice.WarehouseSale,
                                    item.Lot,
                                    item.Amount,

                                    Invoice.Currency,
                                    item.ExchangeRate,
                                    item.PU,
                                    item.Subtotal,
                                    item.IVA,
                                    item.Total,
                                    item.Subtotal_USD,
                                    item.Subtotal_MX,
                                    item.IVA_MX,
                                    item.PU_MXN,
                                    decimal.Round(item.SpecificCost, 4),
                                    item.OtherCost,
                                  //decimal.Round(item.OtherCost, 4),
                                  //decimal.Round(item.OtherCost + item.SpecificCost, 4),
                                  item.SpecificCost + gatosAdicionesXKG,
                                    item.UnitCost,
                                   (decimal.Round(item.SpecificCost, 4) * _quantity) /*+ (item.OtherCost * -1)*/,
                                   (/*item.SpecificCost + */gatosAdicionesXKG) * _quantity,//Additional costos/KG MXN Total
                                   (item.SpecificCost + gatosAdicionesXKG) * _quantity,//Costo Total


                                    item.PU_MXN - (item.SpecificCost + gatosAdicionesXKG),
                                    ((item.PU_MXN - (item.SpecificCost + gatosAdicionesXKG)) / item.PU_MXN).ToString("p"),
                                     (decimal.Round(((item.PU_MXN - (item.SpecificCost + gatosAdicionesXKG)) / item.PU_MXN) * item.Subtotal_MX, 4)),
                                    /*
                                    decimal.Round(item.SpecificCost, 4) * item.Quantity,
                                    decimal.Round(item.OtherCost, 4) * item.Quantity,
                                    item.CostTotal,
                                    item.Utility,
                                    string.Format("{0:P2}", item.UtilityPercentage),
                                    _Utility,*/
                                    item.Comments,
                                    item.DatePaid_PO,
                                    item.FechaCobroFactura,
                                    (difFechas == null ? 0 : (int)difFechas.Value.TotalDays),
                                    item.Lst_NC_InvociceAP,
                                    item.LimitPaymentDate
                                    );
                            }
                            catch (Exception e)
                            {

                                
                            }
                        }

                    }




                    var FileBytesLedgerSimplifiedFortSellers = Utilities.DataTableToExcel(DT, "Facturacion por articulo costo especifico", true);
                    try
                    {
                        Console.WriteLine("Empieza la escritura de Facturacion por articulo costo especifico en disco ...");
                        File.WriteAllBytes(FilesLocation + @"\FacturacionPorArticuloCostoEspecifico.xlsx", FileBytesLedgerSimplifiedFortSellers);
                        Console.WriteLine("se creo Historico_facturas en disco ...");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("ocurrio un error la escritura de Facturacion por articulo costo especifico en disco ...");
                        Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de  Facturacion por articulo costo especifico" + e.Message);
                    }

                }
            }
            catch (Exception e)
            {

                
            }

          
        }

        private static void GetSales()
        {
            Console.WriteLine("Empieza la sincronizacion de Facturacion por articulo costo especifico....");

            DateTime DateStart =  new DateTime(2020, 08, 01);
            DateTime DateEnd = DateTime.Now;


            ERPContext _Context = new ERPContext();


            IEnumerable<Sale> DatSales = _Context.Sale.Where
               (
                   a => a.Created_Date >= DateStart
                   && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)

                   && a.Cat_CompanyId_FK == CompanyId
               ).OrderByDescending(a => a.Folio);




            if (DatSales != null)
            {

                Console.WriteLine("Empieza el procesamiento de datos para Facturacion por articulo costo especifico....");


                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.TypeSale, typeof(string));
                DT.Columns.Add(Resource.Seller, typeof(string));
                DT.Columns.Add(Resource.Applicant, typeof(string));
                DT.Columns.Add(Resource.Customer, typeof(string));
                DT.Columns.Add(Resource.PO, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.DOrder), typeof(DateTime));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.DCommitment), typeof(DateTime));
                DT.Columns.Add(Resource.Authorized1, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.DAuthorization), typeof(DateTime));

                DT.Columns.Add(Resource.Currency, typeof(string));
                DT.Columns.Add(Resource.Total, typeof(decimal));
                DT.Columns.Add(string.Format("{0} MXN", Resource.Total), typeof(decimal));
                DT.Columns.Add(string.Format("{0} USD", Resource.Total), typeof(decimal));
                DT.Columns.Add(Resource.InternalObservation, typeof(string));
                DT.Columns.Add(string.Format("{0} OC", Resource.Reference), typeof(string));
                DT.Columns.Add(Resource.Invoice, typeof(string));
                for (int i = 0; i < DT.Columns.Count; i++)
                    DT.Columns[i].AllowDBNull = true;


                var Currency = _Context.Currency.ToList();
                DatSales.ToList().ForEach(sale =>
                {
                    SaleVM saleVM = new SaleVM(sale, Currency);
                    string StatusSale = "";


                    switch (saleVM.StatusId.Value)
                    {
                        case 0:
                            StatusSale = saleVM.TypeSaleId == 4 ? Resource.Working : Resource.Created;
                            break;
                        case 1:
                            if (!saleVM.AutCreditLimit)
                            {
                                if (saleVM.TypeSaleId == 1 || saleVM.TypeSaleId == 3 || saleVM.TypeSaleId == 4)
                                {
                                    StatusSale = Resource.Created;
                                }
                                else
                                {
                                    StatusSale = Resource.InternalAuthorization;
                                }
                            }
                            else
                            {
                                StatusSale = Resource.PendindAuthorizedLimit;
                            }
                            break;
                        case 2:
                            StatusSale = !saleVM.AutCreditLimit ? Resource.Authorized : string.Format("{0} {1}", Resource.Authorized, Resource.CreditLimit);
                            break;
                        case 3:
                            StatusSale = Resource.Rejected;
                            break;
                        case 4:
                            StatusSale = string.Format("{0} {1}", Resource.PickingList, Resource.Partial);
                            break;
                        case 5:
                            StatusSale = string.Format("{0} {1}", Resource.PickingList, Resource.End);
                            break;
                        case 6:
                            StatusSale = Resource.Closed;
                            break;
                        case 7:
                            StatusSale = Resource.Cancelled;
                            break;
                        case 2000:
                            StatusSale = Resource.Produced;
                            break;
                        case 2001:
                            StatusSale = Resource.Planned;
                            break;
                    }
                    DT.Rows.Add(
                        StatusSale,
                        saleVM.FolioNomenclatura,
                        saleVM.WarehouseName,
                        saleVM.TypeSale,
                        saleVM.Seller,
                        saleVM.User,
                        saleVM.Customer,
                        saleVM.PurchaseOrder,
                         saleVM.DateOrder,
                        saleVM.CommitmentDate,
                        saleVM.UserAuthorized,
                        saleVM.DateAuthorization,
                        saleVM.Currency_1,
                        saleVM.Total,
                        saleVM.TotalPesos,
                        saleVM.TotalDolar,
                        saleVM.Observations,
                        saleVM.PursherOrderFolio,
                        saleVM.InvoicedFolio != null ? string.Join(",", saleVM.InvoicedFolio) : string.Empty
                            );
                });




                var FileBytesLedgerSimplifiedFortSellers = Utilities.DataTableToExcel(DT, "Historico_ventas", true);
                try
                {
                    Console.WriteLine("Empieza la escritura de Historico_ventas en disco ...");
                    File.WriteAllBytes(FilesLocation + @"\Historico_ventas.xlsx", FileBytesLedgerSimplifiedFortSellers);
                    Console.WriteLine("se creo Historico_ventas en  disco ...");
                }
                catch (Exception e)
                {
                    Console.WriteLine("ocurrio un error la escritura de Historico_ventas en disco ...");
                    Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de  Historico_ventas" + e.Message);
                }

            }
        }

        private static void GetCXC()
        {
            Console.WriteLine("Empieza la sincronizacion de Estado_de_cuenta....");



            ERPContext _Context = new ERPContext();



            List<CFDI_Invoice> DataInvoices = _Context.CFDI_Invoice.Where(a =>

                                                                    a.Cat_CompanyId_FK == CompanyId
                                                                    && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5 || a.Cat_TypeInvoiceId_FK == 8)
                                                                    && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6)
                                                                    ).OrderByDescending(a => a.Created_Date).ToList();




            if (DataInvoices != null)
            {

                Console.WriteLine("Empieza el procesamiento de datos para Estado_de_cuenta....");


                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Customer, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Folio, Resource.Invoice), typeof(string));
                DT.Columns.Add(Resource.Seller, typeof(string));
                DT.Columns.Add(Resource.Observations, typeof(string));
                DT.Columns.Add(Resource.ShipTo, typeof(string));
                DT.Columns.Add(Resource.Sale, typeof(string));
                DT.Columns.Add(Resource.PaymentDays, typeof(int));
                DT.Columns.Add(Resource.BillingDate, typeof(DateTime));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Pay), typeof(DateTime));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Days, Resource.Pay), typeof(int));
                DT.Columns.Add(Resource.Total, typeof(decimal));
                DT.Columns.Add(Resource.Currency, typeof(string));
                DT.Columns.Add(Resource.ExchangeRate, typeof(decimal));
                DT.Columns.Add(string.Format("{0} MXN", Resource.Value), typeof(decimal));
                DT.Columns.Add(string.Format("{0}", Resource.Aware), typeof(decimal));
                DT.Columns.Add(string.Format("30 {0}", Resource.Days), typeof(decimal));
                DT.Columns.Add(string.Format("60 {0}", Resource.Days), typeof(decimal));
                DT.Columns.Add(string.Format("<90 {0}", Resource.Days), typeof(decimal));
                DT.Columns.Add(string.Format("% {0}", Resource.PastDuePortfolio), typeof(decimal));
                DT.Columns.Add(string.Format("% {0} {1}", Resource.Used, Resource.Credit), typeof(decimal));

                for (int i = 0; i < DT.Columns.Count; i++)
                    DT.Columns[i].AllowDBNull = true;


                List<CXCVM> lst_cxc = new List<CXCVM>();
                foreach (var item in DataInvoices)
                    lst_cxc.Add(new CXCVM(item));


                List<CFDI_Invoice> DataNC = _Context.CFDI_Invoice.Where(a =>

                                                                         a.Cat_CompanyId_FK == CompanyId
                                                                     && (a.Cat_TypeInvoiceId_FK == 2 || a.Cat_TypeInvoiceId_FK == 3)
                                                                     && (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)
                                                                     && a.InvoiceRelationNC.Any(s => s.InvoiceId_AP == null)
                                                                    )
                                                                    .OrderByDescending(a => a.Created_Date).ToList();
                List<CXCVM> lst_cxc_NC = new List<CXCVM>();

                DataNC.ForEach(NC =>
                {
                    CXCVM c = new CXCVM(NC);
                    c.Amount *= -1;
                    c.AmountER *= -1;
                    lst_cxc_NC.Add(c);
                });

                foreach (var customer in lst_cxc.Select(a => a.Customer).Distinct())
                {
                    foreach (var item in lst_cxc.Where(a => a.Customer == customer))
                    {
                        decimal credit = item.Amount * item.ExchangeRate;
                        DT.Rows.Add(
                            customer,
                            item.FolioInvoice,
                            item.Seller,
                            item.Observation,
                            item.ShipTo,
                            item.SaleFolio,
                            item.PaymentDays,
                            item.PaymentDate,
                            item.LimitPaymentDate,
                            item.PaymentDaysActual,
                            item.Amount,
                            item.Currency,
                            item.ExchangeRate,
                             (item.Amount * item.ExchangeRate),
                             item.PaymentDaysActual >= 0 ? credit : 0,
                             item.PaymentDaysActual < 0 && item.PaymentDaysActual >= -30 ? credit : 0,
                             item.PaymentDaysActual < -30 && item.PaymentDaysActual >= -60 ? credit : 0,
                             item.PaymentDaysActual < -60 ? credit : 0,
                             item.CreditLimit > 1 ? lst_cxc.Where(a => a.Customer == customer).Sum(b => b.Amount) / item.CreditLimit : 0,
                             item.CreditUsed
                             );

                    }


                    foreach (var item in lst_cxc_NC.Where(a => a.Customer == customer))
                    {
                        decimal credit = item.Amount * item.ExchangeRate;
                        DT.Rows.Add(
                            customer,
                            item.FolioInvoice,
                            "",
                            item.Observation,
                            "",
                            "",
                            null,
                            item.PaymentDate,
                            null,
                            null,
                            item.Total,
                            item.Currency,
                            item.ExchangeRate,
                            item.AmountER,
                            item.AmountER,
                            null,
                            null,
                            null,
                            null,
                            null
                             );
                    }
                }

                var FileBytesLedgerSimplifiedFortSellers = Utilities.DataTableToExcel(DT, "Estado_de_cuenta", true);
                try
                {
                    Console.WriteLine("Empieza la escritura de Estado_de_cuenta en disco ...");
                    File.WriteAllBytes(FilesLocation + @"\Estado_de_cuenta.xlsx", FileBytesLedgerSimplifiedFortSellers);
                    Console.WriteLine("se creo Historico_ventas en  disco ...");
                }
                catch (Exception e)
                {
                    Console.WriteLine("ocurrio un error la escritura de Estado_de_cuenta en disco ...");
                    Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de  Estado_de_cuenta" + e.Message);
                }

            }

        }

        private static void GetOrdenPerItem()
        {
            Console.WriteLine("Empieza la sincronizacion de pedidos por articulo....");



            ERPContext _Context = new ERPContext();


            //DateTime DateStart = DateTime.Now.AddMonths(-1);
            //DateTime DateEnd = DateTime.Now;

            DateTime DateStart = new DateTime(2020, 08, 01);
            DateTime DateEnd = DateTime.Now;


            var Sales = _Context.Sale.Where(w => w.Created_Date >= DateStart && 
                                                 w.Created_Date < DbFunctions.AddDays(DateEnd, 1)&& 
                                                 w.Cat_CompanyId_FK == CompanyId).ToList();





            if (Sales != null)
            {

                Console.WriteLine("Empieza el procesamiento de datos para pedidos por articulo....");


                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(string.Format("{0} PO", Resource.Folio), typeof(string));

                DT.Columns.Add(Resource.Warehouse, typeof(string));
                DT.Columns.Add(Resource.Order2, typeof(string));
                DT.Columns.Add(Resource.OrderDetail, typeof(string));
                DT.Columns.Add(Resource.Customer, typeof(string));
                DT.Columns.Add(Resource.Seller, typeof(string));

                DT.Columns.Add(Resource.Created, typeof(DateTime));
                DT.Columns.Add(Resource.Required2, typeof(DateTime));
                DT.Columns.Add(Resource.Code, typeof(string));
                DT.Columns.Add(Resource.Article, typeof(string));
                DT.Columns.Add(Resource.Type, typeof(string));
                DT.Columns.Add(Resource.Class, typeof(string));
                DT.Columns.Add(Resource.Group, typeof(string));
                DT.Columns.Add(Resource.Subgroup, typeof(string));
                DT.Columns.Add(Resource.Brand, typeof(string));

                DT.Columns.Add("UM", typeof(string));
                DT.Columns.Add("Quantity Requested", typeof(decimal));
                DT.Columns.Add(Resource.Delivered, typeof(decimal));
                DT.Columns.Add(Resource.ToDeliver, typeof(decimal));
                DT.Columns.Add(Resource.Currency, typeof(string));
                DT.Columns.Add(Resource.UnitPrice, typeof(decimal));
                DT.Columns.Add(Resource.Subtotal+" MXN", typeof(decimal));

                DT.Columns.Add(string.Format("{0}-{1}", Resource.ShipTo, Resource.Name), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.ShipTo, Resource.Street), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.ShipTo, Resource.Reference), typeof(string));
                DT.Columns.Add(string.Format("{0}-#{1}/{2}", Resource.ShipTo, Resource.OutdoorNumber, Resource.InteriorNumber), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.ShipTo, Resource.Colony), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.ShipTo, Resource.PostalCode), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.ShipTo, Resource.City), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.ShipTo, Resource.State), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.ShipTo, Resource.Country), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.ShipTo, Resource.Phone), typeof(string));


                DT.Columns.Add(string.Format("{0}-{1}", Resource.BillTo, Resource.Name), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.BillTo, Resource.RFC), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.BillTo, Resource.TaxRegime), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.BillTo, Resource.WayToPay), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.BillTo, Resource.PaymentMethod), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.BillTo, Resource.UseOfCFDI), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.BillTo, Resource.Street), typeof(string));
                DT.Columns.Add(string.Format("{0}-#{1}/{2}", Resource.BillTo, Resource.OutdoorNumber, Resource.InteriorNumber), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.BillTo, Resource.Colony), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.BillTo, Resource.PostalCode), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.BillTo, Resource.City), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.BillTo, Resource.State), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.BillTo, Resource.Country), typeof(string));
                DT.Columns.Add(string.Format("{0}-{1}", Resource.BillTo, Resource.Phone), typeof(string));

                for (int i = 0; i < DT.Columns.Count; i++)
                    DT.Columns[i].AllowDBNull = true;



                var Currency = _Context.Currency.ToList();
                foreach (var sale in Sales)
                {

                    try
                    {
                        SaleVM saleVM = new SaleVM(sale, Currency);
                        string StatusSale = "";

                        if (saleVM.SaleItemVM == null)
                            continue;
                        Console.WriteLine("Procesando " + saleVM.Folio);
                        switch (saleVM.StatusId.Value)
                        {
                            case 0:
                                StatusSale = saleVM.TypeSaleId == 4 ? Resource.Working : Resource.Created;
                                break;
                            case 1:
                                if (!saleVM.AutCreditLimit)
                                {
                                    if (saleVM.TypeSaleId == 1 || saleVM.TypeSaleId == 3 || saleVM.TypeSaleId == 4)
                                    {
                                        StatusSale = Resource.Created;
                                    }
                                    else
                                    {
                                        StatusSale = Resource.InternalAuthorization;
                                    }
                                }
                                else
                                {
                                    StatusSale = Resource.PendindAuthorizedLimit;
                                }
                                break;
                            case 2:
                                StatusSale = !saleVM.AutCreditLimit ? Resource.Authorized : string.Format("{0} {1}", Resource.Authorized, Resource.CreditLimit);
                                break;
                            case 3:
                                StatusSale = Resource.Rejected;
                                break;
                            case 4:
                                StatusSale = string.Format("{0} {1}", Resource.PickingList, Resource.Partial);
                                break;
                            case 5:
                                StatusSale = string.Format("{0} {1}", Resource.PickingList, Resource.End);
                                break;
                            case 6:
                                StatusSale = Resource.Closed;
                                break;
                            case 7:
                                StatusSale = Resource.Cancelled;
                                break;
                            case 2000:
                                StatusSale = Resource.Produced;
                                break;
                            case 2001:
                                StatusSale = Resource.Planned;
                                break;
                        }

                        foreach (var SaleItem in saleVM.SaleItemVM)
                        {
                            DT.Rows.Add(
                                               StatusSale,
                                               saleVM.FolioNomenclatura,
                                               saleVM.PursherOrderFolio,
                                               saleVM.WarehouseName,
                                               saleVM.PurchaseOrder,
                                               SaleItem.Comments,
                                               SaleItem.Custummer,
                                               SaleItem.Seller,
                                               saleVM.DateOrder,
                                               SaleItem.RequiredDate,
                                               SaleItem.Code,
                                               SaleItem.ArticleName,
                                               SaleItem.ArticleVM.Type,
                                               SaleItem.ArticleVM.Class,
                                               SaleItem.ArticleVM.Group,
                                               SaleItem.ArticleVM.Subgroup,
                                               SaleItem.ArticleVM.Brand,
                                               SaleItem.UnitOfMeasure,
                                               SaleItem.Amount,
                                               SaleItem.QuantityPickingList,
                                               SaleItem.Amount- SaleItem.QuantityPickingList,
                                               SaleItem.Currency,
                                               SaleItem.UnitPrice,
                                               SaleItem.SubTotal_MXN,
                                               saleVM.CustomerShipToVM.Name,
                                               saleVM.CustomerShipToVM.Street,
                                               saleVM.CustomerShipToVM.ReferenceStreet,
                                               string.Format("{0}/{1}",saleVM.CustomerShipToVM.OutdoorNumber, saleVM.CustomerShipToVM.InteriorNumber),
                                               saleVM.CustomerShipToVM.Colony,
                                               saleVM.CustomerShipToVM.PostalCode,
                                               saleVM.CustomerShipToVM.City,
                                               saleVM.CustomerShipToVM.State,
                                               saleVM.CustomerShipToVM.Country,
                                               saleVM.CustomerShipToVM.Phones,
                                               saleVM.Sale_InvoiceToVM.LegalName,
                                               saleVM.Sale_InvoiceToVM.RFC,
                                               saleVM.Sale_InvoiceToVM.Sat_TaxRegimen,
                                               saleVM.Sale_InvoiceToVM.SAT_WayToPay,
                                               saleVM.Sale_InvoiceToVM.PaymentMethod,
                                               saleVM.Sale_InvoiceToVM.UseCfdi,
                                               saleVM.Sale_InvoiceToVM.Street,
                                               string.Format("{0}/{1}", saleVM.Sale_InvoiceToVM.OutdoorNumber, saleVM.Sale_InvoiceToVM.InteriorNumber),
                                               saleVM.Sale_InvoiceToVM.Colony,
                                               saleVM.Sale_InvoiceToVM.PostalCode,
                                               saleVM.Sale_InvoiceToVM.City,
                                               saleVM.Sale_InvoiceToVM.State,
                                               saleVM.Sale_InvoiceToVM.Country,
                                               saleVM.Sale_InvoiceToVM.Phone

                                               );
                        }
               

                            
                    }
                    catch 
                    {

                        
                    }

                }

                var FileByte_OrderPerItem = Utilities.DataTableToExcel(DT, "pedidos_por_articulos", true);
                try
                {
                    Console.WriteLine("Empieza la escritura de pedidos_por_articulos en disco ...");
                    File.WriteAllBytes(FilesLocation + @"\pedidos_por_articulos.xlsx", FileByte_OrderPerItem);
                    Console.WriteLine("se creo Ventas_por_articulos en disco ...");
                }
                catch (Exception e)
                {
                    Console.WriteLine("ocurrio un error la escritura de pedidos_por_articulos en disco ...");
                    Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de  Ventas_por_articulos" + e.Message);
                }

            }


        }
        
        #region HubSpotSYnc
        //product
        private static async Task ProcessArticle()
        {

            DateTime StarDate = DateTime.Now.Date;
            ERPContext _Contextet = new ERPContext();
            ICollection<ArticleVM> Result = new List<ArticleVM>();
            IEnumerable<Article> aticleData = _Contextet.Article.Where(a => a.ArticleTypeProduct
                                                                          .Any(b => b.Sys_TypeProductId_FK != 6))
                                                                          .ToList();



            using (var httpClient = new HttpClient())
            {
                var requestUri = "https://micamsalud.com.ar/lamex_api/products";
                var apiKey = "aa8e6670-dd5d-460b-aba5-c40b174fb9a7";

                foreach (var article in aticleData)
                {
                    ArticleVM artVm = new ArticleVM(article);
                    string articlJson = JsonConvert.SerializeObject(artVm);

                    using (var request = new HttpRequestMessage(HttpMethod.Post, requestUri))
                    {
                        request.Headers.Add("XApiKey", apiKey);
                        request.Content = new StringContent(articlJson, System.Text.Encoding.UTF8, "application/json");

                        using (var response = await httpClient.SendAsync(request))
                        {
                            //Console.WriteLine("Article Code: " + article.codigo);
                            var responseContent = await response.Content.ReadAsStringAsync();
                            Console.WriteLine(responseContent);
                        }
                    }
                }
            }
        }
        //company
        private static async Task ProcessCustomer()
        {

            try
            {
                //string customerJson = GetCustomersJ();
                Console.WriteLine("Empieza la sincronizacion de Clientes....");
                //DateTime StarDate = DateTime.Now.Date;
                ERPContext _Contextet = new ERPContext();
                //ICollection<CustomerVM> Result = new List<CustomerVM>();
                //IEnumerable<Customer> customerData = await _Contextet.Customer
                //.Where(a => a.Active == true && (DbFunctions.TruncateTime(a.Created_Date) >= StarDate
                //  || DbFunctions.TruncateTime(a.Modified_Date) >= StarDate))
                //.ToListAsync();

                IEnumerable<Customer> CustomerData = _Contextet.Customer.Where(a => a.Active == true);

                using (var httpClient = new HttpClient())
                {
                    var requestUri = "https://micamsalud.com.ar/lamex_api/companies";
                    var apiKey = "aa8e6670-dd5d-460b-aba5-c40b174fb9a7";

                    foreach (var customer in CustomerData)
                    {
                        CustomerVM custVM = new CustomerVM(customer);
                        // Convertir el objeto CustomerVM a JSON individual
                        string csutomerJson = JsonConvert.SerializeObject(custVM);

                        using (var request = new HttpRequestMessage(HttpMethod.Post, requestUri))
                        {
                            request.Headers.Add("XApiKey", apiKey);
                            request.Content = new StringContent(csutomerJson, System.Text.Encoding.UTF8, "application/json");

                            using (var response = await httpClient.SendAsync(request))
                            {
                                var responseContent = await response.Content.ReadAsStringAsync();
                                //Console.WriteLine("Customer Code: " + customer.CodigoCliente);
                                Console.WriteLine(responseContent);

                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }
        }
        //picking
        private static async Task ProcessPicking()
        {
            //// Obtener el JSON de getPicking()
            //string pickingJson = getPicking();

            //// Deserializar el JSON a una lista de objetos
            //List<PickingVM> pickings = JsonConvert.DeserializeObject<List<PickingVM>>(pickingJson);

            ERPContext _Contextet = new ERPContext();
            IEnumerable<PickingList> PickingData = _Contextet.PickingList.OrderByDescending(a => a.Folio).ToList();

            using (var httpClient = new HttpClient())
            {
                var requestUri = "https://micamsalud.com.ar/lamex_api/picking";
                var apiKey = "aa8e6670-dd5d-460b-aba5-c40b174fb9a7";

                foreach (var picking in PickingData)
                {
                    PickingVM pickingVm = new PickingVM(picking, false);
                    // Convertir el objeto PickingVM a JSON individual
                    string pickingObjectJson = JsonConvert.SerializeObject(pickingVm);

                    using (var request = new HttpRequestMessage(HttpMethod.Post, requestUri))
                    {
                        request.Headers.Add("XApiKey", apiKey);
                        request.Content = new StringContent(pickingObjectJson, System.Text.Encoding.UTF8, "application/json");

                        using (var response = await httpClient.SendAsync(request))
                        {
                            var responseContent = await response.Content.ReadAsStringAsync();
                            //Console.WriteLine("Picking Code: " + picking.FolioPickingList);
                            Console.WriteLine(responseContent);

                        }
                    }
                }
            }
        }
        //deal
        private static async Task ProcessOV()
        {
            try
            {
                Console.WriteLine("Empieza la sincronizacion de Orden de venta....");
                ERPContext _Contextet = new ERPContext();
                var Currency = _Contextet.Currency.ToList();

                var stardate = DateTime.Now.AddDays(-30);
                var endDate = DateTime.Now;

                IEnumerable<Sale> ovData = _Contextet.Sale.Where(a => a.Created_Date > stardate && a.Created_Date <= endDate
              ).OrderByDescending(a => a.Folio).ToList();

                using (var httpClient = new HttpClient())
                {
                    var requestUri = "https://micamsalud.com.ar/lamex_api/deals";
                    var apiKey = "aa8e6670-dd5d-460b-aba5-c40b174fb9a7";

                    foreach (var ordenVenta in ovData)
                    {
                        SaleOrderVM SA = new SaleOrderVM(ordenVenta, Currency);
                        string ordenJson = JsonConvert.SerializeObject(SA);

                        using (var request = new HttpRequestMessage(HttpMethod.Post, requestUri))
                        {
                            request.Headers.Add("XApiKey", apiKey);
                            request.Content = new StringContent(ordenJson, System.Text.Encoding.UTF8, "application/json");

                            using (var response = await httpClient.SendAsync(request))
                            {
                                var responseContent = await response.Content.ReadAsStringAsync();
                                //Console.WriteLine("OV Code: " + ordenVenta.Folio);
                                Console.WriteLine(responseContent);

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }
        //facturacion
        private static async Task ProcessInvoice()
        {
            ERPContext _Contextet = new ERPContext();
            IEnumerable<CFDI_Invoice> InvoicesData = _Contextet.CFDI_Invoice
                                                           .Where(a => a.Cat_SAT_TypeDocumentId_FK == 1 &&
                                                                     a.Cat_SAT_TypeRelationId_FK == 6 &&
                                                                     a.Cat_TypeInvoiceId_FK == 1 &&
                                                                     ((a.Folio >= 1000 && (a.FromPortalC == false || a.FromPortalC == null)) || a.FromPortalC == true)
                                                   ).OrderByDescending(a => a.Folio).Include(a => a.InvoiceRelationAP.Select(s => s.Invoice_NC));
            decimal MNX = _Contextet.Currency.Where(a => a.Id == 1).Select(a => a.ExchangeRate).FirstOrDefault();
            decimal USD = _Contextet.Currency.Where(a => a.Id == 2).Select(a => a.ExchangeRate).FirstOrDefault();

            using (var httpClient = new HttpClient())
            {
                var requestUri = "https://micamsalud.com.ar/lamex_api/facturacion";
                var apiKey = "aa8e6670-dd5d-460b-aba5-c40b174fb9a7";

                foreach (var factura in InvoicesData)
                {
                    InvoicVM invoice = new InvoicVM(factura, USD, MNX, null, true);
                    // Convertir el objeto InvoicVM a JSON individual
                    string facJson = JsonConvert.SerializeObject(invoice);

                    using (var request = new HttpRequestMessage(HttpMethod.Post, requestUri))
                    {
                        request.Headers.Add("XApiKey", apiKey);
                        request.Content = new StringContent(facJson, System.Text.Encoding.UTF8, "application/json");

                        using (var response = await httpClient.SendAsync(request))
                        {
                            var responseContent = await response.Content.ReadAsStringAsync();
                            //Console.WriteLine("factura Code: " + factura.Folio);
                            Console.WriteLine(responseContent);

                        }
                    }
                }
            }
        }
        //credit note
        private static async Task ProcessNotaCredito()
        {

            ERPContext _Contextet = new ERPContext();
            ICollection<RefundCreditNoteVM> Result = new List<RefundCreditNoteVM>();
            IEnumerable<CFDI_Invoice> CustomerData = _Contextet.CFDI_Invoice.Where(a => a.Cat_SAT_TypeDocumentId_FK == 2
                                                                                    && a.Cat_SAT_TypeRelationId_FK == 1)
                                                                                    .OrderByDescending(a => a.Folio)
                                                                                    .ToList();


            var USD = _Contextet.ExchangeRateHistoric.Where(a => a.CurrencyId_FK == 2).ToList();
            using (var httpClient = new HttpClient())
            {
                var requestUri = "https://micamsalud.com.ar/lamex_api/creditnotes";
                var apiKey = "aa8e6670-dd5d-460b-aba5-c40b174fb9a7";

                foreach (var NotaCredito in CustomerData)
                {
                    List<int> InvoiceIdAPP = NotaCredito.InvoiceRelationNC.Where(w => w.InvoiceId_AP != null).Select(s => s.InvoiceId_AP.Value).ToList();
                    //var InvoiceAPP = _Contextet.CFDI_Invoice.Where(a => InvoiceIdAPP.Contains(a.Id)).Select(a => a.Company.CompanyStartFolio.PrefixInvoice + a.Folio).ToList();
                    var InvoiceAPP = _Contextet.CFDI_Invoice.Where(a => InvoiceIdAPP.Contains(a.Id)).Select(a => a.Company.CompanyStartFolio.PrefixInvoice + a.Folio).FirstOrDefault();

                    List<int> InvoiceIdOR = NotaCredito.InvoiceRelationNC.Where(w => w.InvoiceId_OR != null).Select(s => s.InvoiceId_OR.Value).ToList();
                    //var InvoiceOri = _Contextet.CFDI_Invoice.Where(a => InvoiceIdAPP.Contains(a.Id)).Select(a => a.Company.CompanyStartFolio.PrefixInvoice + a.Folio).ToList();
                    var InvoiceOri = _Contextet.CFDI_Invoice.Where(a => InvoiceIdAPP.Contains(a.Id)).Select(a => a.Company.CompanyStartFolio.PrefixInvoice + a.Folio).FirstOrDefault();

                    RefundCreditNoteVM CreditNote = new RefundCreditNoteVM(NotaCredito, USD, InvoiceAPP, InvoiceOri);
                    // Convertir el objeto RefundCreditNoteVM a JSON individual
                    string notCreditJson = JsonConvert.SerializeObject(CreditNote);

                    using (var request = new HttpRequestMessage(HttpMethod.Post, requestUri))
                    {
                        request.Headers.Add("XApiKey", apiKey);
                        request.Content = new StringContent(notCreditJson, System.Text.Encoding.UTF8, "application/json");

                        using (var response = await httpClient.SendAsync(request))
                        {
                            var responseContent = await response.Content.ReadAsStringAsync();
                            //Console.WriteLine("CREDIT NOTE Code: " + NotaCredito.Folio);
                            Console.WriteLine(responseContent);

                        }
                    }
                }
            }
        }
        #endregion


        #region Private
        public static KPI_SaleDetail Load_KPI_SaleDetail(CFDI_Invoice i, Currency USD_exchange, DateTime DateEnd)
        {
            ViewModels.KPI_SaleDetail sale = new ViewModels.KPI_SaleDetail
            {
                Invoice = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixInvoice, i.Folio)
            };

            sale.Invoice = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixInvoice, i.Folio);
            if (i.SAT_TypeDocument.Code == "E")
                sale.Invoice = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixCreditNote, i.Folio);
            sale.DateInvoice = i.Created_Date;
            sale.TypeOperarion = i.Cat_TypeInvoiceId_FK;
            sale.InvoiceId = i.Id;
            decimal Expense = 0;
            decimal POQty = 0;
            decimal InvQty = 0;
            string PurchaseOrder = "";
            if (i.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
            {
                sale.Order = string.Format("{0}{1}-{2}", i.Company.CompanyStartFolio.PrefixSale, i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Folio, i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Index);
                sale.SaleItemRequiredDate = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.RequiredDate;
                sale.SaleId = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.SA_SaleId_FK;
            }
            else
            {
                if (i.Cat_TypeInvoiceId_FK == 4)
                    sale.Order = Resource.Advance;
                else
                    sale.Order = Resource.Service;
            }

            if (i.Cat_TypeInvoiceId_FK == 1)
            {
                if (i.CFDI_InvoiceItem.FirstOrDefault().SaleItem != null)
                {
                    Warehouse_LotItem LotItemParent = new Warehouse_LotItem();
                    if (i.CFDI_InvoiceItem.Count > 0)
                        foreach (var it in i.CFDI_InvoiceItem)
                        {
                            InvQty += it.Quantity;
                            if (it.PickingListItem != null)
                            {
                                LotItemParent =Utilities.GetLotItemParent(it.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
                                if (LotItemParent.ReceptionItem.Count > 0)
                                {
                                    //LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PPInvoiceOC.Where(a=>a.)
                                    string folio = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixPurchaseOrder, LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio);
                                    if (!PurchaseOrder.Contains(folio))
                                    {
                                        if (LotItemParent.ReceptionItem.Count != 0)
                                        {
                                            POQty += LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PurchaseOrderItem.Sum(s => s.Quantity * (s.UnitOfMeasureConversion == null ? 1 : s.UnitOfMeasureConversion.Equivalent));
                                            Expense += LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PPInvoiceOC.Sum(s => s.Expense_Amount);
                                            PurchaseOrder += " " + folio;
                                        }
                                    }
                                }
                            }
                        }
                }
            }
            if (POQty > 0)
            {
                sale.Direct_POR = (decimal)((InvQty * 100) / POQty);
            }

            sale.TypeInvoiceId = i.Cat_TypeInvoiceId_FK.Value;
            sale.Seller = i.User.FullName;
            sale.SellerImagen = i.User.UserImagenPath;
            sale.SellerId = i.User.Id;
            if (i.CFDI_InvoiceItem.Any(a => a.SaleItem != null))
            {
                sale.Seller = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.User_Seller.FullName;
                sale.SellerImagen = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.User_Seller.UserImagenPath;
                sale.SellerId = i.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.SellerId_FK.Value;
            }
            sale.CustomerId = i.Cat_CustomerId_FK;
            sale.Customer = string.Format("{0}", i.Customer.Name);
            sale.Currency = string.Format("{0}", i.Currency.Code);
            sale.ExchangeRate = i.ExchangeRate;
            sale.Subtotal = Utilities._Tofixed(i.SubTotal, 2);

            #region obtenemos el IVA
            bool WithIVA = false;
            if (i.Cat_SAT_TypeDocumentId_FK == 2 && (i.Cat_TypeInvoiceId_FK == 2 || i.Cat_TypeInvoiceId_FK == 3))
            {
                if (i.SubTotal < i.Total)
                    WithIVA = true;

                sale.Seller = i.Customer.User.FullName;
                sale.SellerImagen = i.Customer.User.UserImagenPath;
                sale.SellerId = i.Customer.User.Id;
            }
            else
            {

                if (i.CustomerShipTo != null)
                {
                    sale.ShipTo = i.CustomerShipTo.Name;

                    if (!i.Customer.Foreign)
                    {
                        if (i.CustomerShipTo.TypeOperationId != 1)
                            WithIVA = true;
                    }
                }
                else if (i.CFDI_InvoiceItem.FirstOrDefault().PickingListItem != null)
                {
                    sale.ShipTo = i.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CustomerShipTo.Name;

                    if (!i.Customer.Foreign)
                    {
                        if (i.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Sale.CustomerShipTo.TypeOperationId != 1)
                            WithIVA = true;
                    }
                }
                else
                {
                    if (!i.Customer.Foreign)
                    {
                        if (i.Customer.CustomerShipTo.Any(a => a.TypeOperationId != 1))
                            WithIVA = true;
                    }
                }
            }

            if (WithIVA)
            {
                if (i.Cat_SAT_TypeDocumentId_FK == 2 && (i.Cat_TypeInvoiceId_FK == 2 || i.Cat_TypeInvoiceId_FK == 3))
                    sale.IVA = Utilities._Tofixed(i.IVA, 2);
                else
                    sale.IVA = Utilities._Tofixed(((sale.Subtotal * i.IVA) / 100), 2);
            }

            sale.IVA_MX = sale.IVA != 0 ? Utilities._Tofixed((sale.IVA * i.ExchangeRate), 2) : 0;
            #endregion

            sale.Total = Utilities._Tofixed(i.Total * i.ExchangeRate, 2);
            sale.ToPay = Utilities._Tofixed(i.ToPay * i.ExchangeRate, 2);

            sale.Subtotal_MX = sale.Subtotal * i.ExchangeRate;
            sale.Subtotal_USD = sale.Subtotal;

            if (sale.ExchangeRate == 1)
            {
                if (USD_exchange.ExchangeRateHistoric.Any(s => s.Created_Date == i.Created_Date.Date))
                {
                    sale.ExchangeRate = USD_exchange.ExchangeRateHistoric.Where(s => s.Created_Date == i.Created_Date.Date).FirstOrDefault().ExchangeRate;
                    sale.Subtotal_USD = sale.Subtotal / sale.ExchangeRate;
                }
            }

            //Utilidad
            sale.PU = Utilities._Tofixed(i.CFDI_InvoiceItem.Sum(s => s.UnitPrice * s.Quantity), 4);
            sale.PU_MXN = Utilities._Tofixed((sale.PU * i.ExchangeRate) / 1, 4);

            if (i.SAT_TypeDocument.Code != "E")
                sale.UnitCost = Utilities._Tofixed(i.CFDI_InvoiceItem.Sum(s => s.AverageCost * s.Quantity), 4);
            sale.Utility = Utilities._Tofixed(sale.PU_MXN - sale.UnitCost, 4);

            sale.Margen = new List<CommitionItemVM>();
            foreach (var item in i.CFDI_InvoiceItem)
            {
                if (item.PickingListItem != null)
                {
                    foreach (var pic in item.PickingListItem.PickingListItemLot)
                    {
                        sale.Margen.Add(new CommitionItemVM(item, pic, DateEnd, Expense));
                    }
                }
                else if (i.SAT_TypeDocument.Code == "E")
                {
                    if (i.Cat_TypeInvoiceId_FK != 2)
                    {

                        if (i.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.Where(w => w.Cat_ArticleId_FK == item.Cat_ArticleId_FK).FirstOrDefault().PickingListItem != null)
                        {
                            var picking = i.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.Where(w => w.Cat_ArticleId_FK == item.Cat_ArticleId_FK).FirstOrDefault().PickingListItem.PickingListItemLot;

                            Warehouse_LotItem LotItemParent = new Warehouse_LotItem();
                            LotItemParent =Utilities. GetLotItemParent(picking.FirstOrDefault().Warehouse_LotItem);
                            if (LotItemParent.ReceptionItem.Count > 0)
                            {
                                string folio = string.Format("{0}{1}", i.Company.CompanyStartFolio.PrefixPurchaseOrder, LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio);
                                if (!PurchaseOrder.Contains(folio))
                                {
                                    Expense += LotItemParent.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.PPInvoiceOC.Sum(s => s.Expense_Amount);
                                    PurchaseOrder += " " + folio;
                                }
                            }

                            foreach (var pic in picking)
                            {
                                sale.Margen.Add(new CommitionItemVM(item, pic, DateEnd, Expense));
                                break;
                            }
                        }
                    }
                    else
                        sale.Margen.Add(new CommitionItemVM(item, DateEnd, Expense));
                }
                else
                {
                    sale.Margen.Add(new CommitionItemVM(item, DateEnd, Expense));
                }

            }
            if (i.SAT_TypeDocument.Code != "E")
                if (sale.Margen.Sum(s => s.CostFinal) != 0)
                    sale.UnitCost = sale.Margen.Sum(s => s.CostFinal);
            sale.Utility = sale.Margen.Sum(s => s.Utility);

            if (i.Cat_TypeInvoiceId_FK == 2 || i.Cat_TypeInvoiceId_FK == 3)
            {
                if (sale.Total > 0)
                    sale.Total *= -1;
                sale.ToPay = 0;
                sale.PU_MXN *= -1;
                sale.UnitCost *= -1;
                if (sale.Utility > 0)
                    sale.Utility *= -1;
                sale.Subtotal *= -1;
                sale.IVA *= -1;
                sale.IVA_MX *= -1;
                sale.Subtotal_MX *= -1;
                sale.Subtotal_USD *= -1;
            }
            #region
            sale.NewClient = false;
            int TotalInvoice = i.Customer.CFDI_Invoice.Where(s => s.Created_Date <= DateEnd).Count();
            int TotalMount = i.Customer.CFDI_Invoice.Where(s => s.Created_Date.Month == DateEnd.Month && s.Created_Date.Year == DateEnd.Year).Count();

            if (TotalInvoice == TotalMount)
                sale.NewClient = true;
            #endregion

            return sale;
        }
        #endregion


    }
}
