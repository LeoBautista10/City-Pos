using ITNS.ERP.Data.Extensions.Sales.POS;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.Api.Helpers;
using ITNS.ERP.Web.Api.ViewModels;
using ITNS.ERP.Web.Api.ViewModels.Sale;
using ITNS.ERP.Web.Api.ViewModels.Warehouse;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Transactions;
using System.Web;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Warehouses
{
    [Authorize]
    [RoutePrefix("api/ecommerce")]
    public class WarehousesWebController : BaseAPIController
    {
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
        private readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public WarehousesWebController(
            IEntityBaseRepository<BranchSalesWeb> BranchSalesWebRepository,
            IEntityBaseRepository<Warehouse> WarehouseRepository,
            IEntityBaseRepository<RetailTypeSale> RetailTypeSaleRepository,
            IEntityBaseRepository<RetailPaymentMethod> RetailPaymentMethodRepository,
            IEntityBaseRepository<SA_POS> SA_POSRepository,
            IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository,
            IEntityBaseRepository<SA_POSItemsLot> SA_POSItemsLotRepository,
            IEntityBaseRepository<SA_POSPaymentsMethod> SA_POSPaymentsMethodRepository,
            IEntityBaseRepository<Article> ItemsRepository,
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
        }
        #endregion

        [HttpGet]
        [Route("warehouse")]
        public HttpResponseMessage WarehouseWeb(string StateCode, string CityCode, int PageNumber = 1)
        {
            try
            {
                int pageSize = 1000;
                int ToTalPages = 0;
                if (PageNumber < 1)
                    PageNumber = 1;

                var warehouseData = _BranchSalesWebRepository.FindBy(x =>
                    x.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&  
                    (x.Warehouse.City.SAT_Code == CityCode && x.Warehouse.City.State.CustomCode== StateCode) &&
                    x.Warehouse.Active)                        
                    .Include(x => x.Warehouse)
                    .Include(x => x.Warehouse.City);

                int CountWarehousesWeb = warehouseData.Count();
                int _ToTalPages = Helpers.Utilities.GetPaggingCount(CountWarehousesWeb, pageSize);
                if (_ToTalPages > ToTalPages)
                    ToTalPages = _ToTalPages;

                var DataWarehousesWeb = warehouseData
                    .OrderBy(a => a.Warehouse.Id)
                    .Skip((PageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .AsNoTracking()
                    .ToList()
                    .Select(c => new WarehousesWebVM(c));

                return Request.CreateResponse(HttpStatusCode.OK, new PaginateVM<WarehousesWebVM>(DataWarehousesWeb, PageNumber, ToTalPages, pageSize));
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }


        [HttpGet]
        [Route("GetAllWarehouse")]
        public HttpResponseMessage GetAllWarehouse(int PageNumber = 1)
        {
            try
            {
                int pageSize = 1000;
                int ToTalPages = 0;
                if (PageNumber < 1)
                    PageNumber = 1;

                int[] Division =   { 4, 5, 6 }; /// solo Battycell, foraneo y Nuevo Leon

                var warehouseData = _WarehouseRepository.FindBy(x =>x.Cat_CompanyId_FK == CurrentCompanyId &&  x.Active ).AsNoTracking().ToList().Where(x=>x.Cat_BranchTypeId_FK==8 && Division.Contains(Convert.ToInt32(x.Cat_DivisionId_FK)));

               

                int CountWarehousesWeb = warehouseData.Count();
                int _ToTalPages = Helpers.Utilities.GetPaggingCount(CountWarehousesWeb, pageSize);
                if (_ToTalPages > ToTalPages)
                    ToTalPages = _ToTalPages;

                var DataWarehousesWeb = warehouseData
                    .OrderBy(a => a.Id)
                    .Skip((PageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList()
                    .Select(c => new WarehousesWebVM(c));

                return Request.CreateResponse(HttpStatusCode.OK, new PaginateVM<WarehousesWebVM>(DataWarehousesWeb, PageNumber, ToTalPages, pageSize));
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }

        



    }
}