using Hangfire;
using ITNS.ERP.Data;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.STP;
using ITNS.ERP.Services.Invoices;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Services.Stamped.Utilities;
//using ITNS.ERP.Services.UploadFIlesToSharePointService;
using ITNS.ERP.Web.Helpers.DownloadReports.Finance;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Finance.QuotesPrices;
using ITNS.ERP.Web.ViewModels.Logistic;
using ITNS.ERP.Web.ViewModels.ProviderP;
using ITNS.ERP.Web.ViewModels.Sales.Closed;
using ITNS.ERP.Web.ViewModels.Warehouses;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq; 
using System.Threading.Tasks;
using System.Transactions;

namespace ITNS.ERP.Web.Helpers
{
    public class RutingJobs
    {

        /*
        CRON explicacion 
                                   Allowed values    Allowed special characters   Comment

        |------------- second (optional)       0-59              * , - /                      
        | |------------- minute                0-59              * , - /                      
        | | |------------- hour                0-23              * , - /                      
        | | | |------------- day of month      1-31              * , - / L W ?                
        | | | | |------------- month           1-12 or JAN-DEC   * , - /                      
        | | | | | |------------- day of week   0-6  or SUN-SAT   * , - / # L ?                Both 0 and 7 means SUN
        | | | | | |
        * * * * * *
        */


        public void SyncCancelInvoicesSAT()
        {
            try
            { 
                //IDictionary<int, string> Companies = new Dictionary<int, string>();
                //using (ERPContext _context = new ERPContext())
                //{
                //    _context.Company.Where(a => a.Active).AsNoTracking().ToList().ForEach(company => Companies.Add(company.Id, company.Name));
                //}

                //int _minute = 0;
                //foreach(KeyValuePair<int, string> company in Companies)
                //{
                //    string Cron =string.Format("0 {0} 1/1 * * *",_minute);
                //    RecurringJob.AddOrUpdate<InvoiceCancelToProcesService>("SyncProcessCancelInvoicesSAT_"+company.Value, job => job.SyncCancelInvoiceSAT(company.Key), Cron, new RecurringJobOptions()
                //    {
                //        TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                //    });
                //    _minute += 20;
                //}

                RecurringJob.AddOrUpdate("SyncInvoicesCalcelSAT", () => Synchronizer.Program.CheckInvoiceSAT(), "0 0 1/1 * * *", new RecurringJobOptions() {
                    TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                });

            }
            catch(Exception e) { }
        }


   

        public void ResetPOS_NextFolioWarhouse()
        {
            RecurringJob.AddOrUpdate("ResetPOS_NextFolioWarhouse", () => ProgrammingJob.ResetPOS_NextFolioWarhouse(), "0 0 0 1 * *", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });
        }
         
        public void BoxCutGeneration()
        {
            try
            {
                string time = "0";

                using (ERPContext _context = new ERPContext())
                {
                    foreach (var e in _context.Company.Where(w => w.CompanySystemAlteration.Branch == true))
                    {
                        time = e.CompanyConfigPOS.BC_Time1;
                        RecurringJob.AddOrUpdate("BoxCutGeneration" + e.Id, () => ProgrammingJob.BoxCutGeneration(), "0 0 " + time + " 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        break;
                    }
                }

            }
            catch { }

        }
         
        public void BoxCutSinDeposito()
        {
            try
            {
                string time = "0";

                using (ERPContext _context = new ERPContext())
                {
                     foreach (var e in _context.Company.Where(w => w.CompanySystemAlteration.Branch == true && w.Active==true ))
                    {
                        time = _context.Company.Single(w => w.CompanySystemAlteration.Branch == true).CompanyConfigPOS.BC_Time2;
                        RecurringJob.AddOrUpdate("BoxCutSinDeposito" + e.Id, () => ProgrammingJob.BoxCutSinDeposito(), "0 0 " + time + " 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        break;
                    }
                }

            }
            catch { }
        }
         
        public void DataDump()
        {

            RecurringJob.AddOrUpdate("DataDumpLMX", () => ProgrammingJob.GenerateDataDump(), "0 0 2 1/1 * *", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });

            RecurringJob.AddOrUpdate("DataDumpLMX_OCByItems", () => ProgrammingJob.GenerateDataDumpOCByItems(), "0 20 2 1/1 * *", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });

            RecurringJob.AddOrUpdate("DataDumpLMX_Logistica", () => ProgrammingJob.GenerateDataDumpLogistic(), "0 40 2 1/1 * *", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });

            RecurringJob.AddOrUpdate("DataDumpLMX_Fletes", () => ProgrammingJob.GenerateDataDumpFletes(), "0 25 2 1/1 * *", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });
            RecurringJob.AddOrUpdate("DataDumpLMX_PortalFacturaProveedor", () => ProgrammingJob.GenerateDataDumpPPInvoice(), "0 30 2 1/1 * *", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });

        }
         
        public void Inventory()
        {
            try
            {
                string time = "0";

                using (ERPContext _context = new ERPContext())
                {
                    foreach (var e in _context.Company.Where(w => w.CompanySystemAlteration.Branch == true))
                    {
                        time = e.CompanyConfigPOS.TimePreInventory;  /// agregar el time  "0 0 " + time + " 1 * *"  "31 20 * * *"   "0 0 " + time + " * * 6"
                        RecurringJob.AddOrUpdate("Inventory" + e.Id, () => ProgrammingJob.GenerateInventory(), "0 " + time + " * * 1", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        break;

                    }
                }

            }
            catch { }
        }
        //public void SyncHit()
        //{
        //    try
        //    {
        //        string time = "0";

        //        using (ERPContext _context = new ERPContext())
        //        {
        //            foreach (var e in _context.Company.Where(w => w.CompanySystemAlteration.Branch == true))
        //            {
                       
        //                RecurringJob.AddOrUpdate("SyncHit" + e.Id, () => ProgrammingJob.SyncHit(), "0 2 * * *", new RecurringJobOptions
        //                {
        //                    TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
        //                });
        //                break;

        //            }
        //        }

        //    }
        //    catch { }
        //}


        public void SyncPosCredit(bool ProjectInProduction)
        {
            RecurringJob.AddOrUpdate("Credito_RecordatorioPago", () => ITNS.ERP.Synchronizer.PosCredit.Program.RecordatorioPago(), "0 0 10 1/1 * *", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });

            RecurringJob.AddOrUpdate("Credito_RevisionCredito", () => ITNS.ERP.Synchronizer.PosCredit.Program.RevisionDeCredito(), "0 15 0 1/1 * *", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });

            RecurringJob.AddOrUpdate<ISTPService>("Service_Failure_Notification", service => service.NotifyIfServiceFails(ProjectInProduction), "0 */5 * * * *", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });
            RecurringJob.AddOrUpdate("Credito_AddConciliacionSTP", () => ITNS.ERP.Synchronizer.PosCredit.Program.AddConciliacionSTP(), "0 0 6,18 1/1 * 1-6", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });

            //RecurringJob.AddOrUpdate("Credito_SendCreditosandAmortizacionesMoonFlow", () => ITNS.ERP.Synchronizer.PosCredit.Program.SendCreditosandAmortizacionesMoonFlow(), "0 0 7,13,19 1/1 * *", new RecurringJobOptions
            //{
            //    TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            //});

            RecurringJob.AddOrUpdate("Credito_SendEmailExcelAuditoria", () => ITNS.ERP.Synchronizer.PosCredit.Program.SendExcelAuditoria(), "0 0 2 1/1 * *", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });

            RecurringJob.AddOrUpdate<IConvenioComisionesService>("Credito_SendEmailExcelTransactionsByDay", service => service.SendExcelReconcileCommissionsByDay(), "0 0 22 1/1 * *", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });
            //RecurringJob.AddOrUpdate("Credito_SendEmailExcelComisionByMonthly", () => ITNS.ERP.Synchronizer.PosCredit.Program.SendExcelReconcileCommissionsByMonthly(), "0 0 0 1 * *", new RecurringJobOptions
            //{
            //    TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            //});
            RecurringJob.AddOrUpdate<IReportsCreditsService>("Credito_SendEmailReportCollectionActivateWithDelay", service => service.ProcessSendReportCollection(), "0 0 3 1/1 * *", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });
        }

        public void SyncPosCreditLessPago()
        {
            RecurringJob.AddOrUpdate("SendLessPagoInvoice", () => ProgrammingJob.SendLessPagoInvoice(), "0 */5 * * * *", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });
            RecurringJob.AddOrUpdate("SendLessPagoCP", () => ProgrammingJob.SendLessPagoCP(), "0 */5 * * * *", new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
            });
        }

        public static class ProgrammingJob
        {

            #region Cortes de caja
            public static void ResetPOS_NextFolioWarhouse()
            {
                try
                {
                    using (ERPContext _context = new ERPContext())
                    {

                        foreach (var e in _context.Company.Where(w => w.CompanySystemAlteration.Branch == true))
                        {
                            List<Warehouse> items = e.Warehouse.Where(w => w.Active == true).ToList();
                            foreach (var item in items)
                            {
                                try
                                {
                                    string NF = "1" + item.Code + DateTime.Now.ToString("yyMM") + "0001";
                                    item.POS_NextFolio = Convert.ToDouble(NF);
                                }
                                catch { }
                            }
                        }

                        _context.SaveChanges();
                    }
                }
                catch { }
            }

            public static void BoxCutGeneration()
            {
                try
                {
                    DateTime time = DateTime.Now.Date;
                    using (ERPContext _context = new ERPContext())
                    {
                        foreach (var e in _context.Company.Where(w => w.CompanySystemAlteration.Branch == true))
                        {
                            string timeConf = e.CompanyConfigPOS.BC_Time1;
                            TimeSpan ConfTimer1 = new TimeSpan(Convert.ToInt32(timeConf) - 1, 0, 0);
                            TimeSpan ConfTimer2 = new TimeSpan(Convert.ToInt32(timeConf), 50, 0);

                            TimeSpan timeNow = DateTime.Now.TimeOfDay;
                            if (timeNow >= ConfTimer1 && timeNow <= ConfTimer2)
                            {
                                List<Warehouse> items = _context.Warehouse.Where(w => w.Cat_CompanyId_FK == e.Id && w.BranchType.Code == "2" && w.Active == true
                                /*&& !w.BoxCut.Any(a => a.Created_Date >= time)*/).ToList();
                                foreach (var item in items)
                                {
                                    decimal P = 0, R = 0;
                                    try
                                    {
                                        if (item.BoxCut.Where(w => w.Created_Date >= time).Count() == 0)
                                        {
                                            #region Validacion y Alta de retiro 
                                            try
                                            {
                                                P = _context.SA_POSPaymentsMethod.Where(w => w.SA_POS.Cat_BranchOfficeId_FK == item.Id
                                              && w.Cat_RetailPaymentMethodId_FK == 1
                                              && w.Created_Date >= time).Sum(s => s.Amount);
                                            }
                                            catch
                                            { }
                                            R = item.Withdrawal.Where(w => w.Created_Date >= time).Sum(s => s.Total);

                                            if (P != R)
                                            {

                                                var CurrentFolio = _context.Withdrawal.Where(a => a.Warehouse.Cat_CompanyId_FK == item.Cat_CompanyId_FK
                                                && a.WHS_WarehouseId_FK == item.Id).Max(a => (int?)a.Folio) ?? 0;
                                                //(P - R)
                                                Withdrawal W = new Withdrawal();
                                                W.Folio = CurrentFolio + 1;
                                                W.Total = (P - R);
                                                W.Created_Date = DateTime.Now;
                                                W.Created_User = 1;
                                                W.WHS_WarehouseId_FK = item.Id;

                                                List<WithdrawalBillVM> CB = new List<WithdrawalBillVM>();
                                                foreach (var b in _context.CurrencyBill.Where(w => w.Cat_CurrencyId_FK == 1))
                                                {
                                                    WithdrawalBill WB = new WithdrawalBill();
                                                    WB.Total = b.Code == "1" ? (P - R) : 0;
                                                    WB.Cat_CurrencyBillId_FK = b.Id;
                                                    WB.Created_Date = DateTime.Now;
                                                    WB.Created_User = 1;
                                                    W.WithdrawalBill.Add(WB);
                                                }
                                                _context.Withdrawal.Add(W);
                                            }

                                            #endregion

                                            #region Alta de Corte de Caja
                                            var CurrentFolioBoxCut = _context.BoxCut.Where(a => a.Warehouse.Cat_CompanyId_FK == item.Cat_CompanyId_FK
                                            && a.WHS_WarehouseId_FK == item.Id).Max(a => (int?)a.Folio) ?? 0;

                                            BoxCut BC = new BoxCut();
                                            BC.Complet = true;
                                            BC.Status = StatusBoxCut.Automatico;
                                            BC.Created_Date = DateTime.Now;
                                            BC.Created_User = 1;
                                            BC.Folio = CurrentFolioBoxCut + 1;
                                            BC.WHS_WarehouseId_FK = item.Id;
                                            BC.Difference = 0;

                                            foreach (var b in _context.RetailPaymentMethod.Where(w => w.Active == true && w.Cat_CompanyId_FK == item.Cat_CompanyId_FK))
                                            {
                                                BoxCutItem BCI = new BoxCutItem();

                                                if (_context.SA_POSPaymentsMethod.Any(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                       && w.SA_POS.BoxCutPOS.Count() == 0 && w.SA_POS.Cat_BranchOfficeId_FK == item.Id
                                                       && w.Created_Date >= time))
                                                    if (_context.SA_POSPaymentsMethod.Any(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                        && w.SA_POS.BoxCutPOS.Count() == 0
                                                        && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == item.Id))
                                                    {
                                                        BCI.TotalSystem = _context.SA_POSPaymentsMethod.Where(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                         && w.SA_POS.BoxCutPOS.Count() == 0
                                                         && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == item.Id)
                                                        .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);
                                                        BCI.Total = BCI.TotalSystem;

                                                        if (b.Currency.ExchangeRate != 1)
                                                        {
                                                            BCI.Total = _context.SA_POSPaymentsMethod.Where(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                                         && w.SA_POS.BoxCutPOS.Count() == 0
                                                                         && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == item.Id)
                                                                        .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.Amount * -1) : s.Amount);
                                                        }
                                                        else
                                                        {
                                                            BCI.Total = BCI.TotalSystem;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        BCI.TotalSystem = 0;
                                                        BCI.Total = 0;
                                                    }


                                                BCI.Created_Date = DateTime.Now;
                                                BCI.Created_User = 1;
                                                BCI.Cat_RetailPaymentMethodId_FK = b.Id;
                                                BCI.ExchangeRate = b.Currency.ExchangeRate;
                                                BC.BoxCutItem.Add(BCI);
                                            }

                                            #endregion Alta de Corte de Caja
                                            foreach (var w in _context.Warehouse.Single(s => s.Id == item.Id).Withdrawal.Where(w => w.Created_Date >= time && w.BoxCutWithdrawal.Count() == 0))
                                            {
                                                BoxCutWithdrawal BCW = new BoxCutWithdrawal();
                                                BCW.POS_WithdrawalId_FK = w.Id;
                                                if (w.Id != 0)
                                                    BC.BoxCutWithdrawal.Add(BCW);
                                            }

                                            foreach (var b in _context.SA_POS.Where(w => w.Cat_BranchOfficeId_FK == item.Id
                                              && w.BoxCutPOS.Count() == 0
                                              && w.Created_Date >= time))
                                            {
                                                BoxCutPOS BCI = new BoxCutPOS();
                                                BCI.SA_POSId_FK = b.Id;
                                                BC.BoxCutPOS.Add(BCI);
                                            }

                                            _context.BoxCut.Add(BC);
                                        }
                                        else
                                        {

                                            if (_context.SA_POSPaymentsMethod.Where(w => w.SA_POS.Cat_BranchOfficeId_FK == item.Id
                                               && w.Cat_RetailPaymentMethodId_FK == 1 && w.SA_POS.BoxCutPOS.Count() == 0
                                               && w.Created_Date >= time).Count() != 0)
                                            {
                                                #region Validacion y Alta de retiro 
                                                try
                                                {
                                                    P = _context.SA_POSPaymentsMethod.Where(w => w.SA_POS.Cat_BranchOfficeId_FK == item.Id
                                                  && w.Cat_RetailPaymentMethodId_FK == 1 && w.SA_POS.BoxCutPOS.Count() == 0
                                                  && w.Created_Date >= time).Sum(s => s.Amount);
                                                }
                                                catch
                                                { }
                                                R = item.Withdrawal.Where(w => w.Created_Date >= time && w.BoxCutWithdrawal.Count() == 0).Sum(s => s.Total);

                                                if (P != R)
                                                {

                                                    var CurrentFolio = _context.Withdrawal.Where(a => a.Warehouse.Cat_CompanyId_FK == item.Cat_CompanyId_FK
                                                    && a.WHS_WarehouseId_FK == item.Id).Max(a => (int?)a.Folio) ?? 0;
                                                    //(P - R)
                                                    Withdrawal W = new Withdrawal();
                                                    W.Folio = CurrentFolio + 1;
                                                    W.Total = (P - R);
                                                    W.Created_Date = DateTime.Now;
                                                    W.Created_User = 1;
                                                    W.WHS_WarehouseId_FK = item.Id;

                                                    List<WithdrawalBillVM> CB = new List<WithdrawalBillVM>();
                                                    foreach (var b in _context.CurrencyBill.Where(w => w.Cat_CurrencyId_FK == 1))
                                                    {
                                                        WithdrawalBill WB = new WithdrawalBill();
                                                        WB.Total = b.Code == "1" ? (P - R) : 0;
                                                        WB.Cat_CurrencyBillId_FK = b.Id;
                                                        WB.Created_Date = DateTime.Now;
                                                        WB.Created_User = 1;
                                                        W.WithdrawalBill.Add(WB);
                                                    }
                                                    _context.Withdrawal.Add(W);
                                                }

                                                #endregion

                                                #region Alta de Corte de Caja
                                                var CurrentFolioBoxCut = _context.BoxCut.Where(a => a.Warehouse.Cat_CompanyId_FK == item.Cat_CompanyId_FK
                                                && a.WHS_WarehouseId_FK == item.Id).Max(a => (int?)a.Folio) ?? 0;

                                                BoxCut BC = new BoxCut();
                                                BC.Complet = true;
                                                BC.Status = StatusBoxCut.Automatico;
                                                BC.Created_Date = DateTime.Now;
                                                BC.Created_User = 1;
                                                BC.Folio = CurrentFolioBoxCut + 1;
                                                BC.WHS_WarehouseId_FK = item.Id;
                                                BC.Difference = 0;

                                                foreach (var b in _context.RetailPaymentMethod.Where(w => w.Active == true && w.Cat_CompanyId_FK == item.Cat_CompanyId_FK))
                                                {
                                                    BoxCutItem BCI = new BoxCutItem();

                                                    if (_context.SA_POSPaymentsMethod.Any(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                           && w.SA_POS.BoxCutPOS.Count() == 0 && w.SA_POS.Cat_BranchOfficeId_FK == item.Id
                                                           && w.Created_Date >= time))
                                                        if (_context.SA_POSPaymentsMethod.Any(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                            && w.SA_POS.BoxCutPOS.Count() == 0
                                                            && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == item.Id))
                                                        {
                                                            BCI.TotalSystem = _context.SA_POSPaymentsMethod.Where(w => w.Cat_RetailPaymentMethodId_FK == b.Id
                                                             && w.SA_POS.BoxCutPOS.Count() == 0
                                                             && w.Created_Date >= time && w.SA_POS.Cat_BranchOfficeId_FK == item.Id).Sum(s => s.AmountMXN);
                                                            BCI.Total = BCI.TotalSystem;
                                                        }
                                                        else
                                                        {
                                                            BCI.TotalSystem = 0;
                                                            BCI.Total = 0;
                                                        }


                                                    BCI.Created_Date = DateTime.Now;
                                                    BCI.Created_User = 1;
                                                    BCI.Cat_RetailPaymentMethodId_FK = b.Id;
                                                    BCI.ExchangeRate = b.Currency.ExchangeRate;
                                                    BC.BoxCutItem.Add(BCI);
                                                }

                                                #endregion Alta de Corte de Caja
                                                foreach (var w in _context.Warehouse.Single(s => s.Id == item.Id).Withdrawal.Where(w => w.Created_Date >= time && w.BoxCutWithdrawal.Count() == 0))
                                                {
                                                    BoxCutWithdrawal BCW = new BoxCutWithdrawal();
                                                    BCW.POS_WithdrawalId_FK = w.Id;
                                                    if (w.Id != 0)
                                                        BC.BoxCutWithdrawal.Add(BCW);
                                                }

                                                foreach (var b in _context.SA_POS.Where(w => w.Cat_BranchOfficeId_FK == item.Id
                                                  && w.BoxCutPOS.Count() == 0
                                                  && w.Created_Date >= time))
                                                {
                                                    BoxCutPOS BCI = new BoxCutPOS();
                                                    BCI.SA_POSId_FK = b.Id;
                                                    BC.BoxCutPOS.Add(BCI);
                                                }

                                                _context.BoxCut.Add(BC);
                                            }
                                        }

                                    }
                                    catch (Exception es)
                                    { }
                                }
                            }
                        }
                        _context.SaveChanges();
                    }

                    using (ERPContext _context = new ERPContext())
                    {
                        foreach (var e in _context.Company.Where(w => w.CompanySystemAlteration.Branch == true))
                        {
                            foreach (var BC in _context.BoxCut.Where(w => w.Created_Date >= time && w.Warehouse.Cat_CompanyId_FK == e.Id).ToList())
                            {
                                foreach (var w in _context.Warehouse.Single(s => s.Id == BC.WHS_WarehouseId_FK).Withdrawal.Where(w => w.Created_Date >= time && w.BoxCutWithdrawal.Count() == 0))
                                {
                                    BoxCutWithdrawal BCW = new BoxCutWithdrawal();
                                    BCW.POS_WithdrawalId_FK = w.Id;
                                    if (w.Id != 0)
                                        BC.BoxCutWithdrawal.Add(BCW);
                                }
                            }
                        }
                        _context.SaveChanges();
                    }
                }
                catch (Exception e) { }
            }

            public static void BoxCutSinDeposito()
            {
                try
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        foreach (var e in _context.Company.Where(w => w.CompanySystemAlteration.Branch == true && w.Active == true && w.CompanySystemAlteration.POSType != 2))
                        {
                            string timeConf = e.CompanyConfigPOS.BC_Time2;
                            TimeSpan ConfTimer1 = new TimeSpan(Convert.ToInt32(timeConf) - 1, 0, 0);
                            TimeSpan ConfTimer2 = new TimeSpan(Convert.ToInt32(timeConf), 50, 0);

                            TimeSpan timeNow = DateTime.Now.TimeOfDay;
                            if (timeNow >= ConfTimer1 && timeNow <= ConfTimer2)
                            {

                                List<int> Id = new List<int>();

                                foreach (var bc in _context.BoxCut.Where(w => w.Warehouse.Cat_CompanyId_FK == e.Id && (w.Status == StatusBoxCut.Automatico ||
                                w.Status == StatusBoxCut.Incompleto) && w.BoxCutItem.Sum(s => s.TotalSystem) != 0))
                                {
                                    bc.Status = StatusBoxCut.SinDeposito;
                                    bc.Modified_Date = DateTime.Now;
                                    bc.Modified_User = 1;
                                    Id.Add(bc.Id);
                                }
                                foreach (var bc in _context.Plaza.Where(w => w.Cat_CompanyId_FK == e.Id && w.Active == true))
                                {
                                    Id = new List<int>();
                                    Id.AddRange(_context.BoxCut.Where(w => (w.Status == StatusBoxCut.SinDeposito && w.Warehouse.Cat_PlazaId_FK == bc.Id)).Select(s => s.Id));
                                    //_NotificationServices.BoxCutSinDeposito(Id);
                                }
                            }
                        }
                        _context.SaveChanges();
                    }
                }
                catch (Exception e)
                { }
            }
            #endregion

            #region Sincronizador ERP
            public static async Task Syncronizador()
            {
                await Task.Run(() =>
                {

                    try
                    {

                        Console.WriteLine("iniciando sincronizacion....");

                        string FileLoc = ConfigurationManager.AppSettings["FilesLocation"];

                        Synchronizer.Program.OnlyFIlesCreate_hubSPot = ConfigurationManager.AppSettings["HubSpotOnlyFilesGenerate"] == "True";
                        string UrlHubSpot = ConfigurationManager.AppSettings["HubSpot_Url"], ApiKeyHubSpot = ConfigurationManager.AppSettings["HubSpot_Key"];
                         
                        Synchronizer.Program.GetTCBanxico();
                        Synchronizer.Program.UpdateRecords();///SyncPOL 
                        Synchronizer.Program.AddWarehouseHistorical();
                        Synchronizer.Program.CheckInvoiceSAT();
                        Synchronizer.Program.AddCXC_CXPHistorical();
                        Synchronizer.Program.AddPoItemHistorical();
                        Synchronizer.Program.POExternal();
                        Synchronizer.Program.PPortal_Create_police();
                        Synchronizer.Program.Checks_update_password();

                        if (string.IsNullOrEmpty(FileLoc) || string.IsNullOrEmpty(UrlHubSpot) || string.IsNullOrEmpty(ApiKeyHubSpot))
                        {
                            Synchronizer.Program.AddLog2("Sync Reports: No fue posible leer el archivo de configuracion");
                        }
                        else
                        {
                            if (!System.IO.Directory.Exists(FileLoc))
                                System.IO.Directory.CreateDirectory(FileLoc);
                            Console.WriteLine("Wiiii empezo sincronizar hubspot");
                            Synchronizer.Program.SyncHubSpot(UrlHubSpot, ApiKeyHubSpot);
                        }

                    }
                    catch { }
                });
            } 
            #endregion

            public static void GenerateDataDump()
            {

                try
                {
                    string PathToSaveFile = ConfigurationManager.AppSettings["FilesLocation"];

                    List<Article> Items = new List<Article>();
                    byte[] ItemFileBytes = null;
                    byte[] HisoticalWHSFileBytes = null;

                    List<WarehouseItem_Historical> ListHisoticalWHS = new List<WarehouseItem_Historical>();
                    using (ERPContext _context = new ERPContext())
                    {
                        Items = _context.Article.Where(a => a.Cat_CompanyId_FK == 1).AsNoTracking().ToList();//LMX  
                        ItemFileBytes = Helpers.DownloadReports.Catalog.ItemsReports.GetExcelItems(Items);

                    }

                    File.WriteAllBytes(PathToSaveFile + @"\Catalogo_productos.xlsx", ItemFileBytes);

                    using (ERPContext eRPContext = new ERPContext())
                    {
                        ListHisoticalWHS = eRPContext.WarehouseItem_Historical.Where(a => a.WarehouseItem.Warehouse.Cat_CompanyId_FK == 1)
                                                                          .OrderBy(a => a.WarehouseItem.WHS_WarehouseId_FK)
                                                                          .ThenBy(a => a.WarehouseItem.Cat_ArticleId_FK)
                                                                          //.AsNoTracking()
                                                                          .ToList();


                        HisoticalWHSFileBytes = Helpers.DownloadReports.Warehouse.HistoricWarehouseReports.GetExcelHistoricWarehouse(ListHisoticalWHS);
                    }



                    File.WriteAllBytes(PathToSaveFile + @"\Inventario_por_fecha.xlsx", HisoticalWHSFileBytes);



                }
                catch (Exception e) { }

            } 
            public static void GenerateDataDumpOCByItems()
            {


                string PathToSaveFile = ConfigurationManager.AppSettings["FilesLocation"];
                byte[] ExcelData = null;

                List<ReportQPPOVM> Result = new List<ReportQPPOVM>();
                List<WarehouseLotVM> ResultCMP = new List<WarehouseLotVM>();

                using (ERPContext eRPContext = new ERPContext())
                {

                    var WHSItems = eRPContext.Warehouse_LotItem.Where(a =>
                              a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == 1 &&
                             ((a.CurrentQuantity > 0 && a.Warehouse_Reserved == null) ||
                              (a.CurrentQuantity > 0 && a.Warehouse_Reserved != null) ||
                              (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                              ))
                               .ToList();
                    foreach (var item in WHSItems)
                    {
                        var I = new WarehouseLotVM(item);
                        if (!ResultCMP.Any(a => a.WarehouseItemId == I.WarehouseItemId && a.POId == I.POId))
                        {
                            ResultCMP.Add(I);
                        }
                    }


                    var _PosId = ResultCMP.Select(s => s.POId).ToList();



                    var Pos = eRPContext.PurchaseOrderItem.Where(a => a.PurchaseOrder.Cat_CompanyId_FK == 1 &&
                                                            a.PurchaseOrder.ArticleService == true &&
                                                            a.PurchaseOrder.Sys_PurchaseStatusId_FK != 26 &&
                                                            a.PurchaseOrder.City != null &&
                                                             (a.PurchaseOrder.Received == null || a.PurchaseOrder.Received == false
                                                          || (_PosId.Contains(a.PO_PurchaseOrderId_FK))
                                                              )
                                                            )

                                                  .OrderByDescending(a => a.PurchaseOrder.Folio)
                                               .ToList();
                    

                    foreach (var item in Pos)
                    {
                        if (ResultCMP.Any(a => a.POId == item.PO_PurchaseOrderId_FK && a.ArticleId == item.Cat_ArticleId_FK))
                        {
                            foreach (var RCMP in ResultCMP.Where(a => a.POId == item.PO_PurchaseOrderId_FK && a.ArticleId == item.Cat_ArticleId_FK))
                            {
                                Result.Add(new ReportQPPOVM(item, RCMP));
                            }
                        }
                        else if (!ResultCMP.Any(a => a.POId == item.PO_PurchaseOrderId_FK))
                        {
                            Result.Add(new ReportQPPOVM(item, ResultCMP));
                        }
                    }

                    Result = Result.Where(w => w.Stock).ToList();

                }

                ExcelData = Helpers.DownloadReports.Finance.ReportPurchaeOrderArticles.GetExcelData(Result);

                File.WriteAllBytes(PathToSaveFile + @"\Orden_de_compra_articulos.xlsx", ExcelData);



            }
            public static void GenerateDataDumpLogistic()
            {

                string PathToSaveFile = ConfigurationManager.AppSettings["FilesLocation"];

                byte[] ExcelData = null;

                //DateTime DateStart = DateTime.Now.AddMonths(-3);
                DateTime DateStart = new DateTime(2020, 08, 01);
                DateTime DateEnd = DateTime.Now.AddMonths(4);




                List<LogisticVM> result = new List<LogisticVM>();
                using (ERPContext eRPContext = new ERPContext())
                {
                    int WeekParam = 0;
                    bool UserInRole = false;
                    eRPContext.Logistic.Where(w => w.ETA >= DateStart && w.ETA <= DateEnd &&
                                              ((w.UserManager_Id_FK == 1 && UserInRole) || UserInRole == false) &&
                                              (w.Sys_StatusId_FK == 2 || w.Sys_StatusId_FK == 4 || w.Sys_StatusId_FK == 5 || w.Sys_StatusId_FK == 1)
                                              )//.AsNoTracking()
                                              .ToList()
                                              .ForEach(l => result.Add(new LogisticVM(l, true, WeekParam)));

                    eRPContext.PurchaseOrder.Where(a => a.RequiredDate >= DateStart &&
                                                        a.RequiredDate <= DateEnd &&
                                                        a.Logistic.Count() == 0 &&
                                                        //a.Received!=true &&
                                                        a.Sys_PurchaseStatusId_FK == 24
                                                        ).Include(i=> i.Provider.ProviderLogistic.Select(s=> s.TypeLogistic))
                                                        //.AsNoTracking()
                                                        .ToList()
                                                        .ForEach(po => result.Add(new LogisticVM(po)));

                    ExcelData = Helpers.DownloadReports.Logistic.LogisticReport.GetExcelData(result);




                  

                    File.WriteAllBytes(PathToSaveFile + @"\Logistica.xlsx", ExcelData);


                }

            }
            public static void GenerateInventory()
            {
                try
                {
                    using (ERPContext _context = new ERPContext())
                    {

                        foreach (var e in _context.Company.Where(w => w.CompanySystemAlteration.Branch == true))
                        {

                            DateTime time = DateTime.Now;
                            List<Warehouse> items = _context.Warehouse
                                .Where(w => w.Cat_CompanyId_FK == e.Id 
                                && w.Active==true
                                && w.BranchType.Code == "2" // solo de tipo sucursal
                                )
                                .ToList();


                            List<PreInventoryPorgram_Inventory> itemsPre = _context.PreInventoryPorgram_Inventory
                                .Where(w => w.PreInventoryProgram.Warehouse.Cat_CompanyId_FK == e.Id 
                                //&& 
                               /// w.InventoryId_Fk == null 
                                && !w.IsClosed
                                )
                                .ToList();

                            foreach (var ip in itemsPre)
                            {
                                ip.IsClosed = true;
                            }


                            List<Warehouse> copiedItems = new List<Warehouse>(items);
                            var PreInventoryprogram = _context.PreInventorySchedule.Where(z => z.Active).ToList();

                            CultureInfo ci = CultureInfo.CurrentCulture;
                            int currentWeek = ci.Calendar.GetWeekOfYear(DateTime.Now, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);


                            foreach (var item in copiedItems)
                            {
                                var MaxFolio = _context.PreInventoryProgram.Where(a => a.WHS_WarehouseId_FK == item.Id).Select(a => a.Folio).DefaultIfEmpty(0).Max() + 1;

                                var PIP = new PreInventoryProgram
                                {
                                    Folio = MaxFolio,
                                    WHS_WarehouseId_FK = item.Id,
                                    Week = currentWeek,
                                    Created_User = 1,
                                    Created_Date = DateTime.Now
                                };

                                foreach (var item2 in PreInventoryprogram)
                                {
                                    PreInventoryPorgram_Inventory PPIP = new PreInventoryPorgram_Inventory();

                                    PPIP.PreInventoryProgramId_Fk = PIP.Id;
                                    PPIP.PreInventory_ScheduleId_Fk = item2.Id;
                                    PPIP.IsClosed = false;
                                    PIP.PreInventoryPorgram_Inventory.Add(PPIP);


                                }
                                _context.PreInventoryProgram.Add(PIP);

                            }

                        }
                        _context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            } 
            public static void GenerateDataDumpFletes()
            {
                try
                {
                    string PathToSaveFile = ConfigurationManager.AppSettings["FilesLocation"];
                    List<FreightVM> lst_FreightVM = new List<FreightVM>();
                    using (ERPContext eRPContext = new ERPContext())
                    {
                        eRPContext.Freight.ToList().ForEach(a => lst_FreightVM.Add(new FreightVM(a)));
                    }

                    byte[] ExcelData = QuotesPrices.GetExcelData(lst_FreightVM);

                    File.WriteAllBytes(PathToSaveFile + @"\Fletes.xlsx", ExcelData);
                }
                catch
                {


                }

            } 
            public static void GenerateDataDumpPPInvoice()
            {

                string PathToSaveFile = ConfigurationManager.AppSettings["FilesLocation"];

                byte[] ExcelData = null;

                //DateTime DateStart = DateTime.Now.AddMonths(-3);
                DateTime DateStart = new DateTime(2020, 08, 01);
                DateTime DateEnd = DateTime.Now;




                List<PPInvoiceVM> lstPPInvoices = new List<PPInvoiceVM>();
                using (ERPContext eRPContext = new ERPContext())
                {


                    string PrefixPO = eRPContext.Company.FirstOrDefault().CompanyStartFolio.PrefixPurchaseOrder;
                    eRPContext.PPInvoice.Where(a => a.InvoiceDate > DateStart &&
                                                  a.InvoiceDate <= DateEnd &&
                                                  a.Advance == false &&
                                                  a.Cat_TypeInvoiceId_FK == 1//Producto
                                                  )
                                        .ToList()
                                        .ForEach(invoice =>
                                        {
                                            var ppInv = new PPInvoiceVM(invoice, PrefixPO, "", false);
                                            if (ppInv.FromPortalP || ppInv.Third_Parties)
                                            {
                                                ppInv.Policy = eRPContext.SyncPOL.Where(s => s.ReferenceId == ppInv.ID &&
                                                                                            (s.Sys_PolicyProcessTypeId_FK == 220 ||
                                                                                              s.Sys_PolicyProcessTypeId_FK == 221 ||
                                                                                              s.Sys_PolicyProcessTypeId_FK == 222 ||
                                                                                              s.Sys_PolicyProcessTypeId_FK == 224 ||
                                                                                              s.Sys_PolicyProcessTypeId_FK == 223))
                                                                                    .Any();
                                            }
                                            lstPPInvoices.Add(ppInv);
                                        });


                    ExcelData = Helpers.DownloadReports.ProviderP.InvoicesProvider.GetExcelData(lstPPInvoices);

                    File.WriteAllBytes(PathToSaveFile + @"\Portal_Facturas .xlsx", ExcelData);


                }

            }

          




            #region LessPago 
            #region Facturacion
            public static void SendLessPagoInvoice()
            {
                using (ERPContext _context = new ERPContext())
                {
                    var ListPending = _context.CreFacturacionSolicitud.Where(s => s.Estatus == CreFacturacionEstatus.Solicitado && s.TypeInvoiceId_FK == 5 && s.SAT_TypeDocumentId_FK == 1).ToList();
                    foreach (var Inv in ListPending)
                    { 
                            #region ProcesoPrincipal 
                            int Folio = NextFolio(_context, Inv.Warehouse.Cat_CompanyId_FK);
                            CFDI_Invoice NewInvoice = new CFDI_Invoice
                            {
                                Folio = Folio,
                                Cat_CustomerId_FK = Inv.CustomerId_FK,
                                Cat_CurrencyId_FK = 1,
                                ExchangeRate = 1,
                                Observations = Inv.Observaciones,
                                SubTotal = Inv.Subtotal,
                                Total = Inv.Total,
                                ToPay = Inv.Total,
                                Created_Date = DateTime.Now,
                                Created_User = 1,
                                Cat_PaymentTermsId_FK = Inv.Customer.Cat_PaymentTermsId_FK,
                                Cat_SAT_WayToPayId_FK = Inv.Customer.Cat_SAT_WayToPayId_FK.Value,
                                Cat_SAT_PaymentMethodId_FK = Inv.Customer.Cat_SAT_PaymentMethodId_FK.Value,
                                Cat_SAT_UseCFDIId_FK = Inv.Customer.Cat_SAT_UseCFDIId_FK.Value,
                                CAT_CreditNoteConceptId_FK = 3,
                                Cat_SAT_TypeRelationId_FK = 6,
                                Cat_SAT_TypeDocumentId_FK = Inv.SAT_TypeDocumentId_FK,
                                InvoiceStatusId_FK = 1,
                                Cat_TypeInvoiceId_FK = Inv.TypeInvoiceId_FK,
                                PurchaseOrder = "",
                                Cat_CustomerShipToId_FK = Inv.Customer.CustomerShipTo.FirstOrDefault().Id,
                                LastMonthExchangeRate = 1,
                                SA_SaleReferenceId_FK = null,
                                ZeroRate = false
                            };
                            ICollection<CFDI_InvoiceItem> items = new List<CFDI_InvoiceItem>();
                            foreach (var i in Inv.DetalleVenta)
                            {
                                items.Add(new CFDI_InvoiceItem()
                                {
                                    Quantity = i.Cantidad,
                                    UnitPrice = i.ValorUnitario,
                                    AverageCost = 0,
                                    Cat_ArticleId_FK = i.ArticleId_FK,
                                    Observations = i.Descripcion,
                                    Amount = i.ValorUnitario,
                                    IVA = Inv.PorcentajeIVA * 100,
                                    ImportRequest = "",
                                    Created_User = 1,
                                    Created_Date = DateTime.Now,
                                    RetentionAmount = 0
                                });
                            }

                            NewInvoice.CFDI_InvoiceItem = items;
                            NewInvoice.FromPortalC = false;
                            NewInvoice.ImmediateTaxCancellation = false;
                            NewInvoice.Cat_CompanyId_FK = Inv.Warehouse.Cat_CompanyId_FK;

                            NewInvoice.CurrentCfdiVersion = Model.System.enums.CfdiVersion.cfdi_40;
                            List<int> IdArt = NewInvoice.CFDI_InvoiceItem.Select(s => s.Cat_ArticleId_FK).ToList();

                            NewInvoice.IVA = Inv.PorcentajeIVA * 100;
                            NewInvoice.SubTotal = Inv.Subtotal;

                            _context.CFDI_Invoice.Add(NewInvoice);
                            _context.Commit();

                            var Response = SendInvoicePackInvoice(NewInvoice.Id, _context);
                            if (!Response.Error)
                            {
                                var Factura = _context.CFDI_Invoice.Single(s => s.Folio == Folio && s.Cat_CompanyId_FK == Inv.Warehouse.Cat_CompanyId_FK);


                                if (Factura != null)
                                {
                                    string PathSystem = _context.Parameter.Where(a => a.Category == "Invoice" && a.Name == "RouteInvoiceFiles").FirstOrDefault().Value;
                                    string PathXml = Path.Combine(PathSystem, Factura.Cat_CompanyId_FK.ToString(), "Ingreso", Factura.Folio.ToString(), string.Format("{0}_Timbrado.xml", Factura.Folio));

                                    string uuid = new XMlToClassCFDI(Factura.CurrentCfdiVersion, PathXml).Get_UUID();

                                    if (uuid != "")
                                    {
                                        Factura.UUID = uuid;
                                        Inv.IdFactura = Factura.Id;
                                        Inv.UUID = uuid;
                                        Inv.Folio = Factura.Folio + "";
                                        Inv.NombreCFDI = Factura.Folio + "_Timbrado.xml";
                                        Inv.NombreDocumento = Factura.Folio + "_Timbrado.xml";
                                        Inv.Path = Factura.Folio + "_Timbrado.xml";
                                        Inv.Estatus = CreFacturacionEstatus.Generado;
                                        List<string> ListaDeUUIDs = new List<string>();
                                        ListaDeUUIDs.Add(uuid); 
                                        _context.Commit();
                                        ActualizarRegistros(ListaDeUUIDs,_context); 
                                    }
                                    else
                                    {
                                        Factura.UUID = uuid;
                                        Inv.UUID = uuid;
                                        Inv.Folio = Factura.Folio + "";
                                        Inv.NombreCFDI = Factura.Folio + "_Timbrado.xml";
                                        Inv.NombreDocumento = Factura.Folio + "_Timbrado.xml";
                                        Inv.Path = Factura.Folio + "_Timbrado.xml";
                                        Inv.Estatus = CreFacturacionEstatus.Error;
                                    }
                                    _context.Commit();
                                }
                            }
                            else
                            {
                                Inv.NombreDocumento = Response.Msj;
                                Inv.Estatus = CreFacturacionEstatus.Error;
                            }
                            _context.Commit();
                            #endregion
                         
                    } 
                }
            }
            public static int NextFolio(ERPContext _context, int CompanyId)
            {
                var CurrentFolioFinnance = _context.CFDI_Invoice.Where(a => a.Cat_CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;

                if (CurrentFolioFinnance == 0)
                    return _context.CompanyStartFolio.Single(a => a.Cat_CompanyId_FK == CompanyId).Invoice;
                else
                    return CurrentFolioFinnance + 1;
            }
            public static ResponseStamped SendInvoicePackInvoice(int IdInvoice, ERPContext _context)
            {
                try
                {

                    int Company = 0;
                    string FolioInvoice = "";
                    RingingData data = new RingingData();
                    decimal retention = 0;
                    var dataInvoiceLocal = _context.CFDI_Invoice.Single(a => a.Id == IdInvoice);

                    if (dataInvoiceLocal == null)
                        return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                    Company = dataInvoiceLocal.Cat_CompanyId_FK;
                    FolioInvoice = dataInvoiceLocal.Folio.ToString();


                    var CompanyV = _context.Company.Single(s => s.Id == Company);
                    ///Emisor
                    data.DataEmisor = new DataEmisor
                    {
                        RFCEmisor = CompanyV.RFC,// .CustomerRequest.Company.RFC;
                        RegimenFiscal = "601", //dataInvoiceLocal.Company. CustomerRequest.Company.TaxRegime.Code.ToString();// "601";
                        RazonSocial = CompanyV.LegalName
                    };


                    //receptor
                    data.DataReceptor = new DataReceptor
                    {

                        RegimenFiscalReceptor = dataInvoiceLocal.Customer.SAT_TaxRegime?.Code,
                        DomicioFIscal = dataInvoiceLocal.Customer.PostalCode


                    };


                    bool Foreign = dataInvoiceLocal.Customer.Foreign;
                    //XEXX010101000
                    if (Foreign)
                        data.DataReceptor.RFC = "XEXX010101000";
                    else
                        data.DataReceptor.RFC = dataInvoiceLocal.Customer.RFC;




                    if (dataInvoiceLocal.Customer.CustomerBillTo == null)
                        return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);


                    data.DataReceptor.RazonSocial = dataInvoiceLocal.Customer.CustomerBillTo.LegalName;
                    data.DataReceptor.UsoCFDI = dataInvoiceLocal.Customer.SAT_UseCFDI.Code;
                    data.DataReceptor.DomicioFIscal = dataInvoiceLocal.Customer.CustomerBillTo.PostalCode;


                    if (data.DataReceptor.RFC == "XAXX010101000" || data.DataReceptor.RFC == "XEXX010101000")
                        data.DataReceptor.DomicioFIscal = dataInvoiceLocal.Company.PostalCode;

                    //concepto

                    if (dataInvoiceLocal.CFDI_InvoiceItem != null)
                    {
                        data.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                        List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();
                        //Conceptos

                        foreach (var item in dataInvoiceLocal.CFDI_InvoiceItem)
                        {
                            var Art = _context.Article.Single(s => s.Id == item.Cat_ArticleId_FK);

                            ComprobanteConcepto oConcepto = new ComprobanteConcepto
                            {
                                Importe = Tofixed._Tofixed(item.Amount, 6),
                                ClaveProdServ = Art.SAT_ProdServ_Key,
                                Cantidad = item.Quantity,
                                ClaveUnidad = Art.UnitOfMeasure.CodeSat,
                                Descripcion = item.Observations, //item.Article.SAT_ProdServ_KeyDescription,
                                ValorUnitario = Tofixed._Tofixed(item.UnitPrice, 6),
                            };

                            item.UnitPrice = oConcepto.ValorUnitario;
                            item.Quantity = oConcepto.Cantidad;
                            item.Amount = oConcepto.Importe;
                            //_context.CFDI_InvoiceItem.ed(item);

                            //if (!dataInvoiceLocal.Customer.Foreign && dataInvoiceLocal.CustomerShipTo.TypeOperationId != 1)
                            //{
                            List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                            List<ComprobanteConceptoImpuestosRetencion> lstImpuestosRetenidos = new List<ComprobanteConceptoImpuestosRetencion>();

                            decimal TasaIva = dataInvoiceLocal.IVA / 100; //0.160000m;
                                                                          //if (dataInvoiceLocal.Customer.Foreign || dataInvoiceLocal.CustomerShipTo.TypeOperationId == 1 || dataInvoiceLocal.ZeroRate==true)
                            if (dataInvoiceLocal.Customer.Foreign || dataInvoiceLocal.ZeroRate == true)
                                TasaIva = 0.000000m;

                            ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                            {
                                Base = Tofixed._Tofixed(item.Amount, 6),
                                TasaOCuota = TasaIva,//0.160000m,
                                TipoFactor = "Tasa",
                                Impuesto = "002",
                                Importe = Tofixed._Tofixed((item.Amount * TasaIva), 6)
                                //Importe = Tofixed._Tofixed((item.Amount * .16m), 2)
                            };
                            lstImpuestosTrasladados.Add(oImpuestoTrasladado);


                            if (item.Invoice.Retention)
                            {
                                ComprobanteConceptoImpuestosRetencion impuestosRetencion = new ComprobanteConceptoImpuestosRetencion
                                {
                                    Base = Tofixed._Tofixed(item.Amount, 6),
                                    TasaOCuota = item.Invoice.RetentionRate.Value / 100,
                                    TipoFactor = "Tasa",
                                    Impuesto = "002",
                                    Importe = Tofixed._Tofixed(item.RetentionAmount.Value, 6)
                                };
                                lstImpuestosRetenidos.Add(impuestosRetencion);

                                oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                                {
                                    Traslados = lstImpuestosTrasladados.ToArray(),
                                    Retenciones = lstImpuestosRetenidos.ToArray()
                                };
                            }
                            else
                            {
                                oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                                {
                                    Traslados = lstImpuestosTrasladados.ToArray(),
                                };
                            }


                            //

                            if (item.ImportRequest != "" && item.ImportRequest != null)
                            {
                                List<ComprobanteConceptoInformacionAduanera> Pedimentos = new List<ComprobanteConceptoInformacionAduanera>();

                                ComprobanteConceptoInformacionAduanera pedimento = new ComprobanteConceptoInformacionAduanera
                                {
                                    NumeroPedimento = item.ImportRequest
                                };

                                Pedimentos.Add(pedimento);

                                oConcepto.InformacionAduanera = Pedimentos.ToArray();
                            }

                            lstConceptos.Add(oConcepto);
                        }

                        data.ListDataComprobanteConcepto.ListConceptos = lstConceptos;
                    }


                    ///Comprobante
                    ///
                    data.DataComprobante = new DataComprobante
                    {
                        TipoDeComprobante = "I",
                        MetodoPago = dataInvoiceLocal.Customer.SAT_PaymentMethod.Code
                    };

                    var Curr = _context.Currency.Single(s => s.Id == dataInvoiceLocal.Cat_CurrencyId_FK);
                    if (Curr.Code != "MXN")
                        data.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", Curr.ExchangeRate));


                    data.DataComprobante.CodigoPostal = dataInvoiceLocal.Company.PostalCode.ToString();

                    data.DataComprobante.FolioInterno = string.Format("{0}-{1}{2}", dataInvoiceLocal.Company.Prefix, "SO", dataInvoiceLocal.Folio);
                    data.DataComprobante.FormaPago =  dataInvoiceLocal.Customer.SAT_WayToPay.Code;
                    var _subtotal = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe);
                    data.DataComprobante.SubTotal = Math.Round(_subtotal, 2, MidpointRounding.AwayFromZero); ;
                    //data.DataComprobante.Descuento = 0.0m;
                    data.DataComprobante.Moneda = Curr.Code;
                    data.DataComprobante.PurchaseOrder = dataInvoiceLocal.PurchaseOrder;

                    data.DataComprobante.Total = Math.Round(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2, MidpointRounding.AwayFromZero);//dataInvoiceLocal.Total;
                    data.DataComprobante.CondicionesDePago = dataInvoiceLocal.Customer.PaymentTerms?.Name;

                    //if (!dataInvoiceLocal.Customer.Foreign && dataInvoiceLocal.CustomerShipTo.TypeOperationId != 1 && dataInvoiceLocal.ZeroRate==false)
                    if (!dataInvoiceLocal.Customer.Foreign && dataInvoiceLocal.ZeroRate == false)
                    {
                        decimal sub = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe); //dataInvoiceLocal.Total; 

                        decimal impuesto = Math.Round(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Traslados.Sum(b => b.Importe)), 2, MidpointRounding.ToEven);

                        data.DataComprobante.Total = Math.Round((impuesto + sub), 2, MidpointRounding.ToEven);////el IVA se busacara por cliente

                        if (dataInvoiceLocal.Retention)
                        {
                            retention = Math.Round(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Retenciones.Sum(b => b.Importe)), 2, MidpointRounding.ToEven);
                            data.DataComprobante.Total -= retention;
                        }
                    }
                    else
                    {
                        data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total; 
                    }

                    dataInvoiceLocal.Total = data.DataComprobante.Total;
                    dataInvoiceLocal.ToPay = data.DataComprobante.Total;
                    dataInvoiceLocal.SubTotal = data.DataComprobante.SubTotal;
                    dataInvoiceLocal.RetentionAmount = retention;



                    /*=======================================================================================================================================================
                   * Nodo Leyendas
                  ========================================================================================================================================================*/


                    if (dataInvoiceLocal.LegendInvoice != null)
                    {

                        LeyendasFiscales leyenda = new LeyendasFiscales();
                        List<LeyendasFiscalesLeyenda> Lst_leyendas = new List<LeyendasFiscalesLeyenda>();

                        LeyendasFiscalesLeyenda LeyendaFiscal = new LeyendasFiscalesLeyenda
                        {
                            textoLeyenda = dataInvoiceLocal.LegendInvoice.Description
                        };


                        if (dataInvoiceLocal.LegendInvoice.TaxProvision != "" && dataInvoiceLocal.LegendInvoice.TaxProvision != null)
                        {
                            if (dataInvoiceLocal.LegendInvoice.TaxProvision.Length >= 1)
                                LeyendaFiscal.disposicionFiscal = dataInvoiceLocal.LegendInvoice.TaxProvision;
                        }

                        if (dataInvoiceLocal.LegendInvoice.Rule != "" && dataInvoiceLocal.LegendInvoice.Rule != null)
                        {
                            if (dataInvoiceLocal.LegendInvoice.Rule.Length >= 1)
                                LeyendaFiscal.norma = dataInvoiceLocal.LegendInvoice.Rule;
                        }


                        Lst_leyendas.Add(LeyendaFiscal);
                        leyenda.Leyenda = Lst_leyendas.ToArray();

                        DataLeyendasFiscales dataLeyendas = new DataLeyendasFiscales
                        {
                            leyendasFisc = leyenda
                        };

                        data.DataLeyendasFiscales = new DataLeyendasFiscales();
                        data.DataLeyendasFiscales = dataLeyendas;
                    }

                    _context.Commit();

                    string Patxml = _context.Parameter.Where(a => a.Category == "Invoice" && a.Name == "RouteInvoiceFiles").FirstOrDefault().Value; 


                    Security security = new Security();

                    var DtaCompany = _context.Company.Where(a => a.Id == dataInvoiceLocal.Cat_CompanyId_FK).FirstOrDefault();

                    if (DtaCompany.PasswordSAT == "" || DtaCompany.PasswordSAT == null ||
                        DtaCompany.UserNamePac == null || DtaCompany.UserNamePac == "" ||
                        DtaCompany.UserPasswordPac == null || DtaCompany.UserPasswordPac == "" ||
                        DtaCompany.FileName_Cer == null || DtaCompany.FileName_Cer == "" ||
                        DtaCompany.FileName_Key == null || DtaCompany.FileName_Key == ""
                        )
                        return new ResponseStamped(Resource.ErroEmptyDataInvoiceCompany, true);
                     
                    string PassSAT = DtaCompany.PasswordSAT;
                    string PathCER = dataInvoiceLocal.Cat_CompanyId_FK + @"\" + DtaCompany.FileName_Cer;
                    string PathKEY = dataInvoiceLocal.Cat_CompanyId_FK + @"\" + DtaCompany.FileName_Key;

                    string UserPAQ = "";
                    string PassPaq = "";
                    if (DtaCompany.ConfigPACS.Any(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC))
                    {
                        var dataCurrentPac = DtaCompany.ConfigPACS.Where(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                        UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                        PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                    }
                    else
                    {
                        UserPAQ = DtaCompany.UserNamePac;
                        PassPaq = DtaCompany.UserPasswordPac;
                    }

                    bool CurrentAppPruduction = Convert.ToBoolean( ConfigurationManager.AppSettings["ProjectInProduction"]);

                    Stamped stamped = new Stamped();
                    return stamped.NewStamped(
                        data,
                        Patxml,
                        Company,
                        FolioInvoice,
                        UserPAQ,
                        PassPaq,
                        PassSAT,
                        PathCER,
                        PathKEY,
                        CurrentAppPruduction,
                        DtaCompany.CompanySystemAlteration.CurrentCfdiVersion,
                        DtaCompany.CompanySystemAlteration.CurrentPAC
                        );


                }

                catch (Exception e)
                {
                    return new ResponseStamped(Resource.AnUnexpectedError, true);
                }
            }
            public static void ActualizarRegistros(List<string> UUIDs, ERPContext _context)
            {
                try
                {
                    bool Commit = false;
                    List<int> Cargas = new List<int>();
                    foreach (var solicitud in _context.CreFacturacionSolicitud
                        .Where(a => UUIDs.Contains(a.UUID)))
                    {

                        if (solicitud.SrcRef == null)
                        {
                            var LesPagoCargaDetalle = _context.CreLesPagoCargaDetalle
                                .Where(a => a.CreLesPagoCargaId_FK == solicitud.CargaId_FK && a.NumeroPedido == solicitud.CreditoId).FirstOrDefault();
                            if (LesPagoCargaDetalle != null)
                            {
                                LesPagoCargaDetalle.ResultadoProcesoFacturacion =
                                    (solicitud.Estatus == CreFacturacionEstatus.Error || solicitud.Estatus == CreFacturacionEstatus.ReferenciaFacturaPendiente) ?
                                    solicitud.NombreDocumento : solicitud.Estatus.ToString();
                                LesPagoCargaDetalle.PathFactura = solicitud.IdFactura.ToString();
                                LesPagoCargaDetalle.PathFacturaCfdi = solicitud.IdFactura.ToString();
                                LesPagoCargaDetalle.Modified_Date = DateTime.Now;
                                LesPagoCargaDetalle.Modified_User = 1;
                                if (!Cargas.Contains(Convert.ToInt32(solicitud.CargaId_FK)))
                                {
                                    Cargas.Add(Convert.ToInt32(solicitud.CargaId_FK));
                                }
                                Commit = true;
                            }

                        } else
                        {
                            int CargaDetalleId = Convert.ToInt32(solicitud.SrcRef);

                            var LesPagoCargaDetalle = _context.CreLesPagoCargaDetalle
                                .Where(a => a.Id == CargaDetalleId && a.CreLesPagoCargaId_FK == solicitud.CargaId_FK && a.NumeroPedido == solicitud.CreditoId).FirstOrDefault();
                            if (LesPagoCargaDetalle != null)
                            {
                                LesPagoCargaDetalle.ResultadoProcesoFacturacion =
                                    (solicitud.Estatus == CreFacturacionEstatus.Error || solicitud.Estatus == CreFacturacionEstatus.ReferenciaFacturaPendiente) ?
                                    solicitud.NombreDocumento : solicitud.Estatus.ToString();
                                LesPagoCargaDetalle.PathFactura = solicitud.IdFactura.ToString();
                                LesPagoCargaDetalle.PathFacturaCfdi = solicitud.IdFactura.ToString();
                                LesPagoCargaDetalle.Modified_Date = DateTime.Now;
                                LesPagoCargaDetalle.Modified_User = 1;
                                if (!Cargas.Contains(Convert.ToInt32(solicitud.CargaId_FK)))
                                {
                                    Cargas.Add(Convert.ToInt32(solicitud.CargaId_FK));
                                }
                                Commit = true;
                            }

                        }

                    }
                    if (Commit)
                    {
                        _context.Commit();
                        Commit = false;
                        foreach (var id in Cargas)
                        {
                            var carga = _context.CreLesPagoCarga.Single(a => a.Id == id);
                            if (carga != null)
                            {
                                var procesados = _context.CreLesPagoCargaDetalle.AsNoTracking().
                                    Where(a => a.CreLesPagoCargaId_FK == carga.Id && a.ResultadoProcesoFacturacion != null).ToList().Count();
                                if (carga.RegistrosTotales == procesados)
                                {
                                    carga.Estatus = LesPagoEstatus.Procesado;
                                    carga.Modified_Date = DateTime.Now;
                                    carga.Modified_User = 1;
                                    Commit = true;
                                }
                            }
                        }
                        if (Commit)
                        {
                            _context.Commit();
                        }
                    }


                }
                catch (Exception ex) { Credit.CreditPOSHelper.LogError(ex.Message, 1, 1, "ActualizarRegistros"); }

            }
            #endregion
            #region Pago

            public static void SendLessPagoCP()
            {

                using (ERPContext _context = new ERPContext())
                {
                    var ListPendingPago = _context.CreFacturacionSolicitud.Where(s => s.Estatus == CreFacturacionEstatus.Solicitado && s.TypeInvoiceId_FK == 6 && s.SAT_TypeDocumentId_FK == 4).ToList();
                    List<string> UUIDRec = ListPendingPago.Select(s => s.UUIDRefFactura).ToList();
                    var ListFacRe = _context.CFDI_Invoice.Where(s => UUIDRec.Contains(s.UUID) && s.ToPay>0).ToList();
                    foreach (var Pago in ListPendingPago)
                    {
                        try
                        {

                            #region ProcesoPrincipal 
                            int FolioPago = NextFolioBank(_context, Pago.Warehouse.Cat_CompanyId_FK);
                            var FAc = ListFacRe.Single(s => s.UUID == Pago.UUIDRefFactura);
                            if (FAc != null)
                            {
                                if (FAc.ToPay >= Pago.Total)
                                {
                                    BankTransaction NewBT = new BankTransaction
                                    {
                                        Folio = FolioPago,
                                        Concept = Pago.Observaciones,
                                        BankReferent = DateTime.Now.ToShortDateString(),
                                        Balance = Pago.Bank.Balance - Pago.Total,
                                        Cat_BankId_FK = Pago.BankId_FK,
                                        Cat_TypeTransactionId_FK = 2,
                                        Concilation = false,
                                        Date_Bank = Pago.Created_Date,
                                        ExchangeRate = FAc.Currency.ExchangeRate,
                                        Ch_Cancel = false,
                                        Sys_SAT_WayToPayId_FK = 1,// FAc.Cat_SAT_WayToPayId_FK,
                                        Observation = Pago.Observaciones,
                                        Deposit = Pago.Total,
                                        Withdraw = 0,
                                        Created_Date = DateTime.Now,
                                        Created_User = 1,
                                        Status = Model.System.enums.Bank.StatusTransaction.Authorized,

                                    };

                                    FAc.ToPay -= Pago.Total;
                                    FAc.InvoiceStatusId_FK = FAc.ToPay == 0 ? 5 : 6;
                                    FAc.Modified_Date = DateTime.Now;
                                    FAc.Modified_User = 1;


                                    CFDI_TransactionInvoice PPT = new CFDI_TransactionInvoice();
                                    PPT.CFDI_InvoiceId_FK = FAc.Id;
                                    PPT.Amount = Pago.Total;
                                    PPT.ToPay = FAc.ToPay;
                                    PPT.ExchangeRate = NewBT.ExchangeRate.Value;
                                    NewBT.TransactionInvoice.Add(PPT);

                                    _context.BankTransaction.Add(NewBT);
                                    _context.Commit();

                                    int Folio = NextFolio(_context, Pago.Warehouse.Cat_CompanyId_FK);
                                    CFDI_Invoice NewInvoice = new CFDI_Invoice
                                    {
                                        Folio = Folio,
                                        Cat_CompanyId_FK = FAc.Cat_CompanyId_FK,
                                        Cat_CustomerId_FK = NewBT.TransactionInvoice.FirstOrDefault().Invoice.Cat_CustomerId_FK,
                                        Cat_CurrencyId_FK = NewBT.Bank.Cat_CurrencyId_FK,
                                        ExchangeRate = NewBT.ExchangeRate.Value,
                                        Observations = "",
                                        Total = 0,
                                        ToPay = 0,
                                        Created_Date = DateTime.Now,
                                        Created_User = 1,
                                        Cat_SAT_WayToPayId_FK = 1,// FAc.Customer.Cat_SAT_WayToPayId_FK.Value,
                                        Cat_SAT_PaymentMethodId_FK = FAc.Customer.Cat_SAT_PaymentMethodId_FK.Value,
                                        Cat_SAT_UseCFDIId_FK = FAc.Customer.Cat_SAT_UseCFDIId_FK.Value,
                                        Cat_SAT_TypeRelationId_FK = 4,
                                        Cat_SAT_TypeDocumentId_FK = 4,
                                        InvoiceStatusId_FK = 1,
                                        Cat_TypeInvoiceId_FK = 6,
                                        Cat_PaymentTermsId_FK = NewBT.TransactionInvoice.FirstOrDefault().Invoice.Customer.Cat_PaymentTermsId_FK.Value,
                                        FromPortalC = false,
                                        LastMonthExchangeRate = NewBT.ExchangeRate.Value,
                                        ImmediateTaxCancellation = false,
                                        CurrentCfdiVersion = Model.System.enums.CfdiVersion.cfdi_40,

                                    };
                                    _context.CFDI_Invoice.Add(NewInvoice);
                                    _context.Commit();

                                    NewBT.CFDI_InvoiceId_FK = NewInvoice.Id;

                                    var Response = SendInvoicePackPago(NewBT.Id, _context);

                                    if (!Response.Error)
                                    {

                                        var Factura = _context.CFDI_Invoice.Single(s => s.Folio == Folio && s.Cat_CompanyId_FK == Pago.Warehouse.Cat_CompanyId_FK);

                                        if (Factura != null)
                                        {
                                            string PathSystem = _context.Parameter.Where(a => a.Category == "Invoice" && a.Name == "RouteInvoiceFiles").FirstOrDefault().Value;
                                            string PathXml = Path.Combine(PathSystem, Factura.Cat_CompanyId_FK.ToString(), "Pago", Factura.Folio.ToString(), string.Format("{0}_Timbrado.xml", Factura.Folio));

                                            string uuid = new XMlToClassCFDI(Factura.CurrentCfdiVersion, PathXml).Get_UUID();

                                            if (uuid != "")
                                            {
                                                Factura.UUID = uuid;
                                                Pago.IdFactura = Factura.Id;
                                                Pago.UUID = uuid;
                                                Pago.Folio = Factura.Folio + "";
                                                Pago.NombreCFDI = Factura.Folio + "_Timbrado.xml";
                                                Pago.NombreDocumento = Factura.Folio + "_Timbrado.xml";
                                                Pago.Path = Factura.Folio + "_Timbrado.xml";
                                                Pago.Estatus = CreFacturacionEstatus.Generado;
                                                List<string> ListaDeUUIDs = new List<string>();
                                                ListaDeUUIDs.Add(uuid);
                                                _context.Commit();
                                                ActualizarRegistros(ListaDeUUIDs, _context);

                                            }
                                            else
                                            {
                                                Factura.UUID = uuid;
                                                Pago.UUID = uuid;
                                                Pago.Folio = Factura.Folio + "";
                                                Pago.NombreCFDI = Factura.Folio + "_Timbrado.xml";
                                                Pago.NombreDocumento = Factura.Folio + "_Timbrado.xml";
                                                Pago.Path = Factura.Folio + "_Timbrado.xml";
                                                Pago.Estatus = CreFacturacionEstatus.Error;
                                            }
                                        }

                                        _context.Commit();
                                    }
                                    else
                                    {
                                        Pago.NombreDocumento = Response.Msj;
                                        Pago.Estatus = CreFacturacionEstatus.Error;
                                        _context.Commit();
                                    }
                                }
                                else
                                {
                                    Pago.NombreDocumento = "Factura no encontrada";
                                    Pago.Estatus = CreFacturacionEstatus.Error;
                                    _context.Commit();

                                }
                            }
                            else
                            {
                                Pago.NombreDocumento = "El saldo del pago es mayor al de la factura";
                                Pago.Estatus = CreFacturacionEstatus.Error;
                                _context.Commit();

                            }
                            #endregion
                        }
                        catch (Exception e)
                        {
                            Pago.NombreDocumento = e.Message;
                            Pago.Estatus = CreFacturacionEstatus.Error;
                            _context.Commit();
                        }
                    }

                } 
            }
            private static ResponseStamped SendInvoicePackPago(int Id, ERPContext _context)
            {
                try
                {

                    int Company = 0;
                    string FolioInvoice = "";
                    RingingData data = new RingingData();

                    var dataInvoiceLocal = _context.BankTransaction.Single(
                       a => a.Id == Id  );

                    if (dataInvoiceLocal == null)
                        return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                    var FacCP = _context.CFDI_Invoice.Single( a => a.Id == dataInvoiceLocal.CFDI_InvoiceId_FK);

                    var DtaCompany = _context.Company.Where(a => a.Id == dataInvoiceLocal.Bank.Cat_CompanyId_FK).FirstOrDefault();
                    Company = dataInvoiceLocal.Bank.Cat_CompanyId_FK;
                    FolioInvoice = FacCP.Folio.ToString();

                    ///Emisor
                    data.DataEmisor = new DataEmisor
                    {
                        RFCEmisor = dataInvoiceLocal.Bank.Company.RFC,// .CustomerRequest.Company.RFC;
                        RegimenFiscal = "601", //dataInvoiceLocal.Company. CustomerRequest.Company.TaxRegime.Code.ToString();// "601";
                        RazonSocial = dataInvoiceLocal.Bank.Company.LegalName
                    };


                    Customer Customer = dataInvoiceLocal.TransactionInvoice.FirstOrDefault().Invoice.Customer;
                    //receptor
                    data.DataReceptor = new DataReceptor();



                    bool Foreign = Customer.Foreign;
                    //XEXX010101000
                    if (Foreign)
                        data.DataReceptor.RFC = "XEXX010101000";
                    else
                        data.DataReceptor.RFC = Customer.RFC;

                    if (Customer.CustomerBillTo != null)
                    {
                        data.DataReceptor.RazonSocial = Customer.CustomerBillTo.LegalName;
                        data.DataReceptor.UsoCFDI = "P01"; // siempre tiene ir qeste valor
                        data.DataReceptor.RegimenFiscalReceptor = Customer.SAT_TaxRegime?.Code;
                        data.DataReceptor.DomicioFIscal = Customer.CustomerBillTo.PostalCode;
                    }
                    else
                        return new ResponseStamped(Resource.ClientWithoutBillingInformation, true);


                    if (data.DataReceptor.RFC == "XAXX010101000" || data.DataReceptor.RFC == "XEXX010101000")
                        data.DataReceptor.DomicioFIscal = dataInvoiceLocal.Bank.Company.PostalCode;

                    //concepto


                    data.ListDataComprobanteConcepto = new DataComprobanteConcepto
                    {
                        ListConceptos = new List<ComprobanteConcepto>()
                    {
                        new ComprobanteConcepto
                        {
                             ClaveProdServ = "84111506",
                            Cantidad = 1,
                            ClaveUnidad = "ACT",
                            Descripcion = "Pago",
                            ValorUnitario = 0,
                            Importe = 0,
                            //Descuento = 0.0m
                        }
                    }
                    };


                    List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                    ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado();

                    ////Pagos relacion 
                    //Documentos relacionados aqui se agregan
                    var InvoicesToProcess = dataInvoiceLocal.TransactionInvoice.ToList();

                    switch (DtaCompany.CompanySystemAlteration.CurrentCfdiVersion)
                    {
                        case Model.System.enums.CfdiVersion.cfdi_33:
                            List<PagosPagoDoctoRelacionado> lstDoctos = new List<PagosPagoDoctoRelacionado>();
                            foreach (var inv in InvoicesToProcess)
                            {
                                PagosPagoDoctoRelacionado oDoctoRelacionado = new PagosPagoDoctoRelacionado
                                {
                                    IdDocumento = inv.Invoice.UUID,
                                    MonedaDR = inv.Invoice.Currency.Code,
                                    ImpPagado = Tofixed._Tofixed(inv.Amount, 2),
                                    ImpSaldoAnt = Tofixed._Tofixed(inv.Amount + (inv.ToPay == null ? 0 : inv.ToPay.Value), 2)
                                };
                                oDoctoRelacionado.ImpSaldoInsoluto = Tofixed._Tofixed(oDoctoRelacionado.ImpPagado - oDoctoRelacionado.ImpSaldoAnt, 2);

                                if (inv.Invoice.SAT_PaymentMethod.Code == "PPD")
                                {
                                    oDoctoRelacionado.ImpSaldoAntSpecified = true;
                                    oDoctoRelacionado.ImpSaldoInsolutoSpecified = true;
                                    oDoctoRelacionado.NumParcialidad = inv.Invoice.TransactionInvoice.Count().ToString();
                                }

                                if (inv.Invoice.Cat_CurrencyId_FK != dataInvoiceLocal.Bank.Cat_CurrencyId_FK)
                                {
                                    oDoctoRelacionado.ImpPagado = Tofixed._Tofixed(inv.Amount, 2);
                                    oDoctoRelacionado.ImpSaldoAnt = Tofixed._Tofixed(inv.Amount + (inv.ToPay == null ? 0 : inv.ToPay.Value), 2);
                                    oDoctoRelacionado.NumParcialidad = inv.Invoice.TransactionInvoice.Count().ToString();
                                    oDoctoRelacionado.ImpSaldoInsoluto = Tofixed._Tofixed(oDoctoRelacionado.ImpPagado - oDoctoRelacionado.ImpSaldoAnt, 2);
                                    oDoctoRelacionado.TipoCambioDR = dataInvoiceLocal.TransactionInvoice.FirstOrDefault().ExchangeRate;
                                    if (inv.Invoice.Cat_CurrencyId_FK == 2)
                                    {
                                        oDoctoRelacionado.TipoCambioDR = decimal.Round(1 / dataInvoiceLocal.TransactionInvoice.FirstOrDefault().ExchangeRate, 6);
                                    }
                                    oDoctoRelacionado.TipoCambioDRSpecified = true;
                                }

                                oDoctoRelacionado.MetodoDePagoDR = inv.Invoice.SAT_PaymentMethod.Code;

                                lstDoctos.Add(oDoctoRelacionado);

                            }
                            data.ListDataComprobantePagoRelacion = new DataComprobantePagoRelacion
                            {
                                ListRelacion = new List<PagosPagoDoctoRelacionado>()
                            };
                            data.ListDataComprobantePagoRelacion.ListRelacion = lstDoctos;
                            break;
                        case Model.System.enums.CfdiVersion.cfdi_40:
                            List<Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionado> lstDoctos20 = new List<Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionado>();


                            foreach (var inv in InvoicesToProcess)
                            {
                                if (string.IsNullOrEmpty(inv.Invoice.UUID))
                                    return new ResponseStamped(string.Format("la factura con folio: {0}{1}, no cuenta con un UUID Valido", inv.Invoice.Company.CompanyStartFolio.PrefixInvoice, inv.Invoice.Folio), true);


                                #region Impuestos
                                decimal NetoAbuscar = 0, tasaIVA = 0, tasaRetIVA = 0;// tasaRetISR = 0, tasaRetImpEst =0; 

                                decimal _base = 0, TotalIva = 0, subtotal = 0, RetIVA = 0, total = 0;//RetISR = 0, RetImpEst = 0,

                                decimal base_F = 100, iva_F = 0, subtotal_F = 0, RetIVA_F = 0, total_F = 0;//RetISR_F = 0, RetImpEst_F = 0,
                                decimal proporcion = 0;

                                NetoAbuscar = decimal.Round(inv.Amount, 2);

                                tasaIVA = inv.Invoice.IVA / 100;
                                tasaRetIVA = inv.Invoice.Retention ? (inv.Invoice.RetentionRate.Value / 100) : 0;

                                ///====================================================
                                ///===============Calcula proporciones=================
                                ///====================================================
                                iva_F = base_F * tasaIVA;
                                subtotal_F = base_F + iva_F;
                                RetIVA_F = base_F * tasaRetIVA;

                                total_F = subtotal_F - RetIVA_F;

                                proporcion = total_F / base_F;

                                ///====================================================
                                ///===============Calculo de proporciones==============
                                ///====================================================

                                _base = NetoAbuscar / proporcion;
                                TotalIva = _base * tasaIVA;
                                subtotal = _base + TotalIva;
                                RetIVA = _base * tasaRetIVA;
                                total = subtotal - RetIVA;

                                #endregion
                                 
                                Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionado pagosPagoDoctoRelacionado = new Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionado()
                                {

                                    IdDocumento = inv.Invoice.UUID,
                                    //Serie = "",
                                    Folio = string.Format("{0}{1}", inv.Invoice.Company.CompanyStartFolio.PrefixInvoice, inv.Invoice.Folio),
                                    EquivalenciaDR = 1m,
                                    EquivalenciaDRSpecified = true,


                                    NumParcialidad = inv.Invoice.TransactionInvoice.Count().ToString(),
                                    MonedaDR = inv.Invoice?.Currency.Code,

                                    ImpPagado = decimal.Round(inv.Amount, 2),
                                    ImpSaldoAnt = decimal.Round(inv.Amount + (inv.ToPay == null ? 0 : inv.ToPay.Value), 2),

                                    ObjetoImpDR = "02",//Si objeto de impuesto
                                    ImpuestosDR = new Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionadoImpuestosDR()
                                    {
                                        TrasladosDR = new List<Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionadoImpuestosDRTrasladoDR>
                                    {
                                        new Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionadoImpuestosDRTrasladoDR()
                                        {
                                            BaseDR =decimal.Round(_base,6),
                                            ImpuestoDR = "002",//IVA
                                            TipoFactorDR = "Tasa",
                                            TasaOCuotaDR =decimal.Parse( tasaIVA.ToString("0.000000")),//decimal.Round( (inv.Invoice.IVA/100),6),//,
                                            TasaOCuotaDRSpecified = true,
                                            ImporteDR =Math.Round(TotalIva, 2, MidpointRounding.ToEven),
                                            ImporteDRSpecified = true,
                                        }
                                    }.ToArray(),
                                    }
                                };

                                if (inv.Invoice.Retention)
                                {
                                     
                                    pagosPagoDoctoRelacionado.ImpuestosDR.RetencionesDR = new List<Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionadoImpuestosDRRetencionDR>
                                    {
                                        new Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionadoImpuestosDRRetencionDR()
                                        {
                                            BaseDR =decimal.Round( _base,6),//subtotal,
                                            ImpuestoDR="002",//IVA
                                            TipoFactorDR="Tasa",//
                                            TasaOCuotaDR= decimal.Round((inv.Invoice.RetentionRate.Value / 100),6),//.ToString("0.000000")),
                                            ImporteDR =decimal.Round( RetIVA,2),

                                        }
                                    }.ToArray();


                                }

                                //pagosPagoDoctoRelacionado.ImpSaldoInsoluto = Tofixed._Tofixed(pagosPagoDoctoRelacionado.ImpPagado - pagosPagoDoctoRelacionado.ImpSaldoAnt, 2);
                                 
                                pagosPagoDoctoRelacionado.ImpSaldoInsoluto = Tofixed._Tofixed(pagosPagoDoctoRelacionado.ImpSaldoAnt - pagosPagoDoctoRelacionado.ImpPagado, 2);

                                if (inv.Invoice.Cat_CurrencyId_FK != dataInvoiceLocal.Bank.Cat_CurrencyId_FK)
                                {

                                    pagosPagoDoctoRelacionado.EquivalenciaDR = dataInvoiceLocal.TransactionInvoice.FirstOrDefault().ExchangeRate;
                                    pagosPagoDoctoRelacionado.EquivalenciaDRSpecified = true;

                                    if (inv.Invoice.Cat_CurrencyId_FK != 1)//cuando sea diferente a MXN
                                        pagosPagoDoctoRelacionado.EquivalenciaDR = Tofixed._Tofixed(1 / dataInvoiceLocal.TransactionInvoice.FirstOrDefault().ExchangeRate, 10);



                                }

                                lstDoctos20.Add(pagosPagoDoctoRelacionado);

                            }

                            data.ListDataComprobantePagoRelacion = new DataComprobantePagoRelacion
                            {
                                //ListRelacion = new List<PagosPagoDoctoRelacionado>(),
                                ListRelacion40 = new List<Services.Stamped.llenarXML.v4.PagosPagoDoctoRelacionado>(),

                            };
                            data.ListDataComprobantePagoRelacion.ListRelacion40 = lstDoctos20;
                            //data.ListDataComprobantePagoRelacion.ListRelacion40 = lstDoctos20;
                            break;

                    }


                    ///Comprobante
                    /////datos de comprobamte 
                    data.DataComprobante = new DataComprobante
                    {
                        TipoDeComprobante = "P",
                        FechaPago = dataInvoiceLocal.Date_Bank,
                        numOperacion = dataInvoiceLocal.OperationNumber ?? "",
                        RfcEmisorCtaBen = dataInvoiceLocal.Bank.Bank_RFC,
                        CodigoPostal = dataInvoiceLocal.Bank.Company.PostalCode,
                        FolioInterno = string.Format("{0}-{1}{2}", dataInvoiceLocal.Bank.Company.Prefix, "SO", FacCP.Folio),
                        Moneda = dataInvoiceLocal.Bank.Currency.Code,
                        FormaPago = "03",// Customer.SAT_WayToPay.Code,
                        MetodoPago = Customer.SAT_PaymentMethod.Code,//// "PUE";,
                        SubTotal = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), //decimal.Round(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2),
                        Descuento = 0.0m,
                        TotalPago = dataInvoiceLocal.Deposit, //InvoicesToProcess.Sum(a=>a.Amount),///dataInvoiceLocal.Deposit,//decimal.Round(dataInvoiceLocal.Deposit, 2),
                        CondicionesDePago = FacCP.PaymentTerms?.Name,
                        Total = 0

                    };

                    if (dataInvoiceLocal.Bank.Company.CompanySystemAlteration.Branch)// funciona para pagos de payjoy
                    {
                        data.DataComprobante.TotalPago = InvoicesToProcess.Sum(a => a.Amount);///dataInvoiceLocal.Deposit,//decimal.Round(dataInvoiceLocal.Deposit, 2),
                    }

                    if (dataInvoiceLocal.Bank.Currency.Code != "MXN")
                        data.DataComprobante.TipoDeCambio = dataInvoiceLocal.ExchangeRate.Value;

                    string Patxml = _context.Parameter.Where(a => a.Category == "Invoice" && a.Name == "RouteInvoiceFiles").FirstOrDefault().Value;
                     
                    if (DtaCompany.PasswordSAT == "" || DtaCompany.PasswordSAT == null ||
                        DtaCompany.UserNamePac == null || DtaCompany.UserNamePac == "" ||
                        DtaCompany.UserPasswordPac == null || DtaCompany.UserPasswordPac == "" ||
                        DtaCompany.FileName_Cer == null || DtaCompany.FileName_Cer == "" ||
                        DtaCompany.FileName_Key == null || DtaCompany.FileName_Key == ""
                        )
                        return new ResponseStamped(Resource.ErroEmptyDataInvoiceCompany, true);
                     
                    string PassSAT = DtaCompany.PasswordSAT;
                    string PathCER = dataInvoiceLocal.Bank.Cat_CompanyId_FK + @"\" + DtaCompany.FileName_Cer;
                    string PathKEY = dataInvoiceLocal.Bank.Cat_CompanyId_FK + @"\" + DtaCompany.FileName_Key;
                    string UserPAQ = "";
                    string PassPaq = "";
                    if (DtaCompany.ConfigPACS.Any(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC))
                    {
                        var dataCurrentPac = DtaCompany.ConfigPACS.Where(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                        UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                        PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                    }
                    else
                    {
                        UserPAQ = DtaCompany.UserNamePac;
                        PassPaq = DtaCompany.UserPasswordPac;
                    }

                    bool CurrentAppPruduction = Convert.ToBoolean(ConfigurationManager.AppSettings["ProjectInProduction"]);
                    Stamped stamped = new Stamped();
                    return stamped.NewStamped(
                        data,
                        Patxml,
                        Company,
                        FolioInvoice,
                        UserPAQ,
                        PassPaq,
                        PassSAT,
                        PathCER,
                        PathKEY,
                        CurrentAppPruduction,
                        DtaCompany.CompanySystemAlteration.CurrentCfdiVersion,
                        DtaCompany.CompanySystemAlteration.CurrentPAC
                        );


                }

                catch (Exception e)
                {
                    return new ResponseStamped(Resource.AnUnexpectedError, true);
                }
            }
            public static int NextFolioBank(ERPContext _context, int CompanyId)
            {
                var CurrentFolioFinnance = _context.BankTransaction.Where(a => a.Bank.Cat_CompanyId_FK   == CompanyId).Max(a => (int?)a.Folio) ?? 0;

                if (CurrentFolioFinnance == 0)
                    return _context.CompanyStartFolio.Single(a => a.Cat_CompanyId_FK == CompanyId).Invoice;
                else
                    return CurrentFolioFinnance + 1;
            }
            #endregion
            #endregion




            #region HIT

            public static void SyncHit()
            {
                string ruta = ConfigurationManager.AppSettings["FilesLocationHIT"];
                string codeHit = ConfigurationManager.AppSettings["NameHit"]; 
                DateTime fecha = DateTime.Now.AddDays(-1);
                string fileName = $"{codeHit}_{fecha:ddMMyyyy}.txt";

                string fullPath = Path.Combine(ruta, fileName);
                string logPath = Path.Combine(ruta, $"{codeHit}_Hit_LOG_ERROR.txt");

                try
                { 
                    if (!File.Exists(fullPath))
                    {
                        LogErroHit(
                            logPath,
                            fileName,
                            "El archivo no existe, no se ejecutó el proceso.",
                            true
                        );
                        return;
                    }

                    using (var context = new ERPContext())
                    {
                       
                        var retailInfo = context.RetailTypeSale
                            .AsNoTracking()
                            .Where(r => r.Code == codeHit)
                            .Select(r => new
                            {
                                RetailTypeSaleId = r.Id,
                                CompanyId = r.Cat_CompanyId_FK
                            })
                            .FirstOrDefault();

                        if (retailInfo == null)
                        {
                            LogErroHit(
                                logPath,
                                fileName,
                                "No se encontró el tipo de venta HIT.",
                                true
                            );
                            return;
                        }

                        using (var stream = File.OpenRead(fullPath))
                        {
                            int balanceId = FileProcess(
                                context,
                                stream,
                                retailInfo.CompanyId,
                                1
                            );
                        }
                    }

                    LogErroHit(
                        logPath,
                        fileName,
                        "Archivo procesado correctamente.",
                        false
                    );
                }
                catch (Exception ex)
                {
                    LogErroHit(
                        logPath,
                        fileName,
                        ex.Message,
                        true,
                        ex
                    );
                }
            }
            private static int FileProcess(
                    ERPContext context,
                    Stream fileStream,
                    int companyId,
                    int userId)
            {
                DateTime? fechaArchivo = null;
                var items = new List<Model.SA_POSHitBalanceItems>();

                using (var reader = new StreamReader(fileStream))
                {
                    string line;
                    int lineNumber = 0;

                    while ((line = reader.ReadLine()) != null)
                    {
                        lineNumber++;

                        if (string.IsNullOrWhiteSpace(line))
                            continue;


                        if (line.StartsWith("TRL"))
                            continue;

                        var parts = line.Split(',');


                        if (line.StartsWith("HDR"))
                        {
                            if (parts.Length < 2)
                                throw new Exception($"HDR inválido en la línea {lineNumber}");

                            if (!DateTime.TryParseExact(
                                    parts[1],
                                    "ddMMyyyy",
                                    CultureInfo.InvariantCulture,
                                    DateTimeStyles.None,
                                    out DateTime parsedDate))
                                throw new Exception(
                                    $"Fecha HDR inválida en la línea {lineNumber}. Formato esperado: ddMMyyyy"
                                );

                            fechaArchivo = parsedDate.Date;
                            continue;
                        }


                        if (parts.Length < 5)
                            throw new Exception($"Formato inválido en la línea {lineNumber}");

                        if (!DateTime.TryParseExact(
                                parts[2],
                                "ddMMyyyy",
                                CultureInfo.InvariantCulture,
                                DateTimeStyles.None,
                                out DateTime transactionDate))
                            throw new Exception(
                                $"Fecha inválida en la línea {lineNumber}. Formato esperado: ddMMyyyy"
                            );

                        if (!fechaArchivo.HasValue)
                            throw new Exception($"Detalle encontrado antes del HDR (línea {lineNumber})");

                        if (transactionDate.Date != fechaArchivo.Value)
                            throw new Exception(
                                $"La fecha del detalle ({transactionDate:dd/MM/yyyy}) no coincide " +
                                $"con la fecha del archivo ({fechaArchivo:dd/MM/yyyy}) en la línea {lineNumber}"
                            );

                        if (!decimal.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount))
                            throw new Exception($"Monto inválido en la línea {lineNumber}");

                        items.Add(new Model.SA_POSHitBalanceItems
                        {
                            TransactionTime = transactionDate,
                            Code = parts[0],
                            Folio_Authorization = parts[1],
                            Amount = amount,
                            Sku = parts[4],
                            Status = Model.System.enums.Sales.POS.BalanceItemStatus.Created,
                            Created_User = userId,
                            Created_Date = DateTime.Now
                        });
                    }
                }


                if (!fechaArchivo.HasValue)
                    throw new Exception("El archivo no contiene un encabezado HDR válido");

                if (!items.Any())
                    throw new Exception("El archivo no contiene registros de detalle válidos");

                if (context.SA_POSHitBalance.Any(x =>
                    x.TrasanccionDate == fechaArchivo.Value &&
                    x.Cat_CompanyId_FK == companyId))
                    throw new Exception(
                        $"El archivo con fecha {fechaArchivo:dd/MM/yyyy} ya fue procesado"
                    );

                int balanceId;


                using (var scope = new TransactionScope(
                    TransactionScopeOption.RequiresNew,
                    new TransactionOptions
                    {
                        IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
                        Timeout = TimeSpan.FromMinutes(5)
                    }))
                {
                    var nextFolio = context.SA_POSHitBalance
                        .Where(a => a.Cat_CompanyId_FK == companyId)
                        .Select(a => a.Folio)
                        .DefaultIfEmpty(0)
                        .Max() + 1;

                    var balance = new Model.SA_POSHitBalance
                    {
                        Cat_CompanyId_FK = companyId,
                        Folio = nextFolio,
                        TrasanccionDate = fechaArchivo.Value,
                        Status = Model.System.enums.Sales.POS.BalanceStatus.Creado,
                        Created_User = userId,
                        Created_Date = DateTime.Now
                    };

                    context.SA_POSHitBalance.Add(balance);
                    context.SaveChanges();

                    items.ForEach(i => i.SA_POSHitBalanceId_FK = balance.Id);
                    foreach (var item in items)
                        context.SA_POSHitBalanceItems.Add(item);

                    balance.PurchaseAmount = items.Sum(x => x.Amount);
                    balance.QuantityItems = items.Count;

                    context.SaveChanges();

                    balanceId = balance.Id;
                    scope.Complete();
                }

                // ================= CONCILIACIÓN =================
                SyncReconcilie(context, balanceId, companyId, userId);

                return balanceId;
            }





            private static void SyncReconcilie(
                    ERPContext context,
                    int balanceId,
                    int companyId,
                    int userId)
            {
                var items = context.SA_POSHitBalanceItems
                    .Where(a =>
                        a.SA_POSHitBalanceId_FK == balanceId &&
                        a.Status == Model.System.enums.Sales.POS.BalanceItemStatus.Created)
                    .ToList();

                if (!items.Any())
                    return;

                foreach (var item in items)
                {
                    var pos = context.SA_POS
                        .Where(a =>
                            a.Created_Date > DbFunctions.AddDays(item.TransactionTime, -1) &&
                            a.Created_Date < DbFunctions.AddDays(DateTime.Now, 1) &&
                            a.Status != Model.System.enums.Retail.POSStatus.Cancelado &&
                            a.Status != Model.System.enums.Retail.POSStatus.CanceladoParcial &&
                            a.SA_POSItems.Any(i => i.AuthorizationCode == item.Folio_Authorization))
                        .FirstOrDefault();

                    item.Modified_Date = DateTime.Now;
                    item.Modified_User = userId;

                    if (pos == null)
                    {
                        item.Status = Model.System.enums.Sales.POS.BalanceItemStatus.NoFound;
                        continue;
                    }

                    var posItem = pos.SA_POSItems
                        .FirstOrDefault(a => !a.Cancelled && !a.ItIsAGift);

                    item.SA_POSId_FK = pos.Id;
                    item.SA_POSItemId_FK = posItem?.Id;

                    if (posItem != null && posItem.Total == item.Amount)
                        item.Status = Model.System.enums.Sales.POS.BalanceItemStatus.Reconciled;
                    else
                        item.Status = Model.System.enums.Sales.POS.BalanceItemStatus.PriceDifference;
                }

                context.SaveChanges();

                var balance = context.SA_POSHitBalance
                    .FirstOrDefault(a => a.Id == balanceId && a.Cat_CompanyId_FK == companyId);

                if (balance == null)
                    return;

                balance.Status = balance.SA_POSHitBalanceItems
                    .All(a => a.Status == Model.System.enums.Sales.POS.BalanceItemStatus.Reconciled)
                        ? Model.System.enums.Sales.POS.BalanceStatus.Conciliado
                        : Model.System.enums.Sales.POS.BalanceStatus.Conciliando;

                context.SaveChanges();
            }



        }



        private static void LogErroHit(
            string logPath,
            string fileName,
            string message,
            bool isError = false,
            Exception ex = null)
        {
            using (var writer = new StreamWriter(logPath, true))
            {
                writer.WriteLine("========================================");
                writer.WriteLine($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                writer.WriteLine($"Archivo: {fileName}");
                writer.WriteLine($"Resultado: {(isError ? "ERROR" : "OK")}");
                writer.WriteLine($"Mensaje: {message}");

                if (ex != null)
                {
                    writer.WriteLine("StackTrace:");
                    writer.WriteLine(ex.StackTrace);
                }
                writer.WriteLine();
            }
        }

        #endregion






    }

}