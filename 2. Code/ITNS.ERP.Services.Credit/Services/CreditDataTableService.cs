using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services.Credit.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ITNS.ERP.Services.Credit.Services.CreditDataTableService;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface ICreditDataTableService
    {
        List<DataTableWithEmailVM> GetDataTableTransactionsByDay();
        List<DataTableWithEmailVM> GetDataTableReconcileCommissionsByDay();
        List<DataTableWithEmailVM> GetDataTableReconcileCommissionsByDay(ERPContext _context);
        List<DataTableWithEmailVM> GetDataTableReconcileCommissionsByMonthly(ERPContext _context);

    }
    public class CreditDataTableService : ICreditDataTableService
    {
        #region Properties
        private readonly IEntityBaseRepository<CreConvenioComisionTransacciones> _CreConvenioComisionTransaccionesRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;

        protected readonly IUnitOfWork _UnitOfWork;
        #endregion
        public CreditDataTableService(
                IEntityBaseRepository<CreConvenioComisionTransacciones> CreConvenioComisionTransaccionesRepository
              , IEntityBaseRepository<CreParametros> CreParametrosRepository
              , IUnitOfWork unitOfWork)
        {
            _CreConvenioComisionTransaccionesRepository = CreConvenioComisionTransaccionesRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _UnitOfWork = unitOfWork;
        }
        public List<DataTableWithEmailVM> GetDataTableTransactionsByDay()
        {
            try
            {
                var Tipos = new[]
{
                    TipoOperacionConvenioComisiones.PorVentaEquipo,
                    TipoOperacionConvenioComisiones.RecepcionPagoSucursal,
                    TipoOperacionConvenioComisiones.RecepcionPagoFinanciera
                };

                DateTime Fecha = DateTime.Now.Date;
                var baseAddress = _CreParametrosRepository.GetSingle(x => x.Nombre == "WebBaseAddress" && x.Categoria == "Web")?.Valor ?? "";

                var Transactions = _CreConvenioComisionTransaccionesRepository
                    .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) == Fecha.Date
                     && Tipos.Contains(x.TipoOperacion))
                    .AsNoTracking()
                    .GroupBy(x => new {
                        Fecha = DbFunctions.TruncateTime(x.Created_Date),
                        x.Cre_ConvenioId_FK,
                        x.Cre_SocioId_FK
                    })
                    .ToList()
                    .Select(g =>
                    {
                        var firstItem = g.FirstOrDefault();
                        var logoPath = string.IsNullOrEmpty(baseAddress) || firstItem?.Warehouse?.Company == null
                            ? ""
                            : $"{baseAddress}/Files/{firstItem.Warehouse.Company.Id}/LoginConfig/{firstItem.Warehouse.Company.LogoUrl ?? ""}";

                        return new CreConvenioComisionesTransactionsVM
                        {
                            FechaCreacion = g.Key.Fecha.Value,
                            Convenio = firstItem?.Cre_Convenio?.Name ?? "",
                            Socio = firstItem?.Cre_Socio?.Name ?? "",
                            Email = firstItem?.Cre_Socio?.Email ?? "",
                            LogoPath = logoPath,
                            Transacciones = g.OrderBy(x => x.Created_Date).Select(x => new CreConvenioComisionesTransactionVM
                            {
                                FechaCreacion = Utilities.DateFormatViews(x.Created_Date),
                                CreditoId = x.Cre_CreditoId_FK?.ToString() ?? Resource.NA,
                                Marca = x.Marca ?? Resource.NA,
                                Modelo = x.Modelo ?? Resource.NA,
                                IMEI = x.IMEI ?? Resource.NA,
                                VendedorId = x.VendedorId_FK?.ToString() ?? Resource.NA,
                                Vendedor = x.NombreVendedor ?? Resource.NA,
                                PlazoCredito = x.Semanalidades?.ToString() ?? Resource.NA,
                                Credito = x.ProductoCredito ?? Resource.NA,
                                Sucursal = x.Warehouse?.Name ?? "",
                                Transaccion = $"{Utilities.GetDisplayName(x.TipoOperacion)}",
                                TipoOperacion = x.TipoOperacion
                            }).ToList()
                        };
                    })
                    .OrderBy(x => x.FechaCreacion)
                    .ThenBy(x => x.Convenio)
                    .ThenBy(x => x.Socio)
                    .ToList();

                var DataTableWithEmail = CreateDataTablesTransactionsByDay(Transactions);

                return DataTableWithEmail;
            }
            catch (Exception ex)
            {

                return null;
            }

        }

        public List<DataTableWithEmailVM> GetDataTableReconcileCommissionsByDay()
        {
            try
            {

                DateTime Fecha = DateTime.Now.Date;
                var baseAddress = _CreParametrosRepository.GetSingle(x => x.Nombre == "WebBaseAddress" && x.Categoria == "Web")?.Valor ?? "";

                var Comisiones = _CreConvenioComisionTransaccionesRepository
                    .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) == Fecha.Date 
                    && x.TipoOperacion == TipoOperacionConvenioComisiones.PorVentaEquipo
                    && x.TipoOperacion == TipoOperacionConvenioComisiones.RecepcionPagoSucursal
                    && x.TipoOperacion == TipoOperacionConvenioComisiones.RecepcionPagoFinanciera)
                    .AsNoTracking()
                    .GroupBy(x => new {
                        Fecha = DbFunctions.TruncateTime(x.Created_Date),
                        x.Cre_ConvenioId_FK,
                        x.Cre_SocioId_FK
                    })
                    .ToList()
                    .Select(g =>
                    {
                        var firstItem = g.FirstOrDefault();
                        var logoPath = string.IsNullOrEmpty(baseAddress) || firstItem?.Warehouse?.Company == null
                            ? ""
                            : $"{baseAddress}/Files/{firstItem.Warehouse.Company.Id}/LoginConfig/{firstItem.Warehouse.Company.LogoUrl ?? ""}";

                        return new CreConvenioComisionesConciliarVM
                        {
                            FechaCreacion = g.Key.Fecha.Value,
                            Convenio = firstItem?.Cre_Convenio?.Name ?? "",
                            Socio = firstItem?.Cre_Socio?.Name ?? "",
                            Email = firstItem?.Cre_Socio?.Email ?? "",
                            LogoPath = logoPath,
                            Comisiones = g.OrderBy(x => x.Created_Date).Select(x => new CreConvenioComisionConciliarVM
                            {
                                FechaCreacion = Utilities.DateFormatViews(x.Created_Date),
                                CreditoId = x.Cre_CreditoId_FK?.ToString() ?? Resource.NA,
                                Marca = x.Marca ?? Resource.NA,
                                Modelo = x.Modelo ?? Resource.NA,
                                IMEI = x.IMEI ?? Resource.NA,
                                VendedorId = x.VendedorId_FK?.ToString() ?? Resource.NA,
                                Vendedor = x.NombreVendedor ?? Resource.NA,
                                PlazoCredito = x.Semanalidades?.ToString() ?? Resource.NA,
                                Credito = x.ProductoCredito ?? Resource.NA,
                                Pago = x.TipoEvento == TipoEventoConvenioComisiones.PagoComision ? x.MontoOperado.ToString("C") : "",
                                Cobro = x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio ? x.MontoOperado.ToString("C") : "",
                                Comision = $"{Resource.Commition}: {Utilities.GetDisplayName(x.TipoOperacion)}",
                                Sucursal = x.Warehouse?.Name ?? ""
                            }).ToList()
                        };
                    })
                    .OrderBy(x => x.FechaCreacion)
                    .ThenBy(x => x.Convenio)
                    .ThenBy(x => x.Socio)
                    .ToList();

                var DataTableWithEmail = CreateDataTablesReconcileCommissionsByDay(Comisiones);

                return DataTableWithEmail;
            }
            catch (Exception ex)
            {

                return null;
            }

        }

        public List<DataTableWithEmailVM> GetDataTableReconcileCommissionsByDay(ERPContext _context)
        {
            try
            {

                DateTime Fecha = DateTime.Now.Date;

                var baseAddress = _context.CreParametros
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Nombre == "WebBaseAddress" && x.Categoria == "Web")?.Valor ?? "";

                var Comisiones = _context.Cre_ConvenioComisionTransacciones
                    .Where(x => DbFunctions.TruncateTime(x.Created_Date) == Fecha.Date)
                    .AsNoTracking()
                    .GroupBy(x => new {
                        Fecha = DbFunctions.TruncateTime(x.Created_Date),
                        x.Cre_ConvenioId_FK,
                        x.Cre_SocioId_FK
                    })
                    .ToList() 
                    .Select(g =>
                    {
                        var firstItem = g.FirstOrDefault();
                        var logoPath = string.IsNullOrEmpty(baseAddress) || firstItem?.Warehouse?.Company == null
                            ? ""
                            : $"{baseAddress}/Files/{firstItem.Warehouse.Company.Id}/LoginConfig/{firstItem.Warehouse.Company.LogoUrl ?? ""}";

                        return new CreConvenioComisionesConciliarVM
                        {
                            FechaCreacion = g.Key.Fecha.Value,
                            Convenio = firstItem?.Cre_Convenio?.Name ?? "",
                            Socio = firstItem?.Cre_Socio?.Name ?? "",
                            Email = firstItem?.Cre_Socio?.Email ?? "",
                            LogoPath = logoPath,
                            Pago = g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.PagoComision).Sum(x => x.MontoOperado).ToString("C"),
                            Cobro = g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio).Sum(x => x.MontoOperado).ToString("C"),
                            Balance = (
                                g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio).Sum(x => x.MontoOperado)
                                - g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.PagoComision).Sum(x => x.MontoOperado)
                            ).ToString("C"),
                            Comisiones = g.OrderBy(x=>x.Created_Date).Select(x => new CreConvenioComisionConciliarVM
                            {
                                FechaCreacion = Utilities.DateFormatViews(x.Created_Date),
                                CreditoId = x.Cre_CreditoId_FK?.ToString() ?? Resource.NA,
                                Marca = x.Marca ?? Resource.NA,
                                Modelo = x.Modelo ?? Resource.NA,
                                IMEI = x.IMEI ?? Resource.NA,
                                VendedorId = x.VendedorId_FK?.ToString() ?? Resource.NA,
                                Vendedor = x.NombreVendedor ?? Resource.NA,
                                PlazoCredito = x.Semanalidades?.ToString() ?? Resource.NA,
                                Credito = x.ProductoCredito ?? Resource.NA,
                                Pago = x.TipoEvento == TipoEventoConvenioComisiones.PagoComision ? x.MontoOperado.ToString("C") : "",
                                Cobro = x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio ? x.MontoOperado.ToString("C") : "",
                                Comision = $"{Resource.Commition}: {Utilities.GetDisplayName(x.TipoOperacion)}",
                                Sucursal = x.Warehouse?.Name ?? ""
                            }).ToList()
                        };
                    })
                    .OrderBy(x => x.FechaCreacion)
                    .ThenBy(x => x.Convenio)
                    .ThenBy(x => x.Socio)
                    .ToList();


                //var Comisiones = _context.Cre_ConvenioComisionTransacciones
                //    .Where(x => !x.Conciliado && DbFunctions.TruncateTime(x.Created_Date) == Fecha.Date)
                //    .AsNoTracking()
                //    .ToList()
                //    .GroupBy(x => new { Fecha = x.Created_Date.Date, x.Cre_ConvenioId_FK, x.Cre_SocioId_FK })
                //    .Select(g =>
                //    {
                //        var firstItem = g.FirstOrDefault();
                //        var baseAddress = _context.CreParametros.FirstOrDefault(x => x.Nombre == "WebBaseAddress" && x.Categoria == "Web")?.Valor ?? "";
                //        var logoPath = string.IsNullOrEmpty(baseAddress) || firstItem?.Warehouse?.Company == null
                //            ? ""
                //            : $"{baseAddress}/Files/{firstItem.Warehouse.Company.Id}/LoginConfig/{firstItem.Warehouse.Company.LogoUrl ?? ""}";


                //        return new CreConvenioComisionesConciliarVM
                //        {
                //            FechaCreacion = g.Key.Fecha.ToString("dd/MM/yyyy"),
                //            Convenio = firstItem.Cre_Convenio.Name,
                //            Socio = firstItem.Cre_Socio.Name,
                //            Email = firstItem.Cre_Socio.Email,
                //            LogoPath = logoPath,
                //            Pago = g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.PagoComision).Sum(x => x.MontoOperado).ToString("C"),
                //            Cobro = g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio).Sum(x => x.MontoOperado).ToString("C"),
                //            Balance = (
                //                g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio).Sum(x => x.MontoOperado)
                //                - g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.PagoComision).Sum(x => x.MontoOperado)
                //            ).ToString("C"),
                //            Comisiones = g.Select(x => new CreConvenioComisionConciliarVM
                //            {
                //                FechaCreacion = Utilities.DateFormatViews(x.Created_Date),
                //                CreditoId = x.Cre_CreditoId_FK.HasValue ? x.Cre_CreditoId_FK.ToString() : Resource.NA,
                //                Marca = x.Marca ?? Resource.NA,
                //                Modelo = x.Modelo ?? Resource.NA,
                //                IMEI = x.IMEI ?? Resource.NA,
                //                VendedorId = x.VendedorId_FK.HasValue ? x.VendedorId_FK.ToString() : Resource.NA,
                //                Vendedor = x.NombreVendedor ?? Resource.NA,
                //                PlazoCredito = x.Semanalidades.HasValue ? x.Semanalidades.ToString() : Resource.NA,
                //                Credito = x.ProductoCredito ?? Resource.NA,
                //                Pago = (x.TipoEvento == TipoEventoConvenioComisiones.PagoComision) ? x.MontoOperado.ToString("C") : "",
                //                Cobro = (x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio) ? x.MontoOperado.ToString("C") : "",
                //                Comision = $"{Resource.Commition}: {Utilities.GetDisplayName(x.TipoOperacion)}",
                //                Sucursal = x.Warehouse.Name
                //            }).ToList()
                //        };
                //    })
                //    .OrderBy(x => DateTime.Parse(x.FechaCreacion))
                //    .ThenBy(x => x.Convenio)
                //    .ThenBy(x => x.Socio)
                //    .ToList();
                var DataTableWithEmail = CreateDataTablesReconcileCommissionsByDay(Comisiones);

                return DataTableWithEmail;
            }
            catch (Exception ex)
            {

                return null;
            }

        }

        public List<DataTableWithEmailVM> GetDataTableReconcileCommissionsByMonthly(ERPContext _context)
        {
            try
            {

                DateTime Fecha = DateTime.Now.Date;
                DateTime FechaIni = new DateTime(Fecha.Year, Fecha.Month, 1).AddMonths(-1);
                DateTime FechaFinn = new DateTime(Fecha.Year, Fecha.Month, 1).AddDays(-1);

                var baseAddress = _context.CreParametros
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Nombre == "WebBaseAddress" && x.Categoria == "Web")?.Valor ?? "";

                var Comisiones = _context.Cre_ConvenioComisionTransacciones
                    .Where(x => DbFunctions.TruncateTime(x.Created_Date) >= FechaIni
                        && DbFunctions.TruncateTime(x.Created_Date) <= FechaFinn)
                    .AsNoTracking()
                    .GroupBy(x => new {
                        Año = x.Created_Date.Year,
                        Mes = x.Created_Date.Month,
                        x.Cre_ConvenioId_FK,
                        x.Cre_SocioId_FK
                    })
                    .ToList()
                    .Select(g =>
                    {
                        var firstItem = g.FirstOrDefault();
                        var logoPath = string.IsNullOrEmpty(baseAddress) || firstItem?.Warehouse?.Company == null
                            ? ""
                            : $"{baseAddress}/Files/{firstItem.Warehouse.Company.Id}/LoginConfig/{firstItem.Warehouse.Company.LogoUrl ?? ""}";
                        var NoConciliadas = g.Where(x => !x.Conciliado);

                        return new CreConvenioComisionesConciliarVM
                        {
                            FechaCreacion = FechaIni,
                            Convenio = firstItem?.Cre_Convenio?.Name ?? "",
                            Socio = firstItem?.Cre_Socio?.Name ?? "",
                            Email = firstItem?.Cre_Socio?.Email ?? "",
                            LogoPath = logoPath,
                            Pago = g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.PagoComision).Sum(x => x.MontoOperado).ToString("C"),
                            PagoPendiente = NoConciliadas.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.PagoComision).Sum(x => x.MontoOperado).ToString("C"),
                            Cobro = g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio).Sum(x => x.MontoOperado).ToString("C"),
                            CobroPendiente = NoConciliadas.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio).Sum(x => x.MontoOperado).ToString("C"),
                            Balance = (
                                g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio).Sum(x => x.MontoOperado)
                                - g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.PagoComision).Sum(x => x.MontoOperado)
                            ).ToString("C"),
                            BalancePendiente = (
                                NoConciliadas.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio).Sum(x => x.MontoOperado)
                                - NoConciliadas.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.PagoComision).Sum(x => x.MontoOperado)
                            ).ToString("C"),
                            Comisiones = g.OrderBy(x=>x.Created_Date).Select(x => new CreConvenioComisionConciliarVM
                            {
                                FechaCreacion = Utilities.DateFormatViews(x.Created_Date),
                                CreditoId = x.Cre_CreditoId_FK?.ToString() ?? Resource.NA,
                                Marca = x.Marca ?? Resource.NA,
                                Modelo = x.Modelo ?? Resource.NA,
                                IMEI = x.IMEI ?? Resource.NA,
                                VendedorId = x.VendedorId_FK?.ToString() ?? Resource.NA,
                                Vendedor = x.NombreVendedor ?? Resource.NA,
                                PlazoCredito = x.Semanalidades?.ToString() ?? Resource.NA,
                                Credito = x.ProductoCredito ?? Resource.NA,
                                Pago = x.TipoEvento == TipoEventoConvenioComisiones.PagoComision ? x.MontoOperado.ToString("C") : "",
                                Cobro = x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio ? x.MontoOperado.ToString("C") : "",
                                Comision = $"{Resource.Commition}: {Utilities.GetDisplayName(x.TipoOperacion)}",
                                Sucursal = x.Warehouse?.Name ?? ""
                            }).ToList()
                        };
                    })
                    .OrderBy(x => x.FechaCreacion)
                    .ThenBy(x => x.Convenio)
                    .ThenBy(x => x.Socio)
                    .ToList();

                var DataTableWithEmail = CreateDataTablesReconcileCommissionsByMonthly(Comisiones);

                return DataTableWithEmail;
            }
            catch (Exception ex)
            {

                return null;
            }

        }


        private List<DataTableWithEmailVM> CreateDataTablesReconcileCommissionsByDay(List<CreConvenioComisionesConciliarVM> comisiones)
        {
            var result = new List<DataTableWithEmailVM>();

            foreach (var item in comisiones)
            {
                DataTable dt = new DataTable("Comisiones");

                dt.Columns.Add(Resource.CreatedDate, typeof(string));
                dt.Columns.Add(Resource.BranchOffice, typeof(string));
                dt.Columns.Add($"#{Resource.Credit}", typeof(string));
                dt.Columns.Add(Resource.Commition, typeof(string));
                dt.Columns.Add(Resource.Brand, typeof(string));
                dt.Columns.Add(Resource.Model, typeof(string));
                dt.Columns.Add(Resource.IMEI, typeof(string));
                dt.Columns.Add($"#{Resource.Agent}", typeof(string));
                dt.Columns.Add(Resource.Agent, typeof(string));
                dt.Columns.Add(Resource.CreditTermInWeeks, typeof(string));
                dt.Columns.Add(Resource.Credit, typeof(string));
                dt.Columns.Add($"{Resource.Payment}\n({item.Pago})", typeof(string));
                dt.Columns.Add($"{Resource.Pay}\n({item.Cobro})", typeof(string));
                foreach (var com in item.Comisiones)
                {
                    dt.Rows.Add(
                        com.FechaCreacion,
                        com.Sucursal,
                        com.CreditoId,
                        com.Comision,
                        com.Marca,
                        com.Modelo,
                        com.IMEI,
                        com.VendedorId,
                        com.Vendedor,
                        com.PlazoCredito,
                        com.Credito
                    );
                }


                var info = new Dictionary<string, string>
                {
                    { Resource.Agreement, item.Convenio },
                    { Resource.Partner, item.Socio},
                };

                var dataTableWithEmail = new DataTableWithEmailVM
                {
                    Name = item.Socio,
                    Email = item.Email,
                    LogoPath = item.LogoPath,
                    DataTable = dt,
                    Info = info,
                };

                
                result.Add(dataTableWithEmail);
            }

            return result;
        }
        private List<DataTableWithEmailVM> CreateDataTablesTransactionsByDay(List<CreConvenioComisionesTransactionsVM> Transacciones)
        {
            var result = new List<DataTableWithEmailVM>();

            foreach (var Excel in Transacciones)
            {
             
                var info = new Dictionary<string, string>
                {
                    { Resource.Agreement, Excel.Convenio },
                    { Resource.Partner, Excel.Socio},
                };
                var worksheets = new List<WorksheetDataTableVM>();

                #region DataTable Sales
              
                DataTable dtSales = new DataTable(Resource.Sales);

                dtSales.Columns.Add(Resource.CreatedDate, typeof(string));
                dtSales.Columns.Add(Resource.BranchOffice, typeof(string));
                dtSales.Columns.Add($"#{Resource.Credit}", typeof(string));
                dtSales.Columns.Add(Resource.Transaction2, typeof(string));
                dtSales.Columns.Add(Resource.Brand, typeof(string));
                dtSales.Columns.Add(Resource.Model, typeof(string));
                dtSales.Columns.Add(Resource.IMEI, typeof(string));
                dtSales.Columns.Add($"#{Resource.Agent}", typeof(string));
                dtSales.Columns.Add(Resource.Agent, typeof(string));
                dtSales.Columns.Add(Resource.CreditTermInWeeks, typeof(string));
                dtSales.Columns.Add(Resource.Credit, typeof(string));

                #endregion

                #region DataTable Payments
                DataTable dtPayments = new DataTable(Resource.Payments);

                dtPayments.Columns.Add(Resource.CreatedDate, typeof(string));
                dtPayments.Columns.Add(Resource.BranchOffice, typeof(string));
                dtPayments.Columns.Add($"#{Resource.Credit}", typeof(string));
                dtPayments.Columns.Add(Resource.Transaction2, typeof(string));
                dtPayments.Columns.Add(Resource.Brand, typeof(string));
                dtPayments.Columns.Add(Resource.Model, typeof(string));
                dtPayments.Columns.Add(Resource.IMEI, typeof(string));
                dtPayments.Columns.Add($"#{Resource.Agent}", typeof(string));
                dtPayments.Columns.Add(Resource.Agent, typeof(string));
                dtPayments.Columns.Add(Resource.CreditTermInWeeks, typeof(string));
                dtPayments.Columns.Add(Resource.Credit, typeof(string));

                #endregion

                foreach (var Worksheet in Excel.Transacciones)
                {
                    if (Worksheet.TipoOperacion ==TipoOperacionConvenioComisiones.PorVentaEquipo )
                    {
                        dtSales.Rows.Add(
                            Worksheet.FechaCreacion,
                            Worksheet.Sucursal,
                            Worksheet.CreditoId,
                            Worksheet.Transaccion,
                            Worksheet.Marca,
                            Worksheet.Modelo,
                            Worksheet.IMEI,
                            Worksheet.VendedorId,
                            Worksheet.Vendedor,
                            Worksheet.PlazoCredito,
                            Worksheet.Credito
                        );
                    }
                    else
                    {
                        dtPayments.Rows.Add(
                        Worksheet.FechaCreacion,
                        Worksheet.Sucursal,
                        Worksheet.CreditoId,
                        Worksheet.Transaccion,
                        Worksheet.Marca,
                        Worksheet.Modelo,
                        Worksheet.IMEI,
                        Worksheet.VendedorId,
                        Worksheet.Vendedor,
                        Worksheet.PlazoCredito,
                        Worksheet.Credito
                    );
                    }
                }

                worksheets.Add(new WorksheetDataTableVM
                {
                    Name = Resource.Sales,
                    DataTable = dtSales
                });

                worksheets.Add(new WorksheetDataTableVM
                {
                    Name = Resource.Payments,
                    DataTable = dtPayments
                });


                var dataTableWithEmail = new DataTableWithEmailVM
                {
                    Name = Excel.Socio,
                    Email = Excel.Email,
                    LogoPath = Excel.LogoPath,
                    Worksheet = worksheets,
                    Info = info,
                };


                result.Add(dataTableWithEmail);
            }

            return result;
        }


        private List<DataTableWithEmailVM> CreateDataTablesReconcileCommissionsByMonthly(List<CreConvenioComisionesConciliarVM> comisiones)
        {
            var result = new List<DataTableWithEmailVM>();

            foreach (var item in comisiones)
            {

                DataTable dt = new DataTable("Comisiones");

                var info = new Dictionary<string, string>
                {
                    { Resource.Agreement, item.Convenio },
                    { Resource.Partner, item.Socio},
                    { "empty1",""},
                    { Resource.Balance, item.Balance },
                    { "empty2",""},
                    { $"{Resource.Payment} {Resource.Pending2}", item.PagoPendiente},
                    { $"{Resource.Pay} {Resource.Pending2}", item.CobroPendiente },
                    { $"{Resource.Balance} {Resource.Pending2}", item.BalancePendiente },
                };

                var dataTableWithEmail = new DataTableWithEmailVM
                {
                    Name = item.Socio,
                    Email = item.Email,
                    LogoPath = item.LogoPath,
                    DataTable = dt,
                    Info = info,
                };


                dt.Columns.Add(Resource.CreatedDate, typeof(string));
                dt.Columns.Add(Resource.BranchOffice, typeof(string));
                dt.Columns.Add($"#{Resource.Credit}", typeof(string));
                dt.Columns.Add(Resource.Commition, typeof(string));
                dt.Columns.Add(Resource.Brand, typeof(string));
                dt.Columns.Add(Resource.Model, typeof(string));
                dt.Columns.Add(Resource.IMEI, typeof(string));
                dt.Columns.Add($"#{Resource.Agent}", typeof(string));
                dt.Columns.Add(Resource.Agent, typeof(string));
                dt.Columns.Add(Resource.CreditTermInWeeks, typeof(string));
                dt.Columns.Add(Resource.Credit, typeof(string));
                dt.Columns.Add($"{Resource.Payment}\n({item.Pago})", typeof(string));
                dt.Columns.Add($"{Resource.Pay}\n({item.Cobro})", typeof(string));

                foreach (var com in item.Comisiones)
                {
                    dt.Rows.Add(
                        com.FechaCreacion,
                        com.Sucursal,
                        com.CreditoId,
                        com.Comision,
                        com.Marca,
                        com.Modelo,
                        com.IMEI,
                        com.VendedorId,
                        com.Vendedor,
                        com.PlazoCredito,
                        com.Credito,
                        com.Pago,
                        com.Cobro
                    );
                }




                result.Add(dataTableWithEmail);
            }

            return result;
        }

        public class CreConvenioComisionesTransactionsVM
        {
            public DateTime FechaCreacion { get; set; }
            public string Convenio { get; set; }
            public string Socio { get; set; }
            public string Email { get; set; }
            public string LogoPath { get; set; }
            public List<CreConvenioComisionesTransactionVM> Transacciones { get; set; }
            public CreConvenioComisionesTransactionsVM() { }
        }
        public class CreConvenioComisionesTransactionVM
        {
            public string FechaCreacion { get; set; }
            public string CreditoId { get; set; }
            public string Marca { get; set; }
            public string Modelo { get; set; }
            public string IMEI { get; set; }
            public string VendedorId { get; set; }
            public string Vendedor { get; set; }
            public string PlazoCredito { get; set; }
            public string Credito { get; set; }
            public string Transaccion { get; set; }
            public string Sucursal { get; set; }
            public TipoOperacionConvenioComisiones TipoOperacion { get; set; }
        }

        public class CreConvenioComisionesConciliarVM
        {
            public DateTime FechaCreacion { get; set; }
            public string Convenio { get; set; }
            public string Socio { get; set; }
            public string Pago { get; set; }
            public string Cobro { get; set; }
            public string PagoPendiente { get; set; }
            public string CobroPendiente { get; set; }
            public string Balance { get; set; }
            public string BalancePendiente { get; set; }

            public string Email { get; set; }
            public string LogoPath { get; set; }
            public List<CreConvenioComisionConciliarVM> Comisiones { get; set; }
            public CreConvenioComisionesConciliarVM() { }
        }
        public class CreConvenioComisionConciliarVM
        {
            public string FechaCreacion { get; set; }
            public string CreditoId { get;set; }
            public string Marca { get; set; }
            public string Modelo { get; set; }
            public string IMEI { get; set; }
            public string VendedorId { get; set; }
            public string Vendedor { get; set; }
            public string PlazoCredito { get; set; }
            public string Credito { get; set; }

            public string Sucursal { get; set; }
            public string Cobro { get; set; }
            public string Pago { get; set; }
            public string Comision{ get; set; }
        }
        public class DataTableWithEmailVM
        {
            public string Name { get; set; }
            public string Email { get; set; }
            public string LogoPath { get; set; }
            public DataTable DataTable { get; set; }
            public List<WorksheetDataTableVM> Worksheet { get; set; }
            public Dictionary<string,string> Info { get; set; }
        }
        public class WorksheetDataTableVM
        {
            public string Name { get; set; }
            public DataTable DataTable  { get; set; }
        }
    }
    
}
