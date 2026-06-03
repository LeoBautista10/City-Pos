using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class POSLessPagoDashboardController : BaseController
    {
        // GET: Sales/POSLessPagoDashboard

        #region Properties
     
        protected readonly IComboBox _IComboBox;
        private readonly IEntityBaseRepository<SA_POSCreditPayJoy> _SA_POSCreditPayJoyRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItemsRepository;
        private readonly IEntityBaseRepository<SA_POSItemsLot> _SA_POSItemsLotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Parameters_LessPago> _Parameters_LessPagoRepository;
        private readonly IEntityBaseRepository<Parameters_LessPagoGroup> _Parameters_LessPagoGroupRepository;
        private readonly IEntityBaseRepository<CostoSerieLesPago> _CostoSerieLesPagoRepository;
        private readonly IEntityBaseRepository<Brand> _BrandRepository;
        #endregion

        #region Constructor
        public POSLessPagoDashboardController(
                                            IEntityBaseRepository<SA_POSCreditPayJoy> SA_POSCreditPayJoyRepository,
                                            IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository,
                                            IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository,
                                            IEntityBaseRepository<SA_POSItemsLot> SA_POSItemsLotRepository,
                                            IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository,
                                            IEntityBaseRepository<Parameters_LessPago> Parameters_LessPagoRepository,
                                            IEntityBaseRepository<Parameters_LessPagoGroup> Parameters_LessPagoGroupRepository,
                                            IEntityBaseRepository<CostoSerieLesPago> CostoSerieLesPagoRepository,
                                            IEntityBaseRepository<Brand> BrandRepository,
                                          IComboBox IComboBox,
                                          IUnitOfWork unitOfWork
                                          ) : base(unitOfWork)
        {
            _IComboBox = IComboBox;
            _SA_POSCreditPayJoyRepository = SA_POSCreditPayJoyRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _SA_POSItemsRepository = SA_POSItemsRepository;
            _SA_POSItemsLotRepository = SA_POSItemsLotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Parameters_LessPagoRepository = Parameters_LessPagoRepository;
            _Parameters_LessPagoGroupRepository = Parameters_LessPagoGroupRepository;
            _CostoSerieLesPagoRepository = CostoSerieLesPagoRepository;
            _BrandRepository = BrandRepository;
        }
        #endregion


        public ActionResult Create()
        {
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} (LessPago)", Resource.NewOperationsFile);

            GetViewbags();

            var parameters = _Parameters_LessPagoRepository
                .GetSingle(x => x.Cat_CompanyId_FK == CurrentCompanyId);

            var vm = new LessPagoConfigVM
            {
                Porcentaje = Math.Round(parameters.PercentageBySale, 2, MidpointRounding.AwayFromZero),
                Otros = Math.Round(parameters.OtherValue, 2, MidpointRounding.AwayFromZero),
                NumberOfLevels = parameters.NumberOfPadlock,
                Groups = new List<GroupBrandVM>()
            };

         
            var groupsDb = _Parameters_LessPagoGroupRepository
                .GetAll()
                .Where(x => x.Parameters_LessPagoId_Fk == parameters.Id)
                .ToList();

       
            var grouped = groupsDb
                .GroupBy(x => x.PadlockValue)
                .OrderByDescending(x => x.Key) 
                .ToList();

      
            foreach (var item in grouped)
            {
                vm.Groups.Add(new GroupBrandVM
                {
                    PadlockValue = Math.Round(item.Key, 2, MidpointRounding.AwayFromZero),
                    BrandIds = item
                        .Where(x => x.Cat_BrandId_Fk.HasValue)
                        .Select(x => x.Cat_BrandId_Fk.Value)
                        .ToList()
                });
            }

         
            while (vm.Groups.Count < vm.NumberOfLevels)
            {
                vm.Groups.Add(new GroupBrandVM
                {
                    BrandIds = new List<int>()
                });
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(LessPagoConfigVM model)
        {
            var FileExtension = "";

           
            if (model.fileToUpload == null)
            {
                ModelState.AddModelError("", Resource.YouMustSelectAFile);
                goto _return;
            }

        
            var allBrands = model.Groups
                .Where(g => g.BrandIds != null)
                .SelectMany(g => g.BrandIds)
                .ToList();

            if (allBrands.Count != allBrands.Distinct().Count())
            {
                ModelState.AddModelError("", "No se pueden repetir marcas en diferentes candados.");
                goto _return;
            }

         
            var parameters = _Parameters_LessPagoRepository
                .GetSingle(x => x.Cat_CompanyId_FK == CurrentCompanyId);

            if (parameters == null)
            {
                ModelState.AddModelError("", "No existe configuración base.");
                goto _return;
            }

            parameters.PercentageBySale = model.Porcentaje;
            parameters.OtherValue = model.Otros;

            _Parameters_LessPagoRepository.Edit(parameters);
            _unitOfWork.Commit();

          
            var old = _Parameters_LessPagoGroupRepository
                .GetAll()
                .Where(x => x.Parameters_LessPagoId_Fk == parameters.Id)
                .ToList();

            foreach (var item in old)
            {
                _Parameters_LessPagoGroupRepository.Delete(item);
            }

            _unitOfWork.Commit();

          
            bool defaultAlreadySaved = false;

            foreach (var group in model.Groups)
            {
                bool isDefault = group.BrandIds == null || !group.BrandIds.Any();

             
                if (isDefault)
                {
                    if (defaultAlreadySaved)
                        continue;

                    defaultAlreadySaved = true;

                    _Parameters_LessPagoGroupRepository.Add(new Parameters_LessPagoGroup
                    {
                        Parameters_LessPagoId_Fk = parameters.Id,
                        PadlockValue = group.PadlockValue,
                        Cat_BrandId_Fk = null,
                        IsDefault = true,
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now
                    });
                }
                else
                {
                    foreach (var brandId in group.BrandIds)
                    {
                        _Parameters_LessPagoGroupRepository.Add(new Parameters_LessPagoGroup
                        {
                            Parameters_LessPagoId_Fk = parameters.Id,
                            PadlockValue = group.PadlockValue,
                            Cat_BrandId_Fk = brandId,
                            IsDefault = false,
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now
                        });
                    }
                }
            }

            _unitOfWork.Commit();


            decimal porcentaje = parameters.PercentageBySale;
            //decimal candado = parameters.PadlockValue;
            decimal otros = parameters.OtherValue;
            try
            {


                FileExtension = Path.GetExtension(model.fileToUpload.FileName);

                if (FileExtension != ".xls" && FileExtension != ".xlsx")
                {
                    ModelState.AddModelError("", Resource.ExcelError);
                    return View();
                }

                IWorkbook workbook;

                try
                {
                    if (FileExtension == ".xls")
                        workbook = new HSSFWorkbook(model.fileToUpload.InputStream);
                    else
                        workbook = new XSSFWorkbook(model.fileToUpload.InputStream);
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "El archivo Excel no tiene un formato válido o está dañado.");
                    return View(model);
                }

                ISheet sheet_Trasaccions = workbook.GetSheetAt(0);

                List<LessPagoDasboardVM> LessPagoItems = new List<LessPagoDasboardVM>();


                for (int i = 1; i <= sheet_Trasaccions.LastRowNum; i++)
                {
                    IRow row = sheet_Trasaccions.GetRow(i);

                    if (row == null) continue;

                    bool filaVacia = true;

                    foreach (var c in row.Cells)
                    {
                        if (c != null && c.CellType != CellType.Blank && !string.IsNullOrWhiteSpace(c.ToString()))
                        {
                            filaVacia = false;
                            break;
                        }
                    }

                    if (filaVacia) continue;
                    DateTime fechaPedido;

                    DateTime.TryParse(row.GetCell(1).ToString(), out fechaPedido);
                    var item = new LessPagoDasboardVM
                    {
                        RowNumber = i,
                        FechaPedido = fechaPedido,
                        IMEI = Utilities.ValidateTextCellNPOI(row.GetCell(8)),
                        NombreTienda = Utilities.ValidateTextCellNPOI(row.GetCell(26)),
                        MarcaExcel = Utilities.ValidateTextCellNPOI(row.GetCell(19))
                    };

                    LessPagoItems.Add(item);
                }

                if (!LessPagoItems.Any())
                    return View();

                var ItemsWithStatus = GetCostos(LessPagoItems);

                var itemsPOS = ItemsWithStatus
                            .Where(x => x.EsPOS)
                            .ToList();


                var costosDictionary = ItemsWithStatus
                    .Where(x => !string.IsNullOrEmpty(x.IMEI))
                    .GroupBy(x => x.IMEI)
                    .ToDictionary(g => g.Key, g => g.First().Costo);


                IRow headerRow = sheet_Trasaccions.GetRow(0);

                int colCosto = headerRow.LastCellNum;
                headerRow.CreateCell(colCosto).SetCellValue("Costo Especifico Equipo");

                int colPorcentaje = colCosto + 1;
                headerRow.CreateCell(colPorcentaje).SetCellValue("Porcentaje Uso de Plataforma");

                int colMonto = colCosto + 2;
                headerRow.CreateCell(colMonto).SetCellValue("Monto Uso de Plataforma");

                int colCandado = colCosto + 3;
                headerRow.CreateCell(colCandado).SetCellValue("Candado");

                int colOtros = colCosto + 4;
                headerRow.CreateCell(colOtros).SetCellValue("Otros");

                int colTotal = colCosto + 5;
                headerRow.CreateCell(colTotal).SetCellValue("Costo Total");
                var itemsDictionary = ItemsWithStatus
                    .Where(x => !string.IsNullOrEmpty(x.IMEI))
                    .GroupBy(x => x.IMEI)
                    .ToDictionary(g => g.Key, g => g.First());
               
                var padlocks = _Parameters_LessPagoGroupRepository
                    .GetAll()
                    .Where(x => x.Parameters_LessPagoId_Fk == parameters.Id)
                    .ToList();

                var brandPadlock = padlocks
                    .Where(x => x.Cat_BrandId_Fk.HasValue)
                    .ToDictionary(x => x.Cat_BrandId_Fk.Value, x => x.PadlockValue);

                var defaultPadlock = padlocks
                    .Where(x => !x.Cat_BrandId_Fk.HasValue)
                    .Select(x => x.PadlockValue)
                    .FirstOrDefault();
                for (int i = 1; i <= sheet_Trasaccions.LastRowNum; i++)
                {
                    IRow row = sheet_Trasaccions.GetRow(i);

                    if (row == null) continue;

                    string imei = Utilities.ValidateTextCellNPOI(row.GetCell(8));

                    if (string.IsNullOrEmpty(imei)) continue;


                    ICellStyle decimalStyle = workbook.CreateCellStyle();
                    decimalStyle.DataFormat = workbook.CreateDataFormat().GetFormat("0.00");

                    if (itemsDictionary.TryGetValue(imei, out var dataItem))
                    {
                        decimal costo = dataItem.Costo;
                        decimal precioConIVA = 0;

                        var cell = row.GetCell(21);
                        if (cell != null)
                        {
                            if (cell.CellType == CellType.Numeric)
                                precioConIVA = (decimal)cell.NumericCellValue;
                            else
                                decimal.TryParse(cell.ToString(), out precioConIVA);
                        }

                        decimal montoUso = precioConIVA * (porcentaje / 100);
                        decimal candado = defaultPadlock;

                        if (dataItem.BrandId.HasValue &&
                            brandPadlock.TryGetValue(dataItem.BrandId.Value, out var val))
                        {
                            candado = val;
                        }

                        decimal costoTotal = costo + montoUso + candado + otros;

                        var c1 = row.CreateCell(colCosto);
                        c1.SetCellValue((double)costo);
                        c1.CellStyle = decimalStyle;

                        var c2 = row.CreateCell(colPorcentaje);
                        c2.SetCellValue((double)porcentaje);
                        c2.CellStyle = decimalStyle;

                        var c3 = row.CreateCell(colMonto);
                        c3.SetCellValue((double)montoUso);
                        c3.CellStyle = decimalStyle;

                        var c4 = row.CreateCell(colCandado);
                        c4.SetCellValue((double)candado);
                        c4.CellStyle = decimalStyle;

                        var c5 = row.CreateCell(colOtros);
                        c5.SetCellValue((double)otros);
                        c5.CellStyle = decimalStyle;

                        var c6 = row.CreateCell(colTotal);
                        c6.SetCellValue((double)costoTotal);
                        c6.CellStyle = decimalStyle;
                    }
                }



                int seriesEncontradas = itemsPOS.Count;
                int seriesProcesadas = LessPagoItems.Count;

                Response.Cookies.Add(new HttpCookie("fileDownload", "true"));
                Response.Cookies.Add(new HttpCookie("seriesEncontradas", seriesEncontradas.ToString()));
                Response.Cookies.Add(new HttpCookie("seriesProcesadas", seriesProcesadas.ToString()));

                using (var ms = new MemoryStream())
                {
                    workbook.Write(ms);
                    ms.Position = 0;

                    using (var archive = new System.IO.Compression.ZipArchive(ms, System.IO.Compression.ZipArchiveMode.Update, true))
                    {
                        var entry = archive.Entries
                                            .FirstOrDefault(e => e.FullName.StartsWith("xl/worksheets/sheet") && e.FullName.EndsWith(".xml"));

                        string xml;

                        using (var reader = new StreamReader(entry.Open()))
                        {
                            xml = reader.ReadToEnd();
                        }

                        int lastCol = headerRow.LastCellNum - 1;
                        string lastColumn = NPOI.SS.Util.CellReference.ConvertNumToColString(lastCol);
                        int lastRow = sheet_Trasaccions.LastRowNum + 1;

                        string nuevaDimension = $"A1:{lastColumn}{lastRow}";

                        xml = System.Text.RegularExpressions.Regex.Replace(
                            xml,
                            @"<dimension ref=""[^""]+""",
                            $"<dimension ref=\"{nuevaDimension}\""
                        );
                        string sheetName = entry.FullName;
                        entry.Delete();
                        var newEntry = archive.CreateEntry(sheetName);

                        using (var writer = new StreamWriter(newEntry.Open()))
                        {
                            writer.Write(xml);
                        }
                    }

                    ms.Position = 0;

                    string fileName = $"ResultadoCostos_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    return File(
                        ms.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName
                    );
                }

            }
            catch (Exception e)
            {

                throw;
            }
        _return:
            GetViewbags();
            ViewBag.Action = "Create";
            var data = _Parameters_LessPagoRepository
               .GetSingle(x => x.Cat_CompanyId_FK == CurrentCompanyId);
            model.NumberOfLevels = data.NumberOfPadlock;
            return View(model);
        }



        public List<LessPagoDasboardVM> GetCostos(List<LessPagoDasboardVM> items)
        {
            if (items == null || !items.Any())
                return items;

            DateTime DateStart = items.Min(a => a.FechaPedido).AddDays(-1);
            DateTime DateEnd = items.Max(a => a.FechaPedido);
            DateTime nextDay = DateEnd.AddDays(1);

            
            var imeis = items
                .Where(a => !string.IsNullOrEmpty(a.IMEI))
                .Select(a => a.IMEI.Trim())
                .Distinct()
                .ToList();

            var costosSerie = _CostoSerieLesPagoRepository
                .FindBy(x => imeis.Contains(x.Serie))
                .Select(x => new
                {
                    x.Serie,
                    x.Costo
                    })
                .ToList()
                .ToDictionary(x => x.Serie, x => x.Costo);

            var brandMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                    { "HONOR_DLC", "HONOR" },
                    { "HONOR", "HONOR" },
                    
                        { "XIAOMI_DLC", "XIAOMI" },
                        { "XIAOMI", "XIAOMI" },

                        { "MOTO_SAFE", "MOTOROLA" }
                    };

            var brandsCatalog = _BrandRepository
                .GetAll()
                .ToDictionary(x => x.Name.ToUpper(), x => x.Id);
    
            var data = _SA_POSItemsLotRepository
                    .FindBy(a =>
                    (a.SA_POSItems.SA_POS.RetailTypeSale.FinancialCompanyData == Model.System.enums.Retail.FinancialCompanies.LessPago ||
                     a.SA_POSItems.SA_POS.RetailTypeSale.FinancialCompanyData == Model.System.enums.Retail.FinancialCompanies.PayJoy ||
                     a.SA_POSItems.SA_POS.RetailTypeSale.FinancialCompanyData == Model.System.enums.Retail.FinancialCompanies.Otros
                     ) &&
                     a.SA_POSItems.SA_POS.Created_Date > DateStart &&
                     a.SA_POSItems.SA_POS.Created_Date < nextDay &&
                     a.SA_POSItems.SA_POS.Cat_CompanyId_FK == CurrentCompanyId
                    )
                    .Select(a => new
                    {
                        IMEI = a.Warehouse_LotItem.NoSerie,
                        Costo = a.Warehouse_LotItem.Warehouse_Lot.UnitCost,
                        BrandId = a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_BrandId_FK
                    })
                    .ToList()
                    .Where(a => !string.IsNullOrEmpty(a.IMEI) && imeis.Any(i => a.IMEI.Contains(i)))
                    .ToList();

            
            var exploded = data
                .Where(x => !string.IsNullOrEmpty(x.IMEI))
                .SelectMany(x => x.IMEI
                    .Split(',')
                    .Select(i => new
                    {
                        IMEI = i.Trim(),
                        x.Costo,
                        x.BrandId
                    }))
                .Where(x => imeis.Contains(x.IMEI)) 
                .ToList();

            
            var dict = exploded
                .GroupBy(x => x.IMEI)
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        Costo = g.First().Costo,
                        BrandId = g.First().BrandId
                    });

            DateTime fechaCorte = new DateTime(2025, 8, 6);

            foreach (var item in items)
            {
                var imei = item.IMEI?.Trim();

                if (!string.IsNullOrEmpty(imei) && dict.TryGetValue(imei, out var val))
                {

                    item.Costo = val.Costo * 1.16m;
                    item.BrandId = val.BrandId;
                    item.EsPOS = true;
                }
                else if (!string.IsNullOrEmpty(imei) && item.FechaPedido < fechaCorte && costosSerie.TryGetValue(imei, out var costoSerie))
                {
                    
                    item.Costo = costoSerie;
                    item.EsPOS = false;

                   
                    if (!string.IsNullOrEmpty(item.MarcaExcel))
                    {
                        var marcaExcel = item.MarcaExcel.ToUpper();

                        var match = brandMap
                            .FirstOrDefault(x => marcaExcel.Contains(x.Key));

                        if (!string.IsNullOrEmpty(match.Key))
                        {
                            var marcaNormalizada = match.Value;

                            var brandMatch = brandsCatalog
                                .FirstOrDefault(x => x.Key.Contains(marcaNormalizada));

                            if (!string.IsNullOrEmpty(brandMatch.Key))
                            {
                                item.BrandId = brandMatch.Value;
                            }
                        }
                    }
                }
                else
                {
                  
                    item.Costo = 8888;
                    item.EsPOS = false;
                }
            }
            return items;
        }
        private void GetViewbags()
        {
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.BranchOffice = _IComboBox.GetWarehouseBytypeBranch(CurrentCompanyId, true, false, null, new List<string> { "2", });
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);

        }

    }
}