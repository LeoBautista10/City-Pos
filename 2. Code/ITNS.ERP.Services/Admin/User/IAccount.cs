using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Admin.User
{
   public interface IAccount
    {
         void CheckChangePasswordFromTimeToTime();
    }

    public class Account : IAccount
    {
        #region Properties
        public readonly IEntityBaseRepository<Company> _CompanyRepository;
        public readonly IEntityBaseRepository<Model.User> _UserRepository;
        protected readonly IUnitOfWork _unitOfWork;
        #endregion
        #region Constructor

        public Account(IEntityBaseRepository<Company> CompanyRepository, 
            IEntityBaseRepository<Model.User> UserRepository, 
            IUnitOfWork unitOfWork)
        {
            _CompanyRepository = CompanyRepository;
            _UserRepository = UserRepository;
            _unitOfWork = unitOfWork;
        }
        #endregion
        public void CheckChangePasswordFromTimeToTime()
        {

            var CIas_Data = _CompanyRepository.FindBy(a => a.Active && a.CompanySystemAlteration.ChangePasswordsFromTimeToTime)
                                              .ToList();


            var DateNow = DateTime.Now;
            foreach (var cia in CIas_Data)
            {
                
                if (cia.CompanySystemAlteration.LastPasswordUpdateDate == null)
                    goto _toUpdate;
                
                var NextUpdatedPassword = cia.CompanySystemAlteration.LastPasswordUpdateDate.Value.AddDays(cia.CompanySystemAlteration.NumberOfDaysToChangePassword??10);

                if (NextUpdatedPassword.Date<=DateNow.Date)
                    goto _toUpdate;
                else
                    continue;
                

                _toUpdate:
                    cia.CompanySystemAlteration.LastPasswordUpdateDate = DateTime.Now;
                    var users = _UserRepository.FindBy(a => a.UserName != "Admin" &&
                                                           a.UserCompanyStructure
                                                           .Any(b => b.CompanyStructure.Cat_CompanyId_FK == cia.Id)
                                                      ).ToList();

                    foreach(var user in users)
                        user.PasswordChangeRequired = true;

                    _CompanyRepository.Edit(cia);

                
            }

            _unitOfWork.Commit();
        }
    }
}
