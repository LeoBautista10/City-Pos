using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ITNS.ERP.Web.Api.ViewModels.Purchase.EntryNotes;
using Newtonsoft.Json;
using System.Transactions;
using System.Threading.Tasks;

namespace ITNS.ERP.Web.Api.Controllers.EntryNotes
{
    [Authorize]
    [RoutePrefix("api/entrynote")]
    public class EntryNoteController : BaseAPIController
    {
        #region Propierties
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<Requisition> _RequisitionRepository;
        private readonly IEntityBaseRepository<RequisitionItem> _RequisitionItemRepository;
        private readonly IEntityBaseRepository<Reception> _ReceptionRepository;
        private readonly IEntityBaseRepository<Quotation> _QuotationRepository;
        private readonly IEntityBaseRepository<PaymentTerms> _PaymentTermsRepository;
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<ReceptionItem> _ReceptionItemRepository;
        private readonly IEntityBaseRepository<ReceptionItemItems> _ReceptionItemItesRepository;
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasureConversionRepository;
        private readonly IEntityBaseRepository<Model.Location> _LocationRepository;
        private readonly IEntityBaseRepository<Department> _DepartmentRepository;
        private readonly IEntityBaseRepository<Model.Group> _GroupRepository;
        private readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public EntryNoteController(
              IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<Requisition> RequisitionRepository
            , IEntityBaseRepository<RequisitionItem> RequisitionItemRepository
            , IEntityBaseRepository<Reception> ReceptionRepository
            , IEntityBaseRepository<Quotation> QuotationRepository
            , IEntityBaseRepository<PaymentTerms> PaymentTermsRepository
            , IEntityBaseRepository<Provider> ProviderRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<ReceptionItem> ReceptionItemRepository
            , IEntityBaseRepository<Article> ArticleRepository
        , IEntityBaseRepository<ReceptionItemItems> ReceptionItemItesRepository
            , IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasureConversionRepository
            ,IEntityBaseRepository<Model.Location> LocationRepository
            , IEntityBaseRepository<Department> DepartmentRepository
            , IEntityBaseRepository<Model.Group> GroupRepository
        , IComboBox IComboBox
        , IUnitOfWork unitOfWork
  ) : base(unitOfWork)
        {
            _CompanyRepository = CompanyRepository;
            _IComboBox = IComboBox;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _RequisitionRepository = RequisitionRepository;
            _QuotationRepository = QuotationRepository;
            _PaymentTermsRepository = PaymentTermsRepository;
            _ProviderRepository = ProviderRepository;
            _ReceptionRepository = ReceptionRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _ReceptionItemRepository=ReceptionItemRepository;
            _ReceptionItemItesRepository = ReceptionItemItesRepository;
            _ArticleRepository = ArticleRepository;
            _UnitOfMeasureConversionRepository= UnitOfMeasureConversionRepository;
            _LocationRepository = LocationRepository;
            _DepartmentRepository = DepartmentRepository;
            _GroupRepository = GroupRepository;
            _RequisitionItemRepository = RequisitionItemRepository;
        }
        #endregion


        #region Actions


        [HttpGet]
        public async Task<IHttpActionResult>  GetEntryNotes()
        {
            try
            {


                return Ok(new
                {
                    

                });
            }
            catch 
            {
                return BadRequest();
            }

            

        }

        /// <summary>
        /// This method only works to create direct PO with receipt for inventory items
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [ActionName("create")]
        [HttpPost]
        public HttpResponseMessage Create(EntryNoteVM vm)
        {

            int Id = 0, Folio = 0;

            try
            {
                int LocationId = _LocationRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active).FirstOrDefault().Id;
                int DepartmentId = _DepartmentRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active).FirstOrDefault().Id;
                int GroupId = _GroupRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active).FirstOrDefault().Id;
                using (TransactionScope scope = new TransactionScope())
                {


                    Requisition NewRequisition = new Requisition();
                    Quotation NewQuotation = new Quotation();
                    PurchaseOrder NewPurchaseOrder = new PurchaseOrder();
                    Reception NewReception = new Reception();

                    #region Requisicion

                    NewRequisition.Folio = _RequisitionRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                    NewRequisition.Cat_CompanyId_FK = CurrentCompanyId;
                    NewRequisition.RequiredDate = DateTime.Now;
                    NewRequisition.Cat_LocationId_FK = LocationId;///Recibir de API
                    NewRequisition.Cat_DepartmentId_FK = DepartmentId;///investigar que es
                    NewRequisition.Cat_GroupId_FK = GroupId;//confirmar
                    NewRequisition.OrderReference = false;
                    NewRequisition.Observations = vm.Comments;
                    NewRequisition.SA_SaleId_FK = null;
                    NewRequisition.Sys_PurchaseStatusId_FK = 2;
                    NewRequisition.Authorized_Admin_UserId_FK = CurrentUserId;
                    NewRequisition.Authorized_Comments = string.Format("{0} {1}", Resource.Authorization, Resource.Automatic);
                    NewRequisition.Created_Date = DateTime.Now;
                    NewRequisition.Created_User = CurrentUserId;
                    #region Items

                    ICollection<RequisitionItem> Items = new List<RequisitionItem>();
                    foreach (var item in vm.Lst_EntryNoteItems)
                    {
                        var Article_UMID = _ArticleRepository.GetSingle(a => a.Id == item.ArticleId).Cat_UnitOfMeasureId_FK;

                        item.UnitOfMeasureConversionId = _UnitOfMeasureConversionRepository.GetUMConversions_Id(Article_UMID, Article_UMID);

                        Items.Add(new RequisitionItem()
                        {
                            Req_RequisitionId_FK = NewRequisition.Id,
                            Cat_ArticleId_FK = item.ArticleId,
                            UnitOfMeasureConversionId_FK = item.UnitOfMeasureConversionId,
                            Quantity = item.TotalWeight.Value,
                            UnitCost = 0,
                            Observations = "",
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now
                        });
                    }

                    NewRequisition.RequisitionItem = Items;
                    _RequisitionRepository.Add(NewRequisition);


                    #endregion
                    _unitOfWork.Commit();
                    #endregion

                    #region Quotation


                    NewQuotation.Folio = _QuotationRepository.NextFolio(_CompanyRepository, CurrentCompanyId, true);
                    NewQuotation.Cat_CompanyId_FK = CurrentCompanyId;
                    NewQuotation.Name = "";

                    NewQuotation.Sys_PurchaseStatusId_FK = 12;
                    NewQuotation.Cat_GroupId_FK = 1;///investigar
                    NewQuotation.Cat_CurrencyId_FK = 1;//por default mxn
                    NewQuotation.ExpirationDate = DateTime.Now;
                    NewQuotation.Observations = "";
                    NewQuotation.Direct = true;
                    
                    #region QuotationItems
                    ICollection<QuotationProvider> QP = new List<QuotationProvider>
            {
                new QuotationProvider()
                {
                    Qtn_QuotationId_FK = NewQuotation.Id
                    ,Cat_ProviderId_FK = vm.ProviderId.Value//vm.ProviderId.Value
                    ,Created_User = CurrentUserId
                    ,Created_Date = DateTime.Now
                }
            };

                    NewQuotation.QuotationProvider = QP;

                    NewQuotation.Created_User = CurrentUserId;
                    NewQuotation.Created_Date = DateTime.Now;
                    #endregion
                    _QuotationRepository.Add(NewQuotation);

                    _unitOfWork.Commit();
                    #endregion

                    #region PurchaseOrder
                    int PaytermId = 0;

                    if (_PaymentTermsRepository.FindBy(a => a.Days == 0).Any())
                        PaytermId = _PaymentTermsRepository.GetSingle(a => a.Days == 0).Id;
                    else
                        PaytermId = _PaymentTermsRepository.FindBy(a => a.Active).FirstOrDefault().Id;

                    NewPurchaseOrder.Cat_CompanyId_FK = CurrentCompanyId;
                    NewPurchaseOrder.Folio = _PurchaseOrderRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                    NewPurchaseOrder.Sys_PurchaseStatusId_FK = 24;
                    NewPurchaseOrder.Cat_ProviderId_FK = vm.ProviderId.Value;
                    NewPurchaseOrder.Qtn_QuotationId_FK = NewQuotation.Id;
                    NewPurchaseOrder.Cat_PaymentTermId_FK = PaytermId;
                    NewPurchaseOrder.OpenPurchaseOrder = false;
                    NewPurchaseOrder.IVA = 0;
                    NewPurchaseOrder.RequiredDate = DateTime.Now;
                    NewPurchaseOrder.ExchangeRate = 1;
                    NewPurchaseOrder.DirectPurchase = true;
                    NewPurchaseOrder.WHS_WarehouseId_FK = CurrentUserWarehouseId;
                    NewPurchaseOrder.IntegratedCost = false;// vm.TypePurchase == false ? false : vm.IntegratedCost;
                    NewPurchaseOrder.ArticleService = true; //article=true, service=false
                    NewPurchaseOrder.Cat_IncotermId_FK = null;
                    NewPurchaseOrder.PO_RelatedToAProject = false;

                    NewPurchaseOrder.Created_User = CurrentUserId;
                    NewPurchaseOrder.Created_User = CurrentUserId;
                    NewPurchaseOrder.Created_Date = DateTime.Now;
                    NewPurchaseOrder.Received = true;


                    #region Po Items

                    ICollection<PurchaseOrderItem> POItems = new List<PurchaseOrderItem>();

                    if (vm.Lst_EntryNoteItems != null)
                    {
                        foreach (var item in vm.Lst_EntryNoteItems)
                        {
                            POItems.Add(new PurchaseOrderItem()
                            {
                                PO_PurchaseOrderId_FK = NewPurchaseOrder.Id
                                ,
                                Cat_ArticleId_FK = item.ArticleId
                                ,
                                Quantity = item.TotalWeight.Value
                                ,
                                CurrentQuantity = 0//item.TotalWeight.Value se deja por default 0 para no editar en la recepcion.. la recepcion se hace mas abajo
                                ,
                                UnitCost = 0 // Admon piondra precios
                                ,
                                ActualAverageUnitCost = 0
                                ,
                                LastPurchaseCost = 0
                                ,
                                SubTotal = 0
                                ,
                                Created_User = CurrentUserId
                                ,
                                Created_Date = DateTime.Now
                                ,
                                DescriptionService = ""
                                ,
                                ObservationsProvider = ""
                                ,
                                UnitOfMeasureConversionId_FK = item.UnitOfMeasureConversionId
                                ,
                                Cat_BrandId_FK = null
                                ,
                                Cat_BuyerId_FK = null
                                ,
                                Completed = true// se pone como true para detectar como recibitdo al full

                            });
                        }

                        NewPurchaseOrder.PurchaseOrderItem = POItems;
                    }

                    #endregion


                    var IsProviderForeign = _ProviderRepository.GetSingle(a => a.Id == vm.ProviderId).Foreign;

                    NewPurchaseOrder.IVA = (IsProviderForeign ? 0 : 16);///volver dinamico el iva
                    NewPurchaseOrder.Total = 0;
                    NewPurchaseOrder.TotalIVA = 0;

                    

                    #region Historical
                    PurchaseOrderHistorical AddHistorical = new PurchaseOrderHistorical
                    {
                        PO_PurchaseOrderId_FK = NewPurchaseOrder.Id,
                        Level = 5,
                        Status = true,
                        Comments = "",
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now
                    };

                    if (NewPurchaseOrder.PurchaseOrderHistorical == null)
                    {
                        ICollection<PurchaseOrderHistorical> ItemsH = new List<PurchaseOrderHistorical>
                {
                    AddHistorical
                };
                        NewPurchaseOrder.PurchaseOrderHistorical = ItemsH;
                    }
                    else
                        NewPurchaseOrder.PurchaseOrderHistorical.Add(AddHistorical);
                    #endregion

                    _PurchaseOrderRepository.Add(NewPurchaseOrder);
                    _unitOfWork.Commit();

                    #endregion


                    foreach (var item in NewRequisition.RequisitionItem)
                    {
                        item.Qtn_QuotationId_FK = NewQuotation.Id;
                        item.PO_PurchaseOrderItemId_FK = NewPurchaseOrder.PurchaseOrderItem.Where(a => a.Cat_ArticleId_FK == item.Cat_ArticleId_FK).FirstOrDefault().Id;
                        _RequisitionItemRepository.Edit(item);
                    }


                    #region Reception=EntryNote
                    NewReception.Folio = _ReceptionRepository.NextFolio(_CompanyRepository, CurrentCompanyId);

                    NewReception.Cat_CompanyId_FK = CurrentCompanyId;
                    NewReception.PO_PurchaseOrderId_FK = NewPurchaseOrder.Id;
                    NewReception.ExchangeRate = 1;
                    NewReception.Closed = true;
                    NewReception.Cancel = false;
                    NewReception.Created_User = CurrentUserId;
                    NewReception.Created_Date = DateTime.Now;

                    
                    _ReceptionRepository.Add(NewReception);
                    _unitOfWork.Commit();

                    Id = NewReception.Id;
                    Folio = NewReception.Folio;
                    #region ReceptionItem


                    int FolioLotItem = _Warehouse_LotItemRepository.NextFolio();
                    int NextLot = _Warehouse_LotRepository.NextLot(CurrentCompanyId);
                    
                    foreach (var item in vm.Lst_EntryNoteItems)
                    {


                        #region ReceptionItem 
               

                        ReceptionItem NewReceptionItem = new ReceptionItem
                        {
                            RE_ReceptionId_FK = NewReception.Id,
                            PO_PurchaseOrderItemId_FK = NewPurchaseOrder.PurchaseOrderItem.Where(a => a.Cat_ArticleId_FK == item.ArticleId).FirstOrDefault().Id,
                            WHS_WarehouseLotItemId_FK = null,
                            Delivered = item.TotalWeight.Value,
                            ToDeliver = item.TotalWeight.Value,
                            ToReceive = item.TotalWeight.Value,
                            Observations = "",
                            NoSerialized = "",
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now,
                            UnitOfMeasureConversionId_FK = item.UnitOfMeasureConversionId,
                            ReceivedInCurrentUnitOfMeasure = item.TotalWeight.Value
                        };

                        _ReceptionItemRepository.Add(NewReceptionItem);
                        ICollection<ReceptionItemItems> NewReceptionItemItems = new List<ReceptionItemItems>();

                        int index = 1;
                        foreach (var ItemItems in item.Lst_EntryNoteItemItems)
                        {
                            NewReceptionItemItems.Add(new ReceptionItemItems()
                            {
                                Index = index,
                                RE_ReceptionItemId_FK = NewReceptionItem.Id,
                                NetWeight = ItemItems.NetWeight.Value,
                                Tara = (ItemItems.Tara == null ? 0 : ItemItems.Tara),
                                TotalWeight = ItemItems.TotalWeight.Value,
                                Completed = ItemItems.Completed,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                                UnitCost=0
                                
                                
                            });
                            index += 1;

                        }

                        NewReceptionItem.ReceptionItemItems = NewReceptionItemItems;
                        _unitOfWork.Commit();
                        #endregion

                    }

                    #endregion

                    #endregion
                    scope.Complete();
                }
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }

            return Request.CreateResponse(HttpStatusCode.Created, new {Id, Folio });

        }

        

        #endregion

    }
}
