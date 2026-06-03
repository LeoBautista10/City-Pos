using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.Helpers;
using ITNS.ERP.Web.Api.ViewModels;
using ITNS.ERP.Web.Api.ViewModels.Catalogs;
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

namespace ITNS.ERP.Web.Api.Controllers.Catalogs
{
    [Authorize]
    [RoutePrefix("api/items")]
    public class ItemsController : BaseAPIController
    {
        #region Propierties

        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<PriceList> _PriceListRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Ecommerce_Cat_Article> _EcommerceItemRepository;
        private readonly IEntityBaseRepository<EcommerceArticleImage> _EcommerceArticleImageRepository;
        private readonly IComboBox _IComboBox;
      
        #endregion

        #region Constructor
        public ItemsController(

            IEntityBaseRepository<Article> ArticleRepository,
            IEntityBaseRepository<PriceList> PriceListRepository,
            IEntityBaseRepository<Warehouse> WarehouseRepository,
            IEntityBaseRepository<WarehouseItem> WarehouseItemRepository,
            IEntityBaseRepository<Ecommerce_Cat_Article> EcommerceItemRepository,
            IEntityBaseRepository<EcommerceArticleImage> EcommerceArticleImageRepository,
         IComboBox IComboBox,
         IUnitOfWork unitOfWork
        
  ) : base(unitOfWork)
        {

            _IComboBox = IComboBox;

            _ArticleRepository = ArticleRepository;
            _PriceListRepository = PriceListRepository;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _EcommerceItemRepository = EcommerceItemRepository;
            _EcommerceArticleImageRepository = EcommerceArticleImageRepository;


        }
        #endregion

        #region Actions

        [HttpGet]
        [Route("image")]

        public HttpResponseMessage GetImages(int itemId, string image)
        {
            try
            {
                var appSettings = ConfigurationManager.AppSettings;
                string filesLocation = appSettings["ERP_WEB"];

                int IdParent = _EcommerceArticleImageRepository
                    .GetSingle(x => x.Cat_ArticleOreiginalId_FK == itemId)
                    .Ecommerce_Cat_Article.Cat_ArticleOriginalId_FK;

                string basePath = Path.Combine(
                    filesLocation,
                    "Files",
                    CurrentCompanyId.ToString(),
                    "EcommerceArticles",
                    IdParent.ToString()
                );

                string filePath = null;

                string directPath = Path.Combine(basePath, image);

                if (System.IO.File.Exists(directPath))
                {
                    filePath = directPath;
                }
                else
                {
                    if (Directory.Exists(basePath))
                    {
                        foreach (var dir in Directory.GetDirectories(basePath))
                        {
                            string variantPath = Path.Combine(dir, image);
                            if (System.IO.File.Exists(variantPath))
                            {
                                filePath = variantPath;
                                break;
                            }
                        }
                    }
                }

                
                if (filePath == null)
                {
                    string log = itemId + " ; "
                               + CurrentUserId + " ; "
                               + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                               + "GetImages ; ERROR ; Imagen no encontrada: " + image;

                    string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                    Utilities.SaveLogger(log, logPath, "EcommerceImages");

                    return Request.CreateResponse(HttpStatusCode.NotFound, "Archivo no encontrado");
                }

                string extension = Path.GetExtension(filePath).TrimStart('.').ToLower();
                string mimeType;

                switch (extension)
                {
                    case "jpg":
                    case "jfif":
                    case "pjpeg":
                    case "pjp":
                    case "jpeg":
                        mimeType = "image/jpeg";
                        break;
                    case "png":
                        mimeType = "image/png";
                        break;
                    case "gif":
                        mimeType = "image/gif";
                        break;
                    case "bmp":
                        mimeType = "image/bmp";
                        break;
                    case "avif":
                        mimeType = "image/avif";
                        break;
                    case "webp":
                        mimeType = "image/webp";
                        break;
                    case "svg":
                        mimeType = "image/svg+xml";
                        break;
                    default:
                        mimeType = "application/octet-stream";
                        break;
                }

                var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StreamContent(stream)
                };

                response.Content.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(mimeType);

                response.Content.Headers.ContentDisposition =
                    new System.Net.Http.Headers.ContentDispositionHeaderValue("inline")
                    {
                        FileName = image
                    };

              
                string logOK = itemId + " ; "
                             + CurrentUserId + " ; "
                             + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                             + "GetImages ; OK ; Imagen: " + image;

                string logPathOK = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                Utilities.SaveLogger(logOK, logPathOK, "EcommerceImages");

                return response;
            }
            catch (Exception e)
            {
                
                string logError = itemId + " ; "
                                + CurrentUserId + " ; "
                                + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                                + "GetImages ; ERROR ; " + e.Message;

                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                Utilities.SaveLogger(logError, logPath, "EcommerceImages");

                return Request.CreateResponse(HttpStatusCode.InternalServerError, "Error al obtener imagen");
            }
        }

        [Route("")]
        public HttpResponseMessage GetItems()
        {
            try
            {
                ICollection<int> TypeProducts = new List<int>
                {
                    1,//Materia Prima
                    2//PT
                };

                var DataJson = JsonConvert.SerializeObject(_IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProducts, true));
                return Request.CreateResponse(HttpStatusCode.OK, DataJson);

            }
            catch
            {

                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }


        [HttpGet]
        [Route("GetPos")]
        public HttpResponseMessage GetPos(string WarehouseCode, int PageNumber = 1)
        {
            try
            {
                int pageSize = 1000;
                int ToTalPages = 0;

                if (PageNumber < 1)
                    PageNumber = 1;


                #region Path FilesWeb

                var WarehouseData = _WarehouseRepository.GetSingle(a => a.Code == WarehouseCode && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (WarehouseData == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, string.Format("{0} {1}", Resource.BranchOffice, Resource.NotFound));

                var IdPriceWHS = _WarehouseRepository.GetSingle(x => x.Id == WarehouseData.Id &&
                                                                     x.Cat_CompanyId_FK == CurrentCompanyId).Cat_PriceListId_FK;

             

                #endregion

               

                int CountItems = _EcommerceItemRepository.FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId 
               // && x.Active 
                && x.Existence > 0).Count();
                int _ToTalPages = Helpers.Utilities.GetPaggingCount(CountItems, pageSize);


                if (_ToTalPages > ToTalPages)
                    ToTalPages = _ToTalPages;

                var DataItems = _EcommerceItemRepository
                                .FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId
                                //&& x.Active
                                && x.Existence > 0)
                                .OrderBy(x => x.Id)
                                .Skip((PageNumber - 1) * pageSize)
                                .Take(pageSize)
                                .AsNoTracking()
                                .ToList()
                                .Select(c => new EcommerceArticlePOSVM(c, IdPriceWHS));

                string log = WarehouseCode + " ; "
                                 + CurrentUserId + " ; "
                            + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                        + "GetPos ; OK ; Page: " + PageNumber + " TotalItems: "+ DataItems.Count();

                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                Utilities.SaveLogger(log, logPath, "EcommerceItems");

                return Request.CreateResponse(HttpStatusCode.OK, new PaginateVM<EcommerceArticlePOSVM>(DataItems, PageNumber, ToTalPages, pageSize));
                

            }
            catch (Exception e)
            {
                string log = WarehouseCode + " ; "
                      + CurrentUserId + " ; "
                      + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ; "
                      + "GetPos ; ERROR ; " + e.Message;

                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

                Utilities.SaveLogger(log, logPath, "EcommerceItems");
                return Request.CreateResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }

   

        #endregion
    }
}
