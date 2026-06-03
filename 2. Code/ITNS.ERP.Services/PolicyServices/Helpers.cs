using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using static ITNS.ERP.Services.PolicyServices.Constantes;

namespace ITNS.ERP.Services.PolicyServices
{
    public class Helpers
    {
        #region propeties  
        protected readonly IUnitOfWork _unitOfWork;
        public readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;
        public readonly IEntityBaseRepository<SyncPOLDetail> _SyncPOLDetailRepository;
        public readonly IEntityBaseRepository<Account> _AccountRepository;
        public readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        public readonly IEntityBaseRepository<PolicyProcessType> _PolicyProcessTypeRepository;
        public readonly IEntityBaseRepository<PolicyTemplate> _PolicyTemplateRepository;
        public readonly IEntityBaseRepository<ErrorLog> _ErrorLogRepository;
        public readonly IEntityBaseRepository<ManualPolicy> _ManualPolicyRepository;
        public readonly IEntityBaseRepository<ManualPolicyItem> _ManualPolicyItemRepository;
        public readonly IEntityBaseRepository<Company> _CompanyRepository;
        public DateTime _PolicyDate { get; set; }

        public int _CompanyId { get; set; }
        public string _ChargeAccount { get; set; }
        public string _SubscriptionAccount { get; set; }
        public string _Concept { get; set; }
        public decimal _Ammount { get; set; }
        public int _PolicyType { get; set; }
        public string _UUID { get; set; }
        public string _UUIDS { get; set; }
        public string _REFERENCE { get; set; }
        public int _RecordType { get; set; }
        public int _ReferenceId { get; set; } 
        public decimal _ExchangeRate { get; set; }
        public int _Original_Sys_PolicyProcessTypeId_FK { get; set; }

        #endregion

        #region Contructor 
        public Helpers(
              IUnitOfWork unitOfWork
            , IEntityBaseRepository<SyncPOL> SyncPOLRepository
            , IEntityBaseRepository<SyncPOLDetail> SyncPOLDetailRepository
            , IEntityBaseRepository<Account> AccountRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<PolicyProcessType> PolicyProcessTypeRepository
            , IEntityBaseRepository<PolicyTemplate> PolicyTemplateRepository
            , IEntityBaseRepository<ErrorLog> ErrorLogRepository
            , IEntityBaseRepository<ManualPolicy> ManualPolicyRepository
            , IEntityBaseRepository<ManualPolicyItem> ManualPolicyItemRepository
            , IEntityBaseRepository<Company> CompanyRepository
            ) 
        {
            _unitOfWork = unitOfWork;
            _SyncPOLRepository = SyncPOLRepository;
            _SyncPOLDetailRepository = SyncPOLDetailRepository;
            _AccountRepository = AccountRepository;
            _ParameterRepository = ParameterRepository;
            _PolicyProcessTypeRepository = PolicyProcessTypeRepository;
            _PolicyTemplateRepository = PolicyTemplateRepository;
            _ErrorLogRepository = ErrorLogRepository;
            _ManualPolicyRepository = ManualPolicyRepository;
            _ManualPolicyItemRepository = ManualPolicyItemRepository;
            _CompanyRepository = CompanyRepository;

        }
        #endregion

        #region Helpers

        public int NextFolio(int CompanyId)
        {
            var CurrentFolio = _SyncPOLRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;

            if (CurrentFolio == 0)
                return Convert.ToInt32(_ParameterRepository.GetSingle(a => a.Category == "SyncPOL" && a.Name == "InitialFolio").Value.ToString().Trim());
            else
                return CurrentFolio + 1;

        }

        public List<PolicyItem> TaxItems(decimal Ammount, string Concept, string PolicyTemplateCode)
        {
            PolicyTemplate PolicyTemplate = GetPolicyTemplate(PolicyTemplateCode);
            PolicyTemplate.Ammount = Ammount;
            PolicyTemplate.Name = "IVA: " + Concept;
            return GetPolicyItems(PolicyTemplate);
        }

        public decimal Truncate(decimal d, byte decimals)
        {
            decimal r = Math.Round(d, decimals);

            if (d > 0 && r > d)
            {
                return r - new decimal(1, 0, 0, false, decimals);
            }
            else if (d < 0 && r < d)
            {
                return r + new decimal(1, 0, 0, false, decimals);
            }

            return r;
        }

        #region Validaciones 

        public bool PolicyExists(int Sys_PolicyProcessTypeId_FK, int ReferenceId, int CompanyId)
        {
            bool PolicyExists = false;
            _CompanyId = CompanyId;

            var record = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == Sys_PolicyProcessTypeId_FK && a.ReferenceId == ReferenceId && a.Cat_CompanyId_FK == CompanyId);

            if (record != null)
                PolicyExists = true;

            if (PolicyExists)
                SaveLog(Sys_PolicyProcessTypeId_FK, "Ya existe una póliza con ReferenceId " + ReferenceId + " para el proceso " + Sys_PolicyProcessTypeId_FK + " con fecha " + record.Record_Original_Date.ToString("yyyy-MM-dd hh:mm tt"), ReferenceId);

            return PolicyExists;
        }
        public int RecordNotFound(int Sys_PolicyProcessTypeId_FK, int Id)
        {
            SaveLog(Sys_PolicyProcessTypeId_FK, "Registro no encontrado. Id: " + Id.ToString(), Id);
            return 0;
        }
        public int ZeroAmmount(int Sys_PolicyProcessTypeId_FK, int Id)
        {
            SaveLog(Sys_PolicyProcessTypeId_FK, "El valor de la póliza no puede ser 0. Id: " + Id.ToString(), Id);
            return 0;
        }
        public int UnbalancedAmmount(int Sys_PolicyProcessTypeId_FK, int Id, decimal Ammount1, decimal Ammount2)
        {
            SaveLog(Sys_PolicyProcessTypeId_FK, "Cargo " + Ammount1.ToString("C") + ", Abono " + Ammount2.ToString("C") + " no coinciden. Id: " + Id.ToString(), Id);
            return 0;
        }
        public decimal CalculateIVA(decimal Total)
        {
            return (Total / Convert.ToDecimal(1.16)) * Convert.ToDecimal(.16);
        }

        #endregion

        #region obtiene cuentas
        public string GetAccountString(int AccountId)
        {
            string result = "";
            var AccountItem = _AccountRepository.GetSingle(a => a.Id == AccountId);
            if (AccountItem != null)
                result = string.Format("{0}{1}{2}{3}"
                       , AccountItem.Position1
                       , AccountItem.Position2
                       , AccountItem.Position3
                       , AccountItem.Position4
                       );

            return result;
        }
        public string[] GetAccountsFor(int PolicyProcessId)
        {
            string[] accounts = new string[2];
            var record = _PolicyProcessTypeRepository.GetSingle(a => a.Code == PolicyProcessId);
            if (record != null)
            {
                accounts[0] = GetAccountString(record.ChargeAccount);
                accounts[1] = GetAccountString(record.SubscriptionAccount);
            }
            return accounts;
        }
        public string GetParentAccountString(Account AccountItem)
        {
            if (AccountItem == null)
                return "";

            var account = AccountItem.ParentAccount;
            if (account == null)
                return "";

            return account.Position1 + AccountItem.ParentAccount.Position2 + AccountItem.ParentAccount.Position3;//  "2106000000000";            
        }
        public Account GetAccount(string Account)
        {
            try
            {
                //double dAccount = Convert.ToInt64(Account);
                //string mask = dAccount.ToString("0000-000-0000");
                //string[] positions = mask.Split('-');
                //string position1 = positions[0].ToString().Trim();
                //string position2 = positions[1].ToString().Trim();
                //string position3 = positions[2].ToString().Trim();

                return _AccountRepository.GetSingle(a => a.Position1 + a.Position2 + a.Position3+a.Position4 == Account && a.Cat_CompanyId_FK == _CompanyId);
                //return _AccountRepository.GetSingle(a => a.Position1 == position1 && a.Position2 == position2 && a.Position3 == position3); 
            }
            catch { return null; }
        }
        #endregion

        #region Guarda error en log 

        public void Log(int PolicyProcess, Exception ex, int ReferenceId = 0)
        {
            SaveLog(PolicyProcess, ex.Message + " " + ex.InnerException + " " + ex.StackTrace, ReferenceId);
        }
        public void SaveLog(int PolicyProcess, string Error, int ReferenceId = 0)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    ErrorLog err = new ErrorLog
                    {
                        AppName = "ERP",
                        ControllerName = "PolicyService",
                        ProcessId = PolicyProcess,
                        ErrorDescription = Error,
                        ReferenceId = Convert.ToInt32(ReferenceId),
                        Created_Date = DateTime.Now,
                        Created_User = 1

                    };
                    _ErrorLogRepository.Add(err);
                    _unitOfWork.Commit();
                    scope.Complete();
                }
                catch { }
            }
        }
        #endregion

        #region inicialización 

        public SyncPOLDetail CreateDetail(SyncPOL e)
        {

            SyncPOLDetail detail = new SyncPOLDetail();

            detail.Sys_SyncPOLId_FK = e.Id;
            detail.Created_Date = DateTime.Now;
            detail.Created_User = 1;

            detail.IDEMPRESA = "";
            detail.NOMEMPRESA = "";

            detail.ENCIDPOLIZA = "";
            detail.ENCAJUSTE = "0";
            detail.ENCCLASE = "";
            detail.ENCCONCEPTO = "";
            detail.ENCDIARIO = "";
            detail.ENCFECHA = e.Record_Original_Date;
            detail.ENCIMPRESA = "";
            detail.ENCNUMERO = e.Folio.ToString();
            detail.ENCSISTORIGEN = "11";
            detail.ENCTIPO = "";
            detail.ENCUUID = "";
            detail.ENCUUIDADIC = "";

            detail.DETTIPOMOVTO = "";
            detail.DETCTACODIGO = "";
            detail.DETCTACODIGOCTAACUMULADA = "";

            detail.DETCTAAPLICASEGNEGOCIO = "";
            detail.DETCTADEMAYOR = "";
            detail.DETCTAAGRUPADORSAT = "000";
            detail.DETCTADIGITOAGRUPADOR = "0";
            detail.DETCTADIGITOFISCAL1 = "0";
            detail.DETCTADIGITOFISCAL2 = "0";
            detail.DETCTABAJA = "0";
            detail.DETCTAMONEDA = "1";
            detail.DETCTANOMBRE = "";
            detail.DETCTASEGMENTONEGOCIO = "0";
            detail.DETCTASISTEMAORIGEN = "11";
            detail.DETCTATIPO = "";
            detail.DETCODIGODIARIO = "";
            detail.DETCONCEPTO = "";
            detail.DETDIARIO = "0";
            detail.DETIMPORTE = 0;
            detail.DETIMPORTEME = 0;
            detail.DETREFERENCIA = "";
            detail.DETSEGMENTONEGOCIO = "";
            detail.DETUUID = "";
            detail.DETUUIDADIC = "";

            detail.EGRFOLIO = "";
            detail.EGRORIGEN = "";
            detail.EGRFECHA = "";
            detail.EGRCODIGOPERSONA = "";
            detail.EGRBENEFICIARIOPAGADOR = "";
            detail.EGRIDCUENTACHEQUES = "";
            detail.EGRCODIGOMONEDATIPOCAMBIO = "";
            detail.EGRTOTAL = 0;
            detail.EGRREFERENCIA = "";
            detail.EGREJERCICIO = "";
            detail.EGRPERIODO = "";
            detail.EGRMETODOPAGO = "";
            detail.EGRBANCODESTINO = "";
            detail.EGRCTADESTINO = "";
            detail.EGRTIPOCAMBIO = 0;

            detail.CHQFOLIO = "";
            detail.CHQFECHA = "";
            detail.CHQCODIGOPERSONA = "";
            detail.CHQBENEFICIARIOPAGADOR = "";
            detail.CHQIDCUENTACHEQUES = "";
            detail.CHQCODIGOMONEDATIPOCAMBIO = "";
            detail.CHQTOTAL = 0;
            detail.CHQREFERENCIA = "";
            detail.CHQEJERCICIO = "";
            detail.CHQPERIODO = "";
            detail.CHQTIPOCAMBIO = 0;

            detail.INGFOLIO = "";
            detail.INGORIGEN = "";
            detail.INGFECHA = "";
            detail.INGCODIGOPERSONA = "";
            detail.INGBENEFICIARIOPAGADOR = "";
            detail.INGIDCUENTACHEQUES = "";
            detail.INGCODIGOMONEDATIPOCAMBIO = "";
            detail.INGTOTAL = 0;
            detail.INGREFERENCIA = "";
            detail.INGEJERCICIO = "";
            detail.INGPERIODO = "";
            detail.INGMETODOPAGO = "";
            detail.INGBANCOORIGEN = "";
            detail.INGCTAORIGEN = "";
            detail.INGTIPOCAMBIO = 0;
            detail.INGNUMEROCHEQUE = "";

            return detail;

        }
        #endregion

        #region Plantillas 
        #region Retencion clase 2 
        public List<PolicyItem> GetPolicyItemsRetention_2(PolicyTemplate PolicyTemplate, decimal Retention)
        {
            List<PolicyItem> PolicyItems = new List<PolicyItem>();
            if (PolicyTemplate != null)
            {
                string Concept = PolicyTemplate.Name;
                decimal Ammount = PolicyTemplate.Ammount;
                decimal Porcente = PolicyTemplate.PolicyItemTemplate.Where(w => w.Type == 1).Sum(s => s.Percent);

                int i = 0;

                foreach (var item in PolicyTemplate.PolicyItemTemplate)
                {

                    decimal thisAmmount = 0;
                    decimal percent = item.Percent;
                    int itemType = item.Type;
                    int Cat_AccountId_FK = item.Cat_AccountId_FK;

                    string AccountString = GetAccountString(Cat_AccountId_FK);
                    thisAmmount = Math.Round(Ammount, 2);
                    if (AccountString.StartsWith("2106"))
                    {
                        thisAmmount = Retention;
                    }
                    else
                    if (AccountString.StartsWith("2102"))
                    {
                        thisAmmount = Math.Round((thisAmmount * (decimal)1.16), 2) - Retention;
                    }
                    else
                    if (percent != 100)
                    {
                        if (percent < 0)
                            percent = percent * -1;

                        percent = Math.Abs(percent);

                        decimal Ammount1 = thisAmmount * (percent * Convert.ToDecimal(0.01));
                        thisAmmount = Math.Round(Ammount1, 2);
                    }
                    PolicyItems.Add(new PolicyItem
                    {
                        Account = AccountString,
                        Concept = Concept,
                        Ammount = thisAmmount,
                        MovementType = itemType
                    });
                    i++;
                }
            }

            return PolicyItems;
        }
        #endregion
        public PolicyTemplate GetPolicyTemplate(string PolicyTemplateCode)
        {
            PolicyTemplate result = new PolicyTemplate();
            List<PolicyItemTemplate> items = new List<PolicyItemTemplate>();
            try
            {
                var PolicyTemplate = _PolicyTemplateRepository.GetSingle(a => a.Code == PolicyTemplateCode && a.Cat_CompanyId_FK== _CompanyId);
                if (PolicyTemplate != null)
                {
                    result.Name = PolicyTemplate.Name;
                    foreach (var item in PolicyTemplate.PolicyItemTemplate)
                    {
                        PolicyItemTemplate PolicyItemTemplate = new PolicyItemTemplate();
                        PolicyItemTemplate.Cat_AccountId_FK = item.Cat_AccountId_FK;
                        PolicyItemTemplate.Percent = item.Percent;
                        PolicyItemTemplate.Type = item.Type;
                        items.Add(PolicyItemTemplate);
                    }
                    result.PolicyItemTemplate = items;
                }

            }
            catch { }
            return result;
        }
        public List<PolicyItem> GetPolicyItems(PolicyTemplate PolicyTemplate, List<decimal> Values = null)
        {
            List<PolicyItem> PolicyItems = new List<PolicyItem>();
            if (PolicyTemplate != null)
            {
                string Concept = PolicyTemplate.Name;
                decimal Ammount = PolicyTemplate.Ammount;

                int AccountType_1_Id = Convert.ToInt32(PolicyTemplate.Created_User);
                int AccountType_2_Id = 0;

                if (PolicyTemplate.Modified_User != null)
                    AccountType_2_Id = Convert.ToInt32(PolicyTemplate.Modified_User);

                int i = 0;

                foreach (var item in PolicyTemplate.PolicyItemTemplate)
                {

                    decimal thisAmmount = 0;
                    decimal percent = item.Percent;
                    int itemType = item.Type;
                    int Cat_AccountId_FK = item.Cat_AccountId_FK;

                    if (AccountType_1_Id != 0 && i == 0)
                    {
                        Cat_AccountId_FK = AccountType_1_Id;
                    }
                    if (AccountType_2_Id != 0 && i == 1)
                    {
                        Cat_AccountId_FK = AccountType_2_Id;
                    }

                    string AccountString = GetAccountString(Cat_AccountId_FK);

                    if (Values == null || Values.Count == 0)
                    {
                        thisAmmount = Ammount;
                        if (percent != 100)
                        {
                            if (percent < 0)
                                percent = percent * -1;

                            percent = Math.Abs(percent);

                            decimal Ammount1 = thisAmmount * (percent * Convert.ToDecimal(0.01));
                            thisAmmount = Math.Round(Ammount1, 2, MidpointRounding.ToEven);
                        }
                    }
                    else
                    {
                        thisAmmount = Values[i];
                    }

                    PolicyItems.Add(new PolicyItem
                    {
                        Account = AccountString,
                        Concept = Concept,
                        Ammount = Math.Round(thisAmmount,2, MidpointRounding.AwayFromZero),
                        MovementType = itemType
                    });
                    i++;
                }
            }

            return PolicyItems;
        }
        public List<PolicyItem> GetPolicyItemsRetention(PolicyTemplate PolicyTemplate, decimal Retention)
        {
            List<PolicyItem> PolicyItems = new List<PolicyItem>();
            if (PolicyTemplate != null)
            {
                string Concept = PolicyTemplate.Name;
                decimal Ammount = PolicyTemplate.Ammount;
                decimal Porcente = PolicyTemplate.PolicyItemTemplate.Where(w => w.Type == 1).Sum(s => s.Percent);

                int i = 0;

                foreach (var item in PolicyTemplate.PolicyItemTemplate)
                {

                    decimal thisAmmount = 0;
                    decimal percent = item.Percent;
                    int itemType = item.Type;
                    int Cat_AccountId_FK = item.Cat_AccountId_FK;

                    string AccountString = GetAccountString(Cat_AccountId_FK);
                    thisAmmount = Math.Round(Ammount, 2);
                    if (AccountString.StartsWith("2104"))
                    {
                        thisAmmount = Retention;
                    }
                    else
                    if (percent != 100)
                    {
                        if (percent < 0)
                            percent = percent * -1;

                        percent = Math.Abs(percent);

                        decimal Ammount1 = thisAmmount * (percent * Convert.ToDecimal(0.01));
                        thisAmmount = Math.Round(Ammount1, 2);
                    }

                    if (AccountString.StartsWith("2111"))
                    {
                        thisAmmount = thisAmmount - Retention;
                    }
                    PolicyItems.Add(new PolicyItem
                    {
                        Account = AccountString,
                        Concept = Concept,
                        Ammount = thisAmmount,
                        MovementType = itemType
                    });
                    i++;
                }
            }

            return PolicyItems;
        }
        public int createManualPolicy(Policy oPolicy, int ReferenceId, int Company, DateTime dt, bool bCommit = true)
        {
            int result = 0;

            int Sys_PolicyProcessTypeId_FK = oPolicy.Sys_PolicyProcessTypeId_FK;

            ManualPolicy Policy = new ManualPolicy();

            var record = _ManualPolicyRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == Sys_PolicyProcessTypeId_FK && a.Cat_CompanyId_FK == Company && a.OriginalReferenceId == ReferenceId);
            if (record != null)
                Policy = record;

            if (Policy.ManualPolicyItem.Any())
            {
                _ManualPolicyItemRepository.DeleteWhere(a => a.ManualPolicy_Id_FK == Policy.Id);
                if (bCommit)
                {
                    _unitOfWork.Commit();
                }
            }

            Policy.ManualPolicyItem = new List<ManualPolicyItem>();

            try
            {
                Policy.Ammount = oPolicy.Ammount;
                Policy.Cat_CompanyId_FK = Company;
                Policy.Cat_PolicyType_Id_FK = oPolicy.PolicyType;
                Policy.Concept = oPolicy.Concept;
                Policy.Created_Date = dt;
                Policy.Created_User = 1;
                Policy.Sys_PolicyProcessTypeId_FK = oPolicy.Sys_PolicyProcessTypeId_FK;
                Policy.OriginalReferenceId = ReferenceId;
                foreach (var item in oPolicy.PolicyItems)
                {
                    var mpi = new ManualPolicyItem
                    {
                        Ammount = item.Ammount,
                        Cat_AccountId_FK = GetAccount(item.Account).Id,
                        Concept = oPolicy.Concept,
                        ManualPolicy_Id_FK = Policy.Id,
                        MovementType = item.MovementType,
                        Created_Date = dt,
                        Created_User = 1
                    };
                    if (record != null)
                    {
                        mpi.Modified_Date = dt;
                        mpi.Modified_User = 1;
                    }
                    Policy.ManualPolicyItem.Add(mpi);
                }

                if (record == null)
                {
                    _ManualPolicyRepository.Add(Policy);
                }
                else
                {
                    Policy.Modified_Date = DateTime.Now;
                    Policy.Modified_User = 1;
                    _ManualPolicyRepository.Edit(Policy);
                }

                if (bCommit)
                {
                    _unitOfWork.Commit();
                    result = Policy.Id;
                }

            }
            catch (Exception ex) { Policy = new ManualPolicy(); Log(Sys_PolicyProcessTypeId_FK, ex, ReferenceId); }

            return result;
        }
        public Policy createPolicyFromManual(ManualPolicy ManualPolicy)
        {
            Policy Policy = new Policy();
            List<PolicyItem> PolicyItems = new List<PolicyItem>();

            Policy.Ammount = ManualPolicy.Ammount;
            Policy.Concept = ManualPolicy.Concept;
            Policy.OriginalDate = ManualPolicy.Created_Date;
            Policy.PolicyType = ManualPolicy.Cat_PolicyType_Id_FK;
            Policy.Sys_PolicyProcessTypeId_FK = ManualPolicy.Sys_PolicyProcessTypeId_FK;

            foreach (var item in ManualPolicy.ManualPolicyItem)
            {
                var PolicyItem = new PolicyItem();
                PolicyItem.Account = GetAccountString(item.Cat_AccountId_FK);
                PolicyItem.Ammount = item.Ammount;
                PolicyItem.Concept = item.Concept;
                PolicyItem.MovementType = item.MovementType;
                PolicyItems.Add(PolicyItem);
            }
            Policy.PolicyItems = PolicyItems;

            return Policy;
        }
        #endregion

        #region Cancelacion 
        public int CancelPolicy(SyncPOL record, int Sys_PolicyProcessTypeId_FK, string ConceptType, DateTime? DatePolice)
        {
            int result = 0;
            int Id = 0;

            try
            {

                if (record == null)
                    return 0;

                Id = record.Id;

                var detail = _SyncPOLDetailRepository.FindBy(a => a.Sys_SyncPOLId_FK == Id);
                if (detail == null)
                    return 0;

                string Concept = "CAN" + record.Folio + " | " + ConceptType;
                if (Sys_PolicyProcessTypeId_FK == 910)
                {
                    Concept = "POLIZA DE CANCELACION | Póliza original: " + record.Folio + " | " + record.Concept;
                }
                if (Concept.Length > 100)
                    Concept.Substring(0, 99);

                SyncPOL SyncPOL = new SyncPOL();
                List<SyncPOLDetail> SyncPOLDetail = new List<SyncPOLDetail>();

                int nFolio = this.NextFolio(record.Company.Id);
                SyncPOL.Ammount = record.Ammount;
                SyncPOL.Cat_CompanyId_FK = record.Cat_CompanyId_FK;
                SyncPOL.Cat_PolicyTypeId_FK = record.Cat_PolicyTypeId_FK;
                SyncPOL.Company = record.Company;
                SyncPOL.Concept = Concept;
                SyncPOL.Created_Date = DateTime.Now;
                SyncPOL.Created_User = 1;
                SyncPOL.ExchangeRate = record.ExchangeRate;
                SyncPOL.Folio = nFolio;
                SyncPOL.PolicyType = record.PolicyType;
                SyncPOL.Record_Original_Date = DatePolice !=null? DatePolice.Value: record.Record_Original_Date;
                SyncPOL.ReferenceId = record.ReferenceId;
                SyncPOL.Status = 100;
                SyncPOL.SyncPOLResult = "";
                SyncPOL.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                SyncPOL.Sys_SyncPOLStatusId_FK = 100;

                foreach (var i in detail)
                {
                    SyncPOLDetail d = new SyncPOLDetail();

                    d.CargoAbono = i.CargoAbono == 1 ? 2 : 1;
                    d.CHQBENEFICIARIOPAGADOR = i.CHQBENEFICIARIOPAGADOR;
                    d.CHQCODIGOMONEDATIPOCAMBIO = i.CHQCODIGOMONEDATIPOCAMBIO;
                    d.CHQCODIGOPERSONA = i.CHQCODIGOPERSONA;
                    d.CHQEJERCICIO = i.CHQEJERCICIO;
                    d.CHQFECHA = i.CHQFECHA;
                    d.CHQFOLIO = i.CHQFOLIO;
                    d.CHQIDCUENTACHEQUES = i.CHQIDCUENTACHEQUES;
                    d.CHQPERIODO = i.CHQPERIODO;
                    d.CHQREFERENCIA = i.CHQREFERENCIA;
                    d.CHQTIPOCAMBIO = i.CHQTIPOCAMBIO;
                    d.CHQTOTAL = i.CHQTOTAL;
                    d.Created_Date = DateTime.Now;
                    d.Created_User = 1;
                    d.DETCODIGODIARIO = i.DETCODIGODIARIO;
                    d.DETCONCEPTO = SyncPOL.Concept;
                    d.DETCTAAGRUPADORSAT = i.DETCTAAGRUPADORSAT;
                    d.DETCTAAPLICASEGNEGOCIO = i.DETCTAAPLICASEGNEGOCIO;
                    d.DETCTABAJA = i.DETCTABAJA;
                    d.DETCTACODIGO = i.DETCTACODIGO;
                    d.DETCTACODIGOCTAACUMULADA = i.DETCTACODIGOCTAACUMULADA;
                    d.DETCTADEMAYOR = i.DETCTADEMAYOR;
                    d.DETCTADIGITOAGRUPADOR = i.DETCTADIGITOAGRUPADOR;
                    d.DETCTADIGITOFISCAL1 = i.DETCTADIGITOFISCAL1;
                    d.DETCTADIGITOFISCAL2 = i.DETCTADIGITOFISCAL2;
                    d.DETCTAMONEDA = i.DETCTAMONEDA;
                    d.DETCTANOMBRE = i.DETCTANOMBRE;
                    d.DETCTASEGMENTONEGOCIO = i.DETCTASEGMENTONEGOCIO;
                    d.DETCTASISTEMAORIGEN = i.DETCTASISTEMAORIGEN;
                    d.DETCTATIPO = i.DETCTATIPO;
                    d.DETDIARIO = i.DETDIARIO;
                    d.DETIMPORTE = i.DETIMPORTE;
                    d.DETIMPORTEME = i.DETIMPORTEME;
                    d.DETREFERENCIA = i.DETREFERENCIA;
                    d.DETSEGMENTONEGOCIO = i.DETSEGMENTONEGOCIO;
                    d.DETTIPOMOVTO = i.CargoAbono == 1 ? "2" : "1";
                    d.DETUUID = i.DETUUID;
                    d.DETUUIDADIC = i.DETUUIDADIC;
                    d.EGRBANCODESTINO = i.EGRBANCODESTINO;
                    d.EGRBENEFICIARIOPAGADOR = i.EGRBENEFICIARIOPAGADOR;
                    d.EGRCODIGOMONEDATIPOCAMBIO = i.EGRCODIGOMONEDATIPOCAMBIO;
                    d.EGRCODIGOPERSONA = i.EGRCODIGOPERSONA;
                    d.EGRCTADESTINO = i.EGRCTADESTINO;
                    d.EGREJERCICIO = i.EGREJERCICIO;
                    d.EGRFECHA = i.EGRFECHA;
                    d.EGRFOLIO = i.EGRFOLIO;
                    d.EGRIDCUENTACHEQUES = i.EGRIDCUENTACHEQUES;
                    d.EGRMETODOPAGO = i.EGRMETODOPAGO;
                    d.EGRORIGEN = i.EGRORIGEN;
                    d.EGRPERIODO = i.EGRPERIODO;
                    d.EGRREFERENCIA = i.EGRREFERENCIA;
                    d.EGRTIPOCAMBIO = i.EGRTIPOCAMBIO;
                    d.EGRTOTAL = i.EGRTOTAL;
                    d.ENCAJUSTE = i.ENCAJUSTE;
                    d.ENCCLASE = i.ENCCLASE;
                    d.ENCCONCEPTO = SyncPOL.Concept;
                    d.ENCDIARIO = i.ENCDIARIO;
                    d.ENCFECHA = i.ENCFECHA;
                    d.ENCIDPOLIZA = SyncPOL.Id + "";
                    d.ENCIMPRESA = i.ENCIMPRESA;
                    d.ENCNUMERO = nFolio.ToString();
                    d.ENCSISTORIGEN = i.ENCSISTORIGEN;
                    d.ENCTIPO = i.ENCTIPO;
                    d.ENCUUID = i.ENCUUID;
                    d.ENCUUIDADIC = i.ENCUUIDADIC;
                    d.IdCuentaContable = i.IdCuentaContable;
                    d.IDEMPRESA = i.IDEMPRESA;
                    d.INGBANCOORIGEN = i.INGBANCOORIGEN;
                    d.INGBENEFICIARIOPAGADOR = i.INGBENEFICIARIOPAGADOR;
                    d.INGCODIGOMONEDATIPOCAMBIO = i.INGCODIGOMONEDATIPOCAMBIO;
                    d.INGCODIGOPERSONA = i.INGCODIGOPERSONA;
                    d.INGCTAORIGEN = i.INGCTAORIGEN;
                    d.INGEJERCICIO = i.INGEJERCICIO;
                    d.INGFECHA = i.INGFECHA;
                    d.INGFOLIO = i.INGFOLIO;
                    d.INGIDCUENTACHEQUES = i.INGIDCUENTACHEQUES;
                    d.INGMETODOPAGO = i.INGMETODOPAGO;
                    d.INGNUMEROCHEQUE = i.INGNUMEROCHEQUE;
                    d.INGORIGEN = i.INGORIGEN;
                    d.INGPERIODO = i.INGPERIODO;
                    d.INGREFERENCIA = i.INGREFERENCIA;
                    d.INGTIPOCAMBIO = i.INGTIPOCAMBIO;
                    d.INGTOTAL = i.INGTOTAL;
                    d.NOMEMPRESA = i.NOMEMPRESA;

                    SyncPOLDetail.Add(d);

                }

                SyncPOL.SyncPOLDetail = SyncPOLDetail;

                _SyncPOLRepository.Add(SyncPOL);

                _unitOfWork.Commit();

                result = SyncPOL.Id;
            }
            catch (Exception ex) { result = 0; Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;

        }
        #endregion

        #region Ganancia y perdida 

        public ManualPolicy CustomerPolicy(int WinOrLoss, int ERPProcessId, WinLoss WinLoss, string WinConcept, string LossConcept, DateTime dt, string dtString, int CurrentCompanyId, bool Foreign, Customer cus)
        {
            //  Clientes

            string For = "CLIENTES: ";
            WinConcept = For + WinConcept;
            LossConcept = For + LossConcept;

            ManualPolicy Policy = new ManualPolicy();
            int CustummerAccount = 0;
            if (cus.Account != null)
            {
                 CustummerAccount = cus.Cat_AccountId_FK.Value;
            }

                try
            {
                decimal Ammount = 0;
                switch (WinOrLoss)
                {
                    case 1:
                        //  Ganancia
                        Ammount = Math.Abs(WinLoss.Customers.Win);
                        //  Encabezado póliza
                        Policy.Ammount = Ammount;
                        Policy.Cat_CompanyId_FK = CurrentCompanyId;
                        Policy.Cat_PolicyType_Id_FK = Convert.ToInt32(AccountingPolicyType.Diario);
                        Policy.Concept = WinConcept;
                        Policy.Created_Date = dt;
                        Policy.Created_User = 1;
                        Policy.Sys_PolicyProcessTypeId_FK = ERPProcessId;
                        //  Cargo
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount, 
                            Cat_AccountId_FK = CustummerAccount== 0? (Foreign ==true? GetAccount("11040200001").Id : GetAccount("11040100001").Id) : CustummerAccount, 
                            Concept = WinConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 1,
                            Created_Date = dt,
                            Created_User = 1
                        });
                        //  Crédito / Abono
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = GetAccount("54000200004").Id,
                            Concept = WinConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 2,
                            Created_Date = dt,
                            Created_User = 1
                        });

                        break;

                    case -1:
                        //  Pérdida
                        Ammount = Math.Abs(WinLoss.Customers.Loss);
                        //  Encabezado póliza
                        Policy.Ammount = Ammount;
                        Policy.Cat_CompanyId_FK = CurrentCompanyId;
                        Policy.Cat_PolicyType_Id_FK = Convert.ToInt32(AccountingPolicyType.Diario);
                        Policy.Concept = LossConcept;
                        Policy.Created_Date = dt;
                        Policy.Created_User = 1;
                        Policy.Sys_PolicyProcessTypeId_FK = ERPProcessId;
                        //  Cargo
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = GetAccount("54010300004").Id,
                            Concept = LossConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 1,
                            Created_Date = dt,
                            Created_User = 1
                        });
                        //  Crédito / Abono
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = CustummerAccount == 0 ? (Foreign == true ? GetAccount("11040200001").Id : GetAccount("11040100001").Id):CustummerAccount,
                            Concept = LossConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 2,
                            Created_Date = dt,
                            Created_User = 1
                        });
                        break;

                    default:

                        break;

                }


            }
            catch { Policy = new ManualPolicy(); }

            return Policy;
        }

        public ManualPolicy ProviderPolicy(int WinOrLoss,
            int ERPProcessId,
            WinLoss WinLoss,
            string WinConcept,
            string LossConcept,
            DateTime dt,
            string dtString,
            int CurrentCompanyId,
            string Acccount)
        {
            //  Proveedores

            string For = "PROVEEDORES: ";
            WinConcept = For + WinConcept;
            LossConcept = For + LossConcept;

            ManualPolicy Policy = new ManualPolicy();

            try
            {
                decimal Ammount = 0;
                switch (WinOrLoss)
                {
                    case 1:
                        //  Ganancia
                        Ammount = Math.Abs(WinLoss.Providers.Win);
                        //  Encabezado póliza
                        Policy.Ammount = Ammount;
                        Policy.Cat_CompanyId_FK = CurrentCompanyId;
                        Policy.Cat_PolicyType_Id_FK = Convert.ToInt32(AccountingPolicyType.Diario);
                        Policy.Concept = WinConcept;
                        Policy.Created_Date = dt;
                        Policy.Created_User = 1;
                        Policy.Sys_PolicyProcessTypeId_FK = ERPProcessId;
                        //  Cargo
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = GetAccount(Acccount /*"21090200000"*/).Id,
                            Concept = WinConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 1,
                            Created_Date = dt,
                            Created_User = 1
                        });
                        //  Abono / Crédito
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = GetAccount("54000200004").Id,
                            Concept = WinConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 2,
                            Created_Date = dt,
                            Created_User = 1
                        });

                        break;

                    case -1:
                        //  Pérdida
                        Ammount = Math.Abs(WinLoss.Providers.Loss);
                        //  Encabezado póliza
                        Policy.Ammount = Ammount;
                        Policy.Cat_CompanyId_FK = CurrentCompanyId;
                        Policy.Cat_PolicyType_Id_FK = Convert.ToInt32(AccountingPolicyType.Diario);
                        Policy.Concept = LossConcept;
                        Policy.Created_Date = dt;
                        Policy.Created_User = 1;
                        Policy.Sys_PolicyProcessTypeId_FK = ERPProcessId;
                        //  Cargo
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = GetAccount("54010300004").Id,
                            Concept = LossConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 1,
                            Created_Date = dt,
                            Created_User = 1
                        });
                        //  Crédito / Abono
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = GetAccount(Acccount /*"21090200000"*/).Id,
                            Concept = LossConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 2,
                            Created_Date = dt,
                            Created_User = 1
                        });
                        break;

                    default:

                        break;

                }


            }
            catch { Policy = new ManualPolicy(); }

            return Policy;
        }

        #endregion

        #region Eliminar 
        public void DeletePolicy(int Sys_PolicyProcessTypeId_FK, int ReferenceId, int CompanyId)
        {
            var items = _SyncPOLRepository.FindBy(a => a.Sys_PolicyProcessTypeId_FK == Sys_PolicyProcessTypeId_FK && a.ReferenceId == ReferenceId && a.Cat_CompanyId_FK == CompanyId);
            if (items != null)
            {
                foreach (var item in items)
                {
                    _SyncPOLDetailRepository.DeleteWhere(a => a.Sys_SyncPOLId_FK == item.Id);
                    _SyncPOLRepository.DeleteWhere(a => a.Id == item.Id);
                }
                _unitOfWork.Commit();
            }

        }
        public void DeletePolicy(int? Sys_PolicyProcessTypeId_FK, int CompanyId)
        {
            var items = _SyncPOLRepository.FindBy(a => Sys_PolicyProcessTypeId_FK == null || a.Sys_PolicyProcessTypeId_FK == Sys_PolicyProcessTypeId_FK && a.Cat_CompanyId_FK == CompanyId);
            if (items != null)
            {
                foreach (var item in items)
                {
                    _SyncPOLDetailRepository.DeleteWhere(a => a.Sys_SyncPOLId_FK == item.Id);
                    _SyncPOLRepository.DeleteWhere(a => a.Id == item.Id);
                }
                _unitOfWork.Commit();
            }

        }
        #endregion

        #region CrearPoliza

        public int CreatePolicyWhitTemplate(int CompanyId, Policy Policy, int ReferenceId = 0, bool DoublePolicy = false)
        {
            try
            {
                #region Validaciones previas 
                //  *********************************************
                //  Verificar que la compañía exista
                //  *********************************************
                Company Company = _CompanyRepository.GetSingle(a => a.Id == CompanyId);
                if (Company == null)
                    return 0;

                //  *********************************************
                //  Verificar que no exista un registro previo
                //  *********************************************
                if (!DoublePolicy)
                {
                    if (PolicyExists(Policy.Sys_PolicyProcessTypeId_FK, ReferenceId, CompanyId))
                        return 0;
                }

                decimal importe = 0;
                importe = Policy.PolicyItems.Where(a => a.MovementType == 1).Select(a => a.Ammount).Sum();

                //  *********************************************
                //  Verificar que el valor de la póliza sea mayor a 0
                //  *********************************************
                if (importe <= 0)
                    return ZeroAmmount(Policy.Sys_PolicyProcessTypeId_FK, ReferenceId);

                decimal importeCargo = Policy.PolicyItems.Where(a => a.MovementType == 1).Select(a => a.Ammount).Sum();
                decimal importeAbono = Policy.PolicyItems.Where(a => a.MovementType == 2).Select(a => a.Ammount).Sum();

                //  *********************************************
                //  Verificar que el valor de cargos y abonos sea el mismo
                //  *********************************************
                if (importeCargo != importeAbono)
                {
                    decimal dis = importeCargo - importeAbono;
                    Policy.PolicyItems.Where(a => a.MovementType == 2).FirstOrDefault().Ammount += dis;
                    //if (dis >= (decimal).05)
                    //{
                    //    return UnbalancedAmmount(Policy.Sys_PolicyProcessTypeId_FK, ReferenceId, importeCargo, importeAbono);
                    //}
                }
                #endregion 

                DateTime PolicyDate = _PolicyDate;

                int _Currency = 1;
                int RecordType = Policy.RecordType;
                int folio = NextFolio(CompanyId); 
                string ENCIDPOLIZA = folio.ToString();
                Account AccountItem;
                int InitialStatus = 100;
                int SinAfectar = 2;

                string concept = Policy.Concept;
                concept = concept.Length > 100 ? concept.Substring(0, 99) : Policy.Concept;
                Policy.Ammount = importe;

                //  *********************************************
                //  Verificar si es necesario almacenar los datos en la tabla de pólizas manuales
                //  *********************************************
                var CreateManualPolicy = _PolicyProcessTypeRepository.GetSingle(a => a.Id == Policy.Sys_PolicyProcessTypeId_FK && a.ChargeAccount == 1);
                if (CreateManualPolicy != null)
                    createManualPolicy(Policy, ReferenceId, CompanyId, Policy.OriginalDate.Value);

                //  *********************************************
                //  Encabezado
                //  *********************************************
                SyncPOL e = new SyncPOL
                {
                    Cat_CompanyId_FK = CompanyId,
                    Cat_PolicyTypeId_FK = Policy.PolicyType,
                    Created_User = 1,
                    Created_Date = DateTime.Now,
                    Sys_PolicyProcessTypeId_FK = Policy.Sys_PolicyProcessTypeId_FK,
                    Record_Original_Date = Policy.OriginalDate.Value,
                    Ammount = importe,
                    ExchangeRate = Policy.ExchangeRate,
                    Folio = folio,
                    Status = InitialStatus,
                    Sys_SyncPOLStatusId_FK = InitialStatus,
                    Concept = concept

                };
                e.ReferenceId = Convert.ToInt32(ReferenceId);

                //  *********************************************
                //  Detalle
                //  *********************************************
                ICollection<SyncPOLDetail> items = new List<SyncPOLDetail>();
                //_UUIDS = "";
                //foreach (string DETUUID in Policy.PolicyItems.Where(w=> w.DETUUID!= null && w.DETUUID != "").Select(s=> s.DETUUID).Distinct())
                //{
                //    _UUIDS += DETUUID + ",";
                //}

                foreach (PolicyItem PolicyItem in Policy.PolicyItems)
                {
                    SyncPOLDetail detail = CreateDetail(e);

                    AccountItem = GetAccount(PolicyItem.Account);
                    detail.IdCuentaContable = AccountItem.Id;

                    detail.IDEMPRESA = CompanyId.ToString().Trim();
                    detail.NOMEMPRESA = Company.Name;

                    if (!string.IsNullOrEmpty(_UUIDS))
                    {
                        detail.DETUUIDADIC = _UUIDS; 
                        detail.ENCUUIDADIC = _UUIDS; 
                    }

                    detail.ENCUUID = _UUID;
                    detail.DETREFERENCIA = _REFERENCE + PolicyItem.DETREFERENCIA;
                    detail.DETUUID = PolicyItem.DETUUID + "";

                    detail.ENCIDPOLIZA = ENCIDPOLIZA;
                    detail.ENCCLASE = SinAfectar.ToString();
                    detail.ENCCONCEPTO = PolicyItem.Concept != "" && PolicyItem.Concept != null ? PolicyItem.Concept.Length > 100 ? PolicyItem.Concept.Substring(0, 99) : PolicyItem.Concept : concept;
                    detail.ENCTIPO = Policy.PolicyType.ToString();
                    detail.ENCFECHA = e.Record_Original_Date;

                    detail.DETCTACODIGO = PolicyItem.Account;
                    detail.DETCTACODIGOCTAACUMULADA = GetParentAccountString(AccountItem);

                    detail.DETCTADEMAYOR = Convert.ToInt32(CuentaDeMayor.No).ToString();
                    detail.DETCTATIPO = Convert.ToInt32(CuentaTipo.ActivoAcreedora).ToString();

                    detail.DETIMPORTE = PolicyItem.Ammount;
                    detail.DETCONCEPTO = detail.ENCCONCEPTO;
                    detail.DETCTANOMBRE = AccountItem.Description;

                    detail.DETTIPOMOVTO = Convert.ToInt32(PolicyItem.MovementType).ToString();
                    detail.DETDIARIO = PolicyItem.DETDIARIO;
                    detail.DETCTAMONEDA = _Currency.ToString();

                    detail.CargoAbono = Convert.ToInt32(PolicyItem.MovementType);

                    items.Add(detail);
                }

                e.SyncPOLDetail = items;

                _SyncPOLRepository.Add(e);

                _unitOfWork.Commit();
                return e.Id;

            }
            catch (Exception ex)
            { Log(Policy.Sys_PolicyProcessTypeId_FK, ex, ReferenceId); }

            return 0;
        }

        #endregion
        #endregion
    }
}
