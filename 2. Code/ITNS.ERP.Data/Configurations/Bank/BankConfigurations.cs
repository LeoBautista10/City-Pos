using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class BankConfigurations : EntityTypeConfiguration<Bank>
    {
        public BankConfigurations()
        {
            this.ToTable("Tb_Bk_Bank");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.AccountNumber
                
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Bank)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Currency)
                .WithMany(a => a.Bank)
                .HasForeignKey(a => a.Cat_CurrencyId_FK);

            this.HasOptional(a => a.City)
                .WithMany(a => a.Bank)
                .HasForeignKey(a => a.Cat_CityId_FK);

            this.HasRequired(a => a.Account)
                .WithMany(a => a.Bank)
                .HasForeignKey(a => a.Cat_AccountId_FK);

            this.HasOptional(m => m.PettyCash)
                .WithRequired(m => m.Bank);

            this.Property(a => a.Code).IsRequired().HasMaxLength(12);
            this.Property(u => u.Name).IsOptional().HasMaxLength(120);
            this.Property(u => u.AccountNumber).IsRequired().HasMaxLength(120);
            this.Property(u => u.ClientCode).IsOptional().HasMaxLength(300);
            this.Property(u => u.Bank_Key).IsRequired().HasMaxLength(300);
            this.Property(u => u.Bank_Name).IsRequired().HasMaxLength(300);
            this.Property(u => u.BankBranch_Number).IsOptional().HasMaxLength(300);
            this.Property(u => u.Bank_RFC).IsOptional().HasMaxLength(300);
            this.Property(u => u.BankBranch_Name).IsOptional().HasMaxLength(300);
            this.Property(u => u.Balance).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.Is_bridge).IsOptional();
            this.Property(u => u.Is_layout).IsOptional();
            this.Property(u => u.Is_PettyCash).IsRequired();
            this.Property(u => u.Orderby).IsRequired();

            this.Property(u => u.ExchangeRate).IsOptional().HasPrecision(18, 6);
            //this.Property(u => u.Cat_CurrencyId_FK).IsRequired();
            //this.Property(u => u.Cat_CompanyId_FK).IsRequired();
            //this.Property(u => u.Cat_CityId_FK).IsOptional();
            this.Property(c => c.Street).IsOptional().HasMaxLength(120);
            this.Property(c => c.OutdoorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.InteriorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.ReferenceStreet).IsOptional().HasMaxLength(300);
            this.Property(c => c.Colony).IsOptional().HasMaxLength(120);
            this.Property(c => c.PostalCode).IsOptional();
            this.Property(c => c.PhoneNumber).IsOptional().HasMaxLength(300);
            this.Property(u => u.InitialBalance).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.IB_Date).IsOptional();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
