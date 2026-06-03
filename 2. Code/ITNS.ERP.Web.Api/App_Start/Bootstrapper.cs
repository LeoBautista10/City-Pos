using Autofac;
using Autofac.Integration.Mvc;
using Autofac.Integration.WebApi;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.STP;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services.ReportsServices;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Web.Api.Helpers;
using System.Reflection;
using System.Web.Http;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Api.App_Start
{
    public class Bootstrapper
    {
        public static void Run()
        {
            SetAutofacContainer();
        }

        private static void SetAutofacContainer()
        {
            var builder = new ContainerBuilder();

            builder.RegisterApiControllers(Assembly.GetExecutingAssembly());
    
            builder.RegisterType<UnitOfWork>().As<IUnitOfWork>().InstancePerRequest();
            builder.RegisterType<DbFactory>().As<IDbFactory>().InstancePerRequest();

            //Repositories
            builder.RegisterGeneric(typeof(EntityBaseRepository<>))
                   .As(typeof(IEntityBaseRepository<>))
                   .InstancePerRequest();

            //Services
            builder.RegisterType<NotificationServices>()
                .As<INotificationServices>()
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
                .InstancePerRequest();

            // STPService
            builder.RegisterType<STPService>()
                .As<ISTPService>()
                .InstancePerRequest();

            // MotoresCreditosService
            builder.RegisterType<MotoresCreditosService>()
                .As<IMotoresCreditosService>()
                .InstancePerRequest();

            // ConektaService
            builder.RegisterType<ConektaService>()
                .As<IConektaService>()
                .InstancePerRequest();

            // CreditInforService
            builder.RegisterType<CreditInfoService>()
                .As<ICreditInfoService>()
                .InstancePerRequest();

            // CreditoService
            builder.RegisterType<CreditoService>()
                .As<ICreditoService>()
                .InstancePerRequest();

            // SMSMasivosService
            builder.RegisterType<SMSMasivosService>()
                .As<ISMSMasivosService>()
                .InstancePerRequest();

            // BuroCreditoService
            builder.RegisterType<BuroCreditoService>()
                .As<IBuroCreditoService>()
                .InstancePerRequest();

            // MoffinService
            builder.RegisterType<MoffinService>()
                .As<IMoffinService>()
                .InstancePerRequest();


            // Pago Service
            builder.RegisterType<PagoService>()
                .As<IPagoServices>()
                .InstancePerRequest();

            builder.RegisterType<MoonFlowService>()
                .As<IMoonFlowService>()
                .InstancePerRequest();

            builder.RegisterType<MetaMapService>()
                .As<IMetaMapService>()
                .InstancePerRequest();

            builder.RegisterType<CreditReactivationService>()
                .As<ICreditReactivationService>()
                .InstancePerRequest();

            builder.RegisterType<BuroCreditoInfoService>()
                .As<IBuroCreditoInfoService>()
                .InstancePerRequest();

            builder.RegisterType<WorkFlowService>()
                .As<IWorkFlowService>()
                .InstancePerRequest();

            builder.RegisterType<ConektaEfectivoService>()
                .As<IConektaEfectivoService>()
                .InstancePerRequest();

            builder.RegisterType<ConektaTarjetaService>()
                .As<IConektaTarjetaService>()
                .InstancePerRequest();

            builder.RegisterType<TruoraService>()
                .As<ITruoraService>()
                .InstancePerRequest();

            builder.RegisterType<OXXOPayService>()
                 .As<IOXXOPayService>()
                 .InstancePerRequest();

            builder.RegisterType<CalificacionService>()
             .As<ICalificacionService>()
             .InstancePerRequest();


            builder.RegisterType<CreditInvoiceService>()
             .As<ICreditInvoiceService>()
             .InstancePerRequest();

            builder.RegisterType<StampedServices>()
             .As<IStampedServices>()
             .InstancePerRequest();

            builder.RegisterType<ModeliasService>()
             .As<IModeliasService>()
             .InstancePerRequest();

            builder.RegisterType<CreditEvalService>()
             .As<ICreditEvalService>()
             .InstancePerRequest();

            #endregion

            //Services - Manejo de candados de dispositivos
            builder.RegisterType<SuperCreditosService>().As<ISuperCreditosService>().InstancePerRequest();
            //Services - Manejo de candados de dispositivos
            builder.RegisterType<SafeUEMService>().As<ISafeUEMService>().InstancePerRequest();
            //Services - Manejo de candados de dispositivos
            builder.RegisterType<TrustonicService>().As<ITrustonicService>().InstancePerRequest();
            //Services - Manejo de candados de dispositivos
            builder.RegisterType<DataCultrService>().As<IDataCultrService>().InstancePerRequest();
            //Services - Manejo de candados de Tablets WiFi 
            builder.RegisterType<DataCultrTabletService>().As<IDataCultrTabletService>().InstancePerRequest();
            //Services - Manejo de candados de dispositivos
            builder.RegisterType<PayTriggerService>().As<IPayTriggerService>().InstancePerRequest();
            //Services - Manejo de candados de dispositivos
            builder.RegisterType<KnoxGuardService>().As<IKnoxGuardService>().InstancePerRequest();
            //Services - Manejo de candados de dispositivos
            builder.RegisterType<MultiCandadoService>().As<IMultiCandadoService>().InstancePerRequest();

            //Policy
            builder.RegisterType<PolicyService>().As<PolicyService>().InstancePerRequest();
            //ComboBox

            builder.RegisterType<GetComboBox>().As<IComboBox>().InstancePerRequest();
            builder.RegisterType<ReportService>().As<IReportService>().InstancePerRequest();


            builder.RegisterType<Sqids.SqidsEncoder>().SingleInstance();

            builder.Register(c => new Sqids.SqidsOptions
            {
                Alphabet = "mTHivO7hx3RAbr1f586SwjNnK2lgpcUVuG09BCtekZdJ4DYFPaWoMLQEsXIqyz",
                MinLength = 10
            }).SingleInstance();

            builder.RegisterType<ERP.Services.EncryptionHmacsha256Service>().As<IEncryptionHmacsha256Service>().SingleInstance();


            IContainer container = builder.Build();
            

            DependencyResolver.SetResolver(new AutofacDependencyResolver(container));
            GlobalConfiguration.Configuration.DependencyResolver =
                new AutofacWebApiDependencyResolver(container);
        }
    }
}