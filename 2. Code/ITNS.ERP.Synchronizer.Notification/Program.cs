 
using ITNS.ERP.Data; 
using ITNS.ERP.Model;
using ITNS.ERP.Synchronizer.Notification.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data; 
using System.Data.SqlClient; 
using System.Diagnostics.Contracts;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Contexts; 

namespace ITNS.ERP.Synchronizer.Notification
{
    class Program
    {
        static void Main(string[] args)
        {
            //SendExample();
            Configuration ConfigApp = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
            string TypeNotification = ConfigApp.AppSettings.Settings["TypeNotification"].Value;

            if (TypeNotification == "1")
            {
                if (DateTime.Now.DayOfWeek == DayOfWeek.Monday)
                {
                    SendCustumerInvoice(TypeNotification);
                }
            }
            else
            {
                if (DateTime.Now.DayOfWeek == DayOfWeek.Tuesday || DateTime.Now.DayOfWeek == DayOfWeek.Thursday)
                {
                    SendCustumerInvoice();
                }

                if (DateTime.Now.DayOfWeek == DayOfWeek.Monday
                    || DateTime.Now.DayOfWeek == DayOfWeek.Tuesday
                    || DateTime.Now.DayOfWeek == DayOfWeek.Wednesday
                    || DateTime.Now.DayOfWeek == DayOfWeek.Thursday
                    || DateTime.Now.DayOfWeek == DayOfWeek.Friday
                    )
                {
                    SendSellerInvoice();
                    SendPendingReception();
                    SendWarehouseHistoricalTransitoExist();
                    SendLogisticETD();
                    SendLogisticATA();
                }
            }
        }

        public static void SendCustumerInvoice(string TypeNotification)
        {
            Notification _Notification = new Notification();
            try
            {
                using (var _context = new ERPContext())
                {
                    foreach (var Company in _context.Company.ToList())
                    {
                        List<CFDI_Invoice> Result = _context.CFDI_Invoice.Where(a => a.Cat_CompanyId_FK == Company.Id
                                                                                && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5 || a.Cat_TypeInvoiceId_FK == 8)
                                                                                && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6)
                                                                                && (a.Customer.CXC_Expired)
                                                                                ).OrderByDescending(a => a.Created_Date).ToList();

                        List<VMInvoice> Invoice = new List<VMInvoice>();
                        foreach (var invoice in Result)
                        {
                            Invoice.Add(new VMInvoice(invoice));
                        }

                        _Notification.SendMailCXCType1(Invoice.ToList(), Company.Id);
                    }
                }
            }

            catch (Exception e)
            { }

        }
        public static void SendCustumerInvoice()
        {
            Notification _Notification = new Notification();
            try
            {
                using (var _context = new ERPContext())
                {
                    foreach (var Company in _context.Company.ToList())
                    {
                        List<CFDI_Invoice> Result = _context.CFDI_Invoice.Where(a => a.Cat_CompanyId_FK == Company.Id
                                                                                && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5 || a.Cat_TypeInvoiceId_FK == 8)
                                                                                && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6)
                                                                                && (a.Customer.CXC_Expired)
                                                                                ).OrderByDescending(a => a.Created_Date).ToList();

                        List<VMInvoice> Invoice = new List<VMInvoice>();
                        foreach (var invoice in Result)
                        {
                            Invoice.Add(new VMInvoice(invoice));
                        }

                        _Notification.SendMail(Invoice.ToList(), Company.Id);
                    }
                }
            }

            catch (Exception e)
            { }

        }
        
        public static void SendSellerInvoice()
        {
            Notification _Notification = new Notification();
            try
            {
                using (var _context = new ERPContext())
                {
                    foreach (var Company in _context.Company.ToList())
                    {
                        List<CFDI_Invoice> Result = _context.CFDI_Invoice.Where(a => a.Cat_CompanyId_FK == Company.Id
                                                                                && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5 || a.Cat_TypeInvoiceId_FK == 8)
                                                                                && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6)
                                                                                //&& (a.Customer.CXC_Expired)
                                                                                ).OrderByDescending(a => a.Created_Date).ToList();

                        List<VMInvoice> Invoice = new List<VMInvoice>();
                        foreach (var invoice in Result)
                        {
                            Invoice.Add(new VMInvoice(invoice));
                        }

                        _Notification.SendMailSeller(Invoice.Where(w=> w.Day<1).ToList(), Company.Id);
                    }
                }
            }

            catch (Exception e)
            { }

        }

        public static void SendPendingReception()
        {
            Notification _Notification = new Notification();
            try
            {
                using (var _context = new ERPContext())
                {
                    foreach (var Company in _context.Company.ToList())
                    {
                        List<PurchaseOrder> Result = _context.PurchaseOrder.Where(a => a.Cat_CompanyId_FK == Company.Id
                                                                                    && a.Received != true
                                                                                    && a.Sys_PurchaseStatusId_FK == 24
                                                                                    && a.ArticleService
                                                                                ).OrderByDescending(a => a.Created_Date).ToList();

                        var ReceptionWithInvoice = _context.Company.Single(a => a.Id == Company.Id).CompanySystemAlteration.ReceptionWithInvoice;
                        List<VMReception> Reception = new List<VMReception>();
                        foreach (var invoice in Result)
                        {
                            Reception.Add(new VMReception(invoice, ReceptionWithInvoice));
                        }

                        _Notification.SendMailReception(Reception.Where(w => w.Invoice == true && w.InvoiceC == true && w.Received == null && w.RecivedLate == true).ToList());
                    }
                }
            }

            catch (Exception e)
            { }

        }  
        public static bool SendWarehouseHistoricalTransitoExist()
        {
            Notification _Notification = new Notification();
            try
            {
                ICollection<WarehouseItem_Historical> NewHistoricals = new List<WarehouseItem_Historical>();
                 
                using (var _context = new ERPContext())
                {
                    var companies = _context.Company.Where(a => a.Active);
                    foreach (var CompanyItem in companies)
                    {
                        if (_context.WarehouseItem_Historical.Any(a => a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyItem.Id))
                        {
                            int Year = _context.WarehouseItem_Historical.Where(a => a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyItem.Id).Select(a => a.Year).Max();
                            int Month = _context.WarehouseItem_Historical.Where(a => a.Year == Year && a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyItem.Id).Select(a => a.Month).Max();
                            int Day = _context.WarehouseItem_Historical.Where(a => a.Year == Year && a.Month == Month && a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyItem.Id).Select(a => a.Day).Max();

                            string LastBackup = new DateTime(Year, Month, Day).ToString("yyyy-MM-dd");
                            string Current = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");

                            if (LastBackup == Current)
                            {
                                if (_context.WarehouseItem_Historical.Any(a => a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyItem.Id
                                 && a.WarehouseItem.Warehouse.Name.Contains("Tansito")
                                 && a.Year == Year
                                 && a.Month == Month
                                 && a.Day == Day))
                                {
                                    _Notification.SendMailTansitoStock();
                                }
                            }
                        } 
                    }
                    _context.SaveChanges();
                } 

                return true;
            }
            catch (Exception ex)
            {  
                return false;
            }
        }
         
        public static bool SendLogisticETD()
        {
            Notification _Notification = new Notification();
            try
            {
                ICollection<PurchaseOrder> PurchaseOrder = new List<PurchaseOrder>();

                using (var _context = new ERPContext())
                {
                    var companies = _context.Company.Where(a => a.Active);
                    foreach (var CompanyItem in companies)
                    {
                        if (_context.Logistic.Any(a => a.PurchaseOrder.Cat_CompanyId_FK == CompanyItem.Id ))
                        {
                            var today = DateTime.UtcNow.Date;
                            var POETD = _context.Logistic.Where(a => a.PurchaseOrder.Cat_CompanyId_FK == CompanyItem.Id && a.ATD == null && a.ETD != null && a.ETD.Value.Year>2024 
                            && a.Sys_StatusId_FK != 1 && a.Sys_StatusId_FK != 4 && a.Sys_StatusId_FK != 3 && a.PurchaseOrder.Sys_PurchaseStatusId_FK == 24
                            ).ToList().Where(w=>  Math.Abs((w.ETD.Value.Date - today).TotalDays) <= 15).ToList();

                            var POATD = _context.Logistic.Where(a => a.PurchaseOrder.Cat_CompanyId_FK == CompanyItem.Id && a.ATD != null && a.ETD != null && a.ETD.Value.Year > 2024
                            && a.Sys_StatusId_FK != 1 && a.Sys_StatusId_FK != 4 && a.Sys_StatusId_FK != 3 && a.PurchaseOrder.Sys_PurchaseStatusId_FK == 24
                            && a.ATD> a.ETD).ToList();


                            _Notification.SendMailLogisticETD(POETD, POATD, CompanyItem.Id);

                        }
                    } 
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static bool SendLogisticATA()
        {
            Notification _Notification = new Notification();
            try
            {
                ICollection<PurchaseOrder> PurchaseOrder = new List<PurchaseOrder>();

                using (var _context = new ERPContext())
                {
                    var companies = _context.Company.Where(a => a.Active);
                    foreach (var CompanyItem in companies)
                    {
                        if (_context.Logistic.Any(a => a.PurchaseOrder.Cat_CompanyId_FK == CompanyItem.Id))
                        {
                            var today = DateTime.UtcNow.Date;
                            var POETD = _context.Logistic.Where(a => a.PurchaseOrder.Cat_CompanyId_FK == CompanyItem.Id && a.ATA == null && a.ETA != null && a.ATD != null && a.ETA.Value.Year > 2024
                            && a.Sys_StatusId_FK != 1 && a.Sys_StatusId_FK != 4 && a.Sys_StatusId_FK != 3 && a.PurchaseOrder.Sys_PurchaseStatusId_FK ==24
                            ).ToList().Where(w => Math.Abs((w.ETA.Value.Date - today).TotalDays) >= 15).ToList();

                            var POATD = _context.Logistic.Where(a => a.PurchaseOrder.Cat_CompanyId_FK == CompanyItem.Id && a.ATA != null && a.ETA != null && a.ATD != null && a.ETA.Value.Year > 2024
                            && a.Sys_StatusId_FK != 1 && a.Sys_StatusId_FK != 4 && a.Sys_StatusId_FK != 3 && a.PurchaseOrder.Sys_PurchaseStatusId_FK == 24
                            && a.ATA > a.ETA).ToList();


                            _Notification.SendMailLogisticATA(POETD, POATD, CompanyItem.Id);

                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public static void SendExample()
        {
            Notification _Notification = new Notification();
            try
            {
                _Notification.SendExample();
            }

            catch (Exception e)
            { }

        }
    }
}
