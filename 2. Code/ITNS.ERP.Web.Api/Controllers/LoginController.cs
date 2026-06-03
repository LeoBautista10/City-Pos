using ITNS.ERP.Web.Api.Helpers;
using ITNS.ERP.Web.Api.Models;
using System;
using System.Configuration;
using System.Threading.Tasks;
using System.Web.Http;

using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

using ITNS.ERP.Web.Api.Identity;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;
using ITNS.ERP.Web.Api.ViewModels.Login;
using ITNS.ERP.Web.Api.ViewModels;
using ITNS.ERP.Services.Notification;
using System.Text;
using System.Security.Cryptography;
using Microsoft.AspNet.Identity.Owin;
using ITNS.ERP.Data.Infrastructure;

namespace ITNS.ERP.Web.Api.Controllers
{
    [AllowAnonymous]
    //[RoutePrefix("api/login")]
    public class LoginController : ApiController
    {
        public UserManager<ApplicationUser, int> UserManager { get; private set; }
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly INotificationServices _NotificationServices;
        private readonly IUnitOfWork _UnitOfWork;

        public LoginController(
              IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , INotificationServices NotificationServices
            , IUnitOfWork unitOfWork
            ) : this(new UserManager<ApplicationUser, int>(new UserStore<ApplicationUser, CustomRole, int,
                CustomUserLogin, CustomUserRole, CustomUserClaim>(new ApplicationDbContext())))
        {
           
            _UserRepository = UserRepository;
            _WarehouseRepository = WarehouseRepository;
            _ParameterRepository = ParameterRepository;
            _NotificationServices = NotificationServices;
            _UnitOfWork = unitOfWork;
        }


        public LoginController(UserManager<ApplicationUser, int> userManager)
        {
            UserManager = userManager;
        }


        // POST: api/Login
        /// <summary>
        /// Login
        /// </summary>
        /// <remarks>
        /// </remarks>
        /// <param name="userLogin"></param>
        /// <param name="Venta">Objeto a crear en la BD.</param>
        /// <response code="200">OK. se ha logueado de manera satisfactoria.</response>              
        /// <response code="400">BadRequest. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>


        [HttpPost]
        [AllowAnonymous]
        [Route("api/login")]
        public async Task<IHttpActionResult> LoginAsync(LoginRequest userLogin)
        {
            if (userLogin == null)
                return BadRequest("Usuario y Contraseña requeridos.");

            var userData = await UserManager.FindAsync(userLogin.Username, userLogin.Password);

            if (userData == null)
                return Unauthorized();

            if (userData.LockoutEnabled)
                return BadRequest("Usuario bloqueado!");

            var _User = _UserRepository.GetSingle(a => a.Id == userData.Id, a => a.CompanyStructure);
            
            var Company = _User.UserCompanyStructure.FirstOrDefault().CompanyStructure.Cat_CompanyId_FK;


            if (!Int32.TryParse(ConfigurationManager.AppSettings["JWT_EXPIRE_MINUTES"], out int Expire))
                Expire = 24;
            string Warehouse = "";
            var WarehouseData = _WarehouseRepository.GetSingle(a => a.Id == userData.WHS_WarehouseId_FK);
            if (WarehouseData != null)
                Warehouse = string.Format("{0} | {1}", WarehouseData.Code, WarehouseData.Name);

            return Ok(new
            {
                token = TokenGenerator.GenerarTokenJWT((new UsuarioInfo()
                {
                    CompanyId = Company,
                    Id = userData.Id,
                    Nombre = userData.Name,
                    UserName = userData.UserName,
                    Apellidos = userData.LastName,
                    Email = userData.Email,
                    WarehouseId=userData.WHS_WarehouseId_FK
                })),
                Expire= DateTime.UtcNow.AddHours(Expire),
                userData.UserName,
                Warehouse,
                _User.PasswordChangeRequired

            }) ;
        }

        [HttpPost]
        [AllowAnonymous]
        [Route("api/login/v1")]
        public async Task<IHttpActionResult> Login(LoginRequest userLogin)
        {
            if (userLogin == null)
                return BadRequest("Usuario y Contraseña requeridos.");

            if(string.IsNullOrEmpty(userLogin.CompanyRFC))
                return BadRequest("CompanyRFC es requerido.");

            var userData = await UserManager.FindAsync(userLogin.Username, userLogin.Password);

            if (userData == null)
                return Unauthorized();

            if (userData.LockoutEnabled)
                return BadRequest("Usuario bloqueado!");

            var _User = _UserRepository.GetSingle(a => a.Id == userData.Id, a => a.CompanyStructure);

            if (!_User.UserCompanyStructure.Any(a => a.CompanyStructure.Company.RFC == userLogin.CompanyRFC && a.CompanyStructure.Company.Active))
                return BadRequest("No hemos podido encontrar este usuario en la compania: " + userLogin.CompanyRFC);

            var Company = _User.UserCompanyStructure.Where(a => a.CompanyStructure.Company.RFC == userLogin.CompanyRFC && a.CompanyStructure.Company.Active).FirstOrDefault();



            if (!Int32.TryParse(ConfigurationManager.AppSettings["JWT_EXPIRE_MINUTES"], out int Expire))
                Expire = 24;

            string Warehouse = "";
            var WarehouseData = _WarehouseRepository.GetSingle(a => a.Id == userData.WHS_WarehouseId_FK);
            if (WarehouseData != null)
                Warehouse = string.Format("{0} | {1}", WarehouseData.Code, WarehouseData.Name);

            return Ok(new
            {
                token = TokenGenerator.GenerarTokenJWT((new UsuarioInfo()
                {
                    CompanyId = Company.CompanyStructure.Cat_CompanyId_FK,
                    Id = userData.Id,
                    Nombre = userData.Name,
                    UserName = userData.UserName,
                    Apellidos = userData.LastName,
                    Email = userData.Email,
                    WarehouseId = userData.WHS_WarehouseId_FK
                })),
                Expire = DateTime.UtcNow.AddHours(Expire),
                userData.UserName,
                Warehouse,
                _User.PasswordChangeRequired

            });
        }

        [HttpPost]
        [AllowAnonymous]
        [Route("api/login/changepassword")]
        public async Task<IHttpActionResult> ChangePassword(ChangePasswordViewModel changePassword)
        {

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Where(o => o.Value.Errors.Count != 0).SelectMany(o => o.Value.Errors, (a, b) => new { a.Key, Error = b }).Select(o => new ServiceError
                {
                    Target = o.Key,
                    Message = !string.IsNullOrWhiteSpace(o.Error.ErrorMessage) ? o.Error.ErrorMessage : o.Error.Exception?.Message
                }).ToArray();

                return Content(System.Net.HttpStatusCode.BadRequest, new ServiceError { Message = "Bad request", Errors = errors });
            }

            var userData = await UserManager.FindAsync(changePassword.UserName, changePassword.OldPassword);

            if (userData == null)
                return Unauthorized();

            if (userData.LockoutEnabled)
                return BadRequest("Usuario bloqueado!");

            var _User = _UserRepository.GetSingle(a => a.Id == userData.Id);

            var result = await UserManager.ChangePasswordAsync(userData.Id, changePassword.OldPassword, changePassword.NewPassword);
            
            if (!result.Succeeded)
            {
                return BadRequest();
            }

            _User.PasswordChangeRequired = false;
            _UserRepository.Edit(_User);
            _UnitOfWork.Commit();

            return Ok();
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("api/login/resetuserpasswordfrommail")]
        public async Task<IHttpActionResult> ResetUserPasswordFromMail(ResetUserPasswordViewModel resetUserPassword)
        {
            try
            {
                if (resetUserPassword == null)
                    return BadRequest();

                var _User = _UserRepository.GetSingle(a => a.UserName == resetUserPassword.UserName);
                if (_User == null)
                    return Unauthorized();
                
                if (_User.Email != resetUserPassword.Email)
                    return BadRequest();


                string NewPassword = GeneratePassword;
                var provider = new MachineKeyProtectionProvider();
                UserManager.UserTokenProvider = new DataProtectorTokenProvider<ApplicationUser, int>(provider.Create("ResetPasswordPurpose")) as IUserTokenProvider<ApplicationUser, int>;
                string code = UserManager.GeneratePasswordResetToken(_User.Id);
                var result = await UserManager.ResetPasswordAsync(_User.Id, code, NewPassword);

                if (!result.Succeeded)
                {
                    return BadRequest();
                }

                _User.PasswordChangeRequired = true;
                _UserRepository.Edit(_User);
                _UnitOfWork.Commit();
                _NotificationServices.ResetPasswordUser(_User.Id, NewPassword);

                return Ok();
            }
            catch { return BadRequest(); }
        }


        public string GeneratePassword
        {
            get
            {
                string Code = "";

                try
                {
                    var length = 14;
                    var Characters = _ParameterRepository.GetSingle(a => a.Category == "Admin" && a.Name == "CharactersForPassword").Value;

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


    }
}