using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface ITemplateCreditoService
    {
        List<CreTemplateCredito> ListaTemplates();
        List<object> ListaArticulos();
        List<int> IdArticulosSeleccionadosTemplate(int TemplateId);
        int GuardarTemplate(CreTemplateCredito data, bool Update = false);
        CreTemplateCredito GetTemplate(int Id);
        List<CrePlazosTemplateCredito> PlazosTemplate(int Id);
        bool GuardarPlazosTemplate(List<CrePlazosTemplateCredito> data, int TemplateId, bool Update = false);
        bool GuardarArticulosSeleccionadosTemplate(string modelos, int TemplateCreditoId_FK, int CurrentUserId);
        bool GuardarArticulosSeleccionadosTemplate(string modelos, int TemplateCreditoId_FK, int CurrentUserId, bool ConservarActuales);
        List<CrePlazosArticuloTemplateCredito> PlazosArticulos(int? ArticuloId_FK = null, int? TemplateCreditoId_FK = null);
        List<CreArticulo> ArticulosTemplate(int TemplateId);
        bool GuardarPlazosArticulosTemplate(List<CrePlazosArticuloTemplateCredito> PlazosArticulo, int CurrentUserId);
        List<int> ModeloSocio(int TemplateCreditoId_FK, int WarehouseId, int Cat_CompanyId_FK);
        bool ActualizarPlazosArticulosTemplate(List<CrePlazosArticuloTemplateCredito> PlazosArticulo, int CurrentUserId);
        List <CrePlazosArticuloTemplateCredito> PlazosArticuloTemplateCredito(int TemplateCreditoId_FK);
        List<Warehouse> Sucursales(int TemplateId, int CurrentCompanyId);
        List<Warehouse> Sucursales(int CurrentCompanyId, 
            int? Zone, int? Division,
            int? Plaza, int? BranchClassification,
            int? BranchType);
        bool GuardarSucursalesSeleccionadosTemplate(string sucursales, int TemplateCreditoId_FK, int CurrentCompanyId, int CurrentUserId);
        bool EliminarArticuloTemplate(int TemplateCreditoId_FK, int ArticuloId_FK);
        bool AsignarSucursales(Dictionary<int, int> SucursalesTemplate, int CurrentCompanyId, int CurrentUserId);
    }

    public class TemplateCreditoService: ITemplateCreditoService
    {
        #region Properties
        protected readonly IUnitOfWork _unitOfWork;
        private readonly IEntityBaseRepository<Plaza> _PlazaRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<CreArticulo> _CreArticuloRepository;
        private readonly IEntityBaseRepository<CreArticuloSocio> _CreArticuloSocioRepository;
        private readonly IEntityBaseRepository<CreTemplateCredito> _CreTemplateCreditoRepository;
        private readonly IEntityBaseRepository<CrePlazosTemplateCredito> _CrePlazosTemplateCreditoRepository;
        private readonly IEntityBaseRepository<CreArticuloTemplateCredito> _CreArticuloTemplateCreditoRepository;
        private readonly IEntityBaseRepository<CrePlazosArticuloTemplateCredito> _CrePlazosArticuloTemplateCreditoRepository;
        #endregion

        public TemplateCreditoService(IUnitOfWork unitOfWork
            , IEntityBaseRepository<Plaza> PlazaRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<CreArticulo> CreArticuloRepository
            , IEntityBaseRepository<CreArticuloSocio> CreArticuloSocioRepository
            , IEntityBaseRepository<CreTemplateCredito> CreTemplateCreditoRepository
            , IEntityBaseRepository<CrePlazosTemplateCredito> CrePlazosTemplateCreditoRepository
            , IEntityBaseRepository<CreArticuloTemplateCredito> CreArticuloTemplateCreditoRepository
            , IEntityBaseRepository<CrePlazosArticuloTemplateCredito> CrePlazosArticuloTemplateCreditoRepository
        )
        {
            _unitOfWork = unitOfWork;
            _PlazaRepository = PlazaRepository;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseRepository = WarehouseRepository;
            _CreArticuloRepository = CreArticuloRepository;
            _CreArticuloSocioRepository = CreArticuloSocioRepository;
            _CreTemplateCreditoRepository = CreTemplateCreditoRepository;
            _CrePlazosTemplateCreditoRepository = CrePlazosTemplateCreditoRepository;
            _CreArticuloTemplateCreditoRepository = CreArticuloTemplateCreditoRepository;
            _CrePlazosArticuloTemplateCreditoRepository = CrePlazosArticuloTemplateCreditoRepository;

        }

        public List<CreTemplateCredito> ListaTemplates()
        {
            try
            {
                return _CreTemplateCreditoRepository.All.AsNoTracking().ToList();
            }
            catch { }
            return new List<CreTemplateCredito>();
        }

        public List<object> ListaArticulos()
        {
            List<object> result = new List<object>();

            foreach (var item in _CreArticuloRepository.All.AsNoTracking().ToList())
            {
                result.Add(new
                {
                    Id = item.Id,
                    Codigo = item.Codigo,
                    Modelo = item.Modelo,
                    Activo = item.Activo,
                    MarcaId_FK = item.MarcaId_FK,
                    Marca = item.Marca.Nombre
                });
            }
            return result;
        }

        public List<int> IdArticulosSeleccionadosTemplate(int TemplateId)
        {
            try
            {
                return _CreArticuloTemplateCreditoRepository.All.AsNoTracking().Where(a => a.TemplateCreditoId_FK == TemplateId).Select(a => a.ArticuloId_FK).ToList();
            }
            catch { }

            return new List<int>();
        }

        public int GuardarTemplate(CreTemplateCredito template, bool Update = false)
        {
            try
            {
                if (Update)
                {
                    _CreTemplateCreditoRepository.Edit(template);
                }
                else
                {
                    _CreTemplateCreditoRepository.Add(template);
                }
                _unitOfWork.Commit();
                return template.Id;
            }
            catch { }
            return 0;
        }

        public CreTemplateCredito GetTemplate(int Id)
        {
            try
            {
                return _CreTemplateCreditoRepository.All.AsNoTracking().Where(a => a.Id == Id).FirstOrDefault();
            }
            catch { }
            return null;
        }

        public List<CrePlazosTemplateCredito> PlazosTemplate(int Id)
        {
            try
            {
                return _CrePlazosTemplateCreditoRepository.All.AsNoTracking().OrderBy(a => a.Semanas).Where(a => a.TemplateCreditoId_FK == Id).ToList();
            }
            catch { }
            return new List<CrePlazosTemplateCredito>();
        }

        public bool GuardarPlazosTemplate(List<CrePlazosTemplateCredito> data, int TemplateId, bool Update)
        {
            try
            {
                _CrePlazosTemplateCreditoRepository.DeleteWhere(a => a.TemplateCreditoId_FK == TemplateId);
                _unitOfWork.Commit();
                foreach (var item in data)
                {
                    _CrePlazosTemplateCreditoRepository.Add(item);
                }
                _unitOfWork.Commit();
                return true;
            }
            catch { }
            return false;
        }

        public bool GuardarArticulosSeleccionadosTemplate(string modelos, int TemplateCreditoId_FK, int CurrentUserId)
        {
            try
            {


                if (PrepararTablas(TemplateCreditoId_FK))
                {
                    int ArticuloId_FK = 0;
                    var articulos = modelos.Split(',');

                    var plazosTemplate = _CreTemplateCreditoRepository.GetSingle(a => a.Id == TemplateCreditoId_FK).PlazosTemplate;

                    foreach (var articulo in articulos)
                    {
                        if (!string.IsNullOrEmpty(articulo))
                        {
                            ArticuloId_FK = Convert.ToInt32(articulo);

                            var articulo_template = new CreArticuloTemplateCredito
                            {
                                ArticuloId_FK = ArticuloId_FK,
                                TemplateCreditoId_FK = TemplateCreditoId_FK,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId
                            };
                            _CreArticuloTemplateCreditoRepository.Add(articulo_template);
                            _unitOfWork.Commit();

                            foreach (var plazo in plazosTemplate)
                            {
                                var plazo_articulo_template = new CrePlazosArticuloTemplateCredito
                                {
                                    ArticuloTemplateCreditoId_FK = articulo_template.Id,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId,
                                    Semanas = plazo.Semanas,
                                    Enganche = plazo.Enganche,
                                    Interes = plazo.Interes,
                                    ArticuloId_FK = ArticuloId_FK,
                                    TemplateCreditoId_FK = TemplateCreditoId_FK
                                };
                                _CrePlazosArticuloTemplateCreditoRepository.Add(plazo_articulo_template);
                            }
                            _unitOfWork.Commit();
                        }
                    }

                }

                return true;
            }
            catch { }
            return false;
        }

        public bool GuardarArticulosSeleccionadosTemplate(string modelos, int TemplateCreditoId_FK, int CurrentUserId, bool ConservarActuales)
        {
            try
            {
                bool _tablasListas = true;
                if (!ConservarActuales)
                {
                    _tablasListas = PrepararTablas(TemplateCreditoId_FK);
                }

                if (_tablasListas)
                {

                    int ArticuloId_FK = 0;
                    var articulos = modelos.Split(',');

                    var plazosTemplate = _CreTemplateCreditoRepository.GetSingle(a => a.Id == TemplateCreditoId_FK).PlazosTemplate;
                    var articulos_actuales = _CreArticuloTemplateCreditoRepository.All.AsNoTracking().Where(a => a.TemplateCreditoId_FK == TemplateCreditoId_FK).ToList();

                    foreach (var articulo in articulos)
                    {
                        if (!string.IsNullOrEmpty(articulo))
                        {
                            ArticuloId_FK = Convert.ToInt32(articulo);

                            if (articulos_actuales.FirstOrDefault(a => a.ArticuloId_FK == ArticuloId_FK) == null)
                            {
                                var articulo_template = new CreArticuloTemplateCredito
                                {
                                    ArticuloId_FK = ArticuloId_FK,
                                    TemplateCreditoId_FK = TemplateCreditoId_FK,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId
                                };
                                _CreArticuloTemplateCreditoRepository.Add(articulo_template);
                                _unitOfWork.Commit();

                                foreach (var plazo in plazosTemplate)
                                {
                                    var plazo_articulo_template = new CrePlazosArticuloTemplateCredito
                                    {
                                        ArticuloTemplateCreditoId_FK = articulo_template.Id,
                                        Created_Date = DateTime.Now,
                                        Created_User = CurrentUserId,
                                        Semanas = plazo.Semanas,
                                        Enganche = plazo.Enganche,
                                        Interes = plazo.Interes,
                                        ArticuloId_FK = ArticuloId_FK,
                                        TemplateCreditoId_FK = TemplateCreditoId_FK
                                    };
                                    _CrePlazosArticuloTemplateCreditoRepository.Add(plazo_articulo_template);
                                }
                                _unitOfWork.Commit();

                            }

                        }
                    }

                }



                return true;
            }
            catch { }
            return false;
        }

        public bool GuardarPlazosArticulosTemplate(List<CrePlazosArticuloTemplateCredito> PlazosArticulo, int CurrentUserId)
        {
            try
            {

                var articulo = PlazosArticulo.FirstOrDefault();
                int TemplateCreditoId_FK = articulo.TemplateCreditoId_FK.Value;

                if (PrepararTablas(TemplateCreditoId_FK))
                {
                    var articulo_template = new CreArticuloTemplateCredito
                    {
                        ArticuloId_FK = articulo.ArticuloId_FK.Value,
                        TemplateCreditoId_FK = TemplateCreditoId_FK,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };

                    _CreArticuloTemplateCreditoRepository.Add(articulo_template);

                    _unitOfWork.Commit();

                    GuardarPlazosArticuloTemplate(articulo_template.Id, PlazosArticulo, CurrentUserId);

                }

                return true;
            }
            catch(Exception) { }

            return false;
        }

        public bool GuardarPlazosArticuloTemplate(int ArticuloTemplateCreditoId_FK, List<CrePlazosArticuloTemplateCredito> PlazosArticulo, int CurrentUserId)
        {
            try
            {
                foreach (var plazo in PlazosArticulo)
                {
                    var plazo_articulo_template = new CrePlazosArticuloTemplateCredito
                    {
                        ArticuloTemplateCreditoId_FK = ArticuloTemplateCreditoId_FK,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        Semanas = plazo.Semanas,
                        Enganche = plazo.Enganche,
                        Interes = plazo.Interes,
                        ArticuloId_FK = plazo.ArticuloId_FK,
                        TemplateCreditoId_FK = plazo.TemplateCreditoId_FK
                    };
                    _CrePlazosArticuloTemplateCreditoRepository.Add(plazo_articulo_template);
                }
                _unitOfWork.Commit();
                return true;

            }
            catch { }
            return false;
        }

        public List<CrePlazosArticuloTemplateCredito> PlazosArticulos(int? ArticuloId_FK = null, int? TemplateCreditoId_FK = null)
        {

            if (ArticuloId_FK != null)
            {
                return _CrePlazosArticuloTemplateCreditoRepository.All.AsNoTracking().Where(a=>a.ArticuloId_FK == ArticuloId_FK).ToList();
            }

            if (TemplateCreditoId_FK != null)
            {
                return _CrePlazosArticuloTemplateCreditoRepository.All.AsNoTracking().Where(a => a.TemplateCreditoId_FK == TemplateCreditoId_FK).ToList();
            }

            return new List<CrePlazosArticuloTemplateCredito>();
        }

        public List<CreArticulo> ArticulosTemplate(int TemplateId)
        {
            List<int> ArticulosSeleccionados = IdArticulosSeleccionadosTemplate(TemplateId);
            return _CreArticuloRepository.All.AsNoTracking().Where(a => ArticulosSeleccionados.Contains(a.Id)).ToList();
        }

        public List<int> ModeloSocio(int TemplateCreditoId_FK, int WarehouseId, int Cat_CompanyId_FK)
        {
            List<int> result = null;
            var wh = _WarehouseRepository.All.AsNoTracking().Where(a => a.Cre_TemplateCredito_FK == TemplateCreditoId_FK && a.Cat_CompanyId_FK == Cat_CompanyId_FK && a.Id == WarehouseId).FirstOrDefault();
            if (wh != null)
            {
                int? CreSocioId_FK = wh.Cre_SocioId_FK.Value;
                if (CreSocioId_FK != null)
                {
                    result = _CreArticuloSocioRepository.All.AsNoTracking().Where(a => a.SocioId_FK == CreSocioId_FK).Select(a => a.ArticuloId_FK).ToList();
                }
            }
            return result;
        }

        private bool PrepararTablas(int TemplateCreditoId_FK)
        {
            try
            {
                var articulos_actuales = _CreArticuloTemplateCreditoRepository.All.AsNoTracking().Where(a => a.TemplateCreditoId_FK == TemplateCreditoId_FK).ToList();
                foreach (var articulo_actual in articulos_actuales)
                {
                    foreach(var item in _CrePlazosArticuloTemplateCreditoRepository.All.Where(a => a.TemplateCreditoId_FK == TemplateCreditoId_FK && a.ArticuloId_FK == articulo_actual.ArticuloId_FK))
                    {
                        _CrePlazosArticuloTemplateCreditoRepository.Delete(item);
                    }
                }
                _unitOfWork.Commit();

                foreach (var articulo_actual in articulos_actuales)
                {
                    foreach(var item in _CreArticuloTemplateCreditoRepository.All.Where(a => a.TemplateCreditoId_FK == TemplateCreditoId_FK && a.ArticuloId_FK == articulo_actual.ArticuloId_FK))
                    {
                        _CreArticuloTemplateCreditoRepository.Delete(item);
                    }
                }
                _unitOfWork.Commit();

                return true;
            }
            catch { }
            
            return false;

        }

        public bool ActualizarPlazosArticulosTemplate(List<CrePlazosArticuloTemplateCredito> PlazosArticulo, int CurrentUserId)
        {
            try
            {

                var Critera = PlazosArticulo.FirstOrDefault();

                List<int> IdsActuales = _CrePlazosArticuloTemplateCreditoRepository.
                    All.Where(a => a.ArticuloId_FK == Critera.ArticuloId_FK
                                    && a.TemplateCreditoId_FK == Critera.TemplateCreditoId_FK
                                    && a.ArticuloTemplateCreditoId_FK == Critera.ArticuloTemplateCreditoId_FK
                                    ).Select(a => a.Id).ToList();


                foreach(var articulo in PlazosArticulo)
                {
                    if (articulo.Id == 0)
                    {
                        // Crear registro inexistente con los datos ingresados en la pantalla web
                        CrePlazosArticuloTemplateCredito NewItem = new CrePlazosArticuloTemplateCredito();
                        if (NewItem != null)
                        {
                            NewItem.ArticuloId_FK = Critera.ArticuloId_FK;
                            NewItem.TemplateCreditoId_FK = Critera.TemplateCreditoId_FK;
                            NewItem.ArticuloTemplateCreditoId_FK = Critera.ArticuloTemplateCreditoId_FK;
                            NewItem.Semanas = articulo.Semanas;
                            NewItem.Interes = articulo.Interes;
                            NewItem.Enganche = articulo.Enganche;

                            NewItem.Created_Date = DateTime.Now;
                            NewItem.Created_User = CurrentUserId;
                            _CrePlazosArticuloTemplateCreditoRepository.Add(NewItem);
                        }

                    } else
                    {
                        // Modificar el registro existente
                        CrePlazosArticuloTemplateCredito item = _CrePlazosArticuloTemplateCreditoRepository.All.Where(a => a.Id == articulo.Id).FirstOrDefault();
                        if (item != null)
                        {

                            item.Semanas = articulo.Semanas;
                            item.Interes = articulo.Interes;
                            item.Enganche = articulo.Enganche;

                            item.Modified_Date = DateTime.Now;
                            item.Modified_User = CurrentUserId;
                            _CrePlazosArticuloTemplateCreditoRepository.Edit(item);
                        }

                    }
                }

                // Eliminar registros de la base de datos que se "eliminaron" en la pantalla web
                foreach (var Id in IdsActuales)
                {
                    var articulo = PlazosArticulo.FirstOrDefault(a => a.Id == Id);
                    if( articulo == null)
                    {
                        _CrePlazosArticuloTemplateCreditoRepository.DeleteWhere(a => a.Id == Id);
                    }
                }

                _unitOfWork.Commit();
                
                return true;
            }
            catch (Exception ex) { }
            return false;
        }

        public List<CrePlazosArticuloTemplateCredito> PlazosArticuloTemplateCredito(int TemplateCreditoId_FK)
        {
            return _CrePlazosArticuloTemplateCreditoRepository.All.AsNoTracking().Where(a => a.TemplateCreditoId_FK == TemplateCreditoId_FK).ToList();
        }

        public List<Warehouse> Sucursales(int TemplateId, int CurrentCompanyId)
        {
            return _WarehouseRepository.All.AsNoTracking().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId).ToList();
        }

        public List<Warehouse> Sucursales(int CurrentCompanyId, 
            int? Zone, int? Division,
            int? Plaza, int? BranchClassification,
            int? BranchType)
        {
            List<Warehouse> Result = new List<Warehouse>();
            try
            {
                Result = _WarehouseRepository.GetAll()
                .Where(a =>
                    a.Cat_CompanyId_FK == CurrentCompanyId
                    && (Zone == null || a.Cat_ZoneId_FK == Zone)
                    && (Division == null || a.Cat_DivisionId_FK == Division)
                    && (Plaza == null || a.Cat_PlazaId_FK == Plaza)
                    && (BranchClassification == null || a.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || a.Cat_BranchTypeId_FK == BranchType)
                ).ToList();

            }
            catch { }

            return Result;

        }

        public bool GuardarSucursalesSeleccionadosTemplate(string sucursales, int TemplateCreditoId_FK, int CurrentCompanyId, int CurrentUserId)
        {
            try
            {

                foreach(var sucursal in _WarehouseRepository.All.Where(a=> a.Cat_CompanyId_FK == CurrentCompanyId && a.Cre_TemplateCredito_FK == TemplateCreditoId_FK))
                {
                    sucursal.Cre_TemplateCredito_FK = null;
                }
                _unitOfWork.Commit();

                var items = sucursales.Split(',');

                foreach(var item in items)
                {
                    if (string.IsNullOrEmpty(item)) continue;
                    int SucursalId = Convert.ToInt32(item);
                    var sucursal = _WarehouseRepository.All.Where(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Id == SucursalId).FirstOrDefault();
                    if (sucursal != null)
                    {
                        sucursal.Cre_TemplateCredito_FK = TemplateCreditoId_FK;
                    }
                }
                _unitOfWork.Commit();
                return true;
            }
            catch { }
            return false;
        }

        public bool AsignarSucursales(Dictionary<int, int> SucursalesTemplate, int CurrentCompanyId, int CurrentUserId)
        {
            try
            {
                foreach( var item in SucursalesTemplate)
                {
                    var sucursal = _WarehouseRepository.All.Where(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Id == item.Key).FirstOrDefault();
                    if (sucursal != null)
                    {
                        sucursal.Modified_Date = DateTime.Now;
                        sucursal.Modified_User = CurrentUserId;
                        sucursal.Cre_TemplateCredito_FK = item.Value;

                        if (item.Value == 0)
                            sucursal.Cre_TemplateCredito_FK = null;
                    }
                }
                _unitOfWork.Commit();
                return true;
            }
            catch { }
            return false;
        }

        public bool EliminarArticuloTemplate(int TemplateCreditoId_FK, int ArticuloId_FK)
        {
            try
            {
                var articulo_actual = _CreArticuloTemplateCreditoRepository.GetSingle(a => a.TemplateCreditoId_FK == TemplateCreditoId_FK && a.ArticuloId_FK == ArticuloId_FK);
                if (articulo_actual != null)
                {
                    _CrePlazosArticuloTemplateCreditoRepository.DeleteWhere(a => a.TemplateCreditoId_FK == TemplateCreditoId_FK && a.ArticuloId_FK == articulo_actual.ArticuloId_FK);
                    _CreArticuloTemplateCreditoRepository.Delete(articulo_actual);
                }
                _unitOfWork.Commit();
            }
            catch { return false; }
            return true;
        }
    }
}
