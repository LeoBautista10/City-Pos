using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.Helpers;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Catalog;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Inventory;
using ITNS.ERP.Web.Api.ViewModels;
using ITNS.ERP.Web.Api.ViewModels.Catalogs;
using ITNS.ERP.Web.Api.ViewModels.Inventory;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers
{
    [Authorize]
    [RoutePrefix("api/inventory")]
    public class InventoryController : BaseAPIController
    {
        #region Propierties
        private readonly IEntityBaseRepository<Inventory> _InventoryRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasureRepository;
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasureConversionRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Model.Type> _TypeRepository;
        private readonly IEntityBaseRepository<Model.Class> _ClassRepository;
        private readonly IEntityBaseRepository<Model.SubGroup> _SubGroupRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IComboBox _IComboBox;

        
        #endregion

        #region Constructor
        public InventoryController(
            IEntityBaseRepository<Inventory> InventoryRepository,
      IEntityBaseRepository<Sale> SaleRepository,
      IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository,
      IEntityBaseRepository<Article> ArticleRepository,
      IEntityBaseRepository<UnitOfMeasure> UnitOfMeasureRepository,
      IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasureConversionRepository,
      IEntityBaseRepository<Customer> CustomerRepository,
      IEntityBaseRepository<Warehouse> WarehouseRepository,
      IEntityBaseRepository<Company> CompanyRepository,
       IEntityBaseRepository<WarehouseItem> WarehouseItemRepository,
        IEntityBaseRepository<Provider> ProviderRepository,
        IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository,
        IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository,
        IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository,
        IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository,
         IEntityBaseRepository<Model.Type> TypeRepository,
         IEntityBaseRepository<Model.Class> ClassRepository,
         IEntityBaseRepository<Model.SubGroup> SubGroupRepository,
         IEntityBaseRepository<Parameter> ParameterRepository,

      IComboBox IComboBox,
        IUnitOfWork unitOfWork
  ) : base(unitOfWork)
        {
            _InventoryRepository = InventoryRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _ArticleRepository = ArticleRepository;
            _UnitOfMeasureRepository = UnitOfMeasureRepository;
            _UnitOfMeasureConversionRepository = UnitOfMeasureConversionRepository;
            _WarehouseRepository = WarehouseRepository;
            _CompanyRepository = CompanyRepository;
            _IComboBox = IComboBox;
            _ProviderRepository = ProviderRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _TypeRepository = TypeRepository;
            _ClassRepository = ClassRepository;
            _SubGroupRepository = SubGroupRepository;
            _ParameterRepository = ParameterRepository;

        }
        #endregion


        #region Actions
        /// <summary>
        /// Crea un nuevo objeto en la BD.
        /// </summary>
        /// <remarks>
        ///Agrega inventario a la base de datos de la compania que se le indique
        /// </remarks>
        /// <param name="Inventario">Objeto a crear en la BD.</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="201">Created. Objeto correctamente creado en la BD.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>

        [ActionName("newinventory")]
        [HttpPost]
        [Authorize]
        public  HttpResponseMessage Create(InventoryVM InventoryVM)
        {
            try
            {

                if(!ModelState.IsValid)
                {

                    Request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
                    var errors = ModelState.Where(o => o.Value.Errors.Count != 0).SelectMany(o => o.Value.Errors, (a, b) => new { a.Key, Error = b }).Select(o => new ServiceError
                    {
                        Target = o.Key,
                        Message = !string.IsNullOrWhiteSpace(o.Error.ErrorMessage) ? o.Error.ErrorMessage : o.Error.Exception?.Message
                    }).ToArray();

                    return Request.CreateResponse(HttpStatusCode.BadRequest, new ServiceError { Message = "Bad request", Errors = errors });
                }


                

                Company DataCompany = _CompanyRepository.GetSingle(a => a.RFC == InventoryVM.RFC);

                int CompanyId = 0;
                if (DataCompany == null)
                    ModelState.AddModelError("RFC", "No se encontro una compañia ligada a este RFC");
                else
                    CompanyId = DataCompany.Id;
                
                int Index = 0;

                List<InventoryItemsFullField> itemsFullField = new List<InventoryItemsFullField>();

                foreach (var item in InventoryVM.Items)
                {
                    var ItemFullField =new  InventoryItemsFullField(item);
                    
                    Index++;
                    var WarehouseMP = _WarehouseRepository.GetSingle(a => a.Code == item.WarehouseCode);

                    if (WarehouseMP == null)
                        ModelState.AddModelError("item.WarehouseCode", Resource.NoDataFound);
                    else
                        ItemFullField.WarehouseId = WarehouseMP.Id;

                    var UM = _UnitOfMeasureRepository.GetSingle(a => a.Code == item.UMCode);

                    if (UM != null)
                        ItemFullField.UnitOfMeasureId = UM.Id;
                    else
                        ModelState.AddModelError("item.UMCode", Resource.NoDataFound);


                    if (!ModelState.IsValid)
                    {
                        Request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
                        var errors = ModelState.Where(o => o.Value.Errors.Count != 0).SelectMany(o => o.Value.Errors, (a, b) => new { a.Key, Error = b }).Select(o => new ServiceError
                        {
                            Target = o.Key,
                            Message = !string.IsNullOrWhiteSpace(o.Error.ErrorMessage) ? o.Error.ErrorMessage : o.Error.Exception?.Message
                        }).ToArray();

                        return Request.CreateResponse(HttpStatusCode.BadRequest, new ServiceError
                        {
                            Message = "Bad request",
                            Errors = errors
                        });

                    }

                    var article = _ArticleRepository.GetSingle(a => a.Code == item.ItemSku);
                    if (article == null)
                    {
                        

                        Article NewArticle = new Article();

                        ArticleVM articleVM = new ArticleVM()
                        {
                            Code = item.ItemSku,
                            Name = item.Description,
                            NameUS = item.Description,
                            Description = item.Description,
                            DescriptionUS = item.Description,
                            SAT_ProdServ_Key = "",
                            SAT_ProdServ_KeyDescription = "",
                            Active = true,
                            NumberDays = 0,
                            Inventory = true,
                            TariffFraction = "",
                            TypeProduct = 1,
                            UnitOfMeasureId = ItemFullField.UnitOfMeasureId,
                            TypeId = _TypeRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Id,
                            ClassId = _ClassRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Id,
                            SubgroupId = _SubGroupRepository.FindBy(a=>a.Cat_CompanyId_FK==CurrentCompanyId).FirstOrDefault().Id
                        ,
                            AverageCost = item.SpecificCost,
                            WarehouseIds = new List<int>
                        {
                            ItemFullField.WarehouseId.Value
                        }
                            ,
                            Lot =(item.Lot==0),
                            Serialized = false,
                            IsAsset = false,
                        };

                        NewArticle.UpdateArticle(articleVM, CurrentCompanyId, CurrentUserId, true);
                        NewArticle.Name = item.IDZoho;
                        NewArticle.NameUS = item.IDZoho;
                        _ArticleRepository.Add(NewArticle);
                        _unitOfWork.Commit();

                        ItemFullField.ArticleId = NewArticle.Id;
                        //se crea
                    }
                    else
                        ItemFullField.ArticleId = article.Id;

                    var Provider = _ProviderRepository.GetSingle(a => a.RFC == item.RFCProvider);

                    if (Provider == null)
                    {
                        int PayTermId = int.Parse(_IComboBox.GetPaymentTerm(CompanyId, true).FirstOrDefault().Value);
                        Provider newProvider = new Provider
                        {
                            Cat_CompanyId_FK = CompanyId,
                            Foreign = false,
                            RFC = item.RFCProvider,
                            Code = _ProviderRepository.NextCode(CompanyId).ToString(),
                            Name = item.ProviderName,
                            LegalName=item.ProviderName,
                            Cat_PaymentTermId_FK = PayTermId,
                            Cat_CurrencyId_FK = int.Parse(_IComboBox.GetCurrency(true).FirstOrDefault().Value),
                            ProviderForInvoice=false,
                            NoLimitCXP = false,
                            ProviderIssuesInvoices =false,
                            Cat_AccountId_FK = int.Parse(_IComboBox.GetAccount(CompanyId, true).FirstOrDefault().Value),
                            Cat_CityId_FK=DataCompany.Cat_CityId_FK,
                            Street=DataCompany.Street,
                            OutdoorNumber=DataCompany.OutdoorNumber,
                            InteriorNumber=DataCompany.InteriorNumber,
                            ReferenceStreet=DataCompany.ReferenceStreet,
                            Colony=DataCompany.Colony,
                            PostalCode=DataCompany.PostalCode,
                             PhoneNumber=DataCompany.PhoneNumber,
                            Admin_UserManagerId_FK = int.Parse(_IComboBox.GetUserByCompany(CompanyId).FirstOrDefault().Value),
                            UserInSystem=false,
                            Active=true,
                            Indirect=false,
                            Retention=false,
                            Factoring=false,
                            CustomsBroker=false,
                            ExternalEmailSend=false,
                            Created_Date=DateTime.Now,
                            Created_User=CurrentUserId,
                            Contact_Name="xxx"
                        };
                        _ProviderRepository.Add(newProvider);
                        _unitOfWork.Commit();
                    }
                    else
                        ItemFullField.ProviderId = Provider.Id;

                    if(item.Amount<0)
                    {
                        if (_Warehouse_LotRepository.FindBy(a => a.Lot == item.Lot).Count() <= 0)
                            ModelState.AddModelError("Items[" + Index + "].Lot", Resource.NoDataFound);

                    }

                    itemsFullField.Add(ItemFullField);

                }


                if (!ModelState.IsValid)
                {
                    Request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
                    var errors = ModelState.Where(o => o.Value.Errors.Count != 0).SelectMany(o => o.Value.Errors, (a, b) => new { a.Key, Error = b }).Select(o => new ServiceError
                    {
                        Target = o.Key,
                        Message = !string.IsNullOrWhiteSpace(o.Error.ErrorMessage) ? o.Error.ErrorMessage : o.Error.Exception?.Message
                    }).ToArray();

                    return Request.CreateResponse(HttpStatusCode.BadRequest, new ServiceError
                    {
                        Message = "Bad request",
                        Errors = errors
                    });

                }

                if (ModelState.IsValid)
                {
                    int FolioLotItem = _Warehouse_LotItemRepository.NextFolio();
                    int NextLot = _Warehouse_LotRepository.NextLot(CurrentCompanyId);

               
                    foreach (var item in itemsFullField)
                    {
                        var Article = _ArticleRepository.GetSingle(a => a.Id == item.ArticleId);

                        decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                   .FindBy(a =>
                       a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article.Id
                       && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                       && a.Warehouse_Lot.IntegratedCost == true
                   )
                   .Select(a => a.CurrentQuantity)
                   .DefaultIfEmpty(0)
                   .Sum();

                        decimal Reserved = _Warehouse_ReservedRepository
                            .FindBy(a =>
                                a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article.Id
                                && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                && a.Warehouse_LotItem.Warehouse_Lot.IntegratedCost == true
                            )
                            .Select(a => a.Quantity)
                            .DefaultIfEmpty(0)
                            .Sum();

                        decimal CurrentCalAverageCost = Article.AverageCost * (AllCurrentQuantity + Reserved);
                        decimal CurrentAverageCost = Article.AverageCost;
                        #region WarehouseItem
                        var WarehouseItem = _WarehouseItemRepository
                            .GetSingle(a =>
                                a.Cat_ArticleId_FK ==item.ArticleId
                                && a.WHS_WarehouseId_FK ==item.WarehouseId
                            );
                        decimal Inicial = 0;
                        if (WarehouseItem == null)
                        {
                            WarehouseItem = new WarehouseItem
                            {
                                WHS_WarehouseId_FK = item.WarehouseId.Value,
                                Cat_ArticleId_FK = item.ArticleId.Value,
                                Quantity = item.Amount.Value,
                                Active = true,
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now
                            };

                            _WarehouseItemRepository.Add(WarehouseItem);
                        }
                        else
                        {
                            Inicial = WarehouseItem.Quantity;
                            WarehouseItem.Quantity += item.Amount.Value;
                            WarehouseItem.Active = (WarehouseItem.Quantity > 0);
                            WarehouseItem.Created_User = CurrentUserId;
                            WarehouseItem.Created_Date = DateTime.Now;

                        }

                        _unitOfWork.Commit();
                        #endregion

                        #region Warehouse_Lot
                        Warehouse_Lot NewWarehouseLot = new Warehouse_Lot();
                        if (item.Amount > 0)
                        {

                            NewWarehouseLot = new Warehouse_Lot
                            {
                                WHS_WarehouseItemId_FK = WarehouseItem.Id,
                                Lot = item.Lot.Value,
                                UnitCost = item.SpecificCost,
                                TemporaryImport = false,
                                IntegratedCost = false,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId
                            };
                            ICollection<Warehouse_LotItem> Items = new List<Warehouse_LotItem>();
                            Warehouse_LotItem NewLotItem = new Warehouse_LotItem
                            {
                                WHS_WarehouseLotId_FK = NewWarehouseLot.Id,
                                Folio = FolioLotItem,
                                Quantity = item.Amount.Value,
                                CurrentQuantity = item.Amount.Value,
                                Shelf = "A1",
                                Finished = false,
                                Serial = null,
                                ExpireDate = null,
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now
                            };
                            Items.Add(NewLotItem);

                            NewWarehouseLot.Warehouse_LotItem = Items;
                            NewWarehouseLot.Created_User = CurrentUserId;
                            NewWarehouseLot.Created_Date = DateTime.Now;
                            _Warehouse_LotRepository.Add(NewWarehouseLot);
                            _unitOfWork.Commit();
                        }else
                        {
                            NewWarehouseLot = _Warehouse_LotRepository.GetSingle(a => a.Lot == item.Lot);
                        }
                        #endregion

                        #region Article AverageCost

                        decimal NewAverageCost = CurrentAverageCost;
                        
                            decimal UnitCost = NewWarehouseLot.UnitCost;
                            decimal AddQuantity = NewWarehouseLot.Warehouse_LotItem.Sum(a => a.Quantity);
                            var AverageCost = UnitCost * AddQuantity;

                            NewAverageCost = (AverageCost + CurrentCalAverageCost) / (AllCurrentQuantity + AddQuantity + Reserved);

                            Article.AverageCost = NewAverageCost;
                        

                        #endregion

                        #region Warehouse_Historical
                        foreach (var item2 in NewWarehouseLot.Warehouse_LotItem)
                        {
                       
                                decimal GeneralCurrentQuantity = item2.Warehouse_Lot.WarehouseItem.Quantity - item.Amount.Value;
                            Warehouse_Historical NewHistorical = new Warehouse_Historical
                            {
                                WHS_WarehouseLotItemId_FK = item2.Warehouse_Lot.WHS_WarehouseItemId_FK,
                                Sys_HistoricalTypeMovementId_FK = 3,
                                OperationId = 0,
                                Folio = 0000,
                                Initial = Inicial,
                                GeneralInitial = item2.Quantity,
                                Ubication = item2.Warehouse_Ubication == null ? "" : (item2.Warehouse_Ubication.Ubication_X + item2.Warehouse_Ubication.Ubication_Y + item2.Warehouse_Ubication.Ubication_Z),
                                CurrentAverageCost = CurrentAverageCost,
                                NewAverageCost = NewAverageCost
                            };

                            if (item.Amount>0)
                            {
                                NewHistorical.Movement = item.Amount.Value;
                                NewHistorical.Balance = Inicial + item.Amount.Value;
                                NewHistorical.GeneralBalance = GeneralCurrentQuantity + item.Amount.Value;
                            }
                            else
                            {
                                NewHistorical.Movement = item.Amount.Value;
                                NewHistorical.Balance = Inicial -item.Amount.Value;
                                NewHistorical.GeneralBalance = GeneralCurrentQuantity - item.Amount.Value;
                            }

                            NewHistorical.Created_Date = DateTime.Now;
                            NewHistorical.Created_User = CurrentUserId;
                            
                            _Warehouse_HistoricalRepository.Add(NewHistorical);
                            
                        }
                        #endregion
                    }
                }
                else
                {
                    Request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
                    var errors = ModelState.Where(o => o.Value.Errors.Count != 0).SelectMany(o => o.Value.Errors, (a, b) => new { a.Key, Error = b }).Select(o => new ServiceError
                    {
                        Target = o.Key,
                        Message = !string.IsNullOrWhiteSpace(o.Error.ErrorMessage) ? o.Error.ErrorMessage : o.Error.Exception?.Message
                    }).ToArray();

                    return Request.CreateResponse(HttpStatusCode.BadRequest, new ServiceError { Message = "Bad request", Errors = errors });


                }

                return Request.CreateResponse(HttpStatusCode.Created, Resource.SuccessfullyProcessed);
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }

        [Route("GetByWarehouse")]
        [HttpGet]
        public HttpResponseMessage GetByWarehouse(string WarehouseCode, int PageNumber = 1)
        {
            try
            {
                int pageSize = 1000;
                int ToTalPages = 0;

                if (PageNumber < 1)
                    PageNumber = 1;

                var WarehouseData = _WarehouseRepository.GetSingle(a => a.Code == WarehouseCode && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (WarehouseData == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, string.Format("{0} {1}", Resource.BranchOffice, Resource.NotFound));

                int CountItems=_WarehouseItemRepository.FindBy(a => a.Warehouse.Code.Equals(WarehouseCode, StringComparison.OrdinalIgnoreCase) &&
                                                   a.Quantity > 0 &&
                                                   a.Active && a.Article.ArticleTypeProduct.Any(b=>b.Sys_TypeProductId_FK!=6)
                                                   ).Count();

                int _ToTalPages = Helpers.Utilities.GetPaggingCount(CountItems, pageSize);



                var DataInventory = _WarehouseItemRepository.FindBy(a => a.Warehouse.Code.Equals(WarehouseCode, StringComparison.OrdinalIgnoreCase) &&
                                                    a.Quantity > 0 &&
                                                    a.Active && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                                                   ).Include(a=>a.Article)
                                                    .Include(a=>a.Warehouse)
                                                    .OrderBy(a=>a.Article.Name)
                                                    .Skip((PageNumber - 1) * pageSize)
                                                    .Take(pageSize)
                                                    .AsNoTracking()
                                                    .ToList()
                                                    .Select(c => new InventoryPOSVM(c, CurrentCompanyId, WarehouseData.Cat_PriceListId_FK));

                return Request.CreateResponse(HttpStatusCode.OK, new PaginateVM<InventoryPOSVM>(DataInventory, PageNumber, ToTalPages, pageSize));
            }
            catch
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }

        #endregion

        #region Private


        #endregion
    }
}
