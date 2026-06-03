using ITNS.ERP.Localization;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Data.Extensions.Catalog;
using System.IO;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class LabelIconController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Label_Icon> _Label_IconRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        #endregion

        #region Constructor
        public LabelIconController(
            IEntityBaseRepository<Label_Icon> Label_IconRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IUnitOfWork _unitOfWork
            )
            : base(_unitOfWork)
        {
            _Label_IconRepository = Label_IconRepository;
            _ParameterRepository = ParameterRepository;
        }
        #endregion

        #region Action

        public ActionResult Index()
        {
            //ViewBag.ActionMenuUrl = "/Catalog/Label/Index";
            ViewBag.ActionMenuOperation = "Detail";

            ICollection<LabelIconVM> result = new List<LabelIconVM>(); 
            try
            {
                foreach (var item in _Label_IconRepository.GetAll())
                    result.Add(new LabelIconVM(item));

                ViewBag.FileDirect = "/Files/" + CurrentCompanyId + "/LabelIcon/";
                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo Label;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }

            return View(result);
        }
          
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(LabelIconVM vm)
        {
            try
            {
                ViewBag.FileDirect = "/Files/" + CurrentCompanyId + "/LabelIcon/";
                if (vm.Icon != null)
                { 
                    Label_Icon UpdateLabel = new Label_Icon();
                    UpdateLabel.Name = vm.Icon.FileName;
                    UpdateLabel.Comment = vm.Comment;
                    UpdateLabel.Active = true;
                    UpdateLabel.Created_Date = DateTime.Now;
                    UpdateLabel.Created_User = CurrentUserId;
                    UpdateLabel.Url = "";

                    _Label_IconRepository.Add(UpdateLabel);
                    _unitOfWork.Commit();

                    int fileSize = vm.Icon.ContentLength;
                    string fileName = vm.Icon.FileName;
                    string mimeType = vm.Icon.ContentType;
                    System.IO.Stream fileStream = vm.Icon.InputStream;
                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\LabelIcon\" + UpdateLabel.Id + @"\";

                    if (!Directory.Exists(FileDirect))
                    {
                        Directory.CreateDirectory(FileDirect);
                    }

                    UpdateLabel.Url = FileDirect + fileName;

                    _Label_IconRepository.Edit(UpdateLabel);
                    _unitOfWork.Commit();

                    vm.Icon.SaveAs(FileDirect + fileName);
                }

                return RedirectToAction("Index");
            }
            catch (Exception e) 
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }
             
            return View(vm);
        }


        [HttpPost] 
        public ActionResult Edit(int Id, string Name, bool Active)
        {
            try
            { 

                var li = _Label_IconRepository.GetSingle(s => s.Id == Id);
                li.Comment = Name;
                li.Active = Active;
                li.Modified_Date = DateTime.Now;
                li.Modified_User = CurrentUserId;

                _Label_IconRepository.Edit(li);
                _unitOfWork.Commit();
            }
            catch (Exception e)
            { return Json(0); }
            return Json(1);
        }

        #endregion
    }
}