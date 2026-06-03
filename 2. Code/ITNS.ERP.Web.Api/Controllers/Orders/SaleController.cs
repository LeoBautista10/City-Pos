using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Sales;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.Helpers;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Catalog;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.Api.ViewModels;
using ITNS.ERP.Web.Api.ViewModels.Catalogs;
using ITNS.ERP.Web.Api.ViewModels.Sale;
using ITNS.ERP.Web.Api.ViewModels.Sale.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers
{
    [Authorize]
    [RoutePrefix("api/sale")]
    public class SaleController : BaseAPIController
    {
        #region Propierties
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SaleItem> _SAleItemRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasureRepository;
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasureConversionRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Model.Type> _TypeRepository;
        private readonly IEntityBaseRepository<Model.Class> _ClassRepository;
        private readonly IEntityBaseRepository<SubGroup> _SubGruopRepository;
        private readonly IComboBox _IComboBox;
        private readonly Sqids.SqidsEncoder _sqids;
        #endregion

        #region Constructor
        public SaleController(
      IEntityBaseRepository<Sale> SaleRepository,
      IEntityBaseRepository<SaleItem> SAleItemRepository,
      IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository,
      IEntityBaseRepository<Article> ArticleRepository,
      IEntityBaseRepository<UnitOfMeasure> UnitOfMeasureRepository,
      IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasureConversionRepository,
      IEntityBaseRepository<Customer> CustomerRepository,
      IEntityBaseRepository<Warehouse> WarehouseRepository,
      IEntityBaseRepository<Company> CompanyRepository,
      IEntityBaseRepository<Model.Type> TypeRepository,
      IEntityBaseRepository<Model.Class> ClassRepository,
        IEntityBaseRepository<SubGroup> SubGruopRepository,
              Sqids.SqidsEncoder sqids,
        IComboBox IComboBox,
        IUnitOfWork unitOfWork
  ) : base(unitOfWork)
        {
            _SaleRepository = SaleRepository;
            _SAleItemRepository = SAleItemRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _ArticleRepository = ArticleRepository;
            _UnitOfMeasureRepository = UnitOfMeasureRepository;
            _UnitOfMeasureConversionRepository = UnitOfMeasureConversionRepository;
            _CustomerRepository = CustomerRepository;
            _WarehouseRepository = WarehouseRepository;
            _CompanyRepository = CompanyRepository;
            _IComboBox = IComboBox;
            _TypeRepository = TypeRepository;
            _ClassRepository = ClassRepository;
            _SubGruopRepository = SubGruopRepository;
            _sqids = sqids;
        }
        #endregion


        #region Actions

        // POST: api/newsale
        /// <summary>
        /// Crea un nuevo objeto en la BD.
        /// </summary>
        /// <remarks>
        ///Crea una venta en la base de datos del cliente que se le indique
        /// </remarks>
        /// <param name="sale">Objeto a crear en la BD.</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="201">Created. Objeto correctamente creado en la BD.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>

        [ActionName("newsale")]
        [HttpPost]
        public HttpResponseMessage Create(SaleVM sale)
        {
            

            if (!ModelState.IsValid)
            {

                Request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
                var errors = ModelState.Where(o => o.Value.Errors.Count != 0).SelectMany(o => o.Value.Errors, (a, b) => new { a.Key, Error = b }).Select(o => new ServiceError
                {
                    Target = o.Key,
                    Message = !string.IsNullOrWhiteSpace(o.Error.ErrorMessage) ? o.Error.ErrorMessage : o.Error.Exception?.Message
                }).ToArray();

                return Request.CreateResponse(HttpStatusCode.BadRequest, new ServiceError { Message = "Bad request", Errors = errors });

            }
            
          

            try
            {
                SaleFullIFields SaleServer = new SaleFullIFields(sale);

                

                int WarehousePT_Id = _WarehouseRepository.GetSingle(a => a.Code == "PT").Id;

                SaleVM vm = new SaleVM();
                Model.Sale _NewSale = new Sale();
                SaleServer.CompanyId = _CompanyRepository.GetSingle(a => a.RFC == sale.CompanyRFC).Id; // sale.CompanyId;
                int Folio = _SaleRepository.NextFolio(_CompanyStartFolioRepository, SaleServer.CompanyId.Value);

                SaleServer.WHS_WarehouseId = WarehousePT_Id;
                Model.Customer Customer = _CustomerRepository.GetSingle(a => a.RFC == sale.CustomerRFC);
                if (Customer == null)
                {

                    #region Add  Customer
                    var Company = _CompanyRepository.GetSingle(a => a.Id == SaleServer.CompanyId);

                    var NewCustomer = new Customer();
                    NewCustomer.AddInternalCustomerWithCode(Company, CurrentUserId);

                    NewCustomer.Cat_PaymentTermsId_FK = int.Parse(_IComboBox.GetPaymentTerm(SaleServer.CompanyId.Value, true).FirstOrDefault().Value);
                    NewCustomer.Cat_CurrencyId_FK = int.Parse(_IComboBox.GetCurrency(true).FirstOrDefault().Value);
                    NewCustomer.Cat_SAT_PaymentMethodId_FK = int.Parse(_IComboBox.GetPaymentMethod(true).FirstOrDefault().Value);
                    NewCustomer.Cat_SAT_WayToPayId_FK = int.Parse(_IComboBox.GetWayToPay(true).FirstOrDefault().Value);
                    NewCustomer.Cat_SAT_UseCFDIId_FK = int.Parse(_IComboBox.GetUsoCFDI(true).FirstOrDefault().Value);
                    NewCustomer.Admin_UserManagerId_FK = int.Parse(_IComboBox.GetUserByCompany(SaleServer.CompanyId.Value).FirstOrDefault().Value);
                    NewCustomer.Cat_IncotermId_FK = int.Parse(_IComboBox.GetIncoterm(true).FirstOrDefault().Value);
                    NewCustomer.Code = _CustomerRepository.NextCode(SaleServer.CompanyId.Value).ToString();

                    NewCustomer.RFC = sale.CustomerRFC;

                    _CustomerRepository.Add(NewCustomer);

                    _unitOfWork.Commit();

                    Customer = _CustomerRepository.FindBy(a => a.Id == NewCustomer.Id).FirstOrDefault();

                    #endregion
                }

                SaleServer.CustomerId = Customer.Id;
                SaleServer.CustumerShiptoId = Customer.CustomerShipTo.FirstOrDefault().Id;


                foreach (var item in SaleServer.ItemsFull)
                {
                    var UM = _UnitOfMeasureRepository.GetSingle(a => a.Code == item.UMCode);

                    if (UM != null)
                        item.UnitOfMeasureId = UM.Id;

                    var article = _ArticleRepository.GetSingle(a => a.Code == item.ArticleSKU);
                    if (article == null)
                    {

                        int TypeId = _TypeRepository.FindBy(a => a.Active).FirstOrDefault().Id;
                        int ClassId = _ClassRepository.FindBy(a => a.Active).FirstOrDefault().Id;
                        int SubGruopId = _SubGruopRepository.FindBy(a => a.Active).FirstOrDefault().Id;

                        Article NewArticle = new Article();

                        ArticleVM articleVM = new ArticleVM()
                        {
                            Code = item.ArticleSKU,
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
                            TypeProduct = 2,
                            UnitOfMeasureId = item.UnitOfMeasureId,
                            TypeId = TypeId,
                            ClassId = ClassId,
                            SubgroupId = SubGruopId,
                            AverageCost = item.UnitPrice,
                            WarehouseIds = new List<int>
                        {
                            WarehousePT_Id
                        }
                            ,
                            Lot = false,
                            Serialized = false,
                            IsAsset = false,
                             
                        };

                        NewArticle.UpdateArticle(articleVM,  SaleServer.CompanyId.Value, CurrentUserId, true);
                        NewArticle.Name = item.IDZoho;
                        NewArticle.NameUS = item.IDZoho;
                        NewArticle.SafetyStock = false;

                        _ArticleRepository.Add(NewArticle);
                        _unitOfWork.Commit();

                        item.ArticleId = NewArticle.Id;
                        //se crea
                    }
                    else
                        item.ArticleId = article.Id;



                }


                _NewSale.NewSale(SaleServer, 1, true, 1);
                _NewSale.Folio = Folio;
                _SaleRepository.Add(_NewSale);
                _unitOfWork.Commit();


                vm = new SaleVM(_SaleRepository.GetSingle(a => a.Id == _NewSale.Id));

                return Request.CreateResponse(HttpStatusCode.Created, vm);
            }
            catch (Exception e)
            {

                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }

           


        }
        #region Obsoleto

        //[HttpGet]
        //[ActionName("sales")]
        //public IHttpActionResult Sales()
        //{
        //    IEnumerable<ViewModels.Sale.SaleVM> DataSales = new List<ViewModels.Sale.SaleVM>();
        //    try
        //    {

        //        DateTime DateStart = DateTime.Now.AddMonths(-2);
        //        DateTime DateEnd = DateTime.Now;

        //        List<ViewModels.Sale.SaleVM> lst_DataSales = new List<ViewModels.Sale.SaleVM>();
        //        var Sales = _SaleRepository.GetCustomerRequestForUser(DateStart, DateEnd, null, null, null, CurrentUserId, null, null,  CurrentCompanyId, null, null);
        //        foreach (var item in Sales)
        //            lst_DataSales.Add(new SaleVM(item));

        //        DataSales = lst_DataSales;
        //    }
        //    catch (Exception)
        //    {

        //        return StatusCode(HttpStatusCode.InternalServerError);
        //    }
        //    return Ok(new { Data = DataSales });

        //}

        //[ActionName("detail")]
        //[HttpGet]
        //public IHttpActionResult Detail(int id)
        //{
        //    var dataSale = _SaleRepository.GetSingle(a => a.Id == id);
        //    if (dataSale == null)
        //        return NotFound();


        //    SaleVM vm = new SaleVM(dataSale);

        //    return Ok(new { Data = vm });
        //}

        // POST api/<controller>

        //// PUT api/<controller>/5
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<controller>/5
        //public void Delete(int id)
        //{
        //}

        [HttpGet]
        [Route("customer")]
        public async Task<HttpResponseMessage> SaleByCustomer( string CodeCustomer)
        {

            ICollection<ReportSaleItemVM> Result = new List<ReportSaleItemVM>();
            try
            {

                if (string.IsNullOrEmpty(CodeCustomer))
                    return new HttpResponseMessage(HttpStatusCode.InternalServerError)
                    {
                        Content = new StringContent("Error, CodeCustomer Required")
                    };



                bool encoddeCode = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.EncodedCodeCustomer;

                if (encoddeCode)
                {
                    var decodedIds = _sqids.Decode(CodeCustomer);
                    if (decodedIds.Count > 0)
                    {
                        CodeCustomer = decodedIds[0].ToString();
                    }
                }


                List<int> StatusValidos = new List<int>();
                StatusValidos.Add(2);
                StatusValidos.Add(4);
                StatusValidos.Add(5);

                _SAleItemRepository.FindBy(a => a.Sale.Customer.Code == CodeCustomer && 
                                                a.Sale.Cat_CompanyId_FK == CurrentCompanyId &&
                                                StatusValidos.Contains(a.Sale.SA_StatusId_FK) )
                                   .AsNoTracking()
                                   .ToList().ForEach(item => Result.Add(new ReportSaleItemVM(item)));

                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(Result), System.Text.Encoding.UTF8, "application/json")
                };

                return response;
            }
            catch (Exception ex)
            {

                return new HttpResponseMessage(HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent($"Error: {ex.Message}", System.Text.Encoding.UTF8, "application/json")
                };
            }
        }
        #endregion

        #endregion


    }
}
