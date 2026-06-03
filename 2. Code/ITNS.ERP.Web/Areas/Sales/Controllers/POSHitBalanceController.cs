using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Sales.POS;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Sales.POS.HitBalance;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class POSHitBalanceController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.SA_POSHitBalance> _SA_POSHitBalanceRepository;
        private readonly IEntityBaseRepository<Model.SA_POSHitBalanceItems> _SA_POSHitBalanceItemsRepository;
        private readonly IEntityBaseRepository<Model.SA_POS> _SA_POSRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor
        public POSHitBalanceController(IEntityBaseRepository<Model.SA_POSHitBalance> SA_POSHitBalanceRepository,
                                          IEntityBaseRepository<Model.SA_POSHitBalanceItems> SA_POSHitBalanceItemsRepository,
                                          IEntityBaseRepository<Model.SA_POS> SA_POSRepository,
                                          IComboBox IComboBox,
                                          IUnitOfWork unitOfWork
                                          ) : base(unitOfWork)
        {
            _SA_POSHitBalanceRepository = SA_POSHitBalanceRepository;
            _SA_POSHitBalanceItemsRepository = SA_POSHitBalanceItemsRepository;
            _SA_POSRepository = SA_POSRepository;

            _IComboBox = IComboBox;
        }


        #endregion
        // GET: Sales/POSHitBalance
        public ActionResult Index()
        {
            DateTime DateStart = DateTime.Now.AddDays(-5);
            DateTime DateEnd = DateTime.Now;

            List<HitBalanceVM> LstHitBalanceVM = new List<HitBalanceVM>();
            _SA_POSHitBalanceRepository.GetHitBalances(CurrentCompanyId, DateStart, DateEnd)
                                         .ToList()
                                         .ForEach(balance => LstHitBalanceVM.Add(new HitBalanceBuilder(balance).Build()));

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            return View(LstHitBalanceVM);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd)
        {

            List<HitBalanceVM> LstHitBalanceVM = new List<HitBalanceVM>();
            _SA_POSHitBalanceRepository.GetHitBalances(CurrentCompanyId, DateStart, DateEnd)
                                         .ToList()
                                         .ForEach(balance => LstHitBalanceVM.Add(new HitBalanceBuilder(balance).Build()));

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            return View(LstHitBalanceVM);
        }

        public ActionResult Create()
        {
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} (Hit)", Resource.NewOperationsFile);
            HitBalanceVM vm = new HitBalanceVM
            {
                Action = "Create",
                TrasanccionDate = DateTime.Now.AddDays(-1),
            };
            GetViewbags();
            return View(vm);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(HitBalanceVM vm)
        {
          

            if (!ModelState.IsValid)
                goto _return;

            string FileExtension = "";

            if (vm.FileUpload == null)
                ModelState.AddModelError("", Resource.YouMustSelectAFile);
            else
            {
                FileExtension = Path.GetExtension(vm.FileUpload.FileName);

                if (FileExtension != ".txt" && FileExtension != ".txt")
                    ModelState.AddModelError("", "Not txt");
            }
            if (_SA_POSHitBalanceRepository.FindBy(a => a.TrasanccionDate == vm.TrasanccionDate).Any())
                ModelState.AddModelError("TrasanccionDate", Resource.TheFileIsAlreadyUploaded);

            if (!ModelState.IsValid)
                goto _return;

            try
            {
                using (var reader = new StreamReader(vm.FileUpload.InputStream))
                {
                    string line;
                    int lineNumber = 0;

                    while ((line = reader.ReadLine()) != null)
                    {
                        lineNumber++;

                        var parts = line.Split(',');

                        //  validar fecha del archivo
                        if (line.StartsWith("HDR"))
                        {
                            if (parts.Length > 1)
                            {
                                string datePart = parts[1]; 
                                if (DateTime.TryParseExact(datePart, "ddMMyyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                                {
                                    // Comparar con la fecha del ViewModel
                                    if (vm.TrasanccionDate != parsedDate.Date)
                                    {
                                        ModelState.AddModelError("", $"La fecha del archivo ({parsedDate:dd/MM/yyyy}) no coincide con la fecha de Alta ({vm.TrasanccionDate:dd/MM/yyyy}).");
                                        goto _return; 
                                    }
                                }
                                else
                                {
                                    ModelState.AddModelError("", $"La fecha del encabezado (línea {lineNumber}) no tiene el formato correcto (debe ser ddMMyyyy).");
                                    goto _return;
                                }
                            }
                            else
                            {
                                ModelState.AddModelError("", $"La línea {lineNumber} del encabezado no tiene el formato esperado.");
                                goto _return;
                            }

                            continue; 
                        }

                        /// se procesa normal
                        if (parts.Length < 5)
                        {
                            ModelState.AddModelError("", $"La línea {lineNumber} no tiene el formato correcto.");
                            continue;
                        }

                        string _transactionTime = parts[2];
                        DateTime transactionDate;
                        if (!DateTime.TryParseExact(_transactionTime, "ddMMyyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out transactionDate))
                        {
                            ModelState.AddModelError("", $"La fecha '{_transactionTime}' en la línea {lineNumber} no tiene el formato correcto (debe ser ddMMyyyy).");
                            continue;
                        }

                        vm.Items.Add(new HitBalanceItemsVM()
                        {
                            Code = parts[0],
                            Folio_Authorization = parts[1],
                            TransactionTime = transactionDate,
                            Amount = Convert.ToDecimal(parts[3]),
                            Sku = parts[4]
                        });
                    }

                    int? NewbalanceId = null;
                    using (TransactionScope Scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {


                        Model.SA_POSHitBalance Newbalance = new Model.SA_POSHitBalance
                        {
                                 Cat_CompanyId_FK = CurrentCompanyId,
                                 Folio = _SA_POSHitBalanceRepository.NextFolio(CurrentCompanyId),
                                 TrasanccionDate = vm.TrasanccionDate.Value,
                                 Status = Model.System.enums.Sales.POS.BalanceStatus.Creado,
                                 Created_Date = DateTime.Now,
                                 Created_User = CurrentUserId,
                        };
                        _SA_POSHitBalanceRepository.Add(Newbalance);
                        _unitOfWork.Commit();
                        NewbalanceId = Newbalance.Id;

                        ICollection<Model.SA_POSHitBalanceItems> BalanceItems = new List<Model.SA_POSHitBalanceItems>();
                        foreach (var item in vm.Items)
                        {
                            BalanceItems.Add(new Model.SA_POSHitBalanceItems()
                            {
                                SA_POSHitBalanceId_FK= Newbalance.Id,
                                TransactionTime = item.TransactionTime,
                                Code=item.Code,
                                Folio_Authorization=item.Folio_Authorization,
                                Amount=item.Amount,
                                Sku=item.Sku,
                                Status= Model.System.enums.Sales.POS.BalanceItemStatus.Created,
                                Created_User=CurrentUserId,
                                Created_Date= DateTime.Now
                            });
                        }

                        decimal PurchaseAmount = BalanceItems.Sum(a => a.Amount);
                        int QuantityItems = BalanceItems.Count();

                        _SA_POSHitBalanceItemsRepository.AddRange(BalanceItems);
                        _unitOfWork.Commit();

                        var BalanceH = _SA_POSHitBalanceRepository.GetSingle(a => a.Id == NewbalanceId);
                        BalanceH.PurchaseAmount = PurchaseAmount;
                        BalanceH.QuantityItems = QuantityItems;


                        _SA_POSHitBalanceRepository.Edit(BalanceH);
                        _unitOfWork.Commit();


                        Scope.Complete();

                    }
                    SyncReconcilie(NewbalanceId.Value);
                    return RedirectToAction("Index", new { Id = NewbalanceId });
                }
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            _return:
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} (Hit)", Resource.NewOperationsFile);
            vm.FileUploadName = "";
            GetViewbags();
            return View(vm);
        }


        public ActionResult Detail(int Id)
        {
            var Data = _SA_POSHitBalanceRepository.GetSingle(a => a.Id == Id &&
                                                                                  a.Cat_CompanyId_FK == CurrentCompanyId
                                                                                  );

            if (Data == null)
                return RedirectToAction("Index");

            var vm = new HitBalanceVM(Data)
            {
                Action = "Detail"
            };
            ViewBag.Action = "Detail";
            ViewBag.Title = string.Format("{0}", Resource.Detail);
            
            GetViewbags();
            return View("Create", vm);
        }

       

        #region Ajax

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Search(int PayjoyBalanceId)
        {
            HitBalanceVM NewVM = new HitBalanceVM();
            try
            {

                //if (Filters.Status == null)
                //    Filters.Status = new List<PayJoyBalanceItemStatus>();

                //if (Filters.TransactionType == null)
                //    Filters.TransactionType = new List<string>();

                //vm.Action!= "ConciliationBitByBit" ||
                var PayjoyBalamces = _SA_POSHitBalanceItemsRepository.FindBy(a => a.SA_POSHitBalanceId_FK == PayjoyBalanceId &&
                                                                                  a.SA_POSHitBalance.Cat_CompanyId_FK == CurrentCompanyId 
                                                                                  ).ToList();
                if (PayjoyBalamces == null || PayjoyBalamces.Count == 0)
                    goto _return;

                var POS = PayjoyBalamces.FirstOrDefault().SA_POSHitBalance;
                POS.SA_POSHitBalanceItems = null;


                NewVM.Items = new List<HitBalanceItemsVM>();

                var LstBalances = new List<HitBalanceItemsVM>();

                foreach (var item in PayjoyBalamces)
                {
                    LstBalances.Add(new HitBalanceItemsVM(item));

                }

                NewVM.Items = LstBalances.OrderBy(a => a.Sku).ToList();

            }
            catch (Exception e)
            {


            }
        _return:
            if (NewVM.Items.Count > 0)
                return PartialView("pvBalanceTbody", NewVM);
            else
                return Json(3);
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Reconcile(int Id)
        //{

        //    SyncReconcilie(Id);
        //    return Json(1);
        //}
        #endregion

        #region private

        private void GetViewbags()
        {
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.WarehousesCredencial = _IComboBox.GetWarehousCredencials(CurrentCompanyId);
            ViewBag.BranchOffice = _IComboBox.GetWarehouseBytypeBranch(CurrentCompanyId, true, false, null, new List<string> { "2", "5", "6" });

        }

        private void SyncReconcilie(int? BalanId)
        {

            if (BalanId == null)
                return;

            DateTime MaxDateFindInHsitoticLots = DateTime.Now.AddMonths(-6);


            var DataItem = _SA_POSHitBalanceItemsRepository.FindBy(a => a.SA_POSHitBalanceId_FK == BalanId &&
                                                                                    a.Status == Model.System.enums.Sales.POS.BalanceItemStatus.Created
                                                                              ).ToList();

            if (DataItem == null)
                return;

            foreach (var item in DataItem)
            {
                var DataFromPOS = _SA_POSRepository.GetSingle(a => a.Created_Date > DbFunctions.AddDays(item.TransactionTime, -1) && a.Created_Date < DbFunctions.AddDays(DateTime.Now, 1) &&
                                                        a.Status != Model.System.enums.Retail.POSStatus.Cancelado &&
                                                        a.Status != Model.System.enums.Retail.POSStatus.CanceladoParcial &&
                                                        a.SA_POSItems.Any(c => c.AuthorizationCode == item.Folio_Authorization)
                                                   );

                //SI EL CODIGO DE AUTORIZACION NO SE ENCONTRO
                if (DataFromPOS == null)
                {
                    item.Status = Model.System.enums.Sales.POS.BalanceItemStatus.NoFound;
                    item.Modified_Date = DateTime.Now;
                    item.Modified_User = CurrentUserId;
                }
                else
                {
                    var SaPosItem = DataFromPOS.SA_POSItems.Where(a => a.Cancelled == false && a.ItIsAGift == false).FirstOrDefault();

                    
                    item.Modified_Date = DateTime.Now;
                    item.Modified_User = CurrentUserId;
                    item.SA_POSId_FK = DataFromPOS.Id;
                    item.SA_POSItemId_FK = SaPosItem.Id;
                    if (SaPosItem.Total==item.Amount)
                    {
                        item.Status = Model.System.enums.Sales.POS.BalanceItemStatus.Reconciled;
                    }
                    else
                    {
                        item.Status = Model.System.enums.Sales.POS.BalanceItemStatus.PriceDifference;
                    }
                }
                _SA_POSHitBalanceItemsRepository.Edit(item);
            }

            var Data = _SA_POSHitBalanceRepository.GetSingle(a => a.Id == BalanId && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (Data.SA_POSHitBalanceItems.All(a => a.Status == Model.System.enums.Sales.POS.BalanceItemStatus.Reconciled))
                Data.Status = Model.System.enums.Sales.POS.BalanceStatus.Conciliado;
            else
                Data.Status = Model.System.enums.Sales.POS.BalanceStatus.Conciliando;

            _SA_POSHitBalanceRepository.Edit(Data);
            _unitOfWork.Commit();
        }


        #endregion

    }
}