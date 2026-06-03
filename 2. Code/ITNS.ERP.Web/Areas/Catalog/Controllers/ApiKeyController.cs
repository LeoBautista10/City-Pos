using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using System.Security.Cryptography;
using ITNS.ERP.Services;
using System.Data.Entity;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class ApiKeyController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<ApiKey> _ApiKeyRepository;
        #endregion

        #region Constructor
        public ApiKeyController(
            IEntityBaseRepository<ApiKey> ApiKeyRepository
            , IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _ApiKeyRepository = ApiKeyRepository;
        }
        #endregion
        // GET: Catalog/ApiKey

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        public ActionResult Index()
        {
         
           
           var  result = _ApiKeyRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active)
                                         .AsNoTracking()
                                         .ToList()
                                         .Select(a => new ApiKeyVM(a));


               

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo ApiKey ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
     
            //ViewBag.ActionMenuUrl = "/Catalog/ApiKey/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            return View(result);
        }

       
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Newkey(string Description)
        {
            if (string.IsNullOrWhiteSpace(Description))
                return Json(0);


             ApiKey NewItem = new ApiKey();
                string newKey = GenerateApiKey();
                ApiKeyVM vm = new ApiKeyVM
                {
                    Active = true,
                    Key = EncryptionService.Encrypt(newKey),
                    Description=Description
                };
                NewItem.CreateApiKey(vm, CurrentUserId,CurrentCompanyId, true);

                _ApiKeyRepository.Add(NewItem);
                _unitOfWork.Commit();

                return Json(vm.Key);
          
        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult DeleteKey(int KeyId)
        {
            var KeyData = _ApiKeyRepository.FindBy(a => a.Id == KeyId &&
                                                        a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                        a.Active)
                 .FirstOrDefault();


            if (KeyData == null)
                return Json(0);

            KeyData.Active = false;
            _ApiKeyRepository.Edit(KeyData);
            _unitOfWork.Commit();

            return Json(1);

        }
        

        public static string GenerateApiKey()
        {
            var bytes = new byte[32]; 
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            return Convert.ToBase64String(bytes);
        }

    }
}