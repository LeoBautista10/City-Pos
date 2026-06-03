using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Api.Controllers
{
    //[Authorize]
    [RoutePrefix("api/images")]
    public class ImageController : BaseAPIController
    {

        #region Propierties

        private readonly IComboBox _IComboBox;

        #endregion

        #region Constructor
        public ImageController(

         IComboBox IComboBox,
         IUnitOfWork unitOfWork

        ) : base(unitOfWork)
        {

            _IComboBox = IComboBox;

        }
        #endregion

        [Route("{itemId:int}/{image}")]
        [HttpGet]
        public HttpResponseMessage GetImages(int itemId, string image)
        {
            var appSettings = ConfigurationManager.AppSettings;
            string filesLocation = appSettings["ERP_WEB"];
            string pathFiles = Path.Combine(filesLocation, "Files", CurrentCompanyId.ToString(), "Articles");
            var filePath = Path.Combine(pathFiles, itemId.ToString(), image);

            if (!System.IO.File.Exists(filePath))
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, "Archivo no encontrado");
            }

            string extension = System.IO.Path.GetExtension(filePath);
            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(stream)
            };
            response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/" + extension);
            response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("inline")
            {
                FileName = image
            };

            return response;
        }




    }
}