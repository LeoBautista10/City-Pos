using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNSPDF;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class CheckPaymentCreditController : BaseController
    {




        #region propiedades
        private readonly IEntityBaseRepository<Model.CreCredito> _CreditRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly string Url_base = ConfigurationManager.AppSettings["ApiConekta"];
        private readonly IConektaService _ConektaService;
        private readonly IOXXOPayService _OXXOPayService;



        #endregion

        #region constructores
        public CheckPaymentCreditController(IEntityBaseRepository<Model.CreCredito> CreditRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<CreAmortizacion> CreAmortizacionRepository
            , IConektaService ConektaService
            , IOXXOPayService OXXOPayService
            , IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _CreditRepository = CreditRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _UserRepository = UserRepository;
            _CompanyRepository = CompanyRepository;
            _CreAmortizacionRepository = CreAmortizacionRepository;
            _ConektaService = ConektaService;
            _OXXOPayService = OXXOPayService;
        }
        #endregion


        // GET: Credit/CheckPaymentCredit
        public ActionResult Index()
        {
            return View();
        }



        public ActionResult SearchCredit()
        {
            ViewBag.Action = "SearchCredit";
            ViewBag.LoginOk = false;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetCredit(int? Id, string CURP)
        {

            ViewBag.LoginOk = false;

            var DataCredit = _CreditRepository.GetSingle(x => (x.Id == Id || x.Cliente.CURP == CURP) && x.Activo && (x.Estatus == EstatusCredito.ActivoEnTiempo || x.Estatus == EstatusCredito.ActivoRetraso));

            // Crédito no existe
            if (DataCredit == null)
                return Json(0);

            // Crédito inactivo
            if (!DataCredit.Activo)
                return Json(10);

            // Crédito sin amortizaciones pendientes de pago
            var DataAmortiazcion = _CreAmortizacionRepository.FindBy(x => x.CreditoId_FK == DataCredit.Id && x.Activo).ToList();

            if (DataAmortiazcion == null)
                return Json(6);

            var DateMonto = DataAmortiazcion.Where(x => x.SaldoPendienteCapital > 0 && x.SaldoPendienteIntereses > 0)
                .OrderBy(x => x.FechaVencim)
                .FirstOrDefault();






            SearchCreditVM data = new SearchCreditVM(DataCredit, DateMonto.FechaVencim,DateMonto.MontoTotal);

            return Json(data);
                
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> GetReference(int Id, decimal Monto)
        {
            try
            {
                var response = _OXXOPayService.GetReferenceOXXO(Id, CurrentUserId);

                if (response.Success)
                {
                    var result = new
                    {
                        ReferenceNumber = response.Value.Referencia,
                        ExpirationDate = response.Value.FechaVencim.ToString()
                    };
                    return Json(result);
                }
                else
                {
                    var errorMessage = response.Message;
                    return new HttpStatusCodeResult((int)HttpStatusCode.BadRequest, errorMessage);
                }
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(HttpStatusCode.InternalServerError, ex.Message);
            }
        }





        public ActionResult GetLabelCode(string referenceNumber)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/Credit");
            try
            {
                if (!Directory.Exists(PathTemp))
                    Directory.CreateDirectory(PathTemp);

                // Generate Barcode
                Image ImgArticleCode = BarCode.BarCode128(referenceNumber.ToString(), 60);
                FullPath = PathTemp + "/" + referenceNumber.ToString() + "_" + "ReferenceCode.png";
                ImgArticleCode.Save(FullPath);

                // Convert to relative path for use in the view
                string relativePath = Url.Content("~/Files/Labels/Credit/" + referenceNumber + "_ReferenceCode.png");

                // Return the image path as JSON
                return Json(new { success = true, imagePath = relativePath });
            }
            catch (Exception e)
            {
                return Json(new { success = false, message = "An error occurred" });
            }
        }


        public ActionResult GeneratePDF(SearchCreditPDFVM model)
        {
            try
            {
                string FullPath = "";
                string PathTemp = Server.MapPath("~/Files/Labels/Credit");
                if (!Directory.Exists(PathTemp))
                    Directory.CreateDirectory(PathTemp);

                Image ImgArticleCode = BarCode.BarCode128(model.References.ToString(), 60);
                FullPath = PathTemp + "/" + model.References.ToString() + "_" + "ReferenceCode.png";
                ImgArticleCode.Save(FullPath);
                ViewBag.ImgArticleCode = FullPath;

                string fileName = $"{model.References.ToString()}_CreditPDF.pdf";
                string tempPath = Server.MapPath("~/Files/Labels/Credit");
                if (!Directory.Exists(tempPath))
                    Directory.CreateDirectory(tempPath);

                string fullPath = Path.Combine(tempPath, fileName);

                var builder = new PDFResult(this, "CreditPDF", model, true, 202, 192, 3, 3, 3, 3);
                var pdfResult = builder.GetPdfLabels(); 

         
                System.IO.File.WriteAllBytes(fullPath, pdfResult.FileContents); 

              
                return Json(new { url = Url.Content("~/Files/Labels/Credit/" + fileName) });
            }
            catch (Exception)
            {

                return Json(0);
            }
        }


        #region private 



        private class Login
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public string CompanyRFC { get; set; }
        }
        private class Token
        {
            public string token { get; set; }
            public DateTime Expire { get; set; }
            public string UserName { get; set; }
            public string Warehouse { get; set; }
        }


        private class DataConeckta
        {
            public string Refrencia { get; set; }
            public DateTime FinVigencia { get; set; }
        }
        private Token GetToken(string UserPassword)
        {
            Token token = new Token();

            try
            {

                var user = _UserRepository.GetSingle(a => a.Id == CurrentUserId);
                var cia = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

                if (user == null || cia == null)
                    return token;

                Login login = new Login
                {
                    Username = user.UserName,
                    Password = UserPassword,
                    CompanyRFC = cia.RFC
                };


                var client = new RestClient(String.Format("{0}{1}", Url_base, "/api/login/v1"))
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");


                string body = JsonConvert.SerializeObject(login);
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                token = JsonConvert.DeserializeObject<Token>(response.Content);

            }
            catch (Exception)
            {

            }
            return token;
        }


        #endregion

    }
}