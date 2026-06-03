using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog.Customer;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Costumer
{
    public class CustomerTagsController : BaseController
    {
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CustomerBillTo> _CustomerBillToRepository;
        private readonly IEntityBaseRepository<CustomerShipTo> _CustomerShipToRepository;
        private readonly IEntityBaseRepository<RetailCustomerTags> _RetailCustomerTagsRepository;



        public CustomerTagsController(
              IEntityBaseRepository<Customer> CustomerRepository
            , IComboBox ComboBoxExtensions
             , IEntityBaseRepository<Company> CompanyRepository
             , IEntityBaseRepository<CustomerBillTo> CustomerBillToRepository
            , IEntityBaseRepository<CustomerShipTo> CustomerShipToRepository
            , IEntityBaseRepository<RetailCustomerTags> RetailCustomerTagsRepository
            , IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _CustomerRepository = CustomerRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CompanyRepository = CompanyRepository;
            _CustomerBillToRepository = CustomerBillToRepository;
            _CustomerShipToRepository = CustomerShipToRepository;
            _RetailCustomerTagsRepository = RetailCustomerTagsRepository;


        }


        // GET: Catalog/CustomerTags
        public ActionResult Index()
        {
            DateTime DateStart = DateTime.Now.AddDays(-1);
            DateTime DateEnd = DateTime.Now;


            IEnumerable<CustomerTagsVM> lst_tags = new List<CustomerTagsVM>();

            lst_tags = _RetailCustomerTagsRepository.GetCustomerTags(CurrentCompanyId, DateStart, DateEnd,"",null)
                                                   .AsNoTracking()
                                                   .ToList()
                                                   .Select(a => new CustomerTagsVM(a));

            ViewBag.DateStart = DateStart; ;
            ViewBag.DateEnd = DateEnd;
            ViewBag.UserIsPosGerente = (User.IsInRole("POS_Gerente") || User.IsInRole("Admin"));

            ViewBag.ActionMenuUrl = "/Catalog/CustomerTags";
            ViewBag.ActionMenuOperation = "Detail";

            return View(lst_tags);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, string Tag, bool? IsTelcel)
        {

            IEnumerable<CustomerTagsVM> lst_tags = new List<CustomerTagsVM>();

            lst_tags = _RetailCustomerTagsRepository.GetCustomerTags(CurrentCompanyId, DateStart, DateEnd, Tag, IsTelcel)
                                                   .AsNoTracking()
                                                   .ToList()
                                                   .Select(a => new CustomerTagsVM(a));

                               

            ViewBag.DateStart = DateStart; ;
            ViewBag.DateEnd = DateEnd;
            ViewBag.ActionMenuUrl = "/Catalog/CustomerTags";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.UserIsPosGerente =( User.IsInRole("POS_Gerente") || User.IsInRole("Admin"));
            return View(lst_tags);
        }

        public ActionResult Create( ){

            ViewBag.Custumers = _ComboBoxExtensions.GetCustomerWithProspects(CurrentCompanyId, true);
            ViewBag.Action = "Create";
            ViewBag.Title =string.Format("{0} TAG {1}", Resource.Add,Resource.Customer);
            ViewBag.ActionMenuUrl = "/Catalog/CustomerTags";
            ViewBag.ActionMenuOperation = "Write";
            return View();
}

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create (CustomerTagsVM vm)
        {
            try
            {



                if (!ModelState.IsValid)
                     goto _return;

                string _TagClean = vm.Tag.Replace(" ", "");

                if (_RetailCustomerTagsRepository.Any(x => x.Tag == _TagClean && x.IsTelcel == vm.IsTelcel))
                    ModelState.AddModelError("Tag", Resource.CodeExists);

                if (!ModelState.IsValid)
                    goto _return;


                RetailCustomerTags newtag = new RetailCustomerTags
                    {
                        Cat_CustomerId_FK = vm.CustomerId.Value,
                        Tag = _TagClean,
                        IsTelcel=vm.IsTelcel,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };

                    _RetailCustomerTagsRepository.Add(newtag);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");

                
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            _return:
            ViewBag.Custumers = _ComboBoxExtensions.GetCustomerWithProspects(CurrentCompanyId, true);
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} TAG {1}", Resource.Add, Resource.Customer);
            ViewBag.ActionMenuUrl = "/Catalog/CustomerTags";
            ViewBag.ActionMenuOperation = "Write";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteTag(int Id)
        {
            try
            {
                if (!User.IsInRole("POS_Gerente") && !User.IsInRole("Admin"))
                    return Json(false);

                var dataToDelete = _RetailCustomerTagsRepository.GetSingle(a => a.Id == Id);

                if (dataToDelete == null)
                    return Json(false);

                if (dataToDelete.RetailCustomerTag_PaymentRenference.Any())
                {
                    dataToDelete.Tag += "_XXX";
                    dataToDelete.Modified_Date = DateTime.Now;
                    dataToDelete.Modified_User = CurrentUserId;
                    

                }
                else
                {
                    _RetailCustomerTagsRepository.Delete(dataToDelete);
                }
                
                _unitOfWork.Commit();

                return Json(true);
            }
            catch 
            {

                return Json(false);
            }
            



        }


        public ActionResult GetExcelCostumerTags(DateTime DateStart, DateTime DateEnd, string Tag, bool? IsTelcel)
        {
            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.RFC, typeof(string));
                dt.Columns.Add(Resource.Name, typeof(string));
                dt.Columns.Add(Resource.Email, typeof(string));
                dt.Columns.Add(Resource.PhoneNumber, typeof(string));
                dt.Columns.Add("TAG", typeof(string));
                dt.Columns.Add(Resource.ApplayTo, typeof(string));
                dt.Columns.Add(Resource.CreatedDate + " (TAG)", typeof(DateTime));


                List<CustomerTagsVM> lst_tags = new List<CustomerTagsVM>();

                _RetailCustomerTagsRepository.GetCustomerTags(CurrentCompanyId, DateStart, DateEnd, Tag, IsTelcel)
                                             .OrderBy(a => a.Customer.Code)
                                             .AsNoTracking()
                                             .ToList()
                                             .Select(a => new CustomerTagsVM(a));

                foreach (var item in lst_tags)
                {

                    dt.Rows.Add(
                        item.Customer_RFC,
                        item.Customer,
                        item.Customer_Email,
                        item.Customer_Phone,
                        item.Tag,
                        item.IsTelcel ? "Telcel" : "PayJoy",
                        item.CreateDate
                        );
                }


                string FileNaMe = string.Format("{0}", Resource.Catalog + " " + Resource.Customer + " TAGS");
                var FileBytes = Utilities.DataTableToExcel(dt, FileNaMe, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileNaMe));
            }

            catch(Exception e)
            {
                return Content(e.Message);
            }
        }
        
    }
}