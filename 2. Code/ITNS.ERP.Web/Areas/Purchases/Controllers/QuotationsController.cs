using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Purchases.Quotations;
using ITNS.ERP.Web.ViewModels.Purchases.Requisitions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Purchases.Controllers
{
    public class QuotationsController : BaseController
    {
        #region Properties          
        private readonly IEntityBaseRepository<Quotation> _QuotationRepository;
        private readonly IEntityBaseRepository<QuotationFile> _QuotationFileRepository;
        private readonly IEntityBaseRepository<Requisition> _RequisitionRepository;
        private readonly IEntityBaseRepository<RequisitionItem> _RequisitionItemRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<Group> _GroupRepository;
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        private readonly IEntityBaseRepository<ArticleProviderAgreement> _ArticleProviderAgreementRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<UserGroup> _UserGroupRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        protected readonly IComboBox _IComboBox;

        #endregion

        #region Constructor 
        public QuotationsController(
            IEntityBaseRepository<Quotation> QuotationRepository
            ,IEntityBaseRepository<QuotationFile> QuotationFileRepository
            ,IEntityBaseRepository<Requisition> RequisitionRepository
            ,IEntityBaseRepository<RequisitionItem> RequisitionItemRepository
            ,IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            ,IEntityBaseRepository<Group> GroupRepository
            ,IEntityBaseRepository<Provider> ProviderRepository
            ,IEntityBaseRepository<ArticleProviderAgreement> ArticleProviderAgreementRepository
            ,IEntityBaseRepository<Currency> CurrencyRepository
            ,IEntityBaseRepository<Company> CompanyRepository
            ,IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IComboBox IComboBox
            ,IUnitOfWork unitOfWork
            , IEntityBaseRepository<UserGroup> UserGroupRepository
            )
            : base(unitOfWork)
        {
            _QuotationRepository = QuotationRepository;
            _QuotationFileRepository = QuotationFileRepository;
            _RequisitionRepository = RequisitionRepository;
            _RequisitionItemRepository = RequisitionItemRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _GroupRepository = GroupRepository;
            _ProviderRepository = ProviderRepository;
            _ArticleProviderAgreementRepository = ArticleProviderAgreementRepository;
            _CurrencyRepository = CurrencyRepository;
            _CompanyRepository = CompanyRepository;
            _ParameterRepository = ParameterRepository;
            _IComboBox = IComboBox;
            _UserGroupRepository = UserGroupRepository;
            _ArticleRepository = ArticleRepository;
        }
        #endregion

        #region Actions

        #region Normal Quotation

        public ActionResult Index()
        {
            ICollection<QuotationVM> Result = new List<QuotationVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _QuotationRepository.GetQuotations(DateTime.Now.AddMonths(-3), DateTime.Now, CurrentCompanyId, null, null, null, null, false, users))
                    Result.Add(new QuotationVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo Quotations;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            ViewBag.ActionMenuUrl = "/Purchases/Quotations/Index";

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Status = CbmStatus;
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Provider, int? Currency, int? Group, int? Status)
        {
            ICollection<QuotationVM> Result = new List<QuotationVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _QuotationRepository.GetQuotations(DateTime.Now.AddMonths(-3), DateTime.Now, CurrentCompanyId, Provider, Currency, Group, Status, false, users))
                    Result.Add(new QuotationVM(item));
            }
            catch { }

            ViewBag.ActionMenuUrl = "/Purchases/Quotations/Index";

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Status = CbmStatus;
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            return View(Result);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Purchases/Quotations/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Group = CbmGroups;
            ViewBag.Currency = _IComboBox.GetCurrency(true);

            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            ViewBag.Title = Resource.New + " " + Resource.Quotation;
            ViewBag.Action = "Create";

            return View("Quotation");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(QuotationVM vm, List<HttpPostedFileBase> fileUpload)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Quotations/Index";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    int Folio = _QuotationRepository.NextFolio(_CompanyRepository, CurrentCompanyId, false);
                    Quotation NewQuotation = new Quotation();
                    NewQuotation.AddQuotation(vm, Folio, CurrentCompanyId, CurrentUserId);
                    _QuotationRepository.Add(NewQuotation);

                    _unitOfWork.Commit();

                    #region Update RequisitionItem
                    foreach (var item in vm.RequisitionItemIds.Where(a => a != 0))
                    {
                        var ReqItem = _RequisitionItemRepository.GetSingle(a => a.Id == item);
                        if (ReqItem != null)
                            ReqItem.AddQuotationToReqItem(NewQuotation.Id, CurrentUserId);
                    }

                    _unitOfWork.Commit();
                    #endregion

                    #region Files

                    if (fileUpload != null && fileUpload.Count > 0)
                    { 
                        string DefaultFolder = _ParameterRepository.GetParameter("Admin", "PhysicalPathFiles");
                        string FullDefaultPath = Server.MapPath(Path.Combine(DefaultFolder, CurrentCompanyId.ToString(), "Quotation", Folio.ToString()));

                        Directory.CreateDirectory(FullDefaultPath);

                        foreach (HttpPostedFileBase item in fileUpload)
                        {
                            if (item != null)
                            {
                                string PhysicalPath = Path.Combine(FullDefaultPath, item.FileName);
                                item.SaveAs(PhysicalPath);

                                QuotationFile NewFile = new QuotationFile();
                                NewFile.AddFile(NewQuotation.Id, item.FileName, CurrentUserId);
                                _QuotationFileRepository.Add(NewFile);
                            }
                        }

                        _unitOfWork.Commit();
                    }

                    #endregion

                    scope.Complete();

                    return RedirectToAction("Detail", new { NewQuotation.Id });
                }
            }
            catch { return RedirectToAction("Index"); }
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
        }

        public ActionResult Detail(int Id)
        {
            try
            {
                var Quotation = _QuotationRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                QuotationVM vm = new QuotationVM(Quotation);


                ViewBag.ActionMenuUrl = "/Purchases/Quotations/Index";
                ViewBag.ActionMenuOperation = "Detail";


                ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, false);
                ViewBag.Currency = _IComboBox.GetCurrency(true);

                ViewBag.Title = Resource.Detail + " " + Resource.Quotation + " " + Resource.Folio + ": " + vm.Folio;
                ViewBag.Action = "Detail";

                return View("Quotation", vm);
            }
            catch { return RedirectToAction("Index"); }
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
        }

        public ActionResult Download(int Id)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Quotations/Index";
            try
            {
                var _File = _QuotationFileRepository.GetSingle(a => a.Id == Id, a => a.Quotation);
                if (_File == null)
                    return null;

                string DefaultFolder = _ParameterRepository.GetParameter("Admin", "PhysicalPathFiles");
                string FullDefaultPath = Server.MapPath(Path.Combine(DefaultFolder, CurrentCompanyId.ToString(), "Quotation", _File.Quotation.Folio.ToString()));
                string PhysicalPath = Path.Combine(FullDefaultPath, _File.Name);

                byte[] fileBytes = System.IO.File.ReadAllBytes(PhysicalPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, _File.Name);
            }
            catch { return Content(""); }
        }

        #endregion

        #region Semi Direct Quotation

        public ActionResult SemiDirectIndex()
        {
            ICollection<DirectQuotationVM> Result = new List<DirectQuotationVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _QuotationRepository.GetQuotations(DateTime.Now.AddMonths(-3), DateTime.Now, CurrentCompanyId, null, null, null, null, false, users))
                    Result.Add(new DirectQuotationVM(item));
            }
            catch { }

            ViewBag.ActionMenuUrl = "/Purchases/Quotations/SemiDirectIndex";

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Status = CbmStatus;
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SemiDirectIndex(DateTime DateStart, DateTime DateEnd, int? Provider, int? Currency, int? Group, int? Status)
        {
            ICollection<DirectQuotationVM> Result = new List<DirectQuotationVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _QuotationRepository.GetQuotations(DateStart, DateEnd, CurrentCompanyId, Provider, Currency, Group, Status, false, users))
                    Result.Add(new DirectQuotationVM(item));
            }
            catch { }

            ViewBag.ActionMenuUrl = "/Purchases/Quotations/SemiDirectIndex";

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Status = CbmStatus;
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            return View(Result);
        }

        public ActionResult SemiDirectCreate()
        {
            ViewBag.ActionMenuUrl = "/Purchases/Quotations/SemiDirectIndex";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Group = CbmGroups;
            ViewBag.Currency = _IComboBox.GetCurrency(true);

            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            ViewBag.Title = Resource.New + " " + Resource.Quotation;
            ViewBag.Action = "SemiDirectCreate";

            return View("SemiDirectQuotation");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SemiDirectCreate(DirectQuotationVM vm)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Quotations/SemiDirectIndex";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        int QuotationFolio = _QuotationRepository.NextFolio(_CompanyRepository, CurrentCompanyId, false);

                        Quotation NewQuotation = new Quotation();
                        NewQuotation.AddDirectQuotation(vm, QuotationFolio, false, CurrentCompanyId, CurrentUserId);
                        _QuotationRepository.Add(NewQuotation);

                        _unitOfWork.Commit();

                        #region Purchase Order
                        int POFolio = _PurchaseOrderRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                        var Provider = _ProviderRepository.GetSingle(a => a.Id == vm.ProviderId.Value);
                        decimal IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

                        PurchaseOrder NewPurchaseOrder = new PurchaseOrder();
                        var ExchangeRate = _CurrencyRepository.GetSingle(a => a.Id == vm.CurrencyId.Value).ExchangeRate;
                        NewPurchaseOrder.AddPurchaseOrder(vm, CurrentCompanyId, POFolio, NewQuotation.Id, Provider, IVA, ExchangeRate, CurrentUserId);

                        List<int> TypeProducts = new List<int>()  {
                                            5//Inderectos
                                            ,4//Servicios
                                        };

                        List<int> ArtcileId = NewPurchaseOrder.PurchaseOrderItem.Select(s => s.Cat_ArticleId_FK.Value).ToList();
                        var Article = _ArticleRepository.GetAll().Where(w => ArtcileId.Contains(w.Id));
                        if (Article.Where(w => w.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK ==4)).Count() == Article.Count())
                        {
                            NewPurchaseOrder.ArticleService = false;
                        }

                        _PurchaseOrderRepository.Add(NewPurchaseOrder);

                        _unitOfWork.Commit();

                        #endregion

                        #region RequisitionItem 
                        if (vm.Item != null)
                        {
                            foreach (var item in vm.Item)
                            {
                                if (item.Selected)
                                {
                                    var RequisitionItem = _RequisitionItemRepository.GetSingle(a => a.Id == item.RequisitionItemId);
                                    int POItemId = NewPurchaseOrder.PurchaseOrderItem.FirstOrDefault(a => a.Cat_ArticleId_FK == RequisitionItem.Cat_ArticleId_FK).Id;
                                    RequisitionItem.PO_PurchaseOrderItemId_FK = POItemId;
                                    RequisitionItem.Qtn_QuotationId_FK = NewQuotation.Id;
                                    RequisitionItem.Modified_User = CurrentUserId;
                                    RequisitionItem.Modified_Date = DateTime.Now;

                                    if (item.Quantity != item.RequisitionQuantity)
                                    {
                                        decimal Remaining = RequisitionItem.Quantity - item.Quantity.Value;
                                        
                                        var NewRequisitionItem = new RequisitionItem
                                        {
                                            Req_RequisitionId_FK = RequisitionItem.Req_RequisitionId_FK
                                            ,Cat_ArticleId_FK = RequisitionItem.Cat_ArticleId_FK
                                            ,Quantity = Remaining
                                            ,UnitCost = RequisitionItem.UnitCost
                                            ,Observations = RequisitionItem.Observations
                                            ,Created_User = CurrentUserId
                                            ,Created_Date = DateTime.Now
                                        };

                                        _RequisitionItemRepository.Add(NewRequisitionItem);

                                        RequisitionItem.Quantity -= Remaining;
                                    }
                                }
                            }
                        }
                        #endregion

                        _unitOfWork.Commit();

                        scope.Complete();

                        return RedirectToAction("SemiDirectIndex");
                    }
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Group = CbmGroups;
            ViewBag.Currency = _IComboBox.GetCurrency(true);

            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

            ViewBag.Title = Resource.New + " " + Resource.Quotation;
            ViewBag.Action = "SemiDirectCreate";

            return View("SemiDirectQuotation");
        }

        public ActionResult SemiDirectDetail(int Id)
        {
            try
            {
                var Quotation = _QuotationRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                DirectQuotationVM vm = new DirectQuotationVM(Quotation);


                ViewBag.ActionMenuUrl = "/Purchases/Quotations/SemiDirectIndex";
                ViewBag.ActionMenuOperation = "Detail";


                ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);
                ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, null);
                ViewBag.Currency = _IComboBox.GetCurrency(null);
                ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

                ViewBag.Title = Resource.Detail + " " + Resource.Quotation + " " + Resource.Folio + ": " + vm.Folio;
                ViewBag.Action = "SemiDirectDetail";
                ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

                return View("SemiDirectQuotation", vm);
            }
            catch { return RedirectToAction("SemiDirectIndex"); }
            
        }

        #endregion

        #region DirectQuotation

        public ActionResult DirectIndex()
        {
            ICollection<DirectQuotationVM> Result = new List<DirectQuotationVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _QuotationRepository.GetQuotations(DateTime.Now.AddMonths(-3), DateTime.Now, CurrentCompanyId, null, null, null, null, true, users))
                    Result.Add(new DirectQuotationVM(item));
            }
            catch { }

            ViewBag.ActionMenuUrl = "/Purchases/Quotations/DirectIndex";

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.Status = CbmStatus;

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DirectIndex(DateTime DateStart, DateTime DateEnd, int? Provider, int? Currency, int? Group, int? Status)
        {
            ICollection<DirectQuotationVM> Result = new List<DirectQuotationVM>();
            try
            {
                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                foreach (var item in _QuotationRepository.GetQuotations(DateTime.Now.AddMonths(-3), DateTime.Now, CurrentCompanyId, Provider, Currency, Group, Status, true, users))
                    Result.Add(new DirectQuotationVM(item));
            }
            catch { }

            ViewBag.ActionMenuUrl = "/Purchases/Quotations/DirectIndex";

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Status = CbmStatus;
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            return View(Result);
        }

        public ActionResult DirectCreate()
        {
            ViewBag.ActionMenuUrl = "/Purchases/Quotations/DirectIndex";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Provider = CbmDirectProvider;
            ViewBag.Currency = _IComboBox.GetCurrency(true);

            ViewBag.Title = Resource.New + " " + Resource.DirectQuotation;
            ViewBag.Action = "DirectCreate";
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            return View("DirectQuotation");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DirectCreate(DirectQuotationVM vm)
        {
            ViewBag.ActionMenuUrl = "/Purchases/Quotations/DirectIndex";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        int QuotationFolio = _QuotationRepository.NextFolio(_CompanyRepository, CurrentCompanyId, true);

                        Quotation NewQuotation = new Quotation();
                        NewQuotation.AddDirectQuotation(vm, QuotationFolio, true, CurrentCompanyId, CurrentUserId);
                        _QuotationRepository.Add(NewQuotation);

                        _unitOfWork.Commit();

                        #region Purchase Order
                        int POFolio = _PurchaseOrderRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                        var Provider = _ProviderRepository.GetSingle(a => a.Id == vm.ProviderId.Value);
                        decimal IVA = decimal.Parse(_ParameterRepository.GetParameter("Admin", "IVA"));

                        PurchaseOrder NewPurchaseOrder = new PurchaseOrder();
                        var ExchangeRate = _CurrencyRepository.GetSingle(a => a.Id == vm.CurrencyId.Value).ExchangeRate;
                        NewPurchaseOrder.AddPurchaseOrder(vm, CurrentCompanyId, POFolio, NewQuotation.Id, Provider, IVA, ExchangeRate, CurrentUserId);
                        _PurchaseOrderRepository.Add(NewPurchaseOrder);

                        _unitOfWork.Commit();

                        #endregion

                        #region RequisitionItem
                        if (vm.Item != null)
                        {
                            foreach (var item in vm.Item)
                            {
                                if (item.Selected)
                                {
                                    var RequisitionItem = _RequisitionItemRepository.GetSingle(a => a.Id == item.RequisitionItemId);
                                    int POItemId = NewPurchaseOrder.PurchaseOrderItem.FirstOrDefault(a => a.Cat_ArticleId_FK == RequisitionItem.Cat_ArticleId_FK).Id;
                                    RequisitionItem.PO_PurchaseOrderItemId_FK = POItemId;
                                    RequisitionItem.Qtn_QuotationId_FK = NewQuotation.Id;
                                    RequisitionItem.Modified_User = CurrentUserId;
                                    RequisitionItem.Modified_Date = DateTime.Now;

                                    if (item.Quantity != item.RequisitionQuantity)
                                    {
                                        decimal Remaining = RequisitionItem.Quantity - item.Quantity.Value;
                                        
                                        var NewRequisitionItem = new RequisitionItem
                                        {
                                            Req_RequisitionId_FK = RequisitionItem.Req_RequisitionId_FK
                                            ,Cat_ArticleId_FK = RequisitionItem.Cat_ArticleId_FK
                                            ,Quantity = Remaining
                                            ,UnitCost = RequisitionItem.UnitCost
                                            ,Observations = RequisitionItem.Observations
                                            ,Created_User = CurrentUserId
                                            ,Created_Date = DateTime.Now
                                        };

                                        _RequisitionItemRepository.Add(NewRequisitionItem);

                                        RequisitionItem.Quantity -= Remaining;
                                    }
                                }
                            }
                        }
                        #endregion

                        _unitOfWork.Commit();

                        scope.Complete();

                        return RedirectToAction("DirectIndex");
                    }
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Provider = CbmDirectProvider;
            ViewBag.Currency = _IComboBox.GetCurrency(true);

            ViewBag.Title = Resource.New + " " + Resource.DirectQuotation;
            ViewBag.Action = "DirectCreate";
            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            return View("DirectQuotation", vm);
        }

        public ActionResult DirectDetail(int Id)
        {
            try
            {
                var Quotation = _QuotationRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                DirectQuotationVM vm = new DirectQuotationVM(Quotation);


                ViewBag.ActionMenuUrl = "/Purchases/Quotations/DirectIndex";
                ViewBag.ActionMenuOperation = "Detail";


                ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);
                ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, null);
                ViewBag.Currency = _IComboBox.GetCurrency(null);
                ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
                ViewBag.Title = Resource.Detail + " " + Resource.DirectQuotation + " " + Resource.Folio + ": " + vm.Folio;
                ViewBag.Action = "DirectDetail";

                return View("DirectQuotation", vm);
            }
            catch { return RedirectToAction("DirectIndex"); }
            
        }

        #endregion

        #endregion

        #region Ajax

        [HttpPost]
        public ActionResult GetRequsitionItems(int Group)
        {
            try
            {
                return Json(CbmRequisitions(Group));
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetProviders(int Group)
        {
            try
            {
                return Json(CbmProviders(Group));
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetDefaultProviderCurrency(int Provider)
        {
            try
            {
                return Json(_ProviderRepository.GetSingle(a => a.Id == Provider).Cat_CurrencyId_FK);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetTree(IEnumerable<int> RequisitionIds)
        {
            try
            {
                ICollection<RequisitionVM> Result = new List<RequisitionVM>();
                var Requisition = _RequisitionRepository.FindBy(a => RequisitionIds.Contains(a.Id));
                foreach (var item in Requisition)
                    Result.Add(new RequisitionVM(item, true));

                return PartialView("pvRequisitionsItems", Result);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult Save(QuotationVM vm)
        {
            try
            {
                #region Files

                if (Request.Files.Count > 0)
                {
                    HttpFileCollectionBase files = Request.Files;

                    for (int i = 0; i < files.Count; i++)
                    {
                        //string path = AppDomain.CurrentDomain.BaseDirectory + "Uploads/";
                        //string filename = Path.GetFileName(Request.Files[i].FileName);

                        HttpPostedFileBase file = files[i];
                        string fname;
                        if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                        {
                            string[] testfiles = file.FileName.Split(new char[] { '\\' });
                            fname = testfiles[testfiles.Length - 1];
                        }
                        else
                        {
                            fname = file.FileName;
                        }

                        //fname = Path.Combine(Server.MapPath("~/Uploads/"), fname);
                        //file.SaveAs(fname);
                    }
                }

                #endregion

                return Json(1);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetPendingReq()
        {
            ICollection<RequisitionVM> Result = new List<RequisitionVM>();
            try
            {
                foreach (var item in _RequisitionRepository.FindBy(a => a.Sys_PurchaseStatusId_FK == 2 && a.Cat_CompanyId_FK == CurrentCompanyId && a.RequisitionItem.Any(b => b.Qtn_QuotationId_FK == null)))
                    Result.Add(new RequisitionVM(item));
            }
            catch { }

            return PartialView("dtPendingReq", Result);
        }

        [HttpPost]
        public ActionResult GetGroupForProvider(int Provider)
        {
            try
            {
                var CurrencyId = _ProviderRepository.GetSingle(a => a.Id == Provider).Cat_CurrencyId_FK;
                return Json( new { Group = CbmDirectGroupForProvider(Provider), CurrencyId } );
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetDirectRequsitionItems(int Provider, int Group, int Currency)
        {
            try
            {
                DirectQuotationVM Result = new DirectQuotationVM();
                List<DirectQuotationItemVM> ToAdd = new List<DirectQuotationItemVM>();

                var RI = _RequisitionItemRepository
                    .FindBy(a =>
                        a.Qtn_QuotationId_FK == null
                        && a.Requisition.Cat_CompanyId_FK == CurrentCompanyId
                        && a.Requisition.Sys_PurchaseStatusId_FK == 2
                        && a.Requisition.Cat_GroupId_FK == Group
                        && a.Article.ArticleProviderAgreement
                            .Any(b =>
                                b.Active
                                && b.Cat_ProviderId_FK == Provider
                                && b.StartDate == null
                                && b.EndDate == null
                                || (DateTime.Now >= b.StartDate && DateTime.Now < DbFunctions.AddDays(b.EndDate, 1))
                            )
                    ).ToList();

                var _Currency = _CurrencyRepository.GetSingle(a => a.Id == Currency);

                foreach (var item in RI.Where(a => a.Article.ArticleProviderAgreement.Any(b => b.Cat_ProviderId_FK == Provider)))
                    ToAdd.Add(new DirectQuotationItemVM(item, Provider, _Currency));

                Result.Item = ToAdd;

                return PartialView("dtDirectQuotation", Result);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        public ActionResult GetSemiDirectRequsitionItems(int Group, int Currency)
        {
            try
            {
                DirectQuotationVM Result = new DirectQuotationVM();
                List<DirectQuotationItemVM> ToAdd = new List<DirectQuotationItemVM>();

                var RI = _RequisitionItemRepository
                    .FindBy(a =>
                        a.Qtn_QuotationId_FK == null
                        && a.Requisition.Cat_CompanyId_FK == CurrentCompanyId
                        && a.Requisition.Sys_PurchaseStatusId_FK == 2
                        && a.Requisition.Cat_GroupId_FK == Group
                    ).ToList();

                var _Currency = _CurrencyRepository.GetSingle(a => a.Id == Currency);

                foreach (var item in RI)
                    ToAdd.Add(new DirectQuotationItemVM(item, _Currency));

                Result.Item = ToAdd;

                return PartialView("dtSemiDirectQuotation", Result);
            }
            catch { return Json(0); }
        }

        #endregion

        #region Private

        private IEnumerable<SelectListItem> CbmGroups
        {
            get
            {
                var Groups = _GroupRepository
                    .FindBy(a =>
                        a.Requisition.Any(b => b.Sys_PurchaseStatusId_FK == 2 && b.Cat_CompanyId_FK == CurrentCompanyId)
                        && a.Requisition.Any(b => b.RequisitionItem.Any(c => c.Qtn_QuotationId_FK == null))
                        && a.Cat_CompanyId_FK == CurrentCompanyId
                    );

                foreach (var item in Groups)
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Code, item.Name)
                        ,Value = item.Id.ToString()
                    };
                }
            }
        }

        private IEnumerable<SelectListItem> CbmRequisitions(int GroupId)
        {
            var Requisitions = _RequisitionRepository
                .FindBy(a =>
                    a.Sys_PurchaseStatusId_FK == 2
                    && a.Cat_GroupId_FK == GroupId
                    && a.Cat_CompanyId_FK == CurrentCompanyId
                    && a.RequisitionItem.Any(b => b.Qtn_QuotationId_FK == null)
                );

            foreach (var item in Requisitions)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} - {1} | {2}", item.Folio.ToString(), item.Department.Code, item.Department.Name)
                    ,Value = item.Id.ToString()
                };
            }
        }

        private IEnumerable<SelectListItem> CbmProviders(int GroupId)
        {
            var Providers = _ProviderRepository
                .FindBy(a =>
                    a.Cat_CompanyId_FK == CurrentCompanyId
                    && a.Active
                    && a.ProviderGroup.Any(b => b.Cat_GroupId_FK == GroupId)
                );

            foreach (var item in Providers)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,Value = item.Id.ToString()
                };
            }
        }

        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Created, Value = "10" };
                yield return new SelectListItem { Text = Resource.Awarded, Value = "12" };
            }
        }

        private IEnumerable<SelectListItem> CbmDirectProvider
        {
            get
            {
                var Providers = _ArticleProviderAgreementRepository
                    .FindBy(a =>
                        a.Active
                        && a.Article.RequisitionItem.Any(b => b.Qtn_QuotationId_FK == null && b.Requisition.Sys_PurchaseStatusId_FK == 2)
                        && a.Provider.Cat_CompanyId_FK == CurrentCompanyId
                        && a.StartDate == null
                        && a.EndDate == null
                        || (DateTime.Now >= a.StartDate && DateTime.Now < DbFunctions.AddDays(a.EndDate, 1))
                    )
                    .GroupBy(a => new { a.Cat_ProviderId_FK, a.Provider.Code, a.Provider.Name }).ToList();


                foreach (var item in Providers)
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Key.Code, item.Key.Name)
                        ,Value = item.Key.Cat_ProviderId_FK.ToString()
                    };
                }
            }
        }

        private IEnumerable<SelectListItem> CbmDirectGroupForProvider(int ProviderId)
        {
            var Groups = _GroupRepository
                    .FindBy(a =>
                        a.Requisition.Any(b => b.Sys_PurchaseStatusId_FK == 2 && b.Cat_CompanyId_FK == CurrentCompanyId)
                        && a.Requisition.Any(b => b.RequisitionItem.Any(c => c.Qtn_QuotationId_FK == null))
                        && a.Cat_CompanyId_FK == CurrentCompanyId
                        && a.ProviderGroup.Any(b => b.Cat_ProviderId_FK == ProviderId)
                        && a.SubGroup
                            .Any(b => b.Article
                                .Any(c => c.ArticleProviderAgreement
                                    .Any(d =>
                                        d.Active
                                        && d.Cat_ProviderId_FK == ProviderId
                                        && d.StartDate == null
                                        && d.EndDate == null
                                        || (DateTime.Now >= d.StartDate && DateTime.Now < DbFunctions.AddDays(d.EndDate, 1))
                                    )
                                )
                            )
                    );

            foreach (var item in Groups)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,Value = item.Id.ToString()
                };
            }
        }

        #endregion
    }
}