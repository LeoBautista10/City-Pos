using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CompanyVM : IValidatableObject
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Prefix { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string RFC { get; set; }
        public string LegalName { get; set; }
        public string Phone { get; set; }
        public string FolioImmex { get; set; }
        public bool Active { get; set; }
        public string FullAddres { get; set; }
        public string  Company_KEY { get; set; }
        public string Ticket_KEY { get; set; }
        public int? SAT_TaxRegimeId { get; set; }
        #region Address
        public int? CountryId { get; set; }
        public string Country { get; set; }
        public int? StateId { get; set; }
        public string State { get; set; }
        public int? CityId { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        #endregion

        #region Data Invoice
        public string PasswordSAT { get; set; }
        public string UserNamePac { get; set; }
        public string UserPasswordPac { get; set; }

        #endregion

        public CompanyStartFolioVM StartFolio { get; set; }
        public CompanySystemAlterationVM SystemAlteration { get; set; }
        public CompanyAuthorizationRangeVM AuthorizationRange { get; set; }
        public CompanyDefaultVM Default { get; set; }
        public CompanyPOSVM POS { get; set; }
        public List<CompanyStructureVM> Item { get; set; }
        public List<ExtraFieldVM> ExtraField { get; set; }
        public List<CompanyDevicesVM> CompanyDevices { get; set; }
        public CompanyLabelVM CompanyLabel { get; set; }
        public HttpPostedFileBase File { get; set; }
        public string ColorPDF { get; set; }
        public string LogoUrl { get; set; }
        public string Logo_Url { get; set; }

        public int TabNumber { get; set; }
        public int TotalUsers { get; set; }

        #region Colors
        public string HeaderBackGroundColor { get; set; }
        public string OptionsBackGroundColor { get; set; }
        public string HomeIconSectionBackGroundColor { get; set; }
        public string HomeIconBackColor { get; set; }
        public string BodyBackgroundColor { get; set; }
        public bool SetDefaultCompanyColors { get; set; }

        #endregion

        public CompanyVM(Company c)
        {
            this.TabNumber = 1;
            this.Id = c.Id;
            this.Code = c.Code;
            this.Prefix = c.Prefix;
            this.Name = c.Name;
            this.Description = c.Description; 
            this.RFC = c.RFC;
            this.LegalName = c.LegalName; 
            this.Phone = c.PhoneNumber;
            this.FolioImmex = c.FolioImmex;
            this.Active = c.Active;
            this.FullAddres = c.FullAddres;
            this.Company_KEY = c.Compaqi_Key;
            this.Ticket_KEY = c.Ticket_Key;

            this.PasswordSAT = c.PasswordSAT;
            this.UserNamePac = c.UserNamePac;
            this.UserPasswordPac = c.UserPasswordPac;

            this.LogoUrl = c.LogoUrl;
            this.ColorPDF = c.ColorPDF;
            this.SAT_TaxRegimeId = c.SAT_TaxRegimeId_FK;
            List<User> users = new List<User>();
            
            foreach (var item in c.Warehouse.Select(a => a.User.Where(b => !b.Locked)))
                foreach (var user in item)
                    users.Add(user);
            

            this.TotalUsers= users.Distinct().Count();


            #region Address
            this.CountryId = c.City.State.Cat_CountryId_FK;
            this.Country = c.City.State.Country.Name;
            this.StateId = c.City.Cat_StateId_FK;
            this.State = c.City.State.Name;
            this.CityId = c.Cat_CityId_FK;
            this.City = c.City.Name;
            this.Street = c.Street;
            this.OutdoorNumber = c.OutdoorNumber;
            this.InteriorNumber = c.InteriorNumber;
            this.ReferenceStreet = c.ReferenceStreet;
            this.Colony = c.Colony;
            this.PostalCode = c.PostalCode;
            this.PhoneNumber = c.PhoneNumber;
            this.Ticket_KEY = c.Ticket_Key;
            this.Company_KEY = c.Compaqi_Key;
            #endregion

            if (c.CompanyStartFolio != null)
                this.StartFolio = new CompanyStartFolioVM(c.CompanyStartFolio);

            if (c.CompanyAuthorizationRange != null)
                this.AuthorizationRange = new CompanyAuthorizationRangeVM(c.CompanyAuthorizationRange);
            else
                this.AuthorizationRange = new CompanyAuthorizationRangeVM();

            if (c.CompanySystemAlteration != null)
                this.SystemAlteration = new CompanySystemAlterationVM(c.CompanySystemAlteration);
            else
                this.SystemAlteration = new CompanySystemAlterationVM();

            List<CompanyStructureVM> Item = new List<CompanyStructureVM>();
            if (c.CompanyStructure != null)
                foreach (var item in c.CompanyStructure)
                    Item.Add(new CompanyStructureVM(item));

            this.Item = Item; 

            this.ExtraField = new List<ExtraFieldVM>(); 
            if (c.ExtraField != null)
                foreach (var item in c.ExtraField)
                    ExtraField.Add(new ExtraFieldVM(item));


            if (c.CompanyLabel.Count() != 0)
                this.CompanyLabel = new CompanyLabelVM(c.CompanyLabel.FirstOrDefault());
            else
                this.CompanyLabel = new CompanyLabelVM();



            if (c.CompanyConfigPOS != null)
                this.POS = new CompanyPOSVM(c.CompanyConfigPOS);
            else
                this.POS = new CompanyPOSVM();

            #region Colors
            this.HeaderBackGroundColor = c.HeaderBackGroundColor;
            this.OptionsBackGroundColor = c.OptionsBackGroundColor;
            this.HomeIconBackColor = c.HomeIconForeColor;
            this.HomeIconSectionBackGroundColor = c.HomeIconSectionBackGroundColor;
            this.BodyBackgroundColor = c.BodyBackgroundColor;            
            #endregion


        }

        public CompanyVM()
        {
            this.Active = true;
            this.AuthorizationRange = new CompanyAuthorizationRangeVM();
            this.StartFolio = new CompanyStartFolioVM();
            this.SystemAlteration = new CompanySystemAlterationVM();
            this.CompanyLabel = new CompanyLabelVM();
        }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new CompanyVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}