using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Ecommerce.Controllers
{
    public class LogController : BaseController
    {
        // GET: Ecommerce/Log
        #region Properties 

        private readonly IComboBox _IComboBox;
        private readonly IEntityBaseRepository<Ecommerce_GroupLog> _Ecommerce_GroupLogRepository;
        private readonly IEntityBaseRepository<Company> _Companyrepository;
        #endregion

        #region Constructor
        public LogController(

             IComboBox ComboBoxExtensions,
             IEntityBaseRepository<Ecommerce_GroupLog> Ecommerce_GroupLogRepository,
             IEntityBaseRepository<Company> Companyrepository,




        IUnitOfWork _iunitOfWork
            ) : base(_iunitOfWork)
        {

            _IComboBox = ComboBoxExtensions;
            _Ecommerce_GroupLogRepository = Ecommerce_GroupLogRepository;
   
            _Companyrepository = Companyrepository;


        }
        #endregion
        public ActionResult GroupLog()
        {

            List<GroupLogVM> Lst_Item = new List<GroupLogVM>();

            var GetData = _Ecommerce_GroupLogRepository.FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId)
                .AsNoTracking()
                .ToList();

            foreach (var data in GetData)
                Lst_Item.Add(new GroupLogVM(data));

            ViewBag.Action = "GroupLog";
            return View(Lst_Item);
        }
    }
}