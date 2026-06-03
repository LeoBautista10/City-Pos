using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Model.System.enums.Creditos;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.ViewModels.ImagenesAdicionales;
using ITNS.ERP.Web.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class ImageReadingAutomationController : BaseController
    {


        #region propiedades

        private readonly IComboBox _ComboBoxExtensions;
        #endregion





        #region constructores
        public ImageReadingAutomationController(

            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork
            ) : base(_unitOfWork)
        {

            _ComboBoxExtensions = ComboBoxExtensions;

            //var list = new List<ImagenesAdicionalesTagEnum>();

            //list.Add(ImagenesAdicionalesTagEnum.Agua);

            //ImageReading("123", list);
        }
        #endregion


        //GET: Credit/ImageReadingAutomation

        //public ActionResult ImageReading(ttvm model)
        //{
        //    return View();
        //}

        //public ActionResult Index()
        //{

        //    string Id = "1025";
        //    List<ImagenesAdicionalesTagEnum> listTags = new List<ImagenesAdicionalesTagEnum>
        //    {
        //          ImagenesAdicionalesTagEnum.Agua,
        //          ImagenesAdicionalesTagEnum.Luz
        //     };


        //    return RedirectToAction("ImageReading", new ttvm { Id = Id, ListTags = listTags });
        //}



        //public class ttvm
        //{
        //    public string Id { get; set; }
        //    public ICollection<ImagenesAdicionalesTagEnum> ListTags { get; set; }
        //};


        //[AllowAnonymous]
        public ActionResult Index()
        {
            string Id = "cXKVy8gj9£x3";

            List<ImagenesAdicionalesTagEnum> listTags = new List<ImagenesAdicionalesTagEnum>
            {
                ImagenesAdicionalesTagEnum.Luz,
                ImagenesAdicionalesTagEnum.ComprobanteDomicilio
            };


            string serializedListTags = JsonConvert.SerializeObject(listTags);


            return RedirectToAction("ImageReading", new { Id = Id, ListTagsJson = serializedListTags });
        }
        //se va a tener que serializar

        //[AllowAnonymous]
        public ActionResult ImageReading(string Id, string ListTagsJson)
        {

            List<ImagenesAdicionalesTagEnum> listTags = JsonConvert.DeserializeObject<List<ImagenesAdicionalesTagEnum>>(ListTagsJson);



            ViewBag.Id = Id;
            ViewBag.ListTags = listTags;
            return View();
        }


        [HttpPost]
        //[AllowAnonymous]
        public JsonResult SaveImage(ImagenAdicionalSaveVM model)
        {
             IImagenesAdicionalesService _IMGService = new ImagenesAdicionalesService();
            //model.IdReferencia = "cXKVy8gj9£x3";
            try
            {
                if (model == null)
                {
                    return Json(new { success = false, errorMessage = "Modelo no válido." }, JsonRequestBehavior.AllowGet);
                }

                var validModel = _IMGService.GrabaImagenes(model);

                if (!validModel.Valido)
                {
                    return Json(new { success = false, errorMessage = validModel.Mensaje }, JsonRequestBehavior.AllowGet);
                }

                // Devuelve una respuesta de éxito
                return Json(new { success = true, redirectUrl = Url.Action("Index") }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, errorMessage = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }






    }
}