using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Model;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.ViewModels.Admin;
using ITNS.ERP.Data.Extensions;
using System.IO;
using ITNS.ERP.Web.Helpers;
using System.Text.RegularExpressions;
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Identity;
using System.Text;
using System.Security.Cryptography;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Threading.Tasks;
using ITNS.ERP.Helpers;
using Microsoft.AspNet.Identity.Owin;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    [Authorize(Roles = "Admin, CRE_Admin")]

    public class AppController : BaseController
    {
        private readonly INotificationServices _NotificationServices;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<UserRole> _UserRoleRepository;
        private readonly IEntityBaseRepository<UserCompanyStructure> _UserCompanyStructureRepository;
        private readonly IEntityBaseRepository<CreBuroInternoCelular> _CreBuroInternoRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreComprobantes> _ComprobanteRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<CreReferencias> _ReferenciasRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IComboBox _ComboBoxExtensions;
        protected readonly IUnitOfWork _UnitOfWork;
        private readonly Sqids.SqidsEncoder _sqids;



        public AppController(
            IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<UserRole> UserRoleRepository
            , IEntityBaseRepository<UserCompanyStructure> UserCompanyStructureRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreBuroInternoCelular> CreBuroInternoRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<CreComprobantes> ComprobanteRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreReferencias> ReferenciasRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IUnitOfWork unitOfWork
            , IComboBox ComboBoxExtensions
            , INotificationServices NotificationServices
            , Sqids.SqidsEncoder sqids
        ) : base(unitOfWork)
        {
            _ParameterRepository = ParameterRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreClienteRepository = CreClienteRepository;
            _CustomerRepository = CustomerRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CompanyRepository = CompanyRepository;
            _ReferenciasRepository = ReferenciasRepository;
            _ComprobanteRepository = ComprobanteRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreBuroInternoRepository = CreBuroInternoRepository;
            _UserRepository = UserRepository;
            _UserRoleRepository = UserRoleRepository;
            _UserCompanyStructureRepository = UserCompanyStructureRepository;
            _NotificationServices = NotificationServices;
            _UnitOfWork = unitOfWork;
            _sqids = sqids;
        }

        public ActionResult Index()
        {
            List<CreClienteVM> vm = new List<CreClienteVM>();
            foreach(var cliente in _CreClienteRepository.GetAll())
            {
                var clienteVM = new CreClienteVM(cliente);
                clienteVM.ClienteSqid = _sqids.Encode(cliente.Id);
                var _user = _UserRepository.GetSingle(a => a.UserName == cliente.Email && a.CURP == cliente.CURP);
                if (_user != null)
                {
                    int[] ids = { clienteVM.Id, _user.Id };
                    clienteVM.AppAccountId = _user.Id;
                    clienteVM.UserSqid = _sqids.Encode(ids);
                    clienteVM.AppAccountCreatedAt = _user.Modified_Date != null ? _user.Modified_Date : _user.Created_Date;
                }
                vm.Add(clienteVM);
            }
            return View(vm);
        }

        public ActionResult CreateAccess(string Id)
        {
            if (string.IsNullOrEmpty(Id))
            {
                return RedirectToAction("Index");
            }

            int ClienteId = _sqids.Decode(Id)[0];
            var cliente = _CreClienteRepository.GetSingle(a => a.Id == ClienteId);
            if (cliente == null)
            {
                return RedirectToAction("Index");
            }
            CreClienteVM vm = new CreClienteVM(cliente);
            ViewBag.ClienteApp = _CreateCreditUserAcccount(vm);
            return View(vm);
        }

        public async Task<ActionResult> ResetUserPassword(string Id)
        {
            CreClienteVM vm = null;
            ViewBag.ClienteApp = false;
            try
            {

                int ClienteId = _sqids.Decode(Id)[0];
                int UserId = _sqids.Decode(Id)[1];

                var UserManager = new UserManager<ApplicationUser, int>(new UserStore<ApplicationUser, CustomRole, int,
                    CustomUserLogin, CustomUserRole, CustomUserClaim>(new ApplicationDbContext()));

                var User = UserManager.FindById(UserId);
                if (User != null)
                {
                    string NewPassword = GeneratePassword;
                    var provider = new MachineKeyProtectionProvider();
                    UserManager.UserTokenProvider = new DataProtectorTokenProvider<ApplicationUser, int>(provider.Create("ResetPasswordPurpose")) as IUserTokenProvider<ApplicationUser, int>;
                    string code = UserManager.GeneratePasswordResetToken(User.Id);
                    var result = await UserManager.ResetPasswordAsync(User.Id, code, NewPassword);
                    if (result.Succeeded)
                    {
                        if (SendNotification(string.Format("{0} {1}", User.Name, User.LastName), User.Email, NewPassword, "NuevoPassword"))
                        {
                            var cliente = _CreClienteRepository.GetSingle(a => a.Id == ClienteId);
                            if (cliente != null)
                            {
                                var _user = _UserRepository.GetSingle(a => a.UserName == cliente.Email && a.CURP == cliente.CURP);
                                _user.Modified_Date = DateTime.Now;
                                _user.Modified_User = CurrentUserId;
                                _UserRepository.Edit(_user);

                                UserCompanyStructure CU = _UserCompanyStructureRepository.GetSingle(a => a.Admin_UserId_FK == User.Id);
                                if (CU == null)
                                {
                                    CU = new UserCompanyStructure
                                    {
                                        Admin_UserId_FK = User.Id
                                        ,
                                        Cat_CompanyStructureId_FK = CurrentCompanyId
                                        ,
                                        Created_User = 1
                                        ,
                                        Created_Date = DateTime.Now
                                    };
                                    _UserCompanyStructureRepository.Add(CU);
                                }

                                _UnitOfWork.Commit();
                                vm = new CreClienteVM(cliente);
                                ViewBag.ClienteApp = true;
                            }
                        }
                        else
                        {
                            ViewBag.ClienteApp = false;
                        }
                    }
                }
            }
            catch (Exception ex) { ViewBag.ClienteApp = false; CreditPOSHelper.LogError("_CreateCreditUserAcccount: " + ex.Message, CurrentUserId, CurrentCompanyId);}

            return View("CreateAccess", vm);

        }

        private bool _CreateCreditUserAcccount(CreClienteVM ClienteVM)
        {

            bool _NotificactionSent = true;
            bool _CreateCreditUserAcccount = true;

            try
            {

                var _user = _UserRepository.GetSingle(a => a.UserName == ClienteVM.Email && a.CURP == ClienteVM.CURP);

                if (_user == null)
                {
                    var UserManager = new UserManager<ApplicationUser, int>(new UserStore<ApplicationUser, CustomRole, int,
                        CustomUserLogin, CustomUserRole, CustomUserClaim>(new ApplicationDbContext()));

                    var _roleId = CreditParams.ParamValueInteger("App", "RolCliente");

                    var user = new ApplicationUser()
                    { 
                        UserName = ClienteVM.Email
                        ,
                        Email = ClienteVM.Email
                        ,
                        Name = ClienteVM.Nombre
                        ,
                        LastName = ClienteVM.ApPaterno
                        ,
                        PhoneNumber = ClienteVM.Telefono
                        ,
                        CellPhone = ClienteVM.Telefono
                        ,
                        CURP = ClienteVM.CURP
                        ,
                        Admin_User_TypeId_FK = 2
                        ,
                        Created_User = CurrentUserId
                        ,
                        Created_Date = DateTime.Now
                        ,
                        LockoutEnabled = false
                    };

                    string Password = GeneratePassword;
                    var result = UserManager.Create(user, Password);
                    if (result.Succeeded)
                    {

                        UserRole ur = new UserRole
                        {
                            Admin_RoleId_FK = _roleId
                            ,
                            Admin_UserId_FK = user.Id
                        };
                        _UserRoleRepository.Add(ur);


                        UserCompanyStructure CU = new UserCompanyStructure
                        {
                            Admin_UserId_FK = user.Id
                            ,
                            Cat_CompanyStructureId_FK = CurrentCompanyId
                            ,
                            Created_User = 1
                            ,
                            Created_Date = DateTime.Now
                        };
                        _UserCompanyStructureRepository.Add(CU);

                        _UnitOfWork.Commit();
                        _NotificactionSent = SendNotification(ClienteVM.NombreCompleto, ClienteVM.Email, Password, "NuevoUsuarioApp");
                    }
                    else
                    {
                        _CreateCreditUserAcccount = false;
                    }
                }
            }

            catch (Exception ex) { CreditPOSHelper.LogError("_CreateCreditUserAcccount: " + ex.Message, CurrentUserId, CurrentCompanyId); _CreateCreditUserAcccount = false; }

            return _CreateCreditUserAcccount && _NotificactionSent;
        }

        private string GeneratePassword
        {
            get
            {
                string Code = "";

                try
                {
                    var length = 14;
                    var Characters = _ParameterRepository.GetParameter("Admin", "CharactersForPassword");

                    StringBuilder res = new StringBuilder();
                    using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
                    {
                        byte[] uintBuffer = new byte[sizeof(uint)];

                        while (length-- > 0)
                        {
                            rng.GetBytes(uintBuffer);
                            uint num = BitConverter.ToUInt32(uintBuffer, 0);
                            res.Append(Characters[(int)(num % (uint)Characters.Length)]);
                        }

                        Code = res.ToString();
                    }
                }
                catch { }

                return Code;
            }
        }

        private bool SendNotification(string NombreCompleto, string Correo, string Password, string Template)
        {
            var template = CreditParams.ParamValueString("Cliente", Template);

            template = template.Replace("[NombreCompleto]", NombreCompleto);
            template = template.Replace("[Email]", Correo);
            template = template.Replace("[Password]", Password);

            return _NotificationServices.NewCreditUser(Correo, "Crédito Total - Datos de acceso para aplicación móvil", template);

        }

    }
}