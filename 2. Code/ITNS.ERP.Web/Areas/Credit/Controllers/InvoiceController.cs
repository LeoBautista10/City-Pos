using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.ViewModels.Credit;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class InvoiceController : BaseController
    {

        private readonly IEntityBaseRepository<Model.Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<CreParametros> _ParametrosRepository;
        private readonly ICreditInvoiceService _CreditInvoiceService;

        public InvoiceController(IUnitOfWork unitOfWork
            , IEntityBaseRepository<Model.Company> CompanyRepository
            , IEntityBaseRepository<Model.Bank> BankRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<CreParametros> ParametrosRepository
            , ICreditInvoiceService CreditInvoiceService

            ) : base(unitOfWork)
        {
            _CompanyRepository = CompanyRepository;
            _BankRepository = BankRepository;
            _ArticleRepository = ArticleRepository;
            _CustomerRepository = CustomerRepository;
            _WarehouseRepository = WarehouseRepository;
            _ParametrosRepository = ParametrosRepository;
            _CreditInvoiceService = CreditInvoiceService;
        }

        public ActionResult Index() {
            return View();
        }

        public ActionResult Config(string Process = "")
        {
            ViewBag.Process = Process;
            ViewBag.Banks = GetBank(CurrentCompanyId, true);
            ViewBag.Articles = GetArticle(CurrentCompanyId, true);
            ViewBag.Companies = GetCompanies(true);
            ViewBag.Customers = GetCustomer(CurrentCompanyId, true);
            ViewBag.Warehouses = GetWarehouse(CurrentCompanyId, true);

            if (!string.IsNullOrEmpty(Process))
            {
                var data = _CreditInvoiceService.GetParamsFor($"Facturacion{Process}");
                return View("Config", data);
            }
            return View("Config");

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateConfig(CreditInvoiceParams vm)
        {
            var parametros = _ParametrosRepository.All.Where(a => a.Categoria == vm.ConfigName);
            parametros.FirstOrDefault(a => a.Nombre == "CuentaParaFacturar").Valor = vm.BankAccountNumber.ToString();
            parametros.FirstOrDefault(a => a.Nombre == "IdClienteFacturacion").Valor = vm.CustomerId_FK.ToString();
            parametros.FirstOrDefault(a => a.Nombre == "IdArticuloGenerico").Valor = vm.ArticleId_FK.ToString();
            parametros.FirstOrDefault(a => a.Nombre == "IdSucursal").Valor = vm.WarehouseId_FK.ToString();
            parametros.FirstOrDefault(a => a.Nombre == "IdBanco").Valor = vm.BankId_FK.ToString();
            parametros.FirstOrDefault(a => a.Nombre == "IdEmpresa").Valor = vm.Cat_CompanyId_FK.ToString();

            _unitOfWork.Commit();

            return RedirectToAction("Config");
        }

        public ActionResult Bank()
        {
            List<CreCanalPagoBancoVM> vm = GetPayChannels();
            List<CreCanalPagoBancoVM> BancosAsignados = PayChannelBank(CurrentCompanyId);

            foreach(var item in vm)
            {
                var BancoAsignado = BancosAsignados.Where(a => a.EnumId_FK == item.EnumId_FK).FirstOrDefault();
                if (BancoAsignado != null)
                {
                    item.BankId_FK = BancoAsignado.BankId_FK;
                    item.BankName = BancoAsignado.BankName;
                }
            }


            return View(vm.OrderBy(a=>a.EnumDisplayName).ToList());
        }

        public ActionResult AssignBank(int Id)
        {
            var PayChannels = GetPayChannels();
            var Banks = GetBank(CurrentCompanyId, true).ToList();
            var BancosAsignados = PayChannelBank(CurrentCompanyId);

            var vm = PayChannels.Where(a => a.EnumId_FK == Id).FirstOrDefault();
            var BancoAsignado = BancosAsignados.Where(a=>a.EnumId_FK == Id).FirstOrDefault();

            if (BancoAsignado != null)
            {
                var Bank = Banks.Where(a => a.Value == BancoAsignado.BankId_FK.ToString()).FirstOrDefault();
                if (Bank != null) {
                    vm.BankId_FK = Convert.ToInt32(Bank.Value);
                    Banks.Where(a => a.Value == BancoAsignado.BankId_FK.ToString()).FirstOrDefault().Selected = true;
                }
            }

            ViewBag.Banks = Banks;

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AssignBank(CreCanalPagoBancoVM vm)
        {
            if (ModelState.IsValid)
            {
                if (vm.BankId_FK == null)
                {
                    _CreditInvoiceService.EliminarCanalPagoBanco(vm.EnumId_FK);
                    return RedirectToAction("Bank");
                }
                else
                {
                    var ServiceResponse = _CreditInvoiceService.ActualizarCanalPagoBanco(vm.EnumId_FK, vm.BankId_FK, CurrentUserId);
                    if (ServiceResponse.Success)
                    {
                        return RedirectToAction("Bank");
                    }
                }
            }
            return View(vm);
        }

        public ActionResult GetInvoices(string CreditoId = "", int? CompanyId=null)
        {
            if (string.IsNullOrEmpty(CreditoId))
                return Json(0);

            if (CreditoId == null)
                return Json(0);

            CreCompanyInvoice Company = (CreCompanyInvoice)Enum.Parse(typeof(CreCompanyInvoice), CompanyId.ToString());
            return Json(_CreditInvoiceService.GetInvoiceAndPayments(Company, CreditoId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetAllInvoices(DateTime DateStart, DateTime DateEnd)
        {

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(_CreditInvoiceService.GetInvoices(DateStart, DateEnd, CreCompanyInvoice.CreditoTotal));

        }

        public ActionResult GetPaymentComplement(string UUID)
        {
            var PaymentComplement = _CreditInvoiceService.GetPaymentComplement(UUID);
            if (PaymentComplement != null && PaymentComplement.Count() >=1)
            {
                var Total = PaymentComplement.Sum(x => x.Total).ToString("C");
                ViewBag.TitleOverrun = Resource.PaymentComplements + " / Crédito " + PaymentComplement.FirstOrDefault().CreditoId + " / " + Resource.TotalAmount + ": " + Total;
            }
            return View(PaymentComplement);
        }


        public ActionResult History()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult History(string fi="", string ff="", string Process="CT")
        {
            DateTime dt = DateTime.Now;
            DateTime FechaInicial = dt;
            DateTime FechaFinal = dt;
            if (!string.IsNullOrEmpty("fi"))
            {
                FechaInicial = Convert.ToDateTime(fi);
            }
            if (!string.IsNullOrEmpty("ff"))
            {
                FechaFinal = Convert.ToDateTime(ff);
            }

            ViewBag.FechaInicial = FechaInicial;
            ViewBag.FechaFinal = FechaFinal;

            CreCompanyInvoice creCompany = CreCompanyInvoice.CreditoTotal;
            switch (Process.ToUpper().Trim())
            {
                case "CT":
                    creCompany = CreCompanyInvoice.CreditoTotal;
                    break;
                case "LESPAGO":
                    creCompany = CreCompanyInvoice.LesPago;
                    break;
                default:
                    creCompany = CreCompanyInvoice.CreditoTotal;
                    break;
            }

            return View(_CreditInvoiceService.GetInvoices(FechaInicial, FechaFinal, creCompany));

        }

        public ActionResult ForCT(string Id = "")
        {
            if (string.IsNullOrEmpty(Id))
                Id = "0";

            return View("History", _CreditInvoiceService.GetInvoiceAndPayments(CreCompanyInvoice.CreditoTotal, Id));

        }

        public ActionResult ForLesPago(string Id = "")
        {
            if (string.IsNullOrEmpty(Id))
                Id = "0";

            ViewBag.Layout = "_Citycell";

            return View("History", _CreditInvoiceService.GetInvoiceAndPayments(CreCompanyInvoice.LesPago, Id));

        }

        private IEnumerable<SelectListItem> ProcesosFacturacion(int CurrentSelection = 0)
        {
            foreach (var item in _ParametrosRepository.All.Where(a => a.Categoria.StartsWith("Facturacion")))
            {
                yield return new SelectListItem
                {
                    Text = item.Descripcion
                    ,
                    Value = item.Id.ToString(),
                    Selected = item.Id == CurrentSelection,
                };
            }

        }

        private IEnumerable<SelectListItem> GetBank(int? CompanyId, bool? Active)
        {
            var BanksData = _BankRepository.All.AsNoTracking().Where(a =>
                (CompanyId == null || a. Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
                && a.Is_PettyCash == false
            ).OrderBy(o => o.Orderby).ToList();

            foreach (var item in BanksData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Name, item.Currency.Code)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        private IEnumerable<SelectListItem> GetArticle(int? CompanyId, bool? Active)
        {
            var Article = _ArticleRepository.All.AsNoTracking().Where(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                )
                .Include(a => a.UnitOfMeasure)
                .AsNoTracking()
                .ToList();




            if (_CompanyRepository.GetSingle(s => s.Id == CompanyId).CompanySystemAlteration.Branch)
            {
                foreach (var item in Article)
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Code, item.GetFullName_POS)
                        ,
                        Value = item.Id.ToString()
                    };
                }
            }
            else
            {
                foreach (var item in Article)
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code)
                        ,
                        Value = item.Id.ToString()
                    };
                }
            }



        }

        private IEnumerable<SelectListItem> GetCustomer(int? CompanyId, bool? Active)
        {
            var Customer = _CustomerRepository.All.AsNoTracking().Where(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId) &&
                    (Active == null || a.Active == Active) &&
                    a.InternalCustomerCompany == null &&
                    a.TypeCustomer == Model.System.enums.Catalogs.TypeCustomer.Customer
                ).AsNoTracking().ToList();

            foreach (var item in Customer)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetWarehouse(int? CompanyId, bool? Active)
        {

            var Warehouse = _WarehouseRepository.FindBy(a =>
                                                            (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                                                            && (Active == null || a.Active == Active))
                                                .AsNoTracking()
                                                .ToList();

            foreach (var item in Warehouse.OrderBy(o => o.Code))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString(),
                };
            }
        }

        public IEnumerable<SelectListItem> GetCompanies(bool? Active)
        {

            var Warehouse = _CompanyRepository.FindBy(a =>
                                                            (Active == null || a.Active == Active))
                                                .AsNoTracking()
                                                .ToList();

            foreach (var item in Warehouse.OrderBy(o => o.Code))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString(),
                };
            }
        }

        private List<CreCanalPagoBancoVM> PayChannelBank(int CurrentCompanyId)
        {
            var Banks = GetBank(CurrentCompanyId, true).ToList();

            List<CreCanalPagoBancoVM> result = new List<CreCanalPagoBancoVM>();
            var ServiceResponse = _CreditInvoiceService.CanalPagoBanco(CurrentCompanyId);
            if (ServiceResponse.Success)
            {
                foreach (var item in ServiceResponse.Value)
                {
                    var BankId_FK = 0;
                    var BankName = string.Empty;

                    var BancoAsignado = Banks.Where(a => a.Value == item.BankId_FK.ToString()).FirstOrDefault();
                    if (BancoAsignado != null)
                    {
                        BankId_FK = Convert.ToInt32(BancoAsignado.Value);
                        BankName = BancoAsignado.Text;
                    }

                    result.Add(new CreCanalPagoBancoVM
                    {
                        Id = item.Id,
                        EnumId_FK = (int)item.CanalPagoEnum,
                        EnumDisplayName = item.CanalPagoEnum.ToString(),
                        BankId_FK = BankId_FK,
                        BankName = BankName
                    });
                }
            }
            return result;
        }

        private List<CreCanalPagoBancoVM> GetPayChannels()
        {
            List<CreCanalPagoBancoVM> result = new List<CreCanalPagoBancoVM>();
            var EnumValues = from CanalPago e in Enum.GetValues(typeof(CanalPago))
                             select new
                             {
                                 Id = (int)e,
                                 Name = e.ToString()
                             };


            foreach (var e in EnumValues.ToList())
            {
                result.Add(new CreCanalPagoBancoVM
                {
                    Id = e.Id,
                    EnumId_FK = e.Id,
                    EnumDisplayName = e.Name
                });
            }

            return result;

        }

    }




}