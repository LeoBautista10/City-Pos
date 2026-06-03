using ITNS.ERP.Model; 
using System.Data.Entity.ModelConfiguration; 

namespace ITNS.ERP.Data.Configurations
{
    public class ProviderAccountExpenseConfiguration : EntityTypeConfiguration<ProviderAccountExpense>
    {
        public ProviderAccountExpenseConfiguration()
        {
            this.ToTable("Tb_Cat_ProviderAccountExpense");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_AccountId_FK
                ,
                m.Cat_ProviderId_FK
            }).IsUnique();

            this.HasRequired(m => m.Account)
                .WithMany(m => m.ProviderAccountExpense)
                .HasForeignKey(m => m.Cat_AccountId_FK);

            this.HasRequired(m => m.Provider)
                .WithMany(m => m.ProviderAccountExpense)
                .HasForeignKey(m => m.Cat_ProviderId_FK);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
