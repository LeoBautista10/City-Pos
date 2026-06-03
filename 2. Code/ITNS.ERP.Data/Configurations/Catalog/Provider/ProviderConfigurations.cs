
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ProviderConfigurations : EntityTypeConfiguration<Provider>
    {
        public ProviderConfigurations()
        {
            this.ToTable("Tb_Cat_Provider");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Code
            }).IsUnique();
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.RFC
            }).IsUnique();

            this.HasRequired(m => m.Company)
                .WithMany(m => m.Provider)
                .HasForeignKey(m => m.Cat_CompanyId_FK);

            this.HasRequired(m => m.PaymentTerms)
                .WithMany(m => m.Provider)
                .HasForeignKey(m => m.Cat_PaymentTermId_FK);

            this.HasRequired(m => m.Currency)
                .WithMany(m => m.Provider)
                .HasForeignKey(m => m.Cat_CurrencyId_FK);

            this.HasRequired(m => m.City)
                .WithMany(m => m.Provider)
                .HasForeignKey(m => m.Cat_CityId_FK);

            this.HasOptional(m => m.Shipto_City)
                .WithMany(m => m.Shipto_Provider)
                .HasForeignKey(m => m.Shipto_Cat_CityId_FK);

            this.HasRequired(m => m.User)
                .WithMany(m => m.Provider)
                .HasForeignKey(m => m.Admin_UserManagerId_FK);

            this.HasRequired(m => m.Account)
                .WithMany(m => m.Provider)
                .HasForeignKey(m => m.Cat_AccountId_FK);

            this.HasOptional(m => m.AccountAA)
                .WithMany(m => m.ProviderAA)
                .HasForeignKey(m => m.Cat_Account_AA_Id_FK);

            this.HasOptional(m => m.AccountPed)
                .WithMany(m => m.ProviderPed)
                .HasForeignKey(m => m.Cat_Account_Ped_Id_FK);

            this.HasOptional(m => m.Account_Expense)
                .WithMany(m => m.Provider_Expense)
                .HasForeignKey(m => m.Cat_Account_Expense_Id_FK);

            this.HasOptional(m => m.AccountUSD)
                .WithMany(m => m.ProviderUSD)
                .HasForeignKey(m => m.Cat_AccountUSDId_FK);

            this.HasOptional(m => m.AccountEUR)
                .WithMany(m => m.ProviderEUR)
                .HasForeignKey(m => m.Cat_Account_EURId_FK);

            this.HasOptional(m => m.AccountANT)
                .WithMany(m => m.Provider_ANT)
                .HasForeignKey(m => m.Cat_AccountANTId_FK);

            this.HasOptional(m => m.AccountANTUSA)
                .WithMany(m => m.Provider_ANTUSA)
                .HasForeignKey(m => m.Cat_AccountANTUSAId_FK);

            this.HasOptional(m => m.AccountANTEUR)
                .WithMany(m => m.Provider_ANTEUR)
                .HasForeignKey(m => m.Cat_AccountANTEURId_FK);

            this.HasOptional(m => m.AccountWAR)
                .WithMany(m => m.Provider_WAR)
                .HasForeignKey(m => m.Cat_AccountWARId_FK);

            this.HasOptional(m => m.AccountWARUSA)
                .WithMany(m => m.Provider_WARUSA)
                .HasForeignKey(m => m.Cat_AccountWARUSAId_FK);

            this.HasOptional(m => m.AccountWAREUR)
                .WithMany(m => m.Provider_WAREUR)
                .HasForeignKey(m => m.Cat_AccountWAREURId_FK);

            this.Property(c => c.Foreign).IsRequired();
            this.Property(c => c.NoLimitCXP).IsRequired();
            this.Property(c => c.RFC).IsRequired().HasMaxLength(25);
            this.Property(c => c.Code).IsRequired().HasMaxLength(20);
            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(c => c.LegalName).IsRequired().HasMaxLength(300);
            this.Property(c => c.ProviderForInvoice).IsRequired();
            this.Property(c => c.ProviderIssuesInvoices).IsRequired();
            this.Property(c => c.Street).IsRequired().HasMaxLength(120);
            this.Property(c => c.OutdoorNumber).IsRequired().HasMaxLength(10);
            this.Property(c => c.InteriorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.ReferenceStreet).IsOptional().HasMaxLength(300);
            this.Property(c => c.Colony).IsRequired().HasMaxLength(120);
            this.Property(c => c.PostalCode).IsRequired().HasMaxLength(10);
            this.Property(c => c.PhoneNumber).IsOptional().HasMaxLength(300);
            this.Property(c => c.Contact_Name).IsRequired().HasMaxLength(120);
            this.Property(c => c.Email).IsOptional();
            this.Property(c => c.EmailNotification).IsOptional();
            this.Property(c => c.UserInSystem).IsRequired();
            this.Property(c => c.Active).IsRequired();
            this.Property(c => c.Indirect).IsRequired();
            this.Property(c => c.Retention).IsRequired();
            this.Property(c => c.Factoring).IsRequired();
            this.Property(c => c.Cat_Account_AA_Id_FK).IsOptional();
            this.Property(c => c.Cat_Account_Ped_Id_FK).IsOptional();
            this.Property(c => c.CustomsBroker).IsRequired();

            this.Property(c => c.Shipto_Name_Address).IsOptional().HasMaxLength(300);
            this.Property(c => c.Shipto_Street).IsOptional().HasMaxLength(120);
            this.Property(c => c.Shipto_OutdoorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.Shipto_InteriorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.Shipto_ReferenceStreet).IsOptional().HasMaxLength(300);
            this.Property(c => c.Shipto_Colony).IsOptional().HasMaxLength(120);
            this.Property(c => c.Shipto_PostalCode).IsOptional();
            this.Property(c => c.Shipto_PhoneNumber).IsOptional().HasMaxLength(300);
            this.Property(c => c.ExternalEmailSend).IsRequired();
             
            this.Property(c => c.AccountToPaid_MXN).IsOptional().HasMaxLength(50);
            this.Property(c => c.AccountToPaid_USD).IsOptional().HasMaxLength(50);
            this.Property(c => c.AccountToPaid_EUR).IsOptional().HasMaxLength(50);
            this.Property(c=>c.IsAnInvoiceProvider).IsRequired();
            this.Property(c => c.IssueInvoices).IsRequired();
            this.Property(c => c.RelationToSpecificItems).IsRequired();
            this.Property(c => c.Carrier).IsRequired();
            this.Property(c => c.InterCarrier).IsRequired();
            this.Property(c => c.BlackList).IsRequired();
            this.Property(c => c.ReciveFrom).IsRequired();


            this.Property(c => c.PhoneNumberAccounting).IsOptional().HasMaxLength(300);
            this.Property(c => c.Contact_NameAccounting).IsOptional().HasMaxLength(120);
            this.Property(c => c.EmailAccounting).IsOptional();

            this.Property(c => c.PhoneNumberLogistics).IsOptional().HasMaxLength(300);
            this.Property(c => c.Contact_NameLogistics).IsOptional().HasMaxLength(120);
            this.Property(c => c.EmailLogistics).IsOptional();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}