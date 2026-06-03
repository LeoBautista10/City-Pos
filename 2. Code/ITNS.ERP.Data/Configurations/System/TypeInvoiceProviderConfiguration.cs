using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class TypeInvoiceProviderConfiguration : EntityTypeConfiguration<TypeInvoiceProvider>
    {
        public TypeInvoiceProviderConfiguration()
        {
            this.ToTable("Tb_Sys_TypeInvoiceProvider");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.Code).IsUnique();

            this.HasOptional(c => c.AccountExpense)
               .WithMany(c => c.TypeInvoiceProvider)
               .HasForeignKey(c => c.Cat_AccountExpense_Id_FK);

            this.HasOptional(c => c.ExpenseGroup)
                .WithMany(c => c.TypeInvoiceProvider)
                .HasForeignKey(c => c.Cat_ExpenseGroupId_FK);

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.NoExpense).IsRequired();
            this.Property(u => u.NoEDR).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
