
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CustomerConfigurations : EntityTypeConfiguration<Customer>
    {
        public CustomerConfigurations()
        {
            this.ToTable("Tb_Cat_Customer");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                  m.Cat_CompanyId_FK
                , m.Code
                , m.TypeCustomer
            }).IsUnique();
            ////this.HasIndex(m => new
            ////{
            ////    m.Cat_CompanyId_FK
            ////    ,m.RFC
            ////}).IsUnique();
            ///
            this.HasIndex(a => a.RFC);
            this.HasIndex(a => a.Email);

            this.HasRequired(m => m.Company)
                .WithMany(m => m.Customer)
                .HasForeignKey(m => m.Cat_CompanyId_FK);

            this.HasOptional(m => m.Incoterm)
                .WithMany(m => m.Customer)
                .HasForeignKey(m => m.Cat_IncotermId_FK);

            this.HasOptional(m => m.PaymentTerms)
                .WithMany(m => m.Customer)
                .HasForeignKey(m => m.Cat_PaymentTermsId_FK);

            this.HasOptional(m => m.SAT_WayToPay)
                .WithMany(m => m.Customer)
                .HasForeignKey(m => m.Cat_SAT_WayToPayId_FK);

            this.HasOptional(m => m.SAT_UseCFDI)
                .WithMany(m => m.Customer)
                .HasForeignKey(m => m.Cat_SAT_UseCFDIId_FK);

            this.HasOptional(m => m.SAT_PaymentMethod)
                .WithMany(m => m.Customer)
                .HasForeignKey(m => m.Cat_SAT_PaymentMethodId_FK);

            this.HasOptional(m => m.Currency)
                .WithMany(m => m.Customer)
                .HasForeignKey(m => m.Cat_CurrencyId_FK);

            this.HasOptional(m => m.City)
                .WithMany(m => m.Customer)
                .HasForeignKey(m => m.Cat_CityId_FK);

            this.HasOptional(m => m.User)
                .WithMany(m => m.Customer)
                .HasForeignKey(m => m.Admin_UserManagerId_FK);

            this.HasOptional(m => m.Account)
                .WithMany(m => m.Customer)
                .HasForeignKey(m => m.Cat_AccountId_FK);

            this.HasOptional(c => c.CustomerBillTo)
                .WithRequired(c => c.Customer);

            this.HasOptional(c => c.CustomerType)
                .WithMany(c => c.Customer)
                .HasForeignKey(c => c.Cat_CustomerTypeId_FK);

            this.HasOptional(c => c.AccountUSD)
                .WithMany(c => c.CustomerUSD)
                .HasForeignKey(c => c.Cat_AccountUSD_Id_FK);

            this.HasOptional(c => c.SAT_TaxRegime)
               .WithMany(c => c.Customer)
               .HasForeignKey(c => c.SAT_TaxRegime_FK);

            this.HasOptional(c => c.Region)
               .WithMany(c => c.Customer)
               .HasForeignKey(c => c.Cat_RegionId_FK);

            this.HasOptional(c => c.WarehouseProspect)
               .WithMany(c => c.CustomerProspect)
               .HasForeignKey(c => c.ProspectBelongsBranchId_FK);

            this.HasOptional(c => c.PriceList)
               .WithMany(c => c.Customer)
               .HasForeignKey(c => c.Cat_PriceListId_FK);


            this.HasRequired(m => m.UserCreated)
                .WithMany(m => m.CustomerCreated)
                .HasForeignKey(m => m.Created_User);


            this.Property(c => c.Foreign).IsRequired();
            this.Property(c => c.RFC).IsRequired().HasMaxLength(20);
            this.Property(c => c.Code).IsRequired().HasMaxLength(20);
            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(c => c.Street).IsOptional().HasMaxLength(120);
            this.Property(c => c.OutdoorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.InteriorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.ReferenceStreet).IsOptional().HasMaxLength(300);
            this.Property(c => c.Colony).IsOptional().HasMaxLength(120);
            this.Property(c => c.PostalCode).IsOptional().HasMaxLength(10);
            this.Property(c => c.PhoneNumber).IsOptional().HasMaxLength(300);
            this.Property(c => c.Contact_Name).IsRequired().HasMaxLength(120);
            this.Property(c => c.Email).IsOptional().HasMaxLength(1000);
            this.Property(c => c.UserInSystem).IsRequired();
            this.Property(c => c.Active).IsRequired();
            this.Property(c => c.ReportES_IN).IsRequired();
            this.Property(c => c.Suspended).IsRequired();
            this.Property(c => c.SuspendedOVRequerid).IsRequired();
            this.Property(c => c.CXC_Expired).IsRequired();
            this.Property(c => c.Factoring).IsOptional();
            this.Property(c => c.InternalCustomerCompany).IsOptional();

            this.Property(c => c.CreditLimit).IsRequired();
            this.Property(c => c.CreditLimitValue).IsRequired().HasPrecision(18,2);
            this.Property(c => c.CreditUsed).IsRequired().HasPrecision(18,2);
            this.Property(c => c.ExternalEmailSend).IsRequired();
            this.Property(c => c.PDFInvoiceTaxDetail).IsOptional();
          

            this.Property(c => c.AutomaticInvoice).IsRequired();
            this.Property(c => c.SuspendedBilling).IsRequired();
            this.Property(c => c.HideInPOS).IsRequired();

            this.Property(c => c.Mayoreo).IsRequired();

            this.Property(c => c.TypeCustomer).IsRequired();
            this.Property(c => c.Comments).IsOptional();


            this.Property(c => c.InsuranceCompanyCredit).IsOptional().HasPrecision(18, 2);
            this.Property(c => c.ExtraCredit).IsOptional().HasPrecision(18, 2);




            this.Property(c => c.PhoneNumberAccounting).IsOptional().HasMaxLength(300);
            this.Property(c => c.Contact_NameAccounting).IsOptional().HasMaxLength(120);
            this.Property(c => c.EmailAccounting).IsOptional();

            this.Property(c => c.PhoneNumberLogistics).IsOptional().HasMaxLength(300);
            this.Property(c => c.Contact_NameLogistics).IsOptional().HasMaxLength(120);
            this.Property(c => c.EmailLogistics).IsOptional();
            this.Property(c => c.IsGeneric).IsRequired();

            //this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

            this.Property(c => c.ProviderCode).IsOptional();
        }
    }
}