using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Catalogs;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions
{
    public static class CustomerExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Customer> CustomerRepository, string Code, int? CustomerID, int CompanyId)
        {
            bool _codeExists = false;

            _codeExists = CustomerRepository.GetAll()
                .Any(a => a.Code == Code && a.Cat_CompanyId_FK==CompanyId &&(CustomerID == null || a.Id != CustomerID));

            return _codeExists;
        }

        public static bool RFCExists(this IEntityBaseRepository<Customer> CustomerRepository, string RFC, int? CustomerID,int CompanyId)
        {

            if (RFC.Trim().Equals("XEXX010101000 ") || RFC.Trim().Equals("XAXX010101000"))
                return false;

            bool _codeExists = false;

            

            

            _codeExists = CustomerRepository.GetAll()
                .Any(a => a.RFC == RFC && a.Cat_CompanyId_FK == CompanyId &&(CustomerID == null || a.Id != CustomerID));

            return _codeExists;
        }


        public static int NextCode(this IEntityBaseRepository<Customer> _CustomerRepository,int CompanyId, bool Prospect=false)
        {
            ///se devolvio a como estaba antes
            if (_CustomerRepository.GetAll().Any())
                return _CustomerRepository
            .GetAll()
            .Where(x => x.Cat_CompanyId_FK == CompanyId)
            .Select(x => x.Code)
            .ToList()
            .Select(n => int.TryParse(n, out int temp2) ? temp2 : 0)
            .Max() + 1;
            else
                return 1;

            


        }

     

        public static IEnumerable<Customer> GetCustomer(
           this IEntityBaseRepository<Customer> _CustomerRepository
          ,int UserId
          ,int CompanyId
          ,bool Admin
          , int? SellerId
          , List<int> UserIdsChild
          , TypeCustomer Prospect
           )
        {

            if (UserIdsChild == null)
                UserIdsChild = new List<int>();


            if (SellerId.HasValue && !UserIdsChild.Contains(SellerId.Value))
            {
                UserIdsChild.Add(SellerId.Value);
            }


            if (Admin)
                return _CustomerRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId && a.TypeCustomer ==Prospect && a.InternalCustomerCompany == null 
                                                     && (UserIdsChild.Count == 0 || UserIdsChild.Contains(a.User.Id))
                                                     ).AsNoTracking()
                                                     .ToList();
            //_C.GetAll().Where(a=> a.Cat_CompanyId_FK == CompanyId && a.InternalCustomerCompany == null);
            else
                return _CustomerRepository.FindBy(a => a.Admin_UserManagerId_FK == UserId && 
                                                       a.TypeCustomer == Prospect && 
                                                       a.Cat_CompanyId_FK == CompanyId && 
                                                       a.InternalCustomerCompany == null)
                                            .AsNoTracking()
                                            .ToList();
        }



        public static IEnumerable<Customer> GetCustomerProspect(
       this IEntityBaseRepository<Customer> _C
      , int UserId
      , DateTime DateStart
      , DateTime DateEnd
      , int? BranchOfficeId
      , int CompanyId
      , bool Admin
      , int? SellerId
      , List<int> UserIdsChild
      , TypeCustomer? Prospect
       )
        {

            if (UserIdsChild == null)
                UserIdsChild = new List<int>();


            if (SellerId.HasValue && !UserIdsChild.Contains(SellerId.Value))
            {
                UserIdsChild.Add(SellerId.Value);
            }


            if (Admin)
                return _C.FindBy(a =>
                a.Created_Date >= DateStart &&
                                            a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                (BranchOfficeId ==null || a.ProspectBelongsBranchId_FK== BranchOfficeId) &&
                a.Cat_CompanyId_FK == CompanyId &&
               ((Prospect == null && a.TypeCustomer != TypeCustomer.Customer) ||
                (Prospect != null && a.TypeCustomer == Prospect)) &&


                a.InternalCustomerCompany == null
                && (UserIdsChild.Count == 0 || UserIdsChild.Contains(a.User.Id)
                )

                ).ToList();
            //_C.GetAll().Where(a=> a.Cat_CompanyId_FK == CompanyId && a.InternalCustomerCompany == null);
            else
                return _C.FindBy(a =>
                a.Created_Date >= DateStart &&
                                            a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                            (BranchOfficeId == null || a.ProspectBelongsBranchId_FK == BranchOfficeId) &&
                a.Admin_UserManagerId_FK == UserId &&
                ((Prospect == null && a.TypeCustomer != TypeCustomer.Customer) ||
                (Prospect != null && a.TypeCustomer == Prospect)) &&

                a.Cat_CompanyId_FK == CompanyId && a.InternalCustomerCompany == null);
        }


        public static IEnumerable<Customer> GetWallet(this IEntityBaseRepository<Customer> _CustomerRepo
            , int CompanyId
            , int? CustomerId
            , int? SellerId
            , int? WayToPay
            , int? Currency
            )
        {
            return _CustomerRepo.FindBy(a => a.Cat_CompanyId_FK == CompanyId
            && (CustomerId == null || a.Id == CustomerId)
            && (SellerId == null || a.Admin_UserManagerId_FK == SellerId)
            && (WayToPay == null || a.Cat_SAT_WayToPayId_FK == WayToPay)
            && (Currency == null || a.Cat_CurrencyId_FK == Currency)
            && a.TypeCustomer== TypeCustomer.Customer //!a.IsProspect
            );
        }

        public static IEnumerable<Customer> GetCustomerWithFilter(this IEntityBaseRepository<Customer> _CustomerRepository
            , int CompanyId
            , int? CurrencyId
            , int? SellerId
            , int? PaymentDays
            , bool? Foreign
            , bool Active
            , bool? AutomaticInvoice
            , bool? Suspended
            , bool? SuspendedOVRequerid
            , bool? SuspendedBilling
            , TypeCustomer Prospect
            )
        {
            return _CustomerRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId
                    && (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId)
                    && (SellerId == null || a.Admin_UserManagerId_FK == SellerId)
                    && (PaymentDays == null || a.Cat_PaymentTermsId_FK == PaymentDays)
                    && (Foreign == null || a.Foreign == Foreign)
                    && a.TypeCustomer== Prospect
                    && a.Active == Active
                    && (AutomaticInvoice==null ||( a.Company.CompanySystemAlteration.AutomaticInvoice == AutomaticInvoice && a.AutomaticInvoice== AutomaticInvoice))
                    && (Suspended==null || a.Suspended == Suspended)
                    && (SuspendedOVRequerid==null ||  a.SuspendedOVRequerid == SuspendedOVRequerid)
                    && (SuspendedBilling==null || a.SuspendedBilling == SuspendedBilling)
                    );
        }


        public static Customer GetSearchCustomer(this IEntityBaseRepository<Customer> _CustomerRepository, string RFC, string Email, string PhoneNumber)
        {
            RFC = RFC?.Trim();
            Email = Email.Trim();
            PhoneNumber = PhoneNumber.Trim();

            RFC = string.IsNullOrWhiteSpace(RFC) ? null:RFC;
            Email = string.IsNullOrWhiteSpace(Email) ? null : Email;
            PhoneNumber = string.IsNullOrWhiteSpace(PhoneNumber) ? null : PhoneNumber;

            Customer CustomerData = new Customer();

            if (!string.IsNullOrEmpty(RFC) && !RFC.Equals("XEXX010101000") && !RFC.Equals("XAXX010101000"))
            {
                return  _CustomerRepository.GetSingle(a => a.RFC == RFC && (PhoneNumber==null || a.PhoneNumber==PhoneNumber));
            }
            
                CustomerData = _CustomerRepository.GetSingle(a => //(Email==null|| a.Email == Email)
                                                                  //&&
                                                                  //(RFC==null || a.RFC==RFC)&&
                                                                  (PhoneNumber==null || a.PhoneNumber==PhoneNumber)
                                                                );


            //if (CustomerData == null)
            //{
            //    CustomerData = _CustomerRepository.GetSingle(a =>
            //                                                    //(Email == null || a.Email == Email)
            //                                                    (PhoneNumber == null || a.PhoneNumber == PhoneNumber)
            //                                                    );
            //}



            return CustomerData;
        }
        






    }
}
