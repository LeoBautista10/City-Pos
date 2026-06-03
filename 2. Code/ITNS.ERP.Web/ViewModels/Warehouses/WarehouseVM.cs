using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Warehouses;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Warehouses
{
    public class WarehouseVM : IValidatableObject
    {
        public int? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public int? TypeWarehouseId { get; set; }
        public string TypeWarehouse { get; set; }
        public int? AccountId { get; set; }
        public int? AccountSaleId { get; set; }
        public int? AccountCustomerId { get; set; }
        public string Account { get; set; }
        public int? InitialReceipt { get; set; }
        public int? InitialLot { get; set; }

        #region Address
        public int? CountryId { get; set; }
        public int? StateId { get; set; }
        public int? CityId { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public int? PostalCode { get; set; }
        public string PhoneNumber { get; set; }

        public string Longitud { get; set; }
        public string Latitud { get; set; }

        #endregion

        public IEnumerable<int> TypeProductIds { get; set; }
        public string TypeProducts { get; set; }
        public List<WarehouseItemVM> Item { get; set; }
        public bool Logistic { get; set; }
        public bool Inspection { get; set; }
        public bool Comlogistic { get; set; }
        public decimal? Expense { get; set; }
        public IEnumerable<int> WarehouseRolesInCharge { get; set; }
        public int?  ProviderId  { get; set; }
        public int? Cat_RegionId { get; set; }
        public List<WarehouseRolesInChargeVM> WarehouseRolesInChargeVM { get; set; }
        public string RolesInCharge { get; set; }
        public bool Ubication { get; set; }
        public int UbicationCount { get; set; }
        public bool QualityCertificate { get; set; }
        public bool OriginCertificate { get; set; }
        public bool IsABreathalyzer { get; set; }
        public HttpPostedFileBase UploadTemplate { get; set; }
        public List<WarehouseUbicationVM> WarehouseUbicationVM { get; set; }
        public int? CustomerId { get; set; }


        public int? DivisionId { get; set; }
        public string Division { get; set; }
        public int? ZonaId { get; set; }
        public string Zona { get; set; }


        public int? PlazaCountryId { get; set; }
        public int? PlazaStateId { get; set; }
        public int? PlazaCityId { get; set; }

        public int? PlazaId { get; set; }
        public string Plaza { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public int? BranchTypeId { get; set; }
        public string BranchType { get; set; }
        public int? BranchClassificationId { get; set; }
        public string BranchClassification { get; set; }
        public decimal LimitCash { get; set; }
        public int LimitEqCredential { get; set; }
        public double? POS_NextFolio { get; set; }


        public int? DeviceId { get; set; }
        public int? FinancialId { get; set; }
        public string FinancialCrencial { get; set; }
        public string JsonDevice { get; set; }
        public string JsonFinancial { get; set; }
        public int? Cat_PriceListId { get; set; }
        public string PriceList { get; set; }
        public int? Cat_PLSpeecialOfferId { get; set; }
        public string PLSpecialOffer { get; set; }
        public string TimeZoneId { get; set; }
        public int? Index { get; set; }//Used in CI Warehouse
        public bool? DoingInventory { get; set; }
        public int? ValueTaxesId { get; set; }

        public bool SalesWithin_Soriana { get; set; } = false;
        public string SorianaId { get; set; }

        public int? Cre_ConvenioId { get; set; }
        public int? Cre_SocioId { get; set; }
        public bool SecondFiscalAddress { get; set; }
        public int? Cat_FiscalAddressId { get; set; }
        public decimal? Limit_TAE { get; set; }
        public List<WarehouseFinancialVM> Financial_keys { get; set; }
        public bool NoEDR { get; set; }

        public int? Cre_TemplateCredito_FK { get; set; }

        public WarehouseVM(Warehouse w)
        {
            
            this.Id = w.Id;

            this.Zona = w.Zone==null?"":w.Zone.Name;
            this.Division = w.Division == null ? "" : w.Division.Name;
            this.Plaza = w.Plaza == null ? "" : w.Plaza.Name;
            this.City = w.Plaza == null ? "" : w.City==null?"":w.City.Name;
            this.State = w.Plaza == null ? "" : w.City == null ? "" : w.City.State==null?"":w.City.State.Name;
            this.BranchClassification = w.BranchClassification == null ? "" : w.BranchClassification.Name;
            this.BranchType = w.BranchType == null ? "" : w.BranchType.Name;

            this.POS_NextFolio = w.POS_NextFolio;
            this.LimitCash = w.LimitCash;
            this.LimitEqCredential = w.LimitEqCredential;
            this.Cat_RegionId = w.Cat_RegionId_FK;
            this.Expense = w.Expense;
            this.Code = w.Code;
            this.Name = w.Name;
            this.Active = w.Active;
            this.TypeWarehouseId = w.Sys_TypeWarehouseId_FK;
            this.TypeWarehouse = w.TypeWarehouse.Name;
            this.AccountId = w.Cat_AccountId_FK;
            this.AccountSaleId = w.Cat_AccountSaleId_FK;
            this.AccountCustomerId = w.Cat_AccountCustomerId_FK;
            this.Account = string.Format("{0}-{1}-{2}-{3} | {4}"
                ,w.Account.Position1
                ,w.Account.Position2
                ,w.Account.Position3
                ,w.Account.Position4
                ,w.Account.Description
                );
            this.InitialReceipt = w.InitialReceipt;
            this.InitialLot = w.InitialLot;
            this.Logistic = w.Logistic ==null?false:w.Logistic.Value;
            this.Comlogistic = w.Company.CompanySystemAlteration.Logistic;
            this.Inspection = w.Inspection;

            #region Address
            this.CountryId = w.City.State.Cat_CountryId_FK;
            this.StateId = w.City.Cat_StateId_FK;
            this.CityId = w.Cat_CityId_FK;
            this.Street = w.Street;
            this.OutdoorNumber = w.OutdoorNumber;
            this.InteriorNumber = w.InteriorNumber;
            this.ReferenceStreet = w.ReferenceStreet;
            this.Colony = w.Colony;
            this.PostalCode = w.PostalCode;
            this.PhoneNumber = w.PhoneNumber;
            this.Longitud = w.Longitud;
            this.Latitud = w.Latitud;
            #endregion
            this.Inspection = w.Inspection;
            ICollection<int> TypeProductIds = new List<int>();
            if (w.WarehouseTypeProduct != null)
            {
                foreach (var item in w.WarehouseTypeProduct)
                {
                    TypeProductIds.Add(item.Sys_TypeProductId_FK);

                    switch (item.Sys_TypeProductId_FK)
                    {
                        case 1:
                            this.TypeProducts += Resource.RawMaterial + ", ";
                            break;
                        case 2:
                            this.TypeProducts += Resource.FinishedProduct + ", ";
                            break;
                        case 3:
                            this.TypeProducts += Resource.Miscellaneous + ", ";
                            break;
                        default:
                            this.TypeProducts += item.TypeProduct.Name + ", ";
                            break;
                    }
                }
            }
            this.TypeProductIds = TypeProductIds;
            ICollection<int> RolesInCharge = new List<int>();
            List<WarehouseRolesInChargeVM> rolesInChargeVMs = new List<WarehouseRolesInChargeVM>();
            if (w.WarehouseRolesInCharge != null)
            {
                foreach (var rol in w.WarehouseRolesInCharge)
                {
                    RolesInCharge.Add(rol.Sys_RoleId_FK);
                    rolesInChargeVMs.Add(new WarehouseRolesInChargeVM(rol));
                }

            }
            this.WarehouseRolesInCharge = RolesInCharge;
            this.WarehouseRolesInChargeVM = rolesInChargeVMs;
            this.ProviderId = w.Cat_ProviderId_FK;
            this.Ubication = w.Ubication;
            this.TimeZoneId = w.TimeZoneId;
            this.UbicationCount = w.Warehouse_Ubication.Count();
            this.QualityCertificate = w.QualityCertificate;
            this.OriginCertificate = w.OriginCertificate;
            this.IsABreathalyzer = w.IsABreathalyzer;

            #region branch
            this.ZonaId = w.Cat_ZoneId_FK;
            this.DivisionId = w.Cat_DivisionId_FK;
            this.PlazaId = w.Cat_PlazaId_FK;
         
            this.BranchClassificationId = w.Cat_BranchClassificationId_FK;
            this.BranchTypeId = w.Cat_BranchTypeId_FK;

            this.ValueTaxesId = w.ValueTaxesId_Fk;
            if(w.WarehouseFinancial!=null)
                this.Financial_keys = w.WarehouseFinancial.Select(a => new WarehouseFinancialVM(a)).ToList();


            this.SecondFiscalAddress = w.SecondFiscalAddress;
            this.Cat_FiscalAddressId= w.Cat_FiscalAddressId_Fk;

            this.Limit_TAE = w.Limit_TAE;
            #endregion

            this.Cat_PriceListId = w.Cat_PriceListId_FK;
            this.PriceList = w.PriceList?.Name;
            this.Cat_PLSpeecialOfferId=w.Cat_PLSpeecialOfferId_FK;
            this.PLSpecialOffer = w.SpeecialOffer?.Name;
            this.SalesWithin_Soriana = w.SalesWithin_Soriana;
            this.SorianaId = w.SorianaID;
            this.Cre_ConvenioId = w.Cat_Cre_ConvenioId_FK;
            this.Cre_SocioId = w.Cre_SocioId_FK;
            this.Cre_TemplateCredito_FK = w.Cre_TemplateCredito_FK;
            this.NoEDR = w.NoEDR;
        }

        public WarehouseVM(Warehouse w, bool Index)
        {
            

            this.Id = w.Id;

            this.NoEDR = w.NoEDR;
            this.Zona = w.Zone == null ? "" : w.Zone.Name;
            this.Division = w.Division == null ? "" : w.Division.Name;
            this.Plaza = w.Plaza == null ? "" : w.Plaza.Name;
            this.City = w.Plaza == null ? "" : w.City == null ? "" : w.City.Name;
            this.State = w.Plaza == null ? "" : w.City == null ? "" : w.City.State == null ? "" : w.City.State.Name;
            this.BranchClassification = w.BranchClassification == null ? "" : w.BranchClassification.Name;
            this.BranchType = w.BranchType == null ? "" : w.BranchType.Name;

            this.POS_NextFolio = w.POS_NextFolio;
            this.LimitCash = w.LimitCash;
            this.LimitEqCredential = w.LimitEqCredential;
            this.Cat_RegionId = w.Cat_RegionId_FK;
            this.Expense = w.Expense;
            this.Code = w.Code;
            this.Name = w.Name;
            this.Active = w.Active;
            this.TypeWarehouseId = w.Sys_TypeWarehouseId_FK;
            this.TypeWarehouse = w.TypeWarehouse.Name;
            this.AccountId = w.Cat_AccountId_FK;
            this.AccountSaleId = w.Cat_AccountSaleId_FK;
            this.AccountCustomerId = w.Cat_AccountCustomerId_FK;



            this.Account = string.Format("{0}-{1}-{2}-{3} | {4}"
                , w.Account.Position1
                , w.Account.Position2
                , w.Account.Position3
                , w.Account.Position4
                , w.Account.Description
                );
            this.InitialReceipt = w.InitialReceipt;
            this.InitialLot = w.InitialLot;
            this.Logistic = w.Logistic ?? false;// w.Logistic == null ? false : w.Logistic.Value;
            this.Inspection = w.Inspection;


            this.Inspection = w.Inspection;
            ICollection<int> TypeProductIds = new List<int>();

            StringBuilder SBType = new StringBuilder();
            

            w.WarehouseTypeProduct.ToList()
                                  .ForEach(type => {
                                      switch (type.Sys_TypeProductId_FK)
                                      {
                                          case 1:
                                              SBType.Append( Resource.RawMaterial + ", ");
                                              break;
                                          case 2:
                                              SBType.Append(Resource.FinishedProduct + ", ");
                                              break;
                                          case 3:
                                              SBType.Append(Resource.Miscellaneous + ", ");
                                              break;
                                          default:
                                              SBType.Append(type.TypeProduct.Name + ", ");
                                              break;
                                      }

                                  });

            this.TypeProducts = SBType.ToString();
            

            this.TypeProductIds = TypeProductIds;

            var Roles = w.WarehouseRolesInCharge.ToList().
                                     Select(a => a.Roles.Name).ToList();

            this.RolesInCharge = string.Join(",",Roles);

            this.ProviderId = w.Cat_ProviderId_FK;
            this.Ubication = w.Ubication;
            this.TimeZoneId = w.TimeZoneId;
            this.UbicationCount = w.Warehouse_Ubication.Count();
            this.QualityCertificate = w.QualityCertificate;
            this.OriginCertificate = w.OriginCertificate;
            this.IsABreathalyzer = w.IsABreathalyzer;

            #region branch
            this.ZonaId = w.Cat_ZoneId_FK;
            this.DivisionId = w.Cat_DivisionId_FK;
            this.PlazaId = w.Cat_PlazaId_FK;

            this.BranchClassificationId = w.Cat_BranchClassificationId_FK;
            this.BranchTypeId = w.Cat_BranchTypeId_FK;

            this.ValueTaxesId = w.ValueTaxesId_Fk;

            #endregion

            this.Cat_PriceListId = w.Cat_PriceListId_FK;
            this.PriceList = w.PriceList?.Name;
            this.Cat_PLSpeecialOfferId = w.Cat_PLSpeecialOfferId_FK;
            this.PLSpecialOffer = w.SpeecialOffer?.Name;
            this.SalesWithin_Soriana = w.SalesWithin_Soriana;

            this.SecondFiscalAddress = w.SecondFiscalAddress;
            this.Cat_FiscalAddressId = w.Cat_FiscalAddressId_Fk;
        }

        public WarehouseVM(Warehouse w, IEnumerable<Article> a)
        {
            this.NoEDR = w.NoEDR;
            this.POS_NextFolio = w.POS_NextFolio;
            this.Cat_RegionId = w.Cat_RegionId_FK;
            this.LimitCash = w.LimitCash;
            this.LimitEqCredential = w.LimitEqCredential;
            this.Id = w.Id;
            this.Code = w.Code;
            this.Name = w.Name;
            this.Active = w.Active;
            this.Expense = w.Expense;
            this.TypeWarehouseId = w.Sys_TypeWarehouseId_FK;
            this.TypeWarehouse = w.TypeWarehouse.Name;
            this.AccountId = w.Cat_AccountId_FK;
            this.AccountSaleId = w.Cat_AccountSaleId_FK;
            this.AccountCustomerId = w.Cat_AccountCustomerId_FK;
            this.Account = string.Format("{0}-{1}-{2}-{3} | {4}"
                ,w.Account.Position1
                ,w.Account.Position2
                ,w.Account.Position3
                ,w.Account.Position4
                ,w.Account.Description
                );
            this.InitialReceipt = w.InitialReceipt;
            this.InitialLot = w.InitialLot;
            this.Logistic = w.Logistic != null && w.Logistic.Value;
            this.Inspection = w.Inspection;
            this.QualityCertificate = w.QualityCertificate;
            this.OriginCertificate = w.OriginCertificate;
            this.IsABreathalyzer = w.IsABreathalyzer;
            this.Comlogistic = w.Company.CompanySystemAlteration.Logistic;
            #region Address
            this.CountryId = w.City.State.Cat_CountryId_FK;
            this.StateId = w.City.Cat_StateId_FK;
            this.CityId = w.Cat_CityId_FK;
            this.Street = w.Street;
            this.OutdoorNumber = w.OutdoorNumber;
            this.InteriorNumber = w.InteriorNumber;
            this.ReferenceStreet = w.ReferenceStreet;
            this.Colony = w.Colony;
            this.PostalCode = w.PostalCode;
            this.PhoneNumber = w.PhoneNumber;
            this.Longitud = w.Longitud;
            this.Latitud = w.Latitud;
            #endregion

            ICollection<int> TypeProductIds = new List<int>();
            if (w.WarehouseTypeProduct != null)
            {
                foreach (var item in w.WarehouseTypeProduct)
                {
                    TypeProductIds.Add(item.Sys_TypeProductId_FK);

                    switch (item.Sys_TypeProductId_FK)
                    {
                        case 1:
                            this.TypeProducts += Resource.RawMaterial + ", ";
                            break;
                        case 2:
                            this.TypeProducts += Resource.FinishedProduct + ", ";
                            break;
                        case 3:
                            this.TypeProducts += Resource.Miscellaneous + ", ";
                            break;
                        default:
                            this.TypeProducts += item.TypeProduct.Name + ", ";
                            break;
                    }
                }
            }
            this.TypeProductIds = TypeProductIds;

            List<WarehouseItemVM> Item = new List<WarehouseItemVM>();
            if (a != null)
                foreach (var item in a)
                    Item.Add(new WarehouseItemVM(item));
            this.Item = Item;

            ICollection<int> RolesInCharge = new List<int>();
            List<WarehouseRolesInChargeVM> rolesInChargeVMs = new List<WarehouseRolesInChargeVM>();
            if (w.WarehouseRolesInCharge != null)
            {
                foreach (var rol in w.WarehouseRolesInCharge)
                {
                    RolesInCharge.Add(rol.Sys_RoleId_FK);
                    rolesInChargeVMs.Add(new WarehouseRolesInChargeVM(rol));
                }

            }
            this.WarehouseRolesInCharge = RolesInCharge;
            this.WarehouseRolesInChargeVM = rolesInChargeVMs;
            this.ProviderId = w.Cat_ProviderId_FK;
            this.Ubication = w.Ubication;
            this.TimeZoneId = w.TimeZoneId;
            this.UbicationCount = w.Warehouse_Ubication.Count();
            this.CustomerId = w.Cat_CustomerId_Fk;

            this.Cat_PriceListId = w.Cat_PriceListId_FK;
            this.PriceList = w.PriceList?.Name;
            this.Cat_PLSpeecialOfferId = w.Cat_PLSpeecialOfferId_FK;
            this.PLSpecialOffer = w.SpeecialOffer?.Name;

            #region branch
            this.ZonaId = w.Cat_ZoneId_FK;
            this.DivisionId = w.Cat_DivisionId_FK;
            this.PlazaId = w.Cat_PlazaId_FK; 
            this.BranchClassificationId = w.Cat_BranchClassificationId_FK;
            this.BranchTypeId = w.Cat_BranchTypeId_FK;
            this.ValueTaxesId = w.ValueTaxesId_Fk;

            this.SecondFiscalAddress = w.SecondFiscalAddress;
            this.Cat_FiscalAddressId = w.Cat_FiscalAddressId_Fk;


            #endregion
            this.SalesWithin_Soriana = w.SalesWithin_Soriana;
            this.SorianaId = w.SorianaID;
        }

        public WarehouseVM() { }
         
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new WarehouseVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }


        public IDictionary<string, string> GetDataName()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.Code)] = Resource.Code,
                [MemberInfoGetting.GetMemberName(() => this.Name)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.TypeWarehouseId)] = Resource.Type+" "+Resource.Warehouse,
                [MemberInfoGetting.GetMemberName(() => this.AccountId)] = Resource.Type + " " + Resource.Account,

            };

            return Dic;
        }
    }
}