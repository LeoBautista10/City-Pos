using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Services;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Catalogs.PayJoy
{
    public class PriceItemsController : ApiController
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.ExternalConnection> _ExternalConnectionRepository;
        private readonly IEntityBaseRepository<Model.PriceListItems> _PriceLitsItemsRepository;
        private readonly IEntityBaseRepository<Model.Retail_FinancialKeys> _Retail_FinancialKeysRepository;
        private readonly IEncryptionHmacsha256Service _Encryptionhmacsha256Service;
        #endregion
        public PriceItemsController(IEntityBaseRepository<Model.ExternalConnection> ExternalConnectionRepository,
                                    IEntityBaseRepository<Model.PriceListItems> PriceLitsItemsRepository,
                                    IEntityBaseRepository<Model.Retail_FinancialKeys> Retail_FinancialKeysRepository,
                                    IEncryptionHmacsha256Service Encryptionhmacsha256Service)
        {
            _ExternalConnectionRepository = ExternalConnectionRepository;
            _Retail_FinancialKeysRepository = Retail_FinancialKeysRepository;
            _PriceLitsItemsRepository = PriceLitsItemsRepository;
            _Encryptionhmacsha256Service = Encryptionhmacsha256Service;
        }
        // GET: api/CatalogAndPicing
        [HttpGet]
        [Route("api/catalog/payjoy/price-list/{merchantId}")]
        public async Task<HttpResponseMessage> Get(string merchantId)
        {
            try
            {
                var _Request = Request;
                var headers = _Request.Headers;

                if (!headers.Contains("X-PayJoy-Signature"))
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Signature required");

                string PayJoySignature = headers.GetValues("X-PayJoy-Signature").FirstOrDefault();

                if (string.IsNullOrEmpty(PayJoySignature) || string.IsNullOrWhiteSpace(PayJoySignature))
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Signature required");



                var MerchantKey = _Retail_FinancialKeysRepository.FindBy(a => a.CredentialId == merchantId &&
                                                                         a.Financial == Model.System.enums.Retail.FinancialCompanies.PayJoy &&
                                                                         a.Active)
                                                                .AsNoTracking()
                                                                .FirstOrDefault();

                if (MerchantKey == null || MerchantKey.WarehouseFinancial == null || MerchantKey.WarehouseFinancial.Count == 0)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "");



                var DataConexion = _ExternalConnectionRepository.GetConexionData("PAYJOY", MerchantKey.Cat_CompanyId_FK);
                string PrivateKey = EncryptionService.Decrypt(DataConexion.PrivateKey);

                //var xx= _Encryptionhmacsha256Service.VerifyHMAC(merchantId, PrivateKey, PayJoySignature);
                string TextToEncryp = string.Format("merchant.id={0}", merchantId);
                string Signture = _Encryptionhmacsha256Service.Encryption( PrivateKey, TextToEncryp);

                var ValidateSignature = _Encryptionhmacsha256Service.VerifyHMAC(TextToEncryp, PrivateKey, PayJoySignature);

               
                if (!ValidateSignature)
                    return Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid Signature");




                var Cat_PriceListId = MerchantKey.WarehouseFinancial.FirstOrDefault().Warehouse.Cat_PriceListId_FK;
                if(Cat_PriceListId==null)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Please contact support and provide the following information: mecharntId: " + merchantId + ", PriceList: N/A");

                decimal Tax = MerchantKey.WarehouseFinancial.FirstOrDefault().Warehouse.ValueTaxes?.Value??0;

                decimal TaxtVal = (Tax / 100) + 1;

                var ItemPrice = _PriceLitsItemsRepository.FindBy(a => a.PriceList.Active &&
                                                                      a.Cat_PriceListId_FK == Cat_PriceListId && 
                                                                      a.Article.Retail_Article_PayjoyModel.Any())
                                        
                                                      .Select(a => new
                                                      {
                                                          preTaxPrice = a.Price/TaxtVal,
                                                          taxPrice = a.Price-(a.Price / TaxtVal),
                                                          fullPrice = a.Price,
                                                          model = a.Article.Retail_Article_PayjoyModel.Where(b =>b.Retail_PayjoyModel!=null).FirstOrDefault().Retail_PayjoyModel.Code,
                                                          manufacturer = a.Article.Cat_Brand.Name,
                                                          ItemCode= a.Article.Code,
                                                          ItemName= a.Article.Name,
                                                          Classification_2=  a.Article.Classification_2.Name,
                                                          Description= a.Article.Description,
                                                          Brand= a.Article.Cat_Brand.Name
                                                      }).ToList();


                var PriceListsData = ItemPrice.Select(a => new
                {
                    a.manufacturer,
                    description = string.Format("{0}-{1}-{2}-{3}-{4}", a.ItemCode, a.ItemName, a.Classification_2, a.Description, a.Brand),
                    preTaxPrice = Math.Round( a.preTaxPrice,2, MidpointRounding.AwayFromZero),
                    taxPrice = Math.Round(a.taxPrice,2, MidpointRounding.AwayFromZero),
                  fullPrice = Math.Round(a.fullPrice,2, MidpointRounding.AwayFromZero),
                    a.model
                }).ToList();
                return Request.CreateResponse(HttpStatusCode.OK, PriceListsData);
            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "");
            }
        }


    }
}
