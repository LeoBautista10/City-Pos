
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class GeneralAccountConfigurations : EntityTypeConfiguration<GeneralAccount>
    {
        public GeneralAccountConfigurations()
        {
            this.ToTable("Tb_Sys_GeneralAccount");
            this.HasKey(m => m.Id);
            this.Property(m => m.Id).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);

            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Group).IsRequired().HasMaxLength(120);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}