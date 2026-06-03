using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class TypeTransactionConfigurations : EntityTypeConfiguration<TypeTransaction>
    {
        public TypeTransactionConfigurations()
        {
            this.ToTable("Tb_Sys_TypeTransaction");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            { 
                m.Code
            }).IsUnique();
              
            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(u => u.Deposit).IsRequired();
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}