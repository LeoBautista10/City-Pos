using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.ViewModels;
using ITNS.ERP.Web.Api.ViewModels.Warehouse;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Warehouses
{
    [Authorize]
    [RoutePrefix("api/documentwarehouses")]
    public class DocumentWarehousesController : BaseAPIController
    {

        #region Propiedades
        private readonly IEntityBaseRepository<DocumentWarehouse> _DocumentWarehouseRepository;
        private readonly IEntityBaseRepository<DocumentWarehouseItemLot> _DocumentWarehouseItemLotRepository;
        private readonly IEntityBaseRepository<Warehouse_Thicknesses> _Warehouse_ThicknessesRepository;
        #endregion
        #region Constructos
        public DocumentWarehousesController(IUnitOfWork unitOfWork,
            IEntityBaseRepository<Model.DocumentWarehouse> DocumentWarehouseRepository
            , IEntityBaseRepository<Model.DocumentWarehouseItemLot> DocumentWarehouseItemLotRepository
            , IEntityBaseRepository<Warehouse_Thicknesses> Warehouse_ThicknessesRepository
            ) : base(unitOfWork)
        {
            _DocumentWarehouseRepository = DocumentWarehouseRepository;
            _DocumentWarehouseItemLotRepository = DocumentWarehouseItemLotRepository;
            _Warehouse_ThicknessesRepository = Warehouse_ThicknessesRepository;
        }


        #endregion

        #region Actions

        /// <summary>
        /// Busca un voucher en la DB recibiendo un folio
        /// </summary>
        /// <remarks>
        ///Busca un voucher en la DB
        /// </remarks>
        /// <param name="Voucher"> .</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>


        //[ActionName("searchmaterialvoucher")]
        [Route("searchmaterialvoucher")]
        [HttpGet]
        public HttpResponseMessage SearchMaetialVoucher(int FolioVoucher)
        {
            string JsonData = "";
            
            try
            {
                List<ViewModels.Warehouse.DocumentWarehousesVM> DW_Lst = new List<ViewModels.Warehouse.DocumentWarehousesVM>();
                var DW_Data = _DocumentWarehouseItemLotRepository.FindBy(a => a.DocumentWarehouseItem.DocumentWarehouse.Folio==FolioVoucher).ToList();

                if (DW_Data == null || DW_Data.Count<=0)
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, string.Format("No se encontraron resultados para el vale = {0}", FolioVoucher));

                  
                
                    //return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se encontraron datos");

                foreach (var item in DW_Data)
                {
                    decimal returned = item.ReturnDocumentWarehouseItem.Select(a => a.Quantity).DefaultIfEmpty(0).Sum();
                    if ((item.Quantity - returned) > 0)
                        DW_Lst.Add(new ViewModels.Warehouse.DocumentWarehousesVM(item, returned));
                }

                JsonData = JsonConvert.SerializeObject(DW_Lst);

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }

            return Request.CreateResponse(HttpStatusCode.OK, JsonData);
        }

        /// <summary>
        /// validar un voucher 
        /// </summary>
        /// <remarks>
        ///Valida vouchers que esten activos y sin lecturas para trabajarlos
        /// </remarks>
        /// <param name="Voucher"> .</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>

        //[ActionName("validateproductreadings")]
        [Route("validateproductreadings")]
        [HttpGet]
        public HttpResponseMessage ValidateProductReadings(int WarehouseLotItemId, int DocumentWarehouseId)
        {
            try
            {
                var DataWarehouse_Thicknesses = _Warehouse_ThicknessesRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == WarehouseLotItemId && a.DcW_DocumentWarehouseId_FK == DocumentWarehouseId);

                if (DataWarehouse_Thicknesses == null)
                    return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.NotFound);
                    


                return Request.CreateResponse(DataWarehouse_Thicknesses.Any());
            }
            catch 
            {

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
            
        }
        /// <summary>
        /// Crea un nuevo objeto en la BD.
        /// </summary>
        /// <remarks>
        ///Agrega Lecturas de espesores a la base de datos 
        /// </remarks>
        /// <param name="Lectura voucher">Objeto a crear en la BD.</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="201">Created. Objeto correctamente creado en la BD.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>

        [ActionName("savereadings")]
        [HttpPost]
        public HttpResponseMessage SaveReadings(Warehouse_ThicknessesVM vm)
        {
            try
            {
                if (!ModelState.IsValid)
                {

                    
                    var errors = ModelState.Where(o => o.Value.Errors.Count != 0).SelectMany(o => o.Value.Errors, (a, b) => new { a.Key, Error = b }).Select(o => new ServiceError
                    {
                        Target = o.Key,
                        Message = !string.IsNullOrWhiteSpace(o.Error.ErrorMessage) ? o.Error.ErrorMessage : o.Error.Exception?.Message
                    }).ToArray();

                    return Request.CreateResponse(HttpStatusCode.BadRequest, new ServiceError { Message = "Bad request", Errors = errors });

                }

                    Warehouse_Thicknesses _Thicknesses = new Warehouse_Thicknesses() {
                        WHS_WarehouseLotItemId_FK = vm.WHS_WarehouseLotItemId.Value,
                        DcW_DocumentWarehouseId_FK = vm.DcW_DocumentWarehouseId.Value,
                        Plates = vm.Plates.Value,
                        PlatesToRead = vm.PlatesToRead.Value,
                        ToleranceA =vm.ToleranceA.Value,
                        ToleranceB = vm.ToleranceB.Value,
                        MachineName = vm.MachineName,
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now
                    };

                    //_Thicknesses.Warehouse_ThicknessesItem=

                    ICollection<Warehouse_ThicknessesItem> lst = new List<Warehouse_ThicknessesItem>();
                    ICollection<Warehouse_Thicknesses_Historical> lst_historical = new List<Warehouse_Thicknesses_Historical>();
                    if (vm.Lst_Warehouse_ThicknessesItem != null)
                    {
                        foreach(var item in vm.Lst_Warehouse_ThicknessesItem)
                        {
                            lst.Add(new Warehouse_ThicknessesItem() {
                                WHS_ThicknessesId_FK = _Thicknesses.Id,
                                Plate = item.Plate.Value,
                                Index = item.Index.Value,
                                Reading_A = item.Reading_A.Value,
                                Reading_B = item.Reading_B.Value,
                                Reading_C = item.Reading_C.Value,
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now
                            });
                        }
                    }

                    foreach(var item in vm.Lst_Warehouse_ThicknessesItem_Historical)
                    {
                        lst_historical.Add(new Warehouse_Thicknesses_Historical()
                        {
                            WHS_ThicknessesId_FK = _Thicknesses.Id,
                            Plate = item.Plate.Value,
                            Index = item.Index.Value,
                            Reading_A = item.Reading_A.Value,
                            Reading_B = item.Reading_B.Value,
                            Reading_C = item.Reading_C.Value,
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now

                        });
                    }

                    _Thicknesses.Warehouse_ThicknessesItem = lst;
                    _Thicknesses.Warehouse_Thicknesses_Historical= lst_historical;

                    _Warehouse_ThicknessesRepository.Add(_Thicknesses);
                    _unitOfWork.Commit();

                return    Request.CreateResponse(HttpStatusCode.Created);
                
         

            }
            catch (Exception)
            {

              return  Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }

        #endregion
    }
}
