using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.ReportsServices.Entities.Catalog;
using ITNS.ERP.Services.ReportsServices.Entities.Customer;
using ITNS.ERP.Services.ReportsServices.Entities.Cxc;
using ITNS.ERP.Services.ReportsServices.Entities.Finance.QuotesPrices;
using ITNS.ERP.Services.ReportsServices.Entities.Invoices;
using ITNS.ERP.Services.ReportsServices.Entities.Kpi;
using ITNS.ERP.Services.ReportsServices.Entities.ledger;
using ITNS.ERP.Services.ReportsServices.Entities.Logistic;
using ITNS.ERP.Services.ReportsServices.Entities.Purchases.PurchaseOrders;
using ITNS.ERP.Services.ReportsServices.Entities.Sales;
using ITNS.ERP.Services.ReportsServices.Entities.Warehouse;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices
{
    public interface IReportService
    {
        List<CustomerVM> GetCustomers(int CompanyId);
        List<Entities.Invoices.InvoiceVM> GetHistoricInvoices(int CompanyId, DateTime DateStart, DateTime DateEnd);
        List<_InvoiceReportVM> GetInvoiceiItemSpecificCostLot(int companyId, DateTime DateStart, DateTime DateEnd);
        List<CxcToReturnVM> GetCxC(int CompanyId);
        List<LogisticReportVM> GetLogist(int CompanyId, DateTime DateStart, DateTime DateEnd);
        List<SaleItemDetailedVM> GetOrderItem(int CompanyId, DateTime DateStart, DateTime DateEnd);
        List<SaleVM> GetSales(int CompanyId, DateTime DateStart, DateTime DateEnd);
        List<WarehouseLotVM> GetInventoryDetail(int CompanyId);
        List<ArticleVM> GetItems(int CompanyId);
        List<HistoricWarehouseVM> GetInventoryByDate(int CompanyId, DateTime DateStart, DateTime DateEnd);
        List<ReportQPPOVM> GetPurchaseOrderItems(int companyId);
        List<LedgerReportVM> GetResumeLedgerVentas(int CompanyId, DateTime DateStart, DateTime DateEnd);
        LedgerGastos GetLedgerAndOtherExpenses(int CompanyId, DateTime DateStart, DateTime DateEnd);
        List<PurchaseOrderItemVM> GetOCByProducto(int CompanyId, DateTime DateStart, DateTime DateEnd);
        List<KPI_SaleDetail> GetSaleReport(int CompanyId, DateTime DateStart, DateTime DateEnd);

        List<SaleItemRuteo> GetRuteoReport(int CompanyId, DateTime DateStart, DateTime DateEnd);

        List<HistoryVM> GetHistoricMovements(int CompanyId, DateTime DateStart, DateTime DateEnd);
        List<ImportVM> GetImport(int CompnayId);
        List<FreightVM> GetFreight();

    }
  public  class ReportService : IReportService
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<Model.CFDI_InvoiceItem> _InvoiceItemRepository;
        private readonly IEntityBaseRepository<Model.CFDI_InvoiceItemTaxes> _InvoiceItemTaxesRepository;
        private readonly IEntityBaseRepository<Model.Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Model.Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Model.Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<Model.Logistic> _LogisticRepository;
        private readonly IEntityBaseRepository<Model.PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<Model.Sale> _SaleRepository;
        private readonly IEntityBaseRepository<Model.Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Model.Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Model.WarehouseItem_Historical> _WarehouseItem_HistoricalRepository;
        private readonly IEntityBaseRepository<Model.PurchaseOrderItem> _PurchaseOrderItemRepository;
        private readonly IEntityBaseRepository<Model.UnitOfMeasureConversion> _UnitOfMeasureConversionRepository;
        private readonly IEntityBaseRepository<Model.SaleItem> _SaleItemRepository;
        private readonly IEntityBaseRepository<Model.Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _CFDI_InvoiceRepository;
        private readonly IEntityBaseRepository<Import> _ImportRepository;
        private readonly IEntityBaseRepository<Freight> _FreightRepository;
        private readonly IEntityBaseRepository<ConfigurationLedgerLMX> _ConfigurationLedgerLMXRepository;
        protected readonly IUnitOfWork _unitOfWork;
        #endregion
        #region Constructor
        public ReportService(
            IEntityBaseRepository<Model.CFDI_Invoice> InvoiceRepository
            , IEntityBaseRepository<Model.CFDI_InvoiceItem> InvoiceItemRepository
            , IEntityBaseRepository<Model.CFDI_InvoiceItemTaxes> InvoiceItemTaxesRepository
            , IEntityBaseRepository<Model.Parameter> ParameterRepository
            , IEntityBaseRepository<Model.Currency> CurrencyRepository
            , IEntityBaseRepository<Model.Customer> CustomerRepository
            , IEntityBaseRepository<Model.Logistic> LogisticRepository
            , IEntityBaseRepository<Model.PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<Model.Sale> SaleRepository
            , IEntityBaseRepository<Model.Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Model.Article> ArticleRepository
            , IEntityBaseRepository<Model.WarehouseItem_Historical> WarehouseItem_HistoricalRepository
            , IEntityBaseRepository<Model.PurchaseOrderItem> PurchaseOrderItemRepository
            , IEntityBaseRepository<Model.UnitOfMeasureConversion> UnitOfMeasureConversionRepository
            , IEntityBaseRepository<Model.SaleItem> SaleItemRepository
            , IEntityBaseRepository<Model.Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<Model.CFDI_InvoiceItem> CFDI_InvoiceRepository
            , IEntityBaseRepository<Import> ImportRepository
            , IEntityBaseRepository<Freight> FreightRepository
            , IEntityBaseRepository<ConfigurationLedgerLMX> ConfigurationLedgerLMXRepository
            , IUnitOfWork unitOfWork
            )
        {
            _unitOfWork = unitOfWork;
            _InvoiceRepository = InvoiceRepository;
            _InvoiceItemRepository = InvoiceItemRepository;
            _InvoiceItemTaxesRepository = InvoiceItemTaxesRepository;
            _ParameterRepository = ParameterRepository;
            _CurrencyRepository = CurrencyRepository;
            _CustomerRepository = CustomerRepository;
            _LogisticRepository = LogisticRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _SaleRepository = SaleRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _ArticleRepository = ArticleRepository;
            _WarehouseItem_HistoricalRepository = WarehouseItem_HistoricalRepository;
            _PurchaseOrderItemRepository = PurchaseOrderItemRepository;
            _UnitOfMeasureConversionRepository = UnitOfMeasureConversionRepository;
            _SaleItemRepository = SaleItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _CFDI_InvoiceRepository = CFDI_InvoiceRepository;
            _ImportRepository = ImportRepository;
            _FreightRepository = FreightRepository;
            _ConfigurationLedgerLMXRepository = ConfigurationLedgerLMXRepository;

        }

        #endregion
        public List<CustomerVM> GetCustomers(int CompanyId)
        {
         return   _CustomerRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId)
                               .AsNoTracking()
                               .ToList()
                               .Select(c=>new CustomerVM(c))
                               .ToList();
        }

        public List<InvoiceVM> GetHistoricInvoices(int CompanyId, DateTime DateStart, DateTime DateEnd)
        {


            string serverLanguage = CultureInfo.CurrentCulture.Name;
            if (serverLanguage == "en-US")
            {
                serverLanguage = "es-ES";
            }



            var lstData = new List< InvoiceVM>();
           Model.Currency USD_exchange = _CurrencyRepository.FindBy(a => a.Id == 2)
                                                            .FirstOrDefault(); 
            

            var data= _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                  a.Created_Date >= DateStart &&
                                                  a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                  a.Cat_SAT_TypeDocumentId_FK == 1 &&
                                                  a.Cat_SAT_TypeRelationId_FK == 6 &&
                                                  a.Cat_TypeInvoiceId_FK == 1 &&
                                                  ((a.Folio >= 1000 && (a.FromPortalC == false || a.FromPortalC == null)) || a.FromPortalC == true)
                                                )
                                            .Include(a => a.InvoiceRelationAP.Select(s => s.Invoice_NC))
                                            .OrderByDescending(a => a.Folio)
                                            .AsNoTracking()
                                            .ToList();

            
            foreach (var item in data)
                lstData.Add(new InvoiceVM(item, serverLanguage));

            return lstData;
        }

        public List<_InvoiceReportVM> GetInvoiceiItemSpecificCostLot(int CompanyId, DateTime DateStart, DateTime DateEnd)
        {
            //DateTime DateStart = new DateTime(2020, 08, 01);
            ////DateTime DateStart = new DateTime(2024, 10, 01);

            //DateTime DateEnd = DateTime.Now;
            List<_InvoiceReportVM> _InvoiceReportVM = new List<_InvoiceReportVM>();

            try
            {
                var DataInvoices = _InvoiceItemRepository.FindBy(a => a.Invoice.Cat_CompanyId_FK == CompanyId &&
                                                          a.Invoice.Created_Date >= DateStart &&
                                                          a.Invoice.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                          a.Invoice.Cat_SAT_TypeDocumentId_FK == 1 &&//Factura de ingreso
                                                          a.Invoice.Cat_TypeInvoiceId_FK != 4 &&
                                                          a.Invoice.Cat_TypeInvoiceId_FK != 8 &&
                                                          (a.Invoice.InvoiceStatusId_FK != 9 && a.Invoice.InvoiceStatusId_FK != 10) &&
                                                          (a.Invoice.Folio >= a.Invoice.Company.CompanyStartFolio.Invoice)
                                                          //&& a.InvoiceId_FK== 33176 //prueba quitar
                                                         )
                                             .Include(a => a.Invoice.InvoiceRelationNC)
                                             .OrderByDescending(a => a.Invoice.Folio)
                                             //.AsNoTracking()
                                             .ToList();


                Model.Currency USD_exchange = _CurrencyRepository.FindBy(a => a.Id == 2)
                                                             .FirstOrDefault();
                List<InvoiceReportVM> Result = new List<InvoiceReportVM>();

                foreach (var CfdiItem in DataInvoices.AsParallel())
                {
                    Result.Add(new InvoiceReportVM(CfdiItem, USD_exchange));
                }

                var DataInvoicesNC = _InvoiceItemRepository.FindBy(
                                                                          a => a.Created_Date >= DateStart
                                                                          && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                                          && a.Invoice.Cat_CompanyId_FK == CompanyId
                                                                          && (a.Invoice.Cat_TypeInvoiceId_FK == 2 || a.Invoice.Cat_TypeInvoiceId_FK == 3)
                                                                          && (a.Invoice.InvoiceStatusId_FK != 9 && a.Invoice.InvoiceStatusId_FK != 10)
                                                                          && (a.Invoice.Folio >= a.Invoice.Company.CompanyStartFolio.Invoice)
                                                                          ).Include(a => a.Invoice.InvoiceRelationNC)
                                                                            .OrderByDescending(a => a.Invoice.Folio).ToList();

                foreach (var CfdiItem in DataInvoicesNC.AsParallel())
                {
                    Result.Add(new InvoiceReportVM(CfdiItem, USD_exchange));
                }


                foreach (var Invoice in Result.AsParallel())
                {
                  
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

                            var _CostoEspecifico_KG_MXN_Total =
                                ((decimal.Round(item.SpecificCost, 4) *
                                (item.Quantity < 0 ? item.Quantity * -1 : item.Quantity))
                                + (item.OtherCost * -1))??0;

                            _InvoiceReportVM.Add(new _InvoiceReportVM()
                            {
                                Factura = Invoice.Invoice,
                                Fecha = Invoice.DateInvoice,
                                Pedido = Invoice.Order,
                                OrdenCompra = (item.Id_PO > 0 ? item.FolioPO + " " + _PO_Folio : _PO_Folio),
                                Proveedor = item.ProviderPO,
                                FacturaProveedor = FacturasP,
                                TotalMXN = (item.CostTotal < 0 ? item.CostTotal * -1 : item.CostTotal),
                                FechaRequerido = Invoice.SaleItemRequiredDate == null ? null : Invoice.SaleItemRequiredDate,
                                Vendedor = Invoice.Seller == null ? "" : Invoice.Seller,
                                Cliente = Invoice.Customer,
                                ConsignadoA = item.ShipTo,
                                Codigo = Invoice.Code,
                                Articulo = Invoice.CodeProd,
                                Nombre = Invoice.Article,
                                Marca = Invoice.Brand,
                                MarcaCodigo = Invoice.BrandCode,
                                Grupo = Invoice.Group,
                                GrupoCodigo = Invoice.GroupCode,
                                Subgrupo = Invoice.SubGroup,
                                SubgrupoCodigo = Invoice.SubGroupCode,
                                Clase = Invoice.Class,
                                ClaseCodigo = Invoice.ClassCode,
                                Comprador = Invoice.Buyer,
                                Almacen = Invoice.WarehouseSale,
                                Lote = item.Lot,
                                Cantidad = item.Amount,
                                Moneda = Invoice.Currency,
                                TipoDeCambio = decimal.Round(item.ExchangeRate, 4),
                                PrecioUnitario = item.PU,
                                Subtotal = item.Subtotal,
                                Iva = item.IVA,
                                Total = item.Total,
                                Subtotal_USD = item.Subtotal_USD,
                                SUbtotal_MXN = item.Subtotal_MX,
                                IVA_MXN = item.IVA_MX,
                                PrecioUnitario_MXN = item.PU_MXN,
                                CostoEspecifico = decimal.Round(item.SpecificCost, 4),
                                GastosAdicionales_KG_MXN = item.OtherCost,
                                CostoTotal_KG_MXN = item.SpecificCost + gatosAdicionesXKG,
                                CostoUnitarioPromedio = item.UnitCost,
                                CostoEspecifico_KG_MXN_Total = _CostoEspecifico_KG_MXN_Total,
                                // (decimal.Round(item.SpecificCost, 4) * _quantity) ?? 0,
                                GastosAdicionales_KG_MXN_Total = ((gatosAdicionesXKG) * _quantity) ?? 0,//Additional costos/KG MXN Total
                                CostoTotal = ((item.SpecificCost + gatosAdicionesXKG) * _quantity) ?? 0,//Costo Total

                                Utilidad = item.PU_MXN - (item.SpecificCost + gatosAdicionesXKG),
                                PorcentajeUtilidad = ((item.PU_MXN - (item.SpecificCost + gatosAdicionesXKG)) / item.PU_MXN),
                                UtilidadTotal = (decimal.Round(((item.PU_MXN - (item.SpecificCost + gatosAdicionesXKG)) / item.PU_MXN) * item.Subtotal_MX, 4)),
                                Comentarios = item.Comments,
                                FechaPagoPO = item.DatePaid_PO == null ? null : (item.DatePaid_PO),
                                FechaCobroOV = item.FechaCobroFactura == null ? null : item.FechaCobroFactura,
                                DiasTranscurridosPagoPO_CobroOV = (difFechas == null ? 0 : (int)difFechas.Value.TotalDays),
                                FacturasRelacionadas = item.Lst_NC_InvociceAP,
                                FechaVencimiento = item.LimitPaymentDate == null ? null : item.LimitPaymentDate
                            }) ;

                        }

                        catch (Exception e)
                        {


                        }
                    }

                }

            }
            catch (Exception e)
            {

                
            }

            return _InvoiceReportVM;

        }

        public List<CxcToReturnVM> GetCxC(int CompanyId)
        {

            List<Model. CFDI_Invoice> DataInvoices = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId
                                                                 && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5 || a.Cat_TypeInvoiceId_FK == 8)
                                                                 && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6)
                                                                 ).OrderByDescending(a => a.Created_Date)
                                                                 .AsNoTracking().ToList();

            List<CXCOperationsVM> lst_cxc = new List<CXCOperationsVM>();
            foreach (var item in DataInvoices)
                lst_cxc.Add(new CXCOperationsVM(item));

            List<Model.CFDI_Invoice> DataNC = _InvoiceRepository.FindBy(a =>

                                                                        a.Cat_CompanyId_FK == CompanyId
                                                                    && (a.Cat_TypeInvoiceId_FK == 2 || a.Cat_TypeInvoiceId_FK == 3)
                                                                    && (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)
                                                                    && a.InvoiceRelationNC.Any(s => s.InvoiceId_AP == null)
                                                                   )
                                                                   .OrderByDescending(a => a.Created_Date)
                                                                   .AsNoTracking()
                                                                   .ToList();

            List<CXCOperationsVM> lst_cxc_NC = new List<CXCOperationsVM>();

            DataNC.ForEach(NC =>
            {
                CXCOperationsVM c = new CXCOperationsVM(NC);
                c.Amount *= -1;
                c.AmountER *= -1;
                lst_cxc_NC.Add(c);
            });


            List<CxcToReturnVM> lstcxc = new List<CxcToReturnVM>();
            foreach (var customer in lst_cxc.Select(a => a.Customer).Distinct())
            {
                foreach (var item in lst_cxc.Where(a => a.Customer == customer))
                {
                    decimal credit = item.Amount * item.ExchangeRate;

                    lstcxc.Add(new CxcToReturnVM()
                    {
                        CustomerCode = item.CustomerCode,
                        Customer = customer,
                        FolioInvoice = item.FolioInvoice,
                        Seller = item.Seller,
                        Observation = item.Observation,
                        ShipTo = item.ShipTo,
                        Sale = item.SaleFolio,
                        PaymentDays = item.PaymentDays,
                        BillingDate = item.PaymentDate.ToString(),
                        CollectionDate = item.LimitPaymentDate.ToString(),
                        CollectionDays = item.PaymentDaysActual,
                        Total = item.Amount,
                        Currency = item.Currency,
                        ExchangeRate = item.ExchangeRate,
                        ValueMXN = (item.Amount * item.ExchangeRate),
                        PaymentsOnTime = item.PaymentDaysActual >= 0 ? credit : 0,
                        Days30 = item.PaymentDaysActual < 0 && item.PaymentDaysActual >= -30 ? credit : 0,
                        Days60 = item.PaymentDaysActual < -30 && item.PaymentDaysActual >= -60 ? credit : 0,
                        Days90 = item.PaymentDaysActual < -60 ? credit : 0,
                        PastDuePortfolio = (item.CreditLimit > 1 ? lst_cxc.Where(a => a.Customer == customer).Sum(b => b.Amount) / item.CreditLimit : 0) ?? 0,
                        CreditUsed = item.CreditUsed ?? 0


                    });
                   

                }

                foreach (var item in lst_cxc_NC.Where(a => a.Customer == customer))
                {
                    decimal credit = item.Amount * item.ExchangeRate;

                    lstcxc.Add(new CxcToReturnVM()
                    {
                        CustomerCode=item.CustomerCode,
                        Customer = customer,
                        FolioInvoice = item.FolioInvoice,
                        Seller ="",
                        Observation = item.Observation,
                        ShipTo ="",
                        Sale = "",
                        PaymentDays = null,
                        BillingDate = item.PaymentDate.ToString(),
                        CollectionDate = "",
                        CollectionDays = null,
                        Total = item.Total,
                        Currency = item.Currency,
                        ExchangeRate = item.ExchangeRate,
                        ValueMXN =item.AmountER,
                        PaymentsOnTime = item.AmountER,
                        Days30 = null,
                        Days60 = null,
                        Days90 = null,
                        PastDuePortfolio =null,
                        CreditUsed = null


                    });

                   
                }

            }

            return lstcxc;
        }

        public List<LogisticReportVM> GetLogist(int CompanyId, DateTime DateStart, DateTime DateEnd)
        {
            List<LogisticReportVM> result = new List<LogisticReportVM>();



          

            _LogisticRepository.FindBy(w => w.ETA >= DateStart && w.ETA <= DateEnd &&
                                           (w.Sys_StatusId_FK == 2 || w.Sys_StatusId_FK == 4 || w.Sys_StatusId_FK == 5)
                                        ).ToList()
                                        .ForEach(a => result.Add(new LogisticReportVM(a)));


            _PurchaseOrderRepository.FindBy(a => a.RequiredDate >= DateStart &&
                                                 a.RequiredDate < DbFunctions.AddDays(DateEnd, 1) &&
                                                      a.Logistic.Count() == 0 &&
                                                      a.Sys_PurchaseStatusId_FK == 24)
                                                      .ToList()
                                                      .ForEach(po => result.Add(new LogisticReportVM(po)));

            return result;
        }
        public List<SaleItemDetailedVM> GetOrderItem(int CompanyId, DateTime DateStart, DateTime DateEnd)
        {
            //= new DateTime(2025, 02, 18);
            //DateTime DateEnd = DateTime.Now;

            var Sales = _SaleRepository.FindBy(w => w.Created_Date >= DateStart &&
                                                  w.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                  w.Cat_CompanyId_FK == CompanyId)
                                        .ToList();

            if (Sales == null || !Sales.Any())
                return new List<SaleItemDetailedVM>();

            var Currency = _CurrencyRepository.GetAll().ToList();

            List<SaleItemDetailedVM> saleItemVMList = new List<SaleItemDetailedVM>();

            foreach (var sale in Sales)
            {
                try
                {
                    SaleVM saleVM = new SaleVM(sale, Currency);
                    string StatusSale = "";
                    if (saleVM.SaleItemVM == null)
                        continue;
                    StatusSale= GetSaleStatus(saleVM);
                    foreach (var SaleItem in saleVM.SaleItemVM)
                    {
                        saleItemVMList.Add(new SaleItemDetailedVM
                        {
                            StatusSale = StatusSale,
                            FolioNomenclatura = saleVM.FolioNomenclatura,
                            PursherOrderFolio = saleVM.PursherOrderFolio,
                            WarehouseName = saleVM.WarehouseName,
                            PurchaseOrder = saleVM.PurchaseOrder,
                            Comments = SaleItem.Comments,
                            Custummer = SaleItem.Custummer,
                            Seller = SaleItem.Seller,
                            DateOrder = saleVM.DateOrder,
                            RequiredDate = SaleItem.RequiredDate,
                            Code = SaleItem.Code,
                            ArticleName = SaleItem.ArticleName,
                            Type = SaleItem.ArticleVM.Type,
                            Class = SaleItem.ArticleVM.Class,
                            Group = SaleItem.ArticleVM.Group,
                            Subgroup = SaleItem.ArticleVM.Subgroup,
                            Brand = SaleItem.ArticleVM.Brand,
                            UnitOfMeasure = SaleItem.UnitOfMeasure,
                            Amount = SaleItem.Amount,
                            QuantityPickingList = SaleItem.QuantityPickingList,
                            PendingAmount = SaleItem.Amount - SaleItem.QuantityPickingList,
                            Currency = SaleItem.Currency,
                            UnitPrice = SaleItem.UnitPrice,
                            SubTotal = SaleItem.SubTotal,
                            SubTotal_MXN = SaleItem.SubTotal * sale.ExchangeRate,
                            ShipToName = saleVM.CustomerShipToVM.Name,
                            ShipToStreet = saleVM.CustomerShipToVM.Street,
                            ShipToReferenceStreet = saleVM.CustomerShipToVM.ReferenceStreet,
                            ShipToAddress = string.Format("{0}/{1}", saleVM.CustomerShipToVM.OutdoorNumber, saleVM.CustomerShipToVM.InteriorNumber),
                            ShipToColony = saleVM.CustomerShipToVM.Colony,
                            ShipToPostalCode = saleVM.CustomerShipToVM.PostalCode,
                            ShipToCity = saleVM.CustomerShipToVM.City,
                            ShipToState = saleVM.CustomerShipToVM.State,
                            ShipToCountry = saleVM.CustomerShipToVM.Country,
                            ShipToPhones = saleVM.CustomerShipToVM.Phones,

                            InvoiceToName = saleVM.Sale_InvoiceToVM.LegalName,
                            InvoiceToRFC = saleVM.Sale_InvoiceToVM.RFC,
                            InvoiceToTaxRegimen = saleVM.Sale_InvoiceToVM.Sat_TaxRegimen,
                            InvoiceToWayToPay = saleVM.Sale_InvoiceToVM.SAT_WayToPay,
                            InvoiceToPaymentMethod = saleVM.Sale_InvoiceToVM.PaymentMethod,
                            InvoiceToUseCfdi = saleVM.Sale_InvoiceToVM.UseCfdi,
                            InvoiceToStreet = saleVM.Sale_InvoiceToVM.Street,
                            InvoiceToAddress = string.Format("{0}/{1}", saleVM.Sale_InvoiceToVM.OutdoorNumber, saleVM.Sale_InvoiceToVM.InteriorNumber),
                            InvoiceToColony = saleVM.Sale_InvoiceToVM.Colony,
                            InvoiceToPostalCode = saleVM.Sale_InvoiceToVM.PostalCode,
                            InvoiceToCity = saleVM.Sale_InvoiceToVM.City,
                            InvoiceToState = saleVM.Sale_InvoiceToVM.State,
                            InvoiceToCountry = saleVM.Sale_InvoiceToVM.Country,
                            InvoiceToPhone = saleVM.Sale_InvoiceToVM.Phone

                        }) ;
                    }
                }
                catch (Exception ex)
                {
                    // Manejo de errores: Puedes registrar el error si lo deseas.
                    Console.WriteLine($"Error procesando la venta: {ex.Message}");
                }
            }

            return saleItemVMList;
        }

        public List<SaleVM> GetSales(int CompanyId, DateTime DateStart, DateTime DateEnd)
        {

            var lstData = new List<SaleVM>();


            var data = _SaleRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                   a.Created_Date >= DateStart &&
                                                   a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                             )
                                            .OrderByDescending(a => a.Folio)
                                            .ToList();

            var Currency = _CurrencyRepository.GetAll().ToList();
            foreach (var item in data)
                lstData.Add(new SaleVM(item, Currency));

            return lstData;
        }

        public List<WarehouseLotVM> GetInventoryDetail(int CompanyId)
        {
            List<WarehouseLotVM> Result = new List<WarehouseLotVM>();

            var InventoryData= _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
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

            return Result;

        }

        public List<KPI_SaleDetail> GetSaleReport(int CompanyId, DateTime DateStart, DateTime DateEnd)
        {
            List<KPI_SaleDetail> lst = new List<KPI_SaleDetail>();
            var USD_exchange = _CurrencyRepository.FindBy(a => a.Id == 2).FirstOrDefault();
            var InvoicesData = _InvoiceRepository.FindBy(a =>a.Created_Date >= DateStart &&
                                                             a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                             a.Cat_CompanyId_FK == CompanyId &&
                                                             a.Cat_SAT_TypeDocumentId_FK == 1 &&
                                                 a.Cat_TypeInvoiceId_FK != 4 &&
                                                 (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)).OrderByDescending(a => a.Folio).ToList();

           

            foreach (var item in InvoicesData)
                lst.Add(Load_KPI_SaleDetail(item, USD_exchange, DateEnd));

            return lst;


        }

        public List<SaleItemRuteo> GetRuteoReport(int CompanyId, DateTime DateStart, DateTime DateEnd)
        {
            List<SaleItemRuteo> lst = new List<SaleItemRuteo>();
            var USD_exchange = _CurrencyRepository.FindBy(a => a.Id == 2).FirstOrDefault();
           

            try
            {
                var InvoicesData = _SaleItemRepository.FindBy(a => a.Sale.ProgramLoadDate >= DateStart &&
                                                                        a.Sale.ProgramLoadDate < DbFunctions.AddDays(DateEnd, 1) &&
                                                                        a.Sale.Cat_CompanyId_FK == CompanyId &&
                                                                        a.Sale.SA_StatusId_FK != 7).Include(i => i.PickingListItem
                                                                       .Select(s => s.PickingListItemLot.Select(s2 => s2.Warehouse_LotItem.Warehouse_Lot)))
                                                                        .OrderByDescending(a => a.Sale.Folio);

                foreach (var item in InvoicesData)
                {
                    if (item.PickingListItem.Count != 0)
                    {
                        foreach (var item2 in item.PickingListItem)
                        {
                            foreach (var item3 in item2.PickingListItemLot)
                            {
                                lst.Add(new SaleItemRuteo
                                {
                                    ProgramLoadDate = item.Sale.ProgramLoadDate,
                                    VehicleIdentification = item.Sale.IdentificacionVehicular?.Name,
                                    Seller = item.Sale.User_Seller?.FullName,
                                    Company = item.Sale.Company?.Name,
                                    Warehouse = item.Sale.Warehouse?.Name,
                                    ArticleCode = item.Article.Code,
                                    ArticleName = item.Article.Name,
                                    PickingFolio = "PIC" + item2.PickingList.Folio,
                                    Lot = string.Format("{0}", item3.Warehouse_LotItem.Warehouse_Lot.Lot),
                                    SaleFolio = "OV" + item.Sale.Folio,
                                    CommitmentDate = item.Sale.CommitmentDate,
                                    Quantity = item3.Quantity,
                                    Group = item.Article.SubGroup.Group?.Name,
                                    CustomerName = item.Sale.Customer?.Name
                                });
                            }
                        }
                    }
                    else
                    {
                        lst.Add(new SaleItemRuteo
                        {
                            ProgramLoadDate = item.Sale.ProgramLoadDate,
                            VehicleIdentification = item.Sale.IdentificacionVehicular?.Name,
                            Seller = item.Sale.User_Seller?.FullName,
                            Company = item.Sale.Company?.Name,
                            Warehouse = item.Sale.Warehouse?.Name,
                            ArticleCode = item.Article.Code,
                            ArticleName = item.Article.Name,
                            PickingFolio = "OV" + item.Sale.Folio,
                            Lot = "",
                            SaleFolio = "OV" + item.Sale.Folio,
                            CommitmentDate = item.Sale.CommitmentDate,
                            Quantity = item.Quantity,
                            Group = item.Article.SubGroup.Group?.Name,
                            CustomerName = item.Sale.Customer?.Name
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }



            
            return lst;


        }


        public List<ImportVM> GetImport(int CompnayId)
        {
            var ImportData = _ImportRepository.FindBy(a => a.Group.Cat_CompanyId_FK == CompnayId)
                                                .Include(a => a.City)
                                                .Include(a => a.City.State)
                                                .Include(a => a.City.State.Country)
                                                .Include(a => a.Group)
                                                .AsNoTracking()
                                                .ToList()
                                                .Select(a => new ImportVM(a))
                                                .ToList();

            return ImportData;
        }

        public List<FreightVM> GetFreight()
        {
            var FreightData = _FreightRepository.GetAll()
                                                 .Include(a => a.Destination)
                                                 .Include(a => a.Destination.State)
                                                 .Include(a => a.Destination.State.Country)
                                                 .Include(a => a.Origen)
                                                 .Include(a => a.Origen.State)
                                                 .Include(a => a.Origen.State.Country)
                                                 .AsNoTracking()
                                                 .ToList()
                                                 .Select(a => new FreightVM(a))
                                                 .ToList();

            return FreightData;
        }

        #region private
        private string GetSaleStatus(SaleVM saleVM)
        {
            switch (saleVM.StatusId)
            {
                case 0: return saleVM.TypeSaleId == 4 ? Resource.Working : Resource.Created;
                case 1: return !saleVM.AutCreditLimit ? (saleVM.TypeSaleId == 1 || saleVM.TypeSaleId == 3 || saleVM.TypeSaleId == 4 ? Resource.Created : Resource.InternalAuthorization) : Resource.PendindAuthorizedLimit;
                case 2: return !saleVM.AutCreditLimit ? Resource.Authorized : string.Format("{0} {1}", Resource.Authorized, Resource.CreditLimit);
                case 3: return Resource.Rejected;
                case 4: return string.Format("{0} {1}", Resource.PickingList, Resource.Partial);
                case 5: return string.Format("{0} {1}", Resource.PickingList, Resource.End);
                case 6: return Resource.Closed;
                case 7: return Resource.Cancelled;
                case 2000: return Resource.Produced;
                case 2001: return Resource.Planned;
                default: return "";
            }
        }


        public List<ArticleVM> GetItems(int CompanyId)
        {
            return _ArticleRepository
                        .FindBy(a => a.Cat_CompanyId_FK == CompanyId)
                        .AsNoTracking()
                        .ToList()
                        .Select(c => new ArticleVM(c))
                        .ToList();
        }

        public List<HistoricWarehouseVM> GetInventoryByDate(int CompanyId, DateTime DateStart, DateTime DateEnd)
        {
            return _WarehouseItem_HistoricalRepository
                        .FindBy(a => a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId &&
                                     a.Created_Date >= DateStart &&
                                     a.Created_Date < DbFunctions.AddDays(DateEnd, 1))
                        .OrderBy(a => a.WarehouseItem.WHS_WarehouseId_FK)
                        .ThenBy(a => a.WarehouseItem.Cat_ArticleId_FK)
                        .ToList()
                        .Select(c => new HistoricWarehouseVM(c))
                        .ToList();


            
        }



        public List<ReportQPPOVM> GetPurchaseOrderItems(int companyId)
        {
            List<ReportQPPOVM> result = new List<ReportQPPOVM>();
            List<WarehouseLotVM> resultCMP = new List<WarehouseLotVM>();

            var whsItems = _Warehouse_LotItemRepository
                .FindBy(a => a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == companyId &&
                            ((a.CurrentQuantity > 0 && a.Warehouse_Reserved == null) ||
                             (a.CurrentQuantity > 0 && a.Warehouse_Reserved != null) ||
                             (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)))
                .ToList();

            foreach (var item in whsItems)
            {
                var i = new WarehouseLotVM(item);
                if (!resultCMP.Any(a => a.WarehouseItemId == i.WarehouseItemId && a.POId == i.POId))
                {
                    resultCMP.Add(i);
                }
            }

            var posIds = resultCMP.Select(s => s.POId).ToList();

            var pos = _PurchaseOrderItemRepository
                .FindBy(a => a.PurchaseOrder.Cat_CompanyId_FK == companyId &&
                            a.PurchaseOrder.ArticleService == true &&
                            a.PurchaseOrder.Sys_PurchaseStatusId_FK != 26 &&
                            a.PurchaseOrder.City != null &&
                            (a.PurchaseOrder.Received == null || a.PurchaseOrder.Received == false ||
                             posIds.Contains(a.PO_PurchaseOrderId_FK)))
                .OrderByDescending(a => a.PurchaseOrder.Folio)
                .ToList();

            foreach (var item in pos)
            {
                if (resultCMP.Any(a => a.POId == item.PO_PurchaseOrderId_FK && a.ArticleId == item.Cat_ArticleId_FK))
                {
                    foreach (var rcmp in resultCMP.Where(a => a.POId == item.PO_PurchaseOrderId_FK && a.ArticleId == item.Cat_ArticleId_FK))
                    {
                        result.Add(new ReportQPPOVM(item, rcmp));
                    }
                }
                else if (!resultCMP.Any(a => a.POId == item.PO_PurchaseOrderId_FK))
                {
                    result.Add(new ReportQPPOVM(item, resultCMP));
                }
            }

            return result.Where(w => w.Stock).ToList();
        }



        public List<LedgerReportVM> GetResumeLedgerVentas(int CompanyId, DateTime DateStart, DateTime DateEnd)
        {
            var ConfigLedger = GetConfigLedger(CompanyId);
            List<LedgerVM> Lst_Data = new List<LedgerVM>();
            List<LedgerReportVM> Lst_DataRtrun = new List<LedgerReportVM>();

            IEnumerable<PurchaseOrder> PO_Data = _PurchaseOrderRepository.FindBy(a => a.Created_Date >= DateStart
                       && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                       && a.Cat_CompanyId_FK == CompanyId
                       && a.Sys_PurchaseStatusId_FK == 24
                       //&& a.Id==3461
                       && a.PO_External).OrderBy(a => a.Folio);


            foreach (PurchaseOrder item in PO_Data.AsParallel())
            {
                int UM_id_Base = item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK;
                int UM_Id_Final = item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK;

                decimal UM = _UnitOfMeasureConversionRepository.FindBy(a => a.UM_Base_UnitOfMeasureId_FK == UM_id_Base && a.UM_Convert_UnitOfMeasureId_FK == UM_Id_Final).FirstOrDefault().Equivalent;
                //_UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK)

                Lst_Data.Add(new LedgerVM(item, UM, null, "", ConfigLedger));
            }


            foreach (var item in Lst_Data)
            {

                foreach (var PoItem in item.LegderItemVMs.OrderBy(a => a.ArticleId))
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



                    Lst_DataRtrun.Add(new LedgerReportVM()
                    {
                       StatustLedger_Txt= StatustLedger_Txt,
                        PrefixFolio= item.PrefixFolio,
                        CreateDate= item.CreateDate,
                        Provider= item.Provider,
                        Article= PoItem.Article,
                        Group= PoItem.Group,
                        Brand= PoItem.Brand,
                        BuyerInitials= PoItem.BuyerInitials,
                        ExchangeRatePO= item.ExchangeRatePO,
                        ExchangeRateInvoicePP= item.ExchangeRateInvoicePP,
                        UnitCostMNXKG=PoItem.UnitCostMNXKG,
                        OtherCost=OtherCost,
                        OtherCostUnitCostMNXKG =OtherCost + PoItem.UnitCostMNXKG,
                        AmountWarehouse=PoItem.AmountWarehouse,
                        QuantitySold=QuantitySold,
                        ProfitPertsentage=PoItem.ProfitPertsentage,
                        ProfitKG= PoItem.ProfitKG,
                        EstimatedProfit= PoItem.EstimatedProfit,
                        CommentsReject= item.CommentsReject,
                        DateClosePO= item.DateClosePO,
                        _cfdisAdvanced= _cfdisAdvanced


                    });
                    #endregion







                }
            }

            return Lst_DataRtrun;
        }


        /// <summary>
        /// REGRESA LEDGER Y GASTOS
        /// </summary>
        /// <param name="CompanyId"></param>
        /// <param name="DateStart"></param>
        /// <param name="DateEnd"></param>
        /// <returns></returns>
        public LedgerGastos GetLedgerAndOtherExpenses(int CompanyId, DateTime DateStart, DateTime DateEnd)
        {
            List<LedgerVM> Lst_Data = new List<LedgerVM>();
            List<LedgerReportVM> Lst_DataRtrun = new List<LedgerReportVM>();
            var ConfigLedger = GetConfigLedger(CompanyId);


            var ledgerGastos = new LedgerGastos
            {
                DT_Ledger = new List<DT_Ledger>(),
                DT_OnlyOtherExpenses = new List<DT_OnlyOtherExpenses>(),
                DT_LedgerResume = new List<LedgerReportVM>()
            };

            IEnumerable<PurchaseOrder> PO_Data = _PurchaseOrderRepository.FindBy(a => a.Created_Date >= DateStart
                       && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                       && a.Cat_CompanyId_FK == CompanyId
                       && a.Sys_PurchaseStatusId_FK == 24
                      // && a.Id==9963  //esto es para pruebas 
                       && a.PO_External).OrderBy(a => a.Folio);

            string LabelProviderInvoice = string.Format("{0} {1} ", Resource.Invoice, Resource.Provider);
            foreach (PurchaseOrder item in PO_Data.AsParallel())
            {
                int UM_id_Base = item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK;
                int UM_Id_Final = item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK;

                decimal UM = _UnitOfMeasureConversionRepository.FindBy(a => a.UM_Base_UnitOfMeasureId_FK == UM_id_Base && a.UM_Convert_UnitOfMeasureId_FK == UM_Id_Final).FirstOrDefault().Equivalent;
                //_UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK)

                Lst_Data.Add(new LedgerVM(item, UM, null, "", ConfigLedger));
            }

            int totalCfdis = 0, totalCfdisP = 0, totalCfdisAdvance = 0, totalPO = 0;
            int countPoItemItems = 0, countledgeritems=0; // Contador de PoItem.Items
            foreach (var item in Lst_Data)
            {

                foreach (var PoItem in item.LegderItemVMs.OrderBy(a => a.ArticleId))
                {
                    countledgeritems += item.LegderItemVMs.Count();
                    if (PoItem == null)
                        continue;

                    if (PoItem.Items == null)
                        continue;
                    //Facturas(documentos cfdi)
                    List<int> CFDI_key = new List<int>() { 2, 3, 4, 6, 7, 8 };

                    var Cfdis = PoItem.Items.Where(a => CFDI_key.Contains(a.TypeOperationOP)).ToList();

                   

                    //Facturas proveedor
                    var CfdisP = PoItem.Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 9).ToList();


                    //Facturas de anticipo
                    var CfdisAdvance = PoItem.Items.Where(a => a.TypeOperationOP == 13).ToList();

                    totalCfdis += Cfdis.Count;
                    totalCfdisP += CfdisP.Count * 2; // porque van a DT_Ledger y a DT_OnlyOtherExpenses
                    totalCfdisAdvance += CfdisAdvance.Count;
                    totalPO += 1;
                    countPoItemItems += PoItem.Items.Count();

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



                    ledgerGastos.DT_LedgerResume.Add(new LedgerReportVM()
                    {
                        StatustLedger_Txt = StatustLedger_Txt,
                        PrefixFolio = item.PrefixFolio,
                        CreateDate = item.CreateDate,
                        Provider = item.Provider,
                        Article = PoItem.Article,
                        Group = PoItem.Group,
                        Brand = PoItem.Brand,
                        BuyerInitials = PoItem.BuyerInitials,
                        ExchangeRatePO = item.ExchangeRatePO,
                        ExchangeRateInvoicePP = item.ExchangeRateInvoicePP,
                        UnitCostMNXKG = PoItem.UnitCostMNXKG,
                        OtherCost = OtherCost,
                        OtherCostUnitCostMNXKG = OtherCost + PoItem.UnitCostMNXKG,
                        AmountWarehouse = PoItem.AmountWarehouse,
                        QuantitySold = QuantitySold,
                        ProfitPertsentage = PoItem.ProfitPertsentage * 100,
                        ProfitKG = PoItem.ProfitKG,
                        EstimatedProfit = PoItem.EstimatedProfit,
                        CommentsReject = item.CommentsReject,
                        DateClosePO = item.DateClosePO,
                        _cfdisAdvanced = _cfdisAdvanced,
                        TotalMNXSumCfdis= Cfdis.Sum(a => a.TotalMNX),
                        TotalMNXPO= PoItem.TotalMXN,
                        TotalMNXSumCfdisP = CfdisP.Sum(a => a.TotalMNX),
                        Total_MarineInsurance = PoItem.Total_MarineInsurance,
                        FinancingCost = PoItem.FinancingCost,
                        ValuePOExchangeCoverage = PoItem.ValuePOExchangeCoverage,
                        Total_CreditInsure = PoItem.Total_CreditInsure,
                        DistributionCost=PoItem.DistributionCost,
                        Profit = PoItem.Profit,


                    });;


                    #endregion

                    foreach (var cfdi in Cfdis)
                    {
                        string TypeInvoice = "";

                        if (cfdi.TypeOperation.Contains(LabelProviderInvoice))
                            TypeInvoice = cfdi.TypeOperation.Replace(LabelProviderInvoice, "");



                        ledgerGastos.DT_Ledger.Add(new DT_Ledger
                        {
                            PrefixFolio = item.PrefixFolio,
                            Article = PoItem.Article,
                            PurchaseOrder = string.IsNullOrEmpty(TypeInvoice) ? cfdi.TypeOperation : LabelProviderInvoice,
                            FolioOperation = cfdi.FolioOperation,
                            TypeInvoice = string.IsNullOrEmpty(TypeInvoice) ? "" : TypeInvoice, // Ajusta el tipo de dato si es necesario
                            Provider = cfdi.CustomerProvider,
                            DeliveryDate = cfdi.DeliveryDate,
                            Currency = cfdi.Currency,
                            UnitValue = cfdi.UnitValue,
                            Subtotal = cfdi.SubTotal,
                            TotalIVA = cfdi.TotalIVA,
                            Total = cfdi.Total,
                            ExchangeRate = cfdi.ExchangeRate,
                            SubtotalMXN = cfdi.SubTotal_MXN,
                            TotalIVA_MXN = cfdi.TotalIVA_MXN,
                            TotalMXN = cfdi.TotalMNX
                        });
                    }

                    ledgerGastos.DT_Ledger.Add(new DT_Ledger
                    {
                        PrefixFolio = item.PrefixFolio,
                        Article = PoItem.Article,
                        PurchaseOrder = Resource.PurchaseOrder,
                        FolioOperation = item.Folio.ToString(),
                        TypeInvoice = "",
                        Provider = item.Provider,
                        DeliveryDate = item.DeliveryDate,
                        Currency = item.Currency,
                        UnitValue = PoItem.UnitValue,
                        Subtotal = PoItem.Subtotal,
                        TotalIVA = PoItem.TotalIVA,
                        Total = PoItem.Total,
                        ExchangeRate = item.ExchangeRate,
                        SubtotalMXN = PoItem.SubtotalMXN,
                        TotalIVA_MXN = PoItem.TotalIVA_MXN,
                        TotalMXN = PoItem.TotalMXN
                });

                    foreach (var cfdi in CfdisAdvance)
                    {
                        string TypeInvoice = "";

                        if (cfdi.TypeOperation.Contains(LabelProviderInvoice))
                            TypeInvoice = cfdi.TypeOperation.Replace(LabelProviderInvoice, "");



                        ledgerGastos.DT_Ledger.Add(new DT_Ledger
                        {
                            PrefixFolio = item.PrefixFolio,
                            Article = PoItem.Article,
                            PurchaseOrder = string.IsNullOrEmpty(TypeInvoice) ? cfdi.TypeOperation : LabelProviderInvoice,
                            FolioOperation = cfdi.FolioOperation,
                            TypeInvoice = TypeInvoice,
                            Provider = cfdi.CustomerProvider,
                            DeliveryDate = cfdi.DeliveryDate,
                            Currency = cfdi.Currency,
                            UnitValue = cfdi.UnitValue,
                            Subtotal = cfdi.SubTotal,
                            TotalIVA = cfdi.TotalIVA,
                            Total = cfdi.Total,
                            ExchangeRate = cfdi.ExchangeRate,
                            SubtotalMXN = cfdi.SubTotal_MXN,
                            TotalIVA_MXN = cfdi.TotalIVA_MXN,
                            TotalMXN = cfdi.TotalMNX
                        });


                   


                    }

                    foreach (var cfdi in CfdisP)
                    {
                        string TypeInvoice = "";

                        if (cfdi.TypeOperation.Contains(LabelProviderInvoice))
                            TypeInvoice = cfdi.TypeOperation.Replace(LabelProviderInvoice, "");



                        ledgerGastos.DT_Ledger.Add(new DT_Ledger
                        {
                            PrefixFolio = item.PrefixFolio,
                            Article = PoItem.Article,
                            PurchaseOrder = string.IsNullOrEmpty(TypeInvoice) ? cfdi.TypeOperation : LabelProviderInvoice,
                            FolioOperation = cfdi.FolioOperation,
                            TypeInvoice = TypeInvoice, 
                            Provider = cfdi.CustomerProvider,
                            DeliveryDate = cfdi.DeliveryDate,
                            Currency = cfdi.Currency,
                            UnitValue = cfdi.UnitValue,
                            Subtotal = cfdi.SubTotal,
                            TotalIVA = cfdi.TotalIVA,
                            Total = cfdi.Total,
                            ExchangeRate = cfdi.ExchangeRate,
                            SubtotalMXN = cfdi.SubTotal_MXN,
                            TotalIVA_MXN = cfdi.TotalIVA_MXN,
                            TotalMXN = cfdi.TotalMNX
                        });



                    }

                    foreach (var cfdi in CfdisP)
                    {
                        string TypeInvoice = "";

                        if (cfdi.TypeOperation.Contains(LabelProviderInvoice))
                            TypeInvoice = cfdi.TypeOperation.Replace(LabelProviderInvoice, "");



                        ledgerGastos.DT_OnlyOtherExpenses.Add(new DT_OnlyOtherExpenses
                        {
                            PrefixFolio = item.PrefixFolio,
                            Article = PoItem.Article,
                            PurchaseOrder = string.IsNullOrEmpty(TypeInvoice) ? cfdi.TypeOperation : LabelProviderInvoice,
                            FolioOperation = cfdi.FolioOperation,
                            TypeInvoice = TypeInvoice, 
                            Provider = cfdi.CustomerProvider,
                            DeliveryDate = cfdi.DeliveryDate,
                            Currency = cfdi.Currency,
                            UnitValue = cfdi.UnitValue,
                            Subtotal = cfdi.SubTotal,
                            TotalIVA = cfdi.TotalIVA,
                            Total = cfdi.Total,
                            ExchangeRate = cfdi.ExchangeRate,
                            SubtotalMXN = cfdi.SubTotal_MXN,
                            TotalIVA_MXN = cfdi.TotalIVA_MXN,
                            TotalMXN = cfdi.TotalMNX
                        });
                    }

                }
            }
            Console.WriteLine($"CFDIs: {totalCfdis}");
            Console.WriteLine($"CFDIs Proveedor (doble): {totalCfdisP}");
            Console.WriteLine($"CFDIs Anticipo: {totalCfdisAdvance}");
            Console.WriteLine($"Órdenes de Compra: {totalPO}");
            Console.WriteLine($"Total de PoItem.Items contados: {countPoItemItems}");
            Console.WriteLine($"Total de ledgersItems contados: {countledgeritems}");

            int totalRegistros = totalCfdis + totalCfdisAdvance + totalCfdisP + totalPO;
            Console.WriteLine($"Total estimado de registros: {totalRegistros}");
            return ledgerGastos;
        }


        public List<PurchaseOrderItemVM> GetOCByProducto(int CompanyId, DateTime DateStart, DateTime DateEnd)
        {

            var lstData = new List<PurchaseOrderItemVM>();

            IEnumerable<PurchaseOrderItem> PO_Data = _PurchaseOrderItemRepository
                                                     .FindBy(a =>
                                                                 a.PurchaseOrder.Created_Date >= DateStart &&
                                                                 a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                                 a.PurchaseOrder.Cat_CompanyId_FK == CompanyId &&//lmx 
                                                                 a.PurchaseOrder.Sys_PurchaseStatusId_FK == 24
                                                                 );


            foreach (var item in PO_Data)
                lstData.Add(new PurchaseOrderItemVM(item));

            return lstData;
        }




        public static KPI_SaleDetail Load_KPI_SaleDetail(CFDI_Invoice i, Currency USD_exchange, DateTime DateEnd)
        {
            KPI_SaleDetail sale = new KPI_SaleDetail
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
                                LotItemParent = _Utils._Utilities.GetLotItemParent(it.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem);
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
            sale.Subtotal = _Utils._Utilities._Tofixed(i.SubTotal, 2);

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
                    sale.IVA = _Utils._Utilities._Tofixed(i.IVA, 2);
                else
                    sale.IVA = _Utils._Utilities._Tofixed(((sale.Subtotal * i.IVA) / 100), 2);
            }

            sale.IVA_MX = sale.IVA != 0 ? _Utils._Utilities._Tofixed((sale.IVA * i.ExchangeRate), 2) : 0;
            #endregion

            sale.Total = _Utils._Utilities._Tofixed(i.Total * i.ExchangeRate, 2);
            sale.ToPay = _Utils._Utilities._Tofixed(i.ToPay * i.ExchangeRate, 2);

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
            sale.PU = _Utils._Utilities._Tofixed(i.CFDI_InvoiceItem.Sum(s => s.UnitPrice * s.Quantity), 4);
            sale.PU_MXN = _Utils._Utilities._Tofixed((sale.PU * i.ExchangeRate) / 1, 4);

            if (i.SAT_TypeDocument.Code != "E")
                sale.UnitCost = _Utils._Utilities._Tofixed(i.CFDI_InvoiceItem.Sum(s => s.AverageCost * s.Quantity), 4);
            sale.Utility = _Utils._Utilities._Tofixed(sale.PU_MXN - sale.UnitCost, 4);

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
                            LotItemParent = _Utils._Utilities.GetLotItemParent(picking.FirstOrDefault().Warehouse_LotItem);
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

        public List<HistoryVM> GetHistoricMovements(int CompanyId, DateTime DateStart, DateTime DateEnd)
        {
            var result = new List<HistoryVM>();

            try
            {
                var data = _Warehouse_HistoricalRepository
                    .FindBy(a =>
                         a.Created_Date >= DateStart
                        && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                        &&  a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                    )
                    .Include(i => i.WarehouseItem.Warehouse)
                    .OrderBy(a => a.Id)
                    .ToList();

                foreach (var item in data)
                    result.Add(new HistoryVM(item));


                // 2. Movimientos de factura (solo si quieres incluirlos siempre, sin condición de tipo)
                var dataInv = _CFDI_InvoiceRepository.FindBy(w =>
                    w.Invoice.Created_Date >= DateStart &&
                    w.Invoice.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                    w.Invoice.Cat_CompanyId_FK == CompanyId &&
                    w.Invoice.Cat_TypeInvoiceId_FK == 1 &&
                    w.PickingListItem != null
                ).ToList();

                foreach (var item in dataInv)
                    result.Add(new HistoryVM(item));

            }
            catch (Exception ex)
            {
           
            }

            return result;
        }

        public ConfigurationLedgerLMXVM GetConfigLedger(int CompanyId)
        {
            ConfigurationLedgerLMX ConfigLedger = _ConfigurationLedgerLMXRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId);
            ConfigurationLedgerLMXVM ConfigLedgerVM = new ConfigurationLedgerLMXVM();

            if (ConfigLedger != null)
                ConfigLedgerVM = new ConfigurationLedgerLMXVM(ConfigLedger);

            return ConfigLedgerVM;
        }


        #endregion



    }
}
