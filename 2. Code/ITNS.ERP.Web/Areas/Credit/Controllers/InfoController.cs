using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services;
using System.Web;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Data;
using System.Transactions;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using System.Data.Entity;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class InfoController : BaseController
    {

        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        private readonly IEntityBaseRepository<SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<CreSA_POS_Credito> _CreSA_POSRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Brand> _BrandRepository;
        private readonly Sqids.SqidsEncoder _sqids;



        public InfoController(IUnitOfWork unitOfWork
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            , IEntityBaseRepository<SA_POS> SA_POSRepository
            , IEntityBaseRepository<CreSA_POS_Credito> CreSA_POSRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Brand> BrandRepository
            , Sqids.SqidsEncoder sqids

            ) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
            _SA_POSRepository = SA_POSRepository;
            _ArticleRepository = ArticleRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _BrandRepository = BrandRepository;
            _CreSA_POSRepository = CreSA_POSRepository;
            _sqids = sqids;
        }

        public ActionResult Index(string Id = "")
        {

            ViewBag.Id = Id;
            List<CreDispositivoVM> vm = new List<CreDispositivoVM>();
            ICreditInfoService CreditInfo = new CreditInfoService();


            if (!string.IsNullOrEmpty(Id))
            {
                int CreditoId = Convert.ToInt32(Id);
                CreCredito credito = _CreCreditoRepository.All.Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito != null)
                {
                    var ventas = _CreSA_POSRepository.FindBy(a => a.CreditoId == CreditoId).ToList().Select(a => a.SA_POSId).ToList();
                    if (ventas != null)
                    {
                        foreach (SA_POS venta in _SA_POSRepository.FindBy(a => ventas.Contains(a.Id) && (a.RetailTypeSaleId_FK == 5 || a.RetailTypeSaleId_FK == 25)).OrderBy(a => a.Created_Date))
                        {
                            //SA_POS venta = _SA_POSRepository.FindBy(a => ventas.Contains(a.Id) && (a.RetailTypeSaleId_FK == 5 || a.RetailTypeSaleId_FK == 25)).OrderBy(a => a.Created_Date).FirstOrDefault();
                            //if (venta != null)
                            //{
                            POSVM POSVM = new POSVM(venta);
                            int CompanyId = venta.Cat_CompanyId_FK;

                            foreach (var item in POSVM.PosItems)
                            {
                                int ItemId = item.ItemId.Value;
                                var ItemData = _ArticleRepository.All.Where(a => a.Id == ItemId && a.Cat_CompanyId_FK == CompanyId).FirstOrDefault();
                                var Price = venta.Total;
                                var PrecioLista = item.Price;

                                if (ItemData != null && ItemData.CreArticulo != null)
                                {
                                    int WHS_WarehouseLotItemId = 0;
                                    foreach (var lotItem in item.Lst_SA_POSItemsLot)
                                    {

                                        WHS_WarehouseLotItemId = lotItem.WHS_LotItemId;
                                        Model.Warehouse_LotItem warehouse_LotItem = _Warehouse_LotItemRepository.All.Where(a => a.Id == WHS_WarehouseLotItemId &&
                                                                                             a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId).FirstOrDefault();



                                        decimal UnitCost = warehouse_LotItem.Warehouse_Lot.UnitCost;

                                        var Marca = _BrandRepository.All.Where(a => a.Cat_CompanyId_FK == CompanyId && a.Id == ItemData.Cat_BrandId_FK).FirstOrDefault();

                                        if (warehouse_LotItem != null && Marca != null)
                                        {
                                            string _marca = Marca.Name;
                                            Model.CreDispositivo dispositivo = new Model.CreDispositivo
                                            {
                                                CelMarca = _marca,
                                                CostoOriginal = UnitCost,
                                                PrecioOriginal = Convert.ToDecimal(Price),
                                                PrecioLista = Convert.ToDecimal(PrecioLista),
                                                CelModelo = ItemData.Classification_2.Name,
                                                Created_Date = DateTime.Now,
                                                Created_User = credito.Created_User,
                                                CreditoId_FK = CreditoId,
                                                Estatus = EstatusDispositivo.Activo,
                                                EstatusBloqueo = Model.EstatusBloqueo.Desbloqueado,
                                                IMEI1 = warehouse_LotItem.NoSerie,
                                                Propiedad = Model.PropiedadDispositivo.CityCell,
                                                NumSerie = warehouse_LotItem.NoSerie,
                                                TipoCel = (_marca.ToUpper().Contains("IPHONE") || _marca.ToUpper().Contains("APPLE")) ? Model.TipoCel.iOS : Model.TipoCel.Android,
                                                DescripcionPOS = warehouse_LotItem.ArticleFullName,
                                                CelArticulo = ItemData.Name,
                                                CandadoId_FK = ItemData.CreArticulo.CandadoId_FK,
                                                InventarioId_FK = warehouse_LotItem.Id                                                
                                            };




                                            var CreDispositivoVM = new CreDispositivoVM(dispositivo);
                                            CreDispositivoVM.SA_POSId_FK = venta.Id;
                                            CreDispositivoVM.CelColor = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_1?.Name;
                                            CreDispositivoVM.CelModelo = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name;
                                            CreDispositivoVM.CelPantalla = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_3?.Name;
                                            CreDispositivoVM.CelRAM = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_4?.Name;
                                            CreDispositivoVM.CelROM = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_5?.Name;
                                            CreDispositivoVM.CelCamaraFrontal = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_6?.Name;
                                            CreDispositivoVM.CelCamaraTrasera = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_7?.Name;
                                            CreDispositivoVM.CelSistemaOperativo = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_8?.Name;
                                            CreDispositivoVM.CelProcesador = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_9?.Name;
                                            CreDispositivoVM.CelRed = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_10?.Name;
                                            CreDispositivoVM.CelBateria = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_11?.Name;
                                            CreDispositivoVM.CelHuella = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_12?.Name;
                                            CreDispositivoVM.CandadoDescripcion = ItemData.CreArticulo?.CandadoAsignado?.Nombre ?? string.Empty;
                                            CreDispositivoVM.CelCapacidad = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_5?.Name;
                                            CreDispositivoVM.SA_POSId_sqid = _sqids.Encode(venta.Id);
                                            CreDispositivoVM.CreditoId_sqid= _sqids.Encode(credito.Id);


                                            int Propiedad = (int)CreDispositivoVM.Propiedad;
                                            int Estatus = (int)CreDispositivoVM.Estatus;
                                            int EstatusBloqueo = (int)CreDispositivoVM.EstatusBloqueo;
                                            int TipoCelular = (int)CreDispositivoVM.TipoCel;
                                            int Created_User = venta.Created_User;
                                            DateTime Created_Date = venta.Created_Date;

                                            //string sql = INSERT().ReplaceWithPropertyValues(CreDispositivoVM);
                                            //sql = sql.Replace(") VALUES", ",Propiedad,Estatus,EstatusBloqueo,TipoCel,Created_User,Created_Date) VALUES");
                                            //sql = sql.Replace(");", ",{Propiedad},{Estatus},{EstatusBloqueo},{TipoCel},{Created_User},{'Created_Date'} );");

                                            //sql = sql.Replace("{Propiedad}", Propiedad.ToString());
                                            //sql = sql.Replace("{Estatus}", Estatus.ToString());
                                            //sql = sql.Replace("{EstatusBloqueo}", EstatusBloqueo.ToString());
                                            //sql = sql.Replace("{TipoCel}", TipoCelular.ToString());
                                            //sql = sql.Replace("{Created_User}", Created_User.ToString());
                                            //sql = sql.Replace("{'Created_Date'}", "'" + Created_Date.ToString("yyyy-MM-dd hh:mm:ss.fff") + "'");

                                            //CreDispositivoVM.TAG = sql;

                                            vm.Add(CreDispositivoVM);

                                        }
                                    }
                                }

                            }

                        }
                    }

                }


            }


            return View(vm);

        }

        public ActionResult ForCredit(string Id = "")
        {

            ViewBag.Id = Id;
            List<CreDispositivoVM> vm = new List<CreDispositivoVM>();
            ICreditInfoService CreditInfo = new CreditInfoService();


            if (!string.IsNullOrEmpty(Id))
            {
                int CreditoId = Convert.ToInt32(Id);
                CreCredito credito = _CreCreditoRepository.All.Where(a => a.Id == CreditoId).FirstOrDefault();
                if (credito != null)
                {
                    var ventas = _CreSA_POSRepository.FindBy(a => a.CreditoId == CreditoId).ToList().Select(a => a.SA_POSId).ToList();
                    if (ventas != null)
                    {
                        foreach (SA_POS venta in _SA_POSRepository.FindBy(a => ventas.Contains(a.Id) && (a.RetailTypeSaleId_FK == 5 || a.RetailTypeSaleId_FK == 25)).OrderBy(a => a.Created_Date))
                        {
                            //SA_POS venta = _SA_POSRepository.FindBy(a => ventas.Contains(a.Id) && (a.RetailTypeSaleId_FK == 5 || a.RetailTypeSaleId_FK == 25)).OrderBy(a => a.Created_Date).FirstOrDefault();
                            //if (venta != null)
                            //{
                            POSVM POSVM = new POSVM(venta);
                            int CompanyId = venta.Cat_CompanyId_FK;

                            foreach (var item in POSVM.PosItems)
                            {
                                int ItemId = item.ItemId.Value;
                                var ItemData = _ArticleRepository.All.Where(a => a.Id == ItemId && a.Cat_CompanyId_FK == CompanyId).FirstOrDefault();
                                var Price = venta.Total;
                                var PrecioLista = item.Price;

                                if (ItemData != null && ItemData.CreArticulo != null)
                                {
                                    int WHS_WarehouseLotItemId = 0;
                                    foreach (var lotItem in item.Lst_SA_POSItemsLot)
                                    {

                                        WHS_WarehouseLotItemId = lotItem.WHS_LotItemId;
                                        Model.Warehouse_LotItem warehouse_LotItem = _Warehouse_LotItemRepository.All.Where(a => a.Id == WHS_WarehouseLotItemId &&
                                                                                             a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId).FirstOrDefault();



                                        decimal UnitCost = warehouse_LotItem.Warehouse_Lot.UnitCost;

                                        var Marca = _BrandRepository.All.Where(a => a.Cat_CompanyId_FK == CompanyId && a.Id == ItemData.Cat_BrandId_FK).FirstOrDefault();

                                        if (warehouse_LotItem != null && Marca != null)
                                        {
                                            string _marca = Marca.Name;
                                            Model.CreDispositivo dispositivo = new Model.CreDispositivo
                                            {
                                                CelMarca = _marca,
                                                CostoOriginal = UnitCost,
                                                PrecioOriginal = Convert.ToDecimal(Price),
                                                PrecioLista = Convert.ToDecimal(PrecioLista),
                                                CelModelo = ItemData.Classification_2.Name,
                                                Created_Date = DateTime.Now,
                                                Created_User = credito.Created_User,
                                                CreditoId_FK = CreditoId,
                                                Estatus = EstatusDispositivo.Activo,
                                                EstatusBloqueo = Model.EstatusBloqueo.Desbloqueado,
                                                IMEI1 = warehouse_LotItem.NoSerie,
                                                Propiedad = Model.PropiedadDispositivo.CityCell,
                                                NumSerie = warehouse_LotItem.NoSerie,
                                                TipoCel = (_marca.ToUpper().Contains("IPHONE") || _marca.ToUpper().Contains("APPLE")) ? Model.TipoCel.iOS : Model.TipoCel.Android,
                                                DescripcionPOS = warehouse_LotItem.ArticleFullName,
                                                CelArticulo = ItemData.Name,
                                                CandadoId_FK = ItemData.CreArticulo.CandadoId_FK,
                                                InventarioId_FK = warehouse_LotItem.Id
                                            };




                                            var CreDispositivoVM = new CreDispositivoVM(dispositivo);
                                            CreDispositivoVM.SA_POSId_FK = venta.Id;
                                            CreDispositivoVM.CelColor = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_1?.Name;
                                            CreDispositivoVM.CelModelo = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name;
                                            CreDispositivoVM.CelPantalla = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_3?.Name;
                                            CreDispositivoVM.CelRAM = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_4?.Name;
                                            CreDispositivoVM.CelROM = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_5?.Name;
                                            CreDispositivoVM.CelCamaraFrontal = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_6?.Name;
                                            CreDispositivoVM.CelCamaraTrasera = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_7?.Name;
                                            CreDispositivoVM.CelSistemaOperativo = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_8?.Name;
                                            CreDispositivoVM.CelProcesador = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_9?.Name;
                                            CreDispositivoVM.CelRed = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_10?.Name;
                                            CreDispositivoVM.CelBateria = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_11?.Name;
                                            CreDispositivoVM.CelHuella = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_12?.Name;
                                            CreDispositivoVM.CandadoDescripcion = ItemData.CreArticulo?.CandadoAsignado?.Nombre ?? string.Empty;
                                            CreDispositivoVM.CelCapacidad = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_5?.Name;



                                            int Propiedad = (int)CreDispositivoVM.Propiedad;
                                            int Estatus = (int)CreDispositivoVM.Estatus;
                                            int EstatusBloqueo = (int)CreDispositivoVM.EstatusBloqueo;
                                            int TipoCelular = (int)CreDispositivoVM.TipoCel;
                                            int Created_User = venta.Created_User;
                                            DateTime Created_Date = venta.Created_Date;

                                            //string sql = INSERT().ReplaceWithPropertyValues(CreDispositivoVM);
                                            //sql = sql.Replace(") VALUES", ",Propiedad,Estatus,EstatusBloqueo,TipoCel,Created_User,Created_Date) VALUES");
                                            //sql = sql.Replace(");", ",{Propiedad},{Estatus},{EstatusBloqueo},{TipoCel},{Created_User},{'Created_Date'} );");

                                            //sql = sql.Replace("{Propiedad}", Propiedad.ToString());
                                            //sql = sql.Replace("{Estatus}", Estatus.ToString());
                                            //sql = sql.Replace("{EstatusBloqueo}", EstatusBloqueo.ToString());
                                            //sql = sql.Replace("{TipoCel}", TipoCelular.ToString());
                                            //sql = sql.Replace("{Created_User}", Created_User.ToString());
                                            //sql = sql.Replace("{'Created_Date'}", "'" + Created_Date.ToString("yyyy-MM-dd hh:mm:ss.fff") + "'");

                                            //CreDispositivoVM.TAG = sql;

                                            vm.Add(CreDispositivoVM);

                                        }
                                    }
                                }

                            }

                        }
                    }

                }


            }


            return View(vm);

        }

        public ActionResult Detail(string Id = "")
        {
            if (string.IsNullOrEmpty(Id))
            {
                return RedirectToAction("Index");
            }

            List<CreDispositivoVM> items = new List<CreDispositivoVM>();
            int CreditoId = -1;
            if (int.TryParse(Id, out CreditoId))
            {
                foreach (var item in _CreDispositivoRepository.FindBy(a => a.CreditoId_FK == CreditoId).OrderBy(a => a.Created_Date))
                {
                    items.Add(new CreDispositivoVM(item));
                }
            }

            ViewBag.Id = Id;

            return View(items);
        }

        public ActionResult Update()
        {
            return View();
        }

        [HttpPost]
        public ActionResult UpdateA(string Auth)
        {
            if (!string.IsNullOrEmpty(Auth))
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    foreach (var credito in _CreCreditoRepository.All)
                    {
                        foreach (var dispositivo in _CreDispositivoRepository.FindBy(a => a.CreditoId_FK == credito.Id))
                        {
                            var descripcion = CreditInfo.DescripcionEquipoCredito(credito.Id);
                            dispositivo.DescripcionPOS = descripcion;
                            _CreDispositivoRepository.Edit(dispositivo);
                        }
                    }
                    _unitOfWork.Commit();
                    scope.Complete();
                }
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Update(string Auth)
        {
            if (!string.IsNullOrEmpty(Auth))
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    foreach (var credito in _CreCreditoRepository.All)
                    {
                        foreach (var dispositivo in _CreDispositivoRepository.FindBy(a => a.CreditoId_FK == credito.Id && a.CelArticulo == null))
                        {
                            var equipo = CreditInfo.EquipoCredito(credito.Id);
                            if (equipo != null)
                            {
                                dispositivo.DescripcionPOS = equipo.Description;
                                dispositivo.CelColor = equipo.Color;
                                dispositivo.CelCapacidad = equipo.ROM;
                                dispositivo.CelMarca = equipo.Marca;
                                dispositivo.CelModelo = equipo.Classification_2;
                                dispositivo.CelArticulo = equipo.Modelo;
                                dispositivo.CelCamaraTrasera = equipo.CamaraTrasera;
                                if (equipo.SistemaOperativo == null)
                                {
                                    dispositivo.TipoCel = TipoCel.Android;
                                }
                                else
                                {
                                    dispositivo.TipoCel = equipo.SistemaOperativo.Trim().ToLower().Contains("android") ? TipoCel.Android : TipoCel.iOS;
                                }
                                _CreDispositivoRepository.Edit(dispositivo);
                            }
                        }
                    }
                    _unitOfWork.Commit();
                    scope.Complete();
                }
            }
            return RedirectToAction("Index");
        }

        public ActionResult SetInventoryId()
        {

            List<CreDispositivoVM> vm = new List<CreDispositivoVM>();
            ICreditInfoService CreditInfo = new CreditInfoService();
            List<Dispositivo> dispositivos = new List<Dispositivo>();

            var creditos = _CreDispositivoRepository.All.Where(a => a.InventarioId_FK == 0).OrderBy(a => a.CreditoId_FK).ToList();
            if (creditos != null)
            {
                foreach (var item in dispositivos)
                    dispositivos.Add(new Dispositivo { CreditoId_Fk = item.CreditoId_Fk, Descripcion = item.Descripcion, Id = item.Id });


                foreach (var objDispositivo in dispositivos)
                {
                    CreCredito credito = _CreCreditoRepository.All.Where(a => a.Id == objDispositivo.CreditoId_Fk).FirstOrDefault();
                    if (credito != null)
                    {
                        var ventas = _CreSA_POSRepository.FindBy(a => a.CreditoId == objDispositivo.CreditoId_Fk).ToList().Select(a => a.SA_POSId).ToList();
                        if (ventas != null)
                        {
                            foreach (SA_POS venta in _SA_POSRepository.FindBy(a => ventas.Contains(a.Id) && (a.RetailTypeSaleId_FK == 5 || a.RetailTypeSaleId_FK == 25)).OrderBy(a => a.Created_Date))
                            {
                                POSVM POSVM = new POSVM(venta);
                                int CompanyId = venta.Cat_CompanyId_FK;

                                foreach (var item in POSVM.PosItems)
                                {
                                    int ItemId = item.ItemId.Value;
                                    var ItemData = _ArticleRepository.All.Where(a => a.Id == ItemId && a.Cat_CompanyId_FK == CompanyId).FirstOrDefault();
                                    var Price = venta.Total;
                                    var PrecioLista = item.Price;

                                    if (ItemData != null && ItemData.CreArticulo != null)
                                    {
                                        int WHS_WarehouseLotItemId = 0;
                                        foreach (var lotItem in item.Lst_SA_POSItemsLot)
                                        {

                                            WHS_WarehouseLotItemId = lotItem.WHS_LotItemId;
                                            Model.Warehouse_LotItem warehouse_LotItem = _Warehouse_LotItemRepository.All.Where(a => a.Id == WHS_WarehouseLotItemId &&
                                                                                                 a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId).FirstOrDefault();



                                            decimal UnitCost = warehouse_LotItem.Warehouse_Lot.UnitCost;

                                            var Marca = _BrandRepository.All.Where(a => a.Cat_CompanyId_FK == CompanyId && a.Id == ItemData.Cat_BrandId_FK).FirstOrDefault();

                                            if (warehouse_LotItem != null && Marca != null)
                                            {
                                                string _marca = Marca.Name;
                                                Model.CreDispositivo dispositivo = new Model.CreDispositivo
                                                {
                                                    Id = objDispositivo.Id,
                                                    CelMarca = _marca,
                                                    CostoOriginal = UnitCost,
                                                    PrecioOriginal = Convert.ToDecimal(Price),
                                                    PrecioLista = Convert.ToDecimal(PrecioLista),
                                                    CelModelo = ItemData.Classification_2.Name,
                                                    Created_Date = DateTime.Now,
                                                    Created_User = credito.Created_User,
                                                    CreditoId_FK = objDispositivo.CreditoId_Fk,
                                                    Estatus = EstatusDispositivo.Activo,
                                                    EstatusBloqueo = Model.EstatusBloqueo.Desbloqueado,
                                                    IMEI1 = warehouse_LotItem.NoSerie,
                                                    Propiedad = Model.PropiedadDispositivo.CityCell,
                                                    NumSerie = warehouse_LotItem.NoSerie,
                                                    TipoCel = (_marca.ToUpper().Contains("IPHONE") || _marca.ToUpper().Contains("APPLE")) ? Model.TipoCel.iOS : Model.TipoCel.Android,
                                                    DescripcionPOS = warehouse_LotItem.ArticleFullName,
                                                    CelArticulo = ItemData.Name,
                                                    CandadoId_FK = ItemData.CreArticulo.CandadoId_FK,
                                                    InventarioId_FK = warehouse_LotItem.Id
                                                };




                                                var CreDispositivoVM = new CreDispositivoVM(dispositivo);
                                                CreDispositivoVM.SA_POSId_FK = venta.Id;
                                                CreDispositivoVM.CelColor = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_1?.Name;
                                                CreDispositivoVM.CelModelo = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name;
                                                CreDispositivoVM.CelPantalla = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_3?.Name;
                                                CreDispositivoVM.CelRAM = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_4?.Name;
                                                CreDispositivoVM.CelROM = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_5?.Name;
                                                CreDispositivoVM.CelCamaraFrontal = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_6?.Name;
                                                CreDispositivoVM.CelCamaraTrasera = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_7?.Name;
                                                CreDispositivoVM.CelSistemaOperativo = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_8?.Name;
                                                CreDispositivoVM.CelProcesador = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_9?.Name;
                                                CreDispositivoVM.CelRed = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_10?.Name;
                                                CreDispositivoVM.CelBateria = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_11?.Name;
                                                CreDispositivoVM.CelHuella = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_12?.Name;
                                                CreDispositivoVM.CandadoDescripcion = ItemData.CreArticulo?.CandadoAsignado?.Nombre ?? string.Empty;
                                                CreDispositivoVM.CelCapacidad = warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Classification_5?.Name;



                                                int Propiedad = (int)CreDispositivoVM.Propiedad;
                                                int Estatus = (int)CreDispositivoVM.Estatus;
                                                int EstatusBloqueo = (int)CreDispositivoVM.EstatusBloqueo;
                                                int TipoCelular = (int)CreDispositivoVM.TipoCel;
                                                int Created_User = venta.Created_User;
                                                DateTime Created_Date = venta.Created_Date;

                                                //string sql = INSERT().ReplaceWithPropertyValues(CreDispositivoVM);
                                                //sql = sql.Replace(") VALUES", ",Propiedad,Estatus,EstatusBloqueo,TipoCel,Created_User,Created_Date) VALUES");
                                                //sql = sql.Replace(");", ",{Propiedad},{Estatus},{EstatusBloqueo},{TipoCel},{Created_User},{'Created_Date'} );");

                                                //sql = sql.Replace("{Propiedad}", Propiedad.ToString());
                                                //sql = sql.Replace("{Estatus}", Estatus.ToString());
                                                //sql = sql.Replace("{EstatusBloqueo}", EstatusBloqueo.ToString());
                                                //sql = sql.Replace("{TipoCel}", TipoCelular.ToString());
                                                //sql = sql.Replace("{Created_User}", Created_User.ToString());
                                                //sql = sql.Replace("{'Created_Date'}", "'" + Created_Date.ToString("yyyy-MM-dd hh:mm:ss.fff") + "'");

                                                //CreDispositivoVM.TAG = sql;

                                                vm.Add(CreDispositivoVM);

                                            }
                                        }
                                    }

                                }

                            }
                        }

                    }

                }
            }

            return View("ForCredit", vm.OrderBy(a => a.CreditoId_FK));

        }

        public ActionResult V()
        {
            return View();
        }

        public ActionResult Today(DateTime? date = null)
        {
            DateTime dt = date == null ? DateTime.Now : date.Value;
            DateTime StartDate = new DateTime(dt.Year, dt.Month, dt.Day);
            DateTime EndDate = StartDate.AddHours(23).AddMinutes(59).AddSeconds(59);
            //var i = new DateTime(dt.Year, dt.Month, dt.Day, 0, 0, 0);
            //var e = new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59);
            List<CreCreditoVM> vm = new List<CreCreditoVM>();
            foreach (var item in _CreCreditoRepository.All.AsNoTracking().Where(a => DbFunctions.TruncateTime(a.Created_Date) >= StartDate && DbFunctions.TruncateTime(a.Created_Date) <= EndDate).ToList())
            {
                var v = new CreCreditoVM(item);
                v.EsRenovacion = EsRenovacion(item.ClienteId_FK, item.Id);
                vm.Add(v);
            }

            ViewBag.Date = dt;

            return View(vm);
        }

        private bool EsRenovacion(int ClienteId_FK, int CreditoId_FK)
        {
            var credito_anterior = _CreCreditoRepository.All.AsNoTracking().OrderByDescending(a=>a.Created_Date).Where(a => a.ClienteId_FK == ClienteId_FK && a.Id != CreditoId_FK).FirstOrDefault();
            if (credito_anterior == null)
            {
                return false;
            }
            if (credito_anterior.Estatus == EstatusCredito.TerminadoCorrecto)
            {
                return true;
            }
            return false;
        } 

        internal class Dispositivo
        {
            public int Id { get; set; }
            public string Descripcion { get; set; }
            public int CreditoId_Fk { get; set; }
        }

        private string INSERT()
        {
            string sql = @"

INSERT INTO Tb_Cre_Dispositivo (CreditoId_FK
,InventarioId_FK
,IMEI1
,IMEI2
,NumSerie
,CelMarca
,CelModelo
,CelColor
,CelCapacidad
,CostoOriginal
,PrecioOriginal
,PrecioLista
,DescripcionPOS
,CelPantalla
,CelRAM
,CelCamaraFrontal
,CelCamaraTrasera
,CelSistemaOperativo
,CelProcesador
,CelRed
,CelBateria
,CelHuella
,CelArticulo
,CandadoId_FK) VALUES ({CreditoId_FK}
,{InventarioId_FK}
,'{IMEI1}'
,'{IMEI2}'
,'{NumSerie}'
,'{CelMarca}'
,'{CelModelo}'
,'{CelColor}'
,'{CelCapacidad}'
,{CostoOriginal}
,{PrecioOriginal}
,{PrecioLista}
,'{DescripcionPOS}'
,'{CelPantalla}'
,'{CelRAM}'
,'{CelCamaraFrontal}'
,'{CelCamaraTrasera}'
,'{CelSistemaOperativo}'
,'{CelProcesador}'
,'{CelRed}'
,'{CelBateria}'
,'{CelHuella}'
,'{CelArticulo}'
,{CandadoId_FK}
);

";
            return sql;
        }
    }
}