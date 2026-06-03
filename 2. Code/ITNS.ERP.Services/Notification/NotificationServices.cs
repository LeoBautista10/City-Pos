using ITNS.ERP.Model;
using ITNS.ERP.Services.Notification.Entities;
using System;
using System.Net.Mail;
using System.Linq;
using System.Collections.Generic;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Extensions;
using System.Net;
using ITNS.ERP.Model.System.enums.Finance;
using ITNS.ERP.Localization;

namespace ITNS.ERP.Services.Notification
{
    //Operations to expose

    #region Interfaces

    public interface INotificationServices
    {
        bool NewUser(int UserId, string Password);
        bool ResetPasswordUser(int UserId, string Password);
        bool PortalProviderNewInvoice(int InvoiceID);
        bool PortalProviderInvoiceAuthorize(int InvoiceID);
        bool PortalProviderInvoiceReject(int InvoiceID);
        bool NewSale(int SaleId);
        bool AuthorizedSale(int SaleId);
        bool NewPickingList(int PickingListId);
        bool AuthorizedPickingList(int PickingListId, string Status);
        bool SendInvoice(int InvoiceId, List<Attachment> listAttachment);
        bool Department_RequestQuotation(int RQ_Id, string Department, string NextDepartment);
        bool NewRequisition(int ReqId, int LocationID, int DepartmentId);
        bool AuthorizedRequisition(int ReqId);
        bool EditedPO(int POId, int StatusId);
        bool AuthorizedPO(int POId);
        bool ExternalAuthorizedSale(int SaleId, string Observations, List<Attachment> Attach);
        bool ExternalAuthorizedPO(int PoId, string Observations, List<Attachment> Attach);
        bool ExternalAuthorizedPO(int PoId, List<Attachment> Attach);
        bool LogisticFile(int LogId);
        bool LogisticBuyer(int LogId,string Email);
        bool PPCancelProvider(int InvoiceID, string Comment, string emails);
        bool AnticiposReject(int InvoiceID, string Comment, string emails);
        bool NewItemIndirect(int ItemId);
        bool PPInvoiceBankTransaction(int Id);
        bool PPInvoiceCPNotification(int Id);
        bool AdvanceDetail(int Id, bool Devolution);
        bool Expiration(int Id);
        bool Technical(int Id, int Idtech);
        bool Appointment(int AppointmentId, bool isCustomer);
        bool AppointmentConfirmation(int AppointmentId, int Idtech);
        bool FolioAdmin(int Id, int Idtech);
        bool AuthorizeTravelExpenses(int TravelExpenseId);

        bool SuccessfulNotification(int Id);

        bool SendToken2AF(string Email, string UserName, string Token);
        bool SendCodeEmailConfirmation(string Email, string UserName, string Token, string Url);


        #region POS
        bool BoxCutSinDeposito(List<int> Id);
        bool MassTransactionLimit(List<int> Id);
        #endregion

        #region Creditos
        bool SendCreditAgreement(string To, string Subject, string Body, List<Attachment> Attachments);
        bool NewCreditUser(string To, string Subject, string Body);
        bool SendCreditReports(List<string> To, string Subject, string Body, List<Attachment> Attachments);
        bool SendCreditStatusService(List<string> To, string Subject, string Body);
        bool SendCreditServices(List<string> To, string Subject, string Body, List<Attachment> Attachments);
        bool SendCreditServices(List<string> To, string Subject, string Body, List<Attachment> Attachments, List<string> CC);
        #endregion

        #region Tarjeta AMEX
        bool TA_Notification(int Id,int Type, string Email);
        #endregion



        #region MaintancesOrder
        bool NewMaintancesOrder(int Id);
        bool OM_Technical(int Id);
        bool OM_CloseTechnical(int Id);
        bool OM_Revision(int Id);
        bool OM_Evaluation(int Id);
        #endregion
    }
    #endregion

    #region Services

    public class NotificationServices : INotificationServices
    {
        #region Properties
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<NotificationTemplate> _NotificationTemplateRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<UserRole> _UserRoleRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<Sale> _Salerepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyStructure> _CompanyStructure;
        private readonly IEntityBaseRepository<PickingList> _PickingListRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<RequestQuotation> _RequestQuotationRepository;
        private readonly IEntityBaseRepository<Roles> _RolesRepository;
        private readonly IEntityBaseRepository<Requisition> _RequisitionRepository;
        private readonly IEntityBaseRepository<UserCompanyStructure> _UserCompanyStructureResporitory;
        private readonly IEntityBaseRepository<CompanyAuthorizationRange> _CompanyAuthorizationRangeRepository;
        private readonly IEntityBaseRepository<Model.SampleApplication> _SampleApplicationRepository;
        private readonly IEntityBaseRepository<RequisitionItem> _RequisitionItemRepo;
        private readonly IEntityBaseRepository<Logistic> _LogisticRepo;
        private readonly IEntityBaseRepository<Logistic_File> _Logistic_FileRepo;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;
        private readonly IEntityBaseRepository<Contract> _ContractRepository;
        private readonly IEntityBaseRepository<Folios> _FoliosRepository;
        private readonly IEntityBaseRepository<Technical> _TechnicalRepository;
        private readonly IEntityBaseRepository<AssignedTechnicians> _AssignedTechniciansRepository;
        private readonly IEntityBaseRepository<Appoiment_Folios> _Appoiment_FoliosRepository;
        private readonly IEntityBaseRepository<TravelExpenses> _TravelExpensesRepository;
        private readonly IEntityBaseRepository<BoxCut> _BoxCutRepository;
        private readonly IEntityBaseRepository<MassTransfer> _MassTransferRepository;
        private readonly IEntityBaseRepository<Trav_Item> _Trav_ItemRepository;
        private readonly IEntityBaseRepository<Maintenance> _MaintenanceRepository;
        #endregion

        #region Constructor
        public NotificationServices(
            IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<NotificationTemplate> NotificationTemplateRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<UserRole> UserRoleRepository
            , IEntityBaseRepository<PPInvoice> PPInvoiceRepository
            , IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<Sale> Salerepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<CompanyStructure> CompanyStructure
            , IEntityBaseRepository<PickingList> PickingListRepository
            , IEntityBaseRepository<CFDI_Invoice> InvoiceRepository
            , IEntityBaseRepository<RequestQuotation> RequestQuotationRepository
            , IEntityBaseRepository<Roles> RolesRepository
            , IEntityBaseRepository<Requisition> RequisitionRepository
            , IEntityBaseRepository<UserCompanyStructure> UserCompanyStructureResporitory
            , IEntityBaseRepository<CompanyAuthorizationRange> CompanyAuthorizationRangeRepository
            , IEntityBaseRepository<Model.SampleApplication> SampleApplicationRepository
            , IEntityBaseRepository<RequisitionItem> RequisitionItemRepo
            , IEntityBaseRepository<Logistic> LogisticRepo
            , IEntityBaseRepository<Logistic_File> Logistic_FileRepo
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<BankTransaction> BankTransactionRepository
            , IEntityBaseRepository<Contract> ContractRepository
            , IEntityBaseRepository<Folios> FoliosRepository
            , IEntityBaseRepository<Technical> TechnicalRepository
            , IEntityBaseRepository<AssignedTechnicians> AssignedTechniciansRepository
            , IEntityBaseRepository<Appoiment_Folios> Appoiment_FoliosRepository
            , IEntityBaseRepository<TravelExpenses> TravelExpensesRepository
            , IEntityBaseRepository<Trav_Item> Trav_ItemRepository
             , IEntityBaseRepository<Maintenance> MaintenanceRepository
            )
        {
            _ContractRepository = ContractRepository;
            _BankTransactionRepository = BankTransactionRepository;
            _LogisticRepo = LogisticRepo;
            _Logistic_FileRepo = Logistic_FileRepo;
            _ParameterRepository = ParameterRepository;
            _NotificationTemplateRepository = NotificationTemplateRepository;
            _UserRepository = UserRepository;
            _UserRoleRepository = UserRoleRepository;
            _PPInvoiceRepository = PPInvoiceRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _Salerepository = Salerepository;
            _CompanyRepository = CompanyRepository;
            _PickingListRepository = PickingListRepository;
            _InvoiceRepository = InvoiceRepository;
            _RequestQuotationRepository = RequestQuotationRepository;
            _RolesRepository = RolesRepository;
            _RequisitionRepository = RequisitionRepository;
            _UserCompanyStructureResporitory = UserCompanyStructureResporitory;
            _CompanyAuthorizationRangeRepository = CompanyAuthorizationRangeRepository;
            _CompanyStructure = CompanyStructure;
            _SampleApplicationRepository = SampleApplicationRepository;
            _RequisitionItemRepo = RequisitionItemRepo;
            _ArticleRepository = ArticleRepository;
            _FoliosRepository = FoliosRepository;
            _TechnicalRepository = TechnicalRepository;
            _AssignedTechniciansRepository = AssignedTechniciansRepository;
            _Appoiment_FoliosRepository = Appoiment_FoliosRepository;
            _TravelExpensesRepository = TravelExpensesRepository;
            _MaintenanceRepository = MaintenanceRepository;
            _Trav_ItemRepository = Trav_ItemRepository;
        }


        public NotificationServices(
            IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<NotificationTemplate> NotificationTemplateRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<UserRole> UserRoleRepository
            , IEntityBaseRepository<BoxCut> BoxCutRepository
            , IEntityBaseRepository<MassTransfer> MassTransferRepository

            )
        { 
            _ParameterRepository = ParameterRepository;
            _NotificationTemplateRepository = NotificationTemplateRepository;
            _UserRepository = UserRepository;
            _UserRoleRepository = UserRoleRepository;
            _BoxCutRepository = BoxCutRepository;
            _MassTransferRepository = MassTransferRepository;
        }

        #endregion

        #region Notifications

        #region Admin

        public bool NewUser(int UserId, string Password)
        {
            try
            {
                var _User = _UserRepository.GetSingle(a => a.Id == UserId);

                string NameCompany = _User==null?"": _User.Warehouse.Company.LegalName;



                AccountNotification Data = new AccountNotification(_User, Password, NameCompany);
                NotificationTemplate NT = GetTemplate("NewUser");

                if (NT != null)
                {
                    string body = BindDataToNotification(Data, NT.Body);
                    string Email = _User.Email;
                    string subject = BindDataToNotification(Data, NT.Subject);
                    SendEmailtoUsers(Email, subject, body);
                }
            }
            catch { return false; }

            return true;
        }

        public bool ResetPasswordUser(int UserId, string Password)
        {
            try
            {
                var _User = _UserRepository.GetSingle(a => a.Id == UserId);

                string NameCompany = _User == null ? "" : _User.Warehouse.Company.LegalName;

                AccountNotification Data = new AccountNotification(_User, Password,NameCompany);

                NotificationTemplate NT = GetTemplate("ResetPasswordUser");

                if (NT != null)
                {
                    string body = BindDataToNotification(Data, NT.Body);
                    string Email = _User.Email;

                    string subject = BindDataToNotification(Data, NT.Subject);
                 var xxx=   SendEmailtoUsers(Email, subject, body);
                    return xxx;
                }
            }
            catch { return false; }

            return true;
        }

        public bool SendCodeEmailConfirmation(string Email, string UserName, string Token, string Url)
        {
            try
            {


                Token2AF Data = new Token2AF(UserName, Token, Url);

                NotificationTemplate NT = GetTemplate("EmailConfirmation");

                if (NT != null)
                {
                    string body = BindDataToNotification(Data, NT.Body);
                    string subject = BindDataToNotification(Data, NT.Subject);
                    return SendEmailtoUsers(Email, subject, body);

                }
            }
            catch { }

            return false;
        }
        public bool SendToken2AF(string Email, string UserName, string Token)
        {
            try
            {


                Token2AF Data = new Token2AF(UserName, Token);

                NotificationTemplate NT = GetTemplate("2AF_Token");

                if (NT != null)
                {
                    string body = BindDataToNotification(Data, NT.Body);


                    string subject = BindDataToNotification(Data, NT.Subject);
                    return SendEmailtoUsers(Email, subject, body);

                }
            }
            catch { }

            return false;
        }
        #endregion

        #region PortalProvider
        public bool PortalProviderNewInvoice(int InvoiceID)
        {
            try
            {

                PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == InvoiceID);
                var _User = _UserRoleRepository.FindBy(s => s.Admin_RoleId_FK == 2008 && s.User.Warehouse.Cat_CompanyId_FK==Invoice.Cat_CompanyId_FK);

                PurchaseOrder PO = _PurchaseOrderRepository.GetSingle(s => s.Id == Invoice.PO_PurchaseOrderId_FK);
                InvoiceNotification Data = new InvoiceNotification(Invoice, PO);

                NotificationTemplate NT = GetTemplate("PortalProviderNewInvoice");

                if (NT != null)
                {
                    foreach (var ur in _User)
                    {

                        var User = _UserRepository.GetSingle(a => a.Id == ur.Admin_UserId_FK && a.Locked == false);
                        Data.User = User.FullName;
                        string body = BindDataToNotification(Data, NT.Body);
                        string Email = User.Email;

                        string subject = BindDataToNotification(Data, NT.Subject);
                        SendEmailtoUsers(Email, subject, body);
                    }
                }
            }
            catch { return false; }

            return true;
        }
        public bool PortalProviderInvoiceAuthorize(int InvoiceID)
        {
            try
            {
                PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == InvoiceID);
                var _User = _UserRoleRepository.FindBy(s => s.Admin_RoleId_FK == 2011 && s.User.Warehouse.Cat_CompanyId_FK==Invoice.Cat_CompanyId_FK);

                PurchaseOrder PO = _PurchaseOrderRepository.GetSingle(s => s.Id == Invoice.PO_PurchaseOrderId_FK);
                InvoiceNotification Data = new InvoiceNotification(Invoice, PO);

                NotificationTemplate NT = GetTemplate("PortalProviderInvoiceAuthorize");

                if (NT != null)
                {
                    foreach (var ur in _User)
                    {

                        var User = _UserRepository.GetSingle(a => a.Id == ur.Admin_UserId_FK && a.Locked == false);
                        Data.User = User.FullName;
                        string body = BindDataToNotification(Data, NT.Body);
                        string Email = User.Email;

                        string subject = BindDataToNotification(Data, NT.Subject);
                        SendEmailtoUsers(Email, subject, body);
                    }
                }
            }
            catch { return false; }

            return true;
        }
        public bool PortalProviderInvoiceReject(int InvoiceID)
        {
            try
            {
                PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == InvoiceID);                
                var _User = _UserRoleRepository.FindBy(s => s.Admin_RoleId_FK == 7 && s.User.Warehouse.Cat_CompanyId_FK==Invoice.Cat_CompanyId_FK);

                PurchaseOrder PO = _PurchaseOrderRepository.GetSingle(s => s.Id == Invoice.PO_PurchaseOrderId_FK);
                InvoiceNotification Data = new InvoiceNotification(Invoice, PO);

                NotificationTemplate NT = GetTemplate("PortalProviderInvoiceReject");

                if (NT != null)
                {
                    foreach (var ur in _User)
                    {

                        var User = _UserRepository.GetSingle(a => a.Id == ur.Admin_UserId_FK && a.Locked == false);
                        Data.User = User.FullName;
                        string body = BindDataToNotification(Data, NT.Body);
                        string Email = User.Email;

                        string subject = BindDataToNotification(Data, NT.Subject);
                        SendEmailtoUsers(Email, subject, body);
                    }
                }
            }
            catch { return false; }

            return true;
        }

        public bool PPCancelProvider(int InvoiceID, string Comment, string emails)
        {
            try
            {
                PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == InvoiceID, i=> i.Provider);
                var _User = _UserRoleRepository.FindBy(s => s.Admin_RoleId_FK == 7 && s.User.Warehouse.Cat_CompanyId_FK == Invoice.Cat_CompanyId_FK);

                PurchaseOrder PO = _PurchaseOrderRepository.GetSingle(s => s.Id == Invoice.PO_PurchaseOrderId_FK);
                InvoiceNotification Data = new InvoiceNotification(Invoice, PO);
                Data.Comment = Comment;
                Data.Email = emails;
                NotificationTemplate NT = GetTemplate("PPCancelProvider");

                if (NT != null)
                {
                    var email = Invoice.Provider.EmailNotification.Split(';');
                    foreach (var e in email)
                    {
                        if (e != "" && e != null)
                        {
                            string body = BindDataToNotification(Data, NT.Body);
                            string Email = e;

                            string subject = BindDataToNotification(Data, NT.Subject);
                            SendEmailtoUsers(Email, subject, body);
                        }
                    }
                }
            }
            catch { return false; }

            return true;
        }

        public bool AnticiposReject(int InvoiceID, string Comment, string emails)
        {
            try
            {
                PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == InvoiceID, i => i.Provider, i=> i.PPInvoiceOC.Select(s=> s.PurchaseOrder)); 
                InvoiceNotification Data = new InvoiceNotification(Invoice, Invoice.PPInvoiceOC.FirstOrDefault().PurchaseOrder);
                Data.Comment = Comment;
                Data.Email = emails;
                NotificationTemplate NT = GetTemplate("AnticiposReject");

                if (NT != null)
                {
                    var email = Invoice.Provider.Email.Split(';');
                    foreach (var e in email)
                    {
                        if (e != "" && e != null)
                        {
                            string body = BindDataToNotification(Data, NT.Body);
                            string Email = e;

                            string subject = BindDataToNotification(Data, NT.Subject);
                            SendEmailtoUsers(Email, subject, body);
                        }
                    }
                }
            }
            catch { return false; }

            return true;
        }
        
        #endregion

        #region PurchaseOrder
        public bool EditedPO(int POId, int StatusId)
        {
            try
            {

                var _User = _PurchaseOrderRepository.FindBy(a => a.Id == POId).FirstOrDefault();

                

                if (_User == null)
                    return false;
                string NameCompany = _User.Warehouse.Company.LegalName;

                var AuthorizationRank = _CompanyAuthorizationRangeRepository.FindBy(a => a.Cat_CompanyId_FK == _User.Cat_CompanyId_FK).FirstOrDefault();
                string UserMail = "";

                switch (StatusId)
                {
                    case 21:
                        UserMail = AuthorizationRank.User1.Email.ToString();
                        break;
                    case 22:
                        UserMail = AuthorizationRank.User2.Email.ToString();
                        break;
                    case 23:
                        UserMail = AuthorizationRank.User3.Email.ToString();
                        break;
                }

                EditedPurchaseOrderNotification Data = new EditedPurchaseOrderNotification(_User, AuthorizationRank, NameCompany);

                NotificationTemplate NT = GetTemplate("EditedPurchaseOrder");

                if(NT != null)
                {
                    string Body = BindDataToNotification(Data, NT.Body);
                    string Subject = BindDataToNotification(Data, NT.Subject);
                    return SendEmailtoUsers(UserMail, Subject, Body);
                }
            }
            catch { return false; }

            return true;
        }

        public bool AuthorizedPO(int POId)
        {
            try
            {
                var PurchaseOrder = _PurchaseOrderRepository.AllIncluding(a => a.Company).Where(a => a.Id == POId).FirstOrDefault();

              

                var _User = _UserRoleRepository.FindBy(a => a.Role.Name == "Compras"
                && a.User.Warehouse.Cat_CompanyId_FK==PurchaseOrder.Cat_CompanyId_FK
                    &&!a.User.Locked 
                    );


                AuthorizedPurchaseOrderNotification Data = new AuthorizedPurchaseOrderNotification(PurchaseOrder);
                NotificationTemplate NT = GetTemplate("AuthorizedPurchaseOrder");

                if (NT != null)
                {
                    foreach(var item in _User)
                    {
                        var User = _UserRepository.GetSingle(a => a.Id == item.Admin_UserId_FK);
                        Data.User = User.FullName;
                        string Body = BindDataToNotification(Data, NT.Body);
                        string Email = User.Email;

                        string Subject = BindDataToNotification(Data, NT.Subject);
                        return SendEmailtoUsers(Email, Subject, Body);
                    }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        public bool ExternalAuthorizedPO(int PoId, string Observations, List<Attachment> Attach)
        {
            try
            {
               
                var PurchaseOrder = _PurchaseOrderRepository.AllIncluding(a => a.Company).Where(a => a.Id == PoId).FirstOrDefault();
                if (PurchaseOrder == null)
                    return false;
                var _User = _UserRoleRepository.FindBy(a => a.Role.Name == "Notificar_OC" && a.User.Warehouse.Cat_CompanyId_FK==PurchaseOrder.Cat_CompanyId_FK);//rol interno

                AuthorizedPurchaseOrderNotification Data = new AuthorizedPurchaseOrderNotification(PurchaseOrder);

                if (Observations != null && Observations != "")
                    Data.Observations = Observations;
                else
                    Data.Observations = "";

                NotificationTemplate NT = GetTemplate("ExternalAuthorizedPO"); 

                string Emails = PurchaseOrder.Provider.EmailNotification;
                List<string> ProviderEmail = new List<string>();
                List<string> CCUserRole = new List<string>();

                if (NT != null)
                {
                    //////foreach (var item in _User)
                    //////{
                    //////    var User = _UserRepository.GetSingle(a => a.Id == item.Admin_UserId_FK);
                    //////    Data.User = User.FullName;

                    //////    if (Emails != "")
                    //////        ProviderEmail = Emails.Split(new string[] { ";" }, StringSplitOptions.None).ToList();

                    //////    ProviderEmail.Add("maria.espinoza@lamexfoods.us");
                    //////    CCUserRole.Add(item.User.Email);
                    //////    CCUserRole.Add("tania.alvarez@itns.com.mx");
                    //////}
                    ///

                    Data.User = ".";
                    ProviderEmail.Add("maria.espinoza@lamexfoods.us");
                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(ProviderEmail, Subject, Body, Attach, CCUserRole);
                }
            }
            catch
            {
                return false;
            }

            return true;
        }
        public bool ExternalAuthorizedPO(int PoId, List<Attachment> Attach)
        {
            try
            {

                var PurchaseOrder = _PurchaseOrderRepository.AllIncluding(a => a.Company).Where(a => a.Id == PoId).FirstOrDefault();
                if (PurchaseOrder == null)
                    return false;

                var _User = _UserRoleRepository.FindBy(a => a.Role.Name == "Notificar_ConstanciaProveedor"&&!a.User.Locked && a.User.Warehouse.Cat_CompanyId_FK == PurchaseOrder.Cat_CompanyId_FK);//rol interno

                AuthorizedPurchaseOrderNotification Data = new AuthorizedPurchaseOrderNotification(PurchaseOrder);


                if (PurchaseOrder.Quotation.RequisitionItem.FirstOrDefault().Observations != null)
                    Data.Observations = PurchaseOrder.Quotation.RequisitionItem.FirstOrDefault().Observations;
                else
                    Data.Observations = "";

                NotificationTemplate NT = GetTemplate("ExternalAuthorizedPO");

                
                List<string> ProviderEmail = new List<string>();
                List<string> CCUserRole = new List<string>();

                if (PurchaseOrder.Provider.ExternalEmailSend) 
                    ProviderEmail.Add(PurchaseOrder.Provider.Email);
                else
                {
                    if (_User.Any())
                        ProviderEmail = _User.Select(a => a.User.Email).ToList();
                }

                if (_User.Any())
                    CCUserRole = _User.Select(a => a.User.Email).ToList();

                if (NT != null && ProviderEmail.Count>0)
                {

                    Data.User = ".";
                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(ProviderEmail, Subject, Body, Attach, CCUserRole);
                }
            }
            catch
            {
                return false;
            }

            return true;
        }
        #endregion

        #region Sales

        public bool NewSale(int SaleId)
        {
            try
            {
                

                var Sale = _Salerepository.GetSingle(a => a.Id == SaleId);
                if (Sale == null)
                    return false;

                var Role = _UserRoleRepository.FindBy(s => s.Role.Name == "SC_Admin"
                && s.User.Warehouse.Cat_CompanyId_FK == Sale.Cat_CompanyId_FK
                && !s.User.Locked
                );

                NewSaleNotification Data = new NewSaleNotification(Sale);

                NotificationTemplate NT = GetTemplate("NewSale");

                List<string> UsersToSend = new List<string>();

                List<string> UsersToSendCC = new List<string>();
                UsersToSend = Role.Select(a => a.User.Email).ToList();

                UsersToSend.Add(Sale.User_Created_User.Email);
                if (NT != null)
                {
                    string body = BindDataToNotification(Data, NT.Body);
                    string subject = BindDataToNotification(Data, NT.Subject);
                    Data.User = " ";
                    return SendEmailtoUsersWithAttachment(UsersToSend, subject, body, null, UsersToSendCC);
                    /*
                    foreach (var ur in Role)
                    {

                        var User = _UserRepository.GetSingle(a => a.Id == ur.Admin_UserId_FK && a.Locked == false);
                        Data.User = User.FullName;
                
                        string Email = User.Email;

                        
                        
                    }*/
                }
            }
            catch
            {

                return false;
            }
            return false;
        }
        public bool AuthorizedSale(int SaleId)
        {
            try
            {
               

                var Sale = _Salerepository.FindBy(a => a.Id == SaleId).FirstOrDefault();

                if (Sale == null)
                    return false;
                var Role = _UserRoleRepository.FindBy(s => s.Role.Name == "Produccion_Planeacion" && !s.User.Locked && s.User.Warehouse.Cat_CompanyId_FK==Sale.Cat_CompanyId_FK);

                NewSaleNotification Data = new NewSaleNotification(Sale);

                NotificationTemplate NT = GetTemplate("AuthorizedSale");

                List<string> UsersToSend = new List<string>();

                UsersToSend = Role.Select(a => a.User.Email).ToList();

                if (NT != null)
                {

                    string body = BindDataToNotification(Data, NT.Body);
                    string subject = BindDataToNotification(Data, NT.Subject);
                    return SendEmailtoUsersWithAttachment(UsersToSend, subject, body,null,null);


                }
            }
            catch
            {
                return false;
            }
            return false;
        }

        public bool ExternalAuthorizedSale(int SaleId, string Observations ,List<Attachment> Attach)
        {
            try
            {
                
                var Sale = _Salerepository.FindBy(a => a.Id == SaleId).FirstOrDefault();

                if (Sale == null)
                    return false;

                var Role = _UserRoleRepository.FindBy(s => s.Role.Name == "Notificar_Venta" && s.User.Warehouse.Cat_CompanyId_FK==Sale.Cat_CompanyId_FK && !s.User.Locked);//rol notificar venta, interno

                NewSaleNotification Data = new NewSaleNotification(Sale);

                if (Observations != null && Observations != "")
                    Data.Observation = Observations;
                else
                    Data.Observation = "";

                NotificationTemplate NT = GetTemplate("ExternalAuthorizedSale");

                //List<Attachment> Attachments = new List<Attachment>();
                //string DefaultPathFiles = _ParameterRepository.GetParameter("Admin", "DefaultPathFiles");
                //string FilePath = System.IO.Path.Combine(DefaultPathFiles, Sale.Cat_CompanyId_FK.ToString(), "MailLegends", NT.Id.ToString());

                //if (Sale.Customer.Foreign) //true, leyenda ingles
                //{

                //    if (NT.EnglishLegend != "" && NT.EnglishLegend != null)
                //        FilePath = System.IO.Path.Combine(FilePath, NT.EnglishLegend);
                //}
                //else //false, leyenda español
                //{
                //    if (NT.SpanishLegend != "" && NT.SpanishLegend != null)
                //        FilePath = System.IO.Path.Combine(FilePath, NT.SpanishLegend);
                //}

                //string FullFilePath = System.Web.HttpContext.Current.Server.MapPath(FilePath);
                //if (System.IO.File.Exists(FullFilePath))
                //    Attachments.Add(new Attachment(FullFilePath, "application/pdf"));

                string Emails = Sale.Customer.Email;//se busca el correo del cliente relacionado a la venta
                List<string> CustomerEmail = new List<string>();
                List<string> CCUserRole = new List<string>();

                if (NT != null)
                {
                    foreach (var ur in Role)
                    {
                        var User = _UserRepository.GetSingle(a => a.Id == ur.Admin_UserId_FK && a.Locked == false);
                        Data.User = User.FullName;
                        
                        if (Emails != "")
                            CustomerEmail = Emails.Split(new string[] { ";" }, StringSplitOptions.None).ToList();

                        CCUserRole.Add(ur.User.Email);//con copia al que tenga el rol interno
                    }

                    string body = BindDataToNotification(Data, NT.Body);
                    string subject = BindDataToNotification(Data, NT.Subject);
                    return SendEmailtoUsersWithAttachment(CustomerEmail, subject, body, Attach, CCUserRole);
                }
            }
            catch
            {
                return false;
            }
            return false;
        }
        #endregion

        #region RequestQuotation
        public bool Department_RequestQuotation(int RQ_Id, string Department, string nextDepartament)
        {
            try
            {

                var DepartamentText = "";
                switch (Department)
                {
                    case "SC_Ventas"://VentasInicio --> Compras
                        DepartamentText = Resource.Sales;
                        break;
                    case "SC_Compras"://VentasInicio --> Compras
                        DepartamentText = Resource.Purchases;
                        break;
                    case "SC_Ingeniería"://ComprasProcesando --> Ingenieria
                        DepartamentText = Resource.Engineer;
                        break;
                    case "SC_Proceso"://IngenieriaProcesando --> Proceso
                        DepartamentText = Resource.Process;
                        break;
                    case "SC_Producción"://ProcesoProcesando --> Produccion
                        DepartamentText = Resource.Production;
                        break;
                    case "SC_Planeación"://ProduccionProcesando --> Planeacion
                        DepartamentText = Resource.Planning;
                        break;
                    case "SC_Cotizador"://PlaneacionProcesando --> Cotizador
                        DepartamentText = Resource.Quoter;
                        break;
                    case "SC_Autorización"://CotizadorProcesando --> Ventas Final
                        DepartamentText = Resource.PendingAuthorization;

                        break;
                }



                var RequestQuotation = _RequestQuotationRepository.FindBy(a => a.Id == RQ_Id).FirstOrDefault();

                if (RequestQuotation == null)
                    return false;

                List<string> CC_RolAdminUsers = new List<string>();


                var NextRol= _RolesRepository.GetSingle(a => a.Name == nextDepartament);
                if (NextRol == null)
                    return false;


                var NextUsers = NextRol.UserRole.Where(a => a.User.Warehouse.Cat_CompanyId_FK == RequestQuotation.Cat_CompanyId_FK).Select(a => a.User.Email).ToList();

                var Rol = _RolesRepository.GetSingle(a => a.Name == Department );
                if (Rol == null)
                    return false;

                var Users = Rol.UserRole.Where(a=>a.User.Warehouse.Cat_CompanyId_FK==RequestQuotation.Cat_CompanyId_FK).Select(a => a.User.Email).ToList();


                var RolAdmin = _UserRoleRepository.FindBy(a => a.Role.Name == "SC_Admin");
                if (RolAdmin != null)
                    CC_RolAdminUsers = RolAdmin.Where(a=>a.User.Warehouse.Cat_CompanyId_FK==RequestQuotation.Cat_CompanyId_FK).Select(a => a.User.Email).ToList();


                var allRecipients = Users.Concat(CC_RolAdminUsers).Distinct().ToList();


                DepartmentQuotationNotification Data = new DepartmentQuotationNotification(RequestQuotation, DepartamentText);
                NotificationTemplate nT = GetTemplate("Department_RequestQuotation");

                if (nT != null)
                {
                    string Body = BindDataToNotification(Data, nT.Body);
                    string Subject = BindDataToNotification(Data, nT.Subject);
                    return SendEmailtoUsersWithAttachment(NextUsers.Distinct().ToList(), Subject, Body, new List<Attachment>(), allRecipients.Distinct().ToList());
                }
            }
            catch { return false; }

            return true;
        }
        #endregion

        #region PickingList
        public bool NewPickingList(int NewPickingListId)
        {
            try
            {
                

                var PickingList = _PickingListRepository.FindBy(a => a.Id == NewPickingListId).FirstOrDefault();

                if (PickingList == null)
                    return false;
                var Role = _UserRoleRepository.FindBy(s => s.Role.Name == "PickingList_Notification"
                && s.User.Warehouse.Cat_CompanyId_FK==PickingList.Sale.Cat_CompanyId_FK
                && !s.User.Locked
                );

                NewPickingListNotification Data = new NewPickingListNotification(PickingList);

                NotificationTemplate NT = GetTemplate("NewPickingList");

                List<string> usersToSend = new List<string>();

                usersToSend = Role.Select(a => a.User.Email).Distinct().ToList();


                if (NT != null)
                {
                    Data.User = " ";
                    string body = BindDataToNotification(Data, NT.Body);

                    string subject = BindDataToNotification(Data, NT.Subject);
                    return SendEmailtoUsersWithAttachment(usersToSend, subject, body,null,null);

                
                }
            }
            catch
            {
                return false;
            }
            return false;
        }

        public bool AuthorizedPickingList(int NewPickingListId, string Status)
        {
            try
            {
                

                var PickingList = _PickingListRepository.FindBy(a => a.Id == NewPickingListId).FirstOrDefault();

                if (PickingList == null)
                    return false;
                var Role = _UserRoleRepository.FindBy(s => s.Role.Name == "Almacen" &&
                s.User.Warehouse.Cat_CompanyId_FK==PickingList.Sale.Cat_CompanyId_FK
                && !s.User.Locked
                );

                AuthorizedPickingListNotification Data = new AuthorizedPickingListNotification(
                        PickingList, Status);


                NotificationTemplate NT = GetTemplate("AuthorizedPickingList");

                if (NT != null)
                {
                    string body = BindDataToNotification(Data, NT.Body);
                    

                    string subject = BindDataToNotification(Data, NT.Subject);
                    return SendEmailtoUsersWithAttachment(Role.Select(a=>a.User.Email).ToList(), subject, body,null,null);

                   
                }
            }
            catch
            {

                return false;
            }
            return false;
        }
        #endregion

        #region Invoice
        public bool SendInvoice(int InvoiceId, List<Attachment> listAttachment)
        {
            try
            {
                var data = _InvoiceRepository.FindBy(a => a.Id == InvoiceId).FirstOrDefault();

                

                if (data == null)
                    return false;

                //data.Company.LegalName = "[Company]";

                var custumer = data.Customer;

                var Role = _UserRoleRepository.FindBy(s => s.Role.Name == "Notificar_Factura" );
                var RolePicking = _UserRoleRepository.FindBy(s => s.Role.Name == "Notificar_Factura_PickingCrea");

                string emails = "";// custumer.Email;

                if (custumer.ExternalEmailSend)
                    emails = custumer.Email;

                List<string> CustomerEmails = new List<string>();
                List<string> UserCC = new List<string>();

                SendAttachmentInvoices dataSend = new SendAttachmentInvoices(
                      string.Format("{0}", custumer.Name)
                    , string.Format("{0}{1}",data.Company.CompanyStartFolio.PrefixInvoice
                    , data.Folio)
                    , data.UUID, "", data.Company.LegalName);

                NotificationTemplate NT;
                if (data.Cat_TypeInvoiceId_FK == 6)
                {
                    dataSend = new SendAttachmentInvoices(
                         string.Format("{0}", custumer.Name)
                       , string.Format("{0}{1}", "CP"
                       , data.Folio)
                       , data.UUID, "", data.Company.LegalName);

                    if (custumer.Foreign)
                        NT = GetTemplate("CPSendigInternational");
                    else
                        NT = GetTemplate("CPSending");
                }
                else
                {
                    if (custumer.Foreign)
                        NT = GetTemplate("InvoiceSendigInternational");
                    else
                        NT = GetTemplate("InvoiceSending");
                }


                if (NT != null)
                {
                    if (emails != "")
                        CustomerEmails = emails.Split(new string[] { ";" }, StringSplitOptions.None).ToList();
                    else
                        CustomerEmails.Add(data.User.Email);

                    if (data.CFDI_InvoiceItem.All(a => a.PickingListItem != null))
                    {
                        UserCC.Add(data.CFDI_InvoiceItem.Select(a => a.PickingListItem.SaleItem.Sale.User_Created_User.Email).FirstOrDefault());
                        
                        if(data.Cat_SAT_TypeDocumentId_FK==1 && data.Cat_TypeInvoiceId_FK == 1 && data.CFDI_InvoiceItem!=null)
                        {
                            if (data.CFDI_InvoiceItem.Count > 0)
                            {
                                int UserIdPicking = data.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.Created_User;
                                string UserMailPikcing = data.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.PickingList.User.Email;

                                if (RolePicking.Any(a => a.User.Id == UserIdPicking))
                                    UserCC.Add(UserMailPikcing);
                            }
                        }
                    }
                    else
                        UserCC.Add(data.User.Email);

                    if (Role != null)
                    {
                        foreach (var rol in Role.Where(a=>!a.User.Locked && a.User.Warehouse.Cat_CompanyId_FK==data.Cat_CompanyId_FK))
                            UserCC.Add(rol.User.Email);
                    }

                     
                    string body = BindDataToNotification(dataSend, NT.Body);
                    string subject = BindDataToNotification(dataSend, NT.Subject);
                     
                    try
                    {
                        return  SendEmailtoUsersWithAttachment(CustomerEmails, subject, body, listAttachment, UserCC);
                    }
                    catch { } 

                }
                return false;

            }
            catch
            {

                return false;
            }

        }

        #endregion

        #region Requisition
        public bool NewRequisition(int ReqId,int LocationID, int DepartmentId)
        {
            try
            {
                var data = _CompanyStructure.FindBy(
                    a => a.Cat_LocationId_FK == LocationID
                    && a.Cat_DepartmentId_FK == DepartmentId
                    && !a.User.Locked
                    );

                if (data == null)
                    return false;

                var Boss = data.Where(a => a.Cat_DepartmentId_FK == DepartmentId).FirstOrDefault();

                if (Boss == null)
                    return false;

                string BossEmail = Boss.User.Email;
                string BossName = Boss.User.FullName;

                var Requisition = _RequisitionRepository.FindBy(a => a.Id == ReqId).FirstOrDefault();
                if (Requisition == null)
                    return false;

                NewRequisitionNotification Data = new NewRequisitionNotification(Requisition, BossName);
                NotificationTemplate Nt = GetTemplate("NewRequisition");

                if(Nt != null)
                {
                    string Body = BindDataToNotification(Data, Nt.Body);
                    string Subject = BindDataToNotification(Data, Nt.Subject);
                    return SendEmailtoUsers(BossEmail, Subject, Body);
                }
            }
            catch { return false; }

            return true;
        }

        public bool AuthorizedRequisition(int ReqId)
        {
            try
            {
                
                var Requisition = _RequisitionRepository.FindBy(a => a.Id == ReqId).FirstOrDefault();

                if (Requisition == null)
                    return false;
                //
                var ReqRole = _UserRoleRepository.FindBy(a =>  a.Role.Name == "Requisicion_Admin"
                                                        && a.User.Warehouse.Cat_CompanyId_FK == Requisition.Cat_CompanyId_FK
                                                        && !a.User.Locked);

                AuthorizedRequisitionNotification Data = new AuthorizedRequisitionNotification(Requisition);
                NotificationTemplate NT = GetTemplate("AuthorizedRequisition");

                if (NT != null)
                {
                    List<string> UsersToSend = ReqRole.Select(a => a.User.Email).ToList();
                    List<string> UsersCC = new List<string>
                    {
                        Requisition.User_Created_User.Email
                    };
                

                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);

                    return SendEmailtoUsersWithAttachment(UsersToSend, Subject, Body, null, UsersCC);
                
                }
            }
            catch { return false; }

            return true;
        }
        #endregion

        #region Logistica
        public bool LogisticFile(int LogId)
        {
            try
            { 
                var Requisition = _LogisticRepo.GetSingle(a => a.Id == LogId,i=> i.Logistic_Files.Select(s=> s.TypeFile),i2=> i2.PurchaseOrder);

                if (Requisition == null)
                    return false;

                LogisticNotification Data = new LogisticNotification(Requisition);
                NotificationTemplate NT = GetTemplate("LogisticFile");

                if (NT != null)
                {
                    List<string> emails = new List<string>();
                    foreach (var ur in Requisition.Logistic_Files.Where(s => s.TypeFile.SendEmail).Select(s => s.TypeFile.Emails))
                    {
                        var s = ur.Split(';').ToList();
                        emails.AddRange(s);
                    }
                     
                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body); 
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body,new List<Attachment>(),new List<string>());
                }
            }
            catch { return false; }

            return true;
        }
        public bool LogisticBuyer(int LogId,string Email)
        {
            try
            {
                var Requisition = _LogisticRepo.GetSingle(a => a.Id == LogId, 
                    i => i.Logistic_Files.Select(s => s.TypeFile), 
                    i2 => i2.PurchaseOrder.PurchaseOrderItem.Select(s => s.Article.Cat_Brand.Buyers),
                    i2 => i2.Buyers,
                    i3 =>  i3.PurchaseOrder.Provider,
                    i4 => i4.PurchaseOrder.Sale.Select(s=> s.Customer),
                    i5 => i5.PurchaseOrder.PurchaseOrderItem.Select(s => s.UnitOfMeasureConversion.UM_Base_UnitOfMeasure)
                    );

                if (Requisition == null)
                    return false;

                LogisticBuyerNotification Data = new LogisticBuyerNotification(Requisition);
                NotificationTemplate NT = GetTemplate("LogisticBuyer");

                Data.Product = @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                                   "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                                   "<tr style = 'height: 18px;' > " +
                                   "<th style = 'width: 20%; height: 18px;' > Articulo </th> " +
                                   "<th style = 'width: 20%; height: 18px;' > Cantidad </th> " +
                                   "<th style = 'width: 20%; height: 18px;' > UM </th> " + 
                                   "</tr> </thead><tbody>";

                foreach (var inv in Requisition.PurchaseOrder.PurchaseOrderItem)
                {
                    Data.Product += "<tr>";
                    Data.Product += "<td>" + inv.Article.Name + "</td>";
                    Data.Product += "<td>" + inv.Quantity + "</td>";
                    Data.Product += "<td>" + inv.UnitOfMeasureConversion.UM_Base_UnitOfMeasure.Code + "</td>";
                    Data.Product += "</tr>";


                }
                Data.Product += "</tbody></table>";

                if (NT != null)
                {
                    List<string> emails = new List<string>();

                    var s = Email.Split(';').ToList();
                    emails.AddRange(s);

                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                }
            }
            catch { return false; }

            return true;
        }
        #endregion
        #region Catlog
        public bool NewItemIndirect(int ItemId)
        {
            try
            {

                var ItemData = _ArticleRepository.GetSingle(a => a.Id == ItemId);

                if (ItemData == null)
                    return false;

                var UserData=_UserRepository.FindBy(a =>!a.Locked && a.Warehouse.Cat_CompanyId_FK == ItemData.Cat_CompanyId_FK && a.UserRole.Any(b => b.Role.Name == "Admin_Indirectos"));

                List<string> EmailsToSend = new List<string>();
                EmailsToSend = UserData.Select(a => a.Email).ToList();

                NewIndirectItem NewItem = new NewIndirectItem(ItemData);

                NotificationTemplate NT = GetTemplate("ReviewNewIndirectItem");

                if (NT != null && EmailsToSend.Count()>0)
                {
                    string body = BindDataToNotification(NewItem, NT.Body);
                    string subject = BindDataToNotification(NewItem, NT.Subject);
                   return SendEmailtoUsersWithAttachment(EmailsToSend, subject,body, null, null);
                    
                }
                return false;
            }
            catch { return false; }

            
        }

        #endregion

        #region BK
        public bool PPInvoiceBankTransaction(int LogId)
        {
            try
            {
                var BK = _BankTransactionRepository.GetSingle(a => a.Id == LogId, i => i.PPTransactionInvoice.Select(s => s.PPInvoice.Provider) );

                var _User = _UserRoleRepository.FindBy(a => a.Role.Name == "PPBK_Notification"
                && a.User.Warehouse.Cat_CompanyId_FK == BK.Bank.Cat_CompanyId_FK
                    && !a.User.Locked
                    );

                if (BK == null)
                    return false;

                BKNotification Data = new BKNotification(BK);
                NotificationTemplate NT = GetTemplate("BKNotification");

                if (NT != null)
                {
                    List<string> emails = new List<string>();
                    foreach (var ur in BK.PPTransactionInvoice.Select(s => s.PPInvoice.Provider.Email).Distinct())
                    {
                        var s = ur.Split(';').ToList();
                        emails.AddRange(s);
                    }

                    foreach (var item in _User)
                    {
                        var User = _UserRepository.GetSingle(a => a.Id == item.Admin_UserId_FK); 
                        string Email = User.Email;
                        emails.Add(User.Email);
                    }


                    Data.TbBody = @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                                    "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                                    "<tr style = 'height: 18px;' > " +
                                    "<th style = 'width: 20%; height: 18px;' > Folio</th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Proveedor </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Fecha Factura </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Moneda </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Total </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Pagado </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Forma de pago </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Metodo de pago </th> " +
                                    "</tr> </thead><tbody>";

                    foreach (var inv in BK.PPTransactionInvoice)
                    {
                        Data.TbBody += "<tr>";
                        Data.TbBody += "<td>" + inv.PPInvoice.InvoiceFolio + "</td>";
                        Data.TbBody += "<td>" + inv.PPInvoice.Provider.Name + "</td>";
                        Data.TbBody += "<td>" + inv.PPInvoice.InvoiceDate.Value.ToShortDateString() + "</td>";
                        Data.TbBody += "<td>" + inv.PPInvoice.Currency.Code + "</td>";
                        Data.TbBody += "<td>" + string.Format("{0:c2}", inv.PPInvoice.Amount )+ "</td>";
                        Data.TbBody += "<td>" + string.Format("{0:c2}", inv.Amount) + "</td>";
                        Data.TbBody += "<td>" + inv.PPInvoice.SAT_WayToPay + "</td>";
                        Data.TbBody += "<td>" + inv.PPInvoice.SAT_PaymentMethod + "</td>";
                        Data.TbBody += "</tr>";
                    }

                    Data.TbBody += "</tbody></table>";

                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                }
            }
            catch { return false; }

            return true;
        }
        public bool PPInvoiceCPNotification(int LogId)
        {
            try
            {
                var BK = _BankTransactionRepository.GetSingle(a => a.Id == LogId, i => i.PPTransactionInvoice.Select(s => s.PPInvoice.Provider));

                var _User = _UserRoleRepository.FindBy(a => a.Role.Name == "PPCP_Notification"
                && a.User.Warehouse.Cat_CompanyId_FK == BK.Bank.Cat_CompanyId_FK
                    && !a.User.Locked
                    );

                if (BK == null)
                    return false;

                BKNotification Data = new BKNotification(BK);
                NotificationTemplate NT = GetTemplate("CPNotification");

                if (NT != null)
                {
                    List<string> emails = new List<string>();
                    foreach (var ur in BK.PPTransactionInvoice.Select(s => s.PPInvoice.Provider.Email).Distinct())
                    {
                        var s = ur.Split(';').ToList();
                        emails.AddRange(s);
                    }

                    foreach (var item in _User)
                    {
                        var User = _UserRepository.GetSingle(a => a.Id == item.Admin_UserId_FK);
                        string Email = User.Email;
                        emails.Add(User.Email);
                    }


                    Data.TbBody = @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                                    "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                                    "<tr style = 'height: 18px;' > " +
                                    "<th style = 'width: 20%; height: 18px;' > Folio</th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Agente Aduanal </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Proveedor </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Fecha Factura </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Moneda </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Total </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Pagado </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Forma de pago </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Metodo de pago </th> " +
                                    "</tr> </thead><tbody>";

                    foreach (var inv in BK.PPTransactionInvoice)
                    {
                        Data.TbBody += "<tr>";
                        Data.TbBody += "<td>" + inv.PPInvoice.InvoiceFolio + "</td>";
                        Data.TbBody += "<td>" + inv.PPInvoice.Provider.Name + "</td>";
                        Data.TbBody += "<td>" + inv.PPInvoice.ProviderName + "</td>";
                        Data.TbBody += "<td>" + inv.PPInvoice.InvoiceDate.Value.ToShortDateString() + "</td>";
                        Data.TbBody += "<td>" + inv.PPInvoice.Currency.Code + "</td>";
                        Data.TbBody += "<td>" + string.Format("{0:c2}", inv.PPInvoice.Amount) + "</td>";
                        Data.TbBody += "<td>" + string.Format("{0:c2}", inv.Amount) + "</td>";
                        Data.TbBody += "<td>" + inv.PPInvoice.SAT_WayToPay + "</td>";
                        Data.TbBody += "<td>" + inv.PPInvoice.SAT_PaymentMethod + "</td>";
                        Data.TbBody += "</tr>";
                    }

                    Data.TbBody += "</tbody></table>";

                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                }
            }
            catch { return false; }

            return true;
        }
        #endregion

        #region Advance
        public bool AdvanceDetail(int Id, bool Devolution)
        {
            try
            {
                var BK = _PPInvoiceRepository.GetSingle(a => a.Id == Id, i => i.PPTransactionInvoice.Select(s => s.PPInvoice.Provider));

                List<UserRole> _User = new List<UserRole>();

                if (Devolution)
                {
                    _User = _UserRoleRepository.FindBy(a =>
                   a.Role.Name == "ADVDev_Notification" 
                  && a.User.Warehouse.Cat_CompanyId_FK == BK.Cat_CompanyId_FK
                  && !a.User.Locked).ToList();
                }
                else
                {
                    _User = _UserRoleRepository.FindBy(a => 
                   a.Role.Name == "ADVPen_Notification"  
                  && a.User.Warehouse.Cat_CompanyId_FK == BK.Cat_CompanyId_FK
                  && !a.User.Locked).ToList();

                }
                if (BK == null)
                    return false;

                AdvanceNotification Data = new AdvanceNotification(BK);
                NotificationTemplate NT = GetTemplate("ADVNotification");

                if (NT != null)
                {
                    List<string> emails = new List<string>();
                    foreach (var ur in BK.PPTransactionInvoice.Select(s => s.PPInvoice.Provider.Email).Distinct())
                    {
                        var s = ur.Split(';').ToList();
                        emails.AddRange(s);
                    }

                    foreach (var item in _User)
                    {
                        var User = _UserRepository.GetSingle(a => a.Id == item.Admin_UserId_FK);
                        string Email = User.Email;
                        emails.Add(User.Email);
                    }

                    decimal totalant = 0;

                    Data.TbBody = @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                                    "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                                    "<tr style = 'height: 18px;' > " +
                                    "<th style = 'width: 20%; height: 18px;' > Estatus</th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Tipo Factura</th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Folio </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Agente Aduanal </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Proveedor </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Fecha </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Valor Original </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Moneda </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Valor MXN </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Aplicado </th> " +
                                    "</tr> </thead><tbody>";

                    List<PPInvoice> PPinvoce = new List<PPInvoice>();
                    if (BK.PPInvoiceOC.Count != 0)
                    {
                        foreach (var TP in BK.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Third_Parties == true
                        && w.PPInvoice.Cat_ProviderId_FK == BK.Cat_ProviderId_FK
                        && w.PPInvoice.PP_InvoiceStatusID_FK != 9
                        && w.PPInvoice.CreditNote==false
                        && w.PPInvoice.Cat_TypeInvoiceId_FK != 26
                        && w.PPInvoice.NoAdvance == false
                        ).Select(s => s.PPInvoice))
                        {

                            Data.TbBody += "<tr>";
                            Data.TbBody += "<td>" + TP.PPInvoiceStatus.Name + (TP.PPInvoiceAdv_THI.Count() > 0 ? " Anticipo" : "") + "</td>";
                            if (TP.TypeInvoiceProvider == null)
                                Data.TbBody += "<td> </td>";
                            else
                                Data.TbBody += "<td>" + TP.TypeInvoiceProvider.Name + "</td>";
                            Data.TbBody += "<td>" + TP.InvoiceFolio + "</td>";
                            Data.TbBody += "<td>" + TP.Provider.Name + "</td>";
                            Data.TbBody += "<td>" + TP.ProviderName + "</td>";
                            Data.TbBody += "<td>" + TP.InvoiceDate.Value.ToShortDateString() + "</td>";
                            Data.TbBody += "<td>" + string.Format("{0:c2}", TP.Amount - TP.INV_PPInvoice.Sum(s => s.Amount)) + "</td>";
                            Data.TbBody += "<td>" + TP.Currency.Code + "</td>";
                            Data.TbBody += "<td>" + string.Format("{0:c2}", ((TP.Amount - TP.INV_PPInvoice.Sum(s => s.Amount)) * TP.Rate)- TP.PPInvoiceAdv_THI.Sum(s => s.Amount * s.ExchangeRate)) + "</td>";
                            Data.TbBody += "<td>" + string.Format("{0:c2}", TP.PPInvoiceAdv_THI.Sum(s => s.Amount * s.ExchangeRate)) + "</td>";
                            Data.TbBody += "</tr>";
                            totalant += (((TP.Amount - TP.INV_PPInvoice.Sum(s => s.Amount)) * TP.Rate) - TP.PPInvoiceAdv_THI.Sum(s => s.Amount * s.ExchangeRate));
                            PPinvoce.Add(TP);
                        }

                        foreach (var TP in BK.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Pedimento == true
                        && w.PPInvoice.Cat_ProviderId_FK == BK.Cat_ProviderId_FK
                        && w.PPInvoice.PP_InvoiceStatusID_FK != 9
                        && w.PPInvoice.Third_Parties == false
                        && w.PPInvoice.CreditNote == false
                        && w.PPInvoice.Cat_TypeInvoiceId_FK != 26
                        && w.PPInvoice.NoAdvance == false).Select(s => s.PPInvoice))
                        {

                            Data.TbBody += "<tr>";
                            Data.TbBody += "<td>" + TP.PPInvoiceStatus.Name + (TP.PPInvoiceAdv_THI.Count() > 0 ? " Anticipo" : "") + "</td>";
                            if (TP.TypeInvoiceProvider==null)
                                Data.TbBody += "<td> </td>";
                            else 
                                Data.TbBody += "<td>" +   TP.TypeInvoiceProvider.Name + "</td>";
                            Data.TbBody += "<td>" + TP.InvoiceFolio + "</td>";
                            Data.TbBody += "<td>" + TP.Provider.Name + "</td>";
                            Data.TbBody += "<td>" + TP.ProviderName + "</td>";
                            Data.TbBody += "<td>" + TP.InvoiceDate.Value.ToShortDateString() + "</td>";
                            Data.TbBody += "<td>" + string.Format("{0:c2}", TP.Amount - TP.INV_PPInvoice.Sum(s => s.Amount)) + "</td>";
                            Data.TbBody += "<td>" + TP.Currency.Code + "</td>";
                            Data.TbBody += "<td>" + string.Format("{0:c2}", ((TP.Amount - TP.INV_PPInvoice.Sum(s => s.Amount)) * TP.Rate) - TP.PPInvoiceAdv_THI.Sum(s => s.Amount * s.ExchangeRate)) + "</td>";
                            Data.TbBody += "<td>" + string.Format("{0:c2}", TP.PPInvoiceAdv_THI.Sum(s => s.Amount * s.ExchangeRate)) + "</td>";
                            Data.TbBody += "</tr>";
                            totalant += (((TP.Amount - TP.INV_PPInvoice.Sum(s => s.Amount)) * TP.Rate) - TP.PPInvoiceAdv_THI.Sum(s => s.Amount * s.ExchangeRate));
                            PPinvoce.Add(TP);
                        }

                        foreach (var TP in BK.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PPInvoiceOC.Where(w => w.PPInvoice.Pedimento == false
                         && w.PPInvoice.Cat_ProviderId_FK == BK.Cat_ProviderId_FK
                        && w.PPInvoice.PP_InvoiceStatusID_FK != 9
                        && w.PPInvoice.Advance == false
                        && w.PPInvoice.CreditNote == false
                        && w.PPInvoice.Cat_TypeInvoiceId_FK != 26
                        && w.PPInvoice.Complement == true && w.PPInvoice.Third_Parties == false
                        && w.PPInvoice.NoAdvance == false).Select(s => s.PPInvoice))
                        { 

                            Data.TbBody += "<tr>";
                            Data.TbBody += "<td>" + TP.PPInvoiceStatus.Name + ( TP.PPInvoiceAdv_THI.Count()>0 ? " Anticipo":"" ) + "</td>";
                            if (TP.TypeInvoiceProvider == null)
                                Data.TbBody += "<td> </td>";
                            else
                                Data.TbBody += "<td>" + TP.TypeInvoiceProvider.Name  + "</td>";
                            Data.TbBody += "<td>" + TP.InvoiceFolio + "</td>";
                            Data.TbBody += "<td>" + TP.Provider.Name + "</td>";
                            Data.TbBody += "<td>" + TP.ProviderName + "</td>";
                            Data.TbBody += "<td>" + TP.InvoiceDate.Value.ToShortDateString() + "</td>";
                            Data.TbBody += "<td>" + string.Format("{0:c2}", TP.Amount - TP.INV_PPInvoice.Sum(s => s.Amount)) + "</td>";
                            Data.TbBody += "<td>" + TP.Currency.Code + "</td>";
                            Data.TbBody += "<td>" + string.Format("{0:c2}", ((TP.Amount - TP.INV_PPInvoice.Sum(s => s.Amount)) * TP.Rate) - TP.PPInvoiceAdv_THI.Sum(s => s.Amount * s.ExchangeRate)) + "</td>";
                            Data.TbBody += "<td>" + string.Format("{0:c2}", TP.PPInvoiceAdv_THI.Sum(s => s.Amount * s.ExchangeRate)) + "</td>";
                            Data.TbBody += "</tr>";
                            totalant += (((TP.Amount - TP.INV_PPInvoice.Sum(s => s.Amount)) * TP.Rate) - TP.PPInvoiceAdv_THI.Sum(s => s.Amount * s.ExchangeRate));
                            PPinvoce.Add(TP);
                        }
                    }


                    Data.TbBody += "<tr>";
                    Data.TbBody += "<td> </td>";
                    Data.TbBody += "<td> </td>";
                    Data.TbBody += "<td> </td>";
                    Data.TbBody += "<td> </td>";
                    Data.TbBody += "<td> </td>";
                    Data.TbBody += "<td> TOTAL: </td>";
                    Data.TbBody += "<td>" + string.Format("{0:c2}", PPinvoce.Sum(s=> s.Amount - s.INV_PPInvoice.Sum(s1 => s1.Amount))) + "</td>";
                    Data.TbBody += "<td> </td>";
                    Data.TbBody += "<td>" + string.Format("{0:c2}", totalant) + "</td>";
                    Data.TbBody += "<td>" + string.Format("{0:c2}", PPinvoce.Sum(s2 => s2.PPInvoiceAdv_THI.Sum(s => s.Amount * s.ExchangeRate))) + "</td>";
                    Data.TbBody += "</tr>";

                    Data.TbBody += "</tbody></table>";

                    string Subject = BindDataToNotification(Data, NT.Subject + " "+(Devolution==true?"Devolución":"Facturas pendiente pago"));
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                }
            }
            catch { return false; }

            return true;
        }
        #endregion

        #region Index

        public bool Expiration(int Id)
        {                                                                                           
            var BK = _ContractRepository.GetSingle(a => a.Id == Id, i => i.Contract_Contact.Select(s => s.Contract));

            try
            {
                ExpirationNotification Data = new  ExpirationNotification(BK);
                NotificationTemplate NT = GetTemplate("ExpirationNotification");

                if (NT != null)
                {
                    List<string> emails = new List<string>();

                    foreach (var item in BK.Contract_Contact.Select(a=>a.Emails).Distinct())
                    {
                        var s = item.Split(';').ToList();
                        emails.AddRange(s);
                    }
                    string Subject = BindDataToNotification(Data, NT.Subject );
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                }
            }
            catch { return false; }
            return true;
        }


        #endregion


        #region Folios

        public bool Technical(int Id, int Idtech)
        {
            var BK = _FoliosRepository.GetSingle(a => a.Id == Id, i => i.AssignedTechnicians.Select(s => s.Folios));
            var Ids = BK.AssignedTechnicians.Where(x => x.StatusId_Fk == 1).Select(z => z.TechnicalId_Fk).ToList();
            var technicians = _TechnicalRepository.FindBy(tech => Ids.Contains(tech.Id)).OrderByDescending(a => a.Created_Date).Select(t => t.UserId_Fk).ToList();

            //var test = _AssignedTechniciansRepository.GetSingle(m => m.TechnicalId_Fk== Idtech && m.FolioId_Fk == Id);
            var techniciansEncargado = technicians.FirstOrDefault();

            var userName = _UserRepository
            .FindBy(c => c.Id == techniciansEncargado)
            .Select(t => t.Name + " " + t.LastName)
            .FirstOrDefault();

            // var userName = _UserRepository
            //.FindBy(c => technicians.Contains(c.Id))
            //.Select(t => (t.Name +" "+ t.LastName))
            //.FirstOrDefault();

            var user = _UserRepository.FindBy(c => technicians.Contains(c.Id));
            try
            {
                TechnicalNotification Data = new TechnicalNotification(BK, userName);
                NotificationTemplate NT = GetTemplate("TechnicalNotification");

                if (NT != null)
                {
                    List<string> emails = new List<string>();

                    foreach (var item in user.Select(a => a.Email).Distinct())
                    {
                        var s = item.Split(';').ToList();
                        emails.AddRange(s);

                    }
                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                }
            }
            catch { return false; }
            return true;
        }
        public bool Appointment(int AppointmentId, bool isCustomer)
        {
            // var BK = _ContractRepository.GetSingle(a => a.Id == AppointmentId, i => i.Contract_Contact.Select(s => s.Contract));


            var BK = _Appoiment_FoliosRepository.GetSingle(a => a.AppoimentId_Fk == AppointmentId);

            try
            {
                AppointmentNotification Data = new AppointmentNotification(BK,isCustomer);
                NotificationTemplate NT = GetTemplate("AppointmentNotification");

                if (NT != null)
                {
                    List<string> emails = new List<string>();
                    IEnumerable<string> emailSource;

                    if (isCustomer)
                    {
                        emailSource = BK.Folios.Appoiment_Folios
                            .Select(a => a.Appoiment.Email)
                            .Distinct();
                    }
                    else
                    {
                        emailSource = BK.Folios.AssignedTechnicians
                            .Where(z => z.StatusId_Fk == 2)
                            .Select(a => a.Technical.User.Email)
                            .Distinct();
                    }

                    foreach (var item in emailSource)
                    {
                        var s = item.Split(';');
                        emails.AddRange(s);
                    }
                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                }
            }
            catch { return false; }
            return true;
        }


        public bool AppointmentConfirmation(int AppointmentId, int idTech)
        {


            var BK = _Appoiment_FoliosRepository.GetSingle(a => a.AppoimentId_Fk == AppointmentId);
            var UserId = BK.Appoiment.Created_User;
            var _User = _UserRepository.GetSingle(a => a.Id == UserId);
            var _Technical = _UserRepository.GetSingle(a => a.Id == idTech);
            try
            {
                AppointmentConfirmationNotification Data = new AppointmentConfirmationNotification(BK, _User.FullName, _Technical.FullName);
                NotificationTemplate NT = GetTemplate("AppointmentConfirmationNotification");

                if (NT != null)
                {
                    string body = BindDataToNotification(Data, NT.Body);
                    string Email = _User.Email;
                    string subject = BindDataToNotification(Data, NT.Subject);
                    SendEmailtoUsers(Email, subject, body);
                }
            }
            catch { return false; }
            return true;
        }


        public bool FolioAdmin(int Id, int Idtech)
        {
            var BK = _FoliosRepository.GetSingle(a => a.Id == Id, i => i.AssignedTechnicians.Select(s => s.Folios));
            var UserId = BK.AssignedTechnicians.Where(z => z.StatusId_Fk == 1).Select(x=>x.Created_User)
                .FirstOrDefault();
            var _User = _UserRepository.GetSingle(a => a.Id == UserId);



            try
            {
                FolioAdminNotification Data = new FolioAdminNotification(BK, _User.FullName);
                NotificationTemplate NT = GetTemplate("FolioAdminNotification");

                if (NT != null)
                {
                    string body = BindDataToNotification(Data, NT.Body);
                    string Email = _User.Email;
                    string subject = BindDataToNotification(Data, NT.Subject);
                    SendEmailtoUsers(Email, subject, body);
                }
            }
            catch { return false; }
            return true;
        }



        public bool SuccessfulNotification(int Id)
        {
            var BK = _FoliosRepository.GetSingle(a => a.Id == Id);

            try
            {
                SuccessfulNotificationCreateFolio Data = new SuccessfulNotificationCreateFolio(BK);
                NotificationTemplate NT = GetTemplate("SuccessfulNotificationCreateFolio");

                if (NT != null)
                {
                    string body = BindDataToNotification(Data, NT.Body);
                    string Email = BK.Email;
                    string subject = BindDataToNotification(Data, NT.Subject);
                    SendEmailtoUsers(Email, subject, body);
                }
            }
            catch { return false; }
            return true;
        }


        #endregion

        #region TravelExpensesn
        public bool AuthorizeTravelExpenses(int TravelExpenseId )
        {
            try
            {


                var TravelExpenseData = _TravelExpensesRepository.GetSingle(a => a.Id == TravelExpenseId);
                

                if (TravelExpenseData == null)
                    return false;

                List<string> UserEmails = new List<string>();
                string RoolToSendTheEmail = "", TemplateName="";

                switch (TravelExpenseData.Status)
                {
                    case TravelExpensesStatus.Requested:
                        RoolToSendTheEmail= "GV_AutorizarDpto";
                        TemplateName = "AuthorizeTravelExpenses";
                        break;
                    case TravelExpensesStatus.AdminTechnicians_Authorized:
                        RoolToSendTheEmail= "GV_AutorizaAdmon";
                        TemplateName = "AuthorizeTravelExpenses";
                        break;
                    case TravelExpensesStatus.AdminTechnicians_Reject:
                        UserEmails.Add(TravelExpenseData.User.Email);
                        TemplateName = "RejectedTravelExpenses";
                        break;
                    case TravelExpensesStatus.Administration_Authorized:
                        if(TravelExpenseData.Flights || (TravelExpenseData.Lodging && TravelExpenseData.PerDiemLodging==true) || TravelExpenseData.Transport)
                            RoolToSendTheEmail = "GV_Reservas";
                        else
                            RoolToSendTheEmail = "GV_Viaticos";
                        TemplateName = "AuthorizeTravelExpenses";
                        break;
                    case TravelExpensesStatus.Administration_Reject:
                        UserEmails.Add(TravelExpenseData.User.Email);
                        TemplateName = "RejectedTravelExpenses";
                        break;
                    case TravelExpensesStatus.Reservations_Authorized:
                        RoolToSendTheEmail = "GV_Viaticos";
                        TemplateName = "AuthorizeTravelExpenses";
                        break;
                    case TravelExpensesStatus.TravelAllowance_Authorized:
                        UserEmails.Add(TravelExpenseData.User.Email);
                        TemplateName = "AuthorizeTravelExpenses";
                        break;
                    case TravelExpensesStatus.SentTravelExpenses:
                        RoolToSendTheEmail = "GV_AutorizaAdmon";
                        TemplateName = "NewTEExpenseAccount";
                        break;
                    case TravelExpensesStatus.TravelExpensesAuthorized:
                    case TravelExpensesStatus.TravelExpensesReject:
                        UserEmails.Add(TravelExpenseData.User.Email);
                        TemplateName = "ApprovedRejectedTEExpenseAccount";
                        break;

                }

                if (string.IsNullOrEmpty(RoolToSendTheEmail) && UserEmails.Count==0)
                    return false;


                NotificationTemplate NT = GetTemplate(TemplateName);
                if (NT == null)
                    return false;

                if (!string.IsNullOrEmpty(RoolToSendTheEmail))
                {
                  var   _UserEmails = _UserRoleRepository.FindBy(s => s.Role.Name == RoolToSendTheEmail &&
                                                               !s.User.Locked &&
                                                               s.User.Warehouse.Cat_CompanyId_FK == TravelExpenseData.CompanyId_FK
                                                          )
                                                   .Select(a => a.User.Email).ToList();

                    if (UserEmails.Count > 0)
                        UserEmails.AddRange(_UserEmails);
                    else
                        UserEmails = _UserEmails;
                }

                if (UserEmails.Count <= 0)
                    return false;

                    TravelExpensesNotification Data = new TravelExpensesNotification(TravelExpenseData);

                    string body = BindDataToNotification(Data, NT.Body);
                    string subject = BindDataToNotification(Data, NT.Subject);
          

                    return SendEmailtoUsersWithAttachment(UserEmails, subject, body, null, null);


                
            }
            catch
            {
                return false;
            }
            
        }
        #endregion

        #region POS

        public bool BoxCutSinDeposito(List<int> Id)
        {
            try
            {
                var Requisition = _BoxCutRepository.GetAll().Where(a => Id.Contains( a.Id));

                if (Requisition == null)
                    return false;

                NotPosData Data = new NotPosData();
                NotificationTemplate NT = GetTemplate("BoxCutSinDeposito");

                if (NT != null)
                {
                    List<string> emails = new List<string>();

                    emails.Add("tania.alvarez@itns.com.mx");

                    Data.Fecha = DateTime.Now.AddDays(-1).ToShortDateString();

                    Data.TbBody = @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                        "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                        "<tr style = 'height: 18px;' > " +
                        "<th style = 'width: 20%; height: 18px;' > Plaza</th> " +
                        "<th style = 'width: 20%; height: 18px;' > Sucursal </th> " +
                        "<th style = 'width: 20%; height: 18px;' >Fecha </th> " +
                        "<th style = 'width: 20%; height: 18px;' > Pendiente a Depositar </th> " + 
                        "</tr> </thead><tbody>";

                    foreach (var inv in Requisition)
                    {
                        Data.TbBody += "<tr>";
                        Data.TbBody += "<td>" + inv.Warehouse.Plaza.Name + "</td>";
                        Data.TbBody += "<td>" + inv.Warehouse.Name + "</td>";
                        Data.TbBody += "<td>" + inv.Created_Date.ToShortDateString() + "</td>"; 
                        Data.TbBody += "<td>" + string.Format("{0:c2}", inv.BoxCutItem.Sum(s=> s.Total*s.ExchangeRate)) + "</td>"; 
                        Data.TbBody += "</tr>";
                    }

                    Data.TbBody += "</tbody></table>";

                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                }
            }
            catch { return false; }

            return true;
        }

        public bool MassTransactionLimit(List<int> Id)
        {
            try
            {
                var Requisition = _MassTransferRepository.GetAll().Where(a => Id.Contains(a.Id));

                if (Requisition == null)
                    return false;

                NotPosData Data = new NotPosData();
                NotificationTemplate NT = GetTemplate("MassTransactionLimit");

                if (NT != null)
                {
                    List<string> emails = new List<string>();


                    Data.TbBody = @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                "<tr style = 'height: 18px;' > " +
                "<th style = 'width: 20%; height: 18px;' > Folio</th> " +
                "<th style = 'width: 20%; height: 18px;' >Almacen Origen </th> " +
                "<th style = 'width: 20%; height: 18px;' >Almacen Destino </th> " +
                "<th style = 'width: 20%; height: 18px;' > Fecha de envió</th> " +
                "<th style = 'width: 20%; height: 18px;' >Dias Transcurridos</th> " +
                "</tr> </thead><tbody>";

                    foreach (var inv in Requisition)
                    {
                        Data.TbBody += "<tr>";
                        Data.TbBody += "<td>" + inv.Warehouse_Start.Company.CompanyStartFolio.PrefixMassTransfer+ inv.Folio + "</td>";
                        Data.TbBody += "<td>" + inv.Warehouse_Start.Name + "</td>";
                        Data.TbBody += "<td>" + inv.Warehouse_End.Name + "</td>";
                        Data.TbBody += "<td>" + inv.Created_Date.ToShortDateString() + "</td>";
                        Data.TbBody += "<td>" + Math.Ceiling((DateTime.Now - inv.Created_Date).TotalDays) + "</td>";
                        Data.TbBody += "</tr>";
                    }

                    Data.TbBody += "</tbody></table>";

                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                }
            }
            catch { return false; }

            return true;
        }
        #endregion

        #region Credit

        public bool SendCreditAgreement(string To, string Subject, string Body, List<Attachment> Attachments)
        {
            List<string> _To = new List<string>(); _To.Add(To);
            if(Attachments==null)
            {
                return SendEmailtoUsers(To, Subject, Body);
            }
            else
            {
                return SendEmailtoUsersWithAttachment(_To, Subject, Body, Attachments, null);
            }
        }
        public bool SendCreditReports(List<string> To, string Subject, string Body, List<Attachment> Attachments)
        {
            return SendEmailtoUsersWithAttachment(To, Subject, Body, Attachments, null);
        }
        public bool SendCreditServices(List<string> To, string Subject, string Body, List<Attachment> Attachments)
        {
            return SendEmailtoUsersWithAttachment(To, Subject, Body, Attachments, null);
        }
        public bool SendCreditServices(List<string> To, string Subject, string Body, List<Attachment> Attachments, List<string> CC)
        {
            return SendEmailtoUsersWithAttachment(To, Subject, Body, Attachments, CC);

        }
        public bool SendCreditStatusService(List<string> To, string Subject, string Body)
        {
            return SendEmailtoUsersWithAttachment(To, Subject, Body, null, null);
        }

        public bool NewCreditUser(string To, string Subject, string Body)
        {
            return SendEmailtoUsers(To, Subject, Body);
        }

        #endregion



        #region Tarjeta AMEX
        public bool TA_Notification(int Id, int Type, string Email)
        {
            var TE = _Trav_ItemRepository.GetSingle(a => a.Id == Id);
            Trav_ExpensesNotification Data = new Trav_ExpensesNotification(TE);
            NotificationTemplate NT = GetTemplate("TA_Notification1");

            try
            {
                switch (Type)
                {
                    ///Nuevo gasto dado de alta - Dueño tarjeta
                    case 1:
                          NT = GetTemplate("TA_Notification1");

                        if (NT != null)
                        {
                            List<string> emails = new List<string>();
                            emails.Add(TE.Trav_Card.User.Email);
                            string Subject = BindDataToNotification(Data, NT.Subject);
                            string Body = BindDataToNotification(Data, NT.Body);
                            return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                        }


                        break;
                        ///Se agrego usuario para compartir gasto - Usuario asignado
                    case 2: 
                          NT = GetTemplate("TA_Notification2");

                        if (NT != null)
                        {
                            List<string> emails = new List<string>();
                            emails.Add(Email);
                            string Subject = BindDataToNotification(Data, NT.Subject);
                            string Body = BindDataToNotification(Data, NT.Body);
                            return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                        }

                        break;
                        ///Rechazo para compartir gasto - Dueño tarjeta
                    case 3:
                        NT = GetTemplate("TA_Notification3");

                        if (NT != null)
                        {
                            List<string> emails = new List<string>();
                            emails.Add(TE.Trav_Card.User.Email);
                            string Subject = BindDataToNotification(Data, NT.Subject);
                            string Body = BindDataToNotification(Data, NT.Body);
                            return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                        }

                        break;
                        /// Se completo el gasto - Rol Contralor
                    case 4:
                        NT = GetTemplate("TA_Notification4");

                        var _User = _UserRoleRepository.FindBy(a => a.Role.Name == "Contralor"
                                                 && a.User.Warehouse.Cat_CompanyId_FK == TE.Trav_Card.Cat_CompanyId_FK
                                                     && !a.User.Locked
                                                     );

                        if (NT != null)
                        {
                            List<string> emails = new List<string>();
                            foreach(var us in _User)
                            {
                                emails.Add(us.User.Email);
                            }
                            string Subject = BindDataToNotification(Data, NT.Subject);
                            string Body = BindDataToNotification(Data, NT.Body);
                            return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                        }

                        break;
                }

            }
            catch { return false; }
            return true;
        }
        #endregion


        #region MaintancesOrder

        public bool NewMaintancesOrder(int Id)

        {
            var BK = _MaintenanceRepository.GetSingle(a => a.Id == Id, v=>v.Priority, v => v.TypeMaintenance, v => v.Machine, v => v.MaintenanceStatus);

            try
            {
                NewMaintancesOrder Data = new NewMaintancesOrder(BK);
                NotificationTemplate NT = GetTemplate("NewMaintancesOrder");

                if (NT != null)
                {
                    List<string> emails = new List<string>();

                    emails = _UserRoleRepository.FindBy(x => x.Role.Name == "Mtto_Gerente").Where(s=>s.User.Email!=null).Select(z => z.User.Email).ToList();

                 
                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                }
            }
            catch { return false; }
            return true;
        }
        public bool OM_Technical(int Id)

        {
            var BK = _MaintenanceRepository.GetSingle(
                     a => a.Id == Id,
                     v => v.Priority,
                     v => v.TypeMaintenance,
                     v => v.Machine,
                     v => v.MaintenanceTechnician,
                     v => v.MaintenanceTechnician.Select(mt => mt.User)
            );
            try
            {
                NewMaintancesOrder Data = new NewMaintancesOrder(BK);
                NotificationTemplate NT = GetTemplate("OM_Technical");

                if (NT != null)
                {
                    List<string> emails = new List<string>();

                     emails = BK.MaintenanceTechnician
                                    .Where(t => t.Active && t.User != null && !string.IsNullOrEmpty(t.User.Email))
                                    .Select(t => t.User.Email)
                                    .ToList();

                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                }
            }
            catch { return false; }
            return true;
        }


        public bool OM_CloseTechnical(int Id)

        {
            var BK = _MaintenanceRepository.GetSingle(
                     a => a.Id == Id,
                     v => v.Priority,
                     v => v.TypeMaintenance,
                     v => v.Machine,
                     v => v.MaintenanceTechnician,
                     v => v.MaintenanceTechnician.Select(mt => mt.User)
            );
            try
            {
                NewMaintancesOrder Data = new NewMaintancesOrder(BK);
                NotificationTemplate NT = GetTemplate("OM_CloseTechnical");

                if (NT != null)
                {
                    List<string> emails = new List<string>();

                    emails = _UserRoleRepository.FindBy(x => x.Role.Name == "Mtto_Gerente").Where(s => s.User.Email != null).Select(z => z.User.Email).ToList();

                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                }
            }
            catch { return false; }
            return true;
        }

        public bool OM_Revision(int Id)

        {
            var BK = _MaintenanceRepository.GetSingle(
                     a => a.Id == Id,
                     v => v.Priority,
                     v => v.TypeMaintenance,
                     v => v.Machine,
                     v => v.MaintenanceTechnician,
                     v => v.MaintenanceTechnician.Select(mt => mt.User)
            );
            try
            {
                NewMaintancesOrder Data = new NewMaintancesOrder(BK);
                NotificationTemplate NT = GetTemplate("OM_Revision");

                if (NT != null)
                {
                    List<string> emails = new List<string>();

                    emails = _MaintenanceRepository.FindBy(x => x.Id == Id).Where(s => s.User.Email != null).Select(z => z.User.Email).ToList();

                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                }
            }
            catch { return false; }
            return true;
        }

        public bool OM_Evaluation(int Id)

        {
            var BK = _MaintenanceRepository.GetSingle(
                     a => a.Id == Id,
                     v => v.Priority,
                     v => v.TypeMaintenance,
                     v => v.Machine,
                     v => v.MaintenanceTechnician,
                     v => v.MaintenanceTechnician.Select(mt => mt.User)
            );
            try
            {
                NewMaintancesOrder Data = new NewMaintancesOrder(BK);
                NotificationTemplate NT = GetTemplate("OM_Evaluacion");

                if (NT != null)
                {
                    List<string> emails = new List<string>();

                    emails = _UserRoleRepository.FindBy(x => x.Role.Name == "Mtto_Gerente").Where(s => s.User.Email != null).Select(z => z.User.Email).ToList();

                    string Subject = BindDataToNotification(Data, NT.Subject);
                    string Body = BindDataToNotification(Data, NT.Body);
                    return SendEmailtoUsersWithAttachment(emails.Distinct().ToList(), Subject, Body, new List<Attachment>(), new List<string>());
                }
            }
            catch { return false; }
            return true;
        }
        
        #endregion

        #endregion

        #region Private

        private string BindDataToNotification<T>(T input, string template)
        {
            var result = string.Empty;
            if (input == null || string.IsNullOrEmpty(template))
            {
                return "";
            }

            try
            {
                var members = input.GetType().GetProperties();
                result = template;

                foreach (var member in members)
                {
                    var attributes = member.GetCustomAttributes(true);
                    foreach (var attribute in attributes)
                    {
                        if (attribute is NotificationEmailFieldAttribute)
                        {
                            try
                            {
                                var value = member.GetValue(input).ToString();
                                var proprName = string.Format("[{0}]", ((NotificationEmailFieldAttribute)attribute).FieldName);

                                result = result.Replace(proprName, value);
                            }
                            catch
                            { }
                        }

                    }
                }
            }
            catch { return ""; }

            return result;
        }

        private NotificationTemplate GetTemplate(string TemplaName)
        {
            try
            {
                return _NotificationTemplateRepository.GetSingle(a => a.TemplateName == TemplaName);
            }
            catch { return null; }
        }

        private bool SendEmailtoUsers(string to, string subject, string body)
        {
            try
            {
                string Server = _ParameterRepository.GetParameter("Notification", "MailNotificationServer");
                string Email = _ParameterRepository.GetParameter("Notification", "MailNotificationUser");
                string AliasEmailSend = _ParameterRepository.GetParameter("Notification", "MailNotificationAlias");
                string Pass = EncryptionService.Decrypt(_ParameterRepository.GetParameter("Notification", "MailNotificationPassword"));
                int Port = Convert.ToInt32(_ParameterRepository.GetParameter("Notification", "MailNotificationPort"));
                bool UseSSL = Convert.ToBoolean(_ParameterRepository.GetParameter("Notification", "MailNotificationSSL"));
                bool SMTPAuthorization = Convert.ToBoolean(_ParameterRepository.GetParameter("Notification", "MailNotificationExitSMTPAuthorization"));
                if (!SMTPAuthorization)
                {
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                }
                var SmptClient = new SmtpClient(Server, Port)
                {
                    EnableSsl = UseSSL
                };

                if (SMTPAuthorization)
                {
                    SmptClient.UseDefaultCredentials = false;
                    SmptClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                }
                SmptClient.Credentials = new System.Net.NetworkCredential(Email, Pass);

                MailAddress From = new MailAddress(Email, AliasEmailSend);
                MailAddress TO = new MailAddress(to);
                MailMessage Message = new MailMessage(From, TO)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };


                SmptClient.Send(Message);
            }
            catch (Exception e)
            {
            
                return false;
            }

            return true;
        }

        private bool SendEmailtoUsersWithAttachment(List<string> to, string subject, string body, List<Attachment> attachments, List<string> CC)
        {
            try
            { 
                string PatternEmail = "^([0-9a-zA-Z]([-\\.\\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\.)+[a-zA-Z]{2,9})$";

                string Server = _ParameterRepository.GetParameter("Notification", "MailNotificationServer");
                string Email = _ParameterRepository.GetParameter("Notification", "MailNotificationUser");
                string AliasEmailSend = _ParameterRepository.GetParameter("Notification", "MailNotificationAlias");
                string Pass = EncryptionService.Decrypt(_ParameterRepository.GetParameter("Notification", "MailNotificationPassword"));
                int Port = Convert.ToInt32(_ParameterRepository.GetParameter("Notification", "MailNotificationPort"));
                bool UseSSL = Convert.ToBoolean(_ParameterRepository.GetParameter("Notification", "MailNotificationSSL"));
                bool SMTPAuthorization = Convert.ToBoolean(_ParameterRepository.GetParameter("Notification", "MailNotificationExitSMTPAuthorization"));
                if (!SMTPAuthorization)
                {
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                }
                var SmptClient = new SmtpClient(Server, Port)
                {
                    EnableSsl = UseSSL
                };

                if (SMTPAuthorization)
                {
                    SmptClient.UseDefaultCredentials = false;
                    SmptClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                }
                SmptClient.Credentials = new System.Net.NetworkCredential(Email, Pass);

                MailMessage Message = new MailMessage()
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                Message.From = new MailAddress(Email, AliasEmailSend);
                
                //enviar a
                foreach (var item in to.Distinct().ToList())
                {
                    if(!string.IsNullOrEmpty(item) && !string.IsNullOrWhiteSpace(item))
                    {
                        if (System.Text.RegularExpressions.Regex.IsMatch(item,PatternEmail))
                            Message.To.Add(item.Trim());
                    }
                        
                }
                    

                //archivos adjuntos
                if (attachments != null)
                {
                    if (attachments.Count > 0)
                    {
                        foreach (var item in attachments)
                            Message.Attachments.Add(item);
                    }
                }

                //con copia a
                if (CC != null)
                {
                    if (CC.Count > 0)
                    {
                        foreach (var item in CC.Distinct().ToList())
                            if (!string.IsNullOrEmpty(item) && !string.IsNullOrWhiteSpace(item))
                                Message.CC.Add(item.Trim());

                    }
                }

                SmptClient.Send(Message);
            }
            catch(Exception E) { return false; }

            return true;
        }

    }

    #endregion

    #endregion
}
