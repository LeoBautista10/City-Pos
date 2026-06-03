using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.ViewModels;
using ITNS.ERP.Web.Api.ViewModels.Sale.OrderPerItem;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;


namespace ITNS.ERP.Web.Api.Controllers.Orders.OrderPerItem
{
    [Authorize]
    [RoutePrefix("api/OrderPerItem/")]
    public class OrderPerItemController : BaseAPIController
    {




        #region Propierties
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly Sqids.SqidsEncoder _sqids;

        #endregion

        #region Constructor
        public OrderPerItemController(
            IEntityBaseRepository<Model.Sale> SaleRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , Sqids.SqidsEncoder sqids
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _SaleRepository = SaleRepository;
            _CurrencyRepository = CurrencyRepository;
            _CompanyRepository = CompanyRepository;
            _sqids = sqids;

        }
        #endregion



        [HttpGet]
        [Route("SaleByCustomer")]
        public async Task<HttpResponseMessage> SaleByCustomer(string CodeCustomer)
        {

           

            bool encoddeCode = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.EncodedCodeCustomer;
          

            ICollection<SaleItemVM> Result = new List<SaleItemVM>();
            try
            {

                if (string.IsNullOrEmpty(CodeCustomer))
                    return new HttpResponseMessage(HttpStatusCode.InternalServerError)
                        {
                            Content = new StringContent("Error, CodeCustomer Required")
                        };
                if (encoddeCode)
                {
                    var decodedIds = _sqids.Decode(CodeCustomer);
                    if (decodedIds.Count > 0)
                    {
                        CodeCustomer = decodedIds[0].ToString();
                    }
                }


                var Sales = _SaleRepository.FindBy(w =>w.Cat_CompanyId_FK == CurrentCompanyId &&
                                                       w.Customer.Code == CodeCustomer
                                                    ).AsNoTracking().ToList();

              
                foreach (var item in Sales)
                {
                    foreach (var item2 in item.SaleItem)
                    {
                        Result.Add(new SaleItemVM(item2));
                    }
                  
                }

         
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


    }
}