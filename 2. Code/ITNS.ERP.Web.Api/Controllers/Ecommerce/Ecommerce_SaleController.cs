using ITNS.ERP.Data.Extensions.Sales.POS;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.Api.Helpers;
using ITNS.ERP.Web.Api.ViewModels;
using ITNS.ERP.Web.Api.ViewModels.Sale;
using ITNS.ERP.Web.Api.ViewModels.Sale.Ecommerce;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Transactions;
using System.Web.Http;
using System.Configuration;
using System.Data;
using ITNS.ERP.Model.System.enums.Catalogs;
using System.Globalization;
using System.IO;

namespace ITNS.ERP.Web.Api.Controllers.Ecommerce
{
    [Authorize]
    public class Ecommerce_SaleController : BaseAPIController
    {
        private readonly string _connectionString =
                ConfigurationManager.ConnectionStrings["ERPConnection"].ConnectionString;

        #region Properties
        private readonly IEntityBaseRepository<BranchSalesWeb> _BranchSalesWebRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<RetailTypeSale> _RetailTypeSaleRepository;
        private readonly IEntityBaseRepository<RetailPaymentMethod> _RetailPaymentMethodRepository;
        private readonly IEntityBaseRepository<SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItemsRepository;
        private readonly IEntityBaseRepository<SA_POSItemsLot> _SA_POSItemsLotRepository;
        private readonly IEntityBaseRepository<SA_POSPaymentsMethod> _SA_POSPaymentsMethodRepository;
        private readonly IEntityBaseRepository<Article> _ItemsRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<SA_POSLocation> _SA_POSLocationRepository;
        private readonly IEntityBaseRepository<ArticleTypeProduct> _ArticleTypeProductRepository;
        private readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public Ecommerce_SaleController(
            IEntityBaseRepository<BranchSalesWeb> BranchSalesWebRepository,
            IEntityBaseRepository<Warehouse> WarehouseRepository,
            IEntityBaseRepository<RetailTypeSale> RetailTypeSaleRepository,
            IEntityBaseRepository<RetailPaymentMethod> RetailPaymentMethodRepository,
            IEntityBaseRepository<SA_POS> SA_POSRepository,
            IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository,
            IEntityBaseRepository<SA_POSItemsLot> SA_POSItemsLotRepository,
            IEntityBaseRepository<SA_POSPaymentsMethod> SA_POSPaymentsMethodRepository,
            IEntityBaseRepository<Article> ItemsRepository,
            IEntityBaseRepository<WarehouseItem> WarehouseItemRepository,
            IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository,
            IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository,
            IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository,
            IEntityBaseRepository<Customer> CustomerRepository,
            IEntityBaseRepository<Company> CompanyRepository,
             IEntityBaseRepository<SA_POSLocation> SA_POSLocationRepository,
             IEntityBaseRepository<ArticleTypeProduct> ArticleTypeProductRepository,
            IComboBox IComboBox,
            IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _IComboBox = IComboBox;
            _BranchSalesWebRepository = BranchSalesWebRepository;
            _WarehouseRepository = WarehouseRepository;
            _RetailTypeSaleRepository = RetailTypeSaleRepository;
            _RetailPaymentMethodRepository = RetailPaymentMethodRepository;
            _SA_POSRepository = SA_POSRepository;
            _SA_POSItemsRepository = SA_POSItemsRepository;
            _SA_POSItemsLotRepository = SA_POSItemsLotRepository;
            _SA_POSPaymentsMethodRepository = SA_POSPaymentsMethodRepository;
            _ItemsRepository = ItemsRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _CustomerRepository = CustomerRepository;
            _CompanyRepository = CompanyRepository;
            _SA_POSLocationRepository = SA_POSLocationRepository;
            _ArticleTypeProductRepository = ArticleTypeProductRepository;
        }
        #endregion


        /// <summary>
        /// Crea un una nueva venta para POS
        /// </summary>
        /// <remarks>
        /// </remarks>
        /// <param name="vm">Objeto a crear en la BD.</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="201">Created. Objeto correctamente creado en la BD.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>

        [HttpPost]
        [Route("api/ecommerce/sale/create")]
        public HttpResponseMessage Create(POSVM vm)
        {
            var warehouseId_Online = _CompanyRepository
                .GetSingle(x => x.Id == CurrentCompanyId)
                .CompanyConfigPOS.WHS_WarehouseIdOnline_FK;
            string logPath = "";
            string log = "";
            string erroresTexto = "";
            if (warehouseId_Online == null)
            {
                 log = vm.TransacctionId + " ; " + vm.TrackinNumber + " ; "
                              + CurrentUserId + " ; "
                              + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                              + "EcommerceSale ; ERROR ; No existe WHS_WarehouseIdOnline configurado en CompanyConfigPOS ";

                 logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                Utilities.SaveLogger(log, logPath, "EcommerceSale");

                return Request.CreateResponse(
                    HttpStatusCode.InternalServerError,
                    "No existe WHS_WarehouseIdOnline configurado en CompanyConfigPOS"
                );
            }

            if (vm == null || vm.Items == null || !vm.Items.Any())
            {
                 log = vm.TransacctionId + " ; " + vm.TrackinNumber + " ; "
                              + CurrentUserId + " ; "
                              + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                              + "EcommerceSale ; ERROR ; La venta no trae articulos ";

                 logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                Utilities.SaveLogger(log, logPath, "EcommerceSale");
                return Request.CreateResponse(HttpStatusCode.BadRequest, "No hay artículos");
            }
                

            if (vm?.Latitud == null || vm?.Longitud == null)
            {
                 log = vm.TransacctionId + " ; " + vm.TrackinNumber + " ; "
                              + CurrentUserId + " ; "
                              + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                              + "EcommerceSale ; ERROR ; Geolocalización inválida ";

                 logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                Utilities.SaveLogger(log, logPath, "EcommerceSale");
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Geolocalización inválida");
            }
                

            if (vm?.TrackinNumber == null)
            {
                 log = vm.TransacctionId + " ; " + vm.TrackinNumber + " ; "
                             + CurrentUserId + " ; "
                             + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                             + "EcommerceSale ; ERROR ; Número de guía requerido ";

                 logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                Utilities.SaveLogger(log, logPath, "EcommerceSale");
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Número de guía requerido");

            }
                

            var result = new List<WarehouseDistanceVM>();
            // 1 ids del request
            var vmItemIds = vm.Items
                .Select(i => (int)i.ItemId)
                .ToList();


            // 2servicios flet)
            var itemsServicios = _ArticleTypeProductRepository
                .FindBy(x => vmItemIds.Contains(x.Cat_ArticleId_FK)
                         && x.Sys_TypeProductId_FK == 4)
                .Select(x => x.Cat_ArticleId_FK)
                .ToList();


            // articulos con inventario
            var itemsInventario = vm.Items
                .Where(x => !itemsServicios.Contains((int)x.ItemId))
                .ToList();


            // 4ids inventario
            var itemsInventarioIds = itemsInventario
                .Select(x => (int)x.ItemId)
                .ToList();

            using (var cn = new SqlConnection(_connectionString))
            using (var cmd = cn.CreateCommand())
            {





            
                var itemsSql = string.Join(Environment.NewLine,
                    itemsInventario.Select(i =>
                        $"INSERT INTO @Items VALUES ({i.ItemId}, {i.Quantity});"));


                cmd.CommandText = $@"
            DECLARE @Items TABLE (
                Cat_ArticleId INT,
                QtyRequired DECIMAL(18,6)
            );

            {itemsSql}

            WITH Distances AS (
                SELECT
                    W.Id AS WarehouseId,
                    W.Name AS WarehouseName,
                    W.Cat_BranchTypeId_FK,
                    W.Latitud,
                    W.Longitud,
                    6371.0 * ACOS(
                        COS(RADIANS(@Lat))
                        * COS(RADIANS(CAST(W.Latitud AS DECIMAL(9,6))))
                        * COS(RADIANS(CAST(W.Longitud AS DECIMAL(9,6))) - RADIANS(@Lng))
                        + SIN(RADIANS(@Lat))
                        * SIN(RADIANS(CAST(W.Latitud AS DECIMAL(9,6))))
                    ) AS DistanciaKm
                FROM Tb_WHS_Warehouse W
                WHERE
                    W.Cat_BranchTypeId_FK IN (7,8)
                    AND ISNULL(W.Cat_DivisionId_FK,0) <> 7
                    AND ISNUMERIC(W.Latitud) = 1
                    AND ISNUMERIC(W.Longitud) = 1
                    AND W.Latitud <> '0'
                    AND W.Longitud <> '0'
            ),
            Ordered AS (
                SELECT *,
                       ROW_NUMBER() OVER (ORDER BY DistanciaKm) AS RN
                FROM Distances
            ),

            --  CORTE SOLO EN REY ECOMMERCE
            CutPoint AS (
                SELECT RN AS RN_STOP
                FROM Ordered
                WHERE WarehouseId = @WarehouseOnline
            ),

            StockByWarehouse AS (
                SELECT
                    WI.WHS_WarehouseId_FK AS WarehouseId,
                    WI.Cat_ArticleId_FK,
                    SUM(WLI.CurrentQuantity) AS TotalStock
                FROM Tb_WHS_WarehouseItem WI
                INNER JOIN Tb_WHS_Warehouse_Lot WL
                    ON WL.WHS_WarehouseItemId_FK = WI.Id
                INNER JOIN Tb_WHS_Warehouse_LotItem WLI
                    ON WLI.WHS_WarehouseLotId_FK = WL.Id
                WHERE
                    WI.Active = 1
                    AND WLI.CurrentQuantity > 0
                GROUP BY
                    WI.WHS_WarehouseId_FK,
                    WI.Cat_ArticleId_FK
            ),

            WarehousesThatFulfill AS (
                SELECT DISTINCT O.WarehouseId
                FROM Ordered O
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM @Items I
                    LEFT JOIN StockByWarehouse S
                        ON S.WarehouseId = O.WarehouseId
                        AND S.Cat_ArticleId_FK = I.Cat_ArticleId
                    WHERE ISNULL(S.TotalStock, 0) < I.QtyRequired
                )
            )

            SELECT
                O.WarehouseId,
                O.WarehouseName,
                O.Latitud,
                O.Longitud,
                O.DistanciaKm,
                O.Cat_BranchTypeId_FK,
                CASE 
                    WHEN F.WarehouseId IS NOT NULL THEN 1 
                    ELSE 0 
                END AS CumpleStock
            FROM Ordered O
            CROSS JOIN CutPoint C
            LEFT JOIN WarehousesThatFulfill F
                ON F.WarehouseId = O.WarehouseId
            WHERE
                O.RN <= C.RN_STOP
            ORDER BY
                O.RN;
            ";

                cmd.Parameters.Add("@Lat", SqlDbType.Decimal).Value = vm.Latitud;
                cmd.Parameters.Add("@Lng", SqlDbType.Decimal).Value = vm.Longitud;
                cmd.Parameters.Add("@WarehouseOnline", SqlDbType.Int).Value = warehouseId_Online;

                cn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        result.Add(new WarehouseDistanceVM
                        {
                            WarehouseId = dr.GetInt32(0),
                            WarehouseName = dr.GetString(1),
                            Latitud = dr.GetString(2),
                            Longitud = dr.GetString(3),
                            DistanciaKm = Math.Round(dr.GetDouble(4), 2),
                            CumpleStock = dr.GetInt32(6) == 1
                        });
                    }
                }
            }
            var selectedWarehouse = result.FirstOrDefault(x => x.CumpleStock);
            if (selectedWarehouse == null)
            {
                 log = vm.TransacctionId + " ; " + vm.TrackinNumber + " ; "
                             + CurrentUserId + " ; "
                             + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                             + "EcommerceSale ; ERROR ; Sin stock en ninguna sucursal ";

                 logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                Utilities.SaveLogger(log, logPath, "EcommerceSale");
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Sin stock en ninguna sucursal");
            }
                

            //return Request.CreateResponse(HttpStatusCode.OK, result);

            try
            {
             
                if (!ModelState.IsValid)
                {


                    var errors = ModelState.Where(o => o.Value.Errors.Count != 0).SelectMany(o => o.Value.Errors, (a, b) => new { a.Key, Error = b }).Select(o => new ServiceError
                    {
                        Target = o.Key,
                        Message = !string.IsNullOrWhiteSpace(o.Error.ErrorMessage) ? o.Error.ErrorMessage : o.Error.Exception?.Message
                    }).ToArray();

                     erroresTexto = string.Join(" | ", errors.Select(e => $"{e.Target}: {e.Message}"));

                     log = vm.TransacctionId + " ; "
                               + vm.TrackinNumber + " ; "
                               + CurrentUserId + " ; "
                               + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                               + "EcommerceSale ; ERROR ; ModelState inválido: " + erroresTexto;

                     logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                    Utilities.SaveLogger(log, logPath, "EcommerceSale");

                    return Request.CreateResponse(HttpStatusCode.BadRequest, new ServiceError { Message = "Bad request", Errors = errors });

                }
                RetailTypeSale DataTypeSale = null;

                if (_SA_POSRepository.FindBy(a => a.ReferenceId == vm.TransacctionId).Any())
                {
                    ModelState.AddModelError("ReferenceId", "Esta transaccion ya se ha procesado anteriormente");
                }
                #region Validaciones hacia DB



                var DataWarehouse = _WarehouseRepository.GetSingle(x => x.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                      x.Id == selectedWarehouse.WarehouseId &&
                                                                      x.Active);
                if (DataWarehouse == null)
                {
                     log = vm.TransacctionId + " ; " + vm.TrackinNumber + " ; "
                             + CurrentUserId + " ; "
                             + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                             + "EcommerceSale ; ERROR ; No fue posible localizar la sucursal indicada ";

                     logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                    Utilities.SaveLogger(log, logPath, "EcommerceSale");

                    ModelState.AddModelError($"BranchOffice_Code", $"No fue posible localizar la sucursal indicada");
                    goto returInvalidation;
                }

                //if (!DataWarehouse.BranchSalesWeb.Any())
                //{
                //    ModelState.AddModelError("BranchOffice_Code", "Esta sucursal no esta habilitada para realizar ventas en el ecommerce");
                //    goto returInvalidation;
                //}


                DataTypeSale = _RetailTypeSaleRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                           a.Code == "ECOMMERCE" && a.Active);

                if (DataTypeSale == null)
                {
                     log = vm.TransacctionId + " ; " + vm.TrackinNumber + " ; "
                            + CurrentUserId + " ; "
                            + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                            + "EcommerceSale ; ERROR ; Favor de contactar a soporte e indicar el sig folio de seguimiento Ecommerce-020";

                     logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                    Utilities.SaveLogger(log, logPath, "EcommerceSale");
                    ModelState.AddModelError("", "Favor de contactar a soporte e indicar el sig folio de seguimiento Ecommerce-020");
                }
                    



                var ItemsData = _WarehouseItemRepository.FindBy(a =>
                        itemsInventarioIds.Contains(a.Cat_ArticleId_FK) &&
                        a.Quantity > 0 &&
                        a.Active &&
                        a.WHS_WarehouseId_FK == selectedWarehouse.WarehouseId)
                    .Include(a => a.Article)
                    .AsNoTracking()
                    .ToList();


                for (int i = 0; i < vm.Items.Count(); i++)
                {
                    var itemId = vm.Items[i].ItemId;


                    if (itemsServicios.Contains((int)itemId))
                    {
                        vm.Items[i].AverageCost = 0;
                        vm.Items[i].WarehouseItemId = null;
                        continue;
                    }

                    var ItemData = ItemsData.FirstOrDefault(a => a.Cat_ArticleId_FK == itemId);

                    if (ItemData == null)
                    {
                        ModelState.AddModelError($"Items[{i}].ItemId", $"Este articulo {itemId} no se ha localizado en el sucursal indicado");
                        continue;
                    }

                    if (ItemData.Quantity < vm.Items[i].Quantity)
                    {
                        ModelState.AddModelError($"Items[{i}].ItemId", $"Este articulo {itemId} no cuenta con suficiente inventario en la sucursal indicada");
                        continue;
                    }

                    vm.Items[i].AverageCost = ItemData.Article?.AverageCost;
                    vm.Items[i].WarehouseItemId = ItemData.Id;
                }


                var ItemsDuplicados = vm.Items.GroupBy(a => a.ItemId).Select(a => new { a.Key, cantidad = a.Count() }).Where(a => a.cantidad > 1).ToList();
                if (ItemsDuplicados.Any())
                {

                    foreach (var item in ItemsDuplicados)
                    {
                        ModelState.AddModelError("Items", "No se permiten productos repetidos, mandar una sola liena con las cantidades correctas");
                    }

                }




                var PaymentMethodsToSearch = vm.PaymentMethods.Select(a => a.PaymentMethod_Code);
                var paymentMethodsData = _RetailPaymentMethodRepository.FindBy(a =>
                                                                       a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                       a.Active && PaymentMethodsToSearch.Contains(a.Code))
                                                                   .AsNoTracking()
                                                                   .ToList();

                for (int i = 0; i < vm.PaymentMethods.Count(); i++)
                {
                    var paymentMethod = paymentMethodsData.Where(a => a.Code == vm.PaymentMethods[i].PaymentMethod_Code)
                                                           .FirstOrDefault();

                    if (paymentMethod == null)
                    {
                        ModelState.AddModelError($"PaymentMethods[{i}].PaymentMethod_Code", $"Este tipo de pago {vm.PaymentMethods[i].PaymentMethod_Code} no se encuentra disponible");
                        continue;
                    }


                }
            #endregion



            returInvalidation:
                if (!ModelState.IsValid)
                {


                    var errors = ModelState.Where(o => o.Value.Errors.Count != 0).SelectMany(o => o.Value.Errors, (a, b) => new { a.Key, Error = b }).Select(o => new ServiceError
                    {
                        Target = o.Key,
                        Message = !string.IsNullOrWhiteSpace(o.Error.ErrorMessage) ? o.Error.ErrorMessage : o.Error.Exception?.Message
                    }).ToArray();
                     erroresTexto = string.Join(" | ", errors.Select(e => $"{e.Target}: {e.Message}"));

                     log = vm.TransacctionId + " ; "
                               + vm.TrackinNumber + " ; "
                               + CurrentUserId + " ; "
                               + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                               + "EcommerceSale ; ERROR ; ModelState inválido: " + erroresTexto;

                     logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                    Utilities.SaveLogger(log, logPath, "EcommerceSale");
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new ServiceError { Message = "Bad request", Errors = errors });

                }


                /// falta afectar  SA_POSItemsLot
                int NewPosId = 0;
                string Folio = "";
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                {
                    SA_POS NewPOs = new SA_POS();

                    Folio = _WarehouseRepository.NextFolioPOS(CurrentCompanyId, DataWarehouse.Id).ToString();

                    SA_POS NewPOS = new SA_POS
                    {
                        ReferenceId = vm.TransacctionId,
                        Cat_CompanyId_FK = CurrentCompanyId,
                        Folio = Folio,
                        RetailTypeSaleId_FK = DataTypeSale.Id,
                        Cat_BranchOfficeId_FK = DataWarehouse.Id,
                        Cat_CustomerId_FK = DataTypeSale.Cat_CustomerId_Fk.Value,
                        Subtotal = vm.Items.Sum(a => a.Quantity * a.UnitPrice).Value,
                        Total = vm.Items.Sum(a => a.Quantity * a.UnitPrice).Value,
                        Status = POSStatus.RecoleccionPendiente,
                        Discount = 0,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        SA_POSPaymentsMethod = vm.PaymentMethods.Select(pm => new SA_POSPaymentsMethod
                        {
                            Cat_RetailPaymentMethodId_FK = _RetailPaymentMethodRepository.GetSingle(x => x.Code == pm.PaymentMethod_Code).Id,
                            Amount = pm.Amount.Value,
                            Reference = pm.Reference,
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId,
                            Cat_CurrencyId_FK = 1///se harcodeo el id de la moneda MXN
                        }).ToList(),

                    };
                    var Branch = _WarehouseRepository.GetSingle(a => a.Id == DataWarehouse.Id);
                    Branch.POS_NextFolio += 1;
                    _WarehouseRepository.Edit(Branch);

                    _SA_POSRepository.Add(NewPOS);
                    _unitOfWork.Commit();

                    NewPosId = NewPOS.Id;

                    var location = new SA_POSLocation
                    {
                        SA_POSId_FK = NewPOS.Id,
                        TrackingNumber = vm.TrackinNumber,
                        Latitud = vm.Latitud.ToString(),
                        Longitud = vm.Longitud.ToString(),
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };

                    _SA_POSLocationRepository.Add(location);
                    _unitOfWork.Commit();

                    var saleItems = new List<SA_POSItems>();
                    var Histicals = new List<Warehouse_Historical>();
                    var ReservaItems = new List<Warehouse_Reserved>();
                    foreach (var item in vm.Items)
                    {
                        bool esServicio = itemsServicios.Contains(item.ItemId ?? 0);
                        var SaleItem = new SA_POSItems()
                        {
                            SA_POSId_FK = NewPOS.Id,
                            Cat_ItemId_FK = item.ItemId.Value,
                            Quantity = item.Quantity.Value,
                            UnitPrice = item.UnitPrice.Value,
                            SubTotal = (item.Quantity * item.UnitPrice).Value,
                            Total = (item.Quantity * item.UnitPrice).Value,
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId,
                            ItIsAGift = false,
                            AverageCost = item.AverageCost,
                            Discount = 0,
                            PercentageTransferTax = 0,
                            PercentageWithheldTax = 0,
                            TransferTax = 0,
                            WithheldTax = 0
                        };

                        List<SA_POSItemsLot> PosLots = new List<SA_POSItemsLot>();

                        if (esServicio)
                        {
                            saleItems.Add(SaleItem);
                            continue;
                        }
                        var ItemData = _WarehouseItemRepository.GetSingle(a => a.Id == item.WarehouseItemId && a.Quantity > 0);

                        var Lots = _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WHS_WarehouseItemId_FK == item.WarehouseItemId &&
                                                                 a.CurrentQuantity > 0 && a.Finished == false)
                             .OrderByDescending(a => a.Created_Date)
                             .ToList();

                        if (!Lots.Any())
                            return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);




                        int Restante = item.Quantity.Value;
                        int TypeMovementId = 20;//POS
                        foreach (var lot in Lots)
                        {
                            if (Restante <= 0)
                                break;
                            #region Lotes
                            decimal GeneralInitial = lot.Warehouse_Lot.WarehouseItem.Quantity;
                            decimal LotInitial = lot.CurrentQuantity;
                            decimal Movement = 0;
                            if (lot.CurrentQuantity > Restante)
                            {
                                lot.Warehouse_Lot.WarehouseItem.Quantity -= Restante;
                                lot.CurrentQuantity -= Restante;
                                Movement = Restante;
                                Restante = 0;
                            }
                            else
                            {
                                Movement = lot.CurrentQuantity;
                                Restante -= (int)lot.CurrentQuantity;
                                lot.Warehouse_Lot.WarehouseItem.Quantity -= (int)lot.CurrentQuantity;
                                lot.CurrentQuantity = 0;

                            }

                            if (lot.CurrentQuantity <= 0)
                                lot.Finished = true;


                            PosLots.Add(new SA_POSItemsLot()
                            {
                                WHS_LotItemId_FK = lot.Id,
                                Quantity = Movement,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                                SpecificCost = lot.Warehouse_Lot.UnitCost,
                            });
                            #endregion

                            #region Reservas
                            var reserva = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == lot.Id);
                            bool addReserva = false;
                            if (reserva == null)
                            {
                                reserva = new Warehouse_Reserved();
                                reserva.Quantity = 0;
                                addReserva = true;
                                reserva.WHS_WarehouseLotItemId_FK = lot.Id;
                            }


                            reserva.Quantity += Movement;
                            reserva.Created_Date = DateTime.Now;
                            reserva.Created_User = CurrentUserId;


                            Warehouse_Reserved_Historical _Historical = new Warehouse_Reserved_Historical
                            {
                                Folio = string.Format("{0}", Folio),
                            };
                            _Historical.Warehouse_ReservedId_FK = reserva.WHS_WarehouseLotItemId_FK;
                            _Historical.Sys_HistoricalTypeMovementId_FK = TypeMovementId;
                            _Historical.OperationId = NewPOS.Id;
                            _Historical.Initial = reserva.Quantity - Movement; ;
                            _Historical.Movement = -Movement;
                            _Historical.Balance = reserva.Quantity;
                            _Historical.Created_Date = DateTime.Now;
                            _Historical.Created_User = CurrentUserId;

                            if (reserva.Warehouse_Reserved_Historical == null || reserva.Warehouse_Reserved_Historical.Count == 0)
                            {
                                var Historicals = new List<Warehouse_Reserved_Historical> { _Historical };
                                reserva.Warehouse_Reserved_Historical = Historicals;
                            }
                            else
                                reserva.Warehouse_Reserved_Historical.Add(_Historical);

                            if (addReserva)
                                _Warehouse_ReservedRepository.Add(reserva);
                            else
                                _Warehouse_ReservedRepository.Edit(reserva);
                            _unitOfWork.Commit();
                            #endregion

                            #region Historico
                            Warehouse_Historical historical = new Warehouse_Historical();
                            historical.WHS_WarehouseLotItemId_FK = lot.Id;
                            historical.Sys_HistoricalTypeMovementId_FK = TypeMovementId;
                            historical.OperationId = NewPOS.Id;
                            historical.Folio = NewPosId;
                            historical.ExtraInfo = Folio;
                            historical.GeneralInitial = GeneralInitial; ;
                            historical.CurrentAverageCost = item.AverageCost ?? 1;
                            historical.Initial = LotInitial;
                            historical.Movement = -Movement;
                            historical.Balance = lot.CurrentQuantity;
                            historical.GeneralBalance = lot.Warehouse_Lot.WarehouseItem.Quantity;
                            historical.Created_Date = DateTime.Now;
                            historical.Created_User = CurrentUserId;

                            Histicals.Add(historical);
                            #endregion

                        }

                        SaleItem.SA_POSItemsLot = PosLots;
                        saleItems.Add(SaleItem);
                    }

                    _SA_POSItemsRepository.AddRange(saleItems);
                    _Warehouse_HistoricalRepository.AddRange(Histicals);

                    Customer customer = null;


                    customer = _CustomerRepository
                        .FindBy(c =>
                            c.Cat_CompanyId_FK == CurrentCompanyId &&
                            (c.PhoneNumber == vm.Phone || c.Email == vm.Email))
                        .FirstOrDefault();

                    if (customer == null)
                    {

                        int nextCode = _CustomerRepository
                                        .FindBy(c =>
                                        c.Cat_CompanyId_FK == CurrentCompanyId &&
                                        c.Code != null &&
                                        c.Code != "")
                                        .Select(c => c.Code)
                                        .AsEnumerable() // necesario para TryParse
                                        .Select(code =>
                                        {
                                            int n;
                                            return int.TryParse(code, out n) ? n : 0;
                                        })
                                        .DefaultIfEmpty(0)
                                        .Max() + 1;

                        customer = new Customer
                        {
                            // Datos desde POSVM
                            Name = vm.NameCustomer?.ToUpper(),
                            Code = nextCode.ToString(),
                            Contact_Name = vm.NameCustomer?.ToUpper(),
                            PhoneNumber = vm.Phone?.Trim(),
                            Email = vm.Email?.Trim(),
                            PostalCode = vm.PostalCode?.Trim(),

                            // Defaults obligatorios
                            RFC = "XEXX010101000",
                            Foreign = false,
                            Active = false,
                            UserInSystem = true,
                            ReportES_IN = true,

                            Suspended = true,
                            SuspendedBilling = false,
                            SuspendedOVRequerid = false,

                            TypeCustomer = TypeCustomer.Prospect,
                            Mayoreo = false,
                            HideInPOS = false,

                            // Sistema
                            Cat_CompanyId_FK = CurrentCompanyId,
                            ProspectBelongsBranchId_FK = DataWarehouse.Id,
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now
                        };

                        _CustomerRepository.Add(customer);
                        _unitOfWork.Commit();
                    }
                    NewPOS.Cat_ProspectId_FK = customer.Id;
                    _SA_POSRepository.Edit(NewPOS);

                    _unitOfWork.Commit();

                    scope.Complete();
                }
                 log = vm.TransacctionId + " ; " + vm.TrackinNumber + " ; "
                          + CurrentUserId + " ; "
                          + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                          + "EcommerceSale ; OK ; Se creo el Folio : " + Folio;

                 logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                Utilities.SaveLogger(log, logPath, "EcommerceSale");
                return Request.CreateResponse(HttpStatusCode.Created, new { Folio, NameBranch = string.Format("{0}-{1}", DataWarehouse.Code, DataWarehouse.Name) });
            }
            catch (Exception e)
            {
                log = vm.TransacctionId + " ; " + vm.TrackinNumber + " ; "
                    + CurrentUserId + " ; "
                    + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                    + "EcommerceSale ; ERROR ; " + e.Message;

                logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                Utilities.SaveLogger(log, logPath, "EcommerceSale");
                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }


        }


        //[HttpGet]
        //[Route("api/ecommerce/sale/test-nearby")]



        //        [HttpPost]
        //        [Route("api/ecommerce/sale/test-nearby")]
        //        public HttpResponseMessage TestNearbyWarehouses(POSVM vm)
        //        {
        //            var warehouseId_Online = _CompanyRepository
        //                .GetSingle(x => x.Id == CurrentCompanyId)
        //                .CompanyConfigPOS.WHS_WarehouseIdOnline_FK;

        //            if (vm == null || vm.Items == null || !vm.Items.Any())
        //                return Request.CreateResponse(HttpStatusCode.BadRequest, "No hay artículos");

        //            if (vm?.Latitud == null || vm?.Longitud == null)
        //                return Request.CreateResponse(HttpStatusCode.BadRequest, "Geolocalización inválida");

        //            var result = new List<WarehouseDistanceVM>();

        //            using (var cn = new SqlConnection(_connectionString))
        //            using (var cmd = cn.CreateCommand())
        //            {
        //                var itemsSql = string.Join(Environment.NewLine,
        //                    vm.Items.Select(i =>
        //                        $"INSERT INTO @Items VALUES ({i.ItemId}, {i.Quantity});"));

        //                cmd.CommandText = $@"
        //DECLARE @Items TABLE (
        //    Cat_ArticleId INT,
        //    QtyRequired DECIMAL(18,6)
        //);

        //{itemsSql}

        //WITH Distances AS (
        //    SELECT
        //        W.Id AS WarehouseId,
        //        W.Name AS WarehouseName,
        //        W.Cat_BranchTypeId_FK,
        //        W.Latitud,
        //        W.Longitud,
        //        6371.0 * ACOS(
        //            COS(RADIANS(@Lat))
        //            * COS(RADIANS(CAST(W.Latitud AS DECIMAL(9,6))))
        //            * COS(RADIANS(CAST(W.Longitud AS DECIMAL(9,6))) - RADIANS(@Lng))
        //            + SIN(RADIANS(@Lat))
        //            * SIN(RADIANS(CAST(W.Latitud AS DECIMAL(9,6))))
        //        ) AS DistanciaKm
        //    FROM Tb_WHS_Warehouse W
        //    WHERE
        //        W.Cat_BranchTypeId_FK IN (7,8)
        //        AND ISNULL(W.Cat_DivisionId_FK,0) <> 7
        //        AND ISNUMERIC(W.Latitud) = 1
        //        AND ISNUMERIC(W.Longitud) = 1
        //        AND W.Latitud <> '0'
        //        AND W.Longitud <> '0'
        //),
        //Ordered AS (
        //    SELECT *,
        //           ROW_NUMBER() OVER (ORDER BY DistanciaKm) AS RN
        //    FROM Distances
        //),

        //--  CORTE SOLO EN REY ECOMMERCE
        //CutPoint AS (
        //    SELECT RN AS RN_STOP
        //    FROM Ordered
        //    WHERE WarehouseId = @WarehouseOnline
        //),

        //StockByWarehouse AS (
        //    SELECT
        //        WI.WHS_WarehouseId_FK AS WarehouseId,
        //        WI.Cat_ArticleId_FK,
        //        SUM(WLI.CurrentQuantity) AS TotalStock
        //    FROM Tb_WHS_WarehouseItem WI
        //    INNER JOIN Tb_WHS_Warehouse_Lot WL
        //        ON WL.WHS_WarehouseItemId_FK = WI.Id
        //    INNER JOIN Tb_WHS_Warehouse_LotItem WLI
        //        ON WLI.WHS_WarehouseLotId_FK = WL.Id
        //    WHERE
        //        WI.Active = 1
        //        AND WLI.CurrentQuantity > 0
        //    GROUP BY
        //        WI.WHS_WarehouseId_FK,
        //        WI.Cat_ArticleId_FK
        //),

        //WarehousesThatFulfill AS (
        //    SELECT DISTINCT O.WarehouseId
        //    FROM Ordered O
        //    WHERE NOT EXISTS (
        //        SELECT 1
        //        FROM @Items I
        //        LEFT JOIN StockByWarehouse S
        //            ON S.WarehouseId = O.WarehouseId
        //            AND S.Cat_ArticleId_FK = I.Cat_ArticleId
        //        WHERE ISNULL(S.TotalStock, 0) < I.QtyRequired
        //    )
        //)

        //SELECT
        //    O.WarehouseId,
        //    O.WarehouseName,
        //    O.Latitud,
        //    O.Longitud,
        //    O.DistanciaKm,
        //    O.Cat_BranchTypeId_FK,
        //    CASE 
        //        WHEN F.WarehouseId IS NOT NULL THEN 1 
        //        ELSE 0 
        //    END AS CumpleStock
        //FROM Ordered O
        //CROSS JOIN CutPoint C
        //LEFT JOIN WarehousesThatFulfill F
        //    ON F.WarehouseId = O.WarehouseId
        //WHERE
        //    O.RN <= C.RN_STOP
        //ORDER BY
        //    O.RN;
        //";

        //                cmd.Parameters.Add("@Lat", SqlDbType.Decimal).Value = vm.Latitud;
        //                cmd.Parameters.Add("@Lng", SqlDbType.Decimal).Value = vm.Longitud;
        //                cmd.Parameters.Add("@WarehouseOnline", SqlDbType.Int).Value = warehouseId_Online;

        //                cn.Open();
        //                using (var dr = cmd.ExecuteReader())
        //                {
        //                    while (dr.Read())
        //                    {
        //                        result.Add(new WarehouseDistanceVM
        //                        {
        //                            WarehouseId = dr.GetInt32(0),
        //                            WarehouseName = dr.GetString(1),
        //                            Latitud = dr.GetString(2),
        //                            Longitud = dr.GetString(3),
        //                            DistanciaKm = Math.Round(dr.GetDouble(4), 2),
        //                            CumpleStock = dr.GetInt32(6) == 1
        //                        });
        //                    }
        //                }
        //            }
        //            var selectedWarehouse = result.FirstOrDefault(x => x.CumpleStock);
        //            if (selectedWarehouse == null)
        //                return Request.CreateResponse(HttpStatusCode.BadRequest, "Sin stock en ninguna sucursal");

        //            //return Request.CreateResponse(HttpStatusCode.OK, result);

        //            try
        //            {
        //                if (!ModelState.IsValid)
        //                {


        //                    var errors = ModelState.Where(o => o.Value.Errors.Count != 0).SelectMany(o => o.Value.Errors, (a, b) => new { a.Key, Error = b }).Select(o => new ServiceError
        //                    {
        //                        Target = o.Key,
        //                        Message = !string.IsNullOrWhiteSpace(o.Error.ErrorMessage) ? o.Error.ErrorMessage : o.Error.Exception?.Message
        //                    }).ToArray();

        //                    return Request.CreateResponse(HttpStatusCode.BadRequest, new ServiceError { Message = "Bad request", Errors = errors });

        //                }
        //                RetailTypeSale DataTypeSale = null;

        //                if (_SA_POSRepository.FindBy(a => a.ReferenceId == vm.TransacctionId).Any())
        //                {
        //                    ModelState.AddModelError("ReferenceId", "Esta transaccion ya se ha procesado anteriormente");
        //                }
        //                #region Validaciones hacia DB



        //                var DataWarehouse = _WarehouseRepository.GetSingle(x => x.Cat_CompanyId_FK == CurrentCompanyId &&
        //                                                                      x.Id == selectedWarehouse.WarehouseId &&
        //                                                                      x.Active);
        //                if (DataWarehouse == null)
        //                {
        //                    ModelState.AddModelError($"BranchOffice_Code", $"No fue posible localizar la sucursal indicada");
        //                    goto returInvalidation;
        //                }

        //                //if (!DataWarehouse.BranchSalesWeb.Any())
        //                //{
        //                //    ModelState.AddModelError("BranchOffice_Code", "Esta sucursal no esta habilitada para realizar ventas en el ecommerce");
        //                //    goto returInvalidation;
        //                //}


        //                DataTypeSale = _RetailTypeSaleRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
        //                                                                           a.Code == "ECOMMERCE" && a.Active);

        //                if (DataTypeSale == null)
        //                    ModelState.AddModelError("", "Favor de contactar a soporte e indicar el sig folio de seguimiento Ecommerce-020");

        //                var ItemsToSearch = vm.Items.Select(a => a.ItemId);




        //                var ItemsData = _WarehouseItemRepository.FindBy(a => ItemsToSearch.Contains(a.Cat_ArticleId_FK) && a.Quantity > 0 &&
        //                                                                     a.Active && a.WHS_WarehouseId_FK == selectedWarehouse.WarehouseId)
        //                                                      .Include(a => a.Article)
        //                                                      .AsNoTracking()
        //                                                      .ToList();

        //                for (int i = 0; i < vm.Items.Count(); i++)
        //                {
        //                    var ItemData = ItemsData.Where(a => a.Cat_ArticleId_FK == vm.Items[i].ItemId)
        //                                            .FirstOrDefault();

        //                    if (ItemData == null)
        //                    {
        //                        ModelState.AddModelError($"Items[{i}].ItemId", $"Este articulo {vm.Items[i].ItemId} no se ha localizado en el sucursal indicado");
        //                        continue;
        //                    }

        //                    if (ItemData.Quantity < vm.Items[i].Quantity)
        //                    {
        //                        ModelState.AddModelError($"Items[{i}].ItemId", $"Este articulo {vm.Items[i].ItemId} no cuenta con suficiente inventario en la sucursal indicada");
        //                        continue;
        //                    }

        //                    vm.Items[i].AverageCost = ItemData.Article?.AverageCost;
        //                    vm.Items[i].WarehouseItemId = ItemData.Id;
        //                }

        //                var ItemsDuplicados = vm.Items.GroupBy(a => a.ItemId).Select(a => new { a.Key, cantidad = a.Count() }).Where(a => a.cantidad > 1).ToList();
        //                if (ItemsDuplicados.Any())
        //                {

        //                    foreach (var item in ItemsDuplicados)
        //                    {
        //                        ModelState.AddModelError("Items", "No se permiten productos repetidos, mandar una sola liena con las cantidades correctas");
        //                    }

        //                }




        //                var PaymentMethodsToSearch = vm.PaymentMethods.Select(a => a.PaymentMethod_Code);
        //                var paymentMethodsData = _RetailPaymentMethodRepository.FindBy(a =>
        //                                                                       a.Cat_CompanyId_FK == CurrentCompanyId &&
        //                                                                       a.Active && PaymentMethodsToSearch.Contains(a.Code))
        //                                                                   .AsNoTracking()
        //                                                                   .ToList();

        //                for (int i = 0; i < vm.PaymentMethods.Count(); i++)
        //                {
        //                    var paymentMethod = paymentMethodsData.Where(a => a.Code == vm.PaymentMethods[i].PaymentMethod_Code)
        //                                                           .FirstOrDefault();

        //                    if (paymentMethod == null)
        //                    {
        //                        ModelState.AddModelError($"PaymentMethods[{i}].PaymentMethod_Code", $"Este tipo de pago {vm.PaymentMethods[i].PaymentMethod_Code} no se encuentra disponible");
        //                        continue;
        //                    }


        //                }
        //            #endregion



        //            returInvalidation:
        //                if (!ModelState.IsValid)
        //                {


        //                    var errors = ModelState.Where(o => o.Value.Errors.Count != 0).SelectMany(o => o.Value.Errors, (a, b) => new { a.Key, Error = b }).Select(o => new ServiceError
        //                    {
        //                        Target = o.Key,
        //                        Message = !string.IsNullOrWhiteSpace(o.Error.ErrorMessage) ? o.Error.ErrorMessage : o.Error.Exception?.Message
        //                    }).ToArray();

        //                    return Request.CreateResponse(HttpStatusCode.BadRequest, new ServiceError { Message = "Bad request", Errors = errors });

        //                }


        //                /// falta afectar  SA_POSItemsLot
        //                int NewPosId = 0;
        //                string Folio = "";
        //                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
        //                {
        //                    SA_POS NewPOs = new SA_POS();

        //                    Folio = _WarehouseRepository.NextFolioPOS(CurrentCompanyId, DataWarehouse.Id).ToString();

        //                    SA_POS NewPOS = new SA_POS
        //                    {
        //                        ReferenceId = vm.TransacctionId,
        //                        Cat_CompanyId_FK = CurrentCompanyId,
        //                        Folio = Folio,
        //                        RetailTypeSaleId_FK = DataTypeSale.Id,
        //                        Cat_BranchOfficeId_FK = DataWarehouse.Id,
        //                        Cat_CustomerId_FK = DataTypeSale.Cat_CustomerId_Fk.Value,
        //                        Subtotal = vm.Items.Sum(a => a.Quantity * a.UnitPrice).Value,
        //                        Total = vm.Items.Sum(a => a.Quantity * a.UnitPrice).Value,
        //                        Status = POSStatus.RecoleccionPendiente,
        //                        Discount = 0,
        //                        Created_Date = DateTime.Now,
        //                        Created_User = CurrentUserId,
        //                        SA_POSPaymentsMethod = vm.PaymentMethods.Select(pm => new SA_POSPaymentsMethod
        //                        {
        //                            Cat_RetailPaymentMethodId_FK = _RetailPaymentMethodRepository.GetSingle(x => x.Code == pm.PaymentMethod_Code).Id,
        //                            Amount = pm.Amount.Value,
        //                            Reference = pm.Reference,
        //                            Created_Date = DateTime.Now,
        //                            Created_User = CurrentUserId,
        //                            Cat_CurrencyId_FK = 1///se harcodeo el id de la moneda MXN
        //                        }).ToList(),

        //                    };
        //                    var Branch = _WarehouseRepository.GetSingle(a => a.Id == DataWarehouse.Id);
        //                    Branch.POS_NextFolio += 1;
        //                    _WarehouseRepository.Edit(Branch);

        //                    _SA_POSRepository.Add(NewPOS);
        //                    _unitOfWork.Commit();

        //                    NewPosId = NewPOS.Id;

        //                    var saleItems = new List<SA_POSItems>();
        //                    var Histicals = new List<Warehouse_Historical>();
        //                    var ReservaItems = new List<Warehouse_Reserved>();
        //                    foreach (var item in vm.Items)
        //                    {
        //                        var SaleItem = new SA_POSItems()
        //                        {
        //                            SA_POSId_FK = NewPOS.Id,
        //                            Cat_ItemId_FK = item.ItemId.Value,
        //                            Quantity = item.Quantity.Value,
        //                            UnitPrice = item.UnitPrice.Value,
        //                            SubTotal = (item.Quantity * item.UnitPrice).Value,
        //                            Total = (item.Quantity * item.UnitPrice).Value,
        //                            Created_Date = DateTime.Now,
        //                            Created_User = CurrentUserId,
        //                            ItIsAGift = false,
        //                            AverageCost = item.AverageCost,
        //                            Discount = 0,
        //                            PercentageTransferTax = 0,
        //                            PercentageWithheldTax = 0,
        //                            TransferTax = 0,
        //                            WithheldTax = 0
        //                        };

        //                        List<SA_POSItemsLot> PosLots = new List<SA_POSItemsLot>();


        //                        var ItemData = _WarehouseItemRepository.GetSingle(a => a.Id == item.WarehouseItemId && a.Quantity > 0);

        //                        var Lots = _Warehouse_LotItemRepository.FindBy(a => a.Warehouse_Lot.WHS_WarehouseItemId_FK == item.WarehouseItemId &&
        //                                                                 a.CurrentQuantity > 0 && a.Finished == false)
        //                             .OrderByDescending(a => a.Created_Date)
        //                             .ToList();

        //                        if (!Lots.Any())
        //                            return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);




        //                        int Restante = item.Quantity.Value;
        //                        int TypeMovementId = 20;//POS
        //                        foreach (var lot in Lots)
        //                        {
        //                            if (Restante <= 0)
        //                                break;
        //                            #region Lotes
        //                            decimal GeneralInitial = lot.Warehouse_Lot.WarehouseItem.Quantity;
        //                            decimal LotInitial = lot.CurrentQuantity;
        //                            decimal Movement = 0;
        //                            if (lot.CurrentQuantity > Restante)
        //                            {
        //                                lot.Warehouse_Lot.WarehouseItem.Quantity -= Restante;
        //                                lot.CurrentQuantity -= Restante;
        //                                Movement = Restante;
        //                                Restante = 0;
        //                            }
        //                            else
        //                            {
        //                                Movement = lot.CurrentQuantity;
        //                                Restante -= (int)lot.CurrentQuantity;
        //                                lot.Warehouse_Lot.WarehouseItem.Quantity -= (int)lot.CurrentQuantity;
        //                                lot.CurrentQuantity = 0;

        //                            }

        //                            if (lot.CurrentQuantity <= 0)
        //                                lot.Finished = true;


        //                            PosLots.Add(new SA_POSItemsLot()
        //                            {
        //                                WHS_LotItemId_FK = lot.Id,
        //                                Quantity = Movement,
        //                                Created_Date = DateTime.Now,
        //                                Created_User = CurrentUserId,
        //                                SpecificCost = lot.Warehouse_Lot.UnitCost,
        //                            });
        //                            #endregion

        //                            #region Reservas
        //                            var reserva = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == lot.Id);
        //                            bool addReserva = false;
        //                            if (reserva == null)
        //                            {
        //                                reserva = new Warehouse_Reserved();
        //                                reserva.Quantity = 0;
        //                                addReserva = true;
        //                                reserva.WHS_WarehouseLotItemId_FK = lot.Id;
        //                            }


        //                            reserva.Quantity += Movement;
        //                            reserva.Created_Date = DateTime.Now;
        //                            reserva.Created_User = CurrentUserId;


        //                            Warehouse_Reserved_Historical _Historical = new Warehouse_Reserved_Historical
        //                            {
        //                                Folio = string.Format("{0}", Folio),
        //                            };
        //                            _Historical.Warehouse_ReservedId_FK = reserva.WHS_WarehouseLotItemId_FK;
        //                            _Historical.Sys_HistoricalTypeMovementId_FK = TypeMovementId;
        //                            _Historical.OperationId = NewPOS.Id;
        //                            _Historical.Initial = reserva.Quantity - Movement; ;
        //                            _Historical.Movement = -Movement;
        //                            _Historical.Balance = reserva.Quantity;
        //                            _Historical.Created_Date = DateTime.Now;
        //                            _Historical.Created_User = CurrentUserId;

        //                            if (reserva.Warehouse_Reserved_Historical == null || reserva.Warehouse_Reserved_Historical.Count == 0)
        //                            {
        //                                var Historicals = new List<Warehouse_Reserved_Historical> { _Historical };
        //                                reserva.Warehouse_Reserved_Historical = Historicals;
        //                            }
        //                            else
        //                                reserva.Warehouse_Reserved_Historical.Add(_Historical);

        //                            if (addReserva)
        //                                _Warehouse_ReservedRepository.Add(reserva);
        //                            else
        //                                _Warehouse_ReservedRepository.Edit(reserva);
        //                            _unitOfWork.Commit();
        //                            #endregion

        //                            #region Historico
        //                            Warehouse_Historical historical = new Warehouse_Historical();
        //                            historical.WHS_WarehouseLotItemId_FK = lot.Id;
        //                            historical.Sys_HistoricalTypeMovementId_FK = TypeMovementId;
        //                            historical.OperationId = NewPOS.Id;
        //                            historical.Folio = NewPosId;
        //                            historical.ExtraInfo = Folio;
        //                            historical.GeneralInitial = GeneralInitial; ;
        //                            historical.CurrentAverageCost = item.AverageCost ?? 1;
        //                            historical.Initial = LotInitial;
        //                            historical.Movement = -Movement;
        //                            historical.Balance = lot.CurrentQuantity;
        //                            historical.GeneralBalance = lot.Warehouse_Lot.WarehouseItem.Quantity;
        //                            historical.Created_Date = DateTime.Now;
        //                            historical.Created_User = CurrentUserId;

        //                            Histicals.Add(historical);
        //                            #endregion

        //                        }

        //                        SaleItem.SA_POSItemsLot = PosLots;
        //                        saleItems.Add(SaleItem);
        //                    }

        //                    _SA_POSItemsRepository.AddRange(saleItems);
        //                    _Warehouse_HistoricalRepository.AddRange(Histicals);

        //                    Customer customer = null;


        //                    customer = _CustomerRepository
        //                        .FindBy(c =>
        //                            c.Cat_CompanyId_FK == CurrentCompanyId &&
        //                            (c.PhoneNumber == vm.Phone || c.Email == vm.Email))
        //                        .FirstOrDefault();

        //                    if (customer == null)
        //                    {

        //                        int nextCode = _CustomerRepository
        //                                        .FindBy(c =>
        //                                        c.Cat_CompanyId_FK == CurrentCompanyId &&
        //                                        c.Code != null &&
        //                                        c.Code != "")
        //                                        .Select(c => c.Code)
        //                                        .AsEnumerable() // necesario para TryParse
        //                                        .Select(code =>
        //                                        {
        //                                            int n;
        //                                            return int.TryParse(code, out n) ? n : 0;
        //                                        })
        //                                        .DefaultIfEmpty(0)
        //                                        .Max() + 1;

        //                        customer = new Customer
        //                        {
        //                            // Datos desde POSVM
        //                            Name = vm.NameCustomer?.ToUpper(),
        //                            Code = nextCode.ToString(),
        //                            Contact_Name = vm.NameCustomer?.ToUpper(),
        //                            PhoneNumber = vm.Phone?.Trim(),
        //                            Email = vm.Email?.Trim(),
        //                            PostalCode = vm.PostalCode?.Trim(),

        //                            // Defaults obligatorios
        //                            RFC = "XEXX010101000",
        //                            Foreign = false,
        //                            Active = false,
        //                            UserInSystem = true,
        //                            ReportES_IN = true,

        //                            Suspended = true,
        //                            SuspendedBilling = false,
        //                            SuspendedOVRequerid = false,

        //                            TypeCustomer = TypeCustomer.Ecommerce,
        //                            Mayoreo = false,
        //                            HideInPOS = false,

        //                            // Sistema
        //                            Cat_CompanyId_FK = CurrentCompanyId,
        //                            ProspectBelongsBranchId_FK = DataWarehouse.Id,
        //                            Created_User = CurrentUserId,
        //                            Created_Date = DateTime.Now
        //                        };

        //                        _CustomerRepository.Add(customer);
        //                        _unitOfWork.Commit();
        //                    }
        //                    NewPOS.Cat_ProspectId_FK = customer.Id;
        //                    _SA_POSRepository.Edit(NewPOS);

        //                    _unitOfWork.Commit();

        //                    scope.Complete();
        //                }
        //                return Request.CreateResponse(HttpStatusCode.Created, new { Folio, NameBranch = string.Format("{0}-{1}", DataWarehouse.Code, DataWarehouse.Name) });
        //            }
        //            catch (Exception e)
        //            {

        //                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
        //            }

        //        }

        //    }
    }
}