using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Data.Entity;
using System.Linq;


namespace ITNS.ERP.Data.Extensions.Bank
{
    public static class BankExtensions
    {
        public static int BankNextFolio(this IEntityBaseRepository<Model.Bank> _bankRepository,
            IEntityBaseRepository<CompanySystemAlteration> _CompanySystemAlterationRepository, int CompanyId)
        {
            var bankData = _bankRepository.GetAll();

            if (bankData.Any())
                return bankData.Select(x => x.Code).ToList().Select(n => int.TryParse(n, out int temp2) ? temp2 : 0).Max() + 1;
            else
                return (int?)_CompanySystemAlterationRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).FolioBank ?? 1000;
        }

        public static bool BankFolioExists(this IEntityBaseRepository<Model.Bank> _BankRepository, string Folio, int? BankId, int CompanyId)
        {


            return _BankRepository.GetAll()
                                   .Any(a =>
                                               a.Code == Folio
                                               && (BankId == null || a.Id != BankId)
                                               && a.Cat_CompanyId_FK == CompanyId
                                           );

            
        }


        public static bool AcccountExists(this IEntityBaseRepository<Model.Bank> _BankRepository, string AccountNumber, int? BankId, int CompanyId)
        {
            bool _codeExists = false;

            _codeExists = _BankRepository.GetAll()
                .Any(a =>
                    a.AccountNumber == AccountNumber
                    && (BankId == null || a.Id != BankId)
                    && a.Cat_CompanyId_FK == CompanyId
                );

            return _codeExists;
        }

        public static IQueryable<Model.Bank> GetBanks(
            this IEntityBaseRepository<Model.Bank> _BankRepository
            , int CompanyId
            , int? CurrencyId 
            ,bool? Is_PettyCash
            )
        {
            return _BankRepository
                .FindBy(a =>
                    a.Cat_CompanyId_FK == CompanyId
                    && (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId)
                    && (Is_PettyCash == null || a.Is_PettyCash == Is_PettyCash)
                    );
        }

        public static int BankTransactionNextFolio(this IEntityBaseRepository<BankTransaction> _BankTransactionRequestRepository,
                 IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository, int CompanyId)
        {
            var CurrentFolio = _BankTransactionRequestRepository.GetAll().Where(a => a.Bank.Cat_CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;

            if (CurrentFolio == 0)
                return _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).Sale;
            else
                return CurrentFolio + 1;
        }

        public static int ValesNextFolio(this IEntityBaseRepository<Vales> _ValesRequestRepository,
            IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository, int CompanyId)
        {
            var CurrentFolio = _ValesRequestRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;

            if (CurrentFolio == 0)
            {
                var Folio = _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).Voucher;
                if (Folio==null)
                    Folio = 1;
                
                return (int)Folio;
            }
            else
                return CurrentFolio + 1;
        }

        public static IQueryable<BankTransaction> GetProfitAndLost(
            this IEntityBaseRepository<BankTransaction> _ProfitLostRepository
            , DateTime DateStart
            , DateTime DateEnd
            , int? CustomerId
            , int  CompanyId
            )
        {
            var Result = _ProfitLostRepository.FindBy(
                a => a.Date_Bank >= DateStart
                && a.Date_Bank < DbFunctions.AddDays(DateEnd, 1)
                && a.TransactionInvoice.Count()>0
                && a.Bank.Cat_CompanyId_FK == CompanyId
                //&& a.TransactionInvoice.Any(ai=> ai.Invoice.Cat_CurrencyId_FK== 2)
                && (a.TransactionInvoice.Any(ai => ai.Invoice.Cat_CustomerId_FK == CustomerId) || CustomerId==null) 
                );

            return Result;
        }

        public static IQueryable<BankTransaction> GetProfitAndLostPP(
            this IEntityBaseRepository<BankTransaction> _ProfitLostRepository
            , DateTime DateStart
            , DateTime DateEnd
            , int? ProviderId 
            , int CurrentCompanyId)
        {
            var Result = _ProfitLostRepository.FindBy(
                a => a.Date_Bank >= DateStart
                && a.Date_Bank < DbFunctions.AddDays(DateEnd, 1)
                && a.PPTransactionInvoice.Count() > 0
                && a.Bank.Cat_CompanyId_FK == CurrentCompanyId
                //&& a.PPTransactionInvoice.Any(ai => ai.PPInvoice.Cat_CurrencyId_FK == 2)
                && (a.PPTransactionInvoice.Any(ai => ai.PPInvoice.Cat_ProviderId_FK == ProviderId) || ProviderId == null) 
                );

            return Result;
        }
    }
}
