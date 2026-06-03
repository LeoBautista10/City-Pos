using Hangfire;
using Hangfire.SqlServer;
using Hangfire.Storage;
using ITNS.ERP.Services.CatalogsServices;
using ITNS.ERP.Services.ETL.Services;
using ITNS.ERP.Services.Financial;
using ITNS.ERP.Services.POSServices;
using ITNS.ERP.Services.ReportsServices;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Identity;
using Owin;
using System;
using System.Configuration;

namespace ITNS.ERP.Web
{
    public partial class Startup
    {
        
        public void ConfigureHanfire(IAppBuilder app)
        {
            var appSettings = ConfigurationManager.AppSettings;
            bool EnableHangFire = bool.Parse(appSettings["EnableHangFire"] ?? "false");
            bool GenerateDatDump = bool.Parse(appSettings["DataDump"] ?? "false");
            bool GenerateDoInventory = bool.Parse(appSettings["DoInventory"] ?? "false");
            bool SyncAndProcessCancelSAT = bool.Parse(appSettings["SyncAndProcessCancelSAT"] ?? "false");
            string ETL_Group = appSettings["ETL_Group"] ?? string.Empty;
            string FilesLocation = appSettings["FilesLocation"];
            bool ProjectInProduction = bool.Parse(appSettings["ProjectInProduction"] ?? "false");
            bool SyncHit = bool.Parse(appSettings["SyncHit"] ?? "false");


            if (EnableHangFire == false)
                return;

            GlobalConfiguration.Configuration
                 .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseColouredConsoleLogProvider()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage("ERPConnection", new SqlServerStorageOptions
                {
                    SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                    QueuePollInterval = TimeSpan.Zero,
                    UseRecommendedIsolationLevel = true,
                    DisableGlobalLocks = true

                });
                


            var options = new DashboardOptions
            {
                Authorization = new[] { new CustomAuthorizationFilter() },
            };

            app.UseHangfireDashboard("/hangfire", options);

            var OptionsServer = new BackgroundJobServerOptions
            {
                SchedulePollingInterval = TimeSpan.FromMinutes(10)
            };
            
            app.UseHangfireServer(OptionsServer);

 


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


            RutingJobs RJ = new RutingJobs();
            
            if (EnableHangFire)
            {

                if (SyncAndProcessCancelSAT)
                    RJ.SyncCancelInvoicesSAT();

                if (GenerateDatDump)
                    RJ.DataDump();

                RJ.ResetPOS_NextFolioWarhouse();
                
                RJ.BoxCutGeneration();
                RJ.BoxCutSinDeposito();
                if (GenerateDoInventory)
                    RJ.Inventory();

                //if (SyncHit)
                //    RJ.SyncHit();


                RecurringJob.AddOrUpdate<Services.Admin.User.IAccount>("ChangePasswordsFromTimeToTime", service => service.CheckChangePasswordFromTimeToTime(), "0 0 5 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });



                switch (ETL_Group)
                {
                    case "CTY":
                        #region Etls
                        RecurringJob.AddOrUpdate<ICtyETLServices>("ETL_Creditos", service => service.Creditos(), "0 0 3 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ICtyETLServices>("ETL_Pagos", service => service.Pagos(), "0 20 3 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ICtyETLServices>("ETL_Dispositivos", service => service.Dispositivos(), "0 30 3 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ICtyETLServices>("ETL_Amortizaciones", service => service.Amortizaciones(), "0 40 3 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });

                        #endregion

                        #region Others
                        RecurringJob.AddOrUpdate<ISpecialOfferService>("EndExpiredPromotions", service => service.EndExpiredPromotions(), "0 0 4 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });

                        RJ.SyncPosCredit(ProjectInProduction);
                        RJ.SyncPosCreditLessPago();
                        #endregion
                         

                        break;
                    case "LMX":

                        #region DataDumps
                        RecurringJob.AddOrUpdate<IDataDumpService>("DataDump_Customer", service => service.CustomerDataDump(FilesLocation, "en-US"), "0 0 23 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });

                        /*syncronizar 12:00*/
                        RecurringJob.AddOrUpdate<IDataDumpService>("DataDump_InvoiceiItemSpecificCostLot", service => service.GetInvoiceiItemSpecificCostLotDataDump(FilesLocation), "0 0 12,23 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")

                        });
                        /*syncronizar 12:00*/

                        RecurringJob.AddOrUpdate<IDataDumpService>("DataDump_InventoryDetail", service => service.GetInventoryDetailDataDump(FilesLocation), "0 0 12,23 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")

                        });
                        /*syncronizar 12:00*/
                        RecurringJob.AddOrUpdate<IDataDumpService>("DataDump_CXC", service => service.GetCXCDataDump(FilesLocation), "0 0 12,23 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")

                        });
                        RecurringJob.AddOrUpdate<IDataDumpService>("DataDump_HistoricInvoices", service => service.GetHistoricInvoicesDataDump(FilesLocation), "0 0 23 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")

                        });
                        RecurringJob.AddOrUpdate<IDataDumpService>("DataDump_Sales", service => service.GetSalesDataDump(FilesLocation), "0 0 23 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")

                        });
                        RecurringJob.AddOrUpdate<IDataDumpService>("DataDump_OrderItem", service => service.GetOrderItemDataDump(FilesLocation), "0 0 23 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")

                        });
                        RecurringJob.AddOrUpdate<IDataDumpService>("DataDump_GetDasboardPurchaseOrder_OCItem", service => service.GetDasboardPurchaseOrder_OCItemDataDump(FilesLocation), "0 18 23 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")

                        });

                        RecurringJob.AddOrUpdate<IDataDumpService>("DataDump_GetLegder", service => service.GetLedgerDataDump(FilesLocation), "0 0 23 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")

                        });

                        RecurringJob.AddOrUpdate<IDataDumpService>("DataDump_GetSaleReport", service => service.GetSaleReportDataDump(FilesLocation), "0 0 23 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")

                        });
                        RecurringJob.AddOrUpdate<IDataDumpService>("DataDump_GetRuteoReport", service => service.GetRuteoReportDataDump(FilesLocation), "0 0 23 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")

                        });

                        RecurringJob.AddOrUpdate<IDataDumpService>("DataDump_Importacion", service => service.GetImportReportDataDump(FilesLocation), "0 0 6 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")

                        });
                        RecurringJob.AddOrUpdate<IDataDumpService>("DataDump_Fletes", service => service.GetFreightDataDump(FilesLocation), "0 20 6 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")

                        });

                        #endregion

                        #region Etls
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_Customer", service => service.Customer(), "0 0 1,9,11,13,15,17 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_Logistic", service => service.Logistic(), "0 0 9,11,13,15,17 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_HistoricInvoices", service => service.HistoricInvoices(), "0 2 5,9,11,13,15,17 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_InvoiceiItemSpecificCostLot", service => service.InvoiceiItemSpecificCostLot(12), "0 0 1 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_InvoiceiItemSpecificCostLot_Short", service => service.InvoiceiItemSpecificCostLot(1), "0 15 9,11,13,15,17 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });

                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_OrderItem", service => service.OrderItem(18), "0 0 0 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_OrderItem_Short", service => service.OrderItem(1), "0 0 9,11,13,15,17 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });

                        //
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_CxC", service => service.CxC(), "0 5 4,9,11,13,15,17 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });

                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_Sale", service => service.Sale(8), "0 0 23 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_Sale_Short", service => service.Sale(8), "0 0 10,13,16 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });

                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_InventoryDetail", service => service.InventoryDetail(), "0 6 4,9,11,13,15,17 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_Items", service => service.Items(), "0 0 2,9,11,13,15,17 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_InventoryByDate", service => service.InventoryByDate(), "0 20 2,10,13,16 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_PurchaseOrderItems", service => service.PurchaseOrderItems(), "0 0 5 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_PurchaseOrderItems_Short", service => service.PurchaseOrderItems(), "0 0 10,13,14 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_LedgerAndOtherExpenses", service => service.LedgerAndOtherExpenses(), "0 10 3,14 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_OCByProducto", service => service.OCByProducto(12), "0 5 4 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_OCByProducto_Short", service => service.OCByProducto(1), "0 5 9,11,13,15,17 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<ILmxETLServices>("ETL_HistoricMovements", service => service.HistoricMovements(), "0 0 21,10,13,16 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });

                        #endregion

                        #region Others

                     

                        #endregion

                        break;
                    case "BON":
                        RecurringJob.AddOrUpdate<IManifiestoFinancialServices>("Release_vales_FromCancelInvoice", service => service.ReleaseValesFromInvoicesCancel(), "0 0 23,8,9,10,11,12,13 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });
                        RecurringJob.AddOrUpdate<IManifiestoFinancialServices>("Release_vales_FronCancelPOs", service => service.ReleasePOFromSupplierInvoice(), "0 0 23,8,9,10,11,12,13 1/1 * *", new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)")
                        });


                        break;
                    default:
                        break;
                }


            }
            else
            {
                using (var connection = JobStorage.Current.GetConnection())
                {
                    foreach (var recurringJob in connection.GetRecurringJobs())
                    {
                            BackgroundJob.Delete(recurringJob.Id);
                            RecurringJob.RemoveIfExists(recurringJob.Id);
                    } 
                } 
            }
        }


    }
}