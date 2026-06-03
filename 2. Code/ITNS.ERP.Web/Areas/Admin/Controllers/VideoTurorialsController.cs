using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Transactions;
using System.Web;
using System.Web.Mvc;



namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class VideoTurorialsController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<VideoTutorials> _VideoTutorialsRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;

        #endregion

        #region Constructor
        public VideoTurorialsController(
            IEntityBaseRepository<VideoTutorials> VideoTutorialsRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IUnitOfWork _unitOfWork
            )
            : base(_unitOfWork)
        {
            _VideoTutorialsRepository = VideoTutorialsRepository;
            _ParameterRepository = ParameterRepository;
        }
        #endregion

        #region Actions

        // GET: Admin/VideoTurorials
        public ActionResult Index()
        {

            ViewBag.ActionView = "Admin/VideoTurorials/Index";
            List<VideoTutorialsVM> lst = new List<VideoTutorialsVM>();
            try
            {
                var data = _VideoTutorialsRepository.GetAll();

                foreach (var item in data)
                    lst.Add(new VideoTutorialsVM(item));

                string RootPath = _ParameterRepository.GetParameter("Admin", "DefaultPathFiles");
                string DefaulFolder = RootPath + "VideoTutoriales/";//Server.MapPath(RootPath + "VideoTutoriales/");
                ViewBag.PathVideo = DefaulFolder;
            }
            catch { }
            return View("Index", lst);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.AddVideoTutorial;
            ViewBag.ActionView = "Create";
            VideoTutorialsVM vm = new VideoTutorialsVM()
            {
                Active = true
            };
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VideoTutorialsVM vm, List<HttpPostedFileBase> File)
        {
            ViewBag.Title = Resource.AddVideoTutorial;
            if (File == null)
                ModelState.AddModelError("Items", Resource.ErrorNullUploadVideo);
            else
            {
                if (File.Any(a => a == null))
                    ModelState.AddModelError("", Resource.NoVideoUpload);
            }

            //Validamos codigo padre no exista
            if (_VideoTutorialsRepository.ParentExists(vm.Code, null))
                ModelState.AddModelError("Code", Resource.CodeExists);

            //Validamos hijos codigos
            if (vm.Items != null)
            {
                if (vm.Items.Any())
                {
                    if (vm.Items.Any(a => a.Code == vm.Code))
                        ModelState.AddModelError("", "El codigo del padre y un hijo se repiten");
                    else
                    {
                        int Index = 0;
                        string Element = "Items[" + Index + "].Code";
                        foreach (var item in vm.Items)
                        {
                            if (_VideoTutorialsRepository.ParentExists(item.Code, null))
                                ModelState.AddModelError(Element, Resource.CodeExists);

                            Index++;
                        }
                    }
                }
            }


            try
            {
                if (ModelState.IsValid)
                {

                    string RootPath = _ParameterRepository.GetParameter("Admin", "DefaultPathFiles");

                    using (TransactionScope scope = new TransactionScope())
                    {
                        VideoTutorials Menu = new VideoTutorials();
                        Menu.UpdateVideoTutorials(vm, CurrentUserId, true);
                        _VideoTutorialsRepository.Add(Menu);
                        _unitOfWork.Commit();

                        if (vm.Items != null)
                        {
                            for (int i = 0; i < vm.Items.Count; i++)
                            {
                                VideoTutorials Children = new VideoTutorials();
                                VideoTutorialsVM vmChildre = new VideoTutorialsVM(vm.Items[i])
                                {
                                    ParentId = Menu.Id
                                };

                                Children.UpdateVideoTutorials(vmChildre, CurrentUserId, true);
                                if (File != null)
                                {
                                    if (File[i] != null)
                                    {
                                        string DefaulFolder = Server.MapPath(RootPath + "VideoTutoriales/" + Menu.Id + "/");
                                        string fileName = Path.GetFileName(File[i].FileName);

                                        string name1 = Regex.Replace(fileName, @"[^A-Za-z0-9.]+", "_");
                                        name1 = name1.Replace(" ", "_");

                                        string date1 = string.Format("{0:d_M_yyyy_HH_mm_ss}", DateTime.Now);
                                        string physicalPath = Path.Combine(DefaulFolder, string.Format("{0}_{1}", date1, name1));

                                        Directory.CreateDirectory(DefaulFolder);
                                        File[i].SaveAs(physicalPath);
                                        Children.NameFile = string.Format("{0}_{1}", date1, name1);
                                    }
                                }
                                
                                _VideoTutorialsRepository.Add(Children);
                            }
                        }
                        _unitOfWork.Commit();
                        scope.Complete();
                    }

                    return RedirectToAction("Index");
                }

            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Action = "Create";
            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {

            var updateVideoTutorialsRepository = _VideoTutorialsRepository.FindBy(a => a.Id == Id).FirstOrDefault();
            if (updateVideoTutorialsRepository == null)
                return RedirectToAction("Index");

            VideoTutorialsVM vm = new VideoTutorialsVM();


            vm = new VideoTutorialsVM(updateVideoTutorialsRepository);

            ViewBag.Title = ViewBag.Title = Resource.Edit + " " + Resource.VideoTutorial;



            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Admin/VideoTutorials/Index";


            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(VideoTutorialsVM vm, List<HttpPostedFileBase> File)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.VideoTutorial;

            if (File == null)
                ModelState.AddModelError("", Resource.ErrorNullUploadVideo);

            try
            {
                var updateVideoTutorialsRepository = _VideoTutorialsRepository.GetSingle(a => a.Id == vm.Id);

                if (updateVideoTutorialsRepository == null)
                    return RedirectToAction("Index");

              
                

                //Validamos codigo padre no exista
                if (_VideoTutorialsRepository.ParentExists(vm.Code, vm.Id))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                //Validamos hijos codigos
                if (vm.Items != null)
                {
                    if (vm.Items.Any())
                    {
                        if (vm.Items.Any(a => a.Code == vm.Code))
                            ModelState.AddModelError("", Resource.VideoCodeExists);
                        else
                        {
                            int Index = 0;
                            string Element = "Items[" + Index + "].Code";
                            foreach (var item in vm.Items)
                            {
                                if (_VideoTutorialsRepository.ParentExists(item.Code, item.Id))
                                    ModelState.AddModelError(Element, Resource.CodeExists);

                                Index++;
                            }
                        }
                    }
                }

                if (ModelState.IsValid)
                {
                    var DefaultFilePath = Path.Combine(CurrentPathFiles, "VideoTutoriales");

                    //elimina videos
                    var DataModel= updateVideoTutorialsRepository.ChildrenVideoTutorials.Select(a => a.Id);
                    var DataModelVM = vm.Items.Where(a => a.Id != 0).Select(b => b.Id);
                    var ChildDelete = _VideoTutorialsRepository.GetSingle(a => a.Id == a.Id);
                    var DefaultFilePathDelete = Path.Combine(CurrentPathFiles, "VideoTutoriales");

                    List<int> Ids_Delete = new List<int>();
                    foreach(var item in DataModel)
                    {
                        if (!DataModelVM.Contains(item))
                        {
                            Ids_Delete.Add(item);
                            var Child = _VideoTutorialsRepository.GetSingle(a => a.Id == item);
                            if (Child.NameFile != "" && Child.NameFile != null)
                            {
                                if (System.IO.File.Exists(Path.Combine(DefaultFilePath, updateVideoTutorialsRepository.Id.ToString(), Child.NameFile)))
                                    System.IO.File.Delete(Path.Combine(DefaultFilePath, updateVideoTutorialsRepository.Id.ToString(), Child.NameFile));

                            }
                        }

                        //_VideoTutorialsRepository.DeleteWhere(a=>a.Id==item);
                        //_unitOfWork.Commit();
                     
                    }

                    _VideoTutorialsRepository.DeleteWhere(a => Ids_Delete.Contains(a.Id));
                    _unitOfWork.Commit();


                    updateVideoTutorialsRepository.UpdateVideoTutorials(vm, CurrentUserId, false);
                    _VideoTutorialsRepository.Edit(updateVideoTutorialsRepository);


                    if (vm.Items != null)
                    {
                     


                        foreach (var item in vm.Items)
                        {
                            if (item.Id == 0)
                            {
                                //agregar video al momento de editar
                                var _File = File[vm.Items.IndexOf(item)];


                                VideoTutorials tutorials = new VideoTutorials();
                                VideoTutorialsVM vmChildre = new VideoTutorialsVM(item)
                                {
                                    ParentId = updateVideoTutorialsRepository.Id
                                };

                                tutorials.UpdateVideoTutorials(vmChildre, CurrentUserId, true);
                                _VideoTutorialsRepository.Add(tutorials);

                                if (_File != null)
                                {

                                    /*
                                       string DefaulFolder = Server.MapPath(RootPath + "VideoTutoriales/" + Menu.Id + "/");
                                        string fileName = Path.GetFileName(File[i].FileName);

                                        string name1 = Regex.Replace(fileName, @"[^A-Za-z0-9.]+", "_");
                                        name1 = name1.Replace(" ", "_");

                                        string date1 = string.Format("{0:d_M_yyyy_HH_mm_ss}", DateTime.Now);
                                        string physicalPath = Path.Combine(DefaulFolder, string.Format("{0}_{1}", date1, name1));

                                        Directory.CreateDirectory(DefaulFolder);
                                        File[i].SaveAs(physicalPath);
                                        vmChildre.NameFile = string.Format("{0}_{1}", date1, name1);
                                     */
                                    var FilePath = Path.Combine(DefaultFilePath, updateVideoTutorialsRepository.Id.ToString());
                                    string fileName = Path.GetFileName(_File.FileName);

                                    string name1 = Regex.Replace(fileName, @"[^A-Za-z0-9.]+", "_");
                                    name1 = name1.Replace(" ", "_");

                                    string date1 = string.Format("{0:d_M_yyyy_HH_mm_ss}", DateTime.Now);
                                    string physicalPath = Path.Combine(FilePath, string.Format("{0}_{1}", date1, name1));

                                    Directory.CreateDirectory(FilePath);

                                    _File.SaveAs(physicalPath);

                                    tutorials.NameFile = string.Format("{0}_{1}", date1, name1);
                                }

                                _unitOfWork.Commit();


                            }
                            else
                            {
                                //editar videos
                                var Child = _VideoTutorialsRepository.GetSingle(a => a.Id == item.Id);

                                if (Child != null)
                                {
                                    VideoTutorialsVM HelperVM = new VideoTutorialsVM(item)
                                    {
                                        ParentId = Child.ParentId
                                    };

                                    Child.UpdateVideoTutorials(HelperVM, CurrentUserId, false);

                                    var _File = File[vm.Items.IndexOf(item)];
                                    if (_File != null)
                                    {
                                        var FilePath = Path.Combine(DefaultFilePath, updateVideoTutorialsRepository.Id.ToString());
                                        string fileName = Path.GetFileName(_File.FileName);

                                        string name1 = Regex.Replace(fileName, @"[^A-Za-z0-9.]+", "_");
                                        name1 = name1.Replace(" ", "_");

                                        string date1 = string.Format("{0:d_M_yyyy_HH_mm_ss}", DateTime.Now);
                                        string physicalPath = Path.Combine(FilePath, string.Format("{0}_{1}", date1, name1));

                                        Directory.CreateDirectory(FilePath);

                                        _File.SaveAs(physicalPath);

                                        if (Child.NameFile != "" && Child.NameFile != null)
                                        {
                                            if (System.IO.File.Exists(Path.Combine(DefaultFilePath, updateVideoTutorialsRepository.Id.ToString(), Child.NameFile)))
                                                System.IO.File.Delete(Path.Combine(DefaultFilePath, updateVideoTutorialsRepository.Id.ToString(), Child.NameFile));

                                        }

                                        Child.NameFile = string.Format("{0}_{1}", date1, name1);
                                    }


                                }
                            }
                        }
                    }
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }

            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Action = "Edit";

            return View("Create", vm);
        }
        #endregion      
    }
}