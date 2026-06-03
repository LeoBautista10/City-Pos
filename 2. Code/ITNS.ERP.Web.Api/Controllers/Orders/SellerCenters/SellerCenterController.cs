using ITNS.ERP.Data.Extensions.Sales;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.Api.ViewModels.Catalogs;
using ITNS.ERP.Web.Api.ViewModels.Sale;
using ITNS.ERP.Web.Api.ViewModels.Sale.Sync_SellerCenters;
using ITNS.ERP.Web.Api.ViewModels.Sale.Sync_SellerCenters.Log;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.EntityClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Orders.SellerCenters
{
   // [Authorize]
    public class SellerCenterController : BaseAPIController
    {

        

        #region Propierties
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<CustomerShipTo> _CustomerShipToRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<ArticleSellerCenter> _ArticleSellerCenterRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFoliorepository;
        private readonly IEntityBaseRepository<ExternalConnection> _SellerCenterRepository;
        private readonly IEntityBaseRepository<LogSyncSellerCenter> _LogSyncSellerCenterRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<City> _CityRepository;
        private readonly IEntityBaseRepository<SPGetCityId> _SPGetCityIdRepository;
        private readonly IEntityBaseRepository<Sale_InvoiceTo> _Sale_InvoiceToRepository;
        private readonly IEntityBaseRepository<SAT_WayToPay> _SAT_WayToPayRepository;
        private readonly IEntityBaseRepository<SAT_UseCFDI> _SAT_UseCFDIRepository;
        private readonly IEntityBaseRepository<SAT_PaymentMethod> _SAT_PaymentMethodRepository;
        private readonly IEntityBaseRepository<SAT_TaxRegime> _SAT_TaxRegimeRespository;

        #endregion

        #region Constructor
        public SellerCenterController(
            IEntityBaseRepository<Model.Sale> SaleRepository,
            IEntityBaseRepository<Customer> CustomerRepository,
            IEntityBaseRepository<CustomerShipTo> CustomerShipToRepository,
            IEntityBaseRepository<Warehouse> WarehouseRepository,
            IEntityBaseRepository<Article> ArticleRepository,
            IEntityBaseRepository<CompanyStartFolio> CompanyStartFoliorepository,
            IEntityBaseRepository<ExternalConnection> SellerCenterRepository,
            IEntityBaseRepository<ArticleSellerCenter> ArticleSellerCenterRepository,
            IEntityBaseRepository<LogSyncSellerCenter> LogSyncSellerCenterRepository,
            IEntityBaseRepository<City> CityRepository,
            IEntityBaseRepository<User> UserRepository,
            IEntityBaseRepository<SPGetCityId> SPGetCityIdRepository,
            IEntityBaseRepository<Sale_InvoiceTo> Sale_InvoiceToRepository,
            IEntityBaseRepository<SAT_WayToPay> SAT_WayToPayRepository,
            IEntityBaseRepository<SAT_UseCFDI> SAT_UseCFDIRepository,
            IEntityBaseRepository<SAT_PaymentMethod> SAT_PaymentMethodRepository,
            IEntityBaseRepository<SAT_TaxRegime> SAT_TaxRegimeRespository,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _SaleRepository = SaleRepository;
            _CustomerRepository = CustomerRepository;
            _CustomerShipToRepository = CustomerShipToRepository;
            _WarehouseRepository = WarehouseRepository;
            _ArticleRepository = ArticleRepository;
            _CompanyStartFoliorepository = CompanyStartFoliorepository;
            _SellerCenterRepository = SellerCenterRepository;
            _ArticleSellerCenterRepository = ArticleSellerCenterRepository;
            _LogSyncSellerCenterRepository = LogSyncSellerCenterRepository;
            _LogSyncSellerCenterRepository = LogSyncSellerCenterRepository;
            _UserRepository = UserRepository;
            _CityRepository = CityRepository;
            _SPGetCityIdRepository = SPGetCityIdRepository;
            _Sale_InvoiceToRepository = Sale_InvoiceToRepository;
            _SAT_WayToPayRepository = SAT_WayToPayRepository;
            _SAT_UseCFDIRepository = SAT_UseCFDIRepository;
            _SAT_PaymentMethodRepository = SAT_PaymentMethodRepository;
            _SAT_TaxRegimeRespository = SAT_TaxRegimeRespository;
        }
        #endregion

        #region Actions


        [HttpGet]
        [Route("api/orders/sellercenter/sync/walmart")]
        public async Task<HttpResponseMessage> Walmart(DateTime StartDate, DateTime EndDate,string Code )
        {
            int NewOrders = 0, CanceledOrders=0;
            try
            {
                    var SellerCenter = _SellerCenterRepository.GetSingle(a => a.ApiCode == "walmart" && a.Code==Code && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);

                if (SellerCenter == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No existe el seller Center de Walmart en la cia, favor de revisar con el administrador");

                Sync_Walmart sync_Walmart = new Sync_Walmart(SellerCenter.Url, SellerCenter.PrivateKey, SellerCenter.PublicKey);
                NewOrders = ProcessingNewDataOrders(SellerCenter, sync_Walmart.SyncNewOrders(StartDate, EndDate));
                CanceledOrders= ProcessingCalcelOrders(SellerCenter,sync_Walmart.SyncCancelOrders(StartDate, EndDate)); 

                SellerCenter.LastSynchronization = DateTime.Now;
                _SellerCenterRepository.Edit(SellerCenter);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.Created, new {NewOrders, CanceledOrders });
            }
            catch(Exception e)
            {
                //return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Ocurrio un error inesperado al sincronizar");
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [HttpGet]
        [Route("api/orders/sellercenter/sync/linio")]
        public async Task<HttpResponseMessage> Linio(DateTime StartDate, DateTime EndDate, string Code)
        {
            int NewOrders = 0, CanceledOrders = 0;
            try
            {
                
                var SellerCenter = _SellerCenterRepository.GetSingle(a => a.ApiCode == "Linio" && a.Code == Code && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);


                if (SellerCenter == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No existe el seller Center de LInio en la compania, favor de revisar con el administrador");
                
                Sync_linio sync_linio = new Sync_linio(SellerCenter.Url, SellerCenter.PrivateKey, SellerCenter.PublicKey);
                NewOrders = ProcessingNewDataOrders(SellerCenter, sync_linio.SyncNewOrders(StartDate,EndDate));
                CanceledOrders = ProcessingCalcelOrders(SellerCenter, sync_linio.SyncCancelOrders(StartDate, EndDate));

                SellerCenter.LastSynchronization = DateTime.Now;
                _SellerCenterRepository.Edit(SellerCenter);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.Created, new { NewOrders });
            }
            catch
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Ocurrio un error inesperado al sincronizar");
            }

        }

        [HttpGet]
        [Route("api/orders/sellercenter/sync/liverpool")]
        public async Task<HttpResponseMessage> Liverpool(string Code)
        {
            int QuantityToSave = 0;
            try
            {

                var SellerCenter = _SellerCenterRepository.GetSingle(a => a.ApiCode == "Liverpool" && a.Code == Code && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);


                if (SellerCenter == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No existe el seller Center de Liverpool en la compania, favor de revisar con el administrador");

                Liverpool sync_Liverpool = new Liverpool(SellerCenter.Url, SellerCenter.PrivateKey, SellerCenter.PublicKey);
                QuantityToSave = ProcessingNewDataOrders(SellerCenter, sync_Liverpool.SyncNewOrders(null,null));

                SellerCenter.LastSynchronization = DateTime.Now;
                _SellerCenterRepository.Edit(SellerCenter);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.Created, new { NewOrders = QuantityToSave });
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Ocurrio un error inesperado al sincronizar"); ;
            }
        }


        [HttpGet]
        [Route("api/orders/sellercenter/sync/amazon")]
        public async Task<HttpResponseMessage> Amazon(DateTime StartDate, DateTime EndDate, string Code)
        {

            throw new NotImplementedException();
            //esto es para que marque error de nmo implementado,
            ////no esta terminado, cuando se termine abra que quitar esta linea


            

            int NewOrders = 0, CanceledOrders = 0;
            try
            {
                var SellerCenter = _SellerCenterRepository.GetSingle(a => a.Name == "amazon" && a.Code == Code && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);

                if (SellerCenter == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No existe el seller Center de Amazón en la cia, favor de revisar con el administrador");

                Sync_Amazon sync_Amazon = new Sync_Amazon(SellerCenter.Url, SellerCenter.PrivateKey, SellerCenter.PublicKey);
                NewOrders = ProcessingNewDataOrders(SellerCenter, sync_Amazon.SyncNewOrders(StartDate, EndDate));
                CanceledOrders = ProcessingCalcelOrders(SellerCenter, sync_Amazon.SyncCancelOrders(StartDate, EndDate));

                SellerCenter.LastSynchronization = DateTime.Now;
                _SellerCenterRepository.Edit(SellerCenter);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.Created, new { NewOrders, CanceledOrders });
            }
            catch (Exception e)
            {
                //return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Ocurrio un error inesperado al sincronizar");
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [HttpGet]
        [Route("api/orders/sellercenter/sync/magento")]
        public async Task<HttpResponseMessage> Magneto(DateTime StartDate, DateTime EndDate, string Code)
        {

    

            int NewOrders = 0, CanceledOrders = 0;
            try
            {
                var SellerCenter = _SellerCenterRepository.GetSingle(a => a.ApiCode == "magento" && a.Code == Code && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);
                
                if (SellerCenter == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No existe el seller Center de Magneto en la cia, favor de revisar con el administrador");

                Sync_magento sync_Magneto = new Sync_magento(SellerCenter.Url, SellerCenter.PrivateKey, SellerCenter.PublicKey);
                NewOrders = ProcessingNewDataOrders(SellerCenter, sync_Magneto.SyncNewOrders(StartDate, EndDate));
                CanceledOrders = ProcessingCalcelOrders(SellerCenter, sync_Magneto.SyncCancelOrders(StartDate, EndDate));

                SellerCenter.LastSynchronization = DateTime.Now;
                _SellerCenterRepository.Edit(SellerCenter);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.Created, new { NewOrders, CanceledOrders });
            }
            catch (Exception e)
            {
                //return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Ocurrio un error inesperado al sincronizar");
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [HttpGet]
        [Route("api/orders/sellercenter/sync/searsclaroshop")]
        public async Task<HttpResponseMessage> SearsClaroShop(DateTime StartDate, DateTime EndDate, string Code)
        {

     


            int NewOrders = 0, CanceledOrders = 0;
            try
            {
                var SellerCenter = _SellerCenterRepository.GetSingle(a => a.ApiCode == "searsclaroshop" && a.Code == Code && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);

                if (SellerCenter == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No existe el seller Center de SearsClaroShop en la cia, favor de revisar con el administrador");

                Sync_ClarosShop sync_ClaroShop = new Sync_ClarosShop(SellerCenter.Url, SellerCenter.PrivateKey, SellerCenter.PublicKey);
                NewOrders = ProcessingNewDataOrders(SellerCenter, sync_ClaroShop.SyncNewOrders(StartDate, EndDate));
               // CanceledOrders = ProcessingCalcelOrders(SellerCenter, sync_ClaroShop.SyncCancelOrders(StartDate, EndDate));

                 SellerCenter.LastSynchronization = DateTime.Now;
                _SellerCenterRepository.Edit(SellerCenter);
                 _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.Created, new { NewOrders, CanceledOrders });
            }
            catch (Exception e)
            {
                //return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Ocurrio un error inesperado al sincronizar");
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [HttpGet]
        [Route("api/orders/sellercenter/sync/coppel")]
        public async Task<HttpResponseMessage> Coppel(string Code)
        {
            int QuantityToSave = 0;
            try
            {

                var SellerCenter = _SellerCenterRepository.GetSingle(a => a.ApiCode == "Coppel" && a.Code == Code && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);


                if (SellerCenter == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No existe el seller Center de Coppel en la compania, favor de revisar con el administrador");

                Liverpool sync_Liverpool = new Liverpool(SellerCenter.Url, SellerCenter.PrivateKey, SellerCenter.PublicKey);
                QuantityToSave = ProcessingNewDataOrders(SellerCenter, sync_Liverpool.SyncNewOrders(null, null));

                SellerCenter.LastSynchronization = DateTime.Now;
                _SellerCenterRepository.Edit(SellerCenter);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.Created, new { NewOrders = QuantityToSave });
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Ocurrio un error inesperado al sincronizar"); ;
            }
        }



        #endregion


        #region Private

        ///NO tocar esto ya esta bien
        private int ProcessingNewDataOrders(ExternalConnection sellerCenter, List<SaleFullIFields> orders)
        {
            int QuantityToSave = 0;

            try
            {
                
                 if (orders == null || orders.Count == 0)
                    return 0;


                int WarehousePT_Id = _UserRepository.GetSingle(a => a.Id == CurrentUserId).WHS_WarehouseId_FK.Value;
                //_WarehouseRepository.GetSingle(a => a.Code == "PT").Id;//Revisar a warehouse mandar


                foreach (var order in orders.ToList().AsParallel())
                {

                    if (_SaleRepository.FindBy(a => a.PurchaseOrder == order.PurchaseOrderCustomer).Any())
                        continue;

                    CustomerShipTo customerShipTo = null;

                  
                        if(sellerCenter.Customer.CustomerShipTo !=null && sellerCenter.Customer.CustomerShipTo.Count()>1 && order.Sale_Ship_ToVM!=null)
                        {
                            customerShipTo = sellerCenter.Customer
                                        .CustomerShipTo.Where(
                               
                                                            a => a.CustomerEmailId == order.Sale_Ship_ToVM.CustomerEmailId &&
                                                            a.SellerCenterId_FK==sellerCenter.Id&&
                                                            a.PostalCode == order.Sale_Ship_ToVM.PostalCode&&
                                                            a.Name==order.Sale_Ship_ToVM.Name 
                                                            ).FirstOrDefault();
                        }

                    if (customerShipTo == null)
                    {
                        try
                        {

                            if (order.Sale_Ship_ToVM == null)
                            {

                                customerShipTo = new CustomerShipTo
                                {
                                    SellerCenterId_FK = sellerCenter.Id,
                                    Cat_CustomerId_FK = sellerCenter.CustomerId_FK.Value,
                                    CustomerEmailId ="",
                                    Name = "N/A",///string.IsNullOrEmpty(order.Sale_Ship_ToVM.Name) ? ".." : order.Sale_Ship_ToVM.Name,
                                    PhoneNumber = "N/A", //order.Sale_Ship_ToVM.PhoneNumber,
                                    Active = true,
                                    PostalCode = "N/A",//string.IsNullOrEmpty(order.Sale_Ship_ToVM.PostalCode) ? "." : order.Sale_Ship_ToVM.PostalCode,
                                    Street = "N/A",//order.Sale_Ship_ToVM.Street,
                                    InteriorNumber = "N/A",
                                    OutdoorNumber = "N/A",//String.IsNullOrEmpty(order.Sale_Ship_ToVM.OutdoorNumber) ? ".." : order.Sale_Ship_ToVM.OutdoorNumber,
                                    Colony = "N/A",//string.IsNullOrEmpty(order.Sale_Ship_ToVM.Colony) ? ".." : order.Sale_Ship_ToVM.Colony,
                                    ReferenceStreet = "N/A",//order.Sale_Ship_ToVM.ReferenceStreet,
                                    F_SC_City = "N/A",//order.Sale_Ship_ToVM.City,
                                    F_SC_State = "N/A",//order.Sale_Ship_ToVM.State,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId
                                };
                            }
                            else
                            {
                                customerShipTo = new CustomerShipTo
                                {
                                    SellerCenterId_FK = sellerCenter.Id,
                                    Cat_CustomerId_FK = sellerCenter.CustomerId_FK.Value,
                                    CustomerEmailId = order.Sale_Ship_ToVM.CustomerEmailId,
                                    Name = string.IsNullOrEmpty(order.Sale_Ship_ToVM.Name) ? ".." : order.Sale_Ship_ToVM.Name,
                                    PhoneNumber = order.Sale_Ship_ToVM.PhoneNumber,
                                    Active = true,
                                    PostalCode = string.IsNullOrEmpty(order.Sale_Ship_ToVM.PostalCode) ? "." : order.Sale_Ship_ToVM.PostalCode,
                                    Street = order.Sale_Ship_ToVM.Street,
                                    InteriorNumber = "",
                                    OutdoorNumber = String.IsNullOrEmpty(order.Sale_Ship_ToVM.OutdoorNumber) ? ".." : order.Sale_Ship_ToVM.OutdoorNumber,
                                    Colony = string.IsNullOrEmpty(order.Sale_Ship_ToVM.Colony) ? ".." : order.Sale_Ship_ToVM.Colony,
                                    ReferenceStreet = order.Sale_Ship_ToVM.ReferenceStreet,
                                    F_SC_City = order.Sale_Ship_ToVM.City,
                                    F_SC_State = order.Sale_Ship_ToVM.State,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId
                                };


                                if (!string.IsNullOrEmpty(order.Sale_Ship_ToVM.State) && !string.IsNullOrEmpty(order.Sale_Ship_ToVM.City))
                                {
                                    Dictionary<string, object> Pa = new Dictionary<string, object>
                                {
                                { "State", order.Sale_Ship_ToVM.State.Trim() },
                                { "City", order.Sale_Ship_ToVM.City.Trim() }
                                };
                                    SPGetCityId CityId = _SPGetCityIdRepository.ExecuteStoreProcedure("sp_GetCityID", Pa).FirstOrDefault();

                                    if (CityId != null)
                                        customerShipTo.Cat_CityId_FK = CityId.Id;
                                }

                            }





                            _CustomerShipToRepository.Add(customerShipTo);
                            _unitOfWork.Commit();

                        }
                        catch (Exception e)
                        {

                            AddLog(new LogSyncSellerCenterVM(order, sellerCenter.Id, true, false, "Ocurrio un error al tratar de agregar el ShipTo, Exception="+e.Message));
                            continue;
                        }
                  
                    }


                

                    order.CustomerId = sellerCenter.CustomerId_FK; ;
                    order.CustumerShiptoId = customerShipTo.Id;

                    order.WHS_WarehouseId = WarehousePT_Id;
                    order.ZeroRate = false;

                    bool FindedItem = true;
                    List<SaleItemFullFields> gifts= new List<SaleItemFullFields>();



                    foreach (var item in order.ItemsFull)
                    {
                        var Item_DB = sellerCenter.ArticleSellerCenter.Where(a => a.SKU == item.ArticleSKU).FirstOrDefault();

                        if (Item_DB == null)
                        {
                            FindedItem = false;
                            item.Comments = "No encontrado en la Base de datos";

                            continue;
                        }
                        item.ArticleId = Item_DB.ArticleId_Fk;//item.ArticleId;
                        item.UnitOfMeasureId = Item_DB.Article.Cat_UnitOfMeasureId_FK;

                        //Regalo
                        if (Item_DB.Article_gift != null)
                        {
                            gifts.Add(new SaleItemFullFields() {
                            
                            ArticleId=Item_DB.Gift_ArticleId_FK,
                            Amount=1,
                            UnitPrice=0.00001m,
                            Description="Regalo",
                            RequiredDate=item.RequiredDate,
                            UnitOfMeasureId=Item_DB.Article.Cat_UnitOfMeasureId_FK

                            });
                        }
                    }
              
                    if (FindedItem)
                    {
                        if (gifts.Count > 0)
                        {
                            foreach (var itemGift in gifts)
                                order.ItemsFull.Add(itemGift);
                        }

                        if (AddSaleToERP(order,sellerCenter.Id))
                            QuantityToSave++;
                    }
                    else
                    {
                        AddLog(new LogSyncSellerCenterVM(order, sellerCenter.Id, true, false, "Uno o varios SKUs no se encontraron en la base de datos"));
                    }

                }
            }
            catch (Exception e)
            {

                throw;
            }

            return QuantityToSave;
        }

        private int ProcessingCalcelOrders(ExternalConnection sellerCenter, List<SaleFullIFields> orders)
        {
            int Totalprocessing = 0;
            try
            {
                if (orders == null || orders.Count == 0)
                    return 0;


                int WarehousePT_Id = _UserRepository.GetSingle(a => a.Id == CurrentUserId).WHS_WarehouseId_FK.Value;
                //_WarehouseRepository.GetSingle(a => a.Code == "PT").Id;//Revisar a warehouse mandar


                foreach (var order in orders.ToList().AsParallel())
                {
                    Sale SaleOrder = _SaleRepository.GetSingle(a => a.PurchaseOrder == order.PurchaseOrderCustomer);

                    if (SaleOrder==null)
                    {
                        AddLog(new LogSyncSellerCenterVM(order, sellerCenter.Id, true, false, "No se encontro esta orden para cancelarla"));
                        continue;
                    }


                    if (SaleOrder.SA_StatusId_FK == 7)//Cancelado
                        continue;

                    if(SaleOrder.SA_StatusId_FK==4 || SaleOrder.SA_StatusId_FK==5)//ya serealizo el picking parcial || completa
                        AddLog(new LogSyncSellerCenterVM(order, sellerCenter.Id, true, false, "No fue posible cancelar esta venta, por que el estatus indica que ya fue embarcado"));

                    try
                    {
                        SaleOrder.SA_StatusId_FK = 7;//cancelado
                        SaleOrder.Modified_Date = DateTime.Now;
                        SaleOrder.Modified_User = CurrentUserId;
                        _SaleRepository.Edit(SaleOrder);
                        _unitOfWork.Commit();
                        Totalprocessing++;
                    }
                    catch (Exception e)
                    {

                        AddLog(new LogSyncSellerCenterVM(order, sellerCenter.Id, true, false, "Ourrio un error al cancelar la venta, Exception= " + e.Message));
                    }

                }
            }
            catch (Exception)
            {

            }
            return Totalprocessing;
        }
        private bool AddSaleToERP(SaleFullIFields order, int SellerCenterId)
        {
            try
            {

                //status autorizada
                

                Sale NewSale = new Sale();
                NewSale.NewSale(order, CurrentUserId, true, CurrentCompanyId);
                NewSale.Folio = _SaleRepository.NextFolio(_CompanyStartFoliorepository, CurrentCompanyId);
                NewSale.SA_StatusId_FK = 2;

                if (order.Sale_Invoice_To != null)
                {
                    //Toda venta quye no traiga un RFC a facturarle se mandara por default a cliente tgenerico nacional
                    if (string.IsNullOrEmpty(order.Sale_Invoice_To.RFC))
                        order.Sale_Invoice_To.RFC = "XAXX010101000"; 

                    Sale_InvoiceTo sale_InvoiceTo = new Sale_InvoiceTo
                    {
                        RFC = order.Sale_Invoice_To.RFC,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };

                    
                    
                    if(order.Sale_Invoice_To.RFC.Trim()!= "XAXX010101000")
                    {
                        sale_InvoiceTo.LegalName = order.Sale_Invoice_To.LegalName;
                        sale_InvoiceTo.Phone = order.Sale_Invoice_To.Phone;
                        sale_InvoiceTo.Street = order.Sale_Invoice_To.Address1;
                        sale_InvoiceTo.OutdoorNumber = order.Sale_Invoice_To.Address2;
                        sale_InvoiceTo.Colony = order.Sale_Invoice_To.Address3;
                        sale_InvoiceTo.Address4 = order.Sale_Invoice_To.Address4;
                        sale_InvoiceTo.ReferenceStreet = order.Sale_Invoice_To.ReferenceStreet;
                        sale_InvoiceTo.PostalCode = order.Sale_Invoice_To.PostalCode;
                        sale_InvoiceTo.City = order.Sale_Invoice_To.City;
                        sale_InvoiceTo.State = order.Sale_Invoice_To.State;

                        Dictionary<string, object> Pa = new Dictionary<string, object>
                        {
                        { "State", order.Sale_Invoice_To.State },
                        { "City", order.Sale_Invoice_To.City }
                        };
                        SPGetCityId CityId = _SPGetCityIdRepository.ExecuteStoreProcedure("sp_GetCityID", Pa).FirstOrDefault();

                        if (CityId != null)
                            sale_InvoiceTo.Cat_CityId_FK = CityId.Id;

                                                sale_InvoiceTo.SAT_PaymentMethodId_FK = _SAT_PaymentMethodRepository.GetSingle(a => a.Code == "PUE")?.Id;//Pago en una sola exhibición
                        sale_InvoiceTo.SAT_TaxRegime_FK = _SAT_TaxRegimeRespository.GetSingle(a => a.Code == "601")?.Id;
                        sale_InvoiceTo.SAT_UseCfdiId_FK = _SAT_UseCFDIRepository.GetSingle(a => a.Code == order.Sale_Invoice_To.UseCfdi)?.Id;

                    }

                    var WayToPay = _SAT_WayToPayRepository.GetSingle(a => a.Name == order.Sale_Invoice_To.PaymentMethod);
                    if (WayToPay != null)
                        sale_InvoiceTo.SAT_WayToPayId_FK = WayToPay.Id;
                    else
                        sale_InvoiceTo.SAT_WayToPayId_FK = _SAT_WayToPayRepository.GetSingle(a => a.Code == "03")?.Id;//Transferencia de fondos 


                    if (NewSale.Sale_InvoiceTo == null) 
                        NewSale.Sale_InvoiceTo = new Sale_InvoiceTo();

                    NewSale.Sale_InvoiceTo = sale_InvoiceTo;

                }

                _SaleRepository.Add(NewSale);
                _unitOfWork.Commit();
                AddLog(new LogSyncSellerCenterVM(order, SellerCenterId, true, true,"Folio AZUl: "+NewSale.Folio));
                return true;
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException e)
            {
                string rs = "";
                foreach (var eve in e.EntityValidationErrors)
                {
                    rs = string.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    Console.WriteLine(rs);

                    foreach (var ve in eve.ValidationErrors)
                    {
                        rs += "<br />" + string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
                    }
                }
                throw new Exception(rs);
            }
            //catch (Exception e)
            //{
            //    AddLog(new LogSyncSellerCenterVM(order, SellerCenterId, true, false,"Ourrio un error al guardar la venta, Exception= "+e.Message));

            //    return false;
            //}
        }
        

        private void AddLog(LogSyncSellerCenterVM log)
        {
            try
            {
                

                LogSyncSellerCenter new_log = new LogSyncSellerCenter
                {
                    Cat_CompanyId_FK = CurrentCompanyId,
                    Cat_SellerCenterId_FK = log.Cat_SellerCenterId.Value,
                    OrderFolio = log.OrderFolio,
                    AddModify = log.AddModify,
                    OperationSuccessful = log.OperationSuccessful,
                    Comments = log.Comments,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId
                };

                ICollection<LogSyncSellerCenterItem> logSyncItem = new List<LogSyncSellerCenterItem>();


                if (log.Items != null)
                {
                    foreach (var item in log.Items)
                    {
                        logSyncItem.Add(new LogSyncSellerCenterItem() { 
                        LogSellerCenterId_FK=new_log.Id,
                         OrderItemId=item.OrderItemId,
                         SKU=(item.SKU ?? " "),  
                         OperationSuccessful=item.OperationSuccessful,
                        Comments=item.Comments,
                        Created_Date=DateTime.Now,  
                        Created_User=CurrentUserId
                        });
                    }
                }

                new_log.LogSyncSellerCenterItem = logSyncItem;

                _LogSyncSellerCenterRepository.Add(new_log);
                _unitOfWork.Commit();
            }
            catch (Exception e)
            {

                throw;
            }

        }
        #endregion
    }
}