using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Reports;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using System.Web.Script.Serialization;


namespace ITNS.ERP.Web.Areas.Report.Controllers
{
    public class GenericReportsController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<PickingListItem> _PickingListItemRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _CFDI_InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<WarehouseItem_Historical> _WarehouseItem_HistoricalRepository;
        private readonly IEntityBaseRepository<DocumentWarehouseItemLot> _DocumentWarehouseItemLotRepository;
        private readonly IEntityBaseRepository<ReturnDocumentWarehouseItem> _ReturnDocumentWarehouseItemRepository;
        private readonly IEntityBaseRepository<Reception> _ReceptionRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<KPIS_Parameters> _KPIS_ParametersRepository;
        private readonly IEntityBaseRepository<KPIS_ParametersItems> _KPIS_ParametersItemsRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public GenericReportsController(
            IEntityBaseRepository<PickingListItem> PickingListItemRepository
            ,IEntityBaseRepository<Currency> CurrencyRepository
            ,IEntityBaseRepository<CFDI_Invoice> CFDI_InvoiceRepository
            ,IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository
            ,IEntityBaseRepository<Warehouse> WarehouseRepository
            ,IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            ,IEntityBaseRepository<WarehouseItem_Historical> WarehouseItem_HistoricalRepository
            ,IEntityBaseRepository<DocumentWarehouseItemLot> DocumentWarehouseItemLotRepository
            ,IEntityBaseRepository<ReturnDocumentWarehouseItem> ReturnDocumentWarehouseItemRepository
            ,IEntityBaseRepository<Reception> ReceptionRepository
            ,IEntityBaseRepository<Company> CompanyRepository
            ,IEntityBaseRepository<KPIS_Parameters> KPIS_ParametersRepository
            ,IEntityBaseRepository<KPIS_ParametersItems> KPIS_ParametersItemsRepository
            ,IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _PickingListItemRepository = PickingListItemRepository;
            _CurrencyRepository = CurrencyRepository;
            _CFDI_InvoiceRepository = CFDI_InvoiceRepository;
            _InvoiceItemRepository = InvoiceItemRepository;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _WarehouseItem_HistoricalRepository = WarehouseItem_HistoricalRepository;
            _DocumentWarehouseItemLotRepository = DocumentWarehouseItemLotRepository;
            _ReturnDocumentWarehouseItemRepository = ReturnDocumentWarehouseItemRepository;
            _ReceptionRepository = ReceptionRepository;
            _CompanyRepository = CompanyRepository;
            _KPIS_ParametersRepository = KPIS_ParametersRepository;
            _KPIS_ParametersItemsRepository = KPIS_ParametersItemsRepository;
        }
        #endregion
        
        public ActionResult Index()
        {
            List<ReportParametersVM> lst = new List<ReportParametersVM>();

            try
            {
                //7/// var data = _KPIS_ParametersRepository.FindBy(a => a.Indicators.KPIS_AreasId_FK == 1 && a.Year == DateTime.Now.Year).Include(a=>a.KPIS_ParametersItems);
                var data = _KPIS_ParametersRepository.FindBy(a => a.Year == DateTime.Now.Year).Include(a => a.KPIS_ParametersItems);


                foreach (var item in data)
                {
                    //lst.Add(new ReportParametersVM(item));
                }


               

                JavaScriptSerializer js = new JavaScriptSerializer();
                ViewBag.Months = js.Serialize(lst.First().Items.Select(a => a.MonthName));
                ViewBag.Datas = js.Serialize(lst);
                ViewBag.Years = CmbYears(data);
            }
            catch(Exception e)
            {
            }


            ViewBag.MonthYear = true;
            ViewBag.MonthStart =CmbMoths;
            ViewBag.MonthFinish = CmbMoths;
            

            return View(lst);
        }

        [HttpPost]
        public ActionResult Index(int Year, int EndMonth)
        {
            List<ReportParametersVM> lst = new List<ReportParametersVM>();
            
            try
            {
                
            }
            catch 
            {
   
            }

            ViewBag.MonthYear = true;
            ViewBag.MonthStart = CmbMoths;
            ViewBag.MonthFinish = CmbMoths;
            //ViewBag.Years = CmbYears;

            return View(lst);
        }


        //[HttpPost]
        //public ActionResult Index(bool MonthYear,int Year, int EndMonth)
        //{
        //    List<ReportParametersVM> lst = new List<ReportParametersVM>();

        //    try
        //    {
        //        lst.Add(new ReportParametersVM(MonthYear, EndMonth)
        //        {
        //            Indicator = "Eficiencia PT"
        //       ,
        //            Year = Year.ToString(),//MonthYear == true ? DateTime.Now.Year.ToString() : string.Format("{0} - {1}", DateTime.Now.AddYears(-1).Year, DateTime.Now.Year.ToString()),
        //            IndicatorId =1
        //        });


        //        lst.Add(new ReportParametersVM(MonthYear, EndMonth)
        //        {
        //            Indicator = "Eficacia  PT"
        //      ,
        //            Year = Year.ToString(),// MonthYear == true ? DateTime.Now.Year.ToString() : string.Format("{0} - {1}", DateTime.Now.AddYears(-1).Year, DateTime.Now.Year.ToString()),
        //            IndicatorId =2
        //        });

        //        lst.Add(new ReportParametersVM(MonthYear, EndMonth)
        //        {
        //            Indicator = "Eficiencia MP"
        //   ,
        //            Year = Year.ToString(),// MonthYear == true ? DateTime.Now.Year.ToString() : string.Format("{0} - {1}", DateTime.Now.AddYears(-1).Year, DateTime.Now.Year.ToString()),
        //            IndicatorId =3
        //        });

        //        lst.Add(new ReportParametersVM(MonthYear, EndMonth)
        //        {
        //            Indicator = "Eficacia  MP"
        //      ,
        //            Year = Year.ToString(),// MonthYear == true ? DateTime.Now.Year.ToString() : string.Format("{0} - {1}", DateTime.Now.AddYears(-1).Year, DateTime.Now.Year.ToString()),
        //            IndicatorId =4
        //        });




        //        JavaScriptSerializer js = new JavaScriptSerializer();
        //        ViewBag.Months = js.Serialize(lst.First().Items.Select(a => a.MonthName));
        //        ViewBag.Datas = js.Serialize(lst);
        //    }
        //    catch
        //    {


        //    }

        //    ViewBag.MonthYear = true;
        //    ViewBag.MonthStart = CmbMoths;
        //    ViewBag.MonthFinish = CmbMoths;
        //    ViewBag.Years = CmbYears;

        //    return View(lst);
        //}

        #region De donde salen los datos

        public ActionResult Datos()
        {
            ViewBag.TypeProduct = CmbTypeProduct;

            return View();
        }

        [HttpPost]
        public ActionResult Datos(DateTime Fecha, int? TypeProduct)
        {
            ViewBag.Post = true;
            ViewBag.TypeProduct = CmbTypeProduct;

            #region Generales

            var LastDay = DateTime.DaysInMonth(Fecha.Year, Fecha.Month);
            DateTime FechaInicio = new DateTime(Fecha.Year, Fecha.Month, 1);
            DateTime FechaFin = new DateTime(Fecha.Year, Fecha.Month, LastDay);

            ICollection<int> TypeProducts_MP = new List<int>()
            {
                1//MP
            };
            #endregion

            #region Rotacion MP

            var WarehouseIds = _WarehouseRepository
                .FindBy(a =>
                    a.WarehouseTypeProduct.Any(b => TypeProducts_MP.Contains(b.Sys_TypeProductId_FK))
                    && a.Cat_CompanyId_FK == CurrentCompanyId
                )
                .Select(a => a.Id).ToList();

            #region Inventory Start and End

            decimal Start = _WarehouseItem_HistoricalRepository
                .FindBy(a =>
                    a.Year == Fecha.Year
                    && a.Month == Fecha.Month
                    && a.Day == 1
                    && a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                    && WarehouseIds.Contains(a.WarehouseItem.WHS_WarehouseId_FK)
                    && a.WarehouseItem.Article.ArticleTypeProduct.Any(b => TypeProducts_MP.Contains(b.Sys_TypeProductId_FK))
                )
                .Select(a => a.Quantity + a.Reserved)
                .DefaultIfEmpty(0)
                .Sum();


            decimal End = 0;
            if (Fecha.Year == DateTime.Now.Year
                && Fecha.Month == DateTime.Now.Month
                )
            {
                End = _WarehouseItemRepository
                    .FindBy(a =>
                        WarehouseIds.Contains(a.WHS_WarehouseId_FK)
                        && a.Article.ArticleTypeProduct.Any(b => TypeProducts_MP.Contains(b.Sys_TypeProductId_FK))
                    )
                    .Select(a => a.Quantity)
                    .DefaultIfEmpty(0)
                    .Sum();

                LastDay = DateTime.Now.Day;
            }
            else
            {
                End = _WarehouseItem_HistoricalRepository
                    .FindBy(a =>
                        a.Year == Fecha.Year
                        && a.Month == Fecha.Month
                        && a.Day == LastDay
                        && WarehouseIds.Contains(a.WarehouseItem.WHS_WarehouseId_FK)
                        && a.WarehouseItem.Article.ArticleTypeProduct.Any(b => TypeProducts_MP.Contains(b.Sys_TypeProductId_FK))
                    )
                    .Select(a => a.Quantity + a.Reserved)
                    .DefaultIfEmpty(0)
                    .Sum();
            }

            #endregion

            #region Invoice and NC

            decimal DW = _DocumentWarehouseItemLotRepository
                .FindBy(a =>
                    a.DocumentWarehouseItem.DocumentWarehouse.Pln_PlanningHeadId_FK != null
                    && a.DocumentWarehouseItem.DocumentWarehouse.PlanningHead.PlanningClose.Any(b =>
                        b.Created_Date.Year == Fecha.Year
                        && b.Created_Date.Month == Fecha.Month
                    )
                )
                .Select(a => a.Quantity)
                .DefaultIfEmpty(0)
                .Sum();

            var RDW = _ReturnDocumentWarehouseItemRepository
                .FindBy(a =>
                    a.DocumentWarehouseItemLot.DocumentWarehouseItem.DocumentWarehouse.Pln_PlanningHeadId_FK != null
                    && a.DocumentWarehouseItemLot.DocumentWarehouseItem.DocumentWarehouse.PlanningHead.PlanningClose.Any(b =>
                        b.Created_Date.Year == Fecha.Year
                        && b.Created_Date.Month == Fecha.Month
                    )
                )
                .Select(a => a.Quantity)
                .DefaultIfEmpty(0)
                .Sum();

            #endregion

            #region Calculations

            string YearMonth = Fecha.ToString("MMMM-yyyy");
            decimal SumStartEnd = Start + End;
            decimal InvPromedio = 0;
            if (SumStartEnd != 0)
                InvPromedio = SumStartEnd / 2;

            decimal Rotation = 0;
            decimal InvDays = 0;
            decimal Egresses = DW - RDW;
            if (Egresses != 0 && InvPromedio != 0)
            {
                Rotation = InvPromedio / Egresses;
                if (Rotation != 0)
                    InvDays = LastDay * Rotation;
            }

            ViewBag.InvDays_MP = InvDays;
            int DiasParametro = 60;
            ViewBag.DiasParametro = DiasParametro;

            #endregion

            #endregion

            #region Eficiencia y Eficacia MP
            
            decimal SumCantidad = 0;
            decimal SumDinero = 0;
            decimal SumPorcentajeCantidad = 0;
            decimal SumPorcentajeDinero = 0;
            decimal Eficiencia = 0;
            decimal Eficacia = 0;
            ICollection<ComprasEficiencia> ListaCompras = new List<ComprasEficiencia>();

            var _Receptions = _ReceptionRepository
                .GetReceptions(FechaInicio, FechaFin, CurrentCompanyId, null)
                .Where(a => (TypeProduct == null || a.PurchaseOrder.Warehouse.WarehouseTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProduct)));

            foreach (var item in _Receptions)
            {
                ComprasEficiencia _Item = new ComprasEficiencia()
                {
                    Warehouse = string.Format("{0} | {1}", item.PurchaseOrder.Warehouse.Code, item.PurchaseOrder.Warehouse.Code)
                    ,Reception = item.Folio
                    ,Date_PO = item.PurchaseOrder.Created_Date.Trim(TimeSpan.TicksPerDay)
                    ,Date_PO_Required = item.PurchaseOrder.RequiredDate.Trim(TimeSpan.TicksPerDay)
                    ,Date_Reception = item.Created_Date.Trim(TimeSpan.TicksPerDay)
                };

                TimeSpan Divider = _Item.Date_Reception - _Item.Date_PO_Required;
                TimeSpan Dividend = _Item.Date_PO_Required - _Item.Date_PO;
                
                _Item.Divider = Convert.ToDecimal(Divider.TotalDays);
                _Item.Dividend = Convert.ToDecimal(Dividend.TotalDays);

                decimal Cal = 100;
                if (Dividend.TotalDays != 0)
                    Cal = Convert.ToDecimal(100 - (Divider.TotalDays * 100 / Dividend.TotalDays));

                if (Cal > 0)
                    _Item.Percentage = Cal / 100;

                if (_Item.Percentage > 1)
                    _Item.Percentage = 1;

                _Item.Quantity = item.ReceptionItem.Sum(a => a.ToReceive);
                _Item.ExchangeRate = item.ExchangeRate;
                _Item.Cost = item.ReceptionItem.Sum(a => a.ToReceive * a.PurchaseOrderItem.UnitCost * a.Reception.ExchangeRate);

                SumCantidad += _Item.Quantity;
                SumPorcentajeCantidad += _Item.Quantity * _Item.Percentage;

                SumDinero += _Item.Cost;
                SumPorcentajeDinero += _Item.Cost * _Item.Percentage;

                ListaCompras.Add(_Item);

                ViewBag.ListaCompras = ListaCompras;
            }

            Eficacia = SumPorcentajeCantidad / SumCantidad;
            Eficiencia = SumPorcentajeDinero / SumDinero;

            ViewBag.SumCantidad = SumCantidad;
            ViewBag.SumPorcentajeCantidad = SumPorcentajeCantidad;
            ViewBag.Eficacia = Eficacia;

            ViewBag.SumDinero = SumDinero;
            ViewBag.SumPorcentajeDinero = SumPorcentajeDinero;
            ViewBag.Eficiencia = Eficiencia;

            #endregion

            #region PT a Ventas

            ICollection<PT_Ventas> ListaPil = new List<PT_Ventas>();
            decimal PT_Ventas_SumCantidad = 0;
            decimal PT_Ventas_SumDinero = 0;
            decimal PT_Ventas_SumPorcentajeCantidad = 0;
            decimal PT_Ventas_SumPorcentajeDinero = 0;
            decimal PT_Ventas_Eficiencia = 0;
            decimal PT_Ventas_Eficacia = 0;

            var PilItems = _PickingListItemRepository
                .FindBy(a =>
                    a.Created_Date >= FechaInicio
                    && a.Created_Date < DbFunctions.AddDays(FechaFin, 1)
                    && a.SaleItem.Sale.Sys_TypeSaleId_FK == 1
                    && a.PickingList.SA_StatusId_FK == 110
                    && a.Modified_Date != null
                );
            
            foreach (var item in PilItems)
            {
                PT_Ventas _Item = new PT_Ventas()
                {
                    Pedido = string.Format("{0}{1}-{2}"
                        ,item.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                        ,item.SaleItem.Sale.Folio
                        ,item.SaleItem.Index
                    )
                    ,Pedido_Fecha = item.SaleItem.Sale.Created_Date.Trim(TimeSpan.TicksPerDay)
                    ,Pedido_Fecha_Requerido = item.SaleItem.RequiredDate.Trim(TimeSpan.TicksPerDay)
                    ,PIL = string.Format("{0}{1}"
                        ,item.SaleItem.Sale.Company.CompanyStartFolio.PrefixPickingList
                        ,item.PickingList.Folio
                    )
                    ,PIL_Fecha = item.Created_Date.Trim(TimeSpan.TicksPerDay)
                    ,PIL_Fecha_Aut = item.Modified_Date.Value.Trim(TimeSpan.TicksPerDay)
                    ,Quantity = item.Quantity
                    ,TipoCambio = item.SaleItem.Sale.ExchangeRate
                    ,PrecioUnitario = item.SaleItem.UnitPrice
                    ,Precio = item.SaleItem.Sale.ExchangeRate * item.SaleItem.UnitPrice * item.Quantity
                };

                TimeSpan Divider = _Item.PIL_Fecha_Aut - _Item.Pedido_Fecha_Requerido;
                TimeSpan Dividend = _Item.Pedido_Fecha_Requerido - _Item.Pedido_Fecha;

                _Item.Divider = Convert.ToDecimal(Divider.TotalDays);
                _Item.Dividend = Convert.ToDecimal(Dividend.TotalDays);

                decimal Cal = 100;
                if (Dividend.TotalDays != 0)
                    Cal = Convert.ToDecimal(100 - (Divider.TotalDays * 100 / Dividend.TotalDays));

                if (Cal > 0)
                    _Item.Percentage = Cal / 100;

                if (_Item.Percentage > 1)
                    _Item.Percentage = 1;

                PT_Ventas_SumCantidad += _Item.Quantity;
                PT_Ventas_SumPorcentajeCantidad += _Item.Quantity * _Item.Percentage;

                PT_Ventas_SumDinero += _Item.Precio;
                PT_Ventas_SumPorcentajeDinero += _Item.Precio * _Item.Percentage;

                ListaPil.Add(_Item);

                ViewBag.ListaPil = ListaPil;
            }

            PT_Ventas_Eficacia = PT_Ventas_SumPorcentajeCantidad / PT_Ventas_SumCantidad;
            PT_Ventas_Eficiencia = PT_Ventas_SumPorcentajeDinero / PT_Ventas_SumDinero;

            ViewBag.PT_Ventas_SumCantidad = PT_Ventas_SumCantidad;
            ViewBag.PT_Ventas_SumPorcentajeCantidad = PT_Ventas_SumPorcentajeCantidad;
            ViewBag.PT_Ventas_Eficacia = PT_Ventas_Eficacia;

            ViewBag.PT_Ventas_SumDinero = PT_Ventas_SumDinero;
            ViewBag.PT_Ventas_SumPorcentajeDinero = PT_Ventas_SumPorcentajeDinero;
            ViewBag.PT_Ventas_Eficiencia = PT_Ventas_Eficiencia;

            #endregion

            #region Efectividad Vales



            #endregion

            return View();
        }

        #endregion

        #region Private 

        private IEnumerable<SelectListItem> CmbMoths
        {
            get
            {
                yield return new SelectListItem { Text = Resource.January, Value = 1.ToString() };
                yield return new SelectListItem { Text = Resource.February, Value = 2.ToString() };
                yield return new SelectListItem { Text = Resource.March, Value = 3.ToString() };
                yield return new SelectListItem { Text = Resource.April, Value = 4.ToString() };
                yield return new SelectListItem { Text = Resource.May, Value = 5.ToString() };
                yield return new SelectListItem { Text = Resource.June, Value = 6.ToString() };
                yield return new SelectListItem { Text = Resource.July, Value = 7.ToString() };
                yield return new SelectListItem { Text = Resource.August, Value = 8.ToString() };
                yield return new SelectListItem { Text = Resource.September, Value = 9.ToString() };
                yield return new SelectListItem { Text = Resource.October, Value = 10.ToString() };
                yield return new SelectListItem { Text = Resource.November, Value = 11.ToString() };
                yield return new SelectListItem { Text = Resource.December, Value = 12.ToString() };

            }
        }

        private IEnumerable<SelectListItem> CmbYears(IQueryable<KPIS_Parameters> Years)
        {
            if (Years != null)
            {
                foreach(var item in Years)
                {
                    yield return new SelectListItem { Text = item.Year.ToString(), Value = item.Year.ToString() };
                }
            }
            //get
            //{
            //    yield return new SelectListItem { Text = "2019", Value = 2019.ToString() };
            //    yield return new SelectListItem { Text = "2020", Value = 2020.ToString(), Selected=true };
               

            //}
        }

        private IEnumerable<SelectListItem> CmbTypeProduct
        {
            get
            {
                yield return new SelectListItem { Text = "Materia Prima", Value = "1" };
                yield return new SelectListItem { Text = "Producto terminado", Value = "2" };
            }
        }

        #endregion
    }
}