using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Ecommerce
{
    public class MenuClassController : BaseController
    {
        // GET: Catalog/MenuClass
        #region propiedades
        private readonly IEntityBaseRepository<Model.Classification_1> _ClassRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region constructores
        public MenuClassController(IEntityBaseRepository<Model.Classification_1> ClassRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _ClassRepository = ClassRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        public ActionResult Index()
        {
            try
            {

            }
            catch { }

            return View();
        }
    }
}