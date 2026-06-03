using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Admin;
using System.Collections.Generic;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class VideoTutorialUsersController : BaseController
    {
        // GET: Admin/VideoTutorialUsers
        #region Properties
        private readonly IEntityBaseRepository<VideoTutorials> _VideoTutorialUserRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        #endregion

        #region Constructor
        public VideoTutorialUsersController(
            IEntityBaseRepository<VideoTutorials> VideoTutorialUserRepository
            , IEntityBaseRepository<Parameter>  ParameterRepository
            , IUnitOfWork _unitOfWork
            )
            :
            base(_unitOfWork)
        {
            _VideoTutorialUserRepository = VideoTutorialUserRepository;
            _ParameterRepository = ParameterRepository;
        }
        #endregion

        #region Actions
        public ActionResult IndexTutorials()
        {
            List<VideoTutorialsVM> lst = new List<VideoTutorialsVM>();
            try
            {
                var data = _VideoTutorialUserRepository.GetAll();

                foreach (var item in data)
                    lst.Add(new VideoTutorialsVM(item));

                string RootPath = _ParameterRepository.GetParameter("Admin", "DefaultPathFiles");
                string DefaulFolder = RootPath + "VideoTutoriales/";
                ViewBag.PathVideo = DefaulFolder;
            }
            catch { }
            return View(lst);
        }
        #endregion
    }
}