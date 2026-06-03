using Autofac;
using Autofac.Integration.Mvc;
using Hangfire;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Services;
using ITNS.ERP.Services._Utils;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.STP;
using ITNS.ERP.Services.DataToSync;
using ITNS.ERP.Services.Financial;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services.POSServices;
using ITNS.ERP.Services.POSServices.ClubPagoServices;
using ITNS.ERP.Services.POSServices.PayJoyServices;
using ITNS.ERP.Services.POSServices.TiempoAire;
using ITNS.ERP.Services.Production;
using ITNS.ERP.Services.ReportsServices;
using ITNS.ERP.Services.Stamped;
//using ITNS.ERP.Services.UploadFIlesToSharePointService;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Web.Identity;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.DataProtection;
using Owin;
//using Microsoft.Extensions.Caching.Memory;
//using Microsoft.Extensions.Options;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web
{
    public class Bootstrapper
    {
        public static void Run(IAppBuilder app)
        {
            SetAutofacContainer(app);
        }

        private static void SetAutofacContainer(IAppBuilder app)
        {
            var builder = new ContainerBuilder();

            // REGISTER DEPENDENCIES
            builder.RegisterType<ApplicationDbContext>().AsSelf().InstancePerRequest();
            builder.RegisterType<CustomUserStore>().As<IUserStore<ApplicationUser, int>>().InstancePerRequest();
            builder.RegisterType<ApplicationUserManager>().AsSelf().InstancePerRequest();
            builder.RegisterType<ApplicationSignInManager>().AsSelf().InstancePerRequest();
            builder.Register<IAuthenticationManager>(c => HttpContext.Current.GetOwinContext().Authentication).InstancePerRequest();
            builder.Register<IDataProtectionProvider>(c => app.GetDataProtectionProvider()).InstancePerRequest();



            builder.RegisterControllers(Assembly.GetExecutingAssembly());
            builder.RegisterType<ExtensibleActionInvoker>().As<IActionInvoker>();
            builder.RegisterControllers(Assembly.GetExecutingAssembly()).InjectActionInvoker();

            #region Cache
            //builder.RegisterType<MemoryCache>().As<IMemoryCache>().SingleInstance();
            //builder.RegisterGeneric(typeof(OptionsManager<>)).As(typeof(IOptions<>)).SingleInstance();
            //builder.RegisterGeneric(typeof(OptionsManager<>)).As(typeof(IOptionsSnapshot<>)).InstancePerLifetimeScope();
            //builder.RegisterGeneric(typeof(OptionsMonitor<>)).As(typeof(IOptionsMonitor<>)).SingleInstance();
            //builder.RegisterGeneric(typeof(OptionsFactory<>)).As(typeof(IOptionsFactory<>));
            //builder.RegisterGeneric(typeof(OptionsCache<>)).As(typeof(IOptionsMonitorCache<>)).SingleInstance();
            #endregion

            builder.RegisterType<UnitOfWork>().As<IUnitOfWork>().InstancePerLifetimeScope();
            builder.RegisterType<DbFactory>().As<IDbFactory>().InstancePerLifetimeScope();
            builder.RegisterGeneric(typeof(EntityBaseRepository<>)).As(typeof(IEntityBaseRepository<>)).InstancePerLifetimeScope();

            //Services
            builder.RegisterType<NotificationServices>()
                .As<INotificationServices>()
                .InstancePerLifetimeScope();

            builder.RegisterType<NotificationSMSService>()
                .As<INotificationSMSService>()
                .InstancePerLifetimeScope();

            //Policy
            builder.RegisterType<PolicyService>()
                .As<PolicyService>()
                .InstancePerRequest();

            #region ServicesCreditos 
            // BirdService
            builder.RegisterType<BirdService>()
                .As<IBirdService>()
                .InstancePerRequest();

            // CirculoCreditoService
            builder.RegisterType<CirculoCreditoService>()
                .As<ICirculoCreditoService>()
                .InstancePerRequest();

            // ReportsCreditsService
            builder.RegisterType<ReportsCreditsService>()
                .As<IReportsCreditsService>()
                .InstancePerLifetimeScope();

            // STPService
            builder.RegisterType<STPService>()
                .As<ISTPService>()
                .InstancePerLifetimeScope();

            // BuroCreditoService
            builder.RegisterType<BuroCreditoService>()
                .As<IBuroCreditoService>()
                .InstancePerRequest();

            // SMSMasivosService
            builder.RegisterType<SMSMasivosService>()
                .As<ISMSMasivosService>()
                .InstancePerRequest();

            // MoffinService
            builder.RegisterType<MoffinService>()
                .As<IMoffinService>()
                .InstancePerRequest();

            // SuperCreditosService
            builder.RegisterType<SuperCreditosService>()
                .As<ISuperCreditosService>()
                .InstancePerRequest();

            // MetaMapService
            builder.RegisterType<MetaMapService>()
                .As<IMetaMapService>()
                .InstancePerLifetimeScope();

            // ConektaService
            builder.RegisterType<ConektaService>()
                .As<IConektaService>()
                .InstancePerRequest();

            // TrustonicService
            builder.RegisterType<TrustonicService>()
                .As<ITrustonicService>()
                .InstancePerRequest();

            // Service CreditInfoService
            builder.RegisterType<CreditInfoService>()
                .As<ICreditInfoService>()
                .InstancePerRequest();

            builder.RegisterType<ExecuteScrptSQLService>()
                .As<IExecuteScrptSQLService>()
                .InstancePerRequest();

            builder.RegisterType<ConvenioeInversionistasService>()
                .As<IConvenioeInversionistasService>()
                .InstancePerRequest();

            builder.RegisterType<ContratosService>()
                .As<IContratosService>()
                .InstancePerRequest();

            builder.RegisterType<ConvenioComisionesService>()
                .As<IConvenioComisionesService>()
                .InstancePerLifetimeScope();

            // Service CreditInfoService
            builder.RegisterType<CreditoService>()
                .As<ICreditoService>()
                .InstancePerRequest();

            builder.RegisterType<WorkFlowService>()
                .As<IWorkFlowService>()
                .InstancePerLifetimeScope();
            
            builder.RegisterType<BuroCreditoInfoService>()
                .As<IBuroCreditoInfoService>()
                .InstancePerLifetimeScope();

            builder.RegisterType<CreditReactivationService>()
                .As<ICreditReactivationService>()
                .InstancePerRequest();

            builder.RegisterType<VentaCanceladaService>()
                .As<IVentaCanceladaService>()
                .InstancePerRequest();

            builder.RegisterType<CreditCatalogService>()
                .As<ICreditCatalogService>()
                .InstancePerRequest();

            builder.RegisterType<HeyBankService>()
                .As<IHeyBankService>()
                .InstancePerRequest();

            builder.RegisterType<ConektaEfectivoService>()
                .As<IConektaEfectivoService>()
                .InstancePerRequest();

            builder.RegisterType<ConektaTarjetaService>()
                .As<IConektaTarjetaService>()
                .InstancePerRequest();

            builder.RegisterType<OXXOPayService>()
                .As<IOXXOPayService>()
                .InstancePerRequest();

            builder.RegisterType<AppMovilService>()
                 .As<IAppMovilService>()
                 .InstancePerRequest();

            builder.RegisterType<PonderacionService>()
                 .As<IPonderacionService>()
                 .InstancePerRequest();

            builder.RegisterType<CreditDataTableService>()
                 .As<ICreditDataTableService>()
                 .InstancePerLifetimeScope();

            builder.RegisterType<ModeliasService>()
             .As<IModeliasService>()
             .InstancePerRequest();

            #endregion


            //ComboBox
            builder.RegisterType<GetComboBox>()
               .As<IComboBox>()
               .InstancePerRequest();

            //timbrado de cfdi
            builder.RegisterType<StampedServices>()
               .As<IStampedServices>()
               .InstancePerRequest();


            //Addenda Soriana
            builder.RegisterType<AddendaSorianaService>()
               .As<IAddendaSorianaService>()
               .InstancePerRequest();

            //Services - Manejo de candados de dispositivos
            builder.RegisterType<SuperCreditosService>()
                .As<ISuperCreditosService>()
                .InstancePerRequest();

            //Services - Manejo de candados de dispositivos
            builder.RegisterType<SafeUEMService>()
                .As<ISafeUEMService>()
                .InstancePerRequest();

            //Services - Manejo de candados de dispositivos
            builder.RegisterType<TrustonicService>()
                .As<ITrustonicService>()
                .InstancePerRequest();

            //Services - Manejo de candados de dispositivos
            builder.RegisterType<DataCultrService>()
                .As<IDataCultrService>()
                .InstancePerRequest();

            //Services - Manejo de candados de Tablets WiFi 
            builder.RegisterType<DataCultrTabletService>()
                .As<IDataCultrTabletService>()
                .InstancePerRequest();

            //Services - Manejo de candados de dispositivos
            builder.RegisterType<PayTriggerService>()
                .As<IPayTriggerService>()
                .InstancePerRequest();

            //Services - Manejo de candados de dispositivos
            builder.RegisterType<KnoxGuardService>()
                .As<IKnoxGuardService>()
                .InstancePerRequest();

            //Services - Manejo de candados de dispositivos
            builder.RegisterType<MultiCandadoService>()
                .As<IMultiCandadoService>()
                .InstancePerRequest();


            //Services - Registro de Pagos a créditos
            builder.RegisterType<PagoService>()
                .As<IPagoServices>()
                .InstancePerRequest();

            //Services - Código Postal
            builder.RegisterType<CodigoPostalService>()
                .As<ICodigoPostalService>()
                .InstancePerRequest();

            //Services - Reestructura créditos
            builder.RegisterType<ReestructuraService>()
                .As<IReestructuraService>()
                .InstancePerRequest();

            //Services - CreditPOSService
            builder.RegisterType<CreditPOSService>()
                .As<ICreditPOSService>()
                .InstancePerRequest();

            //Services - CreditPOSService
            builder.RegisterType<CalificacionService>()
                .As<ICalificacionService>()
                .InstancePerRequest();

            //Services - CreditPOSService
            builder.RegisterType<TruoraService>()
                .As<ITruoraService>()
                .InstancePerRequest();


            //Services - HIT
            builder.RegisterType<HitServices>()
                .As<IHitServices>()
                .InstancePerRequest();

            //Services - JARBOSS
            builder.RegisterType<JarbossService>()
                .As<IJarbossWebhookService>()
                .InstancePerRequest();

            //Services - ICreditInvoiceService
            builder.RegisterType<CreditInvoiceService>()
                .As<ICreditInvoiceService>()
                .InstancePerRequest();

            //Services - IValidacionColumnaService
            builder.RegisterType<ValidacionColumnaService>()
                .As<IValidacionColumnaService>()
                .InstancePerRequest();

            //Services - ICreditEvalService
            builder.RegisterType<CreditEvalService>()
                .As<ICreditEvalService>()
                .InstancePerRequest();

            //Services - IModeliasService
            builder.RegisterType<ModeliasService>()
                .As<IModeliasService>()
                .InstancePerRequest();

            //Services - IModeliasService
            builder.RegisterType<WorkFlowTracker>()
                .As<IWorkFlowTracker>()
                .InstancePerRequest();


            //DAta log service

            builder.RegisterType<DataToSyncService>().As<IDataToSync>().InstancePerLifetimeScope();

            builder.RegisterType<Sqids.SqidsEncoder>().SingleInstance();

            builder.Register(c => new Sqids.SqidsOptions {
                Alphabet = "mTHivO7hx3RAbr1f586SwjNnK2lgpcUVuG09BCtekZdJ4DYFPaWoMLQEsXIqyz",
                MinLength = 10
            }).SingleInstance();

         

            //Action Filter
            builder.RegisterType<CustomActionFilter>().PropertiesAutowired();
            builder.RegisterFilterProvider();



            //FileUploaToSharePOint Service
            //builder.RegisterType<UploadFIlesToSharePointService>()
            //       .As<IUploadFIlesToSharePoint>()
            //       .InstancePerRequest();

            builder.RegisterType<TiempoAireAPISService>().As<ITiempoAireAPISService>().InstancePerRequest();

            builder.RegisterType<ClubPagoService>().As<IClubPagoService>().InstancePerRequest();


            builder.RegisterType<ReportService>().As<IReportService>().InstancePerLifetimeScope();
            builder.RegisterType<DataDumpService>().As<IDataDumpService>().InstancePerLifetimeScope();


            builder.RegisterType<Services.ETL.Services.LmxETLServices >().As<Services.ETL.Services.ILmxETLServices >().InstancePerLifetimeScope();
            builder.RegisterType<Services.ETL.Services.CtyETLServices>().As<Services.ETL.Services.ICtyETLServices>().InstancePerLifetimeScope();

            builder.RegisterType<PayJoyService>().As<IPayJoyService>().InstancePerRequest();
            builder.RegisterType<Services.CatalogsServices.CustomerServices>().As<Services.CatalogsServices.ICustomerServices>().InstancePerLifetimeScope();
            builder.RegisterType<PagoServiciosService>().As<IPagoServiciosService>().InstancePerRequest();

            builder.RegisterType<PagoServiciosConciliacionService>().As<IPagoServiciosConciliacionService>().InstancePerLifetimeScope();

            builder.RegisterType<TemplateCreditoService>().As<ITemplateCreditoService>().InstancePerRequest();

            builder.RegisterType<SpecialOfferService>().As<ISpecialOfferService>().InstancePerLifetimeScope();            
            builder.RegisterType<ManifiestoFinancialServices>().As<IManifiestoFinancialServices>().InstancePerLifetimeScope();

            builder.RegisterType<Services.Admin.User.Account>().As<Services.Admin.User.IAccount>().InstancePerLifetimeScope();

            IContainer container = builder.Build();

            //GlobalConfiguration.Configuration.UseAutofacActivator(container, false);
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container));
            GlobalConfiguration.Configuration.UseAutofacActivator(container);

            ///GlobalConfiguration.Configuration.UseAutofacActivator(container);
            app.UseAutofacMiddleware(container);
            app.UseAutofacMvc();
        }
    }
}